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

namespace Avalia.Urdal.API.Services
{
    public class PowerOfficeServices : IPowerOfficeServices
    {
        private readonly IPowerOfficeConfiguration _powerOfficeConfiguration;
        private readonly IDBRepository<DAL.Models.Product> _productManipulations;
        private readonly IDBRepository<DAL.Models.ProductUnit> _unitManipulations;
        private readonly IDBRepository<Contact> _contactManipulations;
        private readonly IDBRepository<DAL.Models.Customer> _customerManipulations;
        private readonly IDBRepository<ContactAddress> _contactAddressManipulations;
        private readonly IConfiguration _configuration;
        public PowerOfficeServices(IPowerOfficeConfiguration powerOfficeConfiguration,
            IDBRepository<DAL.Models.Product> productManipulations,
            IDBRepository<Contact> contactManipulations,
            IDBRepository<DAL.Models.Customer> customerManipulations,
            IDBRepository<ContactAddress> contactAddressManipulations,
            IConfiguration configuration)
        {
            _customerManipulations = customerManipulations;
            _powerOfficeConfiguration = powerOfficeConfiguration;
            _productManipulations = productManipulations;
            _contactManipulations = contactManipulations;
            _contactAddressManipulations = contactAddressManipulations;
            _configuration = configuration;
        }

        public bool TestPO()
        {
            return Test().Result;
        }

        public GoApi.Party.Customer CreateCustomer(Contact contact)
        {
            return AddContact(contact).Result;
        }

        public GoApi.Party.Customer UpdateCustomer(Contact contact)
        {
            return UpdateContact(contact).Result;
        }

        public bool DeleteCustomer(Contact contact)
        {
            return DeleteContact(contact).Result;
        }

        public bool DeleteCustomers(List<Contact> contacts)
        {
            return DeleteContacts(contacts).Result;
        }
           
        public bool ReadProducts()
        {
            return GetProducts().Result;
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
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            return true;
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

        private async Task<GoApi.Party.Customer> AddContact(Contact contact)
        {
            var api = await Authenticate();
            GoApi.Party.Customer customer = mapCustomer(contact, null);
            return api.Customer.Save(customer);
        }

        private async Task<GoApi.Party.Customer> UpdateContact(Contact contact)
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            var getCustomer = customerList.FirstOrDefault(x => x.Id.ToString() == contact.External_Id);
            var updateCustomer = mapCustomer(contact, getCustomer);
            return api.Customer.Save(updateCustomer);
        }

        private async Task<bool> DeleteContact(Contact contact)
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            GoApi.Party.Customer deleteCustomerObj = customerList.FirstOrDefault(x => x.Id.ToString() == contact.External_Id);
            if(deleteCustomerObj != null)
            {
                return api.Customer.Delete(deleteCustomerObj);
            }
            else
            {
                return false;
            }
        }

        private async Task<bool> DeleteContacts(List<Contact> contacts)
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            foreach (var contact in contacts)
            {
                GoApi.Party.Customer deleteCustomerObj = customerList.FirstOrDefault(x => x.Id.ToString() == contact.External_Id);
                if (deleteCustomerObj != null)
                {
                    api.Customer.Delete(deleteCustomerObj);
                }
            }
            return true;
        }

        private GoApi.Party.Customer mapCustomer(Contact contact, GoApi.Party.Customer customer)
        {
            GoApi.Party.Customer _customer = customer != null ? customer : new GoApi.Party.Customer();
            _customer.Name = (contact.FirstName ?? "") + " " + (contact.LastName ?? "");
            var contactAddresses = _contactAddressManipulations.GetMultiple(x => x.Contact_Id == contact.Id);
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
                    _customer.MailAddress = address;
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
                    _customer.StreetAddresses = addresses;
                }
            }
            
            _customer.WebsiteUrl = contact.Web;
            _customer.EmailAddress = contact.Email;
            _customer.InvoiceEmailAddress = contact.Email;
            _customer.PhoneNumber = contact.MobilePhone;
            if(contact.Customer_Type != null && contact.Customer_Type == Constants.CUSTOMER_TYPE_PRIVATE)
            {
                _customer.IsPerson = true;
                _customer.FirstName = contact.FirstName ?? "";
                string lastName = string.Empty;
                /*if(contact.Name.Contains(' '))
                {
                    lastName = contact.Name.Split(' ').Last().Trim();
                    _customer.FirstName = contact.Name.Split(lastName).FirstOrDefault().Trim();
                }
                else
                {
                    lastName = contact.Name;
                }*/
                _customer.LastName = contact.LastName ?? "";
            }
            return _customer;
        }
        #endregion ContactHandlers

        #region InvoiceHandlers
        private async Task<OutgoingInvoice> CreateInvoice(Invoice invoice)//, OutgoingInvoiceStatus status
        {
            var api = await Authenticate();
            var customerList = api.Customer.Get().ToList();
            OutgoingInvoice outgoingInvoice = new OutgoingInvoice();
            outgoingInvoice.Status = GetOutgoingInvoiceStatus(invoice.Status);
            var contactObj = _contactManipulations.GetSingle(x => x.Id == invoice.Customer_Id); // contactId changed into customerId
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
                throw new Exception("No contact found!");
            }

            return api.OutgoingInvoice.Save(outgoingInvoice);
        }

        private async Task<OutgoingInvoice> EditInovice(Invoice invoice)
        {
            var api = await Authenticate();
            var getInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
            getInvoice.Status = GetOutgoingInvoiceStatus(invoice.Status);
            var contactObj = _contactManipulations.GetSingle(x => x.Id == invoice.Customer_Id);  // contactId changed into customerId // contact manipulation changed into customer manipulation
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
                        
                        invoiceItem.UnitPrice = item.Price != null ? (decimal)item.Price : 0;
                        invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                        invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount/100 : 0;
                                
                        outgoingInvoice.OutgoingInvoiceLines.Add(invoiceItem);
                        outgoingInvoice = api.OutgoingInvoice.Save(outgoingInvoice);
                        itemIndex++;
                        //set external id to item
                        //item.External_Id = (int)outgoingInvoice.OutgoingInvoiceLines[itemIndex - 1].Id;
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
                            //item.External_Id = (int)outgoingInvoice.OutgoingInvoiceLines[itemIndex - 1].Id;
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

        #region ProductHandlers
        private async Task<bool> GetProducts()
        {
            var api = await Authenticate();
            var productList = api.Product.Get().ToList();
            return true;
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
