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
        public OfferProcedureRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnString"));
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
