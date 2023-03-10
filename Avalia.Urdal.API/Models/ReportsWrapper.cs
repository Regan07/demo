using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ReportsWrapper
    {
    }

    public class ReportsOfferRequestModel
    {
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public List<int> Status { get; set; }
        public List<int> Customers { get; set; }
        public int? Type_Id { get; set; }
        public int? ProjectLeadId { get; set; }
        public List<string> Columns { get; set; }
    }

    public class ShareOfferReportModel : ReportsOfferRequestModel
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class ReportResultOffer
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }

        public string SharePoint_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string Participant { get; set; }
        public int? ProjectLead_Id { get; set; }
        public string ProjectLeadName { get; set; }
        public int? Status { get; set; }
        public int? StatusName { get; set; }
        public string TypeName { get; set; }

        public string Customer_Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalHours { get; set; }
        public decimal HoursCost { get; set; }
        public decimal MaterialCost { get; set; }
        public decimal Invoiced_Excl_Vat { get; set; }
        public decimal Invoiced_Incl_Vat { get; set; }
        public decimal Total_Uninvoiced_Cost { get; set; }
        public decimal Total_Cost { get; set; }
        public decimal TotalCostOnlySupplierInvoiceAndHours { get; set; }
        public decimal Total_Db { get; set; }
        //public List<ProductView> Products { get; set; }

        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedByInitial { get; set; }
    }

}
