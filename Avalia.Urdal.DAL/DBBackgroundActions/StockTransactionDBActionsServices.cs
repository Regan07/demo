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
        public async Task AddStockTransaction(string dbName, string connectionStringId, int productId, DateTime dateTime)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@date", dateTime);
                parameters.Add("@productId", productId);
                string queryToUpdate = @"INSERT INTO StockTransaction (date, productId)
                    SELECT @date, @productId
                        WHERE NOT EXISTS (
                            SELECT 1 FROM StockTransaction WHERE CAST(Date AS DATE) = CAST(@date AS DATE) AND ProductId = @productId
                        )";
                await _con.ExecuteAsync(queryToUpdate, parameters, commandType: CommandType.Text);

            }
        }
    }
}
