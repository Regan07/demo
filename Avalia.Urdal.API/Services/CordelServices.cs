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
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using AutoMapper;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL;
using ProcessDrive.Libs.PDOData;

namespace Avalia.Urdal.API.Services
{
    // Documentation Link 
    // https://info.cordel.no/apidocs/CPA/

    public class CordelServices : ICordelServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _logger;

        private readonly IDBRepository<CordelConfiguration> _cordelConfigRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Hour> _hourRepository;

        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;

        private readonly IDBRepository<OrderOverview> _orderOverViewRepository;
        private readonly string _cordelDateFormat = "yyyy-MM-ddTHH:mm";

        public CordelServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,

            IDBRepository<CordelConfiguration> cordelConfigRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Hour> hourRepository,
            
            IDBRepository<Product> productRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<OrderOverview> orderOverViewRepository)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _logger = logger;

            _cordelConfigRepository = cordelConfigRepository;
            _workTypesRepository = workTypesRepository;
            _customerRepository = customerRepository;
            _hourRepository = hourRepository;
            
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _orderOverViewRepository = orderOverViewRepository;
            _customerAddressRepository = customerAddressRepository;
        }

        public CordelServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,
            Tenant tenant)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _logger = logger;

            _cordelConfigRepository = new DBRepository<CordelConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _workTypesRepository = new DBRepository<WorkType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _hourRepository = new DBRepository<Hour>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _userRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderOverViewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

        }

        #region Customer
        public async Task<CordelCustomer> SyncCustomer(Customer customer)
        {
            var cordelCustomer = await mapCordelCustomer(customer);
            var response = await MakeAPIRequest("POST", "Customers", cordelCustomer);
            cordelCustomer = JsonConvert.DeserializeObject<CordelCustomer>(response);
            return cordelCustomer;
        }

        private async Task<CordelCustomer> mapCordelCustomer(Customer customer)
        {
            CordelCustomer cordelCustomer = new CordelCustomer();
            if (customer.Cordel_Id != null && customer.Cordel_Id > 0)
            {
                var response = await MakeAPIRequest("GET", $"Customers/{customer.Cordel_Id}", cordelCustomer);
                var cordelCustomers = JsonConvert.DeserializeObject<List<CordelCustomer>>(response);
                if (cordelCustomers != null && cordelCustomers.Count > 0)
                {
                    cordelCustomer = cordelCustomers.FirstOrDefault();
                }
            }
           // string firstName = string.Empty;
            //string lastName = string.Empty;
            //CommonHelper.GetFirstAndLastNameFromName(customer.Name, out firstName, out lastName);
            cordelCustomer.FirstName = string.Empty;
            cordelCustomer.SurName = customer.Name;//#16086 as Kent said, we need to set only the last name and not set any first name field
            cordelCustomer.Email = customer.Email;
            cordelCustomer.Mobile = customer.Phone;
            cordelCustomer.CustomerNumber = customer.Cordel_Id ?? 0;
            cordelCustomer.OrganisationNumber = customer.OrganizationNumber;

            var customerAddressList = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (customerAddressList != null && customerAddressList.Any())
            {
                var customerAddress = customerAddressList.FirstOrDefault(x => x.IsMain != null && (bool)x.IsMain);
                if (customerAddress == null) customerAddress = customerAddressList.FirstOrDefault();

                cordelCustomer.PostalAddress = new CordelPostalAddress();
                cordelCustomer.PostalAddress.Street = customerAddress.Address1;
                cordelCustomer.PostalAddress.Street2 = customerAddress.Address2;
                cordelCustomer.PostalAddress.PostalPlace = customerAddress.City;
                cordelCustomer.PostalAddress.PostalCode = customerAddress.PostCode;

            }

            return cordelCustomer;
        }
        #endregion Customer

        #region Order

        public async Task<CordelOrder> SyncOrder(Order order, DateTime? syncTillDate = null)
        {
            var uniqueId = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var payload = await mapCordelOrder(order, uniqueId, syncTillDate);
            _logger.LogInfo($"Cordel payload: {JsonConvert.SerializeObject(payload)}");
            var response = await MakeAPIRequest("POST", "Orders", payload);
            _logger.LogInfo($"Cordel response: {response}");
            var cordelOrder = JsonConvert.DeserializeObject<CordelOrder>(response);
            if (cordelOrder != null && cordelOrder.OrderNumber != 0)
            {
                var materialRef = new Dictionary<int, string>();
                if (cordelOrder.WorkingHours != null && cordelOrder.WorkingHours.Any())
                {
                    foreach (var material in cordelOrder.WorkingHours)
                    {
                        var orderOverViewIdStr = material.ExternalId.Replace($"{uniqueId}_", "");
                        var orderOverViewId = CommonHelper.ParseStringToInt(orderOverViewIdStr);
                        if (orderOverViewId > 0)
                        {
                            materialRef.Add(orderOverViewId, material.Id);
                        }
                    }
                }

                if (cordelOrder.Materials != null && cordelOrder.Materials.Any())
                {
                    foreach (var material in cordelOrder.Materials)
                    {
                        var orderOverViewIdStr = material.ExternalId.Replace($"{uniqueId}_", "");
                        var orderOverViewId = CommonHelper.ParseStringToInt(orderOverViewIdStr);
                        if (orderOverViewId > 0)
                        {
                            materialRef.Add(orderOverViewId, material.Id);
                        }
                    }

                }

                var orderOverviewIds = materialRef.Select(x => x.Key);
                var orderOverviews = await _orderOverViewRepository.GetMultiple(x => orderOverviewIds.Contains(x.Id));
                if (orderOverviews != null && orderOverviews.Any())
                {
                    foreach (var orderOverview in orderOverviews)
                    {
                        if (materialRef.ContainsKey(orderOverview.Id))
                        {
                            orderOverview.Cordel_Id = materialRef[orderOverview.Id];
                            await _orderOverViewRepository.Update(orderOverview);
                        }
                    }
                }
            }
            else
            {
                throw new Exception($"Cordel returned: {response}");
            }

            return cordelOrder;
        }

        private async Task<CordelOrderCreate> mapCordelOrder(Order order, string uniqueId, DateTime? syncTillDate = null)
        {
            CordelOrderCreate cordelOrder = new CordelOrderCreate();
            if (order.Cordel_Id != null && order.Cordel_Id > 0)
            {
                var response = await MakeAPIRequest("GET", $"Orders/{order.Cordel_Id}", cordelOrder);
                cordelOrder = JsonConvert.DeserializeObject<CordelOrderCreate>(response);
            }

            var customerObj = await _customerRepository.GetSingle(x => x.Id == order.CustomerId);
            if (customerObj != null)
            {
                if (customerObj.Cordel_Id == null || customerObj.Cordel_Id == 0)
                {
                    var cordelCustomer = await SyncCustomer(customerObj);
                    if (cordelCustomer != null && cordelCustomer.CustomerNumber > 0)
                    {
                        customerObj.Cordel_Id = cordelCustomer.CustomerNumber;
                        customerObj = await _customerRepository.Update(customerObj);
                    }
                }

                if (customerObj.Cordel_Id != null && customerObj.Cordel_Id > 0)
                {
                    cordelOrder.Customer = new CordelCustomer();
                    cordelOrder.Customer.CustomerNumber = customerObj.Cordel_Id ?? 0;
                }
            }

            cordelOrder.OrderNumber = order.Cordel_Id ?? 0;
            cordelOrder.OrderType = "Prosjekt";
            cordelOrder.InternalNote = order.Name;
            cordelOrder.OurReference = order.InvoiceReference;
            cordelOrder.OrderDate = order.Created_On != null ? order.Created_On.Value.ToString(_cordelDateFormat) : string.Empty;
            cordelOrder.StartDate = order.StartDate != null ? order.StartDate.Value.ToString(_cordelDateFormat) : string.Empty;
            cordelOrder.EndDate = order.EndDate != null ? order.EndDate.Value.ToString(_cordelDateFormat) : string.Empty;
            
            cordelOrder.WorkingHours = new List<CordelWorkingHour>();
            cordelOrder.Materials = new List<CordelMaterial>();

            // && x.Is_Locked == true
            var lockedLines = await _orderOverViewRepository.GetMultiple(x => x.Order_Id == order.Id && string.IsNullOrEmpty(x.Cordel_Id));
            if ((lockedLines != null && lockedLines.Any()) && syncTillDate != null)
            {
                lockedLines = lockedLines.Where(x => x.Created_On != null && x.Created_On.Value.Date <= syncTillDate.Value.Date).ToList();
            }


            if (lockedLines != null && lockedLines.Any())
            {
                // save hours
                var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithCordelId>();

                var hourEntries = lockedLines.Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR);
                if (hourEntries != null && hourEntries.Any())
                {
                    var hourEntryIds = hourEntries.Select(x => x.Entry_Id).ToList();
                    var hours = await _hourRepository.GetMultiple(x => hourEntryIds.Contains(x.Id));
                    var allWorktypes = await _workTypesRepository.GetAll();
                    foreach (var entry in hourEntries)
                    {
                        var hourObj = hours.FirstOrDefault(x => x.Id == entry.Entry_Id);
                        var cordelMaterial = mapCordelWorkingHour(entry, hourObj, allUsers, allWorktypes, uniqueId);
                        cordelOrder.WorkingHours.Add(cordelMaterial);
                    }
                }

                // save materials
                var productEntries = lockedLines.Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                if (productEntries != null && productEntries.Any())
                {
                    var productIds = productEntries.Select(x => x.Product_Id);
                    var products = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));
                    
                    foreach (var entry in productEntries)
                    {
                        var cordelMaterial = mapCordelMaterial(entry, allUsers, products, uniqueId);
                        cordelOrder.Materials.Add(cordelMaterial);
                    }
                }
            }

            return cordelOrder;
        }

        private CordelMaterial mapCordelMaterial(OrderOverview orderOverview, IEnumerable<DTO_UserSimplefiedModelWithCordelId> allUsers, IEnumerable<Product> products, string uniqueId)
        {
            var cordelMaterial = new CordelMaterial();

            // Employee is required field
            var userObj = allUsers.FirstOrDefault(x => x.Id == orderOverview.Created_By);
            if (userObj != null && userObj.Cordel_Id != null && userObj.Cordel_Id > 0)
            {
                cordelMaterial.Employee = new CordelEmployee();
                cordelMaterial.Employee.EmployeeNumber = userObj.Cordel_Id ?? 0;
                cordelMaterial.Employee.Name = userObj.Name;
            }

            cordelMaterial.Date = orderOverview.Created_On != null ? orderOverview.Created_On.Value.ToString(_cordelDateFormat) : string.Empty;
            cordelMaterial.MaterialSheetDate = cordelMaterial.Date;

            // there is no end point to save products on cordel
            if (orderOverview.Product_Id != null && orderOverview.Product_Id > 0)
            {
                var productObj = products.FirstOrDefault(x => x.Id == orderOverview.Product_Id);
                if (productObj != null && !string.IsNullOrEmpty(productObj.Cordel_Id))
                {
                    cordelMaterial.Product = new CordelProduct();
                    cordelMaterial.Product.ProductNumber = productObj.Cordel_Id;
                    cordelMaterial.Product.ProductCatalogId = 0; // which is required by cordel, set it as 0
                }
            }

            cordelMaterial.Description = orderOverview.Description;
            cordelMaterial.Price = orderOverview.Price ?? 0;
            cordelMaterial.Quantity = (double)(orderOverview.To_Invoice ?? 0);
            cordelMaterial.ExternalId = $"{uniqueId}_{orderOverview.Id}";

            return cordelMaterial;
        }

        private CordelWorkingHour mapCordelWorkingHour(OrderOverview orderOverview, Hour hour, IEnumerable<DTO_UserSimplefiedModelWithCordelId> allUsers, IEnumerable<WorkType> allWorktypes, string uniqueId)
        {
            var cordelWorkingHour = new CordelWorkingHour();

            // Employee is required field
            var userObj = allUsers.FirstOrDefault(x => x.Id == hour.User_Id);
            if (userObj != null && userObj.Cordel_Id != null && userObj.Cordel_Id > 0)
            {
                cordelWorkingHour.Employee = new CordelEmployee();
                cordelWorkingHour.Employee.EmployeeNumber = userObj.Cordel_Id ?? 0;
                cordelWorkingHour.Employee.Name = userObj.Name;
            }

            cordelWorkingHour.Quantity = orderOverview.Qty ?? 0;
            cordelWorkingHour.Note = orderOverview.Comments;
            cordelWorkingHour.Date = hour.Start_Date != null ? hour.Start_Date.Value.ToString(_cordelDateFormat) : string.Empty;
            cordelWorkingHour.InternalNote = hour.InternalComments;


            // worktype is required field
            if (hour.Work_Id != null && hour.Work_Id > 0)
            {
                var worktypeObj = allWorktypes.FirstOrDefault(x => x.Id == hour.Work_Id);
                if (worktypeObj != null && !string.IsNullOrEmpty(worktypeObj.Cordel_Id))
                {
                    cordelWorkingHour.WorkingHourCategory = new CordelWorkingHourCategory();
                    cordelWorkingHour.WorkingHourCategory.Id = worktypeObj.Cordel_Id.ToString();
                }
            }

            cordelWorkingHour.ExternalId = $"{uniqueId}_{orderOverview.Id}";
            return cordelWorkingHour;
        }

        #endregion Order

        #region WorkType
        public async Task<List<CordelWorkingHourCategory>> GetWorkingHourCategoriesList()
        {
            var result = new List<CordelWorkingHourCategory>();
            var response = await MakeAPIRequest("GET", "WorkingHourCategories", null);
            var workingHourCategoryList = JsonConvert.DeserializeObject<List<CordelWorkingHourCategory>>(response);

            if (workingHourCategoryList != null && workingHourCategoryList.Count > 0)
            {
                result = workingHourCategoryList;
            }

            return result;
        }

        public async Task<bool> SyncAllWorkingHourCategories()
        {
            var workingHourCategoryList = await GetWorkingHourCategoriesList();
            var allWorkTypes = await _workTypesRepository.GetAll();

            foreach (var workingHourCategory in workingHourCategoryList)
            {
                var workType = allWorkTypes.FirstOrDefault(x => x.Cordel_Id == workingHourCategory.Id);
                if (workType == null) workType = new WorkType();
                workType = mapFromCordelWorkingHourCategory(workingHourCategory, workType);

                if (workType.Id > 0)
                {
                    workType = await _workTypesRepository.Update(workType);
                }
                else
                {
                    workType = await _workTypesRepository.Add(workType);
                }
            }
            return true;

        }

        private WorkType mapFromCordelWorkingHourCategory(CordelWorkingHourCategory cordelWorkingHourCategory, WorkType workType)
        {

            if (workType.Id == 0)
            {
                workType.Active = true;
            }

            workType.Cordel_Id = cordelWorkingHourCategory.Id;
            workType.Name = cordelWorkingHourCategory.Description;
            workType.Price = cordelWorkingHourCategory.Price;
            workType.Sale_Price = cordelWorkingHourCategory.Price;

            return workType;
        }
        #endregion WorkType



        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var cordelConfig = await _cordelConfigRepository.GetSingle(x => x.Id > 0);
                if (cordelConfig == null)
                {
                    throw new Exception("Cordel configuration not found !");
                }


                if (!cordelConfig.BaseUrl.EndsWith("/")) cordelConfig.BaseUrl = cordelConfig.BaseUrl + "/";
                string baseUrl = $"{cordelConfig.BaseUrl}api/{cordelConfig.APIKey}/";

                HttpClient httpClient = new HttpClient();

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
                throw new Exception("Cordel APi error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}

