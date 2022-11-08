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
        Task<IEnumerable<OrderOverview>> GetOverView(int order_id);
        //List<ProductViewModel> GetView(int order_id);
        Task<List<OrderOverview>> AddOrUpdateFromProduct(List<OrderProduct> orderProducts);
        Task<bool> UpdateOverViewItems(int orderId, int equipmentId, bool isFromEquipmentRental);
        void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int orderId);
        void AdddOrUpdateFromHour(List<Hour> hours);
        void AddFromInvoiceItems(Invoice invoiceObj, List<InvoiceItem> invoiceItems);
        //void SetOrderIndex(List<OrderOverview> orderOverviews);
        Task SetOrderIndexForNewRows(OrderOverview orderOverview);

        Task<bool> ImportFromEHFXml(int orderId, string filePath, int userId);
       
        void CalculateTotalStockOfProduct(List<OrderOverview> orders);
        void HandleOrderMaterialDeletionAndAdjustStocks(List<OrderOverview> orderMaterials);
        void AddProductsToOrderFromEquipment(int equipmentId, int orderId, List<Product> allProducts, int userId, bool isFromEquipmentRental = false);

        Task<PackingList> SavePackingList(int orderId, List<PackingListSaveModel> models);

        Task<bool> CopyOrderOverviewsToNewOrder(Order parentOrder, Order newOrder);

        OrderOverview DoAllSummingForOrderOverview(OrderOverview orderOverview);
    }
}
