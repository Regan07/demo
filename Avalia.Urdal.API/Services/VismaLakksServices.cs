using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Services
{
    public class VismaLakksServices : IVismaLakksServices
    {
        private readonly IDBRepository<VismaLakksApiConfiguration> _vismaLakksConfigRepo;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<CurrencyList> _currencyRepository;
        private readonly ILoggerManager _logger;
        public VismaLakksServices(
           IDBRepository<VismaLakksApiConfiguration> vismaLakksConfigRepo,
           IDBRepository<Customer> customerRepository,
           IDBRepository<Contact> contactRepository,
           IDBRepository<User> userRepository,
           IDBRepository<CurrencyList> currencyRepository,
           IDBRepository<Product> productRepository,
           IDBRepository<Order> orderRepository,
           IDBRepository<OrderOverview> orderOverviewRepository,
           IAuthServices authServices,
           ILoggerManager logger)
        {
            _vismaLakksConfigRepo = vismaLakksConfigRepo;
            _customerRepository = customerRepository;
            _contactRepository = contactRepository;
            _userRepository = userRepository;
            _currencyRepository = currencyRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _logger = logger;
        }

        // Documentation link 
        // https://crm.lakkspesialisten.no/swagger/

        public async Task<VismaLakksContact> SyncContact(Contact contact)
        {
            var vismaConfig = await getVismaLakksConfiguration();
            VismaLakksContact lakksContact = new VismaLakksContact();

            if (contact.Customer_Id > 0)
            {
                var customerObj = await _customerRepository.GetById(contact.Customer_Id);
                if (customerObj != null && customerObj.VismaBusiness_Associate_Id != null && customerObj.VismaBusiness_Associate_Id > 0)
                {
                    lakksContact.ContactFor = customerObj.VismaBusiness_Associate_Id;
                    
                    var nameProps = new List<string>() { contact.FirstName, contact.LastName };
                    lakksContact.Name = string.Join(" ", nameProps.Where(x => !string.IsNullOrEmpty(x)));
            
                    lakksContact.EmailAddress = contact.Email;
                    lakksContact.Title = contact.Title;

                    lakksContact.MobilePhone = contact.Title;
                    lakksContact.Phone = contact.Telephone;
                    
                    var url = "api/Contact";
                    var method = "POST";
                    if (!string.IsNullOrEmpty(contact.VismaBusiness_Id)) // Associate number
                    {
                        url = $"{url}/{contact.VismaBusiness_Id}";
                        method = "PUT";
                    }

                    var responseString = MakeAPIRequest(vismaConfig, method, url, lakksContact).Result;
                    var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksContact>>(responseString);

                    if (response.Item != null && response.Item.Any())
                    {
                        var vismaOrder = response.Item[0];
                        return vismaOrder;
                    }
                }
            }

            return lakksContact;
        }


        public async Task<VismaLakksOrder> SyncOrder(Order order)
        {
            var vismaConfig = await getVismaLakksConfiguration();
            VismaLakksOrder lakksOrder = new VismaLakksOrder();

            if (order.CustomerId != 0)
            {
                // Get the customer vismaid from digitool and map it with Visma
                var orderCustomer = await _customerRepository.GetSingle(x => x.Id == order.CustomerId && !string.IsNullOrEmpty(x.VismaBusiness_Id));
                if (orderCustomer != null)
                {
                    lakksOrder.CustomerNo = CommonHelper.ParseStringToInt(orderCustomer.VismaBusiness_Id);
                    lakksOrder.CustomerName = orderCustomer.Name;

                } else
                {
                    throw new Exception("VismaBusiness customer doesn't exists!");
                }
            } else
            {
                throw new Exception("Customer doesn't exists!");
            }

            if (order.InvoiceTo != 0)
            {
                // Get the invoice customer vismaid from digitool and map it with Visma
                var orderInvoiceCustomer = await _customerRepository.GetSingle(x => x.Id == order.InvoiceTo && !string.IsNullOrEmpty(x.VismaBusiness_Id));
                if (orderInvoiceCustomer != null)
                {
                    lakksOrder.InvoiceCustomerNo = CommonHelper.ParseStringToInt(orderInvoiceCustomer.VismaBusiness_Id);

                }
            }

            if (order.Responsible_Id != null)
            {
                // Get the user vismaid from digitool and map it with Visma
                var orderResponsible = await _userRepository.GetSingle(x => x.Id == order.Responsible_Id && !string.IsNullOrEmpty(x.VismaBusiness_Id));
                if (orderResponsible != null)
                {
                    lakksOrder.EmployeeNo = CommonHelper.ParseStringToInt(orderResponsible.VismaBusiness_Id);
                }
            }

            if (order.Contact_Id != null)
            {
                // Get the contact vismaid from digitool and map it with Visma
                var orderContact = await _contactRepository.GetSingle(x => x.Id == order.Contact_Id && !string.IsNullOrEmpty(x.VismaBusiness_Id));
                if (orderContact != null)
                {
                    lakksOrder.DeliveryAssociateNo = CommonHelper.ParseStringToInt(orderContact.VismaBusiness_Id);
                }
            }

            if (order.InvoiceCurrencyId != null)
            {
                // Get the currency and map the name with Visma
                var currency = await _currencyRepository.GetSingle(x => x.Id == order.InvoiceCurrencyId);
                if (currency != null)
                {
                    lakksOrder.Currency = currency.Name;
                }
            }

            if (order.StartDate != null)
            {
                lakksOrder.OrderDate = (DateTime)order.StartDate;
            }

            lakksOrder.YourReference = "12966";
            lakksOrder.RequisitionNo = order.Number?.ToString();

            if (!string.IsNullOrEmpty(order.Main_Order_Id))
            {
                var orderIds = new List<int>();
                try
                {
                    orderIds = JsonConvert.DeserializeObject<List<int>>(order.Main_Order_Id);
                } catch
                {
                    orderIds = new List<int>();
                }
                if (orderIds != null && orderIds.Any())
                {
                    var mainOrders = await _orderRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModel>(x => orderIds.Contains(x.Id));
                    if (mainOrders != null && mainOrders.Any())
                    {
                        var firstMainOrder = mainOrders.FirstOrDefault();
                        lakksOrder.RequisitionNo = firstMainOrder.Number?.ToString();
                    }
                }
            }
            // lakksOrder.GrandTotal = order.OrderTotalExVat;
            // lakksOrder.TotalVat = (order.OrderTotalIncVat - order.OrderTotalExVat);


            var url = "api/SalesOrder";
            var method = "POST";
            var vismaOrderNumber = CommonHelper.ParseStringToInt(order.VismaBusiness_Id);
            if (vismaOrderNumber > 0)
            {
                lakksOrder.OrderNo = vismaOrderNumber;
                url = $"{url}?orderNo=${vismaOrderNumber}";
                method = "PUT";
            }

            var responseString = MakeAPIRequest(vismaConfig, method, url, lakksOrder).Result;
            var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrder>>(responseString);

            if (response.Item != null && response.Item.Any())
            {
                var vismaOrder = response.Item.FirstOrDefault();
                return vismaOrder;
            }
            return null;
        }

        // If you do the change here, we need to copy the same under IVismaLakksDbActionServices
        public async Task<bool> SyncOrderLines(Order order)
        {
            var vismaConfig = await getVismaLakksConfiguration();
            var vismaOrderNumber = CommonHelper.ParseStringToInt(order.VismaBusiness_Id);
            if (vismaOrderNumber > 0)
            {
                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order.Id);
                if (orderOverviews != null && orderOverviews.Any())
                {
                    var productIds = orderOverviews.Select(x => x.Product_Id ?? 0).Where(x => x > 0).ToList();
                    var products = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));

                    foreach (var orderOverview in orderOverviews)
                    {
                        var vismaLineNumber = CommonHelper.ParseStringToInt(orderOverview.VismaBusiness_Id);

                        VismaLakksOrderLine lakksOrderLine = new VismaLakksOrderLine();
                        lakksOrderLine.OrderNo = vismaOrderNumber;
                        lakksOrderLine.LineNo = vismaLineNumber;

                        if (orderOverview.Product_Id != null && orderOverview.Product_Id > 0)
                        {
                            var productObj = products.FirstOrDefault(x => x.Id == orderOverview.Product_Id);
                            if (productObj != null && !string.IsNullOrEmpty(productObj.VismaBusiness_Id))
                            {
                                lakksOrderLine.ProductNo = productObj.VismaBusiness_Id;
                            }
                        }

                        lakksOrderLine.Quantity = orderOverview.To_Invoice ?? 0;
                        lakksOrderLine.PriceInCurrency = orderOverview.Sum_Ex_Vat ?? 0;
                        lakksOrderLine.DiscountPercent1 = orderOverview.Discount ?? 0;

                        var url = $"api/OrderLine/{vismaOrderNumber}";
                        var method = "POST";
                        if (vismaLineNumber > 0)
                        {
                            url = $"api/OrderLine?orderNo={vismaOrderNumber}&lineNo={vismaLineNumber}";
                            method = "PUT";
                        }

                        var responseString = MakeAPIRequest(vismaConfig, method, url, lakksOrderLine).Result;
                        var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrderLine>>(responseString);

                        if (response.Item != null && response.Item.Any())
                        {
                            var vismaOrderLineObj = response.Item.FirstOrDefault();
                            if (vismaOrderLineObj != null)
                            {
                                orderOverview.Is_Locked = true;
                                orderOverview.VismaBusiness_Id = vismaOrderLineObj.LineNo.ToString();
                                await _orderOverviewRepository.Update(orderOverview);
                            }
                        }
                    }
                }
            }
            return true;
        }

        private async Task<VismaLakksApiConfiguration> getVismaLakksConfiguration()
        {
            var vismaLakksConfig = await _vismaLakksConfigRepo.GetSingle(x => x.Id != 0);
            if (vismaLakksConfig != null)
            {
                return vismaLakksConfig;
            }
            else
            {
                throw new Exception("No VismaLakks Configuration Found!");
            }
        }

        private async Task<string> MakeAPIRequest(VismaLakksApiConfiguration vismaLakksConfig, string method, string url, object formData)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response = new HttpResponseMessage();

                var uri = new Uri(vismaLakksConfig.API_Url + url);

                httpClient.DefaultRequestHeaders.Add("Apikey", vismaLakksConfig.API_Key);
                httpClient.DefaultRequestHeaders.Add("Companyno", vismaLakksConfig.CompanyNo.ToString());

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
                throw new Exception("VismaBusiness Lakks error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}
