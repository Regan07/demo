using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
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
    public class StockTransactionDBActionsServices : IStockTransactionDBActionsServices
    {

        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public StockTransactionDBActionsServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task AddStockTransaction(string dbName, string connectionStringId, int productId, int receivedOrderId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@date", DateTime.Now);
                parameters.Add("@productId", productId);
                parameters.Add("@receivedId", receivedOrderId);
                parameters.Add("@isSnapshotUpdated", false);
                string queryToUpdate = @"INSERT INTO StockTransaction VALUES (@date, @productId, @receivedId, @isSnapshotUpdated)";
                await _con.ExecuteAsync(queryToUpdate, parameters, commandType: CommandType.Text);

            }
        }
    }
}
