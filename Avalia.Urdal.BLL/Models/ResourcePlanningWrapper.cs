using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ResourcePlanningWrapper
    {
    }

    public class ResourcePlanningFilter
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public List<int> Employees { get; set; }
        public bool Show_UnAssigned { get; set; }
        public bool? ShowAllMyOrders { get; set; }
        public string DistrictSearch { get; set; }

        // Appointment filter
        public List<int> CustomerIds { get; set; }
        public List<int> LeadIds { get; set; }
        public List<int> OrderStatus { get; set; }
    }

    public class CalendarView
    {
        public List<ResourcePlanningViewModel> OrdersView { get; set; }
        public List<AppointmentView> AppointmentsView { get; set; }
        public List<HourView> HoursView { get; set; }
        public List<TaskView> TaskView { get; set; }

    }

    public class OccuranceView
    {
        public Appointment Appointment { get; set; }
        public AppointmentOccurrence AppointmentOccurrence { get; set; }
    }

    public class AppointmentView : Appointment
    {
        public string CustomerName { get; set; }
        public string LeadName { get; set; }
        public string EmployeeColor { get; set; }
        public int EmployeeId { get; set; }
        public bool IsStatusClosed { get; set; }
        public string RRule { get; set; }
        public List<string> Exdate { get; set; }
        public string Duration { get; set; }
        public int SeriesMasterId { get; set; }
        public bool IsRecurrentOccurance { get; set; }
        public string OccuranceOutlookEventId { get; set; }
    }

    public class ResourcePlanningViewModel : ResourcePlanning
    {
        public string Comments { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        public int? OrderStatus { get; set; }
        public string CustomerName { get; set; }
        public int CustomerId { get; set; }
        public string ProjectName { get; set; }
        public int ProjectNumber { get; set; }
        public int ProjectId { get; set; }
        public string OrderType { get; set; }
        public string Address { get; set; }
        public string EmployeeColor { get; set; }
        public bool CanChangeDate { get; set; }
        public int OrderPlanId { get; set; }
        public bool IsUnAssigned { get; set; }
        public string Sharepoint_Id { get; set; }
        public int Responsible_id { get; set; }
        public string Participant { get; set; }
        public int Projectlead_Id { get; set; }
        public int Status { get; set; }
        public bool? IsNotPlanned { get; set; }
        public string OrderStatusColor { get; set; }
        public string EquipmentNumber { get; set; }
        
        // 
        public int RecordId { get; set; }
        public int ModuleId { get; set; }
        public bool? CanDelete { get; set; }
    }

    public class ResourcePlaningSaveResult
    {
        public int StatusCode { get; set; }
        public ResourcePlanning ResourcePlanning { get; set; }
    }

    public class OrderPlanBulkSaveModel : OrderPlan
    {
        public List<OrderPlanSaveModel> PlansList { get; set; }
        public string AddedFrom { get; set; }
        public string ResponsibleOrParticipantValue { get; set; }
        public bool? UpdateOrderDateFromScheduler { get; set; }
    }

    public class OrderPlanSaveModel : OrderPlan
    {
        public List<int> Employees { get; set; }
    }

    public class OrderPlanViewModel : OrderPlan
    {
        public string EmployeeName { get; set; }
        public string EmployeeColor { get; set; }
    }

    public class EquipmentResourceViewFilter
    {
        public string Search { get; set; }
        public bool SortDescending { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public List<int> Equipments { get; set; }
        public int EquipmentCategoryId { get; set; }
        public int EquipmentTypeId { get; set; }
        public bool AvailableOnly { get; set; }
        public DateTime? AvailableOnDate { get; set; }
        public List<EquipmentDetailFilter> DetailFilters { get; set; }
    }


    public class OrderWithEquipments : DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate
    {
        public bool Is_User_Included_In_Order { get; set; }
        public List<int> EquipmentIds { get; set; }
        public string OrderStatusColor { get; set; }
        public string OrderCustomerName { get; set; }
        public string OrderTypeName { get; set; }
        public string ResponsibleName { get; set; }
        public string ProjectLeaderName { get; set; }
    }

    public class OrderWithRentalEquipments : OrderRentalEquipment
    {
        public bool Is_User_Included_In_Order { get; set; }
        public List<int> EquipmentIds { get; set; }
        public string OrderStatusColor { get; set; }
        public string OrderCustomerName { get; set; }
        public string OrderNumber { get; set; }
        public int OrderCustomerId { get; set; }
        public string OrderSharepointId { get; set; }
        public string OrderTypeName { get; set; }
        public string ResponsibleName { get; set; }
        public string ProjectLeaderName { get; set; }
        public string Your_Reference { get; set; }
    }

    public class RentalCalendarView
    {
        public IEnumerable<OrderWithRentalEquipments> RentalOrders { get; set; }
        public IEnumerable<EquipmentViewForRental> Equipments { get; set; }
    }

    public class HourView : Hour
    {
        public int OrderNumber { get; set; }
        public string OrderName { get; set; }
        public string EmployeeColor { get; set; }
        public int EmployeeId { get; set; }
        public string RRule { get; set; }
        public List<string> Exdate { get; set; }
        public string Duration { get; set; }
    }
    
    public class TaskView : ToDo
    {
        public string EmployeeColor { get; set; }
        public int EmployeeId { get; set; }
        public int TaskAssigneeId  { get; set; }
        public string TaskAssigneeStatus { get; set; }
        public string RRule { get; set; }
    }
}
