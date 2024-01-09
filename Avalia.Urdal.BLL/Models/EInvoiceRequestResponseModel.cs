namespace Avalia.Urdal.BLL.Models
{
    public class EInvoiceRequestModel
    {
        public Subscription Subscription { get; set; }
        public EnrollmentInvoicee EnrollmentInvoicee { get; set; }
    }
    public class Subscription
    {
        public string SubscriptionId { get; set; }
        public string StorageId { get; set; }
    }
    public class EnrollmentInvoicee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string MobileNumber { get; set; }
    }
    public class EInvoiceResponseModel
    {
        public int responseResult { get; set; }
        public bool hasAutoAcceptAgreements { get; set; }
        public bool hasAutoAcceptAgreementsSpecified { get; set; }
        public string efakturaIdentifier { get; set; }
        public object efakturaIdentifierKey { get; set; }
        public object issuerResponse { get; set; }
    }
}
