using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.OfferServcies.OfferOrderOverviewServices
{
    public interface IOfferOrderOverviewService
    {
        List<OfferOrderOverview> GetOverView(int order_id);
        //List<ProductViewModel> GetView(int order_id);
        void AddOrUpdateFromProduct(List<OfferProduct> orderProducts);
        void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int orderId);
        void AdddOrUpdateFromHour(List<Hour> hours);
        void AddFromInvoiceItems(List<InvoiceItem> invoiceItems);
        //void SetOrderIndex(List<OrderOverview> orderOverviews);
        void SetOrderIndexForNewRows(OfferOrderOverview orderOverview);

        bool ImportFromEHFXml(int orderId, string filePath, int userId);
    }
}
