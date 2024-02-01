using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class LeadPaginationModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string OrganizationNumber { get; set; }
        public int? Responsible { get; set; }
        public string Email { get; set; }
        public int? Status { get; set; }
        public int? SecondaryStatus { get; set; }
        public string Phone_Dialcode { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string PostCode { get; set; }
        public string City { get; set; }
        public int? NoOfEmployees { get; set; }
        public string CompanyFrom { get; set; }
        public string IndustryCode { get; set; }
        public string IndustryText { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }

        public string ResponsibleName { get; set; }
        public string LeadStatus { get; set; }
        public string StatusColor { get; set; }
        public string Secondary_Status_Name { get; set; }
        public string Secondary_Status_Color { get; set; }
        public int ContactId { get; set; }
        public string ContactName { get; set; }
        public string ContactEmail { get; set; }
        public string ContactDialCode { get; set; }
        public string ContactMobile { get; set; }
        public int? NextAppointmentId { get; set; }
        public string NextAppointmentName { get; set; }
        public DateTime? NextAppointmentStartDate { get; set; }
        public DateTime? NextVisitDate { get; set; }
        public string NextAppointmentStartAt { get; set; }
        public string NextAppointmentEndAt { get; set; }
        public bool IsAppointmentToday { get; set; }

        public int Total { get; set; }

        public string AppointmentColor { get; set; }

        public DateTime? LastMailSentAt { get; set; }
        public DateTime? LastNoteAddedAt { get; set; }
        public string LeadNoteContent { get; set; }
        public int? SecondaryResponsibleId { get; set; }
        public string SecondaryResponsibleName { get; set; }
        public int? IntervalVisit { get; set; }
        public string OldStatusName { get; set; }
        public string OldStatusColor { get; set; }
    }

    public class LeadIndustryCodesListModel
    {
        public string IndustryCode { get; set; }
        public string IndustryText { get; set; }
        public string IndustryCodeWithText { get; set; }
    }
}
