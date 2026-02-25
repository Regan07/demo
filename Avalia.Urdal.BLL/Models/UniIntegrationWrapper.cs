using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class UniIntegrationWrapper
    {
    }

    public class JournalEntry
    {
        public string Description { get; set; }
        public List<JournalEntryLineDraft> DraftLines { get; set; }
        // public string ExternalReference { get; set; }
         public string ExternalSource { get; set; }
        // public int FinancialYearID { get; set; }
        public int ID { get; set; }
        //public bool IsExternal { get; set; }
        // public Accrual JournalEntryAccrual { get; set; }
        // public int JournalEntryAccrualID { get; set; }
        // public string JournalEntryDraftGroup { get; set; }
        // public string JournalEntryNumber { get; set; }
        // public int JournalEntryNumberNumeric { get; set; }
        // public List<JournalEntryLine> Lines { get; set; }
        // public int NumberSeriesID { get; set; }
        // public int NumberSeriesTaskID { get; set; }
        // public int StatusCode { get; set; }
    }

    public class JournalEntryLine
    {
        // public int AccountID { get; set; }
        // public Accrual Accrual { get; set; }
        // public int AccrualID { get; set; }
        // public decimal Amount { get; set; }
        // public decimal AmountCurrency { get; set; }
        // public int BatchNumber { get; set; }
        // public CostAllocation CostAllocation { get; set; }
        // public int CostAllocationID { get; set; }
        // public int CurrencyCodeID { get; set; }
        // public decimal CurrencyExchangeRate { get; set; }
        // public int CustomerInvoiceID { get; set; }
        // public int CustomerOrderID { get; set; }
        // public string Description { get; set; }
        // public Dimensions Dimensions { get; set; }
        // public int DimensionsID { get; set; }
        // public DateOnly DueDate { get; set; }
        // public DateOnly FinancialDate { get; set; }
        // public int ID { get; set; }
        // public string InvoiceNumber { get; set; }
        // public bool IsExternal { get; set; }
        // public ItemSource ItemSource { get; set; }
        // public int ItemSourceID { get; set; }
        // public JournalEntry JournalEntry { get; set; }
        // public int JournalEntryID { get; set; }
        public JournalEntryLineDraft JournalEntryLineDraft { get; set; }
        public int JournalEntryLineDraftID { get; set; }
        public string JournalEntryNumber { get; set; }
        public int JournalEntryNumberNumeric { get; set; }
        public int JournalEntryTypeID { get; set; }
        public int OriginalJournalEntryPost { get; set; }
        public JournalEntryLine OriginalReferencePost { get; set; }
        public int OriginalReferencePostID { get; set; }
        public string PaymentID { get; set; }
        public int PaymentInfoTypeID { get; set; }
        public int PaymentReferenceID { get; set; }
        public int PeriodID { get; set; }
        public int PostPostJournalEntryLineID { get; set; }
        public JournalEntryLine ReferenceCreditPost { get; set; }
        public int ReferenceCreditPostID { get; set; }
        public JournalEntryLine ReferenceOriginalPost { get; set; }
        public int ReferenceOriginalPostID { get; set; }
        public DateOnly RegisteredDate { get; set; }
        public decimal RestAmount { get; set; }
        public decimal RestAmountCurrency { get; set; }
        public string Signature { get; set; }
        public int StatusCode { get; set; }
        public int SubAccountID { get; set; }
        public int SupplierInvoiceID { get; set; }
        public decimal TaxBasisAmount { get; set; }
        public decimal TaxBasisAmountCurrency { get; set; }
        public DateOnly VatDate { get; set; }
        public decimal VatDeductionPercent { get; set; }
        public JournalEntryLine VatJournalEntryPost { get; set; }
        public int VatJournalEntryPostID { get; set; }
        public decimal VatPercent { get; set; }
        public int VatPeriodID { get; set; }
        public string VatPostKey { get; set; }
        public int VatReportID { get; set; }
        public int VatTypeID { get; set; }
    }

    public class JournalEntryLineDraft
    {
        public int AccountID { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountCurrency { get; set; }
        public int CurrencyCodeID { get; set; }
        public decimal CurrencyExchangeRate { get; set; }
        public string Description { get; set; }
        public UniMicroDimensionsForInvoice Dimensions { get; set; }
        public string FinancialDate { get; set; }
        public int? CustomerOrderID {get;set;}
    }

    public class Accrual
    {
    }

    public class CostAllocation
    {
    }

    public class ItemSource
    {
    }

    public class Dimensions
    {
    }

    public class UniMicroAccount
    {
        public int ID { get; set; }
        public int AccountNumber { get; set; }
        public string AccountName { get; set; }
        public int VatTypeID { get; set; }
        public bool Deleted { get; set; }
    }

    public class UniMicroReportResult
    {
        public string Employee_Number { get; set; }
        public string Salary_Code { get; set; }
        public string Work_Type { get; set; }
        public string Start_Date { get; set; }
        public string End_Date { get; set; }
        public string Amount { get; set; }
        public string Rate { get; set; }
        public string UniMicro_Account_Number { get; set; }
        public string Supplier_Number { get; set; }
        public string Customer_Number { get; set; }
        public string Pay_Grade { get; set; }
        public string Organization_Number { get; set; }
        public string Entry_No { get; set; }
        public string Dim1 { get; set; }
        public string Dim2 { get; set; }
        public string Dim3 { get; set; }
        public string Dim4 { get; set; }
        public string Dim5 { get; set; }
        public string Dim6 { get; set; }
        public string Dim7 { get; set; }
        public string Dim8 { get; set; }
        public string Dim9 { get; set; }
        public string Dim10 { get; set; }

        public string Number_To_Invoice { get; set; }
        public string Retail_Price { get; set; }
        public string Order_Number { get; set; }
        public string Kommunenr { get; set; }
    }

    public class UniMicroReportFilter
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string xlsx_or_csv { get; set; }//xlsx,csv
    }

    public class IntegrationReportShareModel
    {
        public List<string> To { get; set; }
    }

    public class UniMicroAccessTokenFromCodeModel
    {
        public string id_token { get; set; }
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string refresh_token { get; set; }
        public string scope { get; set; }
        public int expires_in { get; set; }
    }

    public class UniMicroActiveUserModel
    {
        public int ID { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string GlobalIdentity { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string AuthPhoneNumber { get; set; }
        public List<string> Permissions { get; set; }
    }

    public class UniMicroCustomerSupplierSyncResponse
    {
        public int ID { get; set; }
        public int CustomerNumber { get; set; }
    }

    public class UniMicroCustomerModel
    {
        public int ID { get; set; }
        public int CustomerNumber { get; set; }
        public string OrgNumber { get; set; }
        public bool? IsPrivate { get; set; }
        public UniMicroCustomerInfoModel Info { get; set; }
        public int? PaymentTermsID {get;set;}
        public string ReminderEmailAddress { get; set; }
        public string WebUrl { get; set; }
    }

    public class UniMicroSupplierModel
    {
        public int ID { get; set; }
        public UniMicroCustomerInfoModel Info { get; set; }
        public string OrgNumber { get; set; }
        public int SupplierNumber { get; set; }
        public string WebUrl { get; set; }
    }

    public class UniMicroCustomerInfoModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int? DefaultEmailID { get; set; }
        public dynamic InvoiceAddress { get; set; }
        public UniMicroAddressModel ShippingAddress { get; set; }
        public dynamic DefaultPhone { get; set; }
        public dynamic DefaultEmail { get; set; }
        public List<dynamic> Addresses { get; set; }
        public List<dynamic> Contacts { get; set; }
        public int? InvoiceAddressID { get; set; }
    }

    public class UniMicroAddressModel
    {
        public int ID { get; set; }
        public int Digitool_ID { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public bool Deleted { get; set; }
    }
    public class UniMicroAddressWithGuid : UniMicroAddressModel
    {
        public string _createguid { get; set; }
    }

    public class UniMicroPhoneModel
    {
        public int ID { get; set; }
        public int Type { get; set; }
        public string Number { get; set; }
        public string CountryCode { get; set; }
        public string Description { get; set; }

    }

    public class UniMicroPhoneModelWithGuid : UniMicroPhoneModel
    {
        public string _createguid { get; set; }
    }

    public class UniMicroEmailModel
    {
        public int ID { get; set; }
        public string EmailAddress { get; set; }
        public string Description { get; set; }
    }

    public class UniMicroEmailModelWithGuid : UniMicroEmailModel
    {
        public string _createguid { get; set; }
    }


    public class UniMicroProduct
    {
        // [JsonConverter(typeof(NumericConverter<double>))]
        // public double? ListPrice { get; set; }
        public bool CalculateGrossPriceBasedOnNetPrice { get; set; }
        public string ExternalProductNumber { get; set; }
        public string Unit { get; set; }
        public string Name { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Type { get; set; }
        public int? VatTypeID { get; set; }
        public int? StatusCode { get; set; }
        // public int? DimensionsID { get; set; }
        public string PartName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool Deleted { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? PriceExVat { get; set; }
        public int ID { get; set; }
        // public int? ImageFileID { get; set; }
        public string UpdatedBy { get; set; }
        public int? AccountID { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? PriceIncVat { get; set; }
        public string CreatedBy { get; set; }
        // public int? VariansParentID { get; set; }
        // public int? DefaultProductCategoryID { get; set; }
        public string Description { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? AverageCost { get; set; }
        public UniMicroDimensions Dimensions { get; set; }
        public Dictionary<string, object> _validationResults { get; set; }
    }
    public class UniValidationResults
    {
        public int ID { get; set; }
        public int EntityID { get; set; }
        public string PropertyName { get; set; }
        public string EntityType { get; set; }
        public string Message { get; set; }
        public int Level { get; set; }
        public object EntityValidationRule { get; set; }
    }
    public class UniMicroDimensions
    {
    }

    public class UniMicroDimensionsForInvoice : UniMicroDimensions
    {
        public int ID { get; set; }
        public int? ProjectID { get; set; }
    }

    public class UniMicroDimensionsForInvoiceItem : UniMicroDimensionsForInvoice
    {
        public int DepartmentID { get; set; }
    }

    public class UniMicroContactModel
    {
        public int ID { get; set; }
        public int Digitool_ID { get; set; }
        public int InfoID { get; set; }
        public int? StatusCode { get; set; }
        public string Comment { get; set; }
        public string Role { get; set; }
        public bool Deleted { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public UniMicroContactInfoModel Info { get; set; }
    }

    public class UniMicroContactModelWithGuid : UniMicroContactModel
    {
        public string _createguid { get; set; }
    }

    public class UniMicroContactInfoModel
    {
        public string Name { get; set; }
        public int DefaultPhoneID { get; set; }
        public UniMicroPhoneModel DefaultPhone { get; set; }
        public int? DefaultEmailID { get; set; }
        public UniMicroEmailModel DefaultEmail { get; set; }
        public bool Deleted { get; set; }
    }

    public class UniMicroContactInfoModelWithGuid : UniMicroContactInfoModel
    {
        public string _createguid { get; set; }
    }

    public class UniMicroProject
    {
        public string PlannedStartdate { get; set; }
        public int StatusCode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Description { get; set; }
        public int WorkPlaceAddressID { get; set; }
        public int ProjectNumberNumeric { get; set; }
        public string StartDate { get; set; }
        public string UpdatedBy { get; set; }
        public string ProjectLeadName { get; set; }
        public string PlannedEnddate { get; set; }
        public string Name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Amount { get; set; }
        public string ProjectNumber { get; set; }
        public int ID { get; set; }
        public int ProjectNumberSeriesID { get; set; }
        public string EndDate { get; set; }
        public int ProjectCustomerID { get; set; }
    }


    public class UniMicroCustomerOrder
    {
        public string ShippingCountryCode { get; set; }
        public int? CreditDays { get; set; }
        public string DeliveryMethod { get; set; }
        public string ShippingCountry { get; set; }
        public string SupplierOrgNumber { get; set; }
        public int StatusCode { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string InvoiceAddressLine1 { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? ContributionPercent { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? PayableRoundingCurrencyAmount { get; set; }
        public string FreeTxt { get; set; }
        public bool? UpdateCurrencyOnToInvoice { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? TaxInclusiveAmount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CurrencyExchangeRate { get; set; }
        public int? PaymentTermsID { get; set; }
        public string PaymentTerm { get; set; }
        public string OrderDate { get; set; }
        public bool? ReadyToInvoice { get; set; }
        public int? CustomerID { get; set; }
        public int? OrderNumber { get; set; }
        public int ID { get; set; }
        public string EmailAddress { get; set; }
        public string YourReference { get; set; }
        public string OurReference { get; set; }
        public string Comment { get; set; }
        public string CreatedBy { get; set; }
        public UniMicroDimensionsForInvoice DefaultDimensions { get; set; }
        public List<UniMicroCustomerOrderItem> Items { get; set; }
        public string DeliveryDate { get; set; }
        public string DeliveryTime { get; set; }
        public string DeliveryTerm { get; set; }
        public string DeliveryAddress { get; set; }
        public string InvoiceReference { get; set; }
        public int? CurrencyCodeID { get; set; }
    }

    public class UniMicroCustomerOrderItem
    {

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DiscountPercent { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SumVatCurrency { get; set; }
        public int? SortIndex { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SumTotalIncVatCurrency { get; set; }
        public int? VatTypeID { get; set; }
        public int? AccountID { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PriceExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SumTotalExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SumTotalExVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SumVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? VatPercent { get; set; }
        public int? ProductID { get; set; }
        public int ID { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PriceIncVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SumCostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DiscountCurrency { get; set; }
        public string ItemText { get; set; }
        public string Comment { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PriceExVatCurrency { get; set; }
        public int? CurrencyCodeID { get; set; }
        public string Unit { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Discount { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? NumberOfItems { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SumTotalIncVat { get; set; }
        public UniMicroDimensions Dimensions { get; set; }
        public bool _isDirty { get; set; }
        public string _createguid { get; set; }
    }


    public class UniMicroInvoice
    {
        public int ID { get; set; }
        public string InvoiceDate { get; set; }
        public int? InvoiceNumber { get; set; }
        public string PaymentDueDate { get; set; }
        public string OurReference { get; set; }
        public int? CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string YourReference { get; set; }
        public int CurrencyCodeID { get; set; }
        public decimal CurrencyExchangeRate { get; set; }
        public List<UniMicroInvoiceItem> Items { get; set; }
        public string Comment { get; set; }
        public int? PaymentInfoTypeID { get; set; }
        public int? DistributionPlanID { get; set; }
        public UniMicroDimensionsForInvoice DefaultDimensions { get; set; }
    }

    public class UniMicroInvoiceItem
    {
        public int? ProductID { get; set; }
        public string ItemText { get; set; }
        public string Unit { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double NumberOfItems { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceExVat { get; set; }
        public int? AccountID { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SumVat { get; set; }
        public bool _isDirty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SumVatCurrency { get; set; }
        public string _createguid { get; set; }
        public int? VatTypeID { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceIncVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceExVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceIncVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal VatPercent { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SumTotalExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SumTotalIncVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SumTotalExVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SumTotalIncVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DiscountPercent { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Discount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DiscountCurrency { get; set; }

        public string Comment { get; set; }
        public int? SortIndex { get; set; }
        public UniMicroDimensionsForInvoiceItem Dimensions { get; set; }
    }

    public class UniMicroInvoiceResponse : UniMicroInvoice
    {
        public int ID { get; set; }
    }

    public class UniMicroCurrency
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class UniMicroPaymentTerm
    {
        public int CreditDays { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public int TermsType { get; set; }
    }

    public class UniMicroOrderModel
    {
        public Dictionary<string, object> CustomValues { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TaxExclusiveAmount { get; set; }
        
        public object PaymentTerm { get; set; }
        public bool? ReadyToInvoice { get; set; }
        public string InvoiceReceiverName { get; set; }
        public object PrintStatus { get; set; }
        public object DeliveryTerm { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string CreatedBy { get; set; }
        public int? DefaultSellerID { get; set; }
        public int? PaymentTermsID { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PayableRoundingAmount { get; set; }
        
        public string ShippingPostalCode { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? VatTotalsAmountCurrency { get; set; }
        
        public int? VatTypeID { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CostPriceAmount { get; set; }
        
        public bool? UpdateCurrencyOnToInvoice { get; set; }
        public string ShippingAddressLine3 { get; set; }
        public bool? UpdateCurrencyAmountsOnDateChange { get; set; }
        public int? DeliveryTermsID { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ContributionPercent { get; set; }
        
        public string InvoiceCountry { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TaxExclusiveAmountCurrency { get; set; }
        
        public string InternalNote { get; set; }
        public string InvoiceCity { get; set; }
        public string DeliveryName { get; set; }
        public string InvoicePostalCode { get; set; }
        public string EmailAddress { get; set; }
        public int? StatusCode { get; set; }
        public string OurReference { get; set; }
        public object SalesPerson { get; set; }
        public string InvoiceCountryCode { get; set; }
        public string Requisition { get; set; }
        public object DeliveryMethod { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TaxInclusiveAmount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RestAmountCurrency { get; set; }
        
        public object CustomerPerson { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string ShippingAddressLine1 { get; set; }
        public int? OrderNumberSeriesID { get; set; }
        public string UpdatedBy { get; set; }
        public string FreeTxt { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? CurrencyCodeID { get; set; }
        public int? DefaultDimensionsID { get; set; }
        public string InvoiceAddressLine3 { get; set; }
        public int? UseReportID { get; set; }
        public string YourReference { get; set; }
        public string InvoiceAddressLine1 { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CurrencyExchangeRate { get; set; }
        
        public int? CustomerID { get; set; }
        public int? DistributionPlanID { get; set; }
        public int ID { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RestExclusiveAmountCurrency { get; set; }
        
        public string ShippingCountry { get; set; }
        public string ContractDocumentReference { get; set; }
        public int? AccrualID { get; set; }
        public int? CreditDays { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? VatTotalsAmount { get; set; }
        
        public string ShippingCity { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TaxInclusiveAmountCurrency { get; set; }
        
        public string Comment { get; set; }
        public int? OrderNumber { get; set; }
        public string SupplierOrgNumber { get; set; }
        public string InvoiceAddressLine2 { get; set; }
        public int? PaymentInfoTypeID { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ContributionMarginAmount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PayableRoundingCurrencyAmount { get; set; }
        
        public string CustomerOrgNumber { get; set; }
        public string ShippingAddressLine2 { get; set; }
        public string ShippingCountryCode { get; set; }
        public string CustomerName { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class UniMicroEventResponse
    {
        public string EventType { get; set; }
        public string EntityName { get; set; }
        public object Entity { get; set; }
        public int EntityID { get; set; }
        public string MessageID { get; set; }
        public string SessionID { get; set; }
        public DateTime TimeStamp { get; set; }
        public string CompanyKey { get; set; }
        public string Reason { get; set; }
    }
}
