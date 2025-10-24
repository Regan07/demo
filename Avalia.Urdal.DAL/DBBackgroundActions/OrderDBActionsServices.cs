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
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class OrderDBActionsServices : IOrderDBActionsServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public OrderDBActionsServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task UpdateProjectStatusWhenOrderStatusIsUpdated(string dbName, string connectionStringId, int orderId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                string queryToSelectOrderMeta = @"SELECT 
                                                    [Order].Project_Id, 
                                                    [Order].Status, 
                                                    OSL.SetProjectStatus, 
                                                    OSL.ProjectStatusId 
                                                FROM 
                                                    [Order] 
                                                LEFT JOIN 
                                                    [OrderStatusList] OSL 
                                                ON 
                                                    OSL.Id = [Order].Status 
                                                WHERE 
                                                    [Order].Id = @orderId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@orderId", orderId);

                var orderInfo = await _con.QueryAsync<OrderMetaModel>(queryToSelectOrderMeta, parameters, commandType: CommandType.Text);

                var orderMeta = orderInfo.FirstOrDefault();

                // Perform update to this Project status!
                if (orderMeta != null && orderMeta.Project_Id != 0 && orderMeta.SetProjectStatus == true)
                {
                    DynamicParameters parameters1 = new DynamicParameters();
                    parameters1.Add("@projectId", orderMeta.Project_Id);
                    parameters1.Add("@statusId", orderMeta.ProjectStatusId);
                    string queryToUpdate = @"UPDATE [Project] SET [Status] = @statusId WHERE Id = @projectId";
                    await _con.ExecuteAsync(queryToUpdate, parameters1, commandType: CommandType.Text);
                }
            }
        }

        [AutomaticRetry(Attempts = 2)]
        public async Task UpdateWRepOrderTotals(string dbName, string connectionStringId, int orderId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);
            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);
                await _con.QueryAsync($"P_CollectOrderTotals", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task OrderPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            if(dbOperationType == DBOperationTypeEnum.INSERT)
            {
                //if it is insert , set it to update, since that is what is handled in the procedure
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            ChangeLog changeLog = new ChangeLog();
            changeLog.PrimaryKeyValue = recordId;
            changeLog.TableName = tableName;

            //Check if dboperationtype is "I", and change it to "U"
            if(dbOperationType == DBOperationTypeEnum.INSERT)
            {
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            changeLog.OperationType = dbOperationType;
            changeLog.ChangeTimestamp = DateTime.Now;
            changeLog.Processed = false;
            changeLog.Purpose = DBChangeLogPurpose.ORDER_PAGINATION;

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                //insert the ChangeLog
                string insertQuery = @"
                INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed, Purpose)
                VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed, @Purpose);";

                await _con.ExecuteAsync(insertQuery, changeLog);

                //trigger the procedure to update view table
                await _con.QueryAsync($"P_UpdateOrderPaginationView", commandType: CommandType.StoredProcedure);
            }
        }

        [AutomaticRetry(Attempts = 2)]
        public async Task OrderPaginate_BatchInsertAndUpdate(System.Collections.Generic.List<(int recordId, string tableName, char operationType)> changes, string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                await _con.OpenAsync();

                // NO TRANSACTION - to avoid deadlocks
                // Insert all changelog entries individually (same as original single-insert behavior)
                foreach (var change in changes)
                {
                    var dbOperationType = change.operationType;

                    // If it is insert, set it to update, since that is what is handled in the procedure
                    if (dbOperationType == DBOperationTypeEnum.INSERT)
                    {
                        dbOperationType = DBOperationTypeEnum.UPDATE;
                    }

                    ChangeLog changeLog = new ChangeLog();
                    changeLog.PrimaryKeyValue = change.recordId;
                    changeLog.TableName = change.tableName;
                    changeLog.OperationType = dbOperationType;
                    changeLog.ChangeTimestamp = DateTime.Now;
                    changeLog.Processed = false;
                    changeLog.Purpose = DBChangeLogPurpose.ORDER_PAGINATION;

                    string insertQuery = @"
                        INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed, Purpose)
                        VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed, @Purpose);";

                    // Execute without transaction to avoid deadlocks
                    await _con.ExecuteAsync(insertQuery, changeLog);
                }

                // Execute the update procedure ONCE for all changes
                // No transaction - matches original behavior
                await _con.QueryAsync($"P_UpdateOrderPaginationView", commandType: CommandType.StoredProcedure, commandTimeout: 300);
            }
        }

        /// <summary>
        /// Inserts a single changelog entry for OrderPagination processing.
        /// Does NOT call the stored procedure - that happens in background job for batching.
        /// </summary>
        public async Task InsertOrderPaginationChangelog(
            int recordId, 
            string tableName, 
            char dbOperationType, 
            string connectionStringId, 
            string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            // If it is insert, set it to update, since that is what is handled in the procedure
            if (dbOperationType == DBOperationTypeEnum.INSERT)
            {
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            ChangeLog changeLog = new ChangeLog
            {
                PrimaryKeyValue = recordId,
                TableName = tableName,
                OperationType = dbOperationType,
                ChangeTimestamp = DateTime.Now,
                Processed = false,
                Purpose = DBChangeLogPurpose.ORDER_PAGINATION
            };

            using (var _con = new SqlConnection(connString))
            {
                await _con.OpenAsync();
                
                string insertQuery = @"
                    INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed, Purpose)
                    VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed, @Purpose);";
                
                await _con.ExecuteAsync(insertQuery, changeLog);
            }
        }

        /// <summary>
        /// Processes all unprocessed OrderPagination changelogs by calling the stored procedure.
        /// The stored procedure reads from ChangeLog table where Processed = 0 and Purpose = ORDER_PAGINATION.
        /// </summary>
        [AutomaticRetry(Attempts = 2)]
        public async Task ProcessOrderPaginationChangelogs(string connectionStringId, string dbName)
        {
            Log($"ProcessOrderPaginationChangelogs CALLED for DB: {dbName}");
            
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                await _con.OpenAsync();
                
                Log($"Calling P_UpdateOrderPaginationView for DB: {dbName}");
                
                // Stored procedure should process all unprocessed changelogs and mark them as processed
                await _con.QueryAsync("P_UpdateOrderPaginationView", commandType: CommandType.StoredProcedure, commandTimeout: 300);
                
                Log($"P_UpdateOrderPaginationView COMPLETED for DB: {dbName}");
            }
        }

        /// <summary>
        /// Returns the count of unprocessed OrderPagination changelogs.
        /// Used to determine if more work exists after processing a batch.
        /// </summary>
        public async Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                await _con.OpenAsync();
                
                var count = await _con.ExecuteScalarAsync<long>(
                    "SELECT COUNT(1) FROM ChangeLog WHERE Processed = 0 AND Purpose = @Purpose",
                    new { Purpose = DBChangeLogPurpose.ORDER_PAGINATION });
                
                Log($"GetPendingChangeLogCount for DB: {dbName} - Count: {count}");
                
                return count;
            }
        }

        private void Log(string message)
        {
            try
            {
                string logDirectory = @"C:\tfs\TempLakkspesialisten\DebugLogs";
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                string logFile = Path.Combine(logDirectory, $"OrderPaginationProcessor_{DateTime.Now:yyyy-MM-dd}.log");
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}";
                
                File.AppendAllText(logFile, logEntry);
            }
            catch
            {
                // Ignore logging errors - don't let logging break the application
            }
        }

        public class OrderMetaModel
        {
            public int Project_Id { get; set; }
            public int? Status { get; set; }
            public bool? SetProjectStatus { get; set; }
            public int? ProjectStatusId { get; set; }
        }
    }
}
