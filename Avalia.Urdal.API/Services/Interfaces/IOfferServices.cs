using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferServices
    {
        Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber, CopySubModuleRecordsSelect copySubModuleRecordsSelect);
        Task<Offer> CreateOfferFromOrder(int orderId, int nextOrderNumber, CopySubModuleRecordsSelect copySubModuleRecordsSelect);
        Task CopyOffers(CopyOfferModel model);
        Task<string> GenerateReportExcel(string reportName, IEnumerable<ReportResultOffer> records, List<string> columns);
        Task<string> GenerateExcelReportPerProduct(string reportName, List<OfferPerProdctReportViewModel> records, ReportsOfferRequestModel filter);
    }
}
