using Avalia.Urdal.DAL.Models;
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
        int GetOrdersPaginationCount(DynamicParameters parameters);
        List<OrderPaginationModel> PaginateOrders(DynamicParameters parameters);
        int GetProjectsPaginationCount(DynamicParameters parameters);
        List<ProjectPaginationModel> PaginateProjects(DynamicParameters parameters);
        int GetOrdersPaginationCountForPwa(DynamicParameters parameters);
        List<OrderPaginationModel> PaginateOrdersForPwa(DynamicParameters parameters);
        int GetProductsPaginationCount(DynamicParameters parameters);
        List<ProductPaginationModel> PaginateProducts(DynamicParameters parameters);
        List<OrdersInEquipment> GetOrdersInEquipment(DynamicParameters parameters);
        List<HoursInDetail> GetHoursWithFiltersInDetails(DynamicParameters parameters);
        List<HoursInDetail> GetHoursWithFiltersForReport(DynamicParameters parameters);
        List<UniMicroReportViewModel> GetExternalReportViewModels();

        int GeEquipmentsPaginationCount(DynamicParameters parameters);
        List<EquipmentPaginationModel> PaginateEquipments(DynamicParameters parameters);
        int GeCustomerEquipmentsPaginationCount(DynamicParameters parameters);
        List<EquipmentPaginationModel> PaginateCustomerEquipments(DynamicParameters parameters);

        int GeOrderEquipmentsPaginationCount(DynamicParameters parameters);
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
    }
}
