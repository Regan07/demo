using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class UniMicroServices : IUniMicroServices
    {
        private readonly IUniMicroAPIConfiguration _uniMicroAPIConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<ProductUnit> _productUnitsRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly string _uniMicroDateFormat = "yyyy-MM-dd";

        public UniMicroServices(
            IConfiguration configuration,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration,
            IDBRepository<UniMicroConfiguration> uniMicroConfigRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<User> userRepository,
            IDBRepository<ProductUnit> productUnitsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<Product> productsRepository)
        {
            _configuration = configuration;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _uniMicroConfigRepository = uniMicroConfigRepository;
            _customerAddressRepository = customerAddressRepository;
            _customerRepository = customerRepository;
            _userRepository = userRepository;
            _contactRepository = contactRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _productUnitsRepository = productUnitsRepository;
            _invoicesRepository = invoicesRepository;
            _orderRepository = orderRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _productsRepository = productsRepository;
        }

        public UniMicroServices(
            IConfiguration configuration,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration,
            string dbName
            )
        {
            _configuration = configuration;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, dbName);
            _uniMicroConfigRepository = new DBRepository<UniMicroConfiguration>(_configuration, dbName);
            _contactRepository = new DBRepository<Contact>(_configuration, dbName);
        }

        private async Task<UniMicroConfiguration> getUniMicroConfiguration()
        {
            var _uniMicroConfiguration = await _uniMicroConfigRepository.GetSingle(x => x.Id != 0);

            if (_uniMicroConfiguration == null)
            {
                _uniMicroConfiguration = new UniMicroConfiguration();
            }
            return _uniMicroConfiguration;
        }

        public async Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code)
        {
            var httpClient = new HttpClient();
            var pairs = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("client_id", model.ClientId),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                new KeyValuePair<string, string>("redirect_uri", _uniMicroAPIConfiguration.RedirectUrl)
            };

            var content = new FormUrlEncodedContent(pairs);
            var result = await httpClient.PostAsync(new Uri($"{_uniMicroAPIConfiguration.AuthUrl}token"), content);
            var resposnseText = await result.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
            return await updateTokenValues(model, tokenObj);
        }

        public async Task<UniMicroConfiguration> GetAccessTokenFromRefreshToken(UniMicroConfiguration model)
        {
            if (model.ExpiresIn < DateTime.Now) // reduced 10 mins for safety
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", model.ClientId),
                    new KeyValuePair<string, string>("refresh_token", model.RefreshToken),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                    new KeyValuePair<string, string>("redirect_uri", _uniMicroAPIConfiguration.RedirectUrl)
                };

                var content = new FormUrlEncodedContent(pairs);
                var result = await httpClient.PostAsync(new Uri($"{_uniMicroAPIConfiguration.AuthUrl}token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
                return await updateTokenValues(model, tokenObj);
            }
            else
            {
                return model;
            }

        }

        private async Task<UniMicroConfiguration> updateTokenValues(UniMicroConfiguration model, UniMicroAccessTokenFromCodeModel tokenObj)
        {
            model.AccessToken = tokenObj.access_token;
            model.RefreshToken = tokenObj.refresh_token;
            model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-5); // for safety
            return await _uniMicroConfigRepository.Update(model);
        }


        public async Task<UniMicroActiveUserModel> GetActiveUser()
        {
            var response = await MakeAPIRequest("GET", "api/biz/users?action=current-session", null);
            return JsonConvert.DeserializeObject<UniMicroActiveUserModel>(response);
        }

        #region Customer

        public async Task<UniMicroCustomerModel> SyncCustomer(Customer customer)
        {
            string url = "api/biz/customers";
            string response = string.Empty;
            var postModel = new UniMicroCustomerModel();
            if (customer.UniMicro_Id == 0)
            {
                var customerObj = CommonHelper.Clone(customer);
                postModel = await mapCustomerToUniMicroCustomer(new UniMicroCustomerModel(), customer);
                response = await MakeAPIRequest("POST", url, postModel);
            }
            else
            {
                url = url + $"/{customer.UniMicro_Id}";
                var existUniMicroCustomerStr = await MakeAPIRequest("GET", $"{url}?expand=Info,Info.Phones,Info.DefaultPhone,Info.Addresses,Info.Emails,Info.DefaultEmail,Info.ShippingAddress,Info.InvoiceAddress,Dimensions,Info.DefaultBankAccount,Info.Contacts.Info,Info.Contacts.Info.DefaultEmail,Info.Contacts.Info.DefaultPhone", null);
                postModel = JsonConvert.DeserializeObject<UniMicroCustomerModel>(existUniMicroCustomerStr);
                var objFromGet = JsonConvert.SerializeObject(postModel);
                // if customer not exists, reset the value
                if (postModel == null || postModel.ID == 0) return new UniMicroCustomerModel();

                postModel = await mapCustomerToUniMicroCustomer(postModel, customer);
                string refDataForRequestTest = JsonConvert.SerializeObject(postModel);
                response = await MakeAPIRequest("PUT", url, postModel);
            }

            try
            {
                var uniMicroCustomer = JsonConvert.DeserializeObject<UniMicroCustomerModel>(response);
                if (uniMicroCustomer != null && uniMicroCustomer.ID > 0)
                {
                    // save uni reference to contact table
                    var postContactsList = postModel != null && postModel.ID != 0 && postModel.Info != null && postModel.Info.Contacts != null ? postModel.Info.Contacts.FindAll(x => x.ID == 0) : new List<dynamic>();
                    var newContactsList = uniMicroCustomer != null && uniMicroCustomer.ID != 0 && uniMicroCustomer.Info != null && uniMicroCustomer.Info.Contacts != null ? uniMicroCustomer.Info.Contacts : new List<dynamic>();

                    if (postContactsList.Count > 0 && newContactsList.Count > 0)
                    {
                        var customerContacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customer.Id);
                        foreach (var contact in postContactsList)
                        {
                            var newUniContact = newContactsList.Find(x => x._createguid == contact._createguid);
                            if (newUniContact != null)
                            {
                                var contactObj = customerContacts.FirstOrDefault(x => x.Id == contact.Digitool_ID);
                                if (contactObj != null)
                                {
                                    contactObj.UniMicro_Id = newUniContact.ID;
                                    await _contactRepository.Update(contactObj);
                                }
                            }
                        }
                    }

                    // save Uni Reference for Address table
                    var postAddressList = postModel != null && postModel.ID != 0 && postModel.Info != null && postModel.Info.Addresses != null ? postModel.Info.Addresses.FindAll(x => x.ID == 0) : new List<dynamic>();
                    var newAddressList = uniMicroCustomer != null && uniMicroCustomer.ID != 0 && uniMicroCustomer.Info != null && uniMicroCustomer.Info.Addresses != null ? uniMicroCustomer.Info.Addresses : new List<dynamic>();

                    if (postAddressList.Count > 0 && newAddressList.Count > 0)
                    {
                        var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
                        foreach (var address in postAddressList)
                        {
                            var newUniAddress = newAddressList.Find(x => x._createguid == address._createguid);
                            if (newUniAddress != null)
                            {
                                var addressObj = customerAddresses.FirstOrDefault(x => x.Id == address.Digitool_ID);
                                if (addressObj != null)
                                {
                                    // addressObj.UniMicro_Id = newUniAddress.ID; // * to handle InvoiceAddress
                                    if (uniMicroCustomer.Info.InvoiceAddress != null && uniMicroCustomer.Info.InvoiceAddress._createguid == address._createguid && newUniAddress.ID == -1)
                                    {
                                        addressObj.UniMicro_Id = (int)uniMicroCustomer.Info.InvoiceAddressID;
                                    }
                                    else
                                    {
                                        addressObj.UniMicro_Id = newUniAddress.ID;
                                    }
                                    await _customerAddressRepository.Update(addressObj);
                                }
                            }
                        }
                    }

                }
                else
                {
                    throw new Exception(response);
                }
                return uniMicroCustomer;
            }
            catch (Exception ex)
            {
                throw new Exception("Something went wrong during UniMicro syncing! Error: " + ex.Message);
            }
        }

        private async Task<UniMicroCustomerModel> mapCustomerToUniMicroCustomer(UniMicroCustomerModel uniMicroCustomer, Customer customer)
        {
            if (uniMicroCustomer.ID == 0) // for create
            {
                uniMicroCustomer.OrgNumber = customer.OrganizationNumber;
                uniMicroCustomer.IsPrivate = customer.IsPrivateCustomer;
                uniMicroCustomer.ReminderEmailAddress = customer.Email;
                uniMicroCustomer.Info = new UniMicroCustomerInfoModel();
                uniMicroCustomer.Info.Name = customer.Name;
                uniMicroCustomer.WebUrl = customer.Website;


                if (!string.IsNullOrEmpty(customer.Address))
                {
                    uniMicroCustomer.Info.InvoiceAddress = new UniMicroAddressModel();
                    uniMicroCustomer.Info.InvoiceAddress.AddressLine1 = customer.Address;
                    uniMicroCustomer.Info.InvoiceAddress.PostalCode = customer.PostCode;
                    uniMicroCustomer.Info.InvoiceAddress.City = customer.City;
                }

                if (!string.IsNullOrEmpty(customer.Phone))
                {
                    uniMicroCustomer.Info.DefaultPhone = new UniMicroPhoneModel();
                    uniMicroCustomer.Info.DefaultPhone.Number = customer.Phone;
                    uniMicroCustomer.Info.DefaultPhone.Type = 150102; //  150102 - for mobli
                }

                if (!string.IsNullOrEmpty(customer.Email))
                {
                    uniMicroCustomer.Info.DefaultEmail = new UniMicroEmailModel();
                    uniMicroCustomer.Info.DefaultEmail.EmailAddress = customer.Email;
                }

            }
            else // for update
            {
                uniMicroCustomer.OrgNumber = customer.OrganizationNumber;
                uniMicroCustomer.IsPrivate = customer.IsPrivateCustomer;
                uniMicroCustomer.WebUrl = customer.Website;
                uniMicroCustomer.ReminderEmailAddress = customer.Email;
                uniMicroCustomer.Info.Name = customer.Name;

                if (!string.IsNullOrEmpty(customer.Phone))
                {
                    if (uniMicroCustomer.Info.DefaultPhone == null)
                    {
                        uniMicroCustomer.Info.DefaultPhone = new UniMicroPhoneModelWithGuid();
                        uniMicroCustomer.Info.DefaultPhone._categoryguid = Guid.NewGuid().ToString();
                    }
                    uniMicroCustomer.Info.DefaultPhone.Number = customer.Phone;
                }

                if (!string.IsNullOrEmpty(customer.Email))
                {
                    if (uniMicroCustomer.Info.DefaultEmail == null)
                    {
                        uniMicroCustomer.Info.DefaultEmail = new UniMicroEmailModelWithGuid();
                        uniMicroCustomer.Info.DefaultEmail._createguid = Guid.NewGuid().ToString();
                    }
                    uniMicroCustomer.Info.DefaultEmail.EmailAddress = customer.Email;
                }
            }


            var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (uniMicroCustomer.Info.Addresses == null) uniMicroCustomer.Info.Addresses = new List<dynamic>();

            uniMicroCustomer.Info.Addresses = uniMicroCustomer.Info.Addresses.FindAll(x => x.ID > 0);
            uniMicroCustomer.Info.Addresses.ForEach(x =>
            {
                x.Deleted = true;
            });

            foreach (var address in customerAddress)
            {
                var uniMicroAddressObj = uniMicroCustomer.Info.Addresses.Find(x => x.ID == address.UniMicro_Id);
                if (uniMicroAddressObj == null)
                {
                    uniMicroAddressObj = new UniMicroAddressWithGuid();
                    uniMicroAddressObj.Digitool_ID = address.Id;
                    uniMicroAddressObj.AddressLine1 = address.Address1;
                    uniMicroAddressObj.AddressLine2 = address.Address2;
                    uniMicroAddressObj._createguid = Guid.NewGuid().ToString();
                    uniMicroAddressObj.PostalCode = address.PostCode;
                    uniMicroAddressObj.Country = address.Country;
                    uniMicroAddressObj.City = address.City;
                    uniMicroAddressObj.Deleted = false;
                    uniMicroCustomer.Info.Addresses.Add(uniMicroAddressObj);
                    if (address != null && address.IsDefault == true)
                    {
                        uniMicroCustomer.Info.InvoiceAddress = uniMicroAddressObj;

                        // CommonHelper.Clone<UniMicroAddressWithGuid>(uniMicroAddressObj);
                        uniMicroCustomer.Info.InvoiceAddress = CommonHelper.Clone<UniMicroAddressWithGuid>(uniMicroAddressObj);
                        uniMicroCustomer.Info.InvoiceAddress._createguid = Guid.NewGuid().ToString();

                        uniMicroCustomer.Info.InvoiceAddress._createguid = Guid.NewGuid().ToString();
                        uniMicroCustomer.Info.InvoiceAddressID = 0;
                    }
                }
                else
                {
                    uniMicroAddressObj.Digitool_ID = address.Id;
                    uniMicroAddressObj.AddressLine1 = address.Address1;
                    uniMicroAddressObj.AddressLine2 = address.Address2;
                    uniMicroAddressObj.PostalCode = address.PostCode;
                    uniMicroAddressObj.Country = address.Country;
                    uniMicroAddressObj.City = address.City;
                    uniMicroAddressObj.Deleted = false;

                    if (address.IsDefault == true)
                    {
                        uniMicroCustomer.Info.InvoiceAddress = uniMicroAddressObj;
                        uniMicroCustomer.Info.InvoiceAddressID = address.UniMicro_Id;
                        uniMicroCustomer.Info.InvoiceAddress.ID = address.UniMicro_Id;
                    }
                }
            }


            var customerContacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (uniMicroCustomer.Info.Contacts == null) uniMicroCustomer.Info.Contacts = new List<dynamic>();

            uniMicroCustomer.Info.Contacts = uniMicroCustomer.Info.Contacts.FindAll(x => x.ID > 0);
            uniMicroCustomer.Info.Contacts.ForEach(x =>
            {
                x.Deleted = true;
            });
            foreach (var contact in customerContacts)
            {
                var uniMicroContactObj = uniMicroCustomer.Info.Contacts.Find(x => x.ID == contact.UniMicro_Id);
                if (uniMicroContactObj == null)
                {
                    uniMicroContactObj = new UniMicroContactModelWithGuid();
                    uniMicroContactObj.Digitool_ID = contact.Id;
                    uniMicroContactObj._createguid = Guid.NewGuid().ToString();
                    uniMicroContactObj.Info = new UniMicroContactInfoModelWithGuid();
                    uniMicroContactObj.Info.Name = $"{contact.FirstName} {contact.LastName}";
                    uniMicroContactObj.Info._createguid = Guid.NewGuid().ToString();
                    if (uniMicroContactObj.Info.DefaultPhone == null)
                    {
                        uniMicroContactObj.Info.DefaultPhone = new UniMicroPhoneModelWithGuid();
                        uniMicroContactObj.Info.DefaultPhone._createguid = Guid.NewGuid().ToString();
                    }
                    if (uniMicroContactObj.Info.DefaultEmail == null)
                    {
                        uniMicroContactObj.Info.DefaultEmail = new UniMicroEmailModelWithGuid();
                        uniMicroContactObj.Info.DefaultEmail._createguid = Guid.NewGuid().ToString();
                    }
                    if (!string.IsNullOrEmpty(contact.MobilePhone))
                    {
                        uniMicroContactObj.Info.DefaultPhone.Number = contact.MobilePhone;
                        uniMicroContactObj.Info.DefaultPhone.Type = 150102; //  150102 - for mobli
                    }
                    if (!string.IsNullOrEmpty(contact.Email))
                    {
                        uniMicroContactObj.Info.DefaultEmail.EmailAddress = contact.Email;
                    }
                    uniMicroContactObj.Deleted = false;
                    uniMicroCustomer.Info.Contacts.Add(uniMicroContactObj);
                }
                else
                {
                    uniMicroContactObj.Digitool_ID = contact.Id;
                    uniMicroContactObj.Info.Name = $"{contact.FirstName} {contact.LastName}";
                        /*if (uniMicroContactObj.Info.DefaultPhone == null)
                        {
                            
                            uniMicroContactObj.Info.DefaultPhone = new UniMicroPhoneModelWithGuid();
                            uniMicroContactObj.Info.DefaultPhone._createguid = Guid.NewGuid().ToString();
                        }*/
                        if (!string.IsNullOrEmpty(contact.MobilePhone))
                        {
                            uniMicroContactObj.Info.DefaultPhone.Number = contact.MobilePhone;
                            uniMicroContactObj.Info.DefaultPhone.Type = 150102; //  150102 - for moblie
                        }
                        /*if (uniMicroContactObj.Info.DefaultEmail == null)
                        {
                            uniMicroContactObj.Info.DefaultEmail = new UniMicroEmailModelWithGuid();
                            uniMicroContactObj.Info.DefaultEmail._createguid = Guid.NewGuid().ToString();
                        }*/
                    if (!string.IsNullOrEmpty(contact.Email))
                    {
                        uniMicroContactObj.Info.DefaultEmail.EmailAddress = contact.Email;
                    }
                    uniMicroContactObj.Deleted = false;
                }
            }

            return uniMicroCustomer;
        }

        public async Task DeleteCustomer(Customer customer)
        {
            if (customer.UniMicro_Id > 0)
            {
                string url = $"api/biz/customers/{customer.UniMicro_Id}";
                await MakeAPIRequest("DELETE", url, null);
            }
        }

        #endregion Customer

        #region Product

        public async Task<UniMicroProduct> SyncProduct(Product product)
        {

            try
            {
                string url = "api/biz/products";
                string response = string.Empty;
                if (product.UniMicro_Id == 0)
                {
                    var uniMicroCustomer = await mapProductToUniMicroProduct(new UniMicroProduct(), product);
                    response = await MakeAPIRequest("POST", url, uniMicroCustomer);
                }
                else
                {
                    url = url + $"/{product.UniMicro_Id}";
                    var existUniMicroProductStr = await MakeAPIRequest("GET", url, null);
                    var existUniMicroProduct = JsonConvert.DeserializeObject<UniMicroProduct>(existUniMicroProductStr);
                    var uniMicroProduct = await mapProductToUniMicroProduct(existUniMicroProduct, product);
                    response = await MakeAPIRequest("PUT", url, uniMicroProduct);
                }


                var productObj = JsonConvert.DeserializeObject<UniMicroProduct>(response);
                if (productObj._validationResults != null && productObj._validationResults.Count > 0)
                {
                    var results = productObj._validationResults.Values.First();
                    var validationResults = JsonConvert.DeserializeObject<List<UniValidationResults>>(JsonConvert.SerializeObject(results));
                    if (validationResults != null)
                    {
                        string validationMessage = string.Empty;
                        foreach (var validationResult in validationResults)
                        {
                            validationMessage += validationResult.Message;
                        }
                        throw new Exception(validationMessage);
                    }
                }
                return productObj;
            }
            catch (Exception ex)
            {
                throw new Exception($"Something went wrong during UniMicro syncing! {ex.Message.ToString()}");
            }
        }

        private async Task<UniMicroProduct> mapProductToUniMicroProduct(UniMicroProduct uniMicroProduct, Product product)
        {
            uniMicroProduct.Name = product.Name;
            uniMicroProduct.PartName = product.Number;
            uniMicroProduct.Description = product.Description;
            uniMicroProduct.CostPrice = (double)(product.CostPrice ?? 0);
            uniMicroProduct.PriceExVat = (double)(product.SalesPrice ?? 0);
            uniMicroProduct.PriceIncVat = (double)(product.SalesPriceIncVat ?? 0);
            uniMicroProduct.ExternalProductNumber = product.Number;
            uniMicroProduct.Type = "1"; // Default ID for now (1 -> LargerProdukt) in softrig producttype
            if (uniMicroProduct.ID == 0) uniMicroProduct.Dimensions = new UniMicroDimensions();

            if (product.UnitId != null)
            {
                if (product.UnitId != null)
                {
                    var unitObj = await _productUnitsRepository.GetById(product.UnitId ?? 0);
                    if (unitObj != null)
                    {
                        uniMicroProduct.Unit = unitObj.Name;
                    }
                }
            }
            switch (product.VATId)
            {
                case 0:
                    uniMicroProduct.VatTypeID = 15;
                    break;
                case 12:
                    uniMicroProduct.VatTypeID = 14;
                    break;
                case 15:
                    uniMicroProduct.VatTypeID = 12;
                    break;
                case 25:
                    uniMicroProduct.VatTypeID = 11;
                    break;
                default:
                    uniMicroProduct.VatTypeID = 11;
                    break;
            }

            return uniMicroProduct;
        }

        public async Task DeleteProduct(Product product)
        {
            if (product.UniMicro_Id > 0)
            {
                string url = $"api/biz/products/{product.UniMicro_Id}";
                await MakeAPIRequest("DELETE", url, null);
            }
        }


        #endregion Product


        #region Project

        public async Task<UniMicroProject> SyncProject(Project project)
        {
            string url = "api/biz/projects";
            string response = string.Empty;
            if (project.UniMicro_Id == 0)
            {
                var uniMicroCustomer = await mapProjectToUniMicroProject(new UniMicroProject(), project);
                response = await MakeAPIRequest("POST", url, uniMicroCustomer);
            }
            else
            {
                url = url + $"/{project.UniMicro_Id}";
                var existUniMicroProductStr = await MakeAPIRequest("GET", url, null);
                var existUniMicroProduct = JsonConvert.DeserializeObject<UniMicroProject>(existUniMicroProductStr);
                var uniMicroProduct = await mapProjectToUniMicroProject(existUniMicroProduct, project);
                response = await MakeAPIRequest("PUT", url, uniMicroProduct);
            }

            try
            {
                return JsonConvert.DeserializeObject<UniMicroProject>(response);
            }
            catch
            {
                throw new Exception("Something went wrong during UniMicro syncing!");
            }
        }

        private async Task<UniMicroProject> mapProjectToUniMicroProject(UniMicroProject uniMicroProject, Project project)
        {
            uniMicroProject.Name = project.Name;
            uniMicroProject.ProjectNumber = project.Number.ToString();
            uniMicroProject.Description = project.Description;
            DateTime startDate = Convert.ToDateTime(project.StartDate);
            uniMicroProject.StartDate = startDate.ToString("yyyy-MM-dd");
            var endDate = Convert.ToDateTime(project.EndDate);
            uniMicroProject.EndDate = endDate.ToString("yyyy-MM-dd");

            var projectLead = await _userRepository.GetSingle(x => x.Id == project.ProjectLead_Id);
            if (projectLead != null) uniMicroProject.ProjectLeadName = projectLead.Name;

            var projectCustomer = await _customerRepository.GetSingle(x => x.Id == project.Customer_Id);
            if (projectCustomer != null && projectCustomer.UniMicro_Id > 0)
            {
                uniMicroProject.ProjectCustomerID = projectCustomer.UniMicro_Id;
            }
            uniMicroProject.Description = project.Description;

            return uniMicroProject;
        }

        public async Task DeleteProject(Project project)
        {
            if (project.UniMicro_Id > 0)
            {
                string url = $"api/biz/projects/{project.UniMicro_Id}";
                await MakeAPIRequest("DELETE", url, null);
            }
        }

        #endregion Project


        #region Invoice

        public async Task<UniMicroInvoiceResponse> SyncInvoice(Invoice invoice)
        {
            if(invoice.Type == Constants.INVOICE_TYPE_INVOICE)
            {
                UniMicroInvoice uniMicroInvoice = new UniMicroInvoice();
                if (invoice.Invoice_Date != null)
                {
                    uniMicroInvoice.InvoiceDate = invoice.Invoice_Date.Value.ToString("yyyy-MM-dd");
                }
                if (invoice.Due_Date != null)
                {
                    uniMicroInvoice.PaymentDueDate = invoice.Due_Date.Value.ToString("yyyy-MM-dd");
                }
                var customerObj = await _customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
                if (customerObj != null && customerObj.UniMicro_Id > 0)
                {
                    uniMicroInvoice.CustomerID = customerObj.UniMicro_Id;
                    uniMicroInvoice.CustomerName = customerObj.Name;
                }
                uniMicroInvoice.OurReference = invoice.OurReferenceName ?? String.Empty;
                uniMicroInvoice.YourReference = invoice.Your_Reference;
                uniMicroInvoice.Comment = invoice.Comments;
                uniMicroInvoice.PaymentInfoTypeID = 5;//need to verify
                uniMicroInvoice.DistributionPlanID = 5;//need to verify
                uniMicroInvoice.Items = new List<UniMicroInvoiceItem>();

                var invoiceItems = await _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id == invoice.Id);
                var allProducts = await _productsRepository.GetAll();
                var allUnits = await _productUnitsRepository.GetAll();
                int sortOrder = 1;
                foreach (var invoiceItem in invoiceItems)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
                    var uniMicroOrderItem = new UniMicroInvoiceItem();
                    uniMicroOrderItem.ItemText = invoiceItem.Description;
                    uniMicroOrderItem.Unit = "EA"; // for test
                    if (productObj != null)
                    {
                        uniMicroOrderItem.ProductID = productObj.UniMicro_Id;
                        uniMicroOrderItem.ItemText = productObj.Name;
                    }
                    if (invoiceItem.Unit_Id != null)
                    {
                        var unitObj = allUnits.FirstOrDefault(x => x.Id == invoiceItem.Unit_Id);
                        if (unitObj != null)
                        {
                            uniMicroOrderItem.Unit = unitObj.Name;
                        }
                    }

                    uniMicroOrderItem.NumberOfItems = (double)(invoiceItem.Qty ?? 0);

                    uniMicroOrderItem.PriceExVat = invoiceItem.Base_Price ?? 0;
                    uniMicroOrderItem.PriceExVatCurrency = uniMicroOrderItem.PriceExVat;

                    uniMicroOrderItem.VatPercent = invoiceItem.Vat ?? 0;

                    switch (uniMicroOrderItem.VatPercent)
                    {
                        case 0:
                            uniMicroOrderItem.VatTypeID = 15;
                            break;
                        case 12:
                            uniMicroOrderItem.VatTypeID = 14;
                            break;
                        case 15:
                            uniMicroOrderItem.VatTypeID = 12;
                            break;
                        case 25:
                            uniMicroOrderItem.VatTypeID = 11;
                            break;
                        default:
                            uniMicroOrderItem.VatTypeID = 11;
                            break;
                    }

                    if (uniMicroOrderItem.VatPercent != 0)
                    {
                        uniMicroOrderItem.PriceIncVat = uniMicroOrderItem.PriceExVat + Math.Round(((invoiceItem.Base_Price ?? 0) * (decimal)uniMicroOrderItem.VatPercent / 100), 2);
                    }
                    else
                    {
                        uniMicroOrderItem.PriceIncVat = (invoiceItem.Base_Price ?? 0);
                    }

                    uniMicroOrderItem.DiscountPercent = invoiceItem.Discount ?? 0;

                    // overall calculation with qty

                    uniMicroOrderItem.Discount = uniMicroOrderItem.DiscountPercent == 0 ? 0 : (uniMicroOrderItem.PriceExVat / uniMicroOrderItem.DiscountPercent) * (decimal)uniMicroOrderItem.NumberOfItems;
                    uniMicroOrderItem.DiscountCurrency = uniMicroOrderItem.Discount;

                    uniMicroOrderItem.SumTotalExVat = invoiceItem.Sum_Ex_Vat ?? 0;
                    uniMicroOrderItem.SumTotalExVatCurrency = uniMicroOrderItem.SumTotalExVat;


                    uniMicroOrderItem.SumTotalIncVat = invoiceItem.Price ?? 0;
                    uniMicroOrderItem.SumTotalIncVatCurrency = uniMicroOrderItem.SumTotalIncVat;

                    uniMicroOrderItem.SumVat = uniMicroOrderItem.SumTotalIncVat - uniMicroOrderItem.SumTotalExVat; // sum vat = (vat % / 100) * (sale price)
                    uniMicroOrderItem.SumVatCurrency = uniMicroOrderItem.SumVat;


                    uniMicroOrderItem._isDirty = true;
                    uniMicroOrderItem.AccountID = 283;
                    uniMicroOrderItem._createguid = Guid.NewGuid().ToString();
                    uniMicroOrderItem.SortIndex = sortOrder;
                    sortOrder++;
                    uniMicroInvoice.Items.Add(uniMicroOrderItem);
                }

                string url = $"api/biz/invoices";
                string response = await MakeAPIRequest("POST", url, uniMicroInvoice);
                var invoiceResponse = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(response);
                return invoiceResponse;
            }
            else if(invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE)
            {

            }
        }

        //public async Task SyncInvoice(Invoice invoice)
        //{
        //    var uniOrder = new UniMicroCustomerOrder();
        //    uniOrder.StatusCode = 10001;
        //    uniOrder.ReadyToInvoice = false;
        //    uniOrder.CurrencyExchangeRate = 1;
        //    uniOrder.OrderDate = invoice.Invoice_Date != null ? invoice.Invoice_Date.Value.ToString(_uniMicroDateFormat) : DateTime.Today.ToString(_uniMicroDateFormat);
        //    uniOrder.YourReference = invoice.Your_Reference;
        //    if (invoice.Customer_Id != null && invoice.Customer_Id > 0)
        //    {
        //        var customerObj = await _customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
        //        if (customerObj != null && customerObj.UniMicro_Id > 0)
        //        {
        //            uniOrder.CustomerID = customerObj.UniMicro_Id;
        //            uniOrder.EmailAddress = customerObj.Invoice_Email;
        //        }
        //    }
        //    if (invoice.Our_Reference != null && invoice.Our_Reference > 0)
        //    {
        //        var ourReferenceObj = await _userRepository.GetSingle(x => x.Id == invoice.Our_Reference);
        //        if (ourReferenceObj != null)
        //        {
        //            uniOrder.OurReference = ourReferenceObj.Name;
        //        }
        //    }
        //    uniOrder.Items = new List<UniMicroCustomerOrderItem>();

        //    var invoiceItems = await _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id == invoice.Id);
        //    var allProducts = await _productsRepository.GetAll();
        //    var allUnits = await _productUnitsRepository.GetAll();

        //    foreach (var invoiceItem in invoiceItems)
        //    {
        //        var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
        //        var uniMicroOrderItem = new UniMicroCustomerOrderItem();
        //        uniMicroOrderItem.CurrencyCodeID = 1; // need to check
        //        uniMicroOrderItem.CurrencyExchangeRate = 1;
        //        uniMicroOrderItem.ItemText = invoiceItem.Description;
        //        uniMicroOrderItem.Unit = "EA"; // for test
        //        if (productObj != null)
        //        {
        //            uniMicroOrderItem.ProductID = productObj.UniMicro_Id;
        //            uniMicroOrderItem.ItemText = productObj.Name;
        //        }
        //        if(invoiceItem.Unit_Id != null)
        //        {
        //            var unitObj = allUnits.FirstOrDefault(x => x.Id == invoiceItem.Unit_Id);
        //            if (unitObj != null)
        //            {
        //                uniMicroOrderItem.Unit = unitObj.Name;
        //            }
        //        }

        //        uniMicroOrderItem.NumberOfItems = (double)(invoiceItem.Qty ?? 0);

        //        uniMicroOrderItem.PriceExVat = invoiceItem.Base_Price ?? 0;
        //        uniMicroOrderItem.PriceExVatCurrency = uniMicroOrderItem.PriceExVat;

        //        uniMicroOrderItem.VatPercent = invoiceItem.Vat ?? 0;

        //        switch (uniMicroOrderItem.VatPercent)
        //        {
        //            case 0:
        //                uniMicroOrderItem.VatTypeID = 15;
        //                break;
        //            case 12:
        //                uniMicroOrderItem.VatTypeID = 14;
        //                break;
        //            case 15:
        //                uniMicroOrderItem.VatTypeID = 12;
        //                break;
        //            case 25:
        //                uniMicroOrderItem.VatTypeID = 11;
        //                break;
        //            default:
        //                uniMicroOrderItem.VatTypeID = 11;
        //                break;
        //        }

        //        if (uniMicroOrderItem.VatPercent != null && uniMicroOrderItem.VatPercent != 0)
        //        {
        //            uniMicroOrderItem.PriceIncVat = uniMicroOrderItem.PriceExVat + Math.Round(((invoiceItem.Base_Price ?? 0) * (decimal)uniMicroOrderItem.VatPercent / 100), 2);
        //        }
        //        else
        //        {
        //            uniMicroOrderItem.PriceIncVat = (invoiceItem.Base_Price ?? 0);
        //        }

        //        uniMicroOrderItem.DiscountPercent = invoiceItem.Discount ?? 0;

        //        // overall calculation with qty

        //        uniMicroOrderItem.Discount = uniMicroOrderItem.DiscountPercent == 0 ? 0 : (uniMicroOrderItem.PriceExVat / uniMicroOrderItem.DiscountPercent) * (decimal)uniMicroOrderItem.NumberOfItems;
        //        uniMicroOrderItem.DiscountCurrency = uniMicroOrderItem.Discount;

        //        uniMicroOrderItem.SumTotalExVat = invoiceItem.Sum_Ex_Vat ?? 0;
        //        uniMicroOrderItem.SumTotalExVatCurrency = uniMicroOrderItem.SumTotalExVat;


        //        uniMicroOrderItem.SumTotalIncVat = invoiceItem.Price ?? 0;
        //        uniMicroOrderItem.SumTotalIncVatCurrency = uniMicroOrderItem.SumTotalIncVat;

        //        uniMicroOrderItem.SumVat = uniMicroOrderItem.SumTotalIncVat - uniMicroOrderItem.SumTotalExVat; // sum vat = (vat % / 100) * (sale price)
        //        uniMicroOrderItem.SumVatCurrency = uniMicroOrderItem.SumVat;


        //        uniMicroOrderItem.ContributionMargin = uniMicroOrderItem.SumTotalExVat; // set the sum excluding value
        //        uniMicroOrderItem.ContributionPercent = 100; // for test

        //        uniMicroOrderItem.PriceSetByUser = true;

        //        uniOrder.Items.Add(uniMicroOrderItem);
        //    }


        //    /*var uniInvoice = new UniMicroCustomerInvoice();
        //    // Date should be "yyyy-MM-dd" this format otherwise, tax will saved as zero. don't know the reason
        //    uniInvoice.InvoiceDate = invoice.Invoice_Date != null ? invoice.Invoice_Date.Value.ToString(_uniMicroDateFormat) : DateTime.Today.ToString(_uniMicroDateFormat);
        //    uniInvoice.PaymentDueDate = invoice.Due_Date != null ? invoice.Due_Date.Value.ToString(_uniMicroDateFormat) : (invoice.Payment_Term != null && invoice.Payment_Term > 0 ? DateTime.Today.AddDays((int)invoice.Payment_Term).ToString(_uniMicroDateFormat) : DateTime.Today.ToString(_uniMicroDateFormat));
        //    uniInvoice.InvoiceNumber = invoice.Number.ToString();
        //    uniInvoice.YourReference = invoice.Your_Reference;
        //    uniInvoice.Comment = invoice.Comments;

        //    if (invoice.Our_Reference != null && invoice.Our_Reference > 0)
        //    {
        //        var ourReferenceObj = await _userRepository.GetSingle(x => x.Id == invoice.Our_Reference);
        //        if (ourReferenceObj != null)
        //        {
        //            uniInvoice.OurReference = ourReferenceObj.Name;
        //        }
        //    }

        //    if (invoice.Customer_Id != null && invoice.Customer_Id > 0)
        //    {
        //        var customerObj = await _customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
        //        if (customerObj != null && customerObj.UniMicro_Id > 0)
        //        {
        //            uniInvoice.CustomerID = customerObj.UniMicro_Id;
        //        }
        //    }

        //    uniInvoice.Items = new List<UniMicroCustomerInvoiceItem>();
        //    uniInvoice.StatusCode = 10001; // for test w/o this value, it gives error
        //    uniInvoice.CurrencyExchangeRate = 1; // for test w/o this value, it gives error

        //    foreach (var invoiceItem in invoiceItems)
        //    {
        //        var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
        //        var uniMicroProductObj = new UniMicroCustomerInvoiceItem();
        //        uniMicroProductObj.ItemText = invoiceItem.Description;
        //        uniMicroProductObj.Unit = "EA"; // for test
        //        if (productObj != null)
        //        {
        //            uniMicroProductObj.ProductID = productObj.UniMicro_Id;
        //            uniMicroProductObj.ItemText = productObj.Name;
        //            var unitObj = allUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
        //            if (unitObj != null)
        //            {
        //                uniMicroProductObj.Unit = unitObj.Name;
        //            }
        //        }
        //        uniMicroProductObj.NumberOfItems = (double)(invoiceItem.Qty ?? 0);

        //        uniMicroProductObj.PriceExVat = (double)(invoiceItem.Base_Price ?? 0);
        //        var overViewObj = overViewItems.FirstOrDefault(x => x.Invoice_Item_Id == invoiceItem.Id);

        //        // need to check, is that calculated before or after discount calculation
        //        if (overViewObj != null)
        //        {
        //            if (overViewObj.Earning_Percentage != null && overViewObj.Earning_Percentage > 0)
        //            {
        //                uniMicroProductObj.PriceExVat = uniMicroProductObj.PriceExVat + ((uniMicroProductObj.PriceExVat * (double)(overViewObj.Earning_Percentage ?? 0)) / 100);
        //            }
        //        }

        //        uniMicroProductObj.PriceExVatCurrency = uniMicroProductObj.PriceExVat;

        //        uniMicroProductObj.VatPercent = (double)(invoiceItem.Vat ?? 0);

        //        switch (uniMicroProductObj.VatPercent)
        //        {
        //            case 0:
        //                uniMicroProductObj.VatTypeID = 15;
        //                break;
        //            case 12:
        //                uniMicroProductObj.VatTypeID = 14;
        //                break;
        //            case 15:
        //                uniMicroProductObj.VatTypeID = 12;
        //                break;
        //            case 25:
        //                uniMicroProductObj.VatTypeID = 11;
        //                break;
        //        }

        //        uniMicroProductObj.PriceIncVat = ((uniMicroProductObj.VatPercent / 100) * uniMicroProductObj.PriceExVatCurrency) + uniMicroProductObj.PriceExVatCurrency;
        //        uniMicroProductObj.PriceIncVatCurrency = uniMicroProductObj.PriceIncVat;

        //        uniMicroProductObj.DiscountPercent = (double)(invoiceItem.Discount ?? 0);

        //        // overall calculation with qty

        //        uniMicroProductObj.Discount = uniMicroProductObj.DiscountPercent == 0 ? 0 : (uniMicroProductObj.PriceExVat / uniMicroProductObj.DiscountPercent) * uniMicroProductObj.NumberOfItems;
        //        uniMicroProductObj.DiscountCurrency = uniMicroProductObj.Discount;

        //        uniMicroProductObj.SumTotalExVat = (uniMicroProductObj.NumberOfItems * uniMicroProductObj.PriceExVat) - uniMicroProductObj.Discount;
        //        uniMicroProductObj.SumTotalExVatCurrency = uniMicroProductObj.SumTotalExVat;

        //        uniMicroProductObj.SumVat = (uniMicroProductObj.VatPercent / 100) * uniMicroProductObj.SumTotalExVat; // sum vat = (vat % / 100) * (sale price)
        //        uniMicroProductObj.SumVatCurrency = uniMicroProductObj.SumVat;

        //        uniMicroProductObj.SumTotalIncVat = uniMicroProductObj.SumTotalExVat + uniMicroProductObj.SumVat;
        //        uniMicroProductObj.SumTotalIncVatCurrency = uniMicroProductObj.SumTotalIncVat;

        //        uniMicroProductObj.ContributionMargin = uniMicroProductObj.SumTotalExVat; // set the sum excluding value
        //        uniMicroProductObj.ContributionPercent = 100; // for test

        //        uniMicroProductObj.PriceSetByUser = true;
        //        uniMicroProductObj.ItemSourceID = null;

        //        uniInvoice.Items.Add(uniMicroProductObj);
        //    }
        //    string url = $"api/biz/invoices";
        //    string obj = JsonConvert.SerializeObject(uniInvoice);
        //    string response = await MakeAPIRequest("POST", url, uniInvoice); */
        //    string url = $"api/biz/orders";
        //    string obj = JsonConvert.SerializeObject(uniOrder);
        //    string response = await MakeAPIRequest("POST", url, uniOrder);

        //    var uniOrderObj = JsonConvert.DeserializeObject<UniMicroCustomerOrder>(response);
        //    if (uniOrderObj != null && uniOrderObj.ID > 0)
        //    {
        //        string registeredUniOrderObj = await MakeAPIRequest("POST", $"{url}/{uniOrderObj.ID}?action=register", uniOrderObj);
        //        string getRequiredUniOrder = await MakeAPIRequest("GET", $"{url}/{uniOrderObj.ID}??hateoas=true&expand=DefaultDimensions,DefaultDimensions.Project,DefaultDimensions.Department,DefaultDimensions.Dimension5,DefaultDimensions.Dimension6,DefaultDimensions.Dimension7,DefaultDimensions.Dimension8,DefaultDimensions.Dimension9,DefaultDimensions.Dimension10,DeliveryTerms,PaymentTerms,Sellers,Sellers.Seller,DefaultSeller.Seller", null);
        //        var getRequiredUniOrderObj = JsonConvert.DeserializeObject<dynamic>(getRequiredUniOrder);
        //        string filteredOrderObj = await MakeAPIRequest("GET", $"api/biz/orderitems?filter=CustomerOrderID eq {uniOrderObj.ID}&hateoas=false&expand=Product.VatType,VatType,Account,Dimensions.Info,Dimensions.Project.ProjectTasks,ItemSource.Details", null);
        //        getRequiredUniOrderObj.Items = JsonConvert.DeserializeObject<dynamic>(filteredOrderObj);
        //        getRequiredUniOrderObj.DefaultDimensionsID = 1;
        //        string uniInvoiceObj = await MakeAPIRequest("PUT", $"{url}/{uniOrderObj.ID}?action=transfer-to-invoice", getRequiredUniOrderObj);
        //        try
        //        {
        //            var invoiceObj = JsonConvert.DeserializeObject<UniMicroCustomerInvoice>(uniInvoiceObj);
        //            if (invoiceObj != null && invoiceObj.ID > 0)
        //            {
        //                //update the status of the invoice
        //                string invoiceUrl = "api/biz/invoices/";
        //                invoiceUrl = invoiceUrl + $"{invoiceObj.ID}?action=invoice";
        //                string invoicedResponse = await MakeAPIRequest("POST", invoiceUrl, string.Empty);

        //                invoice.UniMicro_Id = invoiceObj.ID;
        //                invoice = await _invoicesRepository.Update(invoice);
        //            }
        //        }
        //        catch
        //        {

        //        }
        //    }
        //    else
        //    {
        //        throw new Exception(response);
        //    }
        //}

        #endregion Invoice

        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var _uniMicroConfiguration = await getUniMicroConfiguration();
                if (string.IsNullOrEmpty(_uniMicroConfiguration.AccessToken)) throw new Exception("Accesstoken missing in uni configuration");
                var accessTokenResult = await GetAccessTokenFromRefreshToken(_uniMicroConfiguration);
                string accessToken = accessTokenResult.AccessToken;
                var jwtSecurityToken = new JwtSecurityToken(accessToken);
                jwtSecurityToken.Payload.TryGetValue("AppFramework", out var baseUrl);
                jwtSecurityToken.Payload.TryGetValue("companyKey", out var companyKey);

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");
                httpClient.DefaultRequestHeaders.Add("companykey", $"{companyKey}");

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(baseUrl + url);

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    
    }
}

