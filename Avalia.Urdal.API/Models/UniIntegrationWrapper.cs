using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class UniIntegrationWrapper
    {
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

    public class UniMicroCustomerModel
    {
        public int ID { get; set; }
        public int CustomerNumber { get; set; }
        public string OrgNumber { get; set; }
        public bool? IsPrivate { get; set; }
        public UniMicroCustomerInfoModel Info { get; set; }
        public string ReminderEmailAddress { get; set; }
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
        public  int? InvoiceAddressID { get; set; }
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
        public double ListPrice { get; set; }
        public bool CalculateGrossPriceBasedOnNetPrice { get; set; }
        public string ExternalProductNumber { get; set; }
        public string Unit { get; set; }
        public string Name { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Type { get; set; }
        public int VatTypeID { get; set; }
        public int? StatusCode { get; set; }
        public int DimensionsID { get; set; }
        public string PartName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool Deleted { get; set; }
        public double PriceExVat { get; set; }
        public int ID { get; set; }
        public int ImageFileID { get; set; }
        public string UpdatedBy { get; set; }
        public int? AccountID { get; set; }
        public double CostPrice { get; set; }
        public double PriceIncVat { get; set; }
        public string CreatedBy { get; set; }
        public int VariansParentID { get; set; }
        public int DefaultProductCategoryID { get; set; }
        public string Description { get; set; }
        public double AverageCost { get; set; }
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
        public int? ProjectID { get; set; }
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


    public class UniMicroCustomerInvoice
    {
        public string PaymentDueDate { get; set; }
        public int InvoiceType { get; set; }
        public int CreditDays { get; set; }
        public int ID { get; set; }
        public string DeliveryTerm { get; set; }
        public string InvoiceAddressLine2 { get; set; }
        public string ContractDocumentReference { get; set; }
        public string YourReference { get; set; }
        public string InvoiceCountry { get; set; }
        public string SupplierOrgNumber { get; set; }
        public string ShippingAddressLine3 { get; set; }
        public string CustomerOrgNumber { get; set; }
        public string CustomerPerson { get; set; }
        public string DeliveryMethod { get; set; }
        public string FreeTxt { get; set; }
        public double VatTotalsAmount { get; set; }
        public string CustomerName { get; set; }
        public int? CurrencyCodeID { get; set; }
        public string ShippingPostalCode { get; set; }
        public double CostPriceAmount { get; set; }
        public int? PrintStatus { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public double ContributionMarginAmount { get; set; }
        public bool CreatedFromJournalEntry { get; set; }
        public int? InvoiceReferenceID { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceAddressLine3 { get; set; }
        public bool Credited { get; set; }
        public string OurReference { get; set; }
        public string InvoicePostalCode { get; set; }
        public string Comment { get; set; }
        public string InvoiceCity { get; set; }
        public string ShippingCountry { get; set; }
        public double TaxInclusiveAmountCurrency { get; set; }
        public string ShippingCity { get; set; }
        public double CurrencyExchangeRate { get; set; }
        public string ShippingAddressLine2 { get; set; }
        public int StatusCode { get; set; }
        public string InvoiceNumber { get; set; }
        public string InternalNote { get; set; }
        public string ShippingAddressLine1 { get; set; }
        public double TaxInclusiveAmount { get; set; }
        public double TaxExclusiveAmountCurrency { get; set; }
        public string CreatedBy { get; set; }
        public string InvoiceCountryCode { get; set; }
        public string ShippingCountryCode { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool DontSendReminders { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public double TaxExclusiveAmount { get; set; }
        public string InvoiceReceiverName { get; set; }
        public string InvoiceAddressLine1 { get; set; }
        public string DeliveryName { get; set; }
        public string SalesPerson { get; set; }
        public bool MergeAttachments { get; set; }
        public string PaymentInformation { get; set; }
        public string EmailAddress { get; set; }
        public bool Deleted { get; set; }
        public int? CustomerID { get; set; }
        public string PaymentTerm { get; set; }
        public List<UniMicroCustomerInvoiceItem> Items { get; set; }
        // public string ExternalDebtCollectionReference { get; set; }
        // public double RestAmount { get; set; }
        // public double ContributionPercent { get; set; }
        // public string Requisition { get; set; }
        // public double VatTotalsAmountCurrency { get; set; }
        // public double RestAmountCurrency { get; set; }
        // public int AccrualID { get; set; }
        // public double PayableRoundingAmount { get; set; }
        // public string AmountRegards { get; set; } 
        // public int DistributionPlanID { get; set; }
        // public int BankAccountID { get; set; }
        // public int DefaultDimensionsID { get; set; }
        // public string ExternalDebtCollectionUrl { get; set; }
        // public int PaymentInfoTypeID { get; set; }
        // public bool UpdateCurrencyAmountsOnDateChange { get; set; }
        // public int DeliveryTermsID { get; set; }
        // public string ExternalDebtCollectionNotes { get; set; }
        // public int PaymentTermsID { get; set; }
        // public int CollectorStatusCode { get; set; }
        // public double CreditedAmount { get; set; }
        // public int InvoiceNumberSeriesID { get; set; }
        // public string Payment { get; set; }
        //public double PayableRoundingCurrencyAmount { get; set; }
        // public int UseReportID { get; set; }
        // public double CreditedAmountCurrency { get; set; }
        // public int DefaultSellerID { get; set; }
        // public string ExternalReference { get; set; }
        // public int JournalEntryID { get; set; }
        // public List<UniMicroPayment> Payments { get; set; }
        // public UniMicroTerms PaymentTerms { get; set; }
        // public UniMicroTerms DeliveryTerms { get; set; }
        // public int ExternalStatus { get; set; }
        // public string PaymentID { get; set; }
        // public UniMicroDimensions DefaultDimensions { get; set; }
        // public UniMicroAccrual Accrual { get; set; }
        // public UniMicroSeller DefaultSeller { get; set; }
        // public List<UniMicroCustomerInvoiceReminder> CustomerInvoiceReminders { get; set; }
        // public List<UniMicroSellerLink> Sellers { get; set; }
        // public UniMicroDistributionPlan DistributionPlan { get; set; }
    }

    public class UniMicroDistributionPlan
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public int StatusCode { get; set; }
        public string EntityType { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool Deleted { get; set; }
        // public List<DistributionPlanElement> Elements { get; set; }
    }

    public class UniMicroCustomerInvoiceReminder
    {
        public double RestAmount { get; set; }
        public string Title { get; set; }
        public DateTime RemindedDate { get; set; }
        public int CustomerInvoiceID { get; set; }
        public int CreatedByReminderRuleID { get; set; }
        public int ID { get; set; }
        public double RestAmountCurrency { get; set; }
        public double ReminderFee { get; set; }
        public double InterestFee { get; set; }
        public double ReminderFeeCurrency { get; set; }
        public int CurrencyCodeID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime DueDate { get; set; }
        public bool Notified { get; set; }
        public double DebtCollectionFeeCurrency { get; set; }
        public int ReminderRuleType { get; set; }
        public double CurrencyExchangeRate { get; set; }
        public int StatusCode { get; set; }
        public double InterestFeeCurrency { get; set; }
        public string Description { get; set; }
        public double DebtCollectionFee { get; set; }
        public string CreatedBy { get; set; }
        public int ReminderNumber { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int DimensionsID { get; set; }
        public int RunNumber { get; set; }
        public string EmailAddress { get; set; }
        public bool Deleted { get; set; }
        public List<UniMicroPayment> Payments { get; set; }
    }


    public class UniMicroSeller
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public int DefaultDimensionsID { get; set; }
        public int StatusCode { get; set; }
        public int TeamID { get; set; }
        public string CreatedBy { get; set; }
        public int EmployeeID { get; set; }
        public bool DefaultOurReference { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool Deleted { get; set; }
        public UniMicroDimensions DefaultDimensions { get; set; }
    }

    public class UniMicroSellerLink
    {
        public int? CustomerQuoteID { get; set; }
        public int? CustomerInvoiceID { get; set; }
        public int ID { get; set; }
        public int? CustomerOrderID { get; set; }
        public int? Percent { get; set; }
        public double Amount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? SellerID { get; set; }
        public int? StatusCode { get; set; }
        public int? RecurringInvoiceID { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Deleted { get; set; }
        public int? CustomerID { get; set; }
    }

    public class UniMicroSupplier
    {
        public bool HasDirectDebit { get; set; }
        public int CreditDays { get; set; }
        public int ID { get; set; }
        public int CostAllocationID { get; set; }
        public string OrgNumber { get; set; }
        public string Localization { get; set; }
        public string PeppolAddress { get; set; }
        public int CurrencyCodeID { get; set; }
        public string GLN { get; set; }
        public DateTime CreatedAt { get; set; }
        public string WebUrl { get; set; }
        public int SubAccountNumberSeriesID { get; set; }
        public int BusinessRelationID { get; set; }
        public int StatusCode { get; set; }
        public bool SelfEmployed { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int DimensionsID { get; set; }
        public bool Deleted { get; set; }
        public int SupplierNumber { get; set; }
        // public BusinessRelation Info { get; set; }
        public UniMicroDimensions Dimensions { get; set; }
        public UniMicroCostAllocation CostAllocation { get; set; }
    }

    public class UniMicroCostAllocation
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int StatusCode { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Deleted { get; set; }
        // public List<CostAllocationItem> Items { get; set; }
    }

    public class UniMicroSupplierInvoice
    {
        public int ReinvoicedStatusCode { get; set; }
        public DateTime? PaymentDueDate { get; set; }
        public double RestAmount { get; set; }
        public int InvoiceType { get; set; }
        public int CreditDays { get; set; }
        public int ID { get; set; }
        public string DeliveryTerm { get; set; }
        public string InvoiceAddressLine2 { get; set; }
        public string Requisition { get; set; }
        public double VatTotalsAmountCurrency { get; set; }
        public double RestAmountCurrency { get; set; }
        public string YourReference { get; set; }
        public bool MarkedAsCompletedOnProject { get; set; }
        public string InvoiceCountry { get; set; }
        public string SupplierOrgNumber { get; set; }
        public int ReInvoiceID { get; set; }
        public double PayableRoundingAmount { get; set; }
        public DateTime LastReinvoicedAt { get; set; }
        public string ShippingAddressLine3 { get; set; }
        public int PaymentStatus { get; set; }
        public string CustomerOrgNumber { get; set; }
        public string CustomerPerson { get; set; }
        public string DeliveryMethod { get; set; }
        public string FreeTxt { get; set; }
        public double VatTotalsAmount { get; set; }
        public int CurrencyCodeID { get; set; }
        public string AmountRegards { get; set; }
        public string ShippingPostalCode { get; set; }
        public int? PrintStatus { get; set; }
        public bool IsSentToPayment { get; set; }
        public DateTime CreatedAt { get; set; }
        public int BankAccountID { get; set; }
        public int InvoiceReferenceID { get; set; }
        public int DefaultDimensionsID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string InvoiceAddressLine3 { get; set; }
        public string InvoiceOriginType { get; set; }
        public bool Credited { get; set; }
        public string OurReference { get; set; }
        public string InvoicePostalCode { get; set; }
        public int ProjectID { get; set; }
        public string Comment { get; set; }
        public int FromBankAccountID { get; set; }
        public string InvoiceCity { get; set; }
        public int DeliveryTermsID { get; set; }
        public string ShippingCountry { get; set; }
        public double TaxInclusiveAmountCurrency { get; set; }
        public string ShippingCity { get; set; }
        public double CurrencyExchangeRate { get; set; }
        public string ShippingAddressLine2 { get; set; }
        public int StatusCode { get; set; }
        public int PaymentTermsID { get; set; }
        public string InvoiceNumber { get; set; }
        public double CreditedAmount { get; set; }
        public string InternalNote { get; set; }
        public string Payment { get; set; }
        public string ShippingAddressLine1 { get; set; }
        public double PayableRoundingCurrencyAmount { get; set; }
        public double TaxInclusiveAmount { get; set; }
        public double TaxExclusiveAmountCurrency { get; set; }
        public string CreatedBy { get; set; }
        public string InvoiceCountryCode { get; set; }
        public double CreditedAmountCurrency { get; set; }
        public string ShippingCountryCode { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string UpdatedBy { get; set; }
        public int SupplierID { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public double TaxExclusiveAmount { get; set; }
        public string InvoiceReceiverName { get; set; }
        public string InvoiceAddressLine1 { get; set; }
        public string DeliveryName { get; set; }
        public int JournalEntryID { get; set; }
        public string SalesPerson { get; set; }
        public string PaymentInformation { get; set; }
        public string PaymentID { get; set; }
        public bool Deleted { get; set; }
        public string PaymentTerm { get; set; }
        public List<UniMicroPayment> Payments { get; set; }
        public UniMicroJournalEntry JournalEntry { get; set; }
        public UniMicroDimensions DefaultDimensions { get; set; }
        public UniMicroSupplier Supplier { get; set; }
        public List<UniMicroSupplierInvoiceItem> Items { get; set; }
        public UniMicroReInvoice ReInvoice { get; set; }
    }

    public class UniMicroReInvoice
    {
        public int ID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int ReInvoicingType { get; set; }
        public int StatusCode { get; set; }
        public int ProductID { get; set; }
        public double TaxInclusiveAmount { get; set; }
        public int SupplierInvoiceID { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public double OwnCostShare { get; set; }
        public double TaxExclusiveAmount { get; set; }
        public double OwnCostAmount { get; set; }
        public bool Deleted { get; set; }
        public UniMicroSupplierInvoice SupplierInvoice { get; set; }
        public UniMicroProduct Product { get; set; }
        // public List<ReInvoiceItem> Items { get; set; }
    }

    public class UniMicroSupplierInvoiceItem
    {
        public double PriceExVatCurrency { get; set; }
        public double PriceIncVat { get; set; }
        public int ID { get; set; }
        public DateTime? InvoicePeriodEndDate { get; set; }
        public double Discount { get; set; }
        public bool CalculateGrossPriceBasedOnNetPrice { get; set; }
        public double SumTotalIncVat { get; set; }
        public double SumTotalExVatCurrency { get; set; }
        public double NumberOfItems { get; set; }
        public int CurrencyCodeID { get; set; }
        public double DiscountCurrency { get; set; }
        public string ItemText { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? InvoicePeriodStartDate { get; set; }
        public string AccountingCost { get; set; }
        public int SortIndex { get; set; }
        public double DiscountPercent { get; set; }
        public string Comment { get; set; }
        public string Unit { get; set; }
        public double CurrencyExchangeRate { get; set; }
        public int StatusCode { get; set; }
        public int ProductID { get; set; }
        public int SupplierInvoiceID { get; set; }
        public string CreatedBy { get; set; }
        public int? VatTypeID { get; set; }
        public double VatPercent { get; set; }
        public string UpdatedBy { get; set; }
        public double PriceExVat { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int DimensionsID { get; set; }
        public double SumTotalExVat { get; set; }
        public double SumTotalIncVatCurrency { get; set; }
        public bool Deleted { get; set; }
        public double SumVat { get; set; }
        public double SumVatCurrency { get; set; }
        public bool PriceSetByUser { get; set; }
        public UniMicroDimensions Dimensions { get; set; }
    }

    public class UniMicroTerms
    {
        public int CreditDays { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int StatusCode { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string TermsType { get; set; }
        public bool Deleted { get; set; }
    }

    public class UniMicroVatReport
    {
        public string InternalComment { get; set; }
        public string Title { get; set; }
        public string FeedbackResponse { get; set; }
        public int ID { get; set; }
        public bool IncludeOldPosts { get; set; }
        public string InstanceID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReportedDate { get; set; }
        public bool CompletedManually { get; set; }
        public bool IsNewVatReport { get; set; }
        public DateTime? ExecutedDate { get; set; }
        public int TerminPeriodID { get; set; }
        public string Comment { get; set; }
        public int StatusCode { get; set; }
        public int VatReportArchivedSummaryID { get; set; }
        public DateTime? FeedbackReceivedAt { get; set; }
        public string ExternalRefNo { get; set; }
        public string CreatedBy { get; set; }
        public string ValidationResponse { get; set; }
        public int VatReportTypeID { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int JournalEntryID { get; set; }
        public bool Deleted { get; set; }
        public UniMicroVatReportType VatReportType { get; set; }
        public UniMicroJournalEntry JournalEntry { get; set; }
        public List<UniMicroVatReportLine> ReportLines { get; set; }
    }

    public class UniMicroJournalEntry
    {
        public int ID { get; set; }
        public int FinancialYearID { get; set; }
        public int NumberSeriesTaskID { get; set; }
        public string ExternalSource { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int JournalEntryAccrualID { get; set; }
        public int StatusCode { get; set; }
        public string Description { get; set; }
        public string JournalEntryDraftGroup { get; set; }
        public string CreatedBy { get; set; }
        public int JournalEntryNumberNumeric { get; set; }
        public bool IsExternal { get; set; }
        public string JournalEntryNumber { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string ExternalReference { get; set; }
        public bool Deleted { get; set; }
        public int NumberSeriesID { get; set; }
        public List<UniMicroJournalEntryLine> Lines { get; set; }
        public List<UniMicroJournalEntryLineDraft> DraftLines { get; set; }
        public UniMicroAccrual JournalEntryAccrual { get; set; }
    }

    public class UniMicroJournalEntryLine
    {
        public string VatPostKey { get; set; }
        public double RestAmount { get; set; }
        public DateTime? VatDate { get; set; }
        public double AmountCurrency { get; set; }
        public int CustomerInvoiceID { get; set; }
        public int ID { get; set; }
        public int CustomerOrderID { get; set; }
        public string Signature { get; set; }
        public int CostAllocationID { get; set; }
        public double RestAmountCurrency { get; set; }
        public double Amount { get; set; }
        public int AccrualID { get; set; }
        public int VatReportID { get; set; }
        public int? AccountID { get; set; }
        public int ReferenceCreditPostID { get; set; }
        public int CurrencyCodeID { get; set; }
        public int ReferenceOriginalPostID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public int OriginalReferencePostID { get; set; }
        public int VatPeriodID { get; set; }
        public int PaymentInfoTypeID { get; set; }
        public int PaymentReferenceID { get; set; }
        public int BatchNumber { get; set; }
        public int PeriodID { get; set; }
        public double CurrencyExchangeRate { get; set; }
        public int StatusCode { get; set; }
        public string Description { get; set; }
        public string InvoiceNumber { get; set; }
        public int JournalEntryTypeID { get; set; }
        public int PostPostJournalEntryLineID { get; set; }
        public int JournalEntryLineDraftID { get; set; }
        public double TaxBasisAmountCurrency { get; set; }
        public DateTime? RegisteredDate { get; set; }
        public double TaxBasisAmount { get; set; }
        public int SupplierInvoiceID { get; set; }
        public string CreatedBy { get; set; }
        public int VatJournalEntryPostID { get; set; }
        public int VatTypeID { get; set; }
        public int JournalEntryNumberNumeric { get; set; }
        public double VatPercent { get; set; }
        public bool IsExternal { get; set; }
        public string JournalEntryNumber { get; set; }
        public string UpdatedBy { get; set; }
        public int SubAccountID { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? FinancialDate { get; set; }
        public int DimensionsID { get; set; }
        public int JournalEntryID { get; set; }
        public double VatDeductionPercent { get; set; }
        public int OriginalJournalEntryPost { get; set; }
        public string PaymentID { get; set; }
        public bool Deleted { get; set; }
        public UniMicroJournalEntry JournalEntry { get; set; }
        public UniMicroJournalEntryLine VatJournalEntryPost { get; set; }
        public UniMicroJournalEntryLine ReferenceCreditPost { get; set; }
        public UniMicroJournalEntryLine OriginalReferencePost { get; set; }
        public UniMicroJournalEntryLine ReferenceOriginalPost { get; set; }
        public UniMicroDimensions Dimensions { get; set; }
        public UniMicroAccrual Accrual { get; set; }
        public UniMicroJournalEntryLineDraft JournalEntryLineDraft { get; set; }
        public UniMicroCostAllocation CostAllocation { get; set; }
    }

    public class UniMicroAccrual
    {
        public int ID { get; set; }
        public int AccrualJournalEntryMode { get; set; }
        public int ResultAccountID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int BalanceAccountID { get; set; }
        public int StatusCode { get; set; }
        public int JournalEntryLineDraftID { get; set; }
        public double AccrualAmount { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Deleted { get; set; }
        public UniMicroJournalEntryLineDraft JournalEntryLineDraft { get; set; }
        // public List<AccrualPeriod> Periods { get; set; }
    }

    public class UniMicroJournalEntryLineDraft
    {
        public string VatPostKey { get; set; }
        public DateTime VatDate { get; set; }
        public double AmountCurrency { get; set; }
        public int CustomerInvoiceID { get; set; }
        public int ID { get; set; }
        public int CustomerOrderID { get; set; }
        public string Signature { get; set; }
        public int CostAllocationID { get; set; }
        public double Amount { get; set; }
        public int AccrualID { get; set; }
        public int? AccountID { get; set; }
        public int CurrencyCodeID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime DueDate { get; set; }
        public int VatPeriodID { get; set; }
        public int PaymentInfoTypeID { get; set; }
        public int PaymentReferenceID { get; set; }
        public int BatchNumber { get; set; }
        public int PeriodID { get; set; }
        public double CurrencyExchangeRate { get; set; }
        public int StatusCode { get; set; }
        public string Description { get; set; }
        public string InvoiceNumber { get; set; }
        public int JournalEntryTypeID { get; set; }
        public int PostPostJournalEntryLineID { get; set; }
        public double TaxBasisAmountCurrency { get; set; }
        public DateTime RegisteredDate { get; set; }
        public double TaxBasisAmount { get; set; }
        public int SupplierInvoiceID { get; set; }
        public string CreatedBy { get; set; }
        public int VatTypeID { get; set; }
        public int JournalEntryNumberNumeric { get; set; }
        public double VatPercent { get; set; }
        public bool IsExternal { get; set; }
        public string JournalEntryNumber { get; set; }
        public string UpdatedBy { get; set; }
        public int SubAccountID { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? FinancialDate { get; set; }
        public int? DimensionsID { get; set; }
        public int? JournalEntryID { get; set; }
        public double VatDeductionPercent { get; set; }
        public string PaymentID { get; set; }
        public bool Deleted { get; set; }
        public UniMicroDimensions Dimensions { get; set; }
        public UniMicroAccrual Accrual { get; set; }
        public UniMicroCostAllocation CostAllocation { get; set; }
    }

    public class UniMicroVatReportLine
    {
        public int ID { get; set; }
        public int VatReportID { get; set; }
        public string StructuredNote { get; set; }
        public string Note { get; set; }
        public DateTime? CreatedAt { get; set; }
        public double AmountVat { get; set; }
        public double AmountBasis { get; set; }
        public bool IsMultipleLines { get; set; }
        public double Rate { get; set; }
        public string VatCode { get; set; }
        public int StatusCode { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int VatCodeGroupID { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Specification { get; set; }
        public string VatCodeInternal { get; set; }
        public bool Deleted { get; set; }
    }

    public class UniMicroVatReportType
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int StatusCode { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Deleted { get; set; }
    }

    public class UniMicroPayment
    {
        public double AmountCurrency { get; set; }
        public int CustomerInvoiceID { get; set; }
        public int ID { get; set; }
        public string SerialNumberOrAcctSvcrRef { get; set; }
        public bool IsCustomerPayment { get; set; }
        public int ToBankAccountID { get; set; }
        public double BankChargeAmount { get; set; }
        public double Amount { get; set; }
        public int CustomerInvoiceReminderID { get; set; }
        public int VatReportID { get; set; }
        public int PaymentStatusReportFileID { get; set; }
        public bool ReconcilePayment { get; set; }
        public string Domain { get; set; }
        public int CurrencyCodeID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsPaymentCancellationRequest { get; set; }
        public bool AutoJournal { get; set; }
        public string XmlTagPmtInfIdReference { get; set; }
        public string XmlTagEndToEndIdReference { get; set; }
        public int FromBankAccountID { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string TransactionID { get; set; }
        public bool IsPaymentClaim { get; set; }
        public double CurrencyExchangeRate { get; set; }
        public int BusinessRelationID { get; set; }
        public int StatusCode { get; set; }
        public string Description { get; set; }
        public string InvoiceNumber { get; set; }
        public int SupplierInvoiceID { get; set; }
        public string Debtor { get; set; }
        public string CreatedBy { get; set; }
        public string InPaymentID { get; set; }
        public int PaymentNotificationReportFileID { get; set; }
        public int PaymentBatchID { get; set; }
        public bool IsExternal { get; set; }
        public string UpdatedBy { get; set; }
        public string OcrPaymentStrings { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int PaymentCodeID { get; set; }
        public int JournalEntryID { get; set; }
        public string ExternalBankAccountNumber { get; set; }
        public string StatusText { get; set; }
        public string Proprietary { get; set; }
        public string PaymentID { get; set; }
        public bool Deleted { get; set; }
        public UniMicroVatReport VatReport { get; set; }
        public UniMicroCustomerInvoice CustomerInvoice { get; set; }
        public UniMicroSupplierInvoice SupplierInvoice { get; set; }
        public UniMicroCustomerInvoiceReminder CustomerInvoiceReminder { get; set; }
    }

    public class UniMicroCustomerInvoiceItem
    {
        public double? PriceExVatCurrency { get; set; }
        public double? PriceIncVatCurrency { get; set; }
        public int? CustomerInvoiceID { get; set; }
        public double? PriceIncVat { get; set; }
        public int? ItemSourceID { get; set; }
        public int ID { get; set; }
        public double? ContributionPercent { get; set; }
        public string BuyersItemIdentification { get; set; }
        public DateTime? InvoicePeriodEndDate { get; set; }
        public double? Discount { get; set; }
        public double? ContributionMargin { get; set; }
        public bool CalculateGrossPriceBasedOnNetPrice { get; set; }
        public int? AccountID { get; set; }
        public double? SumTotalIncVat { get; set; }
        public double? SumTotalExVatCurrency { get; set; }
        public double? NumberOfItems { get; set; }
        public int? CurrencyCodeID { get; set; }
        public double? DiscountCurrency { get; set; }
        public string ItemText { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? InvoicePeriodStartDate { get; set; }
        public double? SumCostPrice { get; set; }
        public string AccountingCost { get; set; }
        public int SortIndex { get; set; }
        public double? DiscountPercent { get; set; }
        public string OrderLineReference { get; set; }
        public string Comment { get; set; }
        public string Unit { get; set; }
        public double? CurrencyExchangeRate { get; set; }
        public int StatusCode { get; set; }
        public int? ProductID { get; set; }
        public double? CostPrice { get; set; }
        public string CreatedBy { get; set; }
        public int? VatTypeID { get; set; }
        public double? VatPercent { get; set; }
        public string UpdatedBy { get; set; }
        public double? PriceExVat { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? DimensionsID { get; set; }
        public double? SumTotalExVat { get; set; }
        public double? SumTotalIncVatCurrency { get; set; }
        public bool Deleted { get; set; }
        public double? SumVat { get; set; }
        public double? SumVatCurrency { get; set; }
        public bool? PriceSetByUser { get; set; }
        public UniMicroDimensions Dimensions { get; set; }
        // public ItemSource ItemSource { get; set; }
    }

    public class UniMicroProject
    {
        public string PlannedStartdate { get; set; }
        public int StatusCode { get; set; }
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
        public decimal Amount { get; set; }
        public string ProjectNumber { get; set; }
        public bool Deleted { get; set; }
        public int ID { get; set; }
        public int ProjectNumberSeriesID { get; set; }
        public int AGAZoneID { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public string EndDate { get; set; }
        public int DimensionsID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int ProjectCustomerID { get; set; }
        // public ProjectCustomer ProjectCustomer { get; set; }
        // public WorkPlaceAddress WorkPlaceAddress { get; set; }
        // public List<ProjectTask> ProjectTasks { get; set; }
        // public List<ProjectResource> ProjectResources { get; set; }
    }


    //public class UniMicroCustomerOrder
    //{
    //    public string ShippingCountryCode { get; set; }
    //    public int CreditDays { get; set; }
    //    public string DeliveryMethod { get; set; }
    //    public string ShippingCountry { get; set; }
    //    public string SupplierOrgNumber { get; set; }
    //    public int StatusCode { get; set; }
    //    public DateTime? UpdatedAt { get; set; }
    //    public string InvoiceAddressLine1 { get; set; }
    //    public double? ContributionPercent { get; set; }
    //    public double PayableRoundingCurrencyAmount { get; set; }
    //    public string FreeTxt { get; set; }
    //    public bool UpdateCurrencyOnToInvoice { get; set; }
    //    public double TaxInclusiveAmount { get; set; }
    //    public double CurrencyExchangeRate { get; set; }
    //    public int PaymentTermsID { get; set; }
    //    public string PaymentTerm { get; set; }
    //    public string OrderDate { get; set; }
    //    public string InvoiceAddressLine3 { get; set; }
    //    public double TaxExclusiveAmountCurrency { get; set; }
    //    public string CustomerPerson { get; set; }
    //    public string InvoiceCity { get; set; }
    //    public int PaymentInfoTypeID { get; set; }
    //    public int DefaultSellerID { get; set; }
    //    public string ShippingAddressLine2 { get; set; }
    //    public string InvoiceReceiverName { get; set; }
    //    public string InvoiceCountryCode { get; set; }
    //    public int? PrintStatus { get; set; }
    //    public string InvoiceCountry { get; set; }
    //    public string InvoicePostalCode { get; set; }
    //    public string CustomerName { get; set; }
    //    public string InvoiceAddressLine2 { get; set; }
    //    public bool ReadyToInvoice { get; set; }
    //    public int CustomerID { get; set; }
    //    public int OrderNumber { get; set; }
    //    public string SalesPerson { get; set; }
    //    public double TaxExclusiveAmount { get; set; }
    //    public double RestAmountCurrency { get; set; }
    //    public string DeliveryName { get; set; }
    //    public double RestExclusiveAmountCurrency { get; set; }
    //    public string UpdatedBy { get; set; }
    //    public double VatTotalsAmount { get; set; }
    //    public string Requisition { get; set; }
    //    public string ShippingCity { get; set; }
    //    public double VatTotalsAmountCurrency { get; set; }
    //    public int AccrualID { get; set; }
    //    public double PayableRoundingAmount { get; set; }
    //    public int DistributionPlanID { get; set; }
    //    public string ShippingPostalCode { get; set; }
    //    public string DeliveryTerm { get; set; }
    //    public string InternalNote { get; set; }
    //    public string ShippingAddressLine1 { get; set; }
    //    public bool Deleted { get; set; }
    //    public int ID { get; set; }
    //    public string EmailAddress { get; set; }
    //    public string YourReference { get; set; }
    //    public double TaxInclusiveAmountCurrency { get; set; }
    //    public int DeliveryTermsID { get; set; }
    //    public int DefaultDimensionsID { get; set; }
    //    public string OurReference { get; set; }
    //    public string ShippingAddressLine3 { get; set; }
    //    public bool UpdateCurrencyAmountsOnDateChange { get; set; }
    //    public double CostPriceAmount { get; set; }
    //    public int OrderNumberSeriesID { get; set; }
    //    public string Comment { get; set; }
    //    public double ContributionMarginAmount { get; set; }
    //    public int CurrencyCodeID { get; set; }
    //    public string ContractDocumentReference { get; set; }
    //    public string CreatedBy { get; set; }
    //    public string CustomerOrgNumber { get; set; }
    //    public DateTime? CreatedAt { get; set; }
    //    public int UseReportID { get; set; }
    //    public DateTime? DeliveryDate { get; set; }
    //    public UniMicroAccrual Accrual { get; set; }
    //    public UniMicroTerms PaymentTerms { get; set; }
    //    public UniMicroTerms DeliveryTerms { get; set; }
    //    public UniMicroDimensions DefaultDimensions { get; set; }
    //    public List<UniMicroCustomerOrderItem> Items { get; set; }
    //    public UniMicroSeller DefaultSeller { get; set; }
    //    public List<UniMicroSellerLink> Sellers { get; set; }
    //}

    //public class UniMicroCustomerOrderItem
    //{
    //    public int? StatusCode { get; set; }
    //    public string BuyersItemIdentification { get; set; }
    //    public decimal? DiscountPercent { get; set; }
    //    public DateTime? UpdatedAt { get; set; }
    //    public decimal? ContributionPercent { get; set; }
    //    public decimal? SumVatCurrency { get; set; }
    //    public int? SortIndex { get; set; }
    //    public decimal? CurrencyExchangeRate { get; set; }
    //    public string OrderLineReference { get; set; }
    //    public decimal? SumTotalIncVatCurrency { get; set; }
    //    public int? VatTypeID { get; set; }
    //    public bool? PriceSetByUser { get; set; }
    //    public bool? ReadyToInvoice { get; set; }
    //    public string UpdatedBy { get; set; }
    //    public bool? CalculateGrossPriceBasedOnNetPrice { get; set; }
    //    public int? AccountID { get; set; }
    //    public decimal? PriceExVat { get; set; }
    //    public decimal? SumTotalExVat { get; set; }
    //    public decimal? SumTotalExVatCurrency { get; set; }
    //    public decimal? SumVat { get; set; }
    //    public decimal? VatPercent { get; set; }
    //    public int? ProductID { get; set; }
    //    public int? ItemSourceID { get; set; }
    //    public bool Deleted { get; set; }
    //    public int ID { get; set; }
    //    public decimal? PriceIncVat { get; set; }
    //    public int? CustomerOrderID { get; set; }
    //    public decimal? SumCostPrice { get; set; }
    //    public decimal? DiscountCurrency { get; set; }
    //    public string ItemText { get; set; }
    //    public string Comment { get; set; }
    //    public decimal? CostPrice { get; set; }
    //    public decimal? PriceExVatCurrency { get; set; }
    //    public int? CurrencyCodeID { get; set; }
    //    public string Unit { get; set; }
    //    public decimal? Discount { get; set; }
    //    public int? DimensionsID { get; set; }
    //    public double? NumberOfItems { get; set; }
    //    public string CreatedBy { get; set; }
    //    public decimal? ContributionMargin { get; set; }
    //    public DateTime? CreatedAt { get; set; }
    //    public decimal? SumTotalIncVat { get; set; }
    //    public UniMicroDimensions Dimensions { get; set; }
    //    // public UniMicroIt ItemSource { get; set; }
    //}


    public class UniMicroInvoice
    {
        public string InvoiceDate { get; set; }
        public int? InvoiceNumber { get; set; }
        public string PaymentDueDate { get; set; }
        public string OurReference { get; set; }
        public int? CustomerID { get; set; }
        public string CustomerName { get; set; }

        public string YourReference { get; set; }

        public List<UniMicroInvoiceItem> Items { get; set; }

        public string Comment { get; set; }
        public int? PaymentInfoTypeID { get; set; }
        public int? DistributionPlanID { get; set; }
        public UniMicroDimensionsForInvoice DefaultDimensions { get; set; }
    }

    public class UniMicroInvoiceItem
    {
        public int ProductID { get; set; }
        public string ItemText { get; set; }
        public string Unit { get; set; }
        public double NumberOfItems { get; set; }
        public decimal PriceExVat { get; set; }
        public int AccountID { get; set; }
        public decimal SumVat { get; set; }
        public bool _isDirty { get; set; }
        public decimal SumVatCurrency { get; set; }
        public string _createguid { get; set; }
        public int VatTypeID { get; set; }
        public decimal PriceIncVat { get; set; }
        public decimal PriceExVatCurrency { get; set; }
        public decimal PriceIncVatCurrency { get; set; }
        public decimal VatPercent { get; set; }
        public decimal SumTotalExVat { get; set; }
        public decimal SumTotalIncVat { get; set; }
        public decimal SumTotalExVatCurrency { get; set; }
        public decimal SumTotalIncVatCurrency { get; set; }

        public decimal DiscountPercent { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountCurrency { get; set; }
        public string Comment { get; set; }
        public int SortIndex { get; set; }
    }

    public class UniMicroInvoiceResponse : UniMicroInvoice
    {
        public int ID { get; set; }
    }
}
