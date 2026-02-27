using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.BLL.Models
{
    public class StralforsInvoiceWrapper
    {

    }

    public class StralforsAccountingContact
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Telefax { get; set; }
        public string ElectronicMail { get; set; }
    }

    public class StralforsAccountingCustomerParty
    {
        public StralforsParty Party { get; set; }
    }

    public class StralforsAccountingSupplierParty
    {
        public StralforsParty Party { get; set; }
    }

    public class StralforsAdditionalDocumentReference
    {
        public StralforsId Id { get; set; }
        public string DocumentType { get; set; }
        public StralforsAttachment Attachment { get; set; }
    }

    public class StralforsAdditionalItemProperty
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class StralforsAdditionalLookupParameters
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EInvoiceAddress { get; set; }
        public string Birthdate { get; set; }
        public string Telephone { get; set; }
        public string ElectronicMail { get; set; }
        public string AdditionalStreetName { get; set; }
        public string PostalZone { get; set; }
    }

    public class StralforsAddress
    {
        public string StreetName { get; set; }
        public string CityName { get; set; }
        public string PostalZone { get; set; }
        public StralforsCountry Country { get; set; }
        public string Id { get; set; }
        public string Postbox { get; set; }
        public string AdditionalStreetName { get; set; }
        public StralforsAddressLine AddressLine { get; set; }
    }

    public class StralforsAddressLine
    {
        public List<string> Line { get; set; }
    }

    public class StralforsAllowanceCharge
    {
        public bool ChargeIndicator { get; set; }
        public string AllowanceChargeReasonCode { get; set; }
        public string AllowanceChargeReason { get; set; }
        public string MultiplierFactorNumeric { get; set; }
        public StralforsAmount Amount { get; set; }
        public StralforsBaseAmount BaseAmount { get; set; }
        public StralforsTaxCategory TaxCategory { get; set; }
    }

    public class StralforsAllowanceTotalAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsAttachment
    {
        public StralforsEmbeddedDocumentBinaryObject EmbeddedDocumentBinaryObject { get; set; }
        public StralforsExternalReference ExternalReference { get; set; }
    }

    public class StralforsBaseAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsBaseQuantity
    {
        public string UnitCode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
    }

    public class StralforsBillingReference
    {
        public StralforsInvoiceDocumentReference InvoiceDocumentReference { get; set; }
    }

    public class StralforsBillo
    {
        public string SSN { get; set; }
        public string Subject { get; set; }
        public string GeneratedAt { get; set; }
        public string Type { get; set; }
        public bool Retain { get; set; }
        public string RetentionDays { get; set; }
        public string Email { get; set; }
        public string TenantReference { get; set; }
        public bool Payable { get; set; }
        public StralforsTotalOwed TotalOwed { get; set; }
        public string DueDate { get; set; }
        public string InvoiceType { get; set; }
        public int Method { get; set; }
        public string Account { get; set; }
        public string Reference { get; set; }
        public bool VariableAmount { get; set; }
        public int MinAmount { get; set; }
    }

    public class StralforsBooking
    {
        public string Title { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string InfoUrl { get; set; }
    }

    public class StralforsBuyerCustomerParty
    {
        public StralforsParty Party { get; set; }
    }

    public class StralforsBuyersItemIdentification
    {
        public string Id { get; set; }
    }

    public class StralforsChannelMetadata
    {
        public StralforsEBrevWeMail eBrevWeMail { get; set; }
        public StralforsWeMailNO WeMailNO { get; set; }
        public StralforsEMail eMail { get; set; }
        public StralforsEInvoice eInvoice { get; set; }
        public StralforsKivra Kivra { get; set; }
        public StralforsMinaMeddelanden MinaMeddelanden { get; set; }
        public StralforsBillo Billo { get; set; }
        public StralforsDigipost Digipost { get; set; }
        public StralforsCustom Custom { get; set; }
        public StralforsSms SMS { get; set; }
        public StralforsEdi EDI { get; set; }
    }

    public class StralforsChargeTotalAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsClassifiedTaxCategory
    {
        public string Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Percent { get; set; }
        public string TaxExemptionReason { get; set; }
        public StralforsTaxScheme TaxScheme { get; set; }
    }

    public class StralforsCompanyId
    {
        public string SchemeId { get; set; }
        public string Value { get; set; }
    }

    public class StralforsConsumptionPoint
    {
        public StralforsId Id { get; set; }
        public string Description { get; set; }
        public StralforsUtilityMeter UtilityMeter { get; set; }
    }

    public class StralforsContact
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Telefax { get; set; }
        public string ElectronicMail { get; set; }
        public bool ShouldSerializeElectronicMail()
        {
            return !string.IsNullOrEmpty(ElectronicMail);
        }
    }

    public class StralforsContractDocumentReference
    {
        public string Id { get; set; }
    }

    public class StralforsCountry
    {
        public string IdentificationCode { get; set; }
    }

    public class StralforsCustom
    {
        public string Purpose { get; set; }
    }

    public class StralforsCustomDatum
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class StralforsDebtCollection
    {
        public string Deadline { get; set; }
        public string ButtonText { get; set; }
        public string Description { get; set; }
        public string TargetUrl { get; set; }
    }

    public class StralforsDeliveredQuantity
    {
        public string UnitCode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
    }

    public class StralforsDelivery
    {
        public string ActualDeliveryDate { get; set; }
        public string ActualDeliveryTime { get; set; }
        public StralforsDeliveryAddress DeliveryAddress { get; set; }
        public StralforsDeliveryParty DeliveryParty { get; set; }
    }

    public class StralforsDeliveryAddress
    {
        public string StreetName { get; set; }
        public string CityName { get; set; }
        public string PostalZone { get; set; }
        public StralforsCountry Country { get; set; }
        public string Id { get; set; }
        public string Postbox { get; set; }
        public string AdditionalStreetName { get; set; }
        public StralforsAddressLine AddressLine { get; set; }
    }

    public class StralforsDeliveryParty
    {
        public StralforsPartyName PartyName { get; set; }
    }

    public class StralforsDeliveryPeriod
    {
        public string StartDate { get; set; }
        public string StartTime { get; set; }
        public string EndDate { get; set; }
        public string EndTime { get; set; }
    }

    public class StralforsDeliveryTerms
    {
        public List<string> SpecialTerms { get; set; }
    }

    public class StralforsDespatchDocumentReference
    {
        public string Id { get; set; }
        public string DocumentType { get; set; }
    }

    public class StralforsDespatchLineReference
    {
        public string LineId { get; set; }
        public StralforsDocumentReference DocumentReference { get; set; }
    }

    public class StralforsDigipost
    {
        public string DeliveryDue { get; set; }
        public string DigipostAddress { get; set; }
        public string Subject { get; set; }
        public string ClientReference { get; set; }
    }

    public class StralforsDocument
    {
        public StralforsDocumentHeader DocumentHeader { get; set; }
        public StralforsInvoice Invoice { get; set; }
    }

    public class StralforsDocumentHeader
    {
        public string TimeStamp { get; set; }
        public List<string> ChannelPriority { get; set; }
        public StralforsChannelMetadata ChannelMetadata { get; set; }
        public List<StralforsCustomDatum> CustomData { get; set; }
        public StralforsTemplateParameter TemplateParameter { get; set; }
        public StralforsInternalCustomer InternalCustomer { get; set; }
        public StralforsSubCustomer SubCustomer { get; set; }
        public StralforsStt STT { get; set; }
        public StralforsDebtCollection DebtCollection { get; set; }
    }

    public class StralforsDocumentReference
    {
        public StralforsId Id { get; set; }
    }

    public class StralforsEBrevWeMail
    {
        public string DeliveryDue { get; set; }
        public StralforsEnclosure Enclosure { get; set; }
        public bool Color { get; set; }
        public bool Duplex { get; set; }
        public string PostalClass { get; set; }
    }

    public class StralforsEdi
    {
        public StralforsSenderEdiAddressId SenderEdiAddressId { get; set; }
    }

    public class StralforsEInvoice
    {
        public string DeliveryDue { get; set; }
        public string CoAdress { get; set; }
        public bool StralforsBankAgreement { get; set; }
        public StralforsAdditionalLookupParameters AdditionalLookupParameters { get; set; }
    }

    public class StralforsEMail
    {
        public string Subject { get; set; }
        public string DeliveryDue { get; set; }
        public bool UseLayoutAsAttachment { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EmailBody { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EmailSignatureText { get; set; }
        public string EmailSignatureFileName { get; set; }
        public StralforsTemplate Template { get; set; }
    }

    public class StralforsEmbeddedDocumentBinaryObject
    {
        public string Filename { get; set; }
        public string MimeCode { get; set; }
        public string Value { get; set; }
    }

    public class StralforsEnclosure
    {
        public bool Enclosure1 { get; set; }
        public bool Enclosure2 { get; set; }
        public bool Enclosure3 { get; set; }
        public bool Enclosure4 { get; set; }
    }

    public class StralforsEndPointId
    {
        public string SchemeId { get; set; }
        public string Value { get; set; }
    }

    public class StralforsEstimatedConsumedQuantity
    {
        public string UnitCode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
    }

    public class StralforsExternalReference
    {
        public string Uri { get; set; }
    }

    public class StralforsFinancialInstitution
    {
        public StralforsId Id { get; set; }
    }

    public class StralforsFinancialInstitutionBranch
    {
        public string Name { get; set; }
        public StralforsFinancialInstitution FinancialInstitution { get; set; }
    }

    public class StralforsId
    {
        public string SchemeId { get; set; }
        public string Value { get; set; }
    }

    public class StralforsInternalCustomer
    {
        public string InternalCustomerNr { get; set; }
        public string CustomerName { get; set; }
    }

    public class StralforsInvoice
    {
        public string Id { get; set; }
        public string IssueDate { get; set; }
        public string InvoiceTypeCode { get; set; }
        public string InvoiceContentTypeCode { get; set; }
        public string Note { get; set; }
        public string TaxPointDate { get; set; }
        public string DocumentCurrencyCode { get; set; }
        public string TaxCurrencyCode { get; set; }
        public string AccountingCost { get; set; }
        public string BuyerReference { get; set; }
        public StralforsInvoicePeriod InvoicePeriod { get; set; }
        public StralforsOrderReference OrderReference { get; set; }
        public List<StralforsBillingReference> BillingReference { get; set; }
        public StralforsDespatchDocumentReference DespatchDocumentReference { get; set; }
        public StralforsContractDocumentReference ContractDocumentReference { get; set; }
        public List<StralforsAdditionalDocumentReference> AdditionalDocumentReference { get; set; }
        public StralforsProjectReference ProjectReference { get; set; }
        public StralforsAccountingSupplierParty AccountingSupplierParty { get; set; }
        public StralforsAccountingCustomerParty AccountingCustomerParty { get; set; }
        public StralforsPayeeParty PayeeParty { get; set; }
        public StralforsBuyerCustomerParty BuyerCustomerParty { get; set; }
        public StralforsSellerSupplierParty SellerSupplierParty { get; set; }
        public StralforsTaxRepresentativeParty TaxRepresentativeParty { get; set; }
        public StralforsDelivery Delivery { get; set; }
        public StralforsDeliveryTerms DeliveryTerms { get; set; }
        public List<StralforsPaymentMean> PaymentMeans { get; set; }
        public StralforsPaymentTerms PaymentTerms { get; set; }
        public List<StralforsAllowanceCharge> AllowanceCharge { get; set; }
        public StralforsTaxExchangeRate TaxExchangeRate { get; set; }
        public List<StralforsTaxTotal> TaxTotal { get; set; }
        public StralforsLegalMonetaryTotal LegalMonetaryTotal { get; set; }
        public List<StralforsInvoiceLine> InvoiceLine { get; set; }
        public bool ShouldSerializeBillingReference()
        {
            return BillingReference != null;
        }
    }

    public class StralforsInvoiceDocumentReference
    {
        public string Id { get; set; }
    }

    public class StralforsInvoicedQuantity
    {
        public string UnitCode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
    }

    public class StralforsInvoiceInfo
    {
        public string DueDate { get; set; }
        public StralforsAmount Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Account { get; set; }
        public string PaymentReference { get; set; }
    }

    public class StralforsInvoiceLine
    {
        public StralforsNote Note { get; set; }
        public StralforsInvoicedQuantity InvoicedQuantity { get; set; }
        public StralforsItem Item { get; set; }
        public StralforsPrice Price { get; set; }
        public int Id { get; set; }
        public StralforsLineExtensionAmount LineExtensionAmount { get; set; }
        public StralforsTaxExclusiveAmount TaxExclusiveAmount { get; set; }
        public StralforsTaxInclusiveAmount TaxInclusiveAmount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal AccountingCost { get; set; }
        public string CreditReasonCode { get; set; }
        public List<StralforsConsumptionPoint> ConsumptionPoint { get; set; }
        public StralforsMeter Meter { get; set; }
        public StralforsInvoicePeriod InvoicePeriod { get; set; }
        public StralforsDeliveryPeriod DeliveryPeriod { get; set; }
        public StralforsOrderLineReference OrderLineReference { get; set; }
        public StralforsDespatchLineReference DespatchLineReference { get; set; }
        public List<StralforsDocumentReference> DocumentReference { get; set; }
        public StralforsOriginatorParty OriginatorParty { get; set; }
        public StralforsDelivery Delivery { get; set; }
        public List<StralforsAllowanceCharge> AllowanceCharge { get; set; }
        public List<StralforsTaxTotal> TaxTotal { get; set; }
    }

    public class StralforsInvoicePeriod
    {
        public string StartDate { get; set; }
        public string StartTime { get; set; }
        public string EndDate { get; set; }
        public string EndTime { get; set; }
    }

    public class StralforsItem
    {
        public string Description { get; set; }
        public string Name { get; set; }
        public StralforsBuyersItemIdentification BuyersItemIdentification { get; set; }
        public StralforsSellersItemIdentification SellersItemIdentification { get; set; }
        public StralforsStandardItemIdentification StandardItemIdentification { get; set; }
        public StralforsClassifiedTaxCategory ClassifiedTaxCategory { get; set; }
        public List<StralforsAdditionalItemProperty> AdditionalItemProperty { get; set; }
        public StralforsManufacturerParty ManufacturerParty { get; set; }
    }

    public class StralforsKivra
    {
        public string Subject { get; set; }
        public bool Payable { get; set; }
        public string DeliveryDue { get; set; }
        public bool Retain { get; set; }
        public List<StralforsMultiplePaymentOption> MultiplePaymentOptions { get; set; }
        public StralforsBooking Booking { get; set; }
    }

    public class StralforsLatestMeterQuantity
    {
        public string UnitCode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
    }

    public class StralforsLegalMonetaryTotal
    {
        public StralforsLineExtensionAmount LineExtensionAmount { get; set; }
        public StralforsTaxExclusiveAmount TaxExclusiveAmount { get; set; }
        public StralforsTaxInclusiveAmount TaxInclusiveAmount { get; set; }
        public StralforsAllowanceTotalAmount AllowanceTotalAmount { get; set; }
        public StralforsChargeTotalAmount ChargeTotalAmount { get; set; }
        public StralforsPrepaidAmount PrepaidAmount { get; set; }
        public StralforsPayableRoundingAmount PayableRoundingAmount { get; set; }
        public StralforsPayableAmount PayableAmount { get; set; }
        // public StralforsMinimumAmount MinimumAmount { get; set; }

        public bool ShouldSerializeAllowanceTotalAmount() { return AllowanceTotalAmount?.Value != 0; }
        public bool ShouldSerializeChargeTotalAmount() { return ChargeTotalAmount?.Value != 0; }
        public bool ShouldSerializePrepaidAmount() { return PrepaidAmount?.Value != 0; }
    }

    public class StralforsLineExtensionAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsManufacturerParty
    {
        public StralforsName Name { get; set; }
        public StralforsPartyLegalEntity PartyLegalEntity { get; set; }
    }

    public class StralforsMeter
    {
        public StralforsMeterReading MeterReading { get; set; }
    }

    public class StralforsMeterReading
    {
        public string PreviousMeterReadingDate { get; set; }
        public StralforsPreviousMeterQuantity PreviousMeterQuantity { get; set; }
        public string LatestMeterReadingDate { get; set; }
        public StralforsLatestMeterQuantity LatestMeterQuantity { get; set; }
        public StralforsDeliveredQuantity DeliveredQuantity { get; set; }
        public StralforsEstimatedConsumedQuantity EstimatedConsumedQuantity { get; set; }
    }

    public class StralforsMinaMeddelanden
    {
        public string ContentType { get; set; }
        public string Recipient { get; set; }
        public string Subject { get; set; }
        public string MessageBody { get; set; }
        public string AttachmentFileName { get; set; }
        public string Language { get; set; }
        public string DeliveryDue { get; set; }
        public StralforsInvoiceInfo InvoiceInfo { get; set; }
        public StralforsSupportInfo SupportInfo { get; set; }
    }

    public class StralforsMinimumAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsMultiplePaymentOption
    {
        public int Amount { get; set; }
        public string Title { get; set; }
        public string Reference { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string IconId { get; set; }
    }

    public class StralforsName
    {
        public string Name { get; set; }
    }

    public class StralforsNote
    {
        public string Value { get; set; }
        public string Qualifier { get; set; }
    }

    public class StralforsOrderLineReference
    {
        public string LineId { get; set; }
        public StralforsOrderReference OrderReference { get; set; }
    }

    public class StralforsOrderReference
    {
        public string Id { get; set; }
    }

    public class StralforsOriginatorParty
    {
        public StralforsPartyIdentification PartyIdentification { get; set; }
        public StralforsPartyName PartyName { get; set; }
        public StralforsAddress Address { get; set; }
    }

    public class StralforsParty
    {
        public List<StralforsPartyIdentification> PartyIdentification { get; set; }
        public List<StralforsPartyName> PartyName { get; set; }
        public StralforsPostalAddress PostalAddress { get; set; }
        public StralforsPartyTaxScheme PartyTaxScheme { get; set; }
        public StralforsPartyLegalEntity PartyLegalEntity { get; set; }
        public StralforsContact Contact { get; set; }
        public StralforsEndPointId EndPointId { get; set; }
    }

    public class StralforsPartyIdentification
    {
        public StralforsId Id { get; set; }
    }

    public class StralforsPartyLegalEntity
    {
        public StralforsCompanyId CompanyId { get; set; }
        public string RegistrationName { get; set; }
        public StralforsRegistrationAddress RegistrationAddress { get; set; }
        public string ExemptionReason { get; set; }
    }

    public class StralforsPartyName
    {
        public string Name { get; set; }
    }

    public class StralforsPartyTaxScheme
    {
        public StralforsCompanyId CompanyId { get; set; }
        public StralforsTaxScheme TaxScheme { get; set; }
    }

    public class StralforsPayableAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsPayableRoundingAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsPayeeFinancialAccount
    {
        public StralforsId Id { get; set; }
        public List<string> AccountHolderName { get; set; }
        public StralforsFinancialInstitutionBranch FinancialInstitutionBranch { get; set; }
    }

    public class StralforsPayeeParty
    {
        public StralforsPartyIdentification PartyIdentification { get; set; }
        public List<StralforsPartyName> PartyName { get; set; }
        public StralforsPostalAddress PostalAddress { get; set; }
        public StralforsPartyTaxScheme PartyTaxScheme { get; set; }
        public StralforsPartyLegalEntity PartyLegalEntity { get; set; }
        public StralforsContact Contact { get; set; }
    }

    public class StralforsPaymentMean
    {
        public string PaymentMeansCode { get; set; }
        public string PaymentDueDate { get; set; }
        public string PaymentId { get; set; }
        public StralforsPayeeFinancialAccount PayeeFinancialAccount { get; set; }
    }

    public class StralforsPaymentTerms
    {
        public string Note { get; set; }
        public int PenaltySurchargePercent { get; set; }
        public string PenaltyAmount { get; set; }
        public string CollectionFeeAmount { get; set; }
    }

    public class StralforsPostalAddress
    {
        public string StreetName { get; set; }
        public string CityName { get; set; }
        public string PostalZone { get; set; }
        public StralforsCountry Country { get; set; }
        public string Id { get; set; }
        public string Postbox { get; set; }
        public string AdditionalStreetName { get; set; }
        public StralforsAddressLine AddressLine { get; set; }
    }

    public class StralforsPrepaidAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsPreviousMeterQuantity
    {
        public string UnitCode { get; set; }
        public int Value { get; set; }
    }

    public class StralforsPrice
    {
        public StralforsPriceAmount PriceAmount { get; set; }
        public StralforsBaseQuantity BaseQuantity { get; set; }
        public string PriceTypeCode { get; set; }
        public string PriceType { get; set; }
        public string PriceChangeReason { get; set; }
    }

    public class StralforsPriceAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsProjectReference
    {
        public string Id { get; set; }
    }

    public class StralforsRegistrationAddress
    {
        public string CityName { get; set; }
        public StralforsCountry Country { get; set; }
    }

    public class StralforsRoot
    {
        public string ActionId { get; set; }
        public StralforsDocument Document { get; set; }
    }

    public class StralforsRoundingAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsSellersItemIdentification
    {
        public string id { get; set; }
    }

    public class StralforsSellerSupplierParty
    {
        public StralforsParty Party { get; set; }
        public StralforsAccountingContact AccountingContact { get; set; }
    }

    public class StralforsSenderEdiAddressId
    {
        public string SchemeId { get; set; }
        public string Value { get; set; }
    }

    public class StralforsSms
    {
        public string DeliveryDue { get; set; }
        public string Message { get; set; }
    }

    public class StralforsStandardItemIdentification
    {
        public StralforsId Id { get; set; }
    }

    public class StralforsStt
    {
        public string ExternalDocId { get; set; }
    }

    public class StralforsSubCustomer
    {
        public string SubcustomerNr { get; set; }
        public string SubcustomerName { get; set; }
    }

    public class StralforsSupportInfo
    {
        public string Text { get; set; }
        public string Url { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
    }

    public class StralforsTaxableAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsTaxAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsTaxCategory
    {
        public string Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Percent { get; set; }
        public string TaxExemptionReason { get; set; }
        public StralforsTaxScheme TaxScheme { get; set; }
    }

    public class StralforsTaxExchangeRate
    {
        public string SourceCurrencyCode { get; set; }
        public string TargetCurrencyCode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CalculationRate { get; set; }
        public string Date { get; set; }
    }

    public class StralforsTaxExclusiveAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsTaxInclusiveAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsTaxRepresentativeParty
    {
        public StralforsParty Party { get; set; }
    }

    public class StralforsTaxScheme
    {
        public string Id { get; set; }
    }

    public class StralforsTaxSubtotal
    {
        public StralforsTaxableAmount TaxableAmount { get; set; }
        public StralforsTaxAmount TaxAmount { get; set; }
        public StralforsTransactionCurrencyTaxAmount TransactionCurrencyTaxAmount { get; set; }
        public StralforsTaxCategory TaxCategory { get; set; }
    }

    public class StralforsTaxTotal
    {
        public StralforsTaxAmount TaxAmount { get; set; }
        public StralforsRoundingAmount RoundingAmount { get; set; }
        public List<StralforsTaxSubtotal> TaxSubtotal { get; set; }
    }

    public class StralforsTemplate
    {
        public int StandardId { get; set; }
    }

    public class StralforsTemplateParameter
    {
        public int StandardId { get; set; }
        public string CustomId { get; set; }
        public string Logotype { get; set; }
        public string InvoiceHeaderText { get; set; }
        public string HeaderTextDescription { get; set; }
    }

    public class StralforsTotalOwed
    {
        public int Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsTransactionCurrencyTaxAmount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public string CurrencyId { get; set; }
    }

    public class StralforsUtilityMeter
    {
        public StralforsMeterReading MeterReading { get; set; }
    }

    public class StralforsWeMailNO
    {
        public string DeliveryDue { get; set; }
        public bool Color { get; set; }
    }

    public class StralforsTrackDocuments
    {
        // fields matching the JSON sample
        public List<StralforsTrackDocument> Documents { get; set; }
        public bool LastDocuments { get; set; }
    }

    public class StralforsTrackDocument
    {
        // fields matching the JSON sample
        public long FileId { get; set; }
        public long DocumentKeyId { get; set; }
        public string DocumentId { get; set; }
        public string ExtDocumentId { get; set; }
        public string SubCustomerId { get; set; }
        public string InvoiceNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverAddress { get; set; }
        public string ReceiverPostOffice { get; set; }
        public string ReceiverPostalCode { get; set; }
        public string ReceiverCountryCode { get; set; }
        public string EAddress { get; set; }
        public DateTime? LastChange { get; set; }

        public List<StralforsTrackDocumentChannel> Channels { get; set; }
    }

    public class StralforsTrackDocumentChannel
    {
        public int ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string Status { get; set; }
        public int Documents { get; set; }
        public int Pages { get; set; }
        public string DeliveryTime { get; set; }
        public string StatusComments { get; set; }

        // additionalDatas can be arbitrary JSON — keep as object so it accepts any shape
        public object AdditionalDatas { get; set; }
    }

    public class StralforsTrackFile
    {
        public DateTime? ArrivalTime { get; set; }
        public int Documents { get; set; }
        public int Pages { get; set; }
        public string Status { get; set; }
        public DateTime? DeliveredTime { get; set; }
    }

    public class StralforsCountryCodeAndId
    {
        public string Code { get; set; }
        public string Id { get; set; }
    }
}
