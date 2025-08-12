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
    }
}
