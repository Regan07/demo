using Avalia.Urdal.DTO.Charts;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Avalia.Urdal.DAL.AllChartsDAL
{
    public class AllChartsProcedureRepository: IAllChartsProcedureRepository
    {
        private IDbConnection _con;
        private readonly IConfiguration _configuration;
        public AllChartsProcedureRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnString"));
        }

        public List<OrdersCost_Vs_Earning_Chart> GetOrdersCost_Vs_Earning_Chart(int orderId,int year)
        {
          
            //TODO : After test, following query will convert in proc
            string query = @"SET NOCOUNT ON;    
                 SELECT     
                 sum(OrderOverview.Cost) as Cost,    
                 sum( OrderOverview.DB) as Earning  ,  
                 Month(Invoice.Invoice_Date) as InvoiceMonth,
                 1 as RecordType
                 FROM OrderOverview     
                 inner JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id     
  
                 where   OrderOverview.Number is not null and Year(Invoice.Invoice_Date)=@Year  #queryWithOrderId 
                 group by  Month(Invoice.Invoice_Date) 

                 union all

                 SELECT     
                 sum(OrderOverview.Cost) as Cost,    
                 sum( OrderOverview.DB) as Earning  ,  
                 Month(Invoice.Invoice_Date) as InvoiceMonth,
                 0 as RecordType
                 FROM OrderOverview     
                 inner JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id    
  
                 where OrderOverview.Number is  null  and Year(Invoice.Invoice_Date)=@Year #queryWithOrderId     
                 group by  Month(Invoice.Invoice_Date)";

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Year", year);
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
    }
}
