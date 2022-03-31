using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO.Offer;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Avalia.Urdal.DAL.Offer
{
   public class OfferProcedureRepository : IOfferProcedureRepository
    {
        private IDbConnection _con;
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        public OfferProcedureRepository(IConfiguration configuration,
            ITenantProvider tenantProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            string dbName = _tenantProvider.GetDBName();
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }
        public List<OfferPaginationModel> GetList(DynamicParameters parameters)
        {
            return _con.Query<OfferPaginationModel>("P_PaginateOffers", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public int GetPaginationCount(DynamicParameters parameters)
        {
            return _con.Query<int>("P_GetOfferPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }
    }
}
