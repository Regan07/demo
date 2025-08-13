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
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class OfferDBActionsServices : IOfferDBActionsServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        
        public OfferDBActionsServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 2)]
        public async Task OfferPaginate_InsertChangeLogAndTriggerUpdateProcedure(int offerId, string tableName, char dbOperationType, string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);
            
            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                
                // Insert change log entry
                string insertLogQuery = @"INSERT INTO OfferPaginationViewChangeLog 
                                         (OfferId, TableName, OperationType, CreatedOn) 
                                         VALUES (@OfferId, @TableName, @OperationType, GETDATE())";
                
                DynamicParameters logParameters = new DynamicParameters();
                logParameters.Add("@OfferId", offerId);
                logParameters.Add("@TableName", tableName);
                logParameters.Add("@OperationType", dbOperationType);
                
                await _con.ExecuteAsync(insertLogQuery, logParameters, commandType: CommandType.Text);
                
                // Call the update procedure for incremental update
                DynamicParameters updateParameters = new DynamicParameters();
                updateParameters.Add("@OfferId", offerId);
                updateParameters.Add("@UpdateType", "incremental");
                
                await _con.QueryAsync($"P_UpdateOfferPaginationView", updateParameters, commandType: CommandType.StoredProcedure);
            }
        }

        [AutomaticRetry(Attempts = 2)]
        public async Task UpdateOfferPaginationView(string dbName, string connectionStringId, string updateType = "full")
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);
            
            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@UpdateType", updateType);
                
                await _con.QueryAsync($"P_UpdateOfferPaginationView", parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
