using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Hangfire;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class CustomerDBActionsServices : ICustomerDBActionsServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public CustomerDBActionsServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task CustomerPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            if (dbOperationType == DBOperationTypeEnum.INSERT)
            {
                // Normalize to UPDATE for view maintenance
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            var changeLog = new ChangeLog
            {
                PrimaryKeyValue = recordId,
                TableName = tableName,
                OperationType = dbOperationType,
                ChangeTimestamp = DateTime.Now,
                Processed = false,
                Purpose = DBChangeLogPurpose.CUSTOMER_PAGINATION
            };

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                // Insert the ChangeLog
                string insertQuery = @"
                INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed, Purpose)
                VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed, @Purpose);";

                await _con.ExecuteAsync(insertQuery, changeLog);

                // Trigger the procedure to update view table
                await _con.QueryAsync($"P_UpdateCustomerPaginationView", commandType: CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// Inserts a changelog entry for CustomerPagination without immediately triggering the stored procedure.
        /// Part of self-rescheduling outbox pattern - processor job handles batch execution.
        /// </summary>
        public async Task InsertCustomerPaginationChangelog(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            if (dbOperationType == DBOperationTypeEnum.INSERT)
            {
                // Normalize to UPDATE for view maintenance
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            var changeLog = new ChangeLog
            {
                PrimaryKeyValue = recordId,
                TableName = tableName,
                OperationType = dbOperationType,
                ChangeTimestamp = DateTime.Now,
                Processed = false,
                Purpose = DBChangeLogPurpose.CUSTOMER_PAGINATION
            };

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                string insertQuery = @"
                INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed, Purpose)
                VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed, @Purpose);";

                await _con.ExecuteAsync(insertQuery, changeLog);
            }
        }

        /// <summary>
        /// Processes all unprocessed CustomerPagination changelogs by calling the stored procedure.
        /// Called by background processor job - handles batch of accumulated changelogs.
        /// </summary>
        public async Task ProcessCustomerPaginationChangelogs(string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            Log($"[ProcessCustomerPaginationChangelogs] START for DB: {dbName}");

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                // Call stored procedure which processes unprocessed changelogs and marks them as processed
                await _con.QueryAsync("P_UpdateCustomerPaginationView", commandType: CommandType.StoredProcedure);
            }

            Log($"[ProcessCustomerPaginationChangelogs] COMPLETED for DB: {dbName}");
        }

        /// <summary>
        /// Gets count of unprocessed CustomerPagination changelogs.
        /// Used by processor job to determine if self-reschedule is needed.
        /// </summary>
        public async Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                string countQuery = @"
                SELECT COUNT(*) 
                FROM ChangeLog 
                WHERE Processed = 0 
                AND Purpose = @Purpose";

                long count = await _con.ExecuteScalarAsync<long>(countQuery, new { Purpose = DBChangeLogPurpose.CUSTOMER_PAGINATION });

                Log($"[GetPendingChangeLogCount] DB: {dbName}, Count: {count}");
                return count;
            }
        }

        /// <summary>
        /// Debug logging helper - writes to daily log file with millisecond timestamps
        /// </summary>
        private void Log(string message)
        {
            try
            {
                string logDir = @"C:\tfs\TempLakkspesialisten\DebugLogs";
                System.IO.Directory.CreateDirectory(logDir);
                
                string logFile = System.IO.Path.Combine(logDir, $"CustomerPaginationProcessor_{DateTime.Now:yyyy-MM-dd}.log");
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}";
                
                System.IO.File.AppendAllText(logFile, logEntry);
            }
            catch
            {
                // Silently fail - don't break processing for logging errors
            }
        }
    }
}
