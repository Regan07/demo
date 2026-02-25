using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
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
        private readonly IUnimicroTokenServices _unimicroTokenServices;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<ProductUnit> _productUnitsRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<HourCostMatrix> _hourCostMatrixRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<HourIntegrationReference> _hourIntegrationReferenceRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _logger;
        private readonly string _uniMicroDateFormat = "yyyy-MM-dd";

        public UniMicroServices(
            IConfiguration configuration,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration,
            IUnimicroTokenServices unimicroTokenServices,
            IDBRepository<UniMicroConfiguration> uniMicroConfigRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<User> userRepository,
            IDBRepository<ProductUnit> productUnitsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<HourCostMatrix> hourCostMatrixRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<HourIntegrationReference> hourIntegrationReferenceRepository,
            IDBRepository<SalesAccount> salesAccountRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<Currency> currencyRepository,
            IAuthServices authServices,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _unimicroTokenServices = unimicroTokenServices;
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
            _projectRepository = projectRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _productsRepository = productsRepository;
            _workTypesRepository = workTypesRepository;
            _hourCostMatrixRepository = hourCostMatrixRepository;
            _hoursRepository = hoursRepository;
            _currencyListRepository = currencyListRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _hourIntegrationReferenceRepository = hourIntegrationReferenceRepository;
            _salesAccountRepository = salesAccountRepository;
            _serviceContractRepository = serviceContractRepository;
            _departmentRepository = departmentRepository;
            _currencyRepository = currencyRepository;
            _authServices = authServices;
            _logger = logger;
        }

        private async Task<UniMicroConfiguration> getUniMicroConfiguration()
        {
            var _uniMicroConfiguration = await _uniMicroConfigRepository.GetSingle(x => x.Id != 0);

            if (_uniMicroConfiguration == null)
            {
                throw new Exception("UniMicro configuration is missing");
            }

            var uniMicroConfigurationObj = await _unimicroTokenServices.RenewRefreshToken(_uniMicroConfiguration);

            uniMicroConfigurationObj = await _uniMicroConfigRepository.Update(uniMicroConfigurationObj);

            if (string.IsNullOrEmpty(uniMicroConfigurationObj.RefreshToken))
            {
                throw new Exception("UniMicro: Authentication failed (Refresh token is missing).");
            }

            return uniMicroConfigurationObj;
        }


        public async Task<UniMicroActiveUserModel> GetActiveUser()
        {
            var response = await MakeAPIRequest("GET", "api/biz/users?action=current-session", null);
            return JsonConvert.DeserializeObject<UniMicroActiveUserModel>(response);
        }

        #region Customer

        public async Task<UniMicroCustomerSupplierSyncResponse> SyncCustomerOrSupplier(Customer customer)
        {
            if(customer.IsSupplier != null && customer.IsSupplier == true)
            {
                var uniMicroSupplier = await SyncSupplier(customer);
                return new UniMicroCustomerSupplierSyncResponse
                {
                    ID = uniMicroSupplier.ID,
                    CustomerNumber = uniMicroSupplier.SupplierNumber
                };
            }
            else
            {
                var uniMicroCustomer = await SyncCustomer(customer);
                return new UniMicroCustomerSupplierSyncResponse
                {
                    ID = uniMicroCustomer.ID,
                    CustomerNumber = uniMicroCustomer.CustomerNumber
                };
            }
        }

        private async Task<UniMicroCustomerModel> SyncCustomer(Customer customer)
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

                //check if customer number match -  if not throw error
                if(postModel.CustomerNumber != customer.Custom_Number)
                {
                    throw new Exception($"UniMicro Customer Number mismatch for Customer ID: {customer.Id}. UniMicro Customer Number: {postModel.CustomerNumber}, Digitool Customer Number: {customer.Custom_Number}");
                }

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
                throw new Exception("Something went wrong during UniMicro syncing! Error: " + ex.Message + $"\n Uni response: {response}");
            }
        }

        public async Task<UniMicroSupplierModel> SyncSupplier(Customer customer)
        {
            string url = "api/biz/suppliers";
            string response = string.Empty;
            var postModel = new UniMicroSupplierModel();
            if (customer.UniMicro_Id == 0)
            {
                var customerObj = CommonHelper.Clone(customer);
                postModel = await mapSupplierToUniMicroSupplier(new UniMicroSupplierModel(), customer);
                response = await MakeAPIRequest("POST", url, postModel);
            }
            else
            {
                url = url + $"/{customer.UniMicro_Id}";
                var existUniMicroCustomerStr = await MakeAPIRequest("GET", $"{url}?expand=Info,Info.Phones,Info.DefaultPhone,Info.Addresses,Info.Emails,Info.DefaultEmail,Info.ShippingAddress,Info.InvoiceAddress,Dimensions,Info.DefaultBankAccount,Info.Contacts.Info,Info.Contacts.Info.DefaultEmail,Info.Contacts.Info.DefaultPhone", null);
                postModel = JsonConvert.DeserializeObject<UniMicroSupplierModel>(existUniMicroCustomerStr);
                var objFromGet = JsonConvert.SerializeObject(postModel);
                // if customer not exists, reset the value
                if (postModel == null || postModel.ID == 0) return new UniMicroSupplierModel();

                //check if customer number match -  if not throw error
                if(postModel.SupplierNumber != customer.Custom_Number)
                {
                    throw new Exception($"UniMicro Supplier Number mismatch for Customer ID: {customer.Id}. UniMicro Supplier Number: {postModel.SupplierNumber}, Digitool Customer Number: {customer.Custom_Number}");
                }

                postModel = await mapSupplierToUniMicroSupplier(postModel, customer);
                string refDataForRequestTest = JsonConvert.SerializeObject(postModel);
                response = await MakeAPIRequest("PUT", url, postModel);
            }

            try
            {
                var uniMicroSupplier = JsonConvert.DeserializeObject<UniMicroSupplierModel>(response);
                if (uniMicroSupplier != null && uniMicroSupplier.ID > 0)
                {
                    // save uni reference to contact table
                    var postContactsList = postModel != null && postModel.ID != 0 && postModel.Info != null && postModel.Info.Contacts != null ? postModel.Info.Contacts.FindAll(x => x.ID == 0) : new List<dynamic>();
                    var newContactsList = uniMicroSupplier != null && uniMicroSupplier.ID != 0 && uniMicroSupplier.Info != null && uniMicroSupplier.Info.Contacts != null ? uniMicroSupplier.Info.Contacts : new List<dynamic>();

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
                    var newAddressList = uniMicroSupplier != null && uniMicroSupplier.ID != 0 && uniMicroSupplier.Info != null && uniMicroSupplier.Info.Addresses != null ? uniMicroSupplier.Info.Addresses : new List<dynamic>();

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
                                    if (uniMicroSupplier.Info.InvoiceAddress != null && uniMicroSupplier.Info.InvoiceAddress._createguid == address._createguid && newUniAddress.ID == -1)
                                    {
                                        addressObj.UniMicro_Id = (int)uniMicroSupplier.Info.InvoiceAddressID;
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
                return uniMicroSupplier;
            }
            catch (Exception ex)
            {
                throw new Exception("Something went wrong during UniMicro syncing! Error: " + ex.Message + $"\n Uni response: {response}");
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

                //set payment term
                if(customer.PaymentTerm != null && customer.PaymentTerm != 0)
                {
                    var uniPaymentTerm = await GetPaymentTerm((int)customer.PaymentTerm);
                    if (uniPaymentTerm != null)
                    {
                        uniMicroCustomer.PaymentTermsID = uniPaymentTerm.ID;
                    }
                }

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

                //set payment term
                if(customer.PaymentTerm != null && customer.PaymentTerm != 0)
                {
                    var uniPaymentTerm = await GetPaymentTerm((int)customer.PaymentTerm);
                    if (uniPaymentTerm != null)
                    {
                        uniMicroCustomer.PaymentTermsID = uniPaymentTerm.ID;
                    }
                }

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

        private async Task<UniMicroSupplierModel> mapSupplierToUniMicroSupplier(UniMicroSupplierModel uniMicroSupplier, Customer customer)
        {
            if (uniMicroSupplier.ID == 0) // for create
            {
                uniMicroSupplier.OrgNumber = customer.OrganizationNumber;
                uniMicroSupplier.Info = new UniMicroCustomerInfoModel();
                uniMicroSupplier.Info.Name = customer.Name;
                uniMicroSupplier.WebUrl = customer.Website;


                if (!string.IsNullOrEmpty(customer.Address))
                {
                    uniMicroSupplier.Info.InvoiceAddress = new UniMicroAddressModel();
                    uniMicroSupplier.Info.InvoiceAddress.AddressLine1 = customer.Address;
                    uniMicroSupplier.Info.InvoiceAddress.PostalCode = customer.PostCode;
                    uniMicroSupplier.Info.InvoiceAddress.City = customer.City;
                }

                if (!string.IsNullOrEmpty(customer.Phone))
                {
                    uniMicroSupplier.Info.DefaultPhone = new UniMicroPhoneModel();
                    uniMicroSupplier.Info.DefaultPhone.Number = customer.Phone;
                    uniMicroSupplier.Info.DefaultPhone.Type = 150102; //  150102 - for mobli
                }

                if (!string.IsNullOrEmpty(customer.Email))
                {
                    uniMicroSupplier.Info.DefaultEmail = new UniMicroEmailModel();
                    uniMicroSupplier.Info.DefaultEmail.EmailAddress = customer.Email;
                }

            }
            else // for update
            {
                uniMicroSupplier.OrgNumber = customer.OrganizationNumber;
                uniMicroSupplier.WebUrl = customer.Website;
                uniMicroSupplier.Info.Name = customer.Name;
                if (!string.IsNullOrEmpty(customer.Phone))
                {
                    if (uniMicroSupplier.Info.DefaultPhone == null)
                    {
                        uniMicroSupplier.Info.DefaultPhone = new UniMicroPhoneModelWithGuid();
                        uniMicroSupplier.Info.DefaultPhone._categoryguid = Guid.NewGuid().ToString();
                    }
                    uniMicroSupplier.Info.DefaultPhone.Number = customer.Phone;
                }

                if (!string.IsNullOrEmpty(customer.Email))
                {
                    if (uniMicroSupplier.Info.DefaultEmail == null)
                    {
                        uniMicroSupplier.Info.DefaultEmail = new UniMicroEmailModelWithGuid();
                        uniMicroSupplier.Info.DefaultEmail._createguid = Guid.NewGuid().ToString();
                    }
                    uniMicroSupplier.Info.DefaultEmail.EmailAddress = customer.Email;
                }
            }


            var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (uniMicroSupplier.Info.Addresses == null) uniMicroSupplier.Info.Addresses = new List<dynamic>();

            uniMicroSupplier.Info.Addresses = uniMicroSupplier.Info.Addresses.FindAll(x => x.ID > 0);
            uniMicroSupplier.Info.Addresses.ForEach(x =>
            {
                x.Deleted = true;
            });

            foreach (var address in customerAddress)
            {
                var uniMicroAddressObj = uniMicroSupplier.Info.Addresses.Find(x => x.ID == address.UniMicro_Id);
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
                    uniMicroSupplier.Info.Addresses.Add(uniMicroAddressObj);
                    if (address != null && address.IsDefault == true)
                    {
                        uniMicroSupplier.Info.InvoiceAddress = uniMicroAddressObj;

                        // CommonHelper.Clone<UniMicroAddressWithGuid>(uniMicroAddressObj);
                        uniMicroSupplier.Info.InvoiceAddress = CommonHelper.Clone<UniMicroAddressWithGuid>(uniMicroAddressObj);
                        uniMicroSupplier.Info.InvoiceAddress._createguid = Guid.NewGuid().ToString();
                        uniMicroSupplier.Info.InvoiceAddressID = 0;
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
                        uniMicroSupplier.Info.InvoiceAddress = uniMicroAddressObj;
                        uniMicroSupplier.Info.InvoiceAddressID = address.UniMicro_Id;
                        uniMicroSupplier.Info.InvoiceAddress.ID = address.UniMicro_Id;
                    }
                }
            }


            var customerContacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (uniMicroSupplier.Info.Contacts == null) uniMicroSupplier.Info.Contacts = new List<dynamic>();

            uniMicroSupplier.Info.Contacts = uniMicroSupplier.Info.Contacts.FindAll(x => x.ID > 0);
            uniMicroSupplier.Info.Contacts.ForEach(x =>
            {
                x.Deleted = true;
            });
            foreach (var contact in customerContacts)
            {
                var uniMicroContactObj = uniMicroSupplier.Info.Contacts.Find(x => x.ID == contact.UniMicro_Id);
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
                    uniMicroSupplier.Info.Contacts.Add(uniMicroContactObj);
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

            return uniMicroSupplier;
        }

        public async Task DeleteCustomerOrSupplier(Customer customer)
        {
            if (customer.UniMicro_Id > 0)
            {
                string url = string.Empty;
                if (customer.IsSupplier != null && customer.IsSupplier == true)
                {
                    url = $"api/biz/suppliers/{customer.UniMicro_Id}";
                }
                else
                {
                    url = $"api/biz/customers/{customer.UniMicro_Id}";
                }
                await MakeAPIRequest("DELETE", url, null);
            }
        }

        #endregion Customer

        #region Product

        public async Task<UniMicroProduct> SyncProduct(Product product)
        {

            string response = string.Empty;
            try
            {
                string url = "api/biz/products";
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
                throw new Exception($"Something went wrong during UniMicro syncing! {ex.Message.ToString()}, Uni response: {response}");
            }
        }

        public async Task<UniMicroProduct> SyncWorkTypeAsProduct(WorkType product)
        {
            string response = string.Empty;
            try
            {
                string url = "api/biz/products";
                if (product.UniMicro_Id == 0)
                {
                    var uniMicroCustomer = mapWorkTypeToUniMicroProduct(new UniMicroProduct(), product);
                    response = await MakeAPIRequest("POST", url, uniMicroCustomer);
                }
                else
                {
                    url = url + $"/{product.UniMicro_Id}";
                    var existUniMicroProductStr = await MakeAPIRequest("GET", url, null);
                    var existUniMicroProduct = JsonConvert.DeserializeObject<UniMicroProduct>(existUniMicroProductStr);
                    var uniMicroProduct = mapWorkTypeToUniMicroProduct(existUniMicroProduct, product);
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
                throw new Exception($"Something went wrong during UniMicro syncing! {ex.Message.ToString()}, Uni response: {response}");
            }
        }

        private UniMicroProduct mapWorkTypeToUniMicroProduct(UniMicroProduct uniMicroProduct, WorkType workType)
        {
            uniMicroProduct.Name = workType.Name;
            uniMicroProduct.CostPrice = (double)(workType.Price ?? 0);
            uniMicroProduct.PriceExVat = (double)(workType.Sale_Price ?? 0);
            uniMicroProduct.VatTypeID = 11;//set as default 25%
            uniMicroProduct.PriceIncVat = uniMicroProduct.PriceExVat + (uniMicroProduct.PriceExVat * (25 / 100));
            uniMicroProduct.Type = "1"; // Default ID for now (1 -> LargerProdukt) in softrig producttype
            uniMicroProduct.PartName = workType.Number;
            uniMicroProduct.ExternalProductNumber = workType.Number;
            if (uniMicroProduct.ID == 0) uniMicroProduct.Dimensions = new UniMicroDimensions();

            return uniMicroProduct;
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

        public async Task<UniMicroProject> SyncProjectFromOrder(Order order)
        {
            // Check if order sync to UniMicro is enabled
            var uniMicroConfig = await getUniMicroConfiguration();
            if (uniMicroConfig.SyncOrderToUni != true)
            {
                _logger.LogInfo("SyncOrderToUni is disabled in UniMicroConfiguration. Skipping project sync.");
                return null;
            }

            var payload = new UniMicroProject();
            if (order.UniMicro_Id == 0)
            {
                payload = await mapOrderToUniMicroProject(new UniMicroProject(), order);
            }
            else
            {
                var existUniMicroProjectRes = await MakeAPIRequest("GET", $"api/biz/projects/{order.UniMicro_Id}", null);
                var existUniMicroProject = JsonConvert.DeserializeObject<UniMicroProject>(existUniMicroProjectRes);
                payload = await mapOrderToUniMicroProject(existUniMicroProject, order);
            }

            var uniProject = await saveOrUpdateProject(payload);
            return uniProject;
        }

        public async Task<UniMicroCustomerOrder> SyncOrderFromOrder(Order order)
        {
            // Check if order as order sync to UniMicro is enabled
            var uniMicroConfig = await getUniMicroConfiguration();
            if (uniMicroConfig.SyncOrderAsOrderToUni != true)
            {
                _logger.LogInfo("SyncOrderAsOrderToUni is disabled in UniMicroConfiguration. Skipping order sync.");
                return null;
            }

            var payload = new UniMicroCustomerOrder();
            if (order.UniMicro_OrderId == null || order.UniMicro_OrderId == 0)
            {
                payload = await mapOrderToUniMicroOrder(new UniMicroCustomerOrder(), order);
            }
            else
            {
                var existUniMicroOrderRes = await MakeAPIRequest("GET", $"api/biz/orders/{order.UniMicro_OrderId}?expand=DefaultDimensions", null);
                var existUniMicroOrder = JsonConvert.DeserializeObject<UniMicroCustomerOrder>(existUniMicroOrderRes);
                payload = await mapOrderToUniMicroOrder(existUniMicroOrder, order);
            }

            string url = "api/biz/orders";
            string response = string.Empty;
            if (payload.ID == 0)
            {
                response = await MakeAPIRequest("POST", url, payload);
            }
            else
            {
                url = $"{url}/{payload.ID}";
                response = await MakeAPIRequest("PUT", url, payload);
            }

            try
            {
                return JsonConvert.DeserializeObject<UniMicroCustomerOrder>(response);
            }
            catch
            {
                throw new Exception("Something went wrong during UniMicro syncing!");
            }
        }

        public async Task ChangeOrderStatusToCompleted(Order order)
        {
            // Check if order as order sync to UniMicro is enabled
            var uniMicroConfig = await getUniMicroConfiguration();
            if (uniMicroConfig.SyncOrderAsOrderToUni != true)
            {
                _logger.LogInfo("SyncOrderAsOrderToUni is disabled in UniMicroConfiguration. Skipping order sync.");
                return;
            }

            if (order.UniMicro_OrderId != null && order.UniMicro_OrderId != 0)
            {
                string url = $"api/biz/orders/{order.UniMicro_OrderId}?action=complete";
                var response = await MakeAPIRequest("POST", url, null);
            }
        }

        public async Task<UniMicroProject> SyncProject(Project project)
        {
            var uniMicroConfig = await _uniMicroConfigRepository.GetSingle(x => x.Id != 0);
            if (uniMicroConfig.SyncProjectToUni != true)
            {
                return null;
            }

            var payload = new UniMicroProject();
            if (project.UniMicro_Id == 0)
            {
                payload = await mapProjectToUniMicroProject(new UniMicroProject(), project);
            }
            else
            {
                var existUniMicroProjectRes = await MakeAPIRequest("GET", $"api/biz/projects/{project.UniMicro_Id}", null);
                var existUniMicroProject = JsonConvert.DeserializeObject<UniMicroProject>(existUniMicroProjectRes);
                payload = await mapProjectToUniMicroProject(existUniMicroProject, project);
            }

            var uniProject = await saveOrUpdateProject(payload);
            return uniProject;
        }

        private async Task<UniMicroProject> saveOrUpdateProject(UniMicroProject project)
        {
            string url = "api/biz/projects";
            string response = string.Empty;
            if (project.ID == 0)
            {
                response = await MakeAPIRequest("POST", url, project);
            }
            else
            {
                url = $"{url}/{project.ID}";
                response = await MakeAPIRequest("PUT", url, project);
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

        private async Task<UniMicroProject> mapOrderToUniMicroProject(UniMicroProject uniMicroProject, Order order)
        {
            uniMicroProject.Name = order.Name;
            uniMicroProject.ProjectNumber = order.Number.ToString();
            uniMicroProject.Description = order.Description;
            uniMicroProject.StartDate = order.StartDate != null ? order.StartDate.Value.ToString("yyyy-MM-dd") : String.Empty;
            uniMicroProject.EndDate = order.EndDate != null ? order.EndDate.Value.ToString("yyyy-MM-dd") : String.Empty;

            var projectLead = await _userRepository.GetSingle(x => x.Id == order.ProjectLead_Id);
            if (projectLead != null) uniMicroProject.ProjectLeadName = projectLead.Name;

            var orderCustomer = await _customerRepository.GetSingle(x => x.Id == order.CustomerId);
            if (orderCustomer != null && orderCustomer.UniMicro_Id > 0)
            {
                uniMicroProject.ProjectCustomerID = orderCustomer.UniMicro_Id;
            }
            uniMicroProject.Description = order.Description;

            return uniMicroProject;
        }

        private async Task<UniMicroCustomerOrder> mapOrderToUniMicroOrder(UniMicroCustomerOrder uniMicroOrder, Order order)
        {
            // Basic order information
           // uniMicroOrder.StatusCode = 10001; // Default status
          //  uniMicroOrder.ReadyToInvoice = false; // Can be set to true when order is ready
            uniMicroOrder.OrderNumber = order.Number;

            // Dates
            if (order.OrderDate != null)
            {
                uniMicroOrder.OrderDate = order.OrderDate.Value.ToString(_uniMicroDateFormat);
            }
            else if (order.Created_On != null)
            {
                uniMicroOrder.OrderDate = order.Created_On.Value.ToString(_uniMicroDateFormat);
            }

            if (order.DeliveryDate != null)
            {
                uniMicroOrder.DeliveryDate = order.DeliveryDate.Value.ToString(_uniMicroDateFormat);
            }

            // Customer information
            var orderCustomer = await _customerRepository.GetSingle(x => x.Id == order.CustomerId);
            if (orderCustomer != null && orderCustomer.UniMicro_Id > 0)
            {
                uniMicroOrder.CustomerID = orderCustomer.UniMicro_Id;
                uniMicroOrder.EmailAddress = !string.IsNullOrEmpty(orderCustomer.Invoice_Email) 
                    ? orderCustomer.Invoice_Email 
                    : orderCustomer.Email;
            }

            // References
            if (order.Our_Reference != null && order.Our_Reference > 0)
            {
                var ourReferenceObj = await _userRepository.GetSingle(x => x.Id == order.Our_Reference);
                if (ourReferenceObj != null)
                {
                    uniMicroOrder.OurReference = ourReferenceObj.Name;
                }
            }
            else if (order.Responsible_Id != null && order.Responsible_Id > 0)
            {
                var responsibleObj = await _userRepository.GetSingle(x => x.Id == order.Responsible_Id);
                if (responsibleObj != null)
                {
                    uniMicroOrder.OurReference = responsibleObj.Name;
                }
            }

            uniMicroOrder.YourReference = order.Your_Reference;
            uniMicroOrder.InvoiceReference = order.InvoiceReference;

            // Comments - build from name, description and internal comments
            uniMicroOrder.Comment = string.Empty;

            // Add name first
            if (!string.IsNullOrEmpty(order.Name))
            {
                uniMicroOrder.Comment = order.Name;
            }

            // Add description
            if (!string.IsNullOrEmpty(order.Description))
            {
                if (!string.IsNullOrEmpty(uniMicroOrder.Comment))
                {
                    uniMicroOrder.Comment += "\n\n";
                }
                uniMicroOrder.Comment += CommonHelper.StripHTML(order.Description);
            }

            // Add internal comments
            if (!string.IsNullOrEmpty(order.Internal_Comments))
            {
                if (!string.IsNullOrEmpty(uniMicroOrder.Comment))
                {
                    uniMicroOrder.Comment += "\n\n";
                }
                uniMicroOrder.Comment += "Internal: " + CommonHelper.StripHTML(order.Internal_Comments);
            }

            // Project/Dimension mapping
            if (order.Project_Id != null && order.Project_Id > 0 && uniMicroOrder.DefaultDimensions == null)
            {
                var projectObj = await _projectRepository.GetById(order.Project_Id ?? 0);
                if (projectObj != null && projectObj.UniMicro_Id > 0)
                {
                    uniMicroOrder.DefaultDimensions = new UniMicroDimensionsForInvoice();
                    uniMicroOrder.DefaultDimensions.ProjectID = projectObj.UniMicro_Id;
                }
            }

            // Currency and exchange rate
            uniMicroOrder.CurrencyExchangeRate = 1; // Default
            if (order.InvoiceCurrencyId != null && order.InvoiceCurrencyId > 0)
            {
                var currencyObj = await _currencyListRepository.GetById(order.InvoiceCurrencyId ?? 0);
                if (currencyObj != null && !string.IsNullOrEmpty(currencyObj.Name))
                {
                    try
                    {
                        var uniMicroCurrency = await GetCurrency(currencyObj.Name);
                        if (uniMicroCurrency != null)
                        {
                            uniMicroOrder.CurrencyCodeID = uniMicroCurrency.ID;
                        }
                    }
                    catch
                    {
                        // Currency not found in UniMicro, use default
                    }
                }
            }

            // Payment terms
            if (order.Payment_Term != null && order.Payment_Term > 0)
            {
                var paymentTerm = await GetPaymentTerm(order.Payment_Term.Value);
                if (paymentTerm != null)
                {
                    uniMicroOrder.PaymentTermsID = paymentTerm.ID;
                }
            }
            else if (orderCustomer != null && orderCustomer.PaymentTerm != null && orderCustomer.PaymentTerm > 0)
            {
                var paymentTerm = await GetPaymentTerm(orderCustomer.PaymentTerm.Value);
                if (paymentTerm != null)
                {
                    uniMicroOrder.PaymentTermsID = paymentTerm.ID;
                }
            }

            // Delivery information
            uniMicroOrder.DeliveryTime = order.DeliveryTime;
            uniMicroOrder.DeliveryTerm = order.DeliveryTerm;

            if (!string.IsNullOrEmpty(order.Address))
            {
                uniMicroOrder.DeliveryAddress = order.Address;
            }

            return uniMicroOrder;
        }

        private async Task<UniMicroProject> mapProjectToUniMicroProject(UniMicroProject uniMicroProject, Project project)
        {
            uniMicroProject.Name = project.Name;
            uniMicroProject.ProjectNumber = project.Number.ToString();
            uniMicroProject.Description = project.Description;
            uniMicroProject.StartDate = project.StartDate != null ? project.StartDate.Value.ToString("yyyy-MM-dd") : String.Empty;
            uniMicroProject.EndDate = project.EndDate != null ? project.EndDate.Value.ToString("yyyy-MM-dd") : String.Empty;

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
        public async Task<int> GetLastInvoiceNumber()
        {
            var lastInvoiceNumber = 0;
            var response = await MakeAPIRequest("GET", "api/biz/invoices", null);
            if (!string.IsNullOrEmpty(response))
            {
                var invoicesList = JsonConvert.DeserializeObject<List<UniMicroInvoice>>(response);

                if (invoicesList != null && invoicesList.Any())
                {
                    lastInvoiceNumber = invoicesList.Max(x => x.InvoiceNumber) ?? 0;
                } 
            }

            return lastInvoiceNumber;
        }

        public virtual async Task<UniMicroCurrency> GetCurrency(string currencyCode)
        {
            var response = await MakeAPIRequest("GET", $"api/biz/currencycodes?filter=code eq '{currencyCode}'", null);
            if (!string.IsNullOrEmpty(response))
            {
                var currencyList = JsonConvert.DeserializeObject<List<UniMicroCurrency>>(response);
                if (currencyList != null && currencyList.Any())
                {
                    return currencyList.FirstOrDefault();
                }
            }
            throw new Exception($"Currency with code '{currencyCode}' not found in UniMicro.");
        }

        public virtual async Task<UniMicroPaymentTerm> GetPaymentTerm(int days)
        {
            var response = await MakeAPIRequest("GET", "api/biz/terms?action=get-payment-terms", null);
            if (!string.IsNullOrEmpty(response))
            {
                var paymentTerms = JsonConvert.DeserializeObject<List<UniMicroPaymentTerm>>(response);
                if (paymentTerms != null && paymentTerms.Any())
                {
                    var matchingTerm = paymentTerms.FirstOrDefault(x => x.CreditDays == days);
                    if (matchingTerm != null)
                    {
                        return matchingTerm;
                    }
                }
            }
            return null;
        }

        public async Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
            {
                try
                {
                    var uniInvoiceObj = await createInvoice(invoice, invoiceItems);
                    if (uniInvoiceObj != null)
                    {
                        invoice.UniMicro_Id = uniInvoiceObj.ID;
                        invoice.Number = uniInvoiceObj.InvoiceNumber;
                        await _invoicesRepository.Update(invoice);

                        try
                        {
                            //change the uni order status to completed
                            var orderObj = await _orderRepository.GetById(invoice.Order_Id);
                            if (orderObj != null && orderObj.UniMicro_OrderId != null && orderObj.UniMicro_OrderId != 0)
                            {
                                await ChangeOrderStatusToCompleted(orderObj); // Set status to Completed
                            }
                        }
                        catch
                        {
                            //ignore any error happens during order status change
                        }
                    }
                    return invoice;
                }
                catch
                {
                    //if the invoice sync fails then reset the invoice to draft again.
                    invoice.Number = null;
                    invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                    await _invoicesRepository.Update(invoice);

                    throw;
                }
            }
            else if ((invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && invoice.Invoice_Ref != null)
            {
                var parentInvoice = await _invoicesRepository.GetById((int)invoice.Invoice_Ref);
                if (parentInvoice != null && parentInvoice.UniMicro_Id != 0)
                {
                    string url = $"api/biz/invoices/{parentInvoice.UniMicro_Id}?action=create-credit-draft-invoice";
                    string response = await MakeAPIRequest("PUT", url, string.Empty);
                    var creditNoteResponse = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(response);
                    if (creditNoteResponse != null)
                    {
                        try
                        {
                            url = $"api/biz/invoices/{creditNoteResponse.ID}?action=invoice";
                            var invoicedResponse = await MakeAPIRequest("POST", url, string.Empty);
                            var uniInvoiceObj = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(invoicedResponse);
                            if (uniInvoiceObj != null)
                            {
                                invoice.UniMicro_Id = uniInvoiceObj.ID;
                                invoice.Number = uniInvoiceObj.InvoiceNumber;
                                await _invoicesRepository.Update(invoice);
                            }
                            return invoice;
                        }
                        catch
                        {
                            //if the invoice sync fails then reset the invoice to draft again.
                            invoice.Number = null;
                            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                            await _invoicesRepository.Update(invoice);

                            throw;
                        }
                    }
                    else
                    {
                        throw new Exception($"{url} returned null");
                    }
                }
                else
                {
                    throw new Exception("No related Unimicro invoice is found to credit!");
                }
            }
            return null;
        }

        protected async Task<UniMicroInvoiceResponse> createInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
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
            if (customerObj != null)
            {
                if (customerObj.UniMicro_Id > 0)
                {
                    uniMicroInvoice.CustomerID = customerObj.UniMicro_Id;
                    uniMicroInvoice.CustomerName = customerObj.Name;
                }
                else
                {
                    //sync the customer
                    var uniCustomer = await SyncCustomer(customerObj);
                    if (uniCustomer != null && uniCustomer.ID > 0)
                    {
                        customerObj.UniMicro_Id = uniCustomer.ID;
                        customerObj = await _customerRepository.Update(customerObj);
                        uniMicroInvoice.CustomerID = customerObj.UniMicro_Id;
                        uniMicroInvoice.CustomerName = customerObj.Name;
                    }
                }
            }
            uniMicroInvoice.OurReference = invoice.OurReferenceName ?? String.Empty;
            uniMicroInvoice.YourReference = invoice.Your_Reference;

            int? uniProjectId = null;

            var orderObj = await _orderRepository.GetById(invoice.Order_Id);
            if (orderObj != null && orderObj.UniMicro_Id > 0)
            {
                uniMicroInvoice.DefaultDimensions = new UniMicroDimensionsForInvoice();
                uniMicroInvoice.DefaultDimensions.ProjectID = orderObj.UniMicro_Id;
                uniProjectId = orderObj.UniMicro_Id;
            }
            else if(orderObj.Project_Id != null && orderObj.Project_Id > 0)
            {
                var projectObj = await _projectRepository.GetById(orderObj.Project_Id ?? 0);
                if (projectObj != null && projectObj.UniMicro_Id > 0)
                {
                    uniMicroInvoice.DefaultDimensions = new UniMicroDimensionsForInvoice();
                    uniMicroInvoice.DefaultDimensions.ProjectID = projectObj.UniMicro_Id;
                    uniProjectId = projectObj.UniMicro_Id;
                }
            }

            int? uniDepartmentId = null;
            if(orderObj.DepartmentId != null && orderObj.DepartmentId > 0)
            {
                var departmentObj = await _departmentRepository.GetById(orderObj.DepartmentId ?? 0);
                if(departmentObj != null && departmentObj.UniMicro_Id != null && departmentObj.UniMicro_Id > 0)
                {
                    uniDepartmentId = departmentObj.UniMicro_Id;
                }
            }

            //for bergen_air domain, set the your reference from the service contract if available
            var domain = _authServices.GetDomain();
            if(domain == "bergen_air_no"  && orderObj != null && orderObj.ServiceContractId != null)
            {
                var serviceContractObj = await _serviceContractRepository.GetById(orderObj.ServiceContractId ?? 0);
                if(serviceContractObj != null && serviceContractObj.Number != null)
                {
                    uniMicroInvoice.YourReference = serviceContractObj.Number.Value.ToString();
                }
            }
            uniMicroInvoice.Comment = CommonHelper.StripHTML(invoice.Comments);
            uniMicroInvoice.PaymentInfoTypeID = 5;//need to verify
            uniMicroInvoice.DistributionPlanID = 5;//need to verify

            uniMicroInvoice.Items = new List<UniMicroInvoiceItem>();

            // Collect all unique SaleAccountIds from invoice items
            var saleAccountIds = invoiceItems
                .Where(x => x.SaleAccountId != null && x.SaleAccountId != 0)
                .Select(x => x.SaleAccountId.Value)
                .Distinct()
                .ToList();

            // Fetch SalesAccount records from database
            var salesAccountRecords = await _salesAccountRepository.GetMultiple(x => saleAccountIds.Contains(x.Id));
            
            // Extract account numbers
            var accountNumbers = salesAccountRecords.Select(x => x.AccountNumber).ToArray();
            
            // Fetch UniMicro accounts by account numbers
            var uniMicroAccounts = await GetAccountsByNumbers(accountNumbers);
            
            // Create a lookup dictionary: SaleAccountId -> UniMicroAccount.ID
            var accountLookup = new Dictionary<int, int>();
            foreach (var salesAccountRecord in salesAccountRecords)
            {
                var uniAccount = uniMicroAccounts.FirstOrDefault(x => x.AccountNumber == salesAccountRecord.AccountNumber);
                if (uniAccount != null)
                {
                    accountLookup[salesAccountRecord.Id] = uniAccount.ID;
                }
                else
                {
                    throw new Exception($"Could not find account {salesAccountRecord.AccountNumber} in UniMicro. Please ensure this account exists in UniMicro before syncing invoices.");
                }
            }

            IEnumerable<int?> allInvoiceableIds = invoiceItems.Select(x => x.Product_Id);
            if (allInvoiceableIds == null) allInvoiceableIds = new List<int?>();
            var allProducts = await _productsRepository.GetMultiple(x => allInvoiceableIds.Contains(x.Id));
            var allUnits = await _productUnitsRepository.GetAll();
            var allWorkTypes = await _workTypesRepository.GetAll();
            var allHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();
            int sortOrder = 1;
            decimal exchangeRate = 1;
            string currencyCode = string.Empty;
            if (invoice.CurrencyRate != null && invoice.CurrencyRate > 0)
            {
                exchangeRate = invoice.CurrencyRate ?? 1;
            }
            uniMicroInvoice.CurrencyExchangeRate = exchangeRate;

            //Find and set the currency
            int InvoiceCurrencyId = invoice.InvoiceCurrencyId ?? 0;
            var currencyObj = await _currencyListRepository.GetById(invoice.InvoiceCurrencyId ?? 0); 
            if(currencyObj != null)
            {
                currencyCode = currencyObj.Name;
            }
            if (string.IsNullOrEmpty(currencyCode))
            {
                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.DefaultCurrency))
                {
                    currencyCode = systemConfig.DefaultCurrency;
                }
            }
            if(string.IsNullOrEmpty(currencyCode))
            {
                throw new Exception("No currency code found for the invoice!");
            }
            var uniMicroCurrency = await GetCurrency(currencyCode);
            if (uniMicroCurrency != null)
            {
                uniMicroInvoice.CurrencyCodeID = uniMicroCurrency.ID;
            }
            else
            {
                throw new Exception($"Currency with code '{currencyCode}' not found in UniMicro.");
            }

            //if order is synced to uni as order, then add a free text line with order number reference
            if (orderObj != null && orderObj.UniMicro_OrderId != null && orderObj.UniMicro_OrderId > 0)
            {
                var orderReferenceLine = new UniMicroInvoiceItem
                {
                    ItemText = $"Ordrenr. {orderObj.Number}",
                    NumberOfItems = 0,
                    PriceExVatCurrency = 0,
                    PriceExVat = 0,
                    PriceIncVat = 0,
                    VatPercent = 0,
                    VatTypeID = 0,
                    _createguid = Guid.NewGuid().ToString(),
                    SortIndex = sortOrder
                };
                uniMicroInvoice.Items.Add(orderReferenceLine);
                sortOrder++;
            }

            foreach (var invoiceItem in invoiceItems)
            {
                var uniMicroOrderItem = new UniMicroInvoiceItem();
                uniMicroOrderItem.ItemText = invoiceItem.Description;
                uniMicroOrderItem.Unit = "EA"; // for test
                if (invoiceItem.Product_Id != null)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
                    if (productObj != null)
                    {
                        if (productObj.UniMicro_Id > 0)
                        {
                            uniMicroOrderItem.ProductID = productObj.UniMicro_Id;
                            uniMicroOrderItem.ItemText = productObj.Name;
                        }
                        else
                        {
                            //sync the product
                            var uniProduct = await SyncProduct(productObj);
                            if (uniProduct != null && uniProduct.ID > 0)
                            {
                                productObj.UniMicro_Id = uniProduct.ID;
                                productObj = await _productsRepository.Update(productObj);
                                uniMicroOrderItem.ProductID = productObj.UniMicro_Id;
                                uniMicroOrderItem.ItemText = productObj.Name;
                            }
                        }
                    }
                }
                else if (invoiceItem.Hour_Ref_Id != null)
                {
                    var hourObj = allHours.FirstOrDefault(x => x.Id == invoiceItem.Hour_Ref_Id);
                    if (hourObj != null && hourObj.Work_Id != null)
                    {
                        var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hourObj.Work_Id);
                        if (workTypeObj != null)
                        {
                            if (workTypeObj.UniMicro_Id > 0)
                            {
                                uniMicroOrderItem.ProductID = workTypeObj.UniMicro_Id;
                                uniMicroOrderItem.ItemText = workTypeObj.Name;
                            }
                            else
                            {
                                //sync the product
                                var uniProduct = await SyncWorkTypeAsProduct(workTypeObj);
                                if (uniProduct != null && uniProduct.ID > 0)
                                {
                                    workTypeObj.UniMicro_Id = uniProduct.ID;
                                    workTypeObj = await _workTypesRepository.Update(workTypeObj);
                                    uniMicroOrderItem.ProductID = workTypeObj.UniMicro_Id;
                                    uniMicroOrderItem.ItemText = workTypeObj.Name;
                                }
                            }
                        }
                    }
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

                uniMicroOrderItem.PriceExVatCurrency = invoiceItem.Base_Price ?? 0;//Current currency value need to be set here
                uniMicroOrderItem.PriceExVat = Math.Round(uniMicroOrderItem.PriceExVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);//Value with excange rate calculated 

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
                    uniMicroOrderItem.PriceIncVat = uniMicroOrderItem.PriceExVat + Math.Round(((invoiceItem.Base_Price ?? 0) * (decimal)uniMicroOrderItem.VatPercent / 100), 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    uniMicroOrderItem.PriceIncVat = invoiceItem.Base_Price ?? 0;
                }

                uniMicroOrderItem.DiscountPercent = invoiceItem.Discount ?? 0;

                // overall calculation with qty

                uniMicroOrderItem.DiscountCurrency = uniMicroOrderItem.DiscountPercent == 0 ? 0 : (uniMicroOrderItem.PriceExVat / uniMicroOrderItem.DiscountPercent) * (decimal)uniMicroOrderItem.NumberOfItems;
                uniMicroOrderItem.Discount = Math.Round(uniMicroOrderItem.DiscountCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);

                uniMicroOrderItem.SumTotalExVatCurrency = invoiceItem.Sum_Ex_Vat ?? 0;
                uniMicroOrderItem.SumTotalExVat = Math.Round(uniMicroOrderItem.SumTotalExVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);


                uniMicroOrderItem.SumTotalIncVatCurrency = invoiceItem.Price ?? 0;
                uniMicroOrderItem.SumTotalIncVat = Math.Round(uniMicroOrderItem.SumTotalIncVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);

                uniMicroOrderItem.SumVatCurrency = uniMicroOrderItem.SumTotalIncVat - uniMicroOrderItem.SumTotalExVat; // sum vat = (vat % / 100) * (sale price)
                uniMicroOrderItem.SumVat = Math.Round(uniMicroOrderItem.SumVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);


                uniMicroOrderItem._isDirty = true;

                uniMicroOrderItem.Dimensions = null;
                
                // Get the correct AccountID based on the invoice item's SaleAccountId
                if (invoiceItem.SaleAccountId != null && invoiceItem.SaleAccountId != 0 && accountLookup.ContainsKey(invoiceItem.SaleAccountId.Value))
                {
                    uniMicroOrderItem.AccountID = accountLookup[invoiceItem.SaleAccountId.Value];

                    if(uniDepartmentId != null && uniProjectId != null)
                    {
                        uniMicroOrderItem.Dimensions = new UniMicroDimensionsForInvoiceItem { ProjectID = uniProjectId, DepartmentID = uniDepartmentId.Value };
                    }
                }
                else
                {
                    // Default to account 283 if SaleAccountId is not valid or not found in UniMicro
                    uniMicroOrderItem.AccountID = 283;
                }
                
                uniMicroOrderItem._createguid = Guid.NewGuid().ToString();
                uniMicroOrderItem.SortIndex = sortOrder;
                uniMicroOrderItem.Comment = invoiceItem.Comments;
                sortOrder++;
                uniMicroInvoice.Items.Add(uniMicroOrderItem);
            }

            string url = $"api/biz/invoices";
            string response = await MakeAPIRequest("POST", url, uniMicroInvoice);
            var invoiceResponse = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(response);
            return invoiceResponse;
        }

        /*private async Task<UniMicroInvoiceResponse> createInvoiceUsingOrderPostMethod(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedWithUniMicro_Id>();
            var allUnits = await _productUnitsRepository.GetAll();
            int sortOrder = 1;

            var uniOrder = new UniMicroCustomerOrder();
            uniOrder.StatusCode = 10001;
            uniOrder.ReadyToInvoice = true;
            uniOrder.CurrencyExchangeRate = 1;
            uniOrder.Comment = invoice.Comments;
            if (uniOrder.OrderDate != null)
            {
                uniOrder.OrderDate = invoice.Invoice_Date.Value.ToString(_uniMicroDateFormat);
            }

            uniOrder.YourReference = invoice.Your_Reference;
            if (invoice.Customer_Id != null && invoice.Customer_Id > 0)
            {
                var customerObj = await _customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
                if (customerObj != null && customerObj.UniMicro_Id > 0)
                {
                    uniOrder.CustomerID = customerObj.UniMicro_Id;
                    uniOrder.EmailAddress = customerObj.Invoice_Email;
                }
            }
            if (invoice.Our_Reference != null && invoice.Our_Reference > 0)
            {
                var ourReferenceObj = await _userRepository.GetSingle(x => x.Id == invoice.Our_Reference);
                if (ourReferenceObj != null)
                {
                    uniOrder.OurReference = ourReferenceObj.Name;

                }
            }
            var uniProjectId = 0;
            var orderObj = await _orderRepository.GetById(invoice.Order_Id);
            if (orderObj != null && orderObj.Project_Id != null && orderObj.Project_Id > 0)
            {
                var projectObj = await _projectRepository.GetById(orderObj.Project_Id ?? 0);
                if (projectObj != null && projectObj.UniMicro_Id > 0)
                {
                    uniOrder.DefaultDimensions = new UniMicroDimensionsForInvoice();
                    uniOrder.DefaultDimensions.ProjectID = projectObj.UniMicro_Id;
                }
            }

            uniOrder.Items = new List<UniMicroCustomerOrderItem>();
            foreach (var invoiceItem in invoiceItems)
            {
                var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
                var uniMicroOrderItem = new UniMicroCustomerOrderItem();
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
                    uniMicroOrderItem.PriceIncVat = uniMicroOrderItem.PriceExVat + Math.Round(((invoiceItem.Base_Price ?? 0) * (decimal)uniMicroOrderItem.VatPercent / 100), 2, MidpointRounding.AwayFromZero);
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
                uniMicroOrderItem.Comment = invoiceItem.Comments;
                sortOrder++;
                uniOrder.Items.Add(uniMicroOrderItem);
            }

            string url = $"api/biz/orders";
            string obj = JsonConvert.SerializeObject(uniOrder);
            string response = await MakeAPIRequest("POST", url, uniOrder);

            var uniOrderObj = JsonConvert.DeserializeObject<UniMicroCustomerOrder>(response);
            if (uniOrderObj != null && uniOrderObj.ID > 0)
            {
                await MakeAPIRequest("POST", $"{url}/{uniOrderObj.ID}?action=register", uniOrderObj);

                string newUniOrderResponse = await MakeAPIRequest("GET", $"{url}/{uniOrderObj.ID}??hateoas=true&expand=DefaultDimensions,DefaultDimensions.Project", null);
                var newUniOrderObj = JsonConvert.DeserializeObject<dynamic>(newUniOrderResponse);

                string orderItemsResponse = await MakeAPIRequest("GET", $"api/biz/orderitems?filter=CustomerOrderID eq {uniOrderObj.ID}&hateoas=false&expand=Product.VatType,VatType,Account,Dimensions.Info,Dimensions.Project.ProjectTasks,ItemSource.Details", null);
                newUniOrderObj.Items = JsonConvert.DeserializeObject<dynamic>(orderItemsResponse);

                string invoiceResponse = await MakeAPIRequest("PUT", $"{url}/{uniOrderObj.ID}?action=transfer-to-invoice", newUniOrderObj);
                var uniInvoiceObj = JsonConvert.DeserializeObject<UniMicroInvoice>(invoiceResponse);

                if (invoice.Invoice_Date != null)
                {
                    uniInvoiceObj.InvoiceDate = invoice.Invoice_Date.Value.ToString("yyyy-MM-dd");
                }
                if (invoice.Due_Date != null)
                {
                    uniInvoiceObj.PaymentDueDate = invoice.Due_Date.Value.ToString("yyyy-MM-dd");
                }
                if (uniProjectId > 0)
                {
                    uniInvoiceObj.DefaultDimensions = new UniMicroDimensionsForInvoice();
                    uniInvoiceObj.DefaultDimensions.ProjectID = uniProjectId;
                }
                uniInvoiceObj.PaymentInfoTypeID = 5;//need to verify
                uniInvoiceObj.DistributionPlanID = 5;//need to verify
                if (uniInvoiceObj != null && uniInvoiceObj.ID > 0)
                {
                    //update the status of the invoice
                    invoiceResponse = await MakeAPIRequest("POST", $"api/biz/invoices/{uniInvoiceObj.ID}?action=invoice", string.Empty);
                    var invoiceUpdatedObj = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(invoiceResponse);

                    return invoiceUpdatedObj;
                }
            }

            return null;
        }*/

        #endregion Invoice

        public async Task<List<UniMicroAccount>> GetAccountsByNumbers(int[] accountNumbers)
        {
            try
            {
                if (accountNumbers == null || accountNumbers.Length == 0)
                {
                    throw new Exception("No account numbers provided");
                }

                // Build the filter string: accountnumber eq 3001 OR accountnumber eq 3000
                var filterParts = new List<string>();
                foreach (var accountNumber in accountNumbers)
                {
                    filterParts.Add($"accountnumber eq {accountNumber}");
                }
                var filter = string.Join(" OR ", filterParts);

                // Build the API URL with filter and select parameters
                string url = $"api/biz/accounts?filter={filter}&select=ID,AccountNumber,AccountName,VatTypeID";

                var response = await MakeAPIRequest("GET", url, null);

                if (!string.IsNullOrEmpty(response))
                {
                    var accounts = JsonConvert.DeserializeObject<List<UniMicroAccount>>(response);
                    return accounts ?? new List<UniMicroAccount>();
                }

                return new List<UniMicroAccount>();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching accounts from UniMicro: {ex.Message}");
                throw new Exception($"Failed to fetch accounts from UniMicro: {ex.Message}");
            }
        }

        protected virtual async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var _uniMicroConfiguration = await getUniMicroConfiguration();
                if (string.IsNullOrEmpty(_uniMicroConfiguration.AccessToken)) throw new Exception("Accesstoken missing in uni configuration");
                string accessToken = _uniMicroConfiguration.AccessToken;
                var jwtSecurityToken = new JwtSecurityToken(accessToken);
                jwtSecurityToken.Payload.TryGetValue("AppFramework", out var baseUrl);
                jwtSecurityToken.Payload.TryGetValue("companyKey", out var companyKey);

                // if (companyKey == null)
                // {
                //     companyKey = "751c432e-b50e-4f6b-b0b9-85f2e9da3356";//Only for local
                // }

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");
                if(companyKey != null)
                {
                    httpClient.DefaultRequestHeaders.Add("companykey", $"{companyKey}");
                }

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(baseUrl + url);

                StringContent content = null;
                if (formData != null)
                {
                    var jsonData = JsonConvert.SerializeObject(formData);
                    content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    _logger.LogInfo($"UNI {method} - ur: {url}, body: {jsonData}");
                }
                else
                {
                    _logger.LogInfo($"UNI {method} - ur: {url}, body: null");
                }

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
                if(response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Failed with status code {response.StatusCode}. Response: {errorContent}");
                }
            }
            catch (WebException ex)
            {

                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

        #region Hours

        public async Task<JournalEntry> SyncHours(List<Hour> hours)
        {
            try
            {
                // Check if hours sync to UniMicro is enabled
                var uniMicroConfig = await getUniMicroConfiguration();
                if (uniMicroConfig.SyncHoursToUni != true)
                {
                    _logger.LogInfo("SyncHoursToUni is disabled in UniMicroConfiguration. Skipping hours sync.");
                    return null;
                }
                
                if (hours == null || !hours.Any())
                {
                    return null;
                }

                // Filter out hours that are already synced
                var allHourIntegrationRefs = await _hourIntegrationReferenceRepository.GetAll();
                var syncedHourIds = allHourIntegrationRefs
                    .Where(x => !string.IsNullOrEmpty(x.UniMicroId))
                    .Select(x => x.HourId)
                    .ToHashSet();

                var hoursToSync = hours.Where(h => !syncedHourIds.Contains(h.Id)).ToList();

                if (!hoursToSync.Any())
                {
                    _logger.LogInfo("All provided hours are already synced to UniMicro. Skipping.");
                    throw new Exception("All hours are already synced to UniMicro.");
                }

                if (hoursToSync.Count < hours.Count)
                {
                    _logger.LogInfo($"Filtered out {hours.Count - hoursToSync.Count} already synced hours. Syncing {hoursToSync.Count} new hours.");
                }

                // Get all work types
                var allWorkTypes = await _workTypesRepository.GetAll();
                var hourCostMatrices = await _hourCostMatrixRepository.GetAll();
                var allCurrenciesList = await _currencyListRepository.GetAll();
                var allCurrencies = await _currencyRepository.GetAll();

                // Validation: Ensure all hours have a valid WorkType with Ext_Account_No set
                var validationErrors = new List<string>();
                var workTypeIds = hoursToSync.Where(h => h.Work_Id != null && h.Work_Id != 0).Select(h => h.Work_Id.Value).Distinct().ToList();
                
                foreach (var workTypeId in workTypeIds)
                {
                    var workType = allWorkTypes.FirstOrDefault(x => x.Id == workTypeId);
                    if (workType == null)
                    {
                        validationErrors.Add($"WorkType with ID {workTypeId} not found");
                        continue;
                    }

                    // Validate WorkType has Ext_Account_No set
                    if (string.IsNullOrEmpty(workType.Ext_Account_No))
                    {
                        validationErrors.Add($"WorkType '{workType.Name}' (ID: {workType.Id}) does not have Ext_Account_No set. Please configure the account number for this WorkType.");
                        continue;
                    }

                    // Validate Ext_Account_No is a valid integer
                    if (!int.TryParse(workType.Ext_Account_No, out int _))
                    {
                        validationErrors.Add($"WorkType '{workType.Name}' (ID: {workType.Id}) has invalid Ext_Account_No '{workType.Ext_Account_No}'. Must be a valid account number.");
                    }
                }

                // Check for hours without WorkType
                var hoursWithoutWorkType = hoursToSync.Where(h => h.Work_Id == null || h.Work_Id == 0).ToList();
                if (hoursWithoutWorkType.Any())
                {
                    validationErrors.Add($"{hoursWithoutWorkType.Count} hour(s) do not have a WorkType assigned");
                }

                // If there are validation errors, throw exception with all errors
                if (validationErrors.Any())
                {
                    throw new Exception($"Hour sync validation failed:\n- {string.Join("\n- ", validationErrors)}");
                }

                // Collect all unique Ext_Account_No values from work types used in hours
                var extAccountNumbers = new List<int>();
                foreach (var workTypeId in workTypeIds)
                {
                    var workType = allWorkTypes.FirstOrDefault(x => x.Id == workTypeId);
                    if (workType != null && !string.IsNullOrEmpty(workType.Ext_Account_No) && int.TryParse(workType.Ext_Account_No, out int accountNumber))
                    {
                        if (!extAccountNumbers.Contains(accountNumber))
                        {
                            extAccountNumbers.Add(accountNumber);
                        }
                    }
                }

                // Fetch accounts from UniMicro
                var uniMicroAccounts = await GetAccountsByNumbers(extAccountNumbers.ToArray());
                
                // Create a lookup dictionary: Ext_Account_No -> UniMicroAccount.ID
                var accountLookup = new Dictionary<int, int>();
                var missingAccounts = new List<int>();
                
                foreach (var accountNumber in extAccountNumbers)
                {
                    var uniAccount = uniMicroAccounts.FirstOrDefault(x => x.AccountNumber == accountNumber);
                    if (uniAccount != null)
                    {
                        accountLookup[accountNumber] = uniAccount.ID;
                    }
                    else
                    {
                        missingAccounts.Add(accountNumber);
                    }
                }

                // If any accounts are missing in UniMicro, throw exception
                if (missingAccounts.Any())
                {
                    throw new Exception($"The following account numbers do not exist in UniMicro: {string.Join(", ", missingAccounts)}. Please ensure these accounts exist in UniMicro before syncing hours.");
                }

                // Add account 5991 for the balancing line
                if (!extAccountNumbers.Contains(5991))
                {
                    extAccountNumbers.Add(5991);
                }

                // Group hours by Order (Project) to create one journal entry per project
                var hoursByOrder = hoursToSync.GroupBy(h => h.Order_Id);

                // Create journal entry with draft lines
                var journalEntry = new JournalEntry
                {
                    Description = $"Project hours - {DateTime.Now.ToString("yyyy-MM-dd")}",
                    ExternalSource = "Digitool",
                 //   IsExternal = true,
                    DraftLines = new List<JournalEntryLineDraft>()
                };

                decimal totalAmount = 0;

                foreach (var orderHours in hoursByOrder)
                {
                    if (orderHours.Key == null || orderHours.Key == 0)
                    {
                        _logger.LogWarn($"Skipping {orderHours.Count()} hours without Order_Id");
                        continue;
                    }

                    // Get the order to retrieve project information
                    var order = await _orderRepository.GetSingle(x => x.Id == orderHours.Key);
                    if (order == null)
                    {
                        _logger.LogWarn($"Order not found for Order_Id: {orderHours.Key}");
                        continue;
                    }
                    int uniProjectId = 0;
                    if(uniMicroConfig.SyncOrderAsOrderToUni != null && uniMicroConfig.SyncOrderAsOrderToUni == true)
                    {
                        // If syncing orders as orders to UniMicro is enabled, ensure the order is synced as an order first
                        if (order.Project_Id != null && order.Project_Id != 0)
                        {
                            var projectObj = await _projectRepository.GetById(order.Project_Id ?? 0);
                            if(projectObj.UniMicro_Id != 0)
                            {
                               uniProjectId = projectObj.UniMicro_Id;
                            }
                        }
                    }
                    else
                    {
                        // Ensure the order/project is synced to UniMicro
                        if (order.UniMicro_Id == 0)
                        {
                            _logger.LogWarn($"Order {order.Id} is not synced to UniMicro. Syncing project first...");
                            var uniProject = await SyncProjectFromOrder(order);
                            if(uniProject != null)
                            {
                                order.UniMicro_Id = uniProject.ID;
                                await _orderRepository.Update(order);
                                uniProjectId = uniProject.ID;
                            }
                            if (uniProject == null || uniProject.ID == 0)
                            {
                                _logger.LogError($"Failed to sync project for Order {order.Id}");
                                continue;
                            }
                        }
                    }

                    int currencyCodeId = 1; // Default to NOK
                    decimal currencyExchangeRate = 1;
                    if(order.InvoiceCurrencyId != null)
                    {
                        var currencyObj = allCurrenciesList.FirstOrDefault(x => x.Id == order.InvoiceCurrencyId);
                        if(currencyObj != null)
                        {
                            var uniCurrency = await GetCurrency(currencyObj.Name);
                            if(uniCurrency != null && uniCurrency.ID > 0)
                            {
                                currencyCodeId = uniCurrency.ID;
                            }

                            var currencyExchangeRateList = await _currencyRepository.GetMultiple(x => x.CurrencyId == order.InvoiceCurrencyId);
                            if (currencyExchangeRateList != null && currencyExchangeRateList.Count() > 0)
                            {
                                var currencyExchangeObj = currencyExchangeRateList.OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom <= DateTime.Today);
                                if (currencyExchangeObj != null)
                                {
                                    currencyExchangeRate = currencyExchangeObj.ExchangeRate;
                                }
                            }
                        }
                    }

                    // Calculate total cost for this order's hours
                    foreach (var hour in orderHours)
                    {
                        if (hour.Work_Id == null || hour.Work_Id == 0)
                        {
                            _logger.LogWarn($"Hour {hour.Id} has no Work_Id (WorkType)");
                            continue;
                        }

                        // Get the work type to calculate cost
                        var workType = allWorkTypes.FirstOrDefault(x => x.Id == hour.Work_Id);
                        if (workType == null)
                        {
                            _logger.LogWarn($"WorkType not found for Work_Id: {hour.Work_Id}");
                            continue;
                        }

                        decimal hourAmount = hour.Amount ?? 0;
                        decimal hourRate = 0;
                        var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hour.User_Id && x.WorktypeId == hour.Work_Id);
                        if (hourCostMartix != null && hourCostMartix.Price != null && hourCostMartix.Price != 0)
                        {
                            hourRate = hourCostMartix.Price ?? 0;
                        }
                        else if(workType != null)
                        {
                            hourRate = workType.Sale_Price != null ? (decimal)workType.Sale_Price : 0;
                        }
                        decimal costAmount = hourAmount * hourRate;

                        if (costAmount <= 0)
                        {
                            _logger.LogWarn($"Hour {hour.Id} has zero or negative cost. Skipping.");
                            continue;
                        }

                        // Get the correct AccountID based on WorkType.Ext_Account_No
                        // At this point, validation has already confirmed Ext_Account_No exists and is in accountLookup
                        int extAccountNo = int.Parse(workType.Ext_Account_No);
                        int lineAccountId = accountLookup[extAccountNo];

                        // Create journal entry line for this hour
                        var draftLine = new JournalEntryLineDraft
                        {
                            AccountID = lineAccountId,
                            Amount = costAmount,
                            AmountCurrency = costAmount,
                            CurrencyCodeID = currencyCodeId, // NOK - default currency
                            CurrencyExchangeRate = currencyExchangeRate,
                            Description = $"{workType.Name} - {hourAmount}h - Order: {order.Number}",
                            FinancialDate = hour.Start_Date?.ToString(_uniMicroDateFormat) ?? DateTime.Now.ToString(_uniMicroDateFormat)
                        };

                        if(uniProjectId > 0)
                        {
                            draftLine.Dimensions = new UniMicroDimensionsForInvoice
                            {
                                ProjectID = uniProjectId
                            };
                        }

                        if(order.UniMicro_OrderId != null && order.UniMicro_OrderId > 0)
                        {
                            draftLine.CustomerOrderID = order.UniMicro_OrderId;
                        }

                        journalEntry.DraftLines.Add(draftLine);
                        totalAmount += costAmount;

                        _logger.LogInfo($"Added journal line for Hour {hour.Id}: {costAmount} NOK");
                    }
                }

                if (!journalEntry.DraftLines.Any())
                {
                    throw new Exception("No valid hours to sync. All hours were skipped due to validation errors.");
                }

                // Add balancing credit line (opposite side of the entry)
                var balancingLine = new JournalEntryLineDraft
                {
                    AccountID = 173,//5991,//accountLookup[],
                    Amount = -totalAmount, // Negative to balance the debit
                    AmountCurrency = -totalAmount,
                    CurrencyCodeID = 1,
                    CurrencyExchangeRate = 1,
                    Description = "Project cost balancing entry",
                    FinancialDate = new DateTime(2025, 12, 03).ToString(_uniMicroDateFormat)
                };

                journalEntry.DraftLines.Add(balancingLine);

                var journalentries = new List<JournalEntry>();
                journalentries.Add(journalEntry);

                // Post to UniMicro API
                var response = await MakeAPIRequest("POST", "api/biz/journalentries?action=book-journal-entries", journalentries);
                _logger.LogInfo($"UniMicro API response: {response}");
                if (!string.IsNullOrEmpty(response))
                {
                    var createdJournalEntries = JsonConvert.DeserializeObject<List<JournalEntry>>(response);
                    if(createdJournalEntries == null || !createdJournalEntries.Any())
                    {
                        throw new Exception("UniMicro did not return any created journal entries");
                    }
                    var createdJournalEntry = createdJournalEntries.FirstOrDefault();
                    if (createdJournalEntry != null && createdJournalEntry.ID > 0)
                    {
                        // Update hours with UniMicro reference in HourIntegrationReference table
                        foreach (var hour in hoursToSync)
                        {
                            var existingRef = await _hourIntegrationReferenceRepository.GetSingle(x => x.HourId == hour.Id);
                            
                            if (existingRef != null)
                            {
                                // Update existing reference
                                existingRef.UniMicroId = createdJournalEntry.ID.ToString();
                                existingRef.UpdatedOn = DateTime.Now;
                                await _hourIntegrationReferenceRepository.Update(existingRef);
                            }
                            else
                            {
                                // Create new reference
                                var newRef = new HourIntegrationReference
                                {
                                    HourId = hour.Id,
                                    UniMicroId = createdJournalEntry.ID.ToString(),
                                    CreatedOn = DateTime.Now,
                                    UpdatedOn = DateTime.Now
                                };
                                await _hourIntegrationReferenceRepository.Add(newRef);
                            }
                            
                            _logger.LogInfo($"Hour {hour.Id} synced to UniMicro JournalEntry {createdJournalEntry.ID}");
                        }

                        _logger.LogInfo($"Successfully created JournalEntry {createdJournalEntry.ID} with {journalEntry.DraftLines.Count} lines, total: {totalAmount} NOK");
                        return createdJournalEntry;
                    }
                }

                throw new Exception("Failed to create journal entry in UniMicro");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error syncing hours to UniMicro: {ex.Message}");
                throw;
            }
        }

        #endregion Hours

        #region SupplierInvoice

        public async Task<string> GetSupplierInvoicePreview(int uniMicro_SupplierInvoiceId)
        {
            try
            {
                var domain = _authServices.GetDomain();
                var filePath = $"{_configuration["FilesStorageLocation"]}SupplierInvoicePreview/{domain}/";

                // Delete 2 days before created files
                CommonHelper.DeleteTempFiles(filePath, DateTime.Now.AddDays(-2), null, domain);

                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }

                // Get files for the supplier invoice
                var filesEndpoint = $"api/biz/files/supplierinvoice/{uniMicro_SupplierInvoiceId}/";
                var filesResponse = await MakeAPIRequest("GET", filesEndpoint, null);

                if (string.IsNullOrEmpty(filesResponse))
                {
                    throw new Exception($"No files found for supplier invoice {uniMicro_SupplierInvoiceId}");
                }

                // Deserialize response to list of file objects
                var files = JsonConvert.DeserializeObject<List<UniMicroFileResponse>>(filesResponse);
                
                if (files == null || files.Count == 0)
                {
                    throw new Exception($"No files found for supplier invoice {uniMicro_SupplierInvoiceId}");
                }

                // Take the first file
                var file = files[0];
                
                // Determine file extension based on ContentType or file name
                string fileExtension = ".pdf"; // default
                if (file.ContentType == "bis/billing:3.0" || 
                    (!string.IsNullOrEmpty(file.Name) && file.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)))
                {
                    fileExtension = ".xml";
                }
                else if (file.ContentType == "application/pdf" || 
                         (!string.IsNullOrEmpty(file.Name) && file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
                {
                    fileExtension = ".pdf";
                }

                // Get download URL
                var downloadEndpoint = $"api/biz/files/supplierinvoice/{uniMicro_SupplierInvoiceId}/{file.ID}?action=download";
                var downloadResponse = await MakeAPIRequest("GET", downloadEndpoint, null);

                if (string.IsNullOrEmpty(downloadResponse))
                {
                    throw new Exception($"Failed to get download URL for file {file.ID}");
                }

                // Download the file
                byte[] fileBytes;
                using (HttpClient httpClient = new HttpClient())
                {
                    fileBytes = await httpClient.GetByteArrayAsync(downloadResponse);
                }

                // If the file is XML, check for embedded PDF content
                if (fileExtension == ".xml")
                {
                    try
                    {
                        // Detect encoding - handle BOM and different encodings
                        string xmlContent;
                        
                        // Check for UTF-8 BOM
                        if (fileBytes.Length >= 3 && fileBytes[0] == 0xEF && fileBytes[1] == 0xBB && fileBytes[2] == 0xBF)
                        {
                            // UTF-8 with BOM - skip the BOM
                            xmlContent = System.Text.Encoding.UTF8.GetString(fileBytes, 3, fileBytes.Length - 3);
                        }
                        else if (fileBytes.Length >= 2 && fileBytes[0] == 0xFF && fileBytes[1] == 0xFE)
                        {
                            // UTF-16 LE BOM
                            xmlContent = System.Text.Encoding.Unicode.GetString(fileBytes, 2, fileBytes.Length - 2);
                        }
                        else if (fileBytes.Length >= 2 && fileBytes[0] == 0xFE && fileBytes[1] == 0xFF)
                        {
                            // UTF-16 BE BOM
                            xmlContent = System.Text.Encoding.BigEndianUnicode.GetString(fileBytes, 2, fileBytes.Length - 2);
                        }
                        else
                        {
                            // No BOM - try UTF-8
                            xmlContent = System.Text.Encoding.UTF8.GetString(fileBytes);
                        }
                        
                        // Trim whitespace and validate it looks like XML
                        xmlContent = xmlContent.Trim();
                        if (string.IsNullOrEmpty(xmlContent) || !xmlContent.StartsWith("<"))
                        {
                            _logger.LogWarn($"Downloaded content doesn't appear to be valid XML. Saving as-is.");
                        }
                        else
                        {
                            // Parse XML to check for embedded PDF
                            var xmlDoc = new System.Xml.XmlDocument();
                            xmlDoc.LoadXml(xmlContent);
                            
                            // Create namespace manager for the XML namespaces
                            var nsmgr = new System.Xml.XmlNamespaceManager(xmlDoc.NameTable);
                            nsmgr.AddNamespace("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
                            
                            // Look for EmbeddedDocumentBinaryObject with mimeCode="application/pdf"
                            var embeddedPdfNode = xmlDoc.SelectSingleNode("//cbc:EmbeddedDocumentBinaryObject[@mimeCode='application/pdf']", nsmgr);
                            
                            if (embeddedPdfNode != null)
                            {
                                // Extract base64 content and convert to bytes
                                string base64Content = embeddedPdfNode.InnerText;
                                fileBytes = Convert.FromBase64String(base64Content);
                                fileExtension = ".pdf"; // Change extension to PDF
                                
                                _logger.LogInfo($"Extracted embedded PDF from XML for supplier invoice {uniMicro_SupplierInvoiceId}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarn($"Could not extract embedded PDF from XML: {ex.Message}. Saving as XML.");
                    }
                }

                // Save the file to disk
                string fullFilePath = Path.Combine(filePath, $"{uniMicro_SupplierInvoiceId}{fileExtension}");
                await File.WriteAllBytesAsync(fullFilePath, fileBytes);
                
                _logger.LogInfo($"Successfully downloaded supplier invoice preview to: {fullFilePath}");

                return fullFilePath;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting supplier invoice preview for invoice {uniMicro_SupplierInvoiceId}: {ex.Message}");
                throw;
            }
        }

        #endregion SupplierInvoice
    }
}

// Response models for UniMicro file operations
public class UniMicroFileResponse
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string PermaLink { get; set; }
    public string StorageReference { get; set; }
    public string UploadSlot { get; set; }
    public string ContentType { get; set; }
    public string Md5 { get; set; }
    public int? Pages { get; set; }
    public long? Size { get; set; }
    public object FileTags { get; set; }
    public object EntityLinks { get; set; }
    public object OCRData { get; set; }
    public string encryptionID { get; set; }
    public int? StatusCode { get; set; }
    public object CustomValues { get; set; }
    public int ID { get; set; }
    public bool Deleted { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
}

public class UniMicroDownloadUrlResponse
{
    public string Url { get; set; }
}

