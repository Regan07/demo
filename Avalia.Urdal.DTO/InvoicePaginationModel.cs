using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class InvoicePaginationModel
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int? Number { get; set; }
        public int Type { get; set; }
        public int? Customer_Id { get; set; }
        public string Your_Reference { get; set; }
        public int? Our_Reference { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public DateTime? Due_Date { get; set; }
        public DateTime? Completed_Date { get; set; }
        public string Status { get; set; }
        public int? Completion_Type { get; set; }
        public int? Payment_Term { get; set; }
        public bool? Has_CreditNote { get; set; }
        public decimal? Total_Sum { get; set; }
        public decimal? Rounding_Value { get; set; }
        public decimal? Grand_Total { get; set; }
        public string Comments { get; set; }
        public DateTime? Modified_On { get; set; }
        public int? Modified_By { get; set; }
        public int? Invoice_Ref { get; set; }
        public bool Exported_For_Uni { get; set; }
        public string Your_Contact { get; set; }
        public string Tasks_Performed { get; set; }
        public decimal? DG_Percentage { get; set; }
        public bool? Is_Akonto { get; set; }
        public decimal? DG_Sum { get; set; }
        public string External_Id { get; set; }
        public int? OrderCustomer_Id { get; set; }
        public string CustomerData { get; set; }
        public string CustomerAddressData { get; set; }
        public string OurReferenceName { get; set; }
        public string OrderCustomerData { get; set; }
        public string ModifiedByName { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public string CommonSettingData { get; set; }
        public string CustomerName { get; set; }
        public string OrderCustomerName { get; set; }
        public string CreatedByInitial { get; set; }
        public string ModifiedByInitial { get; set; }
        public float? CustomerSupplyDiscountRate { get; set; }
        public int? EHFSentCount { get; set; }
        public DateTime? EHFSentOn { get; set; }

        public int Order_Number { get; set; }
        public string Order_Name { get; set; }

    }
}
