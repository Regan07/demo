using Avalia.Urdal.API._24SevenIntegration.AccountReference;
using Avalia.Urdal.API._24SevenIntegration.AuthReference;
using Avalia.Urdal.API._24SevenIntegration.CompanyReference;
using Avalia.Urdal.API._24SevenIntegration.InvoiceReference;
using Avalia.Urdal.API._24SevenIntegration.TransactionReference;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class TwentyFourSevenServices : ITwentyFourSevenServices
    {
        private readonly IDBRepository<TwentyFourSevenConfiguration> _twenty4SevenConfigRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Customer> _customerRepository;

        private const string SessionCookieName = "ASP.NET_SessionId";
        private const string DomainName = "24sevenoffice.com";
        
        // Documentation Link
        // https://developer.24sevenoffice.com/docs/

        /*
         "TwentyFour7Configuaration": {
            "ApiBaseUrl": "https://kilabapi24.apphouse.no/api/twentyfourseven/",
            "Username": "vitali@avalia.no",
            "Password": "hmklc7khpym3",
            "ApplicationId": "6d33382e-e2e7-46cd-ad75-330700d29de8",
            "IdentityId": "00000000-0000-0000-0000-000000000000"
         }
        */

        public TwentyFourSevenServices(IDBRepository<TwentyFourSevenConfiguration> twenty4SevenConfigRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _twenty4SevenConfigRepository = twenty4SevenConfigRepository;
        }

        private async Task<string> getTwenty4SevenSessionId()
        {
            var _twenty4SevenConfiguration = await _twenty4SevenConfigRepository.GetSingle(x => x.Id != 0);

            if (_twenty4SevenConfiguration == null) throw new Exception("Twenty 4 Seven config not found !");


            return _twenty4SevenConfiguration.SessionId;
        }

        public async Task<TwentyFourSevenConfiguration> Authenticate(TwentyFourSevenConfiguration authModel)
        {
            Credential cred = new Credential();
            cred.Username = authModel.Username;
            cred.Password = authModel.Password;
            cred.ApplicationId = new Guid(authModel.ApplicationId);
            string identityId = string.IsNullOrEmpty(authModel.IdentityId) ? "00000000-0000-0000-0000-000000000000" : authModel.IdentityId;
            cred.IdentityId = new Guid(identityId);

            AuthenticateSoap authServices = new AuthenticateSoapClient(AuthenticateSoapClient.EndpointConfiguration.AuthenticateSoap);
            
            authModel.SessionId = await authServices.LoginAsync(cred);
;            
            if (string.IsNullOrEmpty(authModel.SessionId)) throw new Exception("Error logging into WebService, Username/Password perhaps wrong?");

            return authModel;
        }

        public async Task<List<TwentyFourSevenTenant>> GetIndentities(TwentyFourSevenConfiguration authModel)
        {
            List<TwentyFourSevenTenant> result = new List<TwentyFourSevenTenant>();
            Credential cred = new Credential();
            cred.Username = authModel.Username;
            cred.Password = authModel.Password;
            cred.ApplicationId = new Guid(authModel.ApplicationId);
            cred.IdentityId = new Guid("00000000-0000-0000-0000-000000000000");//default identity value

            AuthenticateSoap authServices = new AuthenticateSoapClient(AuthenticateSoapClient.EndpointConfiguration.AuthenticateSoap);
            var identities = await authServices.GetIdentitiesWithCredentialAsync(cred);
            if(identities != null && identities.Count() > 0)
            {
                foreach (var item in identities)
                {
                    TwentyFourSevenTenant tenant = new TwentyFourSevenTenant();
                    tenant.Id = item.Id.ToString();
                    if(item.Client != null)
                    {
                        tenant.Name = item.Client.Name;
                    }
                    result.Add(tenant);
                }
            }
            return result;
        }

        public async Task<Company[]> GetCompanies()
        {
            string sessionId = await getTwenty4SevenSessionId();
            var companyClient = new CompanyServiceSoapClient(CompanyServiceSoapClient.EndpointConfiguration.CompanyServiceSoap);
            companyClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, companyClient.Endpoint.Address.Uri)));

            var sp = new CompanySearchParameters() { ChangedAfter = new DateTime(2000, 1, 1) };
            var companies = await companyClient.GetCompaniesAsync(sp, new string[] { "Name", "Type", "Id" });

            return companies;
        }

        public async Task<TaxCodeElement[]> GetTaxCodes()
        {
            string sessionId = await getTwenty4SevenSessionId();
            var accountClient = new AccountServiceSoapClient(AccountServiceSoapClient.EndpointConfiguration.AccountServiceSoap);
            accountClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, accountClient.Endpoint.Address.Uri)));
            return await accountClient.GetTaxCodeListAsync();
        }

        public async Task<Company> SyncCustomer(Customer customer)
        {
            string sessionId = await getTwenty4SevenSessionId();
            var companyClient = new CompanyServiceSoapClient(CompanyServiceSoapClient.EndpointConfiguration.CompanyServiceSoap);
            companyClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, companyClient.Endpoint.Address.Uri)));

            var company = new Company();
            if (customer.TwentyFour7Id != null && customer.TwentyFour7Id != 0)
            {
                company.Id = (int)customer.TwentyFour7Id;
                company.ExplicitlySpecifyNewCompanyIdSpecified = false;
            }
            else
            {
                company.Id = (int)customer.Custom_Number;
                company.ExplicitlySpecifyNewCompanyId = true;
                company.ExplicitlySpecifyNewCompanyIdSpecified = true;
            }

            company.Name = customer.Name;
            company.FirstName = "";
            company.NickName = "";
            if (!string.IsNullOrEmpty(customer.Email) || !string.IsNullOrEmpty(customer.Invoice_Email))
            {
                company.EmailAddresses = new EmailAddresses();
                if (!string.IsNullOrEmpty(customer.Email))
                {
                    company.EmailAddresses.Work = new EmailAddress() { Value = customer.Email };
                }
                if (!string.IsNullOrEmpty(customer.Invoice_Email))
                {
                    company.EmailAddresses.Invoice = new EmailAddress() { Value = customer.Invoice_Email };
                }
            }
            if (!string.IsNullOrEmpty(customer.Phone))
            {
                company.PhoneNumbers = new PhoneNumbers() { Work = new PhoneNumber() { Value = customer.Phone } };
            }
            if (customer.IsCustomer != null && (bool)customer.IsCustomer)
            {
                company.Type = CompanyType.Consumer;
            }
            /*if (!string.IsNullOrEmpty(customer.VAT))
            {
                company.Type = CompanyType.Business;
            }*/
            if (customer.IsSupplier != null && (bool)customer.IsSupplier)
            {
                company.Type = CompanyType.Supplier;
            }
            company.OrganizationNumber = customer.OrganizationNumber;

            var addresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);

            if (addresses.Count() > 0)
            {
                company.Addresses = new _24SevenIntegration.CompanyReference.Addresses();
                foreach (var item in addresses)
                {
                    _24SevenIntegration.CompanyReference.Address address = new _24SevenIntegration.CompanyReference.Address();
                    if (!string.IsNullOrEmpty(item.Country))
                    {
                        address.Country = item.Country.Substring(0, 2);
                    }
                    address.Name = item.Address1;
                    address.Street = item.Address2;
                    address.PostalCode = item.PostCode;
                    address.PostalArea = item.City;
                    if (item.Type != null && item.Type > 0)
                    {
                        if (item.Type ==  Constants.CUSTOMER_POSTAL_ADDRESS)//delivery Constants.TWENTY_FOUR_SEVEN_ADDRESS_TYPE_DELIVERY
                        {
                            company.Addresses.Delivery = address;
                        }
                        else if (item.Type == Constants.CUSTOMER_PROJECT_ADDRESS)//invoice Constants.TWENTY_FOUR_SEVEN_ADDRESS_TYPE_INVOICE
                        {
                            company.Addresses.Invoice = address;
                        }
                        else if (item.Type == Constants.CUSTOMER_VISITING_ADDRESS)//visiting
                        {
                            address.Street = item.Address1;
                            company.Addresses.Visit = address;
                        }
                        else if (item.Type == Constants.CUSTOMER_POSTAL_ADDRESS)//post
                        {
                            address.Street = item.Address1;
                            company.Addresses.Post = address;
                        }
                    }
                }
            }

            var companies = await companyClient.SaveCompaniesAsync(new Company[] { company });
            if (companies != null && companies.Length > 0)
            {
                var resultObj = companies[0];
                if (resultObj.APIException != null)
                {
                    throw new Exception(resultObj.APIException.Message);
                }

                return resultObj;
            }
            else
            {
                throw new Exception("Something went wrong!");
            }
        }

        public async Task DeleteCustomer(List<Customer> customers)
        {
            customers = customers.FindAll(x => x.TwentyFour7Id != null && x.TwentyFour7Id > 0);
            if (customers.Count > 0)
            {
                var companies = new List<Company>();
                foreach (var customer in customers)
                {
                    var company = new Company();
                    company.Id = (int)customer.TwentyFour7Id;
                    companies.Add(new Company() { Id = (int)customer.TwentyFour7Id });
                }

                string sessionId = await getTwenty4SevenSessionId();
                var companyClient = new CompanyServiceSoapClient(CompanyServiceSoapClient.EndpointConfiguration.CompanyServiceSoap);
                companyClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, companyClient.Endpoint.Address.Uri)));

                var result = await companyClient.DeleteCompaniesAsync(companies.ToArray());
            }
        }

        public async Task GetInvoices()
        {
            string sessionId = await getTwenty4SevenSessionId();

            //var sp = new InvoiceSearchParameters() { ChangedAfter = new DateTime(2000, 1, 1) };
            //var invoices = invoiceService.GetInvoices(sp, new string[] { "OrderId", "CustomerName", "OrderStatus" }, new string[] { "ProductName", "ProductId"});

            var accountClient = new AccountServiceSoapClient(AccountServiceSoapClient.EndpointConfiguration.AccountServiceSoap);
            accountClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, accountClient.Endpoint.Address.Uri)));
            
            var transactionClient = new TransactionServiceSoapClient(TransactionServiceSoapClient.EndpointConfiguration.TransactionServiceSoap);
            transactionClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, transactionClient.Endpoint.Address.Uri)));

            TransactionSearchParameters transactionSearchParameters = new TransactionSearchParameters();
            transactionSearchParameters.DateStart = DateTime.Now.AddYears(-1);
            transactionSearchParameters.DateEnd = DateTime.Now.AddYears(1);
            var transactions = await transactionClient.GetTransactionsAsync(transactionSearchParameters);
            var str = JsonConvert.SerializeObject(transactions);
            var types = await accountClient.GetTypeListAsync();
            var typesStr = JsonConvert.SerializeObject(types);
        }

        public async Task<int> CreateInvoiceJournal(List<Invoice> invoices)
        {
            string sessionId = await getTwenty4SevenSessionId();
            try
            {
                if (invoices != null && invoices.Count > 0)
                {
                    var accountClient = new AccountServiceSoapClient(AccountServiceSoapClient.EndpointConfiguration.AccountServiceSoap);
                    accountClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, accountClient.Endpoint.Address.Uri)));

                    BundleList bundleList = new BundleList();
                    bundleList.AllowDifference = false;
                    bundleList.DirectLedger = false;
                    bundleList.SaveOption = 0;

                    bundleList.Bundles = null;

                    List<Bundle> bundlesList = new List<Bundle>();

                    foreach (var invoice in invoices)
                    {
                        if (invoice.Invoice_Date == null)
                        {
                            invoice.Invoice_Date = DateTime.Now;
                        }
                        if (invoice.Due_Date == null)
                        {
                            invoice.Due_Date = DateTime.Now.AddDays(1);
                        }

                        Bundle bundle = new Bundle();
                        bundle.YearId = DateTime.Now.Year;
                        if (invoice.Type == Constants.INVOICE_TYPE_INVOICE)
                        {
                            bundle.Sort = -6;//Utgående faktura
                        }
                        else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE)
                        {
                            bundle.Sort = -3;//Utgående kreditnota
                        }
                        bundle.Name = $"Bundle posting on {DateTime.Now.ToString("dd.MM.yyyy")}";

                        List<Voucher> vouchersList = new List<Voucher>();

                        Voucher voucher = new Voucher();
                        voucher.TransactionNo = invoice.Number ?? 0;
                        voucher.Sort = -1;

                        var vat = invoice.Grand_Total + invoice.Rounding_Value - invoice.Total_Sum;
                        var roundVal = invoice.Rounding_Value ?? 0;
                        var grandTotal = invoice.Grand_Total ?? 0;
                        decimal invoiceAmount = grandTotal + roundVal;
                        var invoiceSumWithoutVat = invoice.Total_Sum ?? 0;

                        // Total for Invoice
                        List<Entry> entriesList = new List<Entry>();
                        Entry debitEntry = new Entry();
                        debitEntry.Date = invoice.Invoice_Date.Value;
                        debitEntry.AccountId = 1500;

                        var customerObj = await _customerRepository.GetSingle(x => x.Id == (invoice.Customer_Id ?? 0));
                        var customerTwenty4SevenId = customerObj != null && customerObj.TwentyFour7Id != null && customerObj.TwentyFour7Id > 0 ? customerObj.TwentyFour7Id : 0;
                        debitEntry.CustomerId = (int)customerTwenty4SevenId;
                        debitEntry.Comment = string.Empty;
                        debitEntry.Amount = invoiceAmount;
                        debitEntry.CurrencyRate = 1;
                        debitEntry.CurrencyUnit = 1;
                        debitEntry.CurrencyId = "NOK";
                        debitEntry.DueDate = invoice.Due_Date.Value;
                        entriesList.Add(debitEntry);


                        // We have to split it by Accountno from Materials (split by total)
                        Entry creditEntry = new Entry();
                        creditEntry.Date = invoice.Invoice_Date.Value;
                        creditEntry.AccountId = 3010;
                        creditEntry.CustomerId = (int)customerTwenty4SevenId;
                        creditEntry.Comment = string.Empty;
                        creditEntry.Amount = invoiceSumWithoutVat * -1;
                        creditEntry.CurrencyRate = 1;
                        creditEntry.CurrencyUnit = 1;
                        creditEntry.CurrencyId = "NOK";
                        creditEntry.DueDate = invoice.Due_Date.Value;
                        entriesList.Add(creditEntry);

                        if (vat != 0)
                        {
                            creditEntry.TaxNo = "3";

                            Entry taxEntry = new Entry();
                            taxEntry.Date = invoice.Invoice_Date.Value;
                            taxEntry.AccountId = 2700;
                            taxEntry.CustomerId = (int)customerTwenty4SevenId;
                            taxEntry.Comment = string.Empty;
                            taxEntry.Amount = (vat ?? 0) * -1;
                            taxEntry.CurrencyRate = 1;
                            taxEntry.CurrencyUnit = 1;
                            taxEntry.CurrencyId = "NOK";
                            taxEntry.DueDate = invoice.Due_Date.Value;
                            entriesList.Add(taxEntry);
                        }
                        if (vat == 0)
                        {
                            /*if (invoiceView.IsForeignCustomer)
                            {
                                creditEntry.TaxNo = "52";
                            }
                            else*/
                            {
                                creditEntry.TaxNo = "5";
                            }
                            creditEntry.AccountId = 3100;

                            //Entry taxEntry = new Entry();
                            //taxEntry.Date = invoice.Invoice_Date.Value;
                            //taxEntry.AccountId = 0;
                            //taxEntry.CustomerId = invoice.Customer_Id;
                            //taxEntry.Comment = string.Empty;
                            //taxEntry.Amount = (vat ?? 0) * -1;
                            //taxEntry.CurrencyRate = 1;
                            //taxEntry.CurrencyUnit = 1;
                            //taxEntry.CurrencyId = "NOK";
                            //taxEntry.DueDate = invoice.Due_Date.Value;
                            //entriesList.Add(taxEntry);
                        }
                        voucher.Entries = entriesList.ToArray();
                        vouchersList.Add(voucher);

                        bundle.Vouchers = vouchersList.ToArray();

                        bundlesList.Add(bundle);

                    }
                    bundleList.Bundles = bundlesList.ToArray();

                    var saveReposponse = await accountClient.SaveBundleListAsync(bundleList);
                    return (int)saveReposponse.Type;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return 500;
        }

        public async Task<InvoiceOrder> sampleTried(Invoice model)
        {
            string sessionId = await getTwenty4SevenSessionId();

            try
            {
                var accountClient = new AccountServiceSoapClient(AccountServiceSoapClient.EndpointConfiguration.AccountServiceSoap);
                accountClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, accountClient.Endpoint.Address.Uri)));

                BundleList bundleList = new BundleList();
                bundleList.AllowDifference = false;
                bundleList.DirectLedger = false;
                bundleList.SaveOption = 0;

                bundleList.Bundles = null;
                Bundle bundle = new Bundle();
                bundle.YearId = 2021;
                bundle.Name = "Test 1";
                bundle.Sort = -6;

                List<Voucher> vouchersList = new List<Voucher>();
                Voucher voucher = new Voucher();
                voucher.TransactionNo = 100012;// accountService.GetEntryId(new EntryId() { Date = DateTime.Now, SortNo = 1}).EntryNo;
                voucher.Sort = -1;

                List<Entry> entriesList = new List<Entry>();
                Entry entry1 = new Entry();
                entry1.Date = DateTime.Now;
                entry1.AccountId = 1500;
                entry1.CustomerId = 2;
                entry1.Comment = "entry 1 text";
                entry1.Amount = 100;
                entry1.CurrencyRate = 1;
                entry1.CurrencyUnit = 1;
                entry1.CurrencyId = "NOK";
                entry1.DueDate = DateTime.Now.AddDays(2);
                //entry1.LinkId = Guid.NewGuid();


                Entry taxEntry = new Entry();
                taxEntry.Date = DateTime.Now;
                taxEntry.AccountId = 2700;
                taxEntry.CustomerId = 2;
                taxEntry.Comment = "taxt entry text";
                taxEntry.Amount = -20;
                taxEntry.CurrencyRate = 1;
                taxEntry.CurrencyUnit = 1;
                taxEntry.CurrencyId = "NOK";
                taxEntry.DueDate = DateTime.Now.AddDays(2);
                // taxEntry.LinkId = Guid.NewGuid();


                Entry entry2 = new Entry();
                entry2.Date = DateTime.Now;
                entry2.AccountId = 3000;
                entry2.CustomerId = 2;
                entry2.Comment = "entry 2 text";
                entry2.Amount = -80;
                entry2.CurrencyRate = 1;
                entry2.CurrencyUnit = 1;
                entry2.CurrencyId = "NOK";
                entry2.DueDate = DateTime.Now.AddDays(2);

                entry2.TaxNo = "3";

                // entry2.LinkId = Guid.NewGuid();
                entriesList.Add(entry2);
                entriesList.Add(taxEntry);
                entriesList.Add(entry1);

                voucher.Entries = entriesList.ToArray();

                vouchersList.Add(voucher);

                bundle.Vouchers = vouchersList.ToArray();

                List<Bundle> bundlesList = new List<Bundle>();
                bundlesList.Add(bundle);

                bundleList.Bundles = bundlesList.ToArray();

                var saveReposponse = await accountClient.SaveBundleListAsync(bundleList);

            }
            catch (Exception ex)
            {

            }

            return null;
        }


        private CookieContainer getCookie(string sessionId, Uri uri)
        {
            var cookies = new CookieContainer();
            cookies.Add(uri, new Cookie(SessionCookieName, sessionId) { Domain = DomainName });
            return cookies;
        }

    }

    public class CookieBehavior : IEndpointBehavior
    {
        private readonly CookieContainer _cookieCont;

        public CookieBehavior(CookieContainer cookieCont)
        {
            _cookieCont = cookieCont;
        }

        public void AddBindingParameters(ServiceEndpoint serviceEndpoint, BindingParameterCollection bindingParameters) { }

        public void ApplyClientBehavior(ServiceEndpoint serviceEndpoint, ClientRuntime behavior)
        {
            behavior.ClientMessageInspectors.Add(new CookieMessageInspector(_cookieCont));
        }

        public void ApplyDispatchBehavior(ServiceEndpoint serviceEndpoint, EndpointDispatcher endpointDispatcher) { }

        public void Validate(ServiceEndpoint serviceEndpoint) { }
    }

    public class CookieMessageInspector : IClientMessageInspector
    {
        private readonly CookieContainer _cookieCont;

        public CookieMessageInspector(CookieContainer cookieCont)
        {
            _cookieCont = cookieCont;
        }

        public void AfterReceiveReply(ref Message reply, object correlationState)
        {
            object obj;
            if (reply.Properties.TryGetValue(HttpResponseMessageProperty.Name, out obj))
            {
                var httpResponseMsg = obj as HttpResponseMessageProperty;
                if (!string.IsNullOrEmpty(httpResponseMsg?.Headers["Set-Cookie"]))
                {
                    _cookieCont.SetCookies((Uri)correlationState, httpResponseMsg.Headers["Set-Cookie"]);
                }
            }
        }

        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            object obj;
            if (request.Properties.TryGetValue(HttpRequestMessageProperty.Name, out obj))
            {
                var httpRequestMsg = obj as HttpRequestMessageProperty;
                SetRequestCookies(channel, httpRequestMsg);
            }
            else
            {
                var httpRequestMsg = new HttpRequestMessageProperty();
                SetRequestCookies(channel, httpRequestMsg);
                request.Properties.Add(HttpRequestMessageProperty.Name, httpRequestMsg);
            }

            return channel.RemoteAddress.Uri;
        }

        private void SetRequestCookies(IClientChannel channel, HttpRequestMessageProperty httpRequestMessage)
        {
            httpRequestMessage.Headers["Cookie"] = _cookieCont.GetCookieHeader(channel.RemoteAddress.Uri);
        }
    }
}
