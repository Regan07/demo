using Avalia.Urdal.DAL.Interfaces;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class AdminProcedureRepository : IAdminProcedureRepository
    {

        private readonly string _connString;
        private readonly IConfiguration _configuration;
        public AdminProcedureRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connString = _configuration.GetConnectionString("AdminConnString");
        }

        public async Task<int> UpsertOutlookEventReference(string outlookEventId, int tenantId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM OutlookEventReference WHERE OutlookEventId = @outlookEventId) 
                                BEGIN 
		                            INSERT INTO OutlookEventReference (TenantId, OutlookEventId) OUTPUT Inserted.Id VALUES (@tenantId, @outlookEventId) 
	                            END 
	                            ELSE 
		                            SELECT OutlookEventReference.Id FROM OutlookEventReference WHERE OutlookEventId = @outlookEventId 
	                            END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@tenantId", tenantId);
                parameters.Add("@outlookEventId", outlookEventId);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }
    }
}
