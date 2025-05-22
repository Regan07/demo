using DigitoolService.Lib.DAL.AdminModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class OrdrestyringWrapper
    {

    }

    public class OrdrestyringQueryModel
    {
        public string operationName { get; set; }
        public string query { get; set; }
        public OrdrestyringQueryPaginationVariables variables { get; set; }
    }
    public class OrdrestyringQueryOrderBy
    {
        public string direction { get; set; }
        public string field { get; set; }
    }

    public class OrdrestyringQueryPaginationVariables
    {
        public List<OrdrestyringQueryOrderBy> orderBy { get; set; }
        public int page { get; set; }
        public int limit { get; set; }
    }

    public class OrdrestyringUser
    {
        public int id { get; set; }
        public string initials { get; set; }
        public string fullName { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string userName { get; set; }
        public string description { get; set; }
        public string role { get; set; }
        public string employeeType { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string postalCode { get; set; }
        public string salaryNumber { get; set; }
        public string department { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringOrder
    {
        public int id { get; set; }
        public string caseNumber { get; set; }
        public string description { get; set; }
        public string requisition { get; set; }
        public string reference { get; set; }
        public string remarks { get; set; }
        // public object workDone { get; set; }
        public string deliveryDate { get; set; }
        public List<OrdrestyringUser> users { get; set; }
        public int createdAt { get; set; }
        public OrdrestyringUser foreman { get; set; }
        public OrdrestyringUser salesperson { get; set; }
        public OrdrestyringUser responsibleUser { get; set; }
        // public string department { get; set; }
        // public Economy economy { get; set; }
        public int salesInvoicesCount { get; set; }
        public int schemesCompletedCount { get; set; }
        // public List<object> schemes { get; set; }
        public OrdrestyringStatus status { get; set; }
        public OrdrestyringAddress deliveryAddress { get; set; }
        public OrdrestyringAddress workAddress { get; set; }
        public OrdrestyringCaseType caseType { get; set; }
        public OrdrestyringCustomer customer { get; set; }
        public OrdrestyringUser createdBy { get; set; }
        // public object offerTotal { get; set; }
        // public int hoursCount { get; set; }
        // public int hoursProcessedCount { get; set; }
        public string projectName { get; set; }
        // public object nextPlannedEvent { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringCustomer
    {
        public int id { get; set; }
        public bool? barred { get; set; }
        public string name { get; set; }
        public string number { get; set; }
        public OrdrestyringCategory category { get; set; }
        public string remark { get; set; }
        public string postalCode { get; set; }
        public string city { get; set; }
        public string address { get; set; }
        public string phoneNumber { get; set; }
        public string mobilePhoneNumber { get; set; }
        public string email { get; set; }
        public OrdrestyringPaymentTerm paymentTerm { get; set; }
        // public object vatNumber { get; set; }
        public string invoiceName { get; set; }
        public string invoiceAddress { get; set; }
        public string invoicePostalCode { get; set; }
        public string invoiceCity { get; set; }
        public string invoicePhoneNumber { get; set; }
        public string invoiceMobilePhoneNumber { get; set; }
        public string invoiceEmail { get; set; }
        public string requistionYear { get; set; }
        public OrdrestyringEconomyTransferState economyTransferState { get; set; }
        public string __typename { get; set; }
    }


    public class OrdrestyringStatus
    {
        public int id { get; set; }
        public string text { get; set; }
        public string color { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringAddress
    {
        public string id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string postalCode { get; set; }
        public string city { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringEconomyTransferState
    {
        public string status { get; set; }
        public object error { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringCategory
    {
        public int id { get; set; }
        public string text { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringCaseType
    {
        public int id { get; set; }
        public string text { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringPaymentTerm
    {
        public int id { get; set; }
        public string name { get; set; }
        public string __typename { get; set; }
    }

    public class OrdrestyringRecords<T>
    {
        public List<T> items { get; set; }
        public int total { get; set; }
        public string __typename { get; set; }
    }

    public class Data<T>
    {
        public OrdrestyringRecords<T> result { get; set; }
    }

    public class OrdrestyringPaginationResponseModel<T>
    {
        public Data<T> data { get; set; }
    }

    public class OrdrestyringCustomersPaginationResponseModel
    {
        public Data<OrdrestyringCustomer> data { get; set; }
    }

}
