using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferServices
    {
        Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts, bool copyImages, bool copyChecklists);
        Task<Offer> CreateOfferFromOrder(int orderId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts, bool copyImages, bool copyChecklists);
        Task<List<Offer>> CopyOffers(List<int> offerIds, int nextOfferNumber);
        string GenerateReportExcel(string reportName, IEnumerable<ReportResultOffer> records, List<string> columns);
    }
}
