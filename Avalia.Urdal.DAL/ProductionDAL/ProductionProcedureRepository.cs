using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ProductionDAL
{
    public class ProductionProcedureRepository : IProductionProcedureRepository
    {
        private readonly IDbConnection _con;
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public ProductionProcedureRepository(IConfiguration configuration,
            ITenantProvider tenantProvider,
            IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;

            _connectionStringProvider = connectionStringProvider;
            string connectionStringId = _tenantProvider.GetConnectionStringId();

            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            string dbName = _tenantProvider.GetDBName();
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        public List<ProductSimplifiedModel> SearchProducts(string term, bool searchAll, bool isProduct, bool only_active)
        {
            StringBuilder query = new StringBuilder();
            query.Append("SELECT TOP(50) Product.Id, Product.Number, Product.Name, UnitId, P_Unit.Name AS Unit_Name, Product.Operation_Type, Product.IsPackage, Product.IsActive, Product.BatchRequired, Workflow.Is_Generate_WIN");
            query.Append(" From [dbo].Product");
            query.Append(" LEFT JOIN ProductWorkFlow AS Workflow ON Product.Workflow_Id = Workflow.Id");
            query.Append(" LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id");
            query.Append($" Where (Product.Number LIKE '%' + '{term}' + '%'");
            query.Append($" OR CONCAT(Product.Number, ' ', Product.Name) LIKE '%' + '{term}' + '%'");
            query.Append($" OR Product.Name LIKE '%' + '{term}' + '%' )");
            if (!searchAll)
            {
                if (isProduct)
                {
                    query.Append(" AND Product.IsPackage = 0");
                    // query.Append(" AND Product.Is_Product = 1");
                }
                else
                {
                    query.Append(" AND Product.IsPackage = 1");
                    // query.Append(" AND Product.Is_Product = 0");
                }
            }
            if (only_active)
            {
                query.Append(" AND Product.IsActive = 1");
            }
            query.Append(" ORDER BY Number");

            if (_con.State == ConnectionState.Closed)
                _con.Open();
            var packageDetails = _con.Query<ProductSimplifiedModel>(query.ToString()).ToList();
            return packageDetails;
        }

        public List<ProductSimplifiedModel> GetProductsInvolvedInProductionOrder(int orderId)
        {
            StringBuilder query = new StringBuilder();
            query.Append("SELECT Product.Id, Product.Number, Product.Name, UnitId, P_Unit.Name AS Unit_Name, Product.Operation_Type, Product.IsPackage, Product.IsActive");
            query.Append(" From[dbo].Product");
            query.Append(" LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id");
            query.Append($" Where Product.Id IN(Select ProductionOrderItem.Product_Id FROM ProductionOrderItem WHERE ProductionOrderItem.Order_Id = {orderId})");
            query.Append(" OR");
            query.Append($" Product.Id IN (Select ReturnProductionItem.Product_Id FROM ReturnProductionItem WHERE ReturnProductionItem.ReturnProduction_Id IN (Select ReturnProduction.Id from ReturnProduction Where ReturnProduction.Order_Id = {orderId}))");

            if (_con.State == ConnectionState.Closed)
                _con.Open();
            var products = _con.Query<ProductSimplifiedModel>(query.ToString()).ToList();
            return products;
        }
    }
}
