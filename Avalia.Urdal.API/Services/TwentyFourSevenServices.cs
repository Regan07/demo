using Avalia.Urdal.API._24SevenIntegration.AccountReference;
using Avalia.Urdal.API._24SevenIntegration.AuthReference;
using Avalia.Urdal.API._24SevenIntegration.ClientReference;
using Avalia.Urdal.API._24SevenIntegration.CompanyReference;
using Avalia.Urdal.API._24SevenIntegration.InvoiceReference;
using Avalia.Urdal.API._24SevenIntegration.ProductService;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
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
        private readonly ILoggerManager _loggerManager;
        private readonly IDBRepository<TwentyFourSevenConfiguration> _twenty4SevenConfigRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<ProductGroup> _productGroupsRepository;
        private readonly IDBRepository<DAL.Models.Product> _productsRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSaleTypeRepository;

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

        public TwentyFourSevenServices(
            ILoggerManager loggerManager,
            IDBRepository<TwentyFourSevenConfiguration> twenty4SevenConfigRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<ProductGroup> productGroupsRepository,
            IDBRepository<DAL.Models.Product> productsRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<CustomerSaleType> customerSaleTypeRepository)
        {
            _loggerManager = loggerManager;
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _twenty4SevenConfigRepository = twenty4SevenConfigRepository;
            _hoursRepository = hoursRepository;
            _productGroupsRepository = productGroupsRepository;
            _productsRepository = productsRepository;
            _invoicesRepository = invoicesRepository;
            _workTypesRepository = workTypesRepository;
            _customerSaleTypeRepository = customerSaleTypeRepository;
        }

        private async Task<string> getTwenty4SevenSessionId()
        {
            var _twenty4SevenConfiguration = await _twenty4SevenConfigRepository.GetSingle(x => x.Id != 0);

            if (_twenty4SevenConfiguration == null) throw new Exception("Twenty 4 Seven config not found !");

            // DateTime validTill = DateTime.MinValue;
            // if (_twenty4SevenConfiguration.SessionValidTill != null)
            // {
            //     validTill = _twenty4SevenConfiguration.SessionValidTill.Value;
            // }

            // TimeSpan spanMe = DateTime.Now.Subtract(validTill);

            // if (spanMe.TotalHours >= 24)
            if (_twenty4SevenConfiguration.SessionValidTill == null || (_twenty4SevenConfiguration.SessionValidTill != null && _twenty4SevenConfiguration.SessionValidTill.Value <= DateTime.Now.AddMinutes(-5)))
            {
                var authResult = await Authenticate(_twenty4SevenConfiguration);
                _twenty4SevenConfiguration.SessionId = authResult.SessionId;
                _twenty4SevenConfiguration.SessionValidTill = DateTime.Now.AddHours(24).AddMinutes(-5);
                await _twenty4SevenConfigRepository.Update(_twenty4SevenConfiguration);
            }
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
            authModel.SessionValidTill = DateTime.Now.AddHours(24).AddMinutes(-5);

            if (string.IsNullOrEmpty(authModel.SessionId)) throw new Exception("Error logging into WebService, Username/Password perhaps wrong?");

            return authModel;
        }

        public async Task GetInvoiceTest()
        {
            string sessionId = "imbxbpb30wyg5bqxoepsq1dr";

            var productClient = new ProductServiceSoapClient(ProductServiceSoapClient.EndpointConfiguration.ProductServiceSoap);
            productClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, productClient.Endpoint.Address.Uri)));

            var tsCategories = await productClient.GetCategoriesAsync(new string[] { "Id", "No", "Name" });

            var test = JsonConvert.SerializeObject(tsCategories);

            var invoiceClient = new InvoiceServiceSoapClient(InvoiceServiceSoapClient.EndpointConfiguration.InvoiceServiceSoap);
            invoiceClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, invoiceClient.Endpoint.Address.Uri)));
            InvoiceSearchParameters invoiceSearchParameters = new InvoiceSearchParameters();
            invoiceSearchParameters.InvoiceIds = new int[] { 112736 };

            string[] propertiesToReturn = new string[]
                                                {
                                                    "OrderId", "CustomerId", "CustomerName",
                                                    "CustomerDeliveryName",
                                                    "InvoiceId",
                                                    "OCR",
                                                    "PaymentMethodId",
                                                    "PaymentAmount",
                                                    "GLNNumber",
                                                    "ReferenceNumber",
                                                    "DateInvoiced"
                                                };

            var invoicesResult = await invoiceClient.GetInvoicesAsync(invoiceSearchParameters, propertiesToReturn, null);
            var invoiceObj = invoicesResult.FirstOrDefault();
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
            if (identities != null && identities.Length > 0)
            {
                foreach (var item in identities)
                {
                    TwentyFourSevenTenant tenant = new TwentyFourSevenTenant();
                    tenant.Id = item.Id.ToString();
                    if (item.Client != null)
                    {
                        tenant.Name = item.Client.Name;
                    }
                    result.Add(tenant);
                }
            }
            return result;
        }

        public async Task<List<AccountingGroup>> GetSaleTypes()
        {
            string sessionId = await getTwenty4SevenSessionId();

            var clientService = new ClientServiceSoapClient(ClientServiceSoapClient.EndpointConfiguration.ClientServiceSoap);
            clientService.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, clientService.Endpoint.Address.Uri)));
            var groupTypes = await clientService.GetTypeGroupListAsync(TypeGroupModule.Sale);
            if (groupTypes != null)
            {
                return groupTypes.ToList();
            }
            else
            {
                return new List<AccountingGroup>();
            }
        }

        public async Task<int> GetLastInvoiceNumber()
        {
            string sessionId = await getTwenty4SevenSessionId();

            var clientService = new ClientServiceSoapClient(ClientServiceSoapClient.EndpointConfiguration.ClientServiceSoap);
            clientService.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, clientService.Endpoint.Address.Uri)));
            var groupTypes = await clientService.GetTypeGroupListAsync(TypeGroupModule.Sale);


            var _twenty4SevenConfiguration = await _twenty4SevenConfigRepository.GetSingle(x => x.Id != 0);
            if (_twenty4SevenConfiguration == null || _twenty4SevenConfiguration.TakeInvoiceNumberFromTwentyFourSeven == null || _twenty4SevenConfiguration.TakeInvoiceNumberFromTwentyFourSeven == false)
            {
                return 0;
            }

            var invoiceClient = new InvoiceServiceSoapClient(InvoiceServiceSoapClient.EndpointConfiguration.InvoiceServiceSoap);
            invoiceClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, invoiceClient.Endpoint.Address.Uri)));

            InvoiceSearchParameters invoiceSearchParameters = new InvoiceSearchParameters();
            if (_twenty4SevenConfiguration.LastInvoiceDateOnTwentyFourSeven != null)
            {
                invoiceSearchParameters.ChangedAfter = _twenty4SevenConfiguration.LastInvoiceDateOnTwentyFourSeven.Value.Date.AddDays(-1);
            }
            else
            {
                invoiceSearchParameters.ChangedAfter = DateTime.Now.AddMonths(-2);
            }

            var result = await invoiceClient.GetInvoicesAsync(invoiceSearchParameters, new string[] { "InvoiceId" }, null);

            if (result != null && result.Any())
            {
                var maxInvNumber = result.Max(x => x.InvoiceId);
                return maxInvNumber;
            }
            return 0;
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

        public async Task SyncAllCustomersFrom24_7IntoDigitool()
        {
            var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTwentyFour7Id>();

            string sessionId = await getTwenty4SevenSessionId();
            var companyClient = new CompanyServiceSoapClient(CompanyServiceSoapClient.EndpointConfiguration.CompanyServiceSoap);
            companyClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, companyClient.Endpoint.Address.Uri)));

            string[] propertiesToReturn = new string[]
                                                {
                                                    "Name", "Type", "Id",
                                                    "OrganizationNumber",
                                                    "Addresses",
                                                    "PhoneNumbers",
                                                    "EmailAddresses",
                                                    "Country",
                                                    "Note",
                                                    "Status",
                                                    "PaymentTime"
                                                };

            int page = 1;
            bool canRead = true;
            while (canRead)
            {
                var sp = new SyncSearchParameters() { Page = page };
                var companiesResult = await companyClient.GetCompanySyncListAsync(sp);
                var items = companiesResult.Items;

                if (items != null && items.Length > 0)
                {
                    var ids = items.Select(x => x.CompanyId);
                    var companies = await companyClient.GetCompaniesAsync(new CompanySearchParameters() { CompanyIds = ids.ToArray() }, propertiesToReturn);
                    if (companies != null && companies.Length > 0)
                    {
                        foreach (var company in companies)
                        {
                            var customerExists = allCustomers.FirstOrDefault(x => x.TwentyFour7Id != null && x.TwentyFour7Id == company.Id);
                            if (customerExists == null)
                            {
                                var customer = new Customer();
                                customer.TwentyFour7Id = company.Id;
                                customer.Custom_Number = company.Id;
                                customer.Name = company.Name;
                                customer.PaymentTerm = company.PaymentTime;
                                customer.IsActive = true;
                                if (company.EmailAddresses != null)
                                {
                                    if (company.EmailAddresses.Work != null)
                                    {
                                        customer.Email = company.EmailAddresses.Work.Value;
                                    }
                                    if (company.EmailAddresses.Invoice != null)
                                    {
                                        customer.Invoice_Email = company.EmailAddresses.Invoice.Value;
                                    }
                                }
                                if (company.PhoneNumbers != null)
                                {
                                    if (company.PhoneNumbers.Work != null)
                                    {
                                        customer.Phone = company.PhoneNumbers.Work.Value;
                                    }
                                    else if (company.PhoneNumbers.Mobile != null)
                                    {
                                        customer.Phone = company.PhoneNumbers.Mobile.Value;
                                    }
                                }

                                customer.OrganizationNumber = company.OrganizationNumber;

                                if (company.Type == CompanyType.Business)
                                {
                                    customer.IsCustomer = true;
                                }
                                else if (company.Type == CompanyType.Supplier)
                                {
                                    customer.IsSupplier = true;
                                }
                                else if (company.Type == CompanyType.Consumer)
                                {
                                    customer.IsPrivateCustomer = true;
                                }

                                if(customer.IsPrivateCustomer == true)
                                {
                                    customer.CustomerType = Constants.CUSTOMER_PRIVATE;
                                }
                                else
                                {
                                    customer.CustomerType = Constants.CUSTOMER_BUSINESS;
                                }

                                List<CustomerAddress> customerAddresses = new List<CustomerAddress>();

                                if (company.Addresses != null)
                                {
                                    if (company.Addresses.Post != null && !string.IsNullOrEmpty(company.Addresses.Post.Street))
                                    {
                                        CustomerAddress customerAddress = new CustomerAddress();
                                        customerAddress.Type = Constants.CUSTOMER_POSTAL_ADDRESS;
                                        customerAddress.Address1 = company.Addresses.Post.Street;
                                        customerAddress.City = company.Addresses.Post.City;
                                        customerAddress.Country = company.Addresses.Post.Country;
                                        customerAddress.PostCode = company.Addresses.Post.PostalCode;
                                        customerAddress.Address2 = company.Addresses.Post.PostalArea;

                                        customerAddresses.Add(customerAddress);
                                    }
                                    else if (company.Addresses.Delivery != null && !string.IsNullOrEmpty(company.Addresses.Delivery.Street))
                                    {
                                        CustomerAddress customerAddress = new CustomerAddress();
                                        customerAddress.Type = Constants.CUSTOMER_POSTAL_ADDRESS;
                                        customerAddress.Address1 = company.Addresses.Delivery.Street;
                                        customerAddress.City = company.Addresses.Delivery.City;
                                        customerAddress.Country = company.Addresses.Delivery.Country;
                                        customerAddress.PostCode = company.Addresses.Delivery.PostalCode;
                                        customerAddress.Address2 = company.Addresses.Delivery.PostalArea;

                                        customerAddresses.Add(customerAddress);
                                    }

                                    if (company.Addresses.Invoice != null && !string.IsNullOrEmpty(company.Addresses.Invoice.Street))
                                    {
                                        CustomerAddress customerAddress = new CustomerAddress();
                                        customerAddress.Type = Constants.CUSTOMER_INVOICE_ADDRESS;
                                        customerAddress.Address1 = company.Addresses.Invoice.Street;
                                        customerAddress.City = company.Addresses.Invoice.City;
                                        customerAddress.Country = company.Addresses.Invoice.Country;
                                        customerAddress.PostCode = company.Addresses.Invoice.PostalCode;
                                        customerAddress.Address2 = company.Addresses.Invoice.PostalArea;

                                        customerAddresses.Add(customerAddress);
                                    }

                                    if (company.Addresses.Visit != null && !string.IsNullOrEmpty(company.Addresses.Visit.Street))
                                    {
                                        CustomerAddress customerAddress = new CustomerAddress();
                                        customerAddress.Type = Constants.CUSTOMER_VISITING_ADDRESS;
                                        customerAddress.Address1 = company.Addresses.Visit.Street;
                                        customerAddress.City = company.Addresses.Visit.City;
                                        customerAddress.Country = company.Addresses.Visit.Country;
                                        customerAddress.PostCode = company.Addresses.Visit.PostalCode;
                                        customerAddress.Address2 = company.Addresses.Visit.PostalArea;

                                        customerAddresses.Add(customerAddress);
                                    }
                                }

                                if (customerAddresses.Count > 0)
                                {
                                    var firstAddress = customerAddresses.FirstOrDefault();
                                    if (firstAddress != null)
                                    {
                                        customer.Address = firstAddress.Address1 ?? firstAddress.Address2;
                                        customer.City = firstAddress.City;
                                        customer.PostCode = firstAddress.PostCode;
                                        customer.Country = firstAddress.Country;
                                    }
                                }

                                customer = await _customerRepository.Add(customer);

                                if (customerAddresses.Count > 0)
                                {
                                    foreach (var item in customerAddresses)
                                    {
                                        item.Customer_Id = customer.Id;
                                        await _customerAddressRepository.Add(item);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    canRead = false;
                }
                page++;
                if (page > companiesResult.TotalPages)
                {
                    canRead = false;
                }
            }
            //companiesResult.
        }

        public async Task SyncAllProductsFrom24_7IntoDigitool()
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedWithTwentyFour7Id>();
            var allGroups = await _productGroupsRepository.GetAll();

            string sessionId = await getTwenty4SevenSessionId();
            var productClient = new ProductServiceSoapClient(ProductServiceSoapClient.EndpointConfiguration.ProductServiceSoap);
            productClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, productClient.Endpoint.Address.Uri)));

            var tsCategories = await productClient.GetCategoriesAsync(new string[] { "Id", "No", "Name" });

            foreach (var tsCategory in tsCategories)
            {
                var groupObj = allGroups.FirstOrDefault(x => x.TwentyFour7Id != null && x.TwentyFour7Id == tsCategory.Id);
                if (groupObj == null)
                {
                    groupObj = new ProductGroup();
                    groupObj.TwentyFour7Id = tsCategory.Id;
                    groupObj.Name = tsCategory.Name;
                    groupObj.Number = tsCategory.No;
                    groupObj.IsActive = true;
                    groupObj = await _productGroupsRepository.Add(groupObj);
                }
            }

            allGroups = await _productGroupsRepository.GetAll();

            string[] propertiesToReturn = new string[]
                                                {
                                                    "Id", "Name", "No",
                                                    "Cost",
                                                    "Price",
                                                    "TaxRate",
                                                    "Description",
                                                    "Weight",
                                                    "ProductCode",
                                                    "CategoryId"
                                                };

            var sp = new ProductSearchParameters();
            sp.DateChanged = new DateTime(2000, 1, 1);
            var productsResult = await productClient.GetProductsAsync(sp, propertiesToReturn);

            if (productsResult != null && productsResult.Length > 0)
            {
                foreach (var tsProduct in productsResult)
                {
                    var product = allProducts.FirstOrDefault(x => x.TwentyFour7Id != null && x.TwentyFour7Id == tsProduct.Id);
                    if (product == null)
                    {
                        DAL.Models.Product productObj = new DAL.Models.Product();
                        productObj.TwentyFour7Id = tsProduct.Id;
                        productObj.Name = tsProduct.Name;
                        productObj.Number = tsProduct.No;
                        if (tsProduct.Cost < (decimal)-1e28 || tsProduct.Cost > (decimal)1e28)
                        {
                            // Value is too extreme, set it to a default value (e.g., 0)
                            productObj.CostPrice = 0;
                        }
                        else
                        {

                            productObj.CostPrice = tsProduct.Cost;
                        }
                        if (tsProduct.Price < (decimal)-1e28 || tsProduct.Price > (decimal)1e28)
                        {
                            productObj.SalesPrice = 0;
                        }
                        else
                        {
                            productObj.SalesPrice = tsProduct.Price;
                        }
                        productObj.VATId = (int)tsProduct.TaxRate;
                        productObj.Description = tsProduct.Description;
                        if(tsProduct.Weight < (decimal)-1e28 || tsProduct.Weight > (decimal)1e28)
                        {
                            productObj.Weight = 0;
                        }
                        else
                        {
                            productObj.Weight = tsProduct.Weight;
                        }

                        if (productObj.VATId != 0)
                        {
                            productObj.SalesPriceIncVat = productObj.SalesPrice + (productObj.SalesPrice * productObj.VATId / 100);
                        }

                        var groupObj = allGroups.FirstOrDefault(x => x.TwentyFour7Id != null && x.TwentyFour7Id == tsProduct.CategoryId);
                        if (groupObj != null)
                        {
                            productObj.Group_Id = groupObj.Id;
                        }
                        productObj.IsActive = true;
                        productObj.StockItem = true;
                       // _loggerManager.LogInfo("Product trying to insert: " + JsonConvert.SerializeObject(productObj));
                        await _productsRepository.Add(productObj);
                    }
                }
            }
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

            //var test = await GetCompanies();
            //var obj = test.FirstOrDefault(x => x.Id == 200007);
            var companyClient = new CompanyServiceSoapClient(CompanyServiceSoapClient.EndpointConfiguration.CompanyServiceSoap);
            companyClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, companyClient.Endpoint.Address.Uri)));

            var company = new Company();
            if (customer.TwentyFour7Id != null && customer.TwentyFour7Id != 0)
            {
                company.Id = (int)customer.TwentyFour7Id;
                company.ExplicitlySpecifyNewCompanyId = false;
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

            if (customer.PaymentTerm != null)
            {
                company.PaymentTime = (Int16)customer.PaymentTerm;
            }

            if (!string.IsNullOrEmpty(customer.Email) || !string.IsNullOrEmpty(customer.Invoice_Email))
            {
                company.EmailAddresses = new _24SevenIntegration.CompanyReference.EmailAddresses();
                if (!string.IsNullOrEmpty(customer.Email))
                {
                    company.EmailAddresses.Work = new _24SevenIntegration.CompanyReference.EmailAddress() { Value = customer.Email };
                }
                if (!string.IsNullOrEmpty(customer.Invoice_Email))
                {
                    company.EmailAddresses.Invoice = new _24SevenIntegration.CompanyReference.EmailAddress() { Value = customer.Invoice_Email };
                }
            }
            if (!string.IsNullOrEmpty(customer.Phone))
            {
                company.PhoneNumbers = new _24SevenIntegration.CompanyReference.PhoneNumbers() { Work = new _24SevenIntegration.CompanyReference.PhoneNumber() { Value = customer.Phone } };
            }
            if (customer.IsCustomer != null && (bool)customer.IsCustomer)
            {
                company.Type = CompanyType.Business;
            }
            if (customer.IsPrivateCustomer != null && (bool)customer.IsPrivateCustomer)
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

            if (addresses.Any())
            {
                company.Addresses = new _24SevenIntegration.CompanyReference.Addresses();
                foreach (var item in addresses)
                {
                    _24SevenIntegration.CompanyReference.Address address = new _24SevenIntegration.CompanyReference.Address();
                    if (!string.IsNullOrEmpty(item.Country) && item.Country.Length >= 2)
                    {
                        address.Country = item.Country.Substring(0, 2);
                    }
                    address.Name = item.Address1;
                    address.Street = item.Address2;
                    address.PostalCode = item.PostCode;
                    address.PostalArea = item.City;
                    if (item.Type != null && item.Type > 0)
                    {
                        if (item.Type == Constants.CUSTOMER_PROJECT_ADDRESS)//delivery Constants.TWENTY_FOUR_SEVEN_ADDRESS_TYPE_DELIVERY
                        {
                            company.Addresses.Delivery = address;
                        }
                        else if (item.Type == Constants.CUSTOMER_INVOICE_ADDRESS)//invoice Constants.TWENTY_FOUR_SEVEN_ADDRESS_TYPE_INVOICE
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

            //TypeGroup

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

        public async Task<_24SevenIntegration.ProductService.Product> SyncProduct(DAL.Models.Product product)
        {
            string sessionId = await getTwenty4SevenSessionId();
            var productClient = new ProductServiceSoapClient(ProductServiceSoapClient.EndpointConfiguration.ProductServiceSoap);
            productClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, productClient.Endpoint.Address.Uri)));

            _24SevenIntegration.ProductService.Product tsProduct = new _24SevenIntegration.ProductService.Product();
            if (product.TwentyFour7Id != null && product.TwentyFour7Id != 0)
            {
                tsProduct.Id = (int)product.TwentyFour7Id;
            }
            tsProduct.Name = product.Name;
            tsProduct.No = product.Number;
            if (product.CostPrice != null)
            {
                tsProduct.Cost = (decimal)product.CostPrice;
            }
            if (product.SalesPrice != null)
            {
                tsProduct.Price = (decimal)product.SalesPrice;
            }
            if (product.VATId != null)
            {
                tsProduct.TaxRate = (int)product.VATId;
            }
            tsProduct.Description = product.Description;
            if (product.Weight != null)
            {
                tsProduct.Weight = (decimal)product.Weight;
            }
            tsProduct.ProductCode = product.Number;

            if (product.Group_Id != null)
            {
                //make sure the category (group in Digitool)
                var productGroup = await _productGroupsRepository.GetById((int)product.Group_Id);
                if (productGroup != null)
                {
                    if (productGroup.TwentyFour7Id != null && productGroup.TwentyFour7Id != 0)
                    {
                        tsProduct.CategoryId = (int)productGroup.TwentyFour7Id;
                    }
                    else
                    {
                        //need to sync this
                        _24SevenIntegration.ProductService.Category category = new _24SevenIntegration.ProductService.Category();
                        category.No = productGroup.Number;
                        category.Name = productGroup.Name;
                        var categories = await productClient.SaveCategoriesAsync(new _24SevenIntegration.ProductService.Category[] { category });
                        if (categories != null && categories.Length > 0)
                        {
                            var categoryObj = categories[0];
                            if (categoryObj.APIException != null)
                            {
                                throw new Exception(categoryObj.APIException.Message);
                            }
                            productGroup.TwentyFour7Id = categoryObj.Id;

                            await _productGroupsRepository.Update(productGroup);

                            tsProduct.CategoryId = categoryObj.Id;
                        }
                        else
                        {
                            throw new Exception("Something went wrong when creating category!");
                        }
                    }
                }

            }


            var products = await productClient.SaveProductsAsync(new _24SevenIntegration.ProductService.Product[] { tsProduct });
            if (products != null && products.Length > 0)
            {
                var resultObj = products[0];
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

        public async Task<_24SevenIntegration.ProductService.Product> SyncWorkTypeAsProduct(WorkType product)
        {
            string sessionId = await getTwenty4SevenSessionId();
            var productClient = new ProductServiceSoapClient(ProductServiceSoapClient.EndpointConfiguration.ProductServiceSoap);
            productClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, productClient.Endpoint.Address.Uri)));

            _24SevenIntegration.ProductService.Product tsProduct = new _24SevenIntegration.ProductService.Product();
            if (product.TwentyFour7Id != null && product.TwentyFour7Id != 0)
            {
                tsProduct.Id = (int)product.TwentyFour7Id;
            }
            tsProduct.Name = product.Name;
            tsProduct.No = product.Number;
            if (product.Price != null)
            {
                tsProduct.Cost = (decimal)product.Price;
            }
            if (product.Sale_Price != null)
            {
                tsProduct.Price = (decimal)product.Sale_Price;
            }
            tsProduct.TaxRate = 25;//set as default
            tsProduct.Description = product.Name;
            tsProduct.ProductCode = product.Number;

            if (product.Group_Id != null)
            {
                //make sure the category (group in Digitool)
                var productGroup = await _productGroupsRepository.GetById((int)product.Group_Id);
                if (productGroup != null)
                {
                    if (productGroup.TwentyFour7Id != null && productGroup.TwentyFour7Id != 0)
                    {
                        tsProduct.CategoryId = (int)productGroup.TwentyFour7Id;
                    }
                    else
                    {
                        //need to sync this
                        _24SevenIntegration.ProductService.Category category = new _24SevenIntegration.ProductService.Category();
                        category.No = productGroup.Number;
                        category.Name = productGroup.Name;
                        var categories = await productClient.SaveCategoriesAsync(new _24SevenIntegration.ProductService.Category[] { category });
                        if (categories != null && categories.Length > 0)
                        {
                            var categoryObj = categories[0];
                            if (categoryObj.APIException != null)
                            {
                                throw new Exception(categoryObj.APIException.Message);
                            }
                            productGroup.TwentyFour7Id = categoryObj.Id;

                            await _productGroupsRepository.Update(productGroup);

                            tsProduct.CategoryId = categoryObj.Id;
                        }
                        else
                        {
                            throw new Exception("Something went wrong when creating category!");
                        }
                    }
                }

            }


            var products = await productClient.SaveProductsAsync(new _24SevenIntegration.ProductService.Product[] { tsProduct });
            if (products != null && products.Length > 0)
            {
                var resultObj = products[0];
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

        public async Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {

            InvoiceOrder invoiceOrder = new InvoiceOrder();
            try
            {
                string sessionId = await getTwenty4SevenSessionId();
                var invoiceClient = new InvoiceServiceSoapClient(InvoiceServiceSoapClient.EndpointConfiguration.InvoiceServiceSoap);
                invoiceClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, invoiceClient.Endpoint.Address.Uri)));

                invoiceOrder.ReferenceNumber = invoice.Number.Value.ToString();

                var customerObj = await _customerRepository.GetSingle(x => x.Id == (invoice.Customer_Id ?? 0));
                if (customerObj != null)
                {
                    if (customerObj.TwentyFour7Id != null && customerObj.TwentyFour7Id != 0)
                    {
                        invoiceOrder.CustomerId = (int)customerObj.TwentyFour7Id;
                    }
                    else
                    {
                        //sync to twentyfour7
                        var companyObj = await SyncCustomer(customerObj);
                        customerObj.TwentyFour7Id = companyObj.Id;
                        await _customerRepository.Update(customerObj);

                        invoiceOrder.CustomerId = companyObj.Id;
                    }

                    //set sale type
                    if (customerObj.SaleTypeId != null && customerObj.SaleTypeId != 0)
                    {
                        var saleTypeObj = await _customerSaleTypeRepository.GetById((int)customerObj.SaleTypeId);
                        if (saleTypeObj != null && saleTypeObj.TwentyFour7Id != null && saleTypeObj.TwentyFour7Id != 0)
                        {
                            invoiceOrder.TypeOfSaleId = (int)saleTypeObj.TwentyFour7Id;
                        }
                    }
                }

                if (invoice.Invoice_Date != null)
                {
                    invoiceOrder.DateInvoiced = invoice.Invoice_Date.Value;
                }
                if (invoice.Due_Date != null)
                {
                    invoiceOrder.DeliveryDate = invoice.Due_Date.Value;
                }

                invoiceOrder.YourReference = invoice.Your_Reference;
                invoiceOrder.OrderStatus = OrderSlipStateType.Invoiced;
                invoiceOrder.PaymentTime = invoice.Payment_Term ?? 0;
                invoiceOrder.InvoiceText = CommonHelper.StripHTML(invoice.Comments);
                invoiceOrder.Distributor = Distributor.Manual;
                invoiceOrder.DistributionMethod = _24SevenIntegration.InvoiceReference.DistributionMethod.Print;

                var _twenty4SevenConfiguration = await _twenty4SevenConfigRepository.GetSingle(x => x.Id != 0);
                if (_twenty4SevenConfiguration != null && _twenty4SevenConfiguration.DepartmentId != null && _twenty4SevenConfiguration.DepartmentId != 0)
                {
                    invoiceOrder.DepartmentId = (int)_twenty4SevenConfiguration.DepartmentId;
                }

                List<InvoiceRow> invoiceRows = new List<InvoiceRow>();

                IEnumerable<int?> allInvoiceableIds = invoiceItems.Select(x => x.Product_Id);
                if (allInvoiceableIds == null) allInvoiceableIds = new List<int?>();
                var allProducts = await _productsRepository.GetMultiple(x => allInvoiceableIds.Contains(x.Id));
                var allWorkTypes = await _workTypesRepository.GetAll();
                var allHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();

                foreach (var item in invoiceItems)
                {
                    InvoiceRow invoiceRow = new InvoiceRow();
                    invoiceRow.DiscountRate = item.Discount ?? 0;
                    invoiceRow.Quantity = item.Qty ?? 0;
                    invoiceRow.Price = item.Base_Price ?? 0;
                    invoiceRow.Cost = item.Net_Price ?? 0;
                    invoiceRow.Name = item.Description;
                    invoiceRow.VatRate = item.Vat ?? 0;
                    invoiceRow.ProductNo = item.Number;
                    invoiceRow.Type = RowType.Normal;
                    invoiceRow.ProductId = 0;

                    if (item.Product_Id != null)
                    {
                        var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);

                        if (productObj != null)
                        {
                            if (productObj.TwentyFour7Id != null && productObj.TwentyFour7Id != 0)
                            {
                                invoiceRow.ProductId = (int)productObj.TwentyFour7Id;
                            }
                            else
                            {
                                //sync the product
                                var _247Product = await SyncProduct(productObj);
                                if (_247Product != null)
                                {
                                    invoiceRow.ProductId = _247Product.Id;

                                    productObj.TwentyFour7Id = _247Product.Id;
                                    await _productsRepository.Update(productObj);
                                }
                            }
                        }
                    }
                    else if (item.Hour_Ref_Id != null)
                    {
                        var hourObj = allHours.FirstOrDefault(x => x.Id == item.Hour_Ref_Id);
                        if (hourObj != null && hourObj.Work_Id != null)
                        {
                            var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hourObj.Work_Id);
                            if (workTypeObj != null)
                            {
                                if (workTypeObj.TwentyFour7Id != null && workTypeObj.TwentyFour7Id != 0)
                                {
                                    invoiceRow.ProductId = (int)workTypeObj.TwentyFour7Id;
                                }
                                else
                                {
                                    //sync the product
                                    var _247Product = await SyncWorkTypeAsProduct(workTypeObj);
                                    if (_247Product != null)
                                    {
                                        invoiceRow.ProductId = _247Product.Id;

                                        workTypeObj.TwentyFour7Id = _247Product.Id;
                                        await _workTypesRepository.Update(workTypeObj);
                                    }
                                }
                            }
                        }
                    }

                    invoiceRows.Add(invoiceRow);
                }

                //is creditnote
                if ((invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && invoice.Invoice_Ref != null)
                {
                    var refInvoiceObj = await _invoicesRepository.GetById((int)invoice.Invoice_Ref);
                    if (refInvoiceObj != null && refInvoiceObj.TwentyFour7Id != null && refInvoiceObj.TwentyFour7Id != 0)
                    {
                        invoiceOrder.ReferenceInvoiceId = (int)refInvoiceObj.TwentyFour7Id;
                    }
                }

                invoiceOrder.InvoiceRows = invoiceRows.ToArray();

                InvoiceOrder[] invoiceOrders = new InvoiceOrder[1];
                invoiceOrders[0] = invoiceOrder;
                var invoices = await invoiceClient.SaveInvoicesAsync(invoiceOrders);

                //invoiceClient.GetInvoicesAsync(new InvoiceSearchParameters().ChangedAfter, )

                if (invoices != null && invoices.Length > 0)
                {
                    var resultObj = invoices[0];
                    if (resultObj.APIException != null)
                    {
                        throw new Exception(resultObj.APIException.Message);
                    }
                    invoice.TwentyFour7Id = resultObj.InvoiceId;

                    await _invoicesRepository.Update(invoice);
                }
                else
                {
                    throw new Exception("Something went wrong!");
                }

                //update the last invoice date in config
                if (_twenty4SevenConfiguration != null)
                {
                    _twenty4SevenConfiguration.LastInvoiceDateOnTwentyFourSeven = DateTime.Now.Date;
                    await _twenty4SevenConfigRepository.Update(_twenty4SevenConfiguration);
                }

                return invoice;
            }
            catch
            {
                //for 24_7 integration alone if the invoice sync fails then reset the invoice to draft again.
                invoice.Number = null;
                invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                await _invoicesRepository.Update(invoice);

                _loggerManager.LogInfo($"Invoice id: {invoice.Id} , Model posted : {JsonConvert.SerializeObject(invoiceOrder)}");

                throw;
            }
        }

        //public async Task<int> CreateInvoiceJournal(List<Invoice> invoices)
        //{
        //    string sessionId = await getTwenty4SevenSessionId();
        //    try
        //    {
        //        if (invoices != null && invoices.Count > 0)
        //        {
        //            var accountClient = new AccountServiceSoapClient(AccountServiceSoapClient.EndpointConfiguration.AccountServiceSoap);
        //            accountClient.Endpoint.EndpointBehaviors.Add(new CookieBehavior(getCookie(sessionId, accountClient.Endpoint.Address.Uri)));

        //            BundleList bundleList = new BundleList();
        //            bundleList.AllowDifference = false;
        //            bundleList.DirectLedger = false;
        //            bundleList.SaveOption = 0;

        //            bundleList.Bundles = null;

        //            List<Bundle> bundlesList = new List<Bundle>();

        //            foreach (var invoice in invoices)
        //            {
        //                if (invoice.Invoice_Date == null)
        //                {
        //                    invoice.Invoice_Date = DateTime.Now;
        //                }
        //                if (invoice.Due_Date == null)
        //                {
        //                    invoice.Due_Date = DateTime.Now.AddDays(1);
        //                }

        //                Bundle bundle = new Bundle();
        //                bundle.YearId = DateTime.Now.Year;
        //                if (invoice.Type == Constants.INVOICE_TYPE_INVOICE)
        //                {
        //                    bundle.Sort = -6;//Utgående faktura
        //                }
        //                else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE)
        //                {
        //                    bundle.Sort = -3;//Utgående kreditnota
        //                }
        //                bundle.Name = $"Bundle posting on {DateTime.Now.ToString("dd.MM.yyyy")}";

        //                List<Voucher> vouchersList = new List<Voucher>();

        //                Voucher voucher = new Voucher();
        //                voucher.TransactionNo = invoice.Number ?? 0;
        //                voucher.Sort = -1;

        //                var vat = invoice.Grand_Total + invoice.Rounding_Value - invoice.Total_Sum;
        //                var roundVal = invoice.Rounding_Value ?? 0;
        //                var grandTotal = invoice.Grand_Total ?? 0;
        //                decimal invoiceAmount = grandTotal + roundVal;
        //                var invoiceSumWithoutVat = invoice.Total_Sum ?? 0;

        //                // Total for Invoice
        //                List<Entry> entriesList = new List<Entry>();
        //                Entry debitEntry = new Entry();
        //                debitEntry.Date = invoice.Invoice_Date.Value;
        //                debitEntry.AccountId = 1500;

        //                var customerObj = await _customerRepository.GetSingle(x => x.Id == (invoice.Customer_Id ?? 0));
        //                var customerTwenty4SevenId = customerObj != null && customerObj.TwentyFour7Id != null && customerObj.TwentyFour7Id > 0 ? customerObj.TwentyFour7Id : 0;
        //                debitEntry.CustomerId = (int)customerTwenty4SevenId;
        //                debitEntry.Comment = string.Empty;
        //                debitEntry.Amount = invoiceAmount;
        //                debitEntry.CurrencyRate = 1;
        //                debitEntry.CurrencyUnit = 1;
        //                debitEntry.CurrencyId = "NOK";
        //                debitEntry.DueDate = invoice.Due_Date.Value;
        //                debitEntry.InvoiceReferenceNo = invoice.Number.ToString();
        //                entriesList.Add(debitEntry);


        //                // We have to split it by Accountno from Materials (split by total)
        //                Entry creditEntry = new Entry();
        //                creditEntry.Date = invoice.Invoice_Date.Value;
        //                creditEntry.AccountId = 3010;
        //                creditEntry.CustomerId = (int)customerTwenty4SevenId;
        //                creditEntry.Comment = string.Empty;
        //                creditEntry.Amount = invoiceSumWithoutVat * -1;
        //                creditEntry.CurrencyRate = 1;
        //                creditEntry.CurrencyUnit = 1;
        //                creditEntry.CurrencyId = "NOK";
        //                creditEntry.DueDate = invoice.Due_Date.Value;
        //                creditEntry.InvoiceReferenceNo = invoice.Number.ToString();
        //                entriesList.Add(creditEntry);

        //                if (vat != 0)
        //                {
        //                    creditEntry.TaxNo = "3";

        //                    Entry taxEntry = new Entry();
        //                    taxEntry.Date = invoice.Invoice_Date.Value;
        //                    taxEntry.AccountId = 2700;
        //                    taxEntry.CustomerId = (int)customerTwenty4SevenId;
        //                    taxEntry.Comment = string.Empty;
        //                    taxEntry.Amount = (vat ?? 0) * -1;
        //                    taxEntry.CurrencyRate = 1;
        //                    taxEntry.CurrencyUnit = 1;
        //                    taxEntry.CurrencyId = "NOK";
        //                    taxEntry.DueDate = invoice.Due_Date.Value;
        //                    entriesList.Add(taxEntry);
        //                }
        //                if (vat == 0)
        //                {
        //                    /*if (invoiceView.IsForeignCustomer)
        //                    {
        //                        creditEntry.TaxNo = "52";
        //                    }
        //                    else*/
        //                    {
        //                        creditEntry.TaxNo = "5";
        //                    }
        //                    creditEntry.AccountId = 3100;

        //                    //Entry taxEntry = new Entry();
        //                    //taxEntry.Date = invoice.Invoice_Date.Value;
        //                    //taxEntry.AccountId = 0;
        //                    //taxEntry.CustomerId = invoice.Customer_Id;
        //                    //taxEntry.Comment = string.Empty;
        //                    //taxEntry.Amount = (vat ?? 0) * -1;
        //                    //taxEntry.CurrencyRate = 1;
        //                    //taxEntry.CurrencyUnit = 1;
        //                    //taxEntry.CurrencyId = "NOK";
        //                    //taxEntry.DueDate = invoice.Due_Date.Value;
        //                    //entriesList.Add(taxEntry);
        //                }
        //                voucher.Entries = entriesList.ToArray();
        //                vouchersList.Add(voucher);

        //                bundle.Vouchers = vouchersList.ToArray();

        //                bundlesList.Add(bundle);

        //            }
        //            bundleList.Bundles = bundlesList.ToArray();

        //            var saveReposponse = await accountClient.SaveBundleListAsync(bundleList);
        //            return (int)saveReposponse.Type;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return 500;
        //}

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
