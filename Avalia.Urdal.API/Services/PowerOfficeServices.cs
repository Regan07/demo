using Avalia.Urdal.API.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GoApi.Core;
using GoApi.Party;
using GoApi;
using GoApi.Global;
using GoApi.Products;
using Avalia.Urdal.DAL.Models;
using GoApi.Common;
using GoApi.Invoices;
using Avalia.Urdal.API.Models;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.Interfaces;
using GoApi.JournalEntry;
using GoApi.Voucher;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Services
{
    public class PowerOfficeServices : IPowerOfficeServices
    {
        private readonly IPowerOfficeConfiguration _powerOfficeConfiguration;
        private readonly IDBRepository<DAL.Models.Product> _productManipulations;
        private readonly IDBRepository<DAL.Models.WorkType> _workTypeManipulations;
        /*private readonly IDBRepository<DAL.Models.ProductUnit> _unitManipulations;*/
        private readonly IDBRepository<Contact> _contactManipulations;
        private readonly IDBRepository<Invoice> _invoiceManipulations;
        private readonly IDBRepository<DAL.Models.Customer> _customerManipulations;
        private readonly IDBRepository<ContactAddress> _contactAddressManipulations;
        private readonly IConfiguration _configuration;
        private readonly IErrorTrackerService _errorTrackerService;
        private readonly ILoggerManager _logger;

        public PowerOfficeServices(IPowerOfficeConfiguration powerOfficeConfiguration,
            IDBRepository<DAL.Models.Product> productManipulations,
            IDBRepository<Contact> contactManipulations,
            IDBRepository<DAL.Models.Customer> customerManipulations,
            IDBRepository<ContactAddress> contactAddressManipulations,
            IDBRepository<Invoice> invoiceManipulations,
            IDBRepository<DAL.Models.WorkType> workTypeManipulations,
            IConfiguration configuration,
              IErrorTrackerService errorTrackerService,
              ILoggerManager logger
            )
        {
            _customerManipulations = customerManipulations;
            _powerOfficeConfiguration = powerOfficeConfiguration;
            _productManipulations = productManipulations;
            _contactManipulations = contactManipulations;
            _invoiceManipulations = invoiceManipulations;
            _contactAddressManipulations = contactAddressManipulations;
            _configuration = configuration;
            _workTypeManipulations = workTypeManipulations;
            _errorTrackerService = errorTrackerService;
            _logger = logger;

            //TestPO();
        }
        public bool IsPowerOffice_Active()//TODO we need to make this from DB or with best way
        {
            return _powerOfficeConfiguration.Has_PowerOffice;
        }
        public bool TestPO()
        {
            return Test().Result;
        }

        public string CreateCustomer(DAL.Models.Customer customer)
        {
            if (customer.IsSupplier != null && (bool)customer.IsSupplier)
            {
                return AddSupplier(customer).Result.Id.ToString();
            } else
            {
                return AddCustomer(customer).Result.Id.ToString();
            }
        }

        public string UpdateCustomer(DAL.Models.Customer customer)
        {
            if (customer.IsSupplier != null && (bool)customer.IsSupplier)
            {
                return UpdateSupplier(customer).Result.Id.ToString();
            } else
            {
                return UpdateContact(customer).Result.Id.ToString();
            }
        }

        public bool DeleteCustomer(DAL.Models.Customer customer)
        {
            if (customer.IsSupplier != null && (bool)customer.IsSupplier)
            {
                return DeleteSupplier(customer).Result;
            } else
            {
                return DeleteContact(customer).Result;
            }
        }

        public bool DeleteCustomers(List<DAL.Models.Customer> customers)
        {
           return DeleteContacts(customers).Result;
        }
           
        public bool ReadProducts()
        {
            return GetProducts().Result;
        }
        public bool checkProductNumberExist(string productnumber)
        {
            return checkProductNumberIsExist(productnumber).Result;
        }

        public GoApi.Products.Product CreateProduct(DAL.Models.Product product)
        {
            return AddNewProduct(product).Result;
        }

        public GoApi.Products.Product UpdateProduct(DAL.Models.Product product)
        {
            return EditProduct(product).Result;
        }

        public bool DeleteProduct(DAL.Models.Product product)
        {
            return RemoveProduct(product).Result;
        }

        public bool DeleteProducts(List<DAL.Models.Product> products)
        {
            return RemoveProducts(products).Result;
        }

        public OutgoingInvoice AddInvoice(Invoice invoice)
        {
            return CreateInvoice(invoice).Result;
        }

        public OutgoingInvoice UpdateInvoice(Invoice invoice)
        {
            return EditInovice(invoice).Result;
        }

        public bool DeleteInvoice(Invoice invoice)
        {
            return RemoveInvoice(invoice).Result;
        }

        public bool DeleteInvoices(List<Invoice> invoices)
        {
            return RemoveInvoices(invoices).Result;
        }

        public bool AddJournal(Invoice invoice, string reportContent)
        {
            return CreateAJournalEntry(invoice, reportContent).Result;
        }

        public bool AddOutgoingInvoiceVoucher(Invoice invoice, List<InvoiceItem> invoiceItems)
        {
            return CreateOutgoingInvoiceAndReverse(invoice, invoiceItems).Result;
        }

        public List<InvoiceItem> AddInvoiceItems(string invoiceId, List<InvoiceItem> invoiceItems)
        {
            return CreateInvoiceItem(invoiceId, invoiceItems).Result;
        }

        public bool DeleteInvoiceItem(Invoice invoice, long itemId)
        {
            return RemoveInvoiceItem(invoice, itemId).Result;
        }

        #region PrivateMethods

        private async Task<bool> Test()
        {
            if (_powerOfficeConfiguration.Has_PowerOffice)
            {
                var api = await Authenticate();
                var customerList = api.Customer.Get().ToList();
                return true;
            }
            else
            {
                return false;
            }
           
        }

        private async Task<Go> Authenticate()
        {
            var authorizationSettings = new AuthorizationSettings
            {
                ApplicationKey = _powerOfficeConfiguration.ApplicationKey,
                ClientKey = _powerOfficeConfiguration.ClientKey,
                TokenStore = new BasicTokenStore(@"my.tokenstore")
            };

            if(_powerOfficeConfiguration.Environment == Constants.PO_ENV_DEMO)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Demo;
            }
            else if(_powerOfficeConfiguration.Environment == Constants.PO_ENV_TEST)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Test;
            }
            else if(_powerOfficeConfiguration.Environment == Constants.PO_ENV_PRODUCTION)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Production;
            }

            var authorization = await Go.CreateAsync(authorizationSettings);
            return authorization;
        }
        #region ContactHandlers

        private async Task<GoApi.Party.Customer> AddCustomer(DAL.Models.Customer customer)
        {
            var api = await Authenticate();
            GoApi.Party.Customer _customer = mapCustomer(customer, null);
            return api.Customer.Save(_customer);
        }

        private async Task<GoApi.Party.Customer> UpdateContact(DAL.Models.Customer customerFromDb)
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            var getCustomer = customerList.FirstOrDefault(x => x.Id.ToString() == customerFromDb.External_Id);
            var updateCustomer = mapCustomer(customerFromDb, getCustomer);
            return api.Customer.Save(updateCustomer);
        }

        private async Task<bool> DeleteContact(DAL.Models.Customer customer)
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            GoApi.Party.Customer deleteCustomerObj = customerList.FirstOrDefault(x => x.Id.ToString() == customer.External_Id);
            if(deleteCustomerObj != null)
            {
                return api.Customer.Delete(deleteCustomerObj);
            }
            else
            {
                return false;
            }
        }

        private async Task<bool> DeleteContacts(List<DAL.Models.Customer> customers)
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            var supplierList = api.Supplier.Get().ToList();
            foreach (var customer in customers)
            {
                if (customer.IsSupplier != null && (bool)customer.IsSupplier)
                {
                    Supplier deleteCustomerObj = supplierList.FirstOrDefault(x => x.Id.ToString() == customer.External_Id);
                    if (deleteCustomerObj != null)
                    {
                        api.Supplier.Delete(deleteCustomerObj);
                    }
                } else
                {
                    GoApi.Party.Customer deleteCustomerObj = customerList.FirstOrDefault(x => x.Id.ToString() == customer.External_Id);
                    if (deleteCustomerObj != null)
                    {
                        api.Customer.Delete(deleteCustomerObj);
                    }
                }
                
            }
            return true;
        }

        private GoApi.Party.Customer mapCustomer(DAL.Models.Customer customerFromDb, GoApi.Party.Customer customer)
        {
            
            GoApi.Party.Customer _customer = customer != null ? customer : new GoApi.Party.Customer();
            _customer.Name = (customerFromDb.Name ?? "");
            var contactAddresses = _contactAddressManipulations.GetMultiple(x => x.Contact_Id == customerFromDb.Id);
            if (contactAddresses != null && contactAddresses.Count > 0)
            {
                int emailAddressType = _configuration.GetValue<int>("BesokAdddressType");
                int primaryAddessType = _configuration.GetValue<int>("PrimaryAddressType");
                var defaultAddress = contactAddresses.FirstOrDefault(x => x.Type == emailAddressType);
                if (defaultAddress != null)
                {
                    Address address = new Address();
                    address.Address1 = defaultAddress.Address1;
                    address.Address2 = defaultAddress.Address2;
                    address.City = defaultAddress.City;
                    address.ZipCode = defaultAddress.Post;
                    address.IsPrimary = true;
                    _customer.MailAddress = address;
                }
                var otherAddresses = contactAddresses.Where(x => x.Type == primaryAddessType).ToList();
                if (otherAddresses != null && otherAddresses.Count > 0)
                {
                    List<Address> addresses = new List<Address>();
                    foreach (var item in otherAddresses)
                    {
                        Address address = new Address();
                        address.Address1 = item.Address1;
                        address.Address2 = item.Address2;
                        address.City = item.City;
                        address.ZipCode = item.Post;
                        if (item.IsDefault != null && (bool)item.IsDefault)
                        {
                            address.IsPrimary = true;
                        }

                        addresses.Add(address);
                    }
                    _customer.StreetAddresses = addresses;
                }
            }

            _customer.WebsiteUrl = customerFromDb.Website;
            _customer.EmailAddress = customerFromDb.Email;
            _customer.InvoiceEmailAddress = customerFromDb.Email;
            _customer.PhoneNumber = customerFromDb.Phone;
            if (customerFromDb.Customer_Type != null && customerFromDb.Customer_Type == Constants.CUSTOMER_TYPE_PRIVATE.ToString())
            {
                _customer.IsPerson = true;
                _customer.FirstName = ""; // customerFromDb.FirstName ??
                string lastName = string.Empty;
                if (customerFromDb.Name.Contains(' '))
                {
                    lastName = customerFromDb.Name.Split(' ').Last().Trim();
                    _customer.FirstName = customerFromDb.Name.Split(lastName).FirstOrDefault().Trim();
                }
                else
                {
                    lastName = customerFromDb.Name;
                }
                _customer.LastName = ""; //customerFromDb.LastName ??
            }
            return _customer;
        }
        #endregion ContactHandlers

        #region SupplierHandlers
        private async Task<GoApi.Party.Supplier> AddSupplier(DAL.Models.Customer customer)
        {
            var api = await Authenticate();
            Supplier _supplier = mapSupplier(customer, null);
            return api.Supplier.Save(_supplier);
        }

        private async Task<GoApi.Party.Supplier> UpdateSupplier(DAL.Models.Customer customerFromDb)
        {
            var api = await Authenticate();
            var supplierList = api.Supplier.Get().ToList();
            var getSupplier = supplierList.FirstOrDefault(x => x.Id.ToString() == customerFromDb.External_Id);
            var updateCustomer = mapSupplier(customerFromDb, getSupplier);
            return api.Supplier.Save(updateCustomer);
        }

        private async Task<bool> DeleteSupplier(DAL.Models.Customer customer)
        {
            var api = await Authenticate();
            var supplierList = api.Supplier.Get().ToList();
            GoApi.Party.Supplier deleteSupplierObj = supplierList.FirstOrDefault(x => x.Id.ToString() == customer.External_Id);
            if (deleteSupplierObj != null)
            {
                return api.Supplier.Delete(deleteSupplierObj);
            }
            else
            {
                return false;
            }
        }

        private Supplier mapSupplier(DAL.Models.Customer supplierFromDb, Supplier supplier)
        {
            Supplier _supplier = supplier != null ? supplier : new Supplier();
            _supplier.Name = (supplierFromDb.Name ?? "");
            var contactAddresses = _contactAddressManipulations.GetMultiple(x => x.Contact_Id == supplierFromDb.Id);
            if(contactAddresses != null && contactAddresses.Count > 0)
            {
                int emailAddressType = _configuration.GetValue<int>("BesokAdddressType");
                int primaryAddessType = _configuration.GetValue<int>("PrimaryAddressType");
                var defaultAddress = contactAddresses.FirstOrDefault(x => x.Type == emailAddressType);
                if(defaultAddress != null)
                {
                    Address address = new Address();
                    address.Address1 = defaultAddress.Address1;
                    address.Address2 = defaultAddress.Address2;
                    address.City = defaultAddress.City;
                    address.ZipCode = defaultAddress.Post;
                    address.IsPrimary = true;
                    _supplier.MailAddress = address;
                }
                var otherAddresses = contactAddresses.Where(x => x.Type == primaryAddessType).ToList();
                if(otherAddresses != null && otherAddresses.Count > 0)
                {
                    List<Address> addresses = new List<Address>();
                    foreach (var item in otherAddresses)
                    {
                        Address address = new Address();
                        address.Address1 = item.Address1;
                        address.Address2 = item.Address2;
                        address.City = item.City;
                        address.ZipCode = item.Post;
                        if(item.IsDefault != null && (bool)item.IsDefault)
                        {
                            address.IsPrimary = true;
                        }
                        
                        addresses.Add(address);
                    }
                    _supplier.StreetAddresses = addresses;
                }
            }

            _supplier.WebsiteUrl = supplierFromDb.Website;
            _supplier.EmailAddress = supplierFromDb.Email;
            _supplier.PhoneNumber = supplierFromDb.Phone;
            if(supplierFromDb.Customer_Type != null && supplierFromDb.Customer_Type == Constants.CUSTOMER_TYPE_PRIVATE.ToString())
            {
                _supplier.IsPerson = true;
                _supplier.FirstName = ""; // customerFromDb.FirstName ??
                string lastName = string.Empty;
                if (supplierFromDb.Name.Contains(' '))
                {
                    lastName = supplierFromDb.Name.Split(' ').Last().Trim();
                    _supplier.FirstName = supplierFromDb.Name.Split(lastName).FirstOrDefault().Trim();
                }
                else
                {
                    lastName = supplierFromDb.Name;
                }
                _supplier.LastName = ""; //customerFromDb.LastName ??
            }
            return _supplier;
        }
        #endregion SupplierHandlers

        #region InvoiceHandlers
        private async Task<OutgoingInvoice> CreateInvoice(Invoice invoice)//, OutgoingInvoiceStatus status
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            OutgoingInvoice outgoingInvoice = new OutgoingInvoice();
            outgoingInvoice.Status = GetOutgoingInvoiceStatus(invoice.Status);
            var contactObj = _customerManipulations.GetSingle(x => x.Id == invoice.Customer_Id); // contactId changed into customerId
            if (contactObj != null)
            {
                var customerObj = customerList.FirstOrDefault(x => x.Id.ToString() == contactObj.External_Id);
                if (customerObj != null)
                {
                    var customerCode = customerObj.Code;
                    outgoingInvoice.CustomerCode = customerCode ?? 0;
                    outgoingInvoice.OrderDate = DateTime.Now;
                }
            }
            else
            {
                throw new Exception("No Customer found!");
            }
           return api.OutgoingInvoice.Save(outgoingInvoice);
        }

        private async Task<OutgoingInvoice> EditInovice(Invoice invoice)
        {
            var api = await Authenticate();
            var getInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
            getInvoice.Status = GetOutgoingInvoiceStatus(invoice.Status);
            getInvoice.PaymentTerms = invoice.Payment_Term != null ? invoice.Payment_Term : getInvoice.PaymentTerms;
            var contactObj = _customerManipulations.GetSingle(x => x.Id == invoice.Customer_Id);  // contactId changed into customerId
            if (contactObj != null)
            {
                var customerList = api.Customer.Get().ToList();
                var customerObj = customerList.FirstOrDefault(x => x.Id.ToString() == contactObj.External_Id);
                if (customerObj != null)
                {
                    var customerCode = customerObj.Code;
                    getInvoice.CustomerCode = customerCode ?? 0;
                }
            }
            return api.OutgoingInvoice.Save(getInvoice);
        }

        private async Task<bool> RemoveInvoice(Invoice invoice)
        {
            var api = await Authenticate();
            OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
            if(outgoingInvoice != null)
            {
                return api.OutgoingInvoice.Delete(outgoingInvoice);
            }
            else
            {
                return false;
            }
        }

        private async Task<bool> RemoveInvoices(List<Invoice> invoices)
        {
            var api = await Authenticate();
            foreach (var invoice in invoices)
            {
                OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
                if (outgoingInvoice != null)
                {
                    api.OutgoingInvoice.Delete(outgoingInvoice);
                }
            }
            return true;
        }
        #endregion InvoiceHandlers

        #region InvoiceItemsHandlers
        private async Task<List<InvoiceItem>> CreateInvoiceItem(string invoiceId, List<InvoiceItem> items)
        {
            var api = await Authenticate();
            OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoiceId));

            if (items != null && items.Count > 0 && outgoingInvoice != null)
            {
                var products = _productManipulations.GetAll();
                var powerOfficeProducts = api.Product.Get().ToList();
                int itemIndex = 0;
                if(outgoingInvoice.OutgoingInvoiceLines != null)
                {
                    itemIndex = outgoingInvoice.OutgoingInvoiceLines.Count;
                }
                foreach (var item in items)
                {
                    
                    if (item.External_Id == null)
                    {
                        OutgoingInvoiceLine invoiceItem = new OutgoingInvoiceLine();
                        
                        var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
                        if (productObj != null)
                        {
                            var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == productObj.External_Id);
                            if (powerOfficeProductObj != null)
                            {
                                invoiceItem.ProductCode = powerOfficeProductObj.Code; 
                                invoiceItem.Description = item.Description;
                                invoiceItem.LineType = VoucherLineType.Normal;
                            }
                        }
                        else if(!string.IsNullOrEmpty(item.Description))
                        {
                            invoiceItem.Description = item.Description;
                            invoiceItem.LineType = VoucherLineType.Text;
                        }
                        
                        invoiceItem.UnitPrice = item.Base_Price != null ? (decimal)item.Base_Price : 0; // Price Changed into Base_Price
                        invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                        invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount/100 : 0;
                                
                        outgoingInvoice.OutgoingInvoiceLines.Add(invoiceItem);
                        outgoingInvoice = api.OutgoingInvoice.Save(outgoingInvoice);
                        itemIndex++;
                        //set external id to item
                        item.External_Id = ((int)outgoingInvoice.OutgoingInvoiceLines[itemIndex - 1].Id).ToString(); // converted into string to avoid issues
                    }
                    else
                    {
                        OutgoingInvoiceLine invoiceItem = outgoingInvoice.OutgoingInvoiceLines.FirstOrDefault(x => x.Id.ToString() == item.External_Id); // ToString Method
                        if (invoiceItem != null)
                        {
                            var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
                            if (productObj != null)
                            {
                                var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == productObj.External_Id);
                                if (powerOfficeProductObj != null)
                                {
                                    invoiceItem.LineType = VoucherLineType.Normal;
                                    invoiceItem.ProductCode = powerOfficeProductObj.Code;
                                    invoiceItem.Description = item.Description;
                                }
                            }
                            else if(!string.IsNullOrEmpty(item.Description))
                            {
                                invoiceItem.Description = item.Description;
                                invoiceItem.LineType = VoucherLineType.Text;
                            }
                            invoiceItem.UnitPrice = item.Price != null ? (decimal)item.Price : 0;
                            invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                            invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount/100 : 0;
                        }
                        else
                        {
                            invoiceItem = new OutgoingInvoiceLine();
                            
                            var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
                            if (productObj != null)
                            {
                                var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == productObj.External_Id);
                                if (powerOfficeProductObj != null)
                                {
                                    invoiceItem.ProductCode = powerOfficeProductObj.Code;
                                    invoiceItem.Description = item.Description;
                                    invoiceItem.LineType = VoucherLineType.Normal;
                                }
                            }
                            else if(!string.IsNullOrEmpty(item.Description))
                            {
                                invoiceItem.Description = item.Description;
                                invoiceItem.LineType = VoucherLineType.Text;
                            }
                            invoiceItem.UnitPrice = item.Price != null ? (decimal)item.Price : 0;
                            invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                            invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount/100 : 0;
                            outgoingInvoice.OutgoingInvoiceLines.Add(invoiceItem);
                            outgoingInvoice = api.OutgoingInvoice.Save(outgoingInvoice);
                            itemIndex++;

                            //set external id to item
                            item.External_Id = ((int)outgoingInvoice.OutgoingInvoiceLines[itemIndex - 1].Id).ToString();
                        }
                    }
                }
            }
            outgoingInvoice =  api.OutgoingInvoice.Save(outgoingInvoice);

            return items;
        }

        private async Task<bool> RemoveInvoiceItem(Invoice invoice, long itemId)
        {
            var api = await Authenticate();
            OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
            if(outgoingInvoice != null)
            {
                var item = outgoingInvoice.OutgoingInvoiceLines.FirstOrDefault(x => x.Id == itemId);
                if(item != null)
                {
                    outgoingInvoice.OutgoingInvoiceLines.Remove(item);
                }
            }
            api.OutgoingInvoice.Save(outgoingInvoice);
            return true;
        }
        #endregion InvoiceItemsHandlers


        #region JournalHandlers

        private async Task<bool> CreateOutgoingInvoiceAndReverse(Invoice invoiceObj, List<InvoiceItem> invoiceItems)
        {

            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            var vouchers = api.Voucher.OutgoingInvoice.Get().ToList();
            OutgoingInvoiceVoucher outgoingInvoice = new OutgoingInvoiceVoucher();
            var contactObj = _customerManipulations.GetSingle(x => x.Id == invoiceObj.Customer_Id); // contactId changed into customerId
            if (contactObj != null)
            {
                var customerObj = customerList.FirstOrDefault(x => x.Id.ToString() == contactObj.External_Id);
                if (customerObj != null)
                {
                    var customerCode = customerObj.Code;
                    _logger.LogInfo("Code from PO = " + JsonConvert.SerializeObject(customerObj ));
                    outgoingInvoice.CustomerCode = customerCode ?? 0;
                    outgoingInvoice.ContractNo = customerObj.PhoneNumber;
                }
                else
                {
                    throw new Exception($"The customer is not found on PO! External id = {invoiceObj.External_Id}");
                }
            }
            else
            {
                throw new Exception("No Customer found!");
            }
            outgoingInvoice.CurrencyRate = 0;
            outgoingInvoice.CurrencyCode = "NOK";
            outgoingInvoice.InvoiceNo = invoiceObj.Number ?? 0;
            outgoingInvoice.DueDate = invoiceObj.Due_Date;
            outgoingInvoice.DepartmentCode = "20";
            outgoingInvoice.VoucherDate = DateTime.Today;
            outgoingInvoice.Lines = new List<OutgoingInvoiceVoucherLine>();
            var lines = new List<OutgoingInvoiceVoucherLine>();
            if (invoiceItems != null && invoiceItems.Count > 0 && outgoingInvoice != null)
            {
               // var products = _productManipulations.GetAll();
                var powerOfficeProducts = api.Product.Get().ToList();
                int itemIndex = 0;
                if (outgoingInvoice.Lines != null)
                {
                    itemIndex = outgoingInvoice.Lines.Count();
                }

                foreach (var item in invoiceItems)
                {

                    if (item.External_Id == null)
                    {
                        OutgoingInvoiceVoucherLine invoiceItem = new OutgoingInvoiceVoucherLine();

                        string External_Id = GetExternal_Id(item.Product_Id);
                        if (!string.IsNullOrEmpty(External_Id))
                        {
                            var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == External_Id);
                            if (powerOfficeProductObj != null)
                            {
                                invoiceItem.ProductCode = powerOfficeProductObj.Code;
                                invoiceItem.Description = item.Description;
                            }
                        }
                        else if (!string.IsNullOrEmpty(item.Description))
                        {
                            invoiceItem.Description = item.Description;
                        }
                        invoiceItem.UnitCostPrice = item.Base_Price != null ? (decimal)item.Base_Price : 0;
                        invoiceItem.Amount = item.Price ?? 0;// Price Changed into Base_Price
                        invoiceItem.Quantity = item.Qty != null ? (decimal) item.Qty : 0;
                        invoiceItem.DiscountPercent = item.Discount != null ? (decimal) item.Discount / 100 : 0;
                        invoiceItem.AccountCode = 3900;//
                        invoiceItem.VatCode = "3";

                        lines.Add(invoiceItem);
                        itemIndex++;
                    }
                    else
                    {
                        OutgoingInvoiceVoucherLine invoiceItem = outgoingInvoice.Lines.FirstOrDefault(x => x.Id.ToString() == item.External_Id); // ToString Method
                        if (invoiceItem != null)
                        {
                            string External_Id = GetExternal_Id(item.Product_Id);
                            if (!string.IsNullOrEmpty(External_Id))
                            {
                                var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == External_Id);
                                if (powerOfficeProductObj != null)
                                {
                                    invoiceItem.ProductCode = powerOfficeProductObj.Code;
                                    invoiceItem.Description = item.Description;
                                }
                            }
                            else if (!string.IsNullOrEmpty(item.Description))
                            {
                                invoiceItem.Description = item.Description;
                            }
                            invoiceItem.UnitCostPrice = item.Base_Price != null ? (decimal)item.Base_Price : 0;
                            invoiceItem.Amount = item.Price != null ? (decimal)item.Price : 0;
                            invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                            invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount / 100 : 0;
                        }
                        else
                        {
                            invoiceItem = new OutgoingInvoiceVoucherLine();

                            string External_Id = GetExternal_Id(item.Product_Id);
                            if (!string.IsNullOrEmpty(External_Id))
                            {
                                var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == External_Id);
                                if (powerOfficeProductObj != null)
                                {
                                    invoiceItem.ProductCode = powerOfficeProductObj.Code;
                                    invoiceItem.Description = item.Description;
                                }
                            }
                            else if (!string.IsNullOrEmpty(item.Description))
                            {
                                invoiceItem.Description = item.Description;
                            }
                            invoiceItem.UnitCostPrice = item.Base_Price != null ? (decimal)item.Base_Price : 0;
                            invoiceItem.Amount = item.Price != null ? (decimal)item.Price : 0;
                            invoiceItem.Quantity = item.Qty != null ? (decimal) item.Qty : 0;
                            invoiceItem.DiscountPercent = item.Discount != null ? (decimal) item.Discount / 100 : 0;
                            invoiceItem.AccountCode = 3900;// // AccountCode and Vat code are required field by 
                            invoiceItem.VatCode = "3";
                            lines.Add(invoiceItem);
                            itemIndex++;
                        }
                    }
                }
            }
            /*var apiOutgoingInvoice = new OutgoingInvoiceVoucher
            {
                CurrencyCode = "NOK",
                DueDate = DateTime.Today.AddDays(14),
                CustomerCode = 10013,
                InvoiceNo = new Random().Next(1, Int32.MaxValue),
                DepartmentCode = "123",
                ProjectCode = "122",
                VoucherDate = DateTime.Today,
                Cid = "1100123000017",
                PurchaseOrderNo = "Purchase",
                ContractNo = "Contract",
                DeliveryTerm = "CFR",
                CustomerReference = "Klaus",
                DeliveryDate = DateTime.Today.AddDays(1),
                OurReferenceEmployeeCode = 12,
                Lines = new List<OutgoingInvoiceVoucherLine>
                {
                    new OutgoingInvoiceVoucherLine
                    {
                        AccountCode = 3000,
                        Amount = 50000,
                        DepartmentCode = null,
                        ProjectCode = null,
                        ProductCode = "1234",
                        Description = "Med mva",
                        VatCode = "3",
                        Quantity = 1
                    }
                }
            };*/
            outgoingInvoice.Lines = lines;
            var invoicenNew = api.Voucher.OutgoingInvoice.Save(outgoingInvoice);

            invoiceObj.External_Id = invoicenNew.Id.ToString(); // converted into string to avoid issues

            if (_configuration["AppMode"] == "1")
            {
                string jsonObject = Newtonsoft.Json.JsonConvert.SerializeObject(outgoingInvoice);
               _errorTrackerService.LogError(Newtonsoft.Json.JsonConvert.SerializeObject(outgoingInvoice), "Payload for " + invoiceObj.Number.ToString()+" invoice", ErrorPriority.Log);
            }
            // invoicenNew = api.Voucher.OutgoingInvoice.Get(invoicenNew.Id.Value);
            // Console.WriteLine($"Is invoice reversed after reverse ? {invoicenNew.IsReversed}");

            return true;

        }
        private string GetExternal_Id(int? Id)
        {
            
            string External_Id = string.Empty;
            try
            {
                if (Id == null)
                {
                    return null;
                }
                var productObj = _productManipulations.GetById((int)Id);
                if (productObj != null)
                {
                    External_Id = productObj.External_Id;
                }
                if (string.IsNullOrEmpty(External_Id))
                {
                    var workItem = _workTypeManipulations.GetById((int)Id);
                    if (workItem != null)
                    {
                        External_Id = workItem.External_Id;
                    }
                }

                return External_Id;

            }
            catch  
            {

                return External_Id;
            }
        }
        private async Task<bool> CreateAJournalEntry(Invoice invoice, string reportContent)
            {
                var api = await Authenticate();
                var supplierList = api.Supplier.Get().ToList();
            
                JournalEntryVoucher journalEntry = new JournalEntryVoucher();
                var fileName = "Faktura";
                decimal grandTotal = 0;
                if (invoice.Type == Constants.INVOICE_TYPE_INVOICE)
                {
                    journalEntry.InvoiceNo = invoice.Number.ToString();
                    journalEntry.VoucherType = JournalEntryVoucherType.SupplierInvoice;
                    grandTotal = ((invoice.Grand_Total ?? 0) + (invoice.Rounding_Value ?? 0));
                } else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE)
                {
                    journalEntry.CreditNoteNo = invoice.Number.ToString();
                    journalEntry.VoucherType = JournalEntryVoucherType.SupplierCreditNote;
                    fileName = "Kreditnota";
                    grandTotal = Math.Abs(((invoice.Grand_Total ?? 0) + (invoice.Rounding_Value ?? 0)));
                }
                journalEntry.CurrencyCode = "NOK";
                journalEntry.DueDate = invoice.Due_Date;
                var contactObj = _customerManipulations.GetSingle(x => x.Id == invoice.Customer_Id); // contactId changed into customerId
                if (contactObj != null)
                {
                    var supplierObj = supplierList.FirstOrDefault(x => x.Id.ToString() == contactObj.External_Id);
                    if (supplierObj != null)
                    {
                        var supplierCode = supplierObj.Code;
                        journalEntry.SupplierCode = supplierCode ?? 0;
                    }
                }
                journalEntry.TotalAmount = grandTotal;
                journalEntry.VoucherDate = DateTime.Now;
                var vat = invoice.Grand_Total + invoice.Rounding_Value - invoice.Total_Sum;
                string vatCode = string.Empty;
                if (vat > 0)
                {
                    vatCode = vat.Value.ToString();
                }
                journalEntry.File = new JournalEntryFile { Base64EncodedData = reportContent, FileName = $"{fileName}_{invoice.Number}.pdf", FileType = JournalEntryFileType.Pdf };
                var voucherLines = new List<JournalEntryVoucherLine>();
                voucherLines.Add(new JournalEntryVoucherLine { Date = DateTime.Now, DebitAccountCode = 1500, CreditAccountCode = 3000, Amount = grandTotal, DebitVatCode = "0", CreditVatCode = "3" });
                journalEntry.VoucherLines = voucherLines;
                api.JournalEntryVoucher.Save(journalEntry);
                return true;
            }
        #endregion JournalHandlers



        #region ProductHandlers
        private async Task<bool> GetProducts()
        {
            var api = await Authenticate();
            var productList = api.Product.Get().ToList();
            return true;
        }

        private async Task<bool> checkProductNumberIsExist(string productnumber)
        {
            var api = await Authenticate();
            var productList = api.Product.Get().ToList().FirstOrDefault(x => x.Code == productnumber);
            if (productList == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task<GoApi.Products.Product> AddNewProduct(DAL.Models.Product product)
        {
            var api = await Authenticate();
            GoApi.Products.Product _product = mapProduct(product, null);
            return api.Product.Save(_product);
        }

        private async Task<bool> RemoveProduct(DAL.Models.Product product)
        {
            var api = await Authenticate();
            var productList = api.Product.Get().ToList();
            var getProduct = productList.FirstOrDefault(x => x.Id.ToString() == product.External_Id);
            if(getProduct != null)
            {
                return api.Product.Delete(getProduct);
            }
            else
            {
                return false;
            }
        }

        private async Task<bool> RemoveProducts(List<DAL.Models.Product> products)
        {
            var api = await Authenticate();
            var productList = api.Product.Get().ToList();
            foreach (var product in products)
            {
                var getProduct = productList.FirstOrDefault(x => x.Id.ToString() == product.External_Id);
                if(getProduct != null)
                {
                    api.Product.Delete(getProduct);
                }
                
            }
            return true;
        }

        private async Task<GoApi.Products.Product> EditProduct(DAL.Models.Product product)
        {
            var api = await Authenticate();
            var productList = api.Product.Get().ToList();
            var getProduct = productList.FirstOrDefault(x => x.Id.ToString() == product.External_Id);
            var updateProduct = mapProduct(product, getProduct);
            return api.Product.Save(updateProduct);
        }

        private GoApi.Products.Product mapProduct(DAL.Models.Product product, GoApi.Products.Product poProduct)
        {
            GoApi.Products.Product _product = poProduct != null ? poProduct : new GoApi.Products.Product();
            _product.Name = product.Name;
            /*_product.Unit = */
            _product.Code = product.Number;
            _product.CostPrice = product.NetPrice != null ? (decimal)product.NetPrice : 0;
            _product.SalesPrice = product.SalePrice != null ? (decimal)product.SalePrice : 0;
            _product.Description = product.Description;
            return _product;
        }
        #endregion ProductHandlers

        private OutgoingInvoiceStatus GetOutgoingInvoiceStatus(string invoiceStatus)
        {
            OutgoingInvoiceStatus status = new OutgoingInvoiceStatus();
            switch (invoiceStatus)
            {
                case "draft":
                    status = OutgoingInvoiceStatus.Draft;
                    break;
                case "approved":
                    status = OutgoingInvoiceStatus.Approved;
                    break;
                case "sent":
                    status = OutgoingInvoiceStatus.Sent;
                    break;
                case "paid":
                    status = OutgoingInvoiceStatus.Paid;
                    break;
                default:
                    status = OutgoingInvoiceStatus.Draft;
                    break;
            }
            return status;
        }
        #endregion PrivateMethods
    }
}
