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
        public bool IsPrivate { get; set; }
        public UniMicroCustomerInfoModel Info { get; set; }
        public string ReminderEmailAddress { get; set; }
    }

    public class UniMicroCustomerInfoModel 
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public UniMicroAddressModel InvoiceAddress { get; set; }
        public UniMicroAddressModel ShippingAddress { get; set; }
        public UniMicroPhoneModel DefaultPhone { get; set; }
        public UniMicroPhoneModel DefaultEmail { get; set; }
    }

    public class UniMicroAddressModel
    {
        public int ID { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
    }

    public class UniMicroPhoneModel
    {
        public int ID { get; set; }
        public int Type { get; set; }
        public string Number { get; set; }
        public string CountryCode { get; set; }
        public string Description { get; set; }
        
    }

    public class UniMicroEmailModel
    {
        public int ID { get; set; }
        public string EmailAddress { get; set; }
        public string Description { get; set; }

    }

}
