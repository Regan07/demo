using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferServices
    {
        Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts, bool copyImages);
        Task<Offer> CreateOfferFromOrder(int orderId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts, bool copyImages);
        Task<List<Offer>> CopyOffers(List<int> offerIds, int nextOfferNumber);
        Task<List<OrderReportResult>> GetReportResult(ReportsOfferRequestModel request);
        string GenerateReportExcel(string reportName, List<OrderReportResult> records, List<string> columns);
    }
}
