using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderServices
    {
        int getOrderNumber(List<Order> allRecords);
        Task<List<OrderReportResult>> GetReportResult(OrderReportRequestModel request);
        Task<List<OrderReportResult>> GetProjectReportResult(OrderReportRequestModel request);
        string GenerateReportExcel(string reportName, List<OrderReportResult> records, List<string> columns);
        string GenerateProjectReportExcel(string reportName, List<OrderReportResult> records, List<string> columns);

        Task<string> ExportOrdersAsXlsx(OrderExportFilter filter);
        Task ImportOrders(string filePath, int userId);
        Task<ProductWrapper> GetProductDetails(string barCode);
        Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Order orderObj, int productid);
    }
}
