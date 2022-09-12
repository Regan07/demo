using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.DashbaordCalender;
using Avalia.Urdal.DTO.Project;
using Avalia.Urdal.DTO.ToDo;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface IDBProcedureRepository
    {
        List<HourDetailModel> GetHoursWithFilters(DynamicParameters parameters);
        List<HourDetailModel> GetHoursReport(DynamicParameters parameters);
        List<OrderPaginationModel> PaginateOrders(DynamicParameters parameters);
        OrderDetailViewModel GetOrderDetailView(DynamicParameters parameters);
        int GetProjectsPaginationCount(DynamicParameters parameters);
        List<ProjectPaginationModel> PaginateProjects(DynamicParameters parameters);
        int GetOrdersPaginationCountForPwa(DynamicParameters parameters);
        List<OrderPaginationModel> PaginateOrdersForPwa(DynamicParameters parameters);
        int GetProductsPaginationCount(DynamicParameters parameters);
        List<ProductPaginationModel> PaginateProducts(DynamicParameters parameters);
        List<OrdersInEquipment> GetOrdersInEquipment(DynamicParameters parameters);
        List<HoursInDetail> GetHoursWithFiltersInDetails(DynamicParameters parameters);
        List<HoursInDetail> GetHoursWithFiltersForReport(DynamicParameters parameters);
        decimal GetTotalHoursBetweenDates(DynamicParameters parameters);
        List<UniMicroReportViewModel> GetExternalReportViewModels();

        List<CustomerPaginationModel> PaginateCustomers(DynamicParameters parameters);
        List<EquipmentPaginationModel> PaginateEquipments(DynamicParameters parameters);
        List<InternalEquipmentPaginationModel> PaginateInternalEquipments(DynamicParameters parameters);
        List<EquipmentPaginationModel> PaginateCustomerEquipments(DynamicParameters parameters);

        List<EquipmentPaginationModel> PaginateOrderEquipments(DynamicParameters parameters);
        int GetBuildingPaginationCount(DynamicParameters parameters);
        List<BuildingPaginationModel> PaginateBuildings(DynamicParameters parameters);

        InvoiceResultEHF GetInvoiceEHFResult(DynamicParameters parameters);
        List<OrderPaginationModel> GetMyOrders(DynamicParameters parameters);
        List<OrderPaginationModel> GetMyOrdersWithGlobalState(DynamicParameters parameters);
        List<OrderPaginationModel> GetMyProjectsWithGlobalState(DynamicParameters parameters);
        List<OrderPaginationModel> GetOrders(DynamicParameters parameters);
        List<OrderPaginationModelWithCompleted> GetMyOrdersIncludingCompleted(DynamicParameters parameters);
        List<OrderOverviewViewModel> GetOrderOverviewView(DynamicParameters parameters);
        List<CustomerRelateBuildingModel> GetCustomerRelateBuildings(DynamicParameters parameters);
        List<OrderImageModel> GetOrderImages(OrderImageSearchFilter filter);
        int SetNotificationsInQueue();
        List<NotificationsQueueEmailModel> GetNotificationsFromQueue();
        ToDoResult GetToDoPaginationList(DynamicParameters parameters);
        List<ProjectResourceCalendar_dbresult> ProjectResourceCalendarEvents(string startDate, string endDate);
        List<ProjectResourceCalendar_dbresult> ProjectResourceCalendarEventsByUser(string startDate, string endDate,int userId);
        List<LeaveList> GetLeaveList();


        #region WarehouseProcedures

        List<WarehouseOrderPaginationModel> PaginateWarehouseOrders(DynamicParameters parameters);
        List<SupplierOrderModel> GetSupplierOrderWithQty(DynamicParameters parameters);
        int GetSupplierOrderCount();
        int GetTransferOrderCount();
        List<AdjustmentOrderModel> GetAdjustmentOrderForPWA(DynamicParameters parameters);
        int GetAdjustmentOrderCount();
        List<TransferOrderModel> GetTransferOrderForPWA(DynamicParameters parameters);

        List<ProductByOrder> GetProductByOrderWithQty(DynamicParameters parameters);

        List<StockPaginationResult> GetStocksPagination(DynamicParameters parameters);

        List<ProductSearchModel> SearchForProduct(DynamicParameters parameters);
        List<ProductSearchModel> SearchForProductBySupplier(DynamicParameters parameters);
        ProductWrapper GetProductInformation(DynamicParameters parameters);

        List<CCSheetItemPaginationModel> PaginateCCSheetItem(DynamicParameters parameters);
        List<CCSheetAddNewSearchResult> GetCCSheetAddNewSearchResult(DynamicParameters parameters);

        int GetProductBatchHistoryPaginationCount(DynamicParameters parameters);
        List<ProductBatchHistoryPaginationModel> PaginateProductBatchHistory(DynamicParameters parameters);

        List<SupplierProductPackage> GetSupplierProductpakage(DynamicParameters parameters);

        #endregion WarehouseProcedures
    }
}
