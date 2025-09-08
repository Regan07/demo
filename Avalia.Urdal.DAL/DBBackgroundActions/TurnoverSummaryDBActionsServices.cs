using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using Hangfire;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class TurnoverSummaryDBActionsServices : ITurnoverSummaryDBActionsServices
    {
        private readonly IConnectionStringProvider _connectionStringProvider;

        public TurnoverSummaryDBActionsServices(IConnectionStringProvider connectionStringProvider)
        {
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task CreateOrUpdateTurnoverSummary(string dbName, string connectionStringId, int invoiceId)
        {
            try
            {
                var connectionString = _connectionStringProvider.GetConnectionString(connectionStringId);
                connectionString = string.Format(connectionString, dbName);
                using (var _con = new SqlConnection(connectionString))
                {
                    _con.Open();
                    var sql = @"EXEC UpdateInvoiceTurnoverSummaryForInvoice @InvoiceId";
                    await _con.ExecuteAsync(sql, new { InvoiceId = invoiceId });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // [AutomaticRetry(Attempts = 1)]
        // public async Task DeleteTurnoverSummary(string dbName, string connectionStringId, int invoiceId)
        // {
        //     try
        //     {
        //         var connectionString = _connectionStringProvider.GetConnectionString(connectionStringId);
        //         connectionString = string.Format(connectionString, dbName);
        //         using (var _con = new SqlConnection(connectionString))
        //         {
        //             _con.Open();
        //             var sql = @"DELETE FROM InvoiceTurnoverSummary WHERE InvoiceId = @InvoiceId";
        //             await _con.ExecuteAsync(sql, new { InvoiceId = invoiceId });
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         throw;
        //     }
        // }
    }
}
