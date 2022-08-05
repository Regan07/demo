using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderOverviewServices
    {
        List<OrderOverview> GetOverView(int order_id);
        //List<ProductViewModel> GetView(int order_id);
        List<OrderOverview> AddOrUpdateFromProduct(List<OrderProduct> orderProducts);
        void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int orderId);
        void AdddOrUpdateFromHour(List<Hour> hours);
        void AddFromInvoiceItems(List<InvoiceItem> invoiceItems);
        //void SetOrderIndex(List<OrderOverview> orderOverviews);
        void  SetOrderIndexForNewRows(OrderOverview orderOverview);

        bool ImportFromEHFXml(int orderId, string filePath, int userId);
        void AddProductsToOrderFromEquipment(int equipmentId, int orderId, List<Product> allProducts, int userId);

        void CalculateTotalStockOfProduct(List<OrderOverview> orders);
        void HandleOrderMaterialDeletionAndAdjustStocks(List<OrderOverview> orderMaterials);
    }
}
