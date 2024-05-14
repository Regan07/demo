using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Charts;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Avalia.Urdal.DAL.AllChartsDAL
{
    public class AllChartsProcedureRepository : IAllChartsProcedureRepository
    {
        private readonly IDbConnection _con;
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public AllChartsProcedureRepository(IConfiguration configuration,
            ITenantProvider tenantProvider,
            IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;

            _connectionStringProvider = connectionStringProvider;

            var connectionStringId = _tenantProvider.GetConnectionStringId();

            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            string dbName = _tenantProvider.GetDBName();
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        public List<OrdersCost_Vs_Earning_Chart> GetOrdersCost_Vs_Earning_ChartByMonth(int orderId)
        {

            //TODO : After test, following query will convert in proc
            string query = @"SET NOCOUNT ON;    
                 SELECT     
                 sum(OrderOverview.Cost) as Cost,    
                    SUM(OrderOverview.Sum_Ex_Vat) AS Sum_Ex_Vat,
                 ( sum( OrderOverview.Sum_Ex_Vat)- sum(OrderOverview.Cost)  )  as Earning  ,  
                 Month(OrderOverview.Created_On) as InvoiceMonth,
                 1 as RecordType
                 FROM OrderOverview     
                -- inner JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id     
  
                 where  isnull(Is_Hour_Or_UsedProduct,0)!=1 and (Parent_Row is null or Parent_Row = 0)   #queryWithOrderId 
                 group by  Month(OrderOverview.Created_On) 

                 union all

                 SELECT     
                 sum(OrderOverview.Cost) as Cost,  
                SUM(OrderOverview.Sum_Ex_Vat) AS Sum_Ex_Vat,
                  ( sum( OrderOverview.Sum_Ex_Vat)- sum(OrderOverview.Cost)  )  as Earning  ,  
                 Month(OrderOverview.Created_On) as InvoiceMonth,
                 0 as RecordType
                 FROM OrderOverview     
                 --inner JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id    
  
                 where    Is_Hour_Or_UsedProduct=1 and (Parent_Row is null or Parent_Row = 0)   #queryWithOrderId     
                 group by  Month(OrderOverview.Created_On)";

            DynamicParameters parameters = new DynamicParameters();
            //  parameters.Add("@Year", year);
            if (orderId > 0)
            {
                query = query.Replace("#queryWithOrderId", " and  OrderOverview.Order_Id = @order_id ");
                parameters.Add("@order_id", orderId);
            }
            else
            {
                query = query.Replace("#queryWithOrderId", " ");
            }

            return _con.Query<OrdersCost_Vs_Earning_Chart>(query, parameters, commandType: CommandType.Text).ToList();
        }

        public List<OrdersCost_Vs_Earning_Chart> GetOrdersCost_Vs_Earning_ChartByQuater(int orderId)
        {

            //TODO : After test, following query will convert in proc
            string query = @"SET NOCOUNT ON;    
                 SELECT     
                 sum(OrderOverview.Cost) as Cost,    
                 ( sum( OrderOverview.Sum_Ex_Vat)- sum(OrderOverview.Cost)  )  as Earning,  
                   CASE
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (1, 2, 3) THEN 1
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (4, 5, 6) THEN 2
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (7, 8, 9) THEN 3
                        ELSE 4
                    END AS InvoiceMonth,
                 1 as RecordType
                 FROM OrderOverview     
                -- inner JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id     
  
                 where  isnull(Is_Hour_Or_UsedProduct,0)!=1 and (Parent_Row is null or Parent_Row = 0) and OrderOverview.Sum_Ex_Vat>0   #queryWithOrderId 
                 GROUP BY
                    CASE
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (1, 2, 3) THEN 1
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (4, 5, 6) THEN 2
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (7, 8, 9) THEN 3
                        ELSE 4
                    END

                 union all

                 SELECT     
                 sum(OrderOverview.Cost) as Cost,    
                  ( sum( OrderOverview.Sum_Ex_Vat)- sum(OrderOverview.Cost)  )  as Earning  ,  
                 CASE
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (1, 2, 3) THEN 1
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (4, 5, 6) THEN 2
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (7, 8, 9) THEN 3
                        ELSE 4
                    END AS InvoiceMonth,
                 0 as RecordType
                 FROM OrderOverview     
                 --inner JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id    
  
                 where    Is_Hour_Or_UsedProduct=1 and (Parent_Row is null or Parent_Row = 0) and OrderOverview.Sum_Ex_Vat>0   #queryWithOrderId     
                 GROUP BY
                    CASE
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (1, 2, 3) THEN 1
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (4, 5, 6) THEN 2
                        WHEN DATEPART(QUARTER, OrderOverview.Created_On) IN (7, 8, 9) THEN 3
                        ELSE 4
                    END";

            DynamicParameters parameters = new DynamicParameters();
            //  parameters.Add("@Year", year);
            if (orderId > 0)
            {
                query = query.Replace("#queryWithOrderId", " and  OrderOverview.Order_Id = @order_id ");
                parameters.Add("@order_id", orderId);
            }
            else
            {
                query = query.Replace("#queryWithOrderId", " ");
            }

            return _con.Query<OrdersCost_Vs_Earning_Chart>(query, parameters, commandType: CommandType.Text).ToList();
        }

        public List<SalePerformanceModel> GetSalePerformanceChartData()
        {

            //TODO : After test, following query will convert in proc
            string query = @"SELECT Top(10)   [Product_Id],
                      SUM(Cost) as Sale,
	                  prd.Name,
	                  Month(inv.CreatedOn) as InvoiceMonth
      
                  FROM  [InvoiceItem] as invItem
                  inner join Invoice as inv on inv.Id=invItem.Invoice_Id and Month(inv.CreatedOn) is not null and  Year(inv.CreatedOn)=Year(getdate())
                  inner join 

                  Product as prd on prd.Id=invItem.Product_Id
                  and [Product_Id] is not null
                  group by [Product_Id] , prd.Name,Month(inv.CreatedOn)";

            DynamicParameters parameters = new DynamicParameters();

            return _con.Query<SalePerformanceModel>(query, parameters, commandType: CommandType.Text).ToList();
        }
        public List<DashboardSaleModel> GetDashboardSaleData(List<string> Actions)
        {
            if(Actions == null || Actions.Count == 0)
            {
                return new List<DashboardSaleModel>();
            }

            string query = "";

            List<string> widgetQueries = new List<string>();

            if (Actions.Contains("thisYearSale"))
            {
                widgetQueries.Add(@"
                    SELECT 	ISNULL(SUM(Total_Sum), 0) AS TotalValue,
	                    'thisYearSale' AS RecordType FROM  [Invoice] AS inv
	                    WHERE 
		                    YEAR(inv.Invoice_Date) = Year(GETDATE()) ");
            }

            if (Actions.Contains("thisMonthSale"))
            {
                widgetQueries.Add(@"
                    SELECT ISNULL(SUM(Total_Sum), 0) AS TotalValue,		  
	                    'thisMonthSale' AS RecordType  FROM  [Invoice] AS inv
                        WHERE 
		                    MONTH(inv.Invoice_Date) = MONTH(GETDATE()) AND YEAR(inv.Invoice_Date) = Year(GETDATE()) ");
            }

            if (Actions.Contains("offerSumInThisMonth"))
            {
                widgetQueries.Add(@"
                    SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    'offerSumInThisMonth' AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE MONTH(Offer.StartDate) = MONTH(GETDATE()) AND YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status != 5) ");
            }

            if (Actions.Contains("acceptedOfferSumInThisMonth"))
            {
                widgetQueries.Add(@"
                    SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    'acceptedOfferSumInThisMonth' AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE MONTH(Offer.StartDate) = MONTH(GETDATE()) AND YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status = 4) ");
            }

            if (Actions.Contains("offerSumInThisYear"))
            {
                widgetQueries.Add(@"
                    SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    'offerSumInThisYear' AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status != 5) ");
            }

            if (Actions.Contains("acceptedOfferSumInThisYear"))
            {
                widgetQueries.Add(@"
                     SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    'acceptedOfferSumInThisYear' AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status = 4) ");
            }

            if (Actions.Contains("totalOfferThisMonth"))
            {
                widgetQueries.Add(@"
                   SELECT COUNT(*) AS TotalValue,
                           'totalOfferThisMonth' AS RecordType FROM [Offer] AS inv
                                WHERE Created_On >= DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0) AND Created_On < DATEADD(month, DATEDIFF(month, 0, GETDATE()) +1, 0) ");
            }

            if (Actions.Contains("totalOfferThisYear"))
            {
                widgetQueries.Add(@"
                   SELECT COUNT(*) AS TotalValue,
                           'totalOfferThisYear' AS RecordType FROM [Offer]  AS inv
                                WHERE Created_On >= DATEADD(year, DATEDIFF(year, 0, GETDATE()), 0) AND Created_On < DATEADD(year, DATEDIFF(year, 0, GETDATE()) + 1, 0) ");
            }

            if (Actions.Contains("totalOfferValueThisMonth"))
            {
                widgetQueries.Add(@"
                   SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    'totalOfferValueThisMonth' AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE MONTH(Offer.Created_On) = MONTH(GETDATE()) AND YEAR(Offer.Created_On) = Year(GETDATE())) ");
            }

            if (Actions.Contains("totalOfferValueThisYear"))
            {
                widgetQueries.Add(@"
                   SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    'totalOfferValueThisYear' AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE YEAR(Offer.Created_On) = Year(GETDATE())) ");
            }

            if(widgetQueries == null || widgetQueries.Count == 0)
            {
                return new List<DashboardSaleModel>();
            }

            query = string.Join(" UNION ALL ", widgetQueries);

            DynamicParameters parameters = new DynamicParameters();

            return _con.Query<DashboardSaleModel>(query, parameters, commandType: CommandType.Text).ToList();
        }

        public List<DashboardSaleModel> GetPcKasseDashboardModel()
        {
            string query = @"
                    SELECT 	ISNULL(SUM(Grand_Total), 0) AS TotalValue,
	                    1 AS RecordType FROM  [Invoice] AS inv
	                    WHERE 
		                    YEAR(inv.CreatedOn) = Year(GETDATE()) UNION ALL
                  
                    SELECT ISNULL(SUM(Grand_Total), 0) AS TotalValue,		  
	                    2 AS RecordType  FROM  [Invoice] AS inv
                        WHERE 
		                    MONTH(inv.CreatedOn) = MONTH(GETDATE()) AND YEAR(inv.CreatedOn) = Year(GETDATE()) UNION ALL
                
                    SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    3 AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE MONTH(Offer.StartDate) = MONTH(GETDATE()) AND YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status != 5) UNION ALL
                    
                    SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    4 AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE MONTH(Offer.StartDate) = MONTH(GETDATE()) AND YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status = 4) UNION ALL

                    SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    5 AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status != 5)  UNION ALL
                
                    SELECT  ISNULL(SUM(Sum_Ex_Vat), 0) AS TotalValue,
	                    6 AS RecordType FROM  [OfferOrderOverview] AS inv
		                    WHERE 
			                    Offer_Id in (SELECT Id FROM Offer 
				                    WHERE YEAR(Offer.StartDate) = Year(GETDATE()) AND Offer.Status = 4)";

            DynamicParameters parameters = new DynamicParameters();

            return _con.Query<DashboardSaleModel>(query, parameters, commandType: CommandType.Text).ToList();
        }

        public List<LeadAndStatusChartItem> GetLeadsChartDataForUserAndAdmin(UserFilter filter)
        {

            //TODO : After test, following query will convert in proc
            string query = @"Select 
	                    CASE 
		                    WHEN [Lead].Responsible IS NULL OR [Lead].Responsible = 0 THEN -1 
	                    ELSE [Lead].Responsible 
	                    END AS Responsible,
	                    [Lead].[Status],
	                    CASE 
		                    WHEN [Lead].Responsible IS NULL OR [Lead].Responsible = 0 THEN 'TILGJENGELIG'
	                    ELSE [User].Name
	                    END AS ResponsibleName,
                        [User].IsSystemUser as IsSystemUser,
	                    LeadStatus.Name as LeadStatusName,
	                    LeadStatus.Color as LeadStatusColor
                    from [Lead]
                    Left join [User] On [User].Id = [Lead].Responsible
                    Left join LeadStatus ON LeadStatus.Id = [Lead].Status
                    Where 
                        (IsSystemUser is null or IsSystemUser = 0)
                    AND
                    (@userIds = '' OR ([Lead].Responsible IN (SELECT value FROM OPENJSON(@userIds))))";

            DynamicParameters parameters = new DynamicParameters();
            var userIds = string.Empty;
            if (filter.UserIds != null && filter.UserIds.Count > 0)
            {
                userIds = JsonConvert.SerializeObject(filter.UserIds);
            }
            parameters.Add("@userIds", userIds);

            return _con.Query<LeadAndStatusChartItem>(query, parameters, commandType: CommandType.Text).ToList();
        }
    }
}
