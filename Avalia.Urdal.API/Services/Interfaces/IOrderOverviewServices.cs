using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderOverviewServices
    {
        /// <summary>
        /// Updates the position of an order overview item via drag and drop.
        /// Handles parent-child relationships, package contents, and order index updates.
        /// </summary>
        Task<bool> UpdateOrderOverviewPosition(int orderId, UpdateOrderOverviewPositionDto payload);
        Task<IEnumerable<OrderOverview>> GetOverView(int order_id);

        Task<ProductWarehouseLocation> GetProductDefaultWarehouseAndLocation(IEnumerable<ProductWarehouseLocation> allProductWarehouseLocations, IEnumerable<Warehouse> allWarehouses, IEnumerable<WarehouseLocation> allWarehouseLocations, int productId);

        //List<ProductViewModel> GetView(int order_id);
        Task<List<OrderOverview>> AddOrUpdateFromProduct(List<OrderProduct> orderProducts, HoseModel hoseModel, bool fromVismaLakksSync = false);
        Task<List<OrderOverview>> AddOrUpdateForInsurance(List<OrderProduct> orderProducts);
        Task<bool> UpdateOverViewItems(int orderId, int equipmentId, bool isFromEquipmentRental);
        Task AddOrUpdateFromDrainFill(DrainFill orderProduct, decimal filledQty, string userInitial, int sysNr, string equipmentNumber, Order orderObj, IEnumerable<OrderHourPricing> fixedSalePriceItems);
        Task AdddOrUpdateFromHour(List<Hour> hours);
        Task AddFromInvoiceItems(Invoice invoiceObj, List<InvoiceItem> invoiceItems);
        //void SetOrderIndex(List<OrderOverview> orderOverviews);
        Task SetOrderIndexForNewRows(OrderOverview orderOverview);
        Task<bool> DeleteOrderOverviews(IEnumerable<OrderOverview> objs, bool delete_fixed_row_with_content = false, bool delete_only_parent_row = false);

        Task<bool> ImportFromEHFXml(int orderId, string filePath, int userId);

        Task CalculateTotalStockOfProduct(List<OrderOverviewStockWrapper> orders);
        Task HandleOrderMaterialDeletionAndAdjustStocks(List<OrderOverview> orderMaterials, bool isPartial, bool isReverse, List<PackingListItemModel> packedItems = null);
        Task AddProductsToOrderFromEquipment(int equipmentId, int orderId, List<DTO_ProductSimplifiedModelWithPriceAndSupplierId> allProducts, int userId, bool isFromEquipmentRental = false);
        Task<List<OrderOverview>> AddProductsToOrderFromServiceContract(int serviceContractId, int orderId, List<DTO_ProductSimplifiedModelWithPriceAndSupplierId> allProducts, int userId);
        Task<PackingListResponse> SavePackingList(int orderId, int packedId, List<PackingListSaveModel> models);

        DynamicParameters GetOrderOverviewProcedureParams(int order_id, OrderOverviewGetViewFilter filter);

        DynamicParameters GetCustomerOrderOverviewProcedureParams(int customerId, OrderOverviewGetViewFilter filter);
        Task<bool> CopyOrderOverviewsToNewOrder(Order parentOrder, Order newOrder);
        Task<bool> AutoAddProductsToOrderOnCreation(Order order, Building building, bool setCostAsZero = false);
        Task<bool> AutoAddKilometerProductsToOrderOnCreation(Order order);
        Task AddOrUpdateFromDeviation(Event deviationObj, bool isDelete = false);
        OrderOverview DoAllSummingForOrderOverview(OrderOverview orderOverview, decimal previousCurrencyExchangeRate = 0, decimal activeCurrencyExchangeRate = 0);

        Task MakeSureTheProductExistsInStock(List<OrderOverview> orderOverviews);
        Task AddAllRowsToFixedPriceRow(List<OrderOverview> allOrderOverviews);

        Task<bool> DoBulkCostPriceToSalePriceUpdate(int orderId, List<int> ids);
        Task<bool> DoBulkEarningAndDiscountCalculation(int orderId, List<int> ids);
        Task<bool> DoBulkEarningAndDiscountUpdate(int orderId, List<int> ids, OrderOverviewEarningAndDiscountBulkUpdate model);
        Task<bool> DoVatReCalculation(int orderId, List<int> ids);
        Task ModifyOrderOverviewRowsFromChecklist(int orderId, int orderchecklist_id, List<ChecklistOrderOverviewModel> checklistOrderOverviews);
        Task<OrderProduct> AddOrderProductWithWWarehouseDetails(OrderProduct orderProduct, List<Warehouse> allWarehouses,
                List<WarehouseLocation> allWarehouseLocations);
        Task<bool> CreateOrderOverviewsFromInvoiceItems(Order order, IEnumerable<InvoiceItem> invoiceItems);
        Task DrainAndFillStockAdjustment(int orderId, List<DrainAndFillStockWrapper> products);
        DrainAndFillStockView ConstructProductsForDrainAndFill(DrainFill drainFillObj, decimal overviewQty, bool isCredit, bool isPartialCredit);
        Task<string> ExportAsXlsx(Order orderObj, IEnumerable<OrderOverviewViewModel> items);

        Task<string> ExportCustomerOverviewsAsXlsx(IEnumerable<CustomerOverviewModel> items);
        Task<string> SaleExportAsXlsx(OrderOverviewSaleReportShareModel request, IEnumerable<OrderOverviewSaleReportResult> list);
        Task<string> ProvisionExportAsXlsx(OrderOverviewProvisionRequestModel request, IEnumerable<OrderOverviewProvisionReportResult> records, string reportLogoUrl, IEnumerable<Translation> translations, string lang);
        decimal? GetCostMarginFromCostAndSalePrice(OrderOverview orderOverview);
        Task ReversePackingList(int orderId, List<PackingListSaveModel> models, bool putBackStock, bool fromCreditNote = false);
        Task<decimal> CalculateFIFOPriceForProduct(CalculateFIFOPriceModel priceModel);
        Task UpdateOrderIndexWhenContentAdded(int orderId, OrderOverview parentRow, List<OrderOverview> orderOverviews);
        Task UpdateCalculationOnRelatedParentData(Order orderObj, OrderOverview orderOverview);
        Task UpdateDataOnChildrenAndNestedChildren(Order orderObj, OrderOverview orderOverview);
        Task CalculateTotalSalePriceForFixedPriceRow(List<OrderOverview> allOrderOverviews, int fixedRowId);
        // Task<List<InvoiceItem>> calculateInvoiceMVANOK(List<InvoiceItem> invoiceItems, int invoiceCurrencyId);

        //Task<bool> BulkAddProductsToOrderOverview(int id, List<OrderProduct> list, bool adjustStockFromSupplierInvoice, bool fromVismaLakksSync);
        //OrderProduct CurrencyCalculationBeforeAdd(Order orderObj, OrderProduct item, IEnumerable<Currency> listOfCurrencies, CurrencyList nokCurrency);
        Task<List<OrderProduct>> AddPartialInvoiceItemsToOverview(Order order, List<InvoiceItem> invoiceItems);
        Task<bool> UpdateCommentFromPackageContents(int materialId, int count);
        void GetAllChildrenForParent(List<OrderOverview> orderOverviews, OrderOverview parentRow, List<OrderOverview> childRecords);
        Task<List<OrderMaterialParentRow>> GetOrderMaterialParentRows(int orderId);
        Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Order orderObj, int productid);
        Task<bool> CheckIfNetPriceOptionIsEnabled();
        Task<bool> QuickPickHandler(QuickPickModel quickPickModel);
        bool IsWINPackage(SystemConfiguration systemConfig, DTO_ProductSimplifiedModelWithPriceAndVat productObj, List<ProductWorkFlow> allWorkflows);
        Task<bool> ShouldStopPriceCalculationForOpenPackage();
        Task SyncHourEntries(List<OrderOverview> items);
        Task SyncDeviationEntries(List<OrderOverview> items);
        Task<List<OrderOverview>> BulkAddOrUpdateOrderOverview(int order_id, List<OrderOverview> items, bool singleRecordUpdate);
        Task<List<ProformaInvoiceWithPackingHistoryViewModel>> GetOrderOverviewWithPackingHistory(int orderId, List<int> orderOverviewIds);
        Task<int> GetNextPackingListNumber();
        Task<bool> DoCurrencyRecalculation(int orderId, Dictionary<string, object> parameters);
        Task UpdateProductKilometer(int orderId);
    }
}
