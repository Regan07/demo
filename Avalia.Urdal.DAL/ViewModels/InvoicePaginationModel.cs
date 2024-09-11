using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class InvoicePaginationModel : Invoice
    {
        public int Total { get; set; }
        public int Order_Number { get; set; }
        public bool? IsParentInvoice { get; set; }
        public string PartialCreditOrders { get; set; }
        public string Order_Name { get; set; }
        public int? Order_Project_Id { get; set; }
        public int? Order_Type_Id { get; set; }
        public string Order_Type_Name { get; set; }
        public int? Order_Department_Id { get; set; }
        public string Order_Department_Name { get; set; }
        public string ProjectLead_Name { get; set; }
        //public string ProjectLead_DepartmentIds { get; set; }
        public string MailId { get; set; }
        public string MailStatus { get; set; }
        public string Smtp2GoMessage { get; set; }
        public DateTime? MailStatusUpdatedAt { get; set; }

    }
}
