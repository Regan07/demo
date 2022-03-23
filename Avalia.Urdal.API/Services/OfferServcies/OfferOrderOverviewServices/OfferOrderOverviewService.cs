using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.OfferServcies.OfferOrderOverviewServices
{
    public class OfferOrderOverviewService : IOfferOrderOverviewService
    {
        public void AdddOrUpdateFromHour(List<Hour> hours)
        {
            throw new NotImplementedException();
        }

        public void AddFromInvoiceItems(List<InvoiceItem> invoiceItems)
        {
            throw new NotImplementedException();
        }

        public void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int orderId)
        {
            throw new NotImplementedException();
        }

        public void AddOrUpdateFromProduct(List<OfferProduct> orderProducts)
        {
            throw new NotImplementedException();
        }

        public List<OfferOrderOverview> GetOverView(int order_id)
        {
            throw new NotImplementedException();
        }

        public bool ImportFromEHFXml(int orderId, string filePath, int userId)
        {
            throw new NotImplementedException();
        }

        public void SetOrderIndexForNewRows(OfferOrderOverview orderOverview)
        {
            throw new NotImplementedException();
        }
    }
}
