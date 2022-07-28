using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInvoiceServices
    {
        Invoice CreateInvoiceFromOrderOverview(int order_id, bool include_hours_and_products, List<int> specificOrderLines, int customerId = 0);
        bool CanCreateInvoice(int order_id);
        //Invoice CreateInvoiceFromOrder(int id, bool include_hours_and_products);
        Invoice CreateAkontoInvoice(int order_id);
       // string ExportInvoiceForVisma(List<int> invoiceIds);
        //string CreateInvoiceKIDNumber(string invoiceNumber, string customerAccNo);
        string ExportToUni(List<int> invoiceIds);
        string ExportInvoicesAsExcel(MultipleIntIds ids);
    }
}
