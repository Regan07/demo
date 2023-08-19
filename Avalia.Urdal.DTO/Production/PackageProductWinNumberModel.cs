using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Production
{
    public class PackageProductWinNumberModel
    {
        public string WIN_Number { get; set; }
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
    }

    public class ProductionWorkList
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerPhone_DailCode { get; set; }
        public string CustomerEmail { get; set; }
        public string Mobile { get; set; }
        public string OrderTypeName { get; set; }
        public DateTime? OrderEndDate { get; set; }
        public string OrderStatusName { get; set; }
        public string WorkOrderColumnsTypes { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string AppointmentType { get; set; }
        public int SaleOrderId { get; set; }
        public int Total { get; set; }
        public string Comments { get; set; }
        public string OrderSharepointId { get; set; }
        public int OrderResponsibleId { get; set; }
        public string OrderParticipant { get; set; }
        public int OrderProjectLeadId { get; set; }
        public string OrderStatus { get; set; }
    }

    public class AppointmentModel
    {
        public int Id { get; set; }
        public string OrderId { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }
        public int Status { get; set; }
        public string Responsible { get; set; }
        public DateTime? ContactMadeOn { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public string Description { get; set; }
        public string NotificationType { get; set; }
        public string Reminder { get; set; }

        public string CustomerName { get; set; }
        public string TypeName { get; set; }
        public string TypeShortName { get; set; }
        public string StatusName { get; set; }
        public string StatusShortName { get; set; }
        public string AppointmentForName { get; set; }
        public int Total { get; set; }
    }
}
