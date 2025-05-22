using Dapper;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DAL
{
    public class DBProcedureRepository
    {
        private readonly IDbConnection _con;
        private readonly IConfiguration _configuration;
        public DBProcedureRepository(
            IConfiguration configuration,
            Tenant tenant)
        {
            _configuration = configuration;
            string dbName = tenant.DBName;

            string connString = _configuration[tenant.ConnectionString];
            if (string.IsNullOrEmpty(connString))
            {
                throw new Exception("No connection string found!");
            }
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        public List<OrderOverview> GetUnSyncedOrderOverviewsForPOCostVoucherSYNC()
        {
            string sql = "SELECT * FROM OrderOverview o WHERE NOT EXISTS ( SELECT 1 FROM OrderOverviewIntegrationReference r WHERE r.OrderOverviewId = o.Id) " +
                "AND (o.Invoice_Id is null OR o.Invoice_Id = 0) AND (o.Is_Excluded is null OR o.Is_Excluded = 0) AND (o.Is_Excluded_From_Invoice is null OR o.Is_Excluded_From_Invoice = 0) AND (o.PackageId is null OR o.PackageId = 0) " +
                "AND (o.MainPackageId is null OR o.MainPackageId = 0) AND (o.Parent_Row is null OR o.Parent_Row = 0)" +
                "AND (o.Supplier_InvoiceId is null OR Supplier_InvoiceId = 0)" +
                "AND o.Id > 10083";
            var result = _con.Query<OrderOverview>(sql).ToList();
            return result;
        }


    }
}
