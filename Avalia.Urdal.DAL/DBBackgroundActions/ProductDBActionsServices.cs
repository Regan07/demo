using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Hangfire;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class ProductDBActionsServices : IProductDBActionsServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        
        public ProductDBActionsServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task ProductPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName)
        {
            // Backwards compatible wrapper: insert changelog and immediately trigger processing (legacy behavior)
            await InsertProductPaginationChangelog(recordId, tableName, dbOperationType, connectionStringId, dbName);
            await ProcessProductPaginationChangelogs(connectionStringId, dbName);
        }

        // Insert-only changelog (outbox-style). The processing is done by the scheduled Hangfire worker.
        public async Task InsertProductPaginationChangelog(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            if (dbOperationType == DBOperationTypeEnum.INSERT)
            {
                // If it is insert, set it to update since that's what the procedure expects
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            ChangeLog changeLog = new ChangeLog();
            changeLog.PrimaryKeyValue = recordId;
            changeLog.TableName = tableName;
            changeLog.OperationType = dbOperationType;
            changeLog.ChangeTimestamp = DateTime.Now;
            changeLog.Processed = false;
            changeLog.Purpose = DBChangeLogPurpose.PRODUCT_PAGINATION;

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                // insert the ChangeLog only
                string insertQuery = @"
                INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed, Purpose)
                VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed, @Purpose);";

                await _con.ExecuteAsync(insertQuery, changeLog);
            }
        }

        // Calls the stored procedure that processes pending changelogs and updates the Product pagination view
        public async Task ProcessProductPaginationChangelogs(string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            //Log($"ProcessProductPaginationChangelogs CALLED for db:{dbName} at {DateTime.Now:O}");

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                await _con.QueryAsync($"P_UpdateProductPaginationView", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                string q = "SELECT COUNT(1) FROM ChangeLog WHERE Processed = 0 AND Purpose = @Purpose";
                var count = await _con.ExecuteScalarAsync<long>(q, new { Purpose = DBChangeLogPurpose.PRODUCT_PAGINATION });
               // Log($"GetPendingChangeLogCount for Product db:{dbName} => {count} at {DateTime.Now:O}");
                return count;
            }
        }

        // Temporary file logger used to trace behavior while validating new flow
        // public void Log(string message)
        // {
        //     try
        //     {
        //         string dir = @"C:\tfs\TempLakkspesialisten\DebugLogs";
        //         if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
        //         string file = System.IO.Path.Combine(dir, $"ProductPaginationProcessor_{DateTime.Now:yyyyMMdd}.log");
        //         System.IO.File.AppendAllText(file, message + Environment.NewLine);
        //     }
        //     catch
        //     {
        //         // Swallow logging errors to avoid impacting main flow
        //     }
        // }
    }
}
