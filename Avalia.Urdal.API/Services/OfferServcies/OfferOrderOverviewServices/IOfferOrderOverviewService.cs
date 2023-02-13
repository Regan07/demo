using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Offer;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.OfferServcies.OfferOrderOverviewServices
{
    public interface IOfferOrderOverviewService
    {
        Task<IEnumerable<OfferOrderOverview>> GetOverView(int offer_id);
        //List<ProductViewModel> GetView(int order_id);
        Task AddOrUpdateFromProduct(List<OfferProduct> orderProducts);
        void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int offer_id);
        void AdddOrUpdateFromHour(List<Hour> hours);
        void AddFromInvoiceItems(List<InvoiceItem> invoiceItems);
        //void SetOrderIndex(List<OrderOverview> orderOverviews);
        Task SetOrderIndexForNewRows(OfferOrderOverview orderOverview);
        bool ImportFromEHFXml(int offer_id, string filePath, int userId);
        List<OfferOrderOverviewViewModel> GetOrderOverviewView(DynamicParameters parameters);
        Task AddProductsToOfferFromEquipment(int equipmentId, int offerId, int userId);
    }
}
