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
using System.Threading;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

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
        private readonly ILakksVismaSyncOrderlinesConfig _lakksVismaSyncOrderlinesConfig;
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
           ILakksVismaSyncOrderlinesConfig lakksVismaSyncOrderlinesConfig,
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
            _lakksVismaSyncOrderlinesConfig = lakksVismaSyncOrderlinesConfig;
            _logger = logger;
        }

        public VismaLakksServices(IConfiguration _configuration, ILoggerManager logger,
             IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager, Tenant tenant)
        {
            _logger = logger;
            _vismaLakksConfigRepo = new DBRepository<VismaLakksApiConfiguration>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _contactRepository = new DBRepository<Contact>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _userRepository = new DBRepository<User>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _currencyRepository = new DBRepository<CurrencyList>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productRepository = new DBRepository<Product>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderRepository = new DBRepository<Order>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, backgroundActionsManager, connectionStringProvider, tenant);
        }

        // Documentation link 
        // https://crm.lakkspesialisten.no/swagger/

        public async Task<VismaContactSyncStatus> SyncContacts(List<Contact> contacts)
        {
            VismaContactSyncStatus status = new VismaContactSyncStatus();
            status.StatusMessages = new List<string>();
            if (contacts != null && contacts.Count > 0)
            {
                VismaLakksApiConfiguration vismaConfig = null;
                try
                {
                    vismaConfig = await getVismaLakksConfiguration();
                }
                catch
                {
                    vismaConfig = null;
                    status.StatusMessages.Add("Visma lakks configration not found...");
                }

                if (vismaConfig != null)
                {
                    var relatedCustomersIds = contacts.Where(x => x.Customer_Id > 0).Select(x => x.Customer_Id);
                    var relatedCustomers = await _customerRepository.GetMultiple(x => relatedCustomersIds.Contains(x.Id));
                    int counter = 0;
                    foreach (var contact in contacts)
                    {
                        try
                        {
                            if (contact.Customer_Id > 0)
                            {
                                counter++;
                                var customerObj = relatedCustomers.First(x => x.Id == contact.Customer_Id);
                                if (customerObj != null && customerObj.VismaBusiness_Associate_Id != null && customerObj.VismaBusiness_Associate_Id > 0)
                                {
                                    VismaLakksContact lakksContact = new VismaLakksContact();
                                    lakksContact.ContactFor = customerObj.VismaBusiness_Associate_Id;

                                    var nameProps = new List<string>() { contact.FirstName, contact.LastName };
                                    lakksContact.Name = string.Join(" ", nameProps.Where(x => !string.IsNullOrEmpty(x)));

                                    lakksContact.EmailAddress = contact.Email;
                                    lakksContact.Title = contact.Title;

                                    lakksContact.MobilePhone = contact.MobilePhone ?? contact.Telephone;
                                    lakksContact.Phone = contact.Telephone ?? contact.MobilePhone;

                                    var url = "api/Contact";
                                    var method = "POST";
                                    if (!string.IsNullOrEmpty(contact.VismaBusiness_Id)) // Associate number
                                    {
                                        url = $"{url}/{contact.VismaBusiness_Id}";
                                        method = "PUT";
                                    }

                                    string responseString = await MakeAPIRequest(vismaConfig, method, url, lakksContact);
                                    var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksContact>>(responseString);

                                    if (response.Item != null && response.Item.Any())
                                    {
                                        var vismaContact = response.Item[0];
                                        if (vismaContact != null)
                                        {
                                            contact.SyncStatus = Constants.VISMA_LAKKS_CONTACT_SYNC_STATUS_APPROVED;
                                            contact.VismaBusiness_Id = vismaContact.AssociateNo.ToString();
                                            await _contactRepository.Update(contact);
                                            status.SuccessCount++;
                                        }
                                    }
                                    else
                                    {
                                        throw new Exception($"Visma response: {responseString}");
                                    }
                                }
                                else
                                {
                                    throw new Exception("Respective customer is not in sync with Visma!");
                                }
                            }
                            else
                            {
                                contact.SyncStatus = Constants.VISMA_LAKKS_CONTACT_SYNC_STATUS_FAILED;
                                string customerNotExistsErrorMsg = "Customer not exists!";
                                contact.ErrorMessage = customerNotExistsErrorMsg;
                                await _contactRepository.Update(contact);

                                throw new Exception(customerNotExistsErrorMsg);
                            }
                            if (counter % 10 == 0)
                            {
                                Thread.Sleep(2000); // 2000 milliseconds = 2 seconds
                            }
                        }
                        catch (Exception ex)
                        {
                            status.FailureCount++;
                            string errorMessage = ex.Message;
                            if (errorMessage.Length > 999)
                            {
                                errorMessage = errorMessage.Substring(0, 999);
                            }
                            status.StatusMessages.Add($"{contact.FirstName} {contact.LastName}, failed with error: {errorMessage}");


                            contact.SyncStatus = Constants.VISMA_LAKKS_CONTACT_SYNC_STATUS_FAILED;
                            contact.ErrorMessage = errorMessage;
                            await _contactRepository.Update(contact);
                        }
                    }
                }
            }
            return status;
        }

        public async Task<Contact> SyncContact(Contact contact)
        {
            if (contact != null)
            {
                VismaLakksApiConfiguration vismaConfig = await getVismaLakksConfiguration();

                if (vismaConfig != null)
                {
                    try
                    {
                        var customerObj = await _customerRepository.GetById(contact.Customer_Id);
                        if (customerObj != null && customerObj.VismaBusiness_Associate_Id != null && customerObj.VismaBusiness_Associate_Id > 0)
                        {
                            VismaLakksContact lakksContact = new VismaLakksContact();
                            lakksContact.ContactFor = customerObj.VismaBusiness_Associate_Id;

                            var nameProps = new List<string>() { contact.FirstName, contact.LastName };
                            lakksContact.Name = string.Join(" ", nameProps.Where(x => !string.IsNullOrEmpty(x)));

                            lakksContact.EmailAddress = contact.Email;
                            lakksContact.Title = contact.Title;

                            lakksContact.MobilePhone = contact.MobilePhone ?? contact.Telephone;
                            lakksContact.Phone = contact.Telephone ?? contact.MobilePhone;

                            var url = "api/Contact";
                            var method = "POST";
                            if (!string.IsNullOrEmpty(contact.VismaBusiness_Id)) // Associate number
                            {
                                url = $"{url}/{contact.VismaBusiness_Id}";
                                method = "PUT";
                            }

                            string responseString = await MakeAPIRequest(vismaConfig, method, url, lakksContact);
                            var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksContact>>(responseString);

                            if (response.Item != null && response.Item.Any())
                            {
                                var vismaContact = response.Item[0];
                                if (vismaContact != null)
                                {
                                    contact.SyncStatus = Constants.VISMA_LAKKS_CONTACT_SYNC_STATUS_APPROVED;
                                    contact.VismaBusiness_Id = vismaContact.AssociateNo.ToString();

                                    if(contact.Id > 0)
                                    {
                                        //if only the record exists, update it, otherwise don't update
                                        await _contactRepository.Update(contact);
                                    }
                                }
                            }
                            else
                            {
                                throw new Exception($"Visma response: {responseString}");
                            }
                        }
                        else
                        {
                            throw new Exception("Respective customer is not in sync with Visma!");
                        }
                    }
                    catch (Exception ex)
                    {
                        string errorMessage = ex.Message;
                        if (errorMessage.Length > 999)
                        {
                            errorMessage = errorMessage.Substring(0, 999);
                        }

                        contact.SyncStatus = Constants.VISMA_LAKKS_CONTACT_SYNC_STATUS_FAILED;
                        contact.ErrorMessage = errorMessage;
                        if(contact.Id > 0)
                        {
                            await _contactRepository.Update(contact);
                        }
                    }
                }
            }
            return contact;
        }

        public async Task<VismaLakksOrder> SyncOrder(Order order, bool createManually)
        {
            _logger.LogInfo("Order :" + JsonConvert.SerializeObject(order));
            if (
                createManually ||
                (
                    (order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED || order.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED) && string.IsNullOrEmpty(order.VismaBusiness_Id)
                ))
            //as mentioned in case #25388, we will sync only when status is completed/invoiced, or manually triggered by clicking on "Create" btn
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

                    }
                    else
                    {
                        throw new Exception("VismaBusiness customer doesn't exists!");
                    }
                }
                else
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

                lakksOrder.FactoringNo = "12966";
                lakksOrder.YourReference = order.Your_Reference;
                lakksOrder.RequisitionNo = order.Number?.ToString();
                lakksOrder.OurReference = order.Name;

                if (!string.IsNullOrEmpty(order.Main_Order_Id))
                {
                    var orderIds = new List<int>();
                    try
                    {
                        orderIds = JsonConvert.DeserializeObject<List<int>>(order.Main_Order_Id);
                    }
                    catch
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
                _logger.LogInfo("Order payload: " + JsonConvert.SerializeObject(lakksOrder));
                var responseString = await MakeAPIRequest(vismaConfig, method, url, lakksOrder);
                _logger.LogInfo("order response:" + responseString);
                var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrder>>(responseString);

                if (response.Item != null && response.Item.Any())
                {
                    var vismaOrder = response.Item.FirstOrDefault();
                    return vismaOrder;
                }
            }

            return null;
        }

        // If you do the change here, we need to copy the same under IVismaLakksDbActionServices
        public async Task<bool> SyncOrderLines(Order order)
        {
            _logger.LogInfo("SyncOrderLines():" + JsonConvert.SerializeObject(order));

            var vismaOrderNumber = CommonHelper.ParseStringToInt(order.VismaBusiness_Id);
            if (vismaOrderNumber > 0)
            {
                var vismaConfig = await getVismaLakksConfiguration();
                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order.Id);
                if (orderOverviews != null && orderOverviews.Any())
                {
                    bool errorDuringOrderLinesSync = false;
                    string errorMessageDuringOrderLineSync = string.Empty;

                    var productIds = orderOverviews.Select(x => x.Product_Id ?? 0).Where(x => x > 0).ToList();

                    if (productIds == null)
                    {
                        productIds = new List<int>();
                    }
                    productIds.Add(_lakksVismaSyncOrderlinesConfig.ExpesnseProductId);
                    productIds.AddRange(_lakksVismaSyncOrderlinesConfig.HoursProductsMapping.Select(x => x.ProductId));

                    _logger.LogInfo("prod list :" + JsonConvert.SerializeObject(productIds));

                    var products = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithVismaBusinessId>(x => productIds.Contains(x.Id));
                    Dictionary<int, OrderOverview> orderOverviewWithOrderLineRef = new Dictionary<int, OrderOverview>();
                    int increment = 0;
                    foreach (var orderOverview in orderOverviews)
                    {
                        try
                        {
                            increment++;

                            var vismaLineNumber = CommonHelper.ParseStringToInt(orderOverview.VismaBusiness_Id);
                            if (vismaLineNumber > 0)
                            {
                                //this means the product is already in sync, and don't sync it again
                                orderOverviewWithOrderLineRef.Add(vismaLineNumber, orderOverview);
                            }
                            else
                            {
                                VismaLakksOrderLine lakksOrderLine = new VismaLakksOrderLine();
                                lakksOrderLine.OrderNo = vismaOrderNumber;
                                lakksOrderLine.LineNo = vismaLineNumber;

                                int productId = 0;
                                if (orderOverview.Product_Id != null && orderOverview.Product_Id > 0)
                                {
                                    productId = (int)orderOverview.Product_Id;
                                    if (orderOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                                    {
                                        var hourproductMappedObj = _lakksVismaSyncOrderlinesConfig.HoursProductsMapping.FirstOrDefault(x => x.WorkTypeId == productId);
                                        if (hourproductMappedObj != null)
                                        {
                                            productId = hourproductMappedObj.ProductId;
                                        }
                                        else
                                        {
                                            throw new Exception("Related Hour-Product mapping not found!");
                                        }
                                    }
                                }
                                else if (orderOverview.ExpenseId != null && orderOverview.ExpenseId > 0)
                                {
                                    //then this line must be an expense
                                    productId = _lakksVismaSyncOrderlinesConfig.ExpesnseProductId;
                                }

                                if (productId == 0)
                                {
                                    throw new Exception($"Line '{orderOverview.Description}' is not a valid product!");
                                }

                                var productObj = products.FirstOrDefault(x => x.Id == productId);
                                if (productObj != null && !string.IsNullOrEmpty(productObj.VismaBusiness_Id))
                                {
                                    lakksOrderLine.ProductNo = productObj.VismaBusiness_Id;
                                }

                                lakksOrderLine.Quantity = orderOverview.To_Invoice ?? 0;
                                lakksOrderLine.PriceInCurrency = orderOverview.Sum_Ex_Vat ?? 0;
                                lakksOrderLine.DiscountPercent1 = orderOverview.Discount ?? 0;
                                lakksOrderLine.VatRate = orderOverview.Vat;

                                var url = $"api/OrderLine?orderNo={vismaOrderNumber}";
                                var method = "POST";

                                _logger.LogInfo("Orderlines payload: " + JsonConvert.SerializeObject(lakksOrderLine));
                                var responseString = await MakeAPIRequest(vismaConfig, method, url, lakksOrderLine);
                                _logger.LogInfo("orderlines response:" + responseString);

                                var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponseWithMetaValue<VismaLakksOrderLine>>(responseString);

                                if (response != null && response.Meta != null && !string.IsNullOrEmpty(response.Meta.StatusCode) && response.Meta.StatusCode.ToLower() == "ok")
                                {
                                    int vismaOrderLineOrIncrement = vismaLineNumber;
                                    if (vismaOrderLineOrIncrement == 0)
                                    {
                                        vismaOrderLineOrIncrement = increment;
                                    }
                                    orderOverviewWithOrderLineRef.Add(vismaOrderLineOrIncrement, orderOverview);
                                }
                                else
                                {
                                    string errorMessage = responseString;
                                    try
                                    {
                                        var errorResponse = JsonConvert.DeserializeObject<VismaLakksPaginationResponseWithMetaValue<VismaLakksOrderLine>>(responseString);
                                        if (errorResponse != null && errorResponse.Meta != null && errorResponse.Meta.Message != null && errorResponse.Meta.Message.Count > 0)
                                        {
                                            errorMessage = string.Empty;
                                            foreach (var item in errorResponse.Meta.Message)
                                            {
                                                errorMessage = errorMessage + $"{item} \n";
                                            }
                                        }
                                    }
                                    catch { }
                                    throw new Exception($"Error on creating orderline: Product no: {orderOverview.Number} failed with error: {errorMessage}");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            errorDuringOrderLinesSync = true;
                            errorMessageDuringOrderLineSync = errorMessageDuringOrderLineSync + ex.Message + "\n ";
                        }
                    }

                    //make get request to read all orderlines, so we can set visma ref on the orderlines
                    string saleOrderUrl = $"api/SalesOrder/{vismaOrderNumber}";
                    var saleOrderResponseStr = await MakeAPIRequest(vismaConfig, "GET", saleOrderUrl, null);
                    _logger.LogInfo("saleOrderResponse() :" + saleOrderResponseStr);
                    var saleOrderResponse = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrderWithOrderLines>>(saleOrderResponseStr);
                    if (saleOrderResponse != null && saleOrderResponse.Item != null && saleOrderResponse.Item.Any(x => x.OrderNo == vismaOrderNumber))
                    {
                        var vismaSaleOrder = saleOrderResponse.Item.FirstOrDefault(x => x.OrderNo == vismaOrderNumber);
                        if (vismaSaleOrder != null && vismaSaleOrder.Orderlines != null)
                        {
                            foreach (var item in vismaSaleOrder.Orderlines)
                            {
                                if (orderOverviewWithOrderLineRef.ContainsKey(item.LineNo))
                                {
                                    var orderOverview = orderOverviewWithOrderLineRef[item.LineNo];
                                    if (orderOverview != null && string.IsNullOrEmpty(orderOverview.VismaBusiness_Id))
                                    {
                                        orderOverview.Is_Locked = true;
                                        orderOverview.VismaBusiness_Id = item.LineNo.ToString();
                                        await _orderOverviewRepository.Update(orderOverview);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("Something went wrong while reading sale order. Response returned from Visma: " + saleOrderResponseStr);
                    }

                    if (errorDuringOrderLinesSync)
                    {
                        throw new Exception(errorMessageDuringOrderLineSync);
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
