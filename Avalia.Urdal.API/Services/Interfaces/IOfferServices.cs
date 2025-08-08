using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferServices
    {

        Task<string> GetOfferMailBody(int number, int customerId, OfferOpenApiLink offerOpenApiLink, bool forApproval, bool fromOrder);
        Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber, CopySubModuleRecordsSelect copySubModuleRecordsSelect);
        Task<Offer> CreateOfferFromOrder(int orderId, int nextOrderNumber, CopySubModuleRecordsSelect copySubModuleRecordsSelect);
        Task CopyOffers(CopyOfferModel model);
        Task<string> GenerateReportExcel(string reportName, IEnumerable<ReportResultOffer> records, List<string> columns);
        Task<string> GenerateExcelReportPerProduct(string reportName, List<OfferPerProdctReportViewModel> records, ReportsOfferRequestModel filter);
        Task addHistory(Offer obj, string comments = null, string receipents = null, string mailId = null, bool isfollowup = false, int? templateId = 0, string offerHistoryType = "");
        Task<string> GetOfferEquipmentDescriptionContent(int offer_id, int equipmentId);
        Task<string> GenerateOfferPdfWithContent(Offer obj, string htmlContent);
    }
}
