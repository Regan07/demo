using DigitoolService.Lib.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigitoolService.Lib.DAL.AdminModels;
using Dapper;

namespace DigitoolService.Lib.DAL
{
    public class TenantDBRepository<T> : ITenantDBRepository<T> where T : class
    {
        private readonly IDbConnection _con;
        public TenantDBRepository(string connString)
        {
            _con = new SqlConnection(connString);
        }

        public IEnumerable<Tenant> GetAllTenants()
        {
            return _con.Query<Tenant>("SELECT * FROM Tenant");
        }
    }
}
