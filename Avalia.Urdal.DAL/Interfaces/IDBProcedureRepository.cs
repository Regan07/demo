using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.DashbaordCalender;
using Avalia.Urdal.DTO.Production;
using Avalia.Urdal.DTO.Project;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface IDBProcedureRepository
    {
        Task<IEnumerable<HourDetailModel>> GetHoursWithFilters(DynamicParameters parameters);
        Task<IEnumerable<HourDetailModel>> GetHoursReport(DynamicParameters parameters);
        Task<IEnumerable<OrderPaginationModel>> PaginateOrders(DynamicParameters parameters, bool forPWa = false);
        Task<int> GetPaginateOrdersCount(DynamicParameters parameters, bool forPWa = false);
        Task<OrderDetailViewModel> GetOrderDetailView(DynamicParameters parameters);
        Task<InspectionDetailViewModel> GetInspectionDetailView(DynamicParameters parameters);
        Task<IEnumerable<ReportResultOffer>> GetOffersWithFilters(DynamicParameters parameters);
        Task<IEnumerable<OfferPerProduct>> GetOfferReportPerProduct(DynamicParameters parameters);
        Task<IEnumerable<EquipmentDetailViewModel>> GeEquipmentDetailView(DynamicParameters parameters);
        Task<IEnumerable<OfferPaginationModel>> PaginateOffers(DynamicParameters parameters);
        Task<int> GetPaginateOffersCount(DynamicParameters parameters);
        Task<IEnumerable<ExpensePaginationModel>> PaginateExpenses(DynamicParameters parameters);
        Task<int> GetProjectsPaginationCount(DynamicParameters parameters);
        Task<IEnumerable<ProjectPaginationModel>> PaginateProjects(DynamicParameters parameters);
        Task<IEnumerable<ProductPaginationModel>> PaginateProducts(DynamicParameters parameters, bool isSimplified = false);
        Task<int> GetPaginateProductsCount(DynamicParameters parameters);
        Task<IEnumerable<ProductPaginationModel>> PaginateProductsSimplified(DynamicParameters parameters);
        Task<int> GetPaginateProductsCountSimplified(DynamicParameters parameters);

        Task UpdateEquipmentLastVisitFromInspection(int equipmentId);
        Task<IEnumerable<ChecklistPaginationModel>> PaginateChecklists(DynamicParameters parameters);
        Task<IEnumerable<HoursInDetail>> GetHoursWithFiltersInDetails(DynamicParameters parameters);
        Task<IEnumerable<ProductUsageLocationWithNoStockResult>> GetLocationsWithNoStockForReport(DynamicParameters parameters);
        Task<IEnumerable<HoursInDetail>> GetHoursWithFiltersForReport(DynamicParameters parameters);
        Task<decimal> GetTotalHoursBetweenDates(DynamicParameters parameters);
        Task<IEnumerable<UniMicroReportViewModel>> GetExternalReportViewModels();
        Task<IEnumerable<EquipmentDetailFilteredResponseModel>> GetFilteredEquipmentDetails(DynamicParameters parameters);
        Task<IEnumerable<EquipmentInspectionDetail>> GetFilteredEquipmentInspectionDetails(DynamicParameters parameters);
        // Task<IEnumerable<CustomerPaginationModel>> PaginateCustomers(DynamicParameters parameters);
        Task<IEnumerable<EventPaginationModel>> PaginateEvents(DynamicParameters parameters);
        Task<int> GetPaginateEventsCount(DynamicParameters parameters);
        Task<int> GetMaximumCustomerNumber();
        Task<IEnumerable<CustomerPaginationModel>> PaginateCustomers(DynamicParameters parameters);
        Task<int> GetPaginateCustomersCount(DynamicParameters parameters);
        Task<IEnumerable<InvoicePaginationModel>> PaginateInvoices(DynamicParameters parameters);
        Task<int> GetPaginateInvoicesCount(DynamicParameters parameters);
        Task<IEnumerable<InvoiceReserveModel>> GetOrderFinancialData(DynamicParameters parameters);
        Task<IEnumerable<FGasReportModel>> GetFGasReportModel(DynamicParameters parameters);
        Task<IEnumerable<ExpertisePaginationModel>> PaginateExpertise(DynamicParameters parameters);
        Task<IEnumerable<PagianteUserExpertiseResult>> PaginateExpertiseMatrixView(DynamicParameters parameters);
        Task<IEnumerable<DeviationMeasurePaginationModel>> PaginateDeviationMeasure(DynamicParameters parameters);
        Task<IEnumerable<ChemicalListPaginationModel>> PaginateChemicalList(DynamicParameters parameters);
        Task<IEnumerable<ContactPaginationModel>> PaginateContacts(DynamicParameters parameters);

        Task<IEnumerable<MailSentHistoryPaginationModel>> PaginateMailSentHistory(DynamicParameters parameters);
        Task<IEnumerable<SmsSentTrackPaginationModel>> PaginateSmsSentTrack(DynamicParameters parameters);
        Task<IEnumerable<EquipmentPaginationModel>> PaginateEquipments(DynamicParameters parameters);
        Task UpdateEquipmentPaginationView();
        Task UpdateProductPaginationView();
        Task UpdateOrderPaginationView();
        Task UpdateCustomerPaginationView();
        Task DeleteOrderFromPaginationView(int orderId);
        Task DeleteCustomerFromPaginationView(int customerId);
        Task DeleteProductFromPaginationView(int productId);
        Task DeleteEquipmentFromPaginationView(int equipmentId);
        Task DeleteOfferFromPaginationView(int offerId);
        Task<int> GetPaginateEquipmentsCount(DynamicParameters parameters);
        Task<IEnumerable<EquipmentSelectSearchResult>> SearchEquipments(DynamicParameters parameters);
        // Task<IEnumerable<EquipmentPaginationModel>> PaginateCustomerEquipments(DynamicParameters parameters);
        Task<IEnumerable<InternalEquipmentViewModel>> PaginateInternalEquipments(DynamicParameters parameters);

        Task<IEnumerable<EquipmentPaginationModel>> PaginateOrderEquipments(DynamicParameters parameters);
        Task<int> GetBuildingPaginationCount(DynamicParameters parameters);
        Task<IReadOnlyList<BuildingPaginationModel>> PaginateBuildings(DynamicParameters parameters);
        Task<IEnumerable<DrainFillReportsResult>> GetDrainFillReport(DynamicParameters parameters);
        Task<IEnumerable<OrderRentalEquipmentReportResult>> GetOrderRentalEquipmentReport(DynamicParameters parameters);
        Task<InvoiceResultEHF> GetInvoiceEHFResult(DynamicParameters parameters);
        Task<IEnumerable<OrderPaginationModel>> GetMyOrders(DynamicParameters parameters);
        Task<IEnumerable<UserActiveOrderPaginationModel>> GetMyOrdersWithGlobalState(DynamicParameters parameters);
        // Task<IEnumerable<OrderPaginationModel>> GetMyProjectsWithGlobalState(DynamicParameters parameters);
        Task<IEnumerable<OrderPaginationModel>> GetOrders(DynamicParameters parameters);
        Task<IEnumerable<OrderPaginationModelWithCompleted>> GetMyOrdersIncludingCompleted(DynamicParameters parameters);
        Task<IEnumerable<CustomerOverviewModel>> GetCustomerOrderOverviewView(DynamicParameters parameters, bool include_package_content = false);
        Task<IEnumerable<OrderOverviewViewModel>> GetOrderOverviewView(DynamicParameters parameters, bool include_package_content = false);
        Task<IEnumerable<OfferOrderOverviewViewModel>> GetOfferOverviewView(DynamicParameters parameters, bool include_package_content = false);
        Task<IEnumerable<CustomerRelateBuildingModel>> GetCustomerRelateBuildings(DynamicParameters parameters);
        Task<IEnumerable<OrderImageModel>> GetOrderImages(ModuleImageSearchFilter filter);
        Task<IEnumerable<EquipmentImageModel>> GetEquipmentImages(ModuleImageSearchFilter filter);
        Task<IEnumerable<OfferImageModel>> GetOfferImages(ModuleImageSearchFilter filter);

        Task<int> SetNotificationsInQueue();
        Task<IEnumerable<NotificationsQueueEmailModel>> GetNotificationsFromQueue();
        // Task<ToDoResult> GetToDoPaginationList(DynamicParameters parameters);
        Task<IEnumerable<CustomerCallHistoryReportResult>> GetCallHistoryReport(DynamicParameters parameters);
        Task<int> UpsertSupplierForUniMicro(int uniMicroId);
        Task<IEnumerable<EquipmentKickbackResult>> GetEquipmentKickbackReport(DynamicParameters parameters);
        Task<IEnumerable<ToDoPaginationModel>> PaginateTasks(DynamicParameters parameters);
        Task<IEnumerable<InspectionPaginationModel>> PaginateInspections(DynamicParameters parameters);
        Task<IEnumerable<InspectionSimplifiedPaginationModel>> PaginateInspectionsAsSimplified(DynamicParameters parameters);
        Task<IEnumerable<ProjectResourceCalendar_dbresult>> ProjectResourceCalendarEvents(string startDate, string endDate);
        Task<IEnumerable<ProjectResourceCalendar_dbresult>> ProjectResourceCalendarEventsByUser(string startDate, string endDate, int userId);
        Task<IEnumerable<LeaveList>> GetLeaveList();
        Task<IEnumerable<OrderEquipmentRental>> PaginateOrderEquipmentRental(DynamicParameters parameters);

        Task<int> UpsertCustomerForTripletex(string tripletexId);
        Task<int> UpsertProductForTripletex(string tripletexId);
        Task<int> UpsertCustomerAddressForTripletex(int customerId, string tripletexId);

        Task<int> UpsertCustomerForUniMicro(int uniMicroId);
        Task<int> UpsertProductForUniMicro(int uniMicroId);
        Task<int> UpsertServiceContractForUniMicro(int uniMicroId, string name);
        Task<int> UpsertProjectForUniMicro(int uniMicroId, int? number, string name);

        Task<int> UpsertOutlookEventReference(string outlookEventId, string iCalUid, int moduleId, int recordId, string subject, string organizerEmailAddress, DateTime startDate, string startTime, string endTime);

        Task<int> UpsertAppointment(string iCalUid, DateTime createdOn, int createdBy, DateTime updatedOn, int updatedBy, bool isReminderSent, bool addAsAttendee);

        Task<int> GetLastEquipmentNumber();
        Task<string> GetNextInspectionNumber(DateTime? inspectionDate = null);
        Task<PcKasseDashboard> GetDashboardDataForPcKasse(DynamicParameters parameters);
        Task<IEnumerable<OpencartSaleOrderPaginationModel>> PaginateOpencartSalesOrder(DynamicParameters parameters);
        Task<IEnumerable<ShopboxBasketsPaginationModel>> PaginateShopboxBaskets(DynamicParameters parameters);

        Task<IEnumerable<InvoiceItemsForERPSync>> GetInvoiceItemsForERPSync(DynamicParameters parameters);
        Task<IEnumerable<OrderOverviewForERPSync>> GetOrderOverviewForERPSync(DynamicParameters parameters);

        Task<IEnumerable<OrderOverviewSimplifiedModelForStockListPage>> GetOrderOverviewForStockListPage(List<int> productIds = null, List<int> warehouseIds = null, List<int> locationIds = null);
        Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId);
        // Task<IEnumerable<int>> FilterEquipmentInspectionDetails(DynamicParameters parameters);

        #region WarehouseProcedures

        Task<IEnumerable<WarehouseOrderPaginationModel>> PaginateWarehouseOrders(DynamicParameters parameters);
        Task<int> GetWarehouseOrdersPaginationCount(DynamicParameters parameters);
        Task<IEnumerable<SupplierOrderModel>> GetSupplierOrderWithQty(DynamicParameters parameters);
        Task<int> GetSupplierOrderCount();
        Task<int> GetTransferOrderCount();
        Task<IEnumerable<AdjustmentOrderModel>> GetAdjustmentOrderForPWA(DynamicParameters parameters);
        Task<int> GetAdjustmentOrderCount();
        Task<IEnumerable<TransferOrderModel>> GetTransferOrderForPWA(DynamicParameters parameters);

        Task<IEnumerable<ProductByOrder>> GetProductByOrderWithQty(DynamicParameters parameters);

        Task<IEnumerable<StockPaginationResult>> GetStocksPagination(DynamicParameters parameters);
        Task<int> GetPaginateStocksCount(DynamicParameters parameters);

        Task<IEnumerable<ProductSearchModel>> SearchForProduct(DynamicParameters parameters);
        Task<IEnumerable<ProductSearchModel>> SearchForProductSimplified(DynamicParameters parameters);
        Task<IEnumerable<ProductSearchModel>> SearchForProductBySupplier(DynamicParameters parameters);
        Task<IEnumerable<ProductWithSupplierModel>> SearchProductWithSupplier(DynamicParameters parameters);
        Task<ProductWrapper> GetProductInformation(DynamicParameters parameters);

        Task<IEnumerable<CCSheetItemPaginationModel>> PaginateCCSheetItem(DynamicParameters parameters);
        Task<IEnumerable<CCSheetPaginationModel>> PaginateCCSheetList(DynamicParameters parameters);
        Task<IEnumerable<CCSheetAddNewSearchResult>> GetCCSheetAddNewSearchResult(DynamicParameters parameters);

        Task<int> GetProductBatchHistoryPaginationCount(DynamicParameters parameters);
        Task<IEnumerable<ProductBatchHistoryPaginationModel>> PaginateProductBatchHistory(DynamicParameters parameters);

        Task<IEnumerable<SupplierProductPackage>> GetSupplierProductpakage(DynamicParameters parameters);

        #endregion WarehouseProcedures
        Task<IEnumerable<ProductStockModel>> GetProductStockModels();

        Task<ProjectsBudgetDashboardOverviewModel> GetProjectsBudgetDashboardOverview(DynamicParameters parameters);
        Task<IEnumerable<string>> ReadCitiesFromAllLeads();
        Task<IEnumerable<LeadIndustryCodesListModel>> ReadIndustryCodeFromAllLeads();
        Task<IEnumerable<CustomerOpenOrderViewModel>> GetOpenOrdersForSpecificCustomer(int customerId);
        Task<int> GetPaginateLeadsCount(DynamicParameters parameters);
        Task<IEnumerable<LeadPaginationModel>> PaginateLeads(DynamicParameters parameters);
        Task<IEnumerable<LeadNotePaginationModel>> PaginateNotes(DynamicParameters parameters);

        Task<IEnumerable<OrderOverviewSaleReportResult>> GetOrderOverviewSaleReport(DynamicParameters parameters);
        Task<IEnumerable<OrderOverviewProvisionReportResult>> GetProvisionReport(DynamicParameters parameters);

        Task<IEnumerable<BookingPaginationModel>> PaginateBookings(DynamicParameters parameters);
        Task<IEnumerable<CertificateProductView>> GetOrderCertificateProducts(DynamicParameters parameters);

        Task<IEnumerable<ServiceContractPaginationModel>> PaginateServiceContracts(DynamicParameters parameters);

        Task<int> GetPaginateServiceContractCount(DynamicParameters parameters);

        #region Production
        Task<List<string>> SearchForWINNumber(DynamicParameters parameters);
        Task<List<PackageProductWinNumberModel>> GetPackageProductWinNumbers(DynamicParameters parameters);
        Task<List<ProductionWorkList>> P_PaginateProductionWorkList(DynamicParameters parameters);
        Task<List<BackgroundJobPaginationModel>> P_PaginateBackgroundJobs(DynamicParameters parameters);
        Task<List<AppointmentPaginationModel>> P_PaginateAppointments(DynamicParameters parameters);

        Task<IEnumerable<AllModuleChecklistPagiantionModel>> PaginateModuleChecklists(DynamicParameters parameters);

        #endregion

        #region LowStockProposal
        Task<List<DTO_WarehouseOrderItemSimplifiedModel>> GetWarehouseOrderItems();
        Task<List<DTO_ProductSupplierSimplifiedModelForLowStock>> GetAllMainProductSuppliers(int warehouseId = 0);
        Task<List<DTO_OrderOverviewSimplifiedModelForLowStock>> GetMaterialsForLowStockProposal();
        #endregion

        Task<IEnumerable<WarehouseTransactionResponse>> GetWarehouseTransactionReport(DynamicParameters parameters);
        Task<OrderTabsCountModel> GetOrderTabsCount(int orderId);

        Task<IEnumerable<T>> ExecuteCustomScript<T>(string _query, DynamicParameters parameters);

        Task<int> ExecuteCustomNonQuery(string _query, DynamicParameters parameters);

        #region Leads
        Task<IEnumerable<CustomerCallHistoryReportResult>> GetLeadCallHistoryForChart(ViewTypeDatePeriodFilterModel filter);
        Task<IEnumerable<MailHistoryByMailTemplatesReportResult>> GetMailHistoryForChart(ViewTypeDatePeriodFilterModel filter);
        #endregion

        Task<Dictionary<string, string>> GetPlaceHolders(IEnumerable<Placeholder> placeholders, string paramName, int paramIdValue);

        Task<IEnumerable<CCSheetCountHistoryModel>> GetCCSheetCountHistory(DynamicParameters parameters);
        Task<List<ShopifyVariantModelWithSourceData>> GetShopifyVariantsForProduct(int productId);
        Task<ShopifyVariantModelWithSourceData> GetProductForVariant(long variantId);

        Task<IEnumerable<TicketModelForPagination>> PaginateTickets(DynamicParameters parameters);
        Task<string> GetFolderNameForDMSByModule(int moduleId);
        Task<List<ProductStockSummary>> GetTotalStockByProduct(List<int> productIds);
        Task<int> UpsertOrderForShopify(long shopifyId, int orderNumber);
        Task<int> UpsertCustomerForShopify(long shopifyId);
        Task<IEnumerable<EquipmentWithLastInspectionReportResult>> GetEquipmentWithLastInspectionReport(DynamicParameters parameters);
        Task<IEnumerable<InspectionReportResult>> GetInspectionReport(DynamicParameters parameters);
        Task<List<RestOrderModel>> GetRestOrderDetails(int orderId);

        Task<IEnumerable<SupplierInvoicePaginationModel>> PaginateSupplierInvoice(DynamicParameters parameters);
    }
}
