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
        string ExportOrdersAsXlsx(OrderExportFilter filter);
        void ImportOrders(string filePath);
        ProductWrapper GetProductDetails(string barCode);
        CustomerNetPrice GetCustomerNetPriceForSaleOrder(Order orderObj, int productid);
    }
}
