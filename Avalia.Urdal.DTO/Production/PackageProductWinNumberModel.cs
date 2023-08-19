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
        public virtual int Id { get; set; }
        public virtual int? OrderId { get; set; }
        public virtual string Name { get; set; }
        public virtual int? Type { get; set; }
        public virtual string Responsible { get; set; }
        public virtual DateTime? ContactMadeOn { get; set; }
        public virtual string MobileNumber { get; set; }
        public virtual string Email { get; set; }
        public virtual DateTime? StartDate { get; set; }
        public virtual string StartAt { get; set; }
        public virtual string EndAt { get; set; }
        public virtual int? Status { get; set; }
        public virtual string Description { get; set; }
        public virtual string NotificationType { get; set; }
        public virtual DateTime CreatedOn { get; set; }
        public virtual int CreatedBy { get; set; }
        public virtual DateTime UpdatedOn { get; set; }
        public virtual int UpdatedBy { get; set; }
        public virtual string Reminder { get; set; }
        public virtual bool IsReminderSent { get; set; }
        public virtual string HangfireJobId { get; set; }
        public virtual int? LeadId { get; set; }
        public virtual int? OutcomeId { get; set; }
        public virtual string OutcomeComments { get; set; }
        public virtual int? CustomerId { get; set; }
        public virtual int? AppointmentFor { get; set; }
        public virtual bool AddAsAttendee { get; set; }

        public string CustomerName { get; set; }
        public string TypeName { get; set; }
        public string TypeShortName { get; set; }
        public string StatusName { get; set; }
        public string StatusShortName { get; set; }
        public string AppointmentForName { get; set; }

        public int Total { get; set; }
    }
}
