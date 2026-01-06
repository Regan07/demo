using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IStockServices
    {
        Task<List<StockWrapper>> GetStockIndex(StockListFilter filter, List<StockPaginationResult> procedureStocks);
        Task<List<OpenOrder>> GetOpenOrders(int productId);
        Task<InventoryResponseModel> InventoryReportData(InventoryRequestModel requestModel);
        Task<List<ProductUsageResponse>> GetProductUsageData(ProductUsageReportRequestModel reportRequestModel);
        Task<string> ExportTurnoverData(InventoryRequestModel model);
        Task<List<WarehouseOrderItem>> UpdateStockAndAddItems(int orderId, List<WarehouseOrderItemSaveModel> orderItems, bool isFromPWA, bool isNewProduct, bool orderItemCostUpdated = false);
        Task<string> ExportMonthUsageData(ProductUsageReportRequestModel reportRequestModel);
        Task<bool> QuickChangeLocationOnStock(WarehouseOrder warehouseOrder, QuickLocationChange locationChange);
        Task<bool> CreateInitialStockForProduct(InitialStockWrapper initialStock);
        Task<List<ProductInStockModel>> GetProductStock(int product_id, int? warehouse_id, int? location_id, int order_id, int orderoverview_id);
        Task<List<ProductInStockModel>> GetLocationByOverview(int product_id, int warehouse_id, int order_id, int orderoverview_id, string search_term = "", bool forpwa = false, int existing_location_id = 0);
        Task<List<PackageProductWithSupplierName>> GetProductsForBackOrder(List<int> supplierIds, int warehouseid);
        Task ReverseReceivedQtyFromSupplierOrder(int receivedId);
        Task<bool> TransferOrderToMyWarehouse(TransferToOwnWarehouse payload);
        Task<List<StockWrapper>> GetStockDataForProducts(StockListFilter paginationRequest);
        decimal GetOnCustomerStockValuePerProduct(int productId, IEnumerable<DTO_OrderOverviewSimplifiedModelForLowStock> orderMaterials);
        Task<List<PackageProductWithSupplierName>> GetLowStockProposalData(List<int> supplierIds, int warehouseId);
        string ConstructLowStockProposalXlsx(List<PackageProductWithSupplierName> lowStockProposal);
        // Task<bool> UpdateAvailableQtyOnExistingProducts(List<int> productId, List<Product> products);
        // bool checkIsProductionOrder(List<Order> orders, OrderOverview material);
    }
}
