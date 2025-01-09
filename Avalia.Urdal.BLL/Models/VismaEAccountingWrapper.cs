using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class VismaEAccountingWrapper
    {
    }

    public class VismaEAccountingErrorResponse
    {
        public int ErrorCode { get; set; }
        public string DeveloperErrorMessage { get; set; }
        public string ErrorId { get; set; }
        public object Errors { get; set; }
    }

    public class VismaEAccountingPaginationMeta
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalNumberOfPages { get; set; }
        public int TotalNumberOfResults { get; set; }
        public DateTime ServerTimeUtc { get; set; }
    }

    public class VismaEAccountingPaginationResult<T>
    {
        // public Meta Meta { get; set; }
        public List<T> Data { get; set; }
    }

    public class VismaEAccountingArticleUnit
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Abbreviation { get; set; }
        public string AbbreviationEnglish { get; set; }
    }

    public class VismaEAccountingTermsOfPayment
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NameEnglish { get; set; }
        public int? NumberOfDays { get; set; }
        public int? TermsOfPaymentTypeId { get; set; }
        public string TermsOfPaymentTypeText { get; set; }
        public bool? AvailableForSales { get; set; }
        public bool? AvailableForPurchase { get; set; }
    }

    public class VismaEAccountingArticleAccountCoding
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NameEnglish { get; set; }
        public string Type { get; set; }
        public string VatRate { get; set; }
        public bool? IsActive { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? VatRatePercent { get; set; }
        public int? DomesticSalesSubjectToReversedConstructionVatAccountNumber { get; set; }
        public int? DomesticSalesSubjectToVatAccountNumber { get; set; }
        public int? DomesticSalesVatExemptAccountNumber { get; set; }
        public int? ForeignSalesSubjectToMossAccountNumber { get; set; }
        public int? ForeignSalesSubjectToThirdPartySalesAccountNumber { get; set; }
        public int? ForeignSalesSubjectToVatWithinEuAccountNumber { get; set; }
        public int? ForeignSalesVatExemptOutsideEuAccountNumber { get; set; }
        public int? ForeignSalesVatExemptWithinEuAccountNumber { get; set; }
        public int? DomesticSalesVatCodeExemptAccountNumber { get; set; }
        public DateTime? ChangedUtc { get; set; }
    }

    public class VismaEAccountingApprovalSettings
    {
        public bool? UsesSupplierInvoiceApproval { get; set; }
        public bool? UsesVatReportApproval { get; set; }
    }

    public class VismaEAccountingAutoInvoice
    {
        public int? AutoInvoiceActivationStatus { get; set; }
        public int? AutoInvoiceB2CStatus { get; set; }
        public int? AutoInvoiceInboundStatus { get; set; }
    }

    public class VismaEAccountingCompanyGreenTechnologySettings
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? GreenTechnologyDeductionMaxAmount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SollarCellDiscountPercentage { get; set; }
    }

    public class VismaEAccountingCompanyRotRutSettings
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RutMaxAmountForPersBelow65Year { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RutMaxAmountForPersOver65Year { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RutReducedInvoicingPercent { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RotReducedInvoicingMaxAmount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RotReducedInvoicingPercent { get; set; }
    }

    public class VismaEAccountingCompanyText
    {
        public string CustomerInvoiceTextDomestic { get; set; }
        public string CustomerInvoiceTextForeign { get; set; }
        public string OrderTextDomestic { get; set; }
        public string OrderTextForeign { get; set; }
        public string OverDueTextDomestic { get; set; }
        public string OverDueTextForeign { get; set; }
    }

    public class VismaEAccountingCompanySettings
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string MobilePhone { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string CountryCode { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string Website { get; set; }
        public string OurReference { get; set; }
        public string CurrencyCode { get; set; }
        public string TermsOfPaymentId { get; set; }
        public string CorporateIdentityNumber { get; set; }
        public string PeppolId { get; set; }
        public string VatCode { get; set; }
        public string BankGiro { get; set; }
        public string PlusGiro { get; set; }
        public string BankAccount { get; set; }
        public string Iban { get; set; }
        public int? AccountNumberDigits { get; set; }
        public DateTime? AccountingLockedTo { get; set; }
        public int? AccountingLockInterval { get; set; }
        public VismaEAccountingTaxDeclarationDate TaxDeclarationDate { get; set; }
        public string Gln { get; set; }
        public int? ProductVariant { get; set; }
        public int? TypeOfBusiness { get; set; }
        public int? VatPeriod { get; set; }
        public List<string> ActivatedModules { get; set; }
        public VismaEAccountingCompanyText CompanyText { get; set; }
        public int? NextCustomerNumber { get; set; }
        public int? NextSupplierNumber { get; set; }
        public int? NextCustomerInvoiceNumber { get; set; }
        public int? NextQuoteNumber { get; set; }
        public int? NextOrderNumber { get; set; }
        public int? NextArticleNumber { get; set; }
        public bool? ShowPricesExclVatPC { get; set; }
        public bool? ShowContributionMargin { get; set; }
        public bool? HasProportionalVatEnabled { get; set; }
        public int? ProportionalVatValue { get; set; }
        public bool? IsPayslipActivated { get; set; }
        public bool? UsesCostCenter { get; set; }
        public bool? UsesProject { get; set; }
        public bool? UsesMoss { get; set; }
        public bool? UsesPaymentReferenceNumber { get; set; }
        public int? DomesticCurrencyRounding { get; set; }
        public VismaEAccountingAutoInvoice AutoInvoice { get; set; }
        public VismaEAccountingApprovalSettings ApprovalSettings { get; set; }
        public bool? UsesReverseConstructionVat { get; set; }
        public bool? UsesRotReducedInvoicing { get; set; }
        public VismaEAccountingCompanyRotRutSettings CompanyRotRutSettings { get; set; }
        public int? CompanyStatus { get; set; }
        public string CompanyIdentifier { get; set; }
        public string BankgiroNumberPrint { get; set; }
        public bool? KeepOriginalDraftDate { get; set; }
        public bool? UsePaymentFilesForOutgoingPayments { get; set; }
        public bool? UseAutomaticVatCalculation { get; set; }
        public bool? ShowCostCenterReminder { get; set; }
        public bool? ShowProjectReminder { get; set; }
        public bool? UsesGreenTechnology { get; set; }
        public VismaEAccountingCompanyGreenTechnologySettings CompanyGreenTechnologySettings { get; set; }
    }

    public class VismaEAccountingTaxDeclarationDate
    {
        public int? Month { get; set; }
        public int? Day { get; set; }
    }

    public class VismaEAccountingCustomerLabel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class VismaEAccountingDirectDebitCustomerSettings
    {
        public string MandateId { get; set; }
        public int? MandateType { get; set; }
        public int? SequenceType { get; set; }
        public DateTime? SigningDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? LatestDirectDebit { get; set; }
    }

    public class VismaEAccountingCustomer
    {
        public string Id { get; set; }
        public string CustomerNumber { get; set; }
        public string CorporateIdentityNumber { get; set; }
        public string ContactPersonEmail { get; set; }
        public string ContactPersonMobile { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonPhone { get; set; }
        public string CurrencyCode { get; set; }
        public string GLN { get; set; }
        public string EmailAddress { get; set; }
        public string EmailAddressOrder { get; set; }
        public string EmailAddressQuote { get; set; }
        public string InvoiceAddress1 { get; set; }
        public string InvoiceAddress2 { get; set; }
        public string InvoiceCity { get; set; }
        public string InvoiceCountryCode { get; set; }
        public string InvoicePostalCode { get; set; }
        public string DeliveryCustomerName { get; set; }
        public string DeliveryAddress1 { get; set; }
        public string DeliveryAddress2 { get; set; }
        public string DeliveryCity { get; set; }
        public string DeliveryCountryCode { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string DeliveryMethodId { get; set; }
        public string DeliveryTermId { get; set; }
        public string PayToAccountId { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public bool? ReverseChargeOnConstructionServices { get; set; }
        public int? WebshopCustomerNumber { get; set; }
        public string MobilePhone { get; set; }
        public string Telephone { get; set; }
        public string TermsOfPaymentId { get; set; }
        public VismaEAccountingTermsOfPayment TermsOfPayment { get; set; }
        public string VatNumber { get; set; }
        public string WwwAddress { get; set; }
        public DateTime? LastInvoiceDate { get; set; }
        public bool? IsPrivatePerson { get; set; }
        public bool? IsNorthernIreland { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DiscountPercentage { get; set; }
        public DateTime? ChangedUtc { get; set; }
        public bool? IsActive { get; set; }
        // public bool? ForceBookkeepVat { get; set; }
        public string EdiGlnNumber { get; set; }
        public string SalesDocumentLanguage { get; set; }
        public string ElectronicAddress { get; set; }
        public string ElectronicReference { get; set; }
        public string EdiServiceDelivererId { get; set; }
        public DateTime? AutoInvoiceActivationEmailSentDate { get; set; }
        public DateTime? AutoInvoiceRegistrationRequestSentDate { get; set; }
        public List<string> EmailAddresses { get; set; }
        public List<VismaEAccountingCustomerLabel> CustomerLabels { get; set; }
        public List<string> MessageThreads { get; set; }
        public List<string> Notes { get; set; }
        // public bool? IsFutureInvoiceDateAllowed { get; set; }
        // public bool? DeliveryBasedVat { get; set; }
        public string SalesPriceListId { get; set; }
        public string Iban { get; set; }
        public VismaEAccountingDirectDebitCustomerSettings DirectDebitCustomerSettings { get; set; }
        public string DiscountAgreementId { get; set; }
        // public decimal? UnpaidInvoicesAmount { get; set; }
    }

    public class VismaEAccountingArticleLabel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class VismaEAccountingBarcode
    {
        public string Barcode { get; set; }
        public int? BarcodeType { get; set; }
    }

    public class VismaEAccountingArticle
    {
        public string Id { get; set; }
        public bool? IsActive { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string NameEnglish { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? NetPrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? NetPriceWithDiscount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? GrossPrice { get; set; }
        public string CodingId { get; set; }
        public string CodingName { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public string UnitAbbreviation { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? StockBalance { get; set; }
        public DateTime? StockBalanceManuallyChangedUtc { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? StockBalanceReserved { get; set; }
        // public decimal? StockBalanceAvailable { get; set; }
        public DateTime? CreatedUtc { get; set; }
        public DateTime? ChangedUtc { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? HouseWorkType { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PurchasePrice { get; set; }
        public DateTime? PurchasePriceManuallyChangedUtc { get; set; }
        // public bool? SendToWebshop { get; set; }
        // public bool? UsesMoss { get; set; }
        public List<VismaEAccountingArticleLabel> ArticleLabels { get; set; }
        public List<string> MessageThreads { get; set; }
        public List<string> Notes { get; set; }
        public bool? IsStock { get; set; }
        public bool? ShowStockInformation { get; set; }
        public bool? IsServiceArticle { get; set; }
        public string StockLocationReference { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? FreightCosts { get; set; }
        public DateTime? FreightCostsManuallyChangedUtc { get; set; }
        // public bool? UpdateStockPrices { get; set; }
        public List<VismaEAccountingBarcode> Barcodes { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? StockValue { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? GreenTechnologyType { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DiscountPercentage { get; set; }
    }

    public class VismaEAccountingCustomerInvoice
    {
        public string Id { get; set; }
        public bool? EuThirdParty { get; set; }
        public bool? IsCreditInvoice { get; set; }
        public string CurrencyCode { get; set; }
        public string CreatedByUserId { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CurrencyRate { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalAmount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalVatAmount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalRoundings { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalAmountInvoiceCurrency { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalVatAmountInvoiceCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SetOffAmountInvoiceCurrency { get; set; }
        public string CustomerId { get; set; }
        public List<VismaEAccountingCustomerInvoiceRow> Rows { get; set; }
        public List<VismaEAccountingVatSpecification> VatSpecification { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int RotReducedInvoicingType { get; set; }
        // public int RotReducedInvoicingAmount { get; set; }
        // public int RotReducedInvoicingPercent { get; set; }
        // public string RotReducedInvoicingPropertyName { get; set; }
        // public string RotReducedInvoicingOrgNumber { get; set; }
        // public List<Person> Persons { get; set; }
        // public bool RotReducedInvoicingAutomaticDistribution { get; set; }
        // public string ElectronicReference { get; set; }
        // public string ElectronicAddress { get; set; }
        // public string EdiServiceDelivererId { get; set; }
        public string OurReference { get; set; }
        public string YourReference { get; set; }
        public string BuyersOrderReference { get; set; }
        public string InvoiceCustomerName { get; set; }
        public string InvoiceAddress1 { get; set; }
        public string InvoiceAddress2 { get; set; }
        public string InvoicePostalCode { get; set; }
        public string InvoiceCity { get; set; }
        public string InvoiceCountryCode { get; set; }
        public string DeliveryCustomerName { get; set; }
        public string DeliveryAddress1 { get; set; }
        public string DeliveryAddress2 { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string DeliveryCity { get; set; }
        public string DeliveryCountryCode { get; set; }
        public string DeliveryMethodName { get; set; }
        public string DeliveryTermName { get; set; }
        public string DeliveryMethodCode { get; set; }
        public string DeliveryTermCode { get; set; }
        public bool? CustomerIsPrivatePerson { get; set; }
        public string TermsOfPaymentId { get; set; }
        public string CustomerEmail { get; set; }
        public int? InvoiceNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        public string PaymentReferenceNumber { get; set; }
        // public int RotPropertyType { get; set; }
        public List<string> SalesDocumentAttachments { get; set; }
        public List<string> MessageThreads { get; set; }
        public List<string> Notes { get; set; }
        public bool HasAutoInvoiceError { get; set; }
        public bool IsNotDelivered { get; set; }
        // public bool? ReverseChargeOnConstructionServices { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? WorkHouseOtherCosts { get; set; }
        // public decimal? RemainingAmount { get; set; }
        // public decimal? RemainingAmountInvoiceCurrency { get; set; }
        public string ReferringInvoiceId { get; set; }
        public string CreatedFromOrderId { get; set; }
        public string CreatedFromDraftId { get; set; }
        public string VoucherNumber { get; set; }
        // public string VoucherId { get; set; }
        public DateTime? CreatedUtc { get; set; }
        public DateTime? ModifiedUtc { get; set; }
        // public bool? ReversedConstructionVatInvoicing { get; set; }
        public bool? IncludesVat { get; set; }
        public int SendType { get; set; }
        // public bool? PaymentReminderIssued { get; set; }
        // public bool? UsesGreenTechnology { get; set; }
        // public bool? IsSold { get; set; }
        // public int FactoringInvoiceStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int PaymentStatus { get; set; }
        // public List<CreditedBy> CreditedBy { get; set; }
        // public ContributionMargin ContributionMargin { get; set; }
        // public bool IsDirectDebit { get; set; }
    }

    public class VismaEAccountingCustomerInvoiceRow
    {
        public string Id { get; set; }
        public string ArticleNumber { get; set; }
        public string ArticleId { get; set; }
        public bool? IsServiceArticle { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? AmountNoVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PercentVat { get; set; }
        public int? LineNumber { get; set; }
        public bool IsTextRow { get; set; }
        public string Text { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? UnitPrice { get; set; }
        public string UnitAbbreviation { get; set; }
        public string UnitAbbreviationEnglish { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DiscountPercentage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quantity { get; set; }
        public bool IsWorkCost { get; set; }
        public bool IsVatFree { get; set; }
        public string UnitId { get; set; }
        // public string CostCenterItemId1 { get; set; }
        // public string CostCenterItemId2 { get; set; }
        // public string CostCenterItemId3 { get; set; }
        // public string ProjectId { get; set; }

        // [JsonConverter(typeof(NumericConverter<decimal>))]
        // public decimal? WorkCostType { get; set; }

        // [JsonConverter(typeof(NumericConverter<decimal>))]
        // public decimal? WorkHours { get; set; }

        // [JsonConverter(typeof(NumericConverter<decimal>))]
        // public decimal? MaterialCosts { get; set; }

        // [JsonConverter(typeof(NumericConverter<decimal>))]
        // public decimal? GreenTechnologyType { get; set; }
        // public ContributionMargin ContributionMargin { get; set; }
    }

    public class VismaEAccountingVatSpecification
    {
        public int AmountInvoiceCurrency { get; set; }
        public int VatAmountInvoiceCurrency { get; set; }
        public int VatPercent { get; set; }
    }
}
