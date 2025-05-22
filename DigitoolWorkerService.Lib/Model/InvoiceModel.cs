using DigitoolService.Lib.DAL.Models;
using System;
using System.Collections.Generic;

namespace DigitoolService.Lib.Model
{
    public class InvoiceReportModel
    {
        public string Content { get; set; }
        public string FileName { get; set; }
    }
    public class InvoiceEHFModel
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public string Attachment_FileName { get; set; }
    }
    public class AuthResponse
    {
        public string token { get; set; }
        public string domain { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public CommonSetting commonsetting { get; set; }
    }
    public class UserModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CustomerDomain { get; set; }
    }
    public class InvoiceShareModel
    {
        public List<string> to { get; set; }
        public string subject { get; set; }
        public string body { get; set; }
        public string filename { get; set; }
        public string visiblefilename { get; set; }
        public string FromMailAddress { get; set; }
    }

    public class InvoiceCompleteActionResult
    {
        public int InvoiceId { get; set; }
        public int Status { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class MultipleIntIds
    {
        public List<int> ids { get; set; }
        public List<int> approvalIds { get; set; }
        public DateTime? InvoiceDate { get; set; }
    }

    public class InvoiceResponseModel
    {
        public virtual int Id { get; set; }
        public virtual int Order_Id { get; set; }
        public virtual int? Number { get; set; }
        public virtual int Type { get; set; }
        public virtual int? Customer_Id { get; set; }
        public virtual string Your_Reference { get; set; }
        public virtual int? Our_Reference { get; set; }
        public virtual string Status { get; set; }
        public virtual int? Completion_Type { get; set; }
        public virtual int? Payment_Term { get; set; }
        public virtual bool? Has_CreditNote { get; set; }
        public virtual decimal? Total_Sum { get; set; }
        public virtual decimal? Rounding_Value { get; set; }
        public virtual decimal? Grand_Total { get; set; }
        public virtual string Comments { get; set; }
        public virtual int? Modified_By { get; set; }
        public virtual int? Invoice_Ref { get; set; }
        public virtual bool Exported_For_Uni { get; set; }
        public virtual string Your_Contact { get; set; }
        public virtual string Tasks_Performed { get; set; }
        public virtual decimal? DG_Percentage { get; set; }
        public virtual bool? Is_Akonto { get; set; }
        public virtual decimal? DG_Sum { get; set; }
        public virtual string External_Id { get; set; }
        public virtual int? OrderCustomer_Id { get; set; }
        public virtual string CustomerData { get; set; }
        public virtual string CustomerAddressData { get; set; }
        public virtual string OurReferenceName { get; set; }
        public virtual string OrderCustomerData { get; set; }
        public virtual string ModifiedByName { get; set; }
        public virtual int? CreatedBy { get; set; }
        public virtual string CreatedByName { get; set; }
        public virtual string CommonSettingData { get; set; }
        public virtual string CustomerName { get; set; }
        public virtual string OrderCustomerName { get; set; }
        public virtual string CreatedByInitial { get; set; }
        public virtual string ModifiedByInitial { get; set; }
        public virtual float? CustomerSupplyDiscountRate { get; set; }
        public virtual int? EHFSentCount { get; set; }
        public virtual int? EHFSentBy { get; set; }
        public virtual string Tripletex_Id { get; set; }
        public virtual string Tripletex_Url { get; set; }
        public virtual string Tripletex_Order_Id { get; set; }
        public virtual string Tripletex_Order_Url { get; set; }
        public virtual string ReferenceComment { get; set; }
        public virtual string ProjectData { get; set; }
        public virtual int UniMicro_Id { get; set; }
        public virtual string Fiken_Id { get; set; }
        public virtual bool? Exported_For_Visma { get; set; }
        public virtual long? Duett_Voucher_Id { get; set; }
        public virtual long? TwentyFour7Id { get; set; }
        public virtual string VismaBusiness_Id { get; set; }
    }
}
