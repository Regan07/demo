using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using DigitoolWorkerService.Lib.Interface;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace DigitoolService.Lib
{
    public class OrdrestyringServices : IOrdrestyringServices
    {
        private readonly IConfiguration _configuration;
        public readonly string _digitoolBaseUrl = null;

        public OrdrestyringServices(IConfiguration configuration)
        {
            _configuration = configuration;
            _digitoolBaseUrl = _configuration["APIUrl"];
        }

        // Documentation Link 
        // https://ap-prod.digicare.no/api/swagger-ui

        public static string _baseUrl = "https://system.ordrestyring.no/api/graphql";
        //public static string  _apiKey = "l46NOUKwSsOBg4Px";
        

        public void SyncAllFromOrdrestyring(Tenant tenant, string apiKey)
        {
            try
            {

                var username = _configuration["Digitool_Username"];
                var password = _configuration["Password"];
                string accessToken = DigitoolAuthTokenHelper.Authenticate(tenant.CustomerSubDomain, _digitoolBaseUrl, username, password);
                if (!string.IsNullOrEmpty(accessToken))
                {
                    Log.Info("Ordrestyring all customers syncing is starting..");

                    SyncEmployees(tenant, accessToken, apiKey);

                    SyncCustomers(tenant, accessToken, apiKey);

                    SyncOrders(tenant, accessToken, apiKey);

                }
                else
                {
                    Log.Info("OrdrestyringServices login failed....");
                }
            }
            catch (Exception ex)
            {
                Log.Info($"OrdrestyringServices: SyncAllFromOrdrestyring() -> Error occurend. Info {ex.ToString()}");
            }
        }

        public void SyncCustomers(Tenant tenant, string accessToken, string apiKey)
        {
            Log.Info("Syncing all customers..");
            var payload = new OrdrestyringQueryModel();
            payload.query = "query customersList1(\r\n $limit: Int!,\r\n  $page: Int!,\r\n  $orderBy: [OrderByInput] = [{field: \"id\", direction: ASC}],\r\n  $search: Search,\r\n  $filters: CustomerFilterInput\r\n) {\r\n  result: customers(\r\n    pagination: { limit: $limit, page: $page }\r\n    orderBy: $orderBy\r\n    search: $search\r\n    filters: $filters\r\n  ) {\r\n    items {\r\n      ...customersListItem\r\n      __typename\r\n    }\r\n    total\r\n    __typename\r\n  }\r\n}\r\n\r\nfragment customersListItem on Customer {\r\n  id\r\n  barred\r\n  name\r\n  number\r\n  category {\r\n    id\r\n    text\r\n    __typename\r\n  }\r\n  remark\r\n  postalCode\r\n  city\r\n  address\r\n  phoneNumber\r\n  mobilePhoneNumber\r\n  email\r\n  paymentTerm {\r\n    id\r\n    name\r\n    __typename\r\n  }\r\n  vatNumber\r\n  invoiceName\r\n  invoiceAddress\r\n  invoicePostalCode\r\n  invoiceCity\r\n  invoicePhoneNumber\r\n  invoiceMobilePhoneNumber\r\n  invoiceEmail\r\n  requistionYear\r\n  economyTransferState {\r\n    status\r\n    error {\r\n      message\r\n      __typename\r\n    }\r\n    __typename\r\n  }\r\n  __typename\r\n}\r\n";
            payload.operationName = "customersList1";
            payload.variables = new OrdrestyringQueryPaginationVariables()
            {
                limit = 200,
                page = 1,
                orderBy = new List<OrdrestyringQueryOrderBy> { new OrdrestyringQueryOrderBy { direction = "DESC", field = "createdAt" } }
            };

            var ordrestyringCustomers = readAllRecords<OrdrestyringCustomer>(payload, apiKey);

            if (ordrestyringCustomers != null && ordrestyringCustomers.Any())
            {
                Log.Info($"{ordrestyringCustomers.Count} customers found on Ordrestyring");

                DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
                DBRepository<CustomerSaleType> customerSaleTypeRepo = new DBRepository<CustomerSaleType>(_configuration, tenant);
                DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);    
                var allUsers = userRepo.GetAll();

                var allCustomers = customerRepo.GetMultiple(x => !string.IsNullOrEmpty(x.Ordrestyring_Id));

                var count = 0;

                foreach (var ordrestyringCustomer in ordrestyringCustomers)
                {
                    count++;

                    try
                    {
                        var customer = allCustomers.FirstOrDefault(x => CommonHelper.ParseStringToInt(x.Ordrestyring_Id) == ordrestyringCustomer.id);
                        if (customer == null) customer = new Customer();

                        customer.Ordrestyring_Id = ordrestyringCustomer.id.ToString();
                        customer.Name = ordrestyringCustomer.name;
                        customer.PostCode = ordrestyringCustomer.postalCode;
                        customer.City = ordrestyringCustomer.city;
                        customer.Address = ordrestyringCustomer.address;
                        
                        customer.Phone = ordrestyringCustomer.mobilePhoneNumber;
                        if (string.IsNullOrEmpty(customer.Phone))
                        {
                            customer.Phone = ordrestyringCustomer.phoneNumber;
                        }

                        if (string.IsNullOrEmpty(customer.Phone_Dialcode))
                        {
                            customer.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
                        }

                        customer.Email = ordrestyringCustomer.email;
                        customer.Invoice_Email = ordrestyringCustomer.invoiceEmail;


                        customer.Custom_Number = CommonHelper.ParseStringToInt(ordrestyringCustomer.number);
                        // customer.OrganizationNumber = record.CompanyNo;


                        customer.Description = ordrestyringCustomer.remark;

                        var url = $"api/customers";
                        var isPutMethod = false;
                        if (customer.Id == 0)
                        {
                            customer.PaymentMethod = Constants.CUSTOMER_PAYMENT_METHOD_EMAIL;
                            customer.Language = "no";
                            customer.IsActive = true;
                            customer.IsCustomer = true;
                            // customerRepo.Add(customer);
                        }
                        else
                        {
                            url += $"/{customer.Id}";
                            isPutMethod = true;
                            // customerRepo.Update(customer);
                        }
                        Log.Info($"{count}) syncing customer {ordrestyringCustomer.id} to Digitool api : " + url);
                        var serviceCall = new ServiceCallHelper<Customer>(_digitoolBaseUrl, url, accessToken, customer, isPutMethod);
                        if (serviceCall.Response != null)
                        {
                            ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                        }

                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Tenant: {tenant.Domain}, SyncCustomers() - Failed to sync customer from ordrestyring : {ordrestyringCustomer.id}, error: {ex.ToString()}");
                    }

                    Thread.Sleep(1000);
                }
            }
        }

        public void SyncEmployees(Tenant tenant, string accessToken, string apiKey)
        {
            Log.Info("Syncing all employees..");

            var payload = new OrdrestyringQueryModel();
            payload.query = "query users1(\r\n  $status: userStatus,\r\n  $page: Int!,\r\n  $limit: Int!,\r\n  $search: Search,\r\n  $orderBy: [OrderByInput],\r\n  $departments: [Int]\r\n) {\r\n  result: users(\r\n    pagination: { page: $page, limit: $limit }\r\n    orderBy: $orderBy\r\n    search: $search\r\n    status: $status\r\n    departments: $departments\r\n  ) {\r\n    items {\r\n      ...usersList\r\n      __typename\r\n    }\r\n    total\r\n    __typename\r\n  }\r\n}\r\n\r\nfragment usersList on User {\r\n  id\r\n  initials\r\n  fullName\r\n  phoneNumber\r\n  email\r\n  userName\r\n  description\r\n  role\r\n  employeeType {\r\n    id\r\n    name\r\n    __typename\r\n  }\r\n  address\r\n  city\r\n  postalCode\r\n  salaryNumber\r\n  department {\r\n    id\r\n    name\r\n    __typename\r\n  }\r\n  __typename\r\n}\r\n";
            payload.operationName = "users1";
            payload.variables = new OrdrestyringQueryPaginationVariables()
            {
                limit = 200,
                page = 1,
                orderBy = new List<OrdrestyringQueryOrderBy> { new OrdrestyringQueryOrderBy { direction = "DESC", field = "userName" } }
            };


            var records = readAllRecords<OrdrestyringUser>(payload, apiKey);
            if (records.Any())
            {
                DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
                // string digitoolAdminConnString = "Server=vm-avaliacrm\\SQLEXPRESS;initial catalog=DigitoolAdmin;User Id=developer;Password=VNXpp9wXjRbweAfr7kfY4QJK;MultipleActiveResultSets=True;TrustServerCertificate=true;";

                AdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
                var allUsers = userRepo.GetMultiple(x => !string.IsNullOrEmpty(x.Ordrestyring_Id));
                Log.Info($"{records.Count} employees found on Ordrestyring");

                foreach (var record in records)
                {
                    try
                    {
                        var user = allUsers.FirstOrDefault(x => CommonHelper.ParseStringToInt(x.Ordrestyring_Id) == record.id);

                        if (user == null || user.Id == 0)
                        {
                            user = new User();

                            user.Ordrestyring_Id = record.id.ToString();
                            user.Name = record.fullName;
                            user.Initial = record.initials;
                            user.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;

                            user.Email = record.email;
                            user.UserName = record.email;

                            var addressFields = new List<string>() { record.address, record.city, record.postalCode };
                            user.Address = string.Join(" ", addressFields.Where(x => !string.IsNullOrEmpty(x)));

                            user.Mobile = record.phoneNumber;
                            user.Is_Employee = true;

                            var url = $"api/users";
                            var isPutMethod = false;
                            //I think it is enough to sync only new users
                            user.Is_Active = true;

                            //add systemUser
                            if (!string.IsNullOrEmpty(user.UserName))
                            {
                                var systemUser = systemUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName)
                                                                            && x.UserName.ToLower() == user.UserName.ToLower());
                                if (systemUser == null)
                                {
                                    systemUser = new SystemUser
                                    {
                                        IsSharePointUser = true,
                                        AuthenticationMethod = 1,//sharepoint login
                                        Email = user.UserName,
                                        UserName = user.UserName,
                                        Name = user.Name
                                    };

                                    var serviceCallForSystemUser = new ServiceCallHelper<object>(_digitoolBaseUrl, "api/systemusers/create_new", accessToken, systemUser, false);
                                }
                            }
                            
                            
                            // here I don't used User class, becuse in response date fields returned as string type
                            var serviceCall = new ServiceCallHelper<object>(_digitoolBaseUrl, url, accessToken, user, isPutMethod);
                            if (serviceCall.Response != null)
                            {
                                ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                            }
                            Thread.Sleep(1000);
                        }
                        else
                        {
                            var addressFields = new List<string>() { record.address, record.city, record.postalCode };
                            user.Address = string.Join(" ", addressFields.Where(x => !string.IsNullOrEmpty(x)));

                            if (string.IsNullOrEmpty(user.Phone_Dialcode)) user.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
                            user.Mobile = record.phoneNumber;
                            user.Email = record.email;
                            user.UserName = record.email;
                            user.Name = record.fullName;
                            user.Is_Employee = true;
                            user.Initial = record.initials;

                            var userObj = userRepo.Update(user);

                            makeSureSystemUser(userObj, tenant, systemUserRepository);

                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("SyncEmployeesFromVismaIntoDigitool() " + ex.ToString());
                    }
                }
            }
        }

        public void SyncOrders(Tenant tenant, string accessToken, string apiKey)
        {
            Log.Info("Syncing all cases/orders..");
            var payload = new OrdrestyringQueryModel();
            payload.query = "query casesList(\r\n  $page: Int!, \r\n  $limit: Int!, \r\n  $search: Search, \r\n  $between: CaseBetweenInput, \r\n  $orderBy: [OrderByInput], \r\n  $filters: CaseFilterInput\r\n) {\r\n  result: cases(\r\n    pagination: {page: $page, limit: $limit}\r\n    orderBy: $orderBy\r\n    search: $search\r\n    between: $between\r\n    filters: $filters\r\n  ) {\r\n    items {\r\n      ...CasesList\r\n      __typename\r\n    }\r\n    total\r\n    __typename\r\n  }\r\n}\r\n\r\nfragment CasesList on Case {\r\n  id\r\n  caseNumber\r\n  description\r\n  requisition\r\n  reference\r\n  remarks\r\n  workDone\r\n  deliveryDate\r\n  users {\r\n    id\r\n    fullName\r\n    __typename\r\n  }\r\n  createdAt\r\n  foreman {\r\n    id\r\n    initials\r\n    fullName\r\n    email\r\n    __typename\r\n  }\r\n  salesperson {\r\n    id\r\n    initials\r\n    fullName\r\n    __typename\r\n  }\r\n  responsibleUser {\r\n    id\r\n    initials\r\n    fullName\r\n    email\r\n    __typename\r\n  }\r\n  department {\r\n    id\r\n    name\r\n    __typename\r\n  }\r\n  economy(includeSubcases: true) {\r\n    coverageRatio\r\n    contributionMargin: contributionMargin(local: true, includeDraft: false)\r\n    contributionMarginPerHour: contributionMarginPerHour(\r\n      local: true\r\n      includeDraft: false\r\n    )\r\n    __typename\r\n  }\r\n  salesInvoicesCount\r\n  schemesCompletedCount\r\n  schemes {\r\n    ...caseItemScheme\r\n    __typename\r\n  }\r\n  status {\r\n    id\r\n    text\r\n    color\r\n    __typename\r\n  }\r\n  deliveryAddress {\r\n    id\r\n    name\r\n    address\r\n    postalCode\r\n    city\r\n    __typename\r\n  }\r\n  workAddress {\r\n    id\r\n    name\r\n    address\r\n    postalCode\r\n    city\r\n    __typename\r\n  }\r\n  caseType {\r\n    id\r\n    text\r\n    __typename\r\n  }\r\n  customer {\r\n    id\r\n    att\r\n    name\r\n    city\r\n    number\r\n    address\r\n    postalCode\r\n    phoneNumber\r\n    mobilePhoneNumber\r\n    email\r\n    salesAccount {\r\n      number\r\n      __typename\r\n    }\r\n    __typename\r\n  }\r\n  createdBy {\r\n    id\r\n    fullName\r\n    initials\r\n    email\r\n    __typename\r\n  }\r\n  offerTotal\r\n  hoursCount\r\n  hoursProcessedCount\r\n  projectName\r\n  nextPlannedEvent {\r\n    id\r\n    startTime\r\n    __typename\r\n  }\r\n  __typename\r\n}\r\n\r\nfragment caseItemScheme on SchemeAnswered {\r\n  id\r\n  name\r\n  approvedAt\r\n  closedAt\r\n  status {\r\n    id\r\n    text\r\n    __typename\r\n  }\r\n  __typename\r\n}\r\n";
            payload.operationName = "casesList";
            payload.variables = new OrdrestyringQueryPaginationVariables()
            {
                limit = 200,
                page = 1,
                orderBy = new List<OrdrestyringQueryOrderBy> { new OrdrestyringQueryOrderBy { direction = "DESC", field = "createdAt" } }
            };

            var ordrestyringCases = readAllRecords<OrdrestyringOrder>(payload, apiKey);

            if (ordrestyringCases != null && ordrestyringCases.Any())
            {
                Log.Info($"{ordrestyringCases.Count} cases found on Ordrestyring");

                DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
                DBRepository<CustomerSaleType> customerSaleTypeRepo = new DBRepository<CustomerSaleType>(_configuration, tenant);
                DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);

                DBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, tenant);
                DBRepository<OrderType> orderTypeRepo = new DBRepository<OrderType>(_configuration, tenant);
                DBRepository<OrderStatusList> orderStatusListRepo = new DBRepository<OrderStatusList>(_configuration, tenant);

                var allUsers = userRepo.GetAll();
                var allOrders = orderRepo.GetMultiple(x => !string.IsNullOrEmpty(x.Ordrestyring_Id));

                var allOrderStatus = orderStatusListRepo.GetAll();
                var allOrderTypes = orderTypeRepo.GetAll();

                var allCustomers = customerRepo.GetMultiple(x => !string.IsNullOrEmpty(x.Ordrestyring_Id));
                var count = 0;
                foreach (var ordrestyringCase in ordrestyringCases)
                {
                    count++;
                    try
                    {

                        var orderObj = allOrders.FirstOrDefault(x => CommonHelper.ParseStringToInt(x.Ordrestyring_Id) == ordrestyringCase.id);
                        if (orderObj == null)
                        {
                            orderObj = new Order();
                            orderObj.Number = CommonHelper.ParseStringToInt(ordrestyringCase.caseNumber);
                        }

                        orderObj.Ordrestyring_Id = ordrestyringCase.id.ToString();
                        orderObj.Description = ordrestyringCase.description;
                        orderObj.Your_Reference = ordrestyringCase.reference;
                        
                        if (ordrestyringCase.customer != null && ordrestyringCase.customer.id > 0)
                        {
                            var ordrestyringCase_CustomerId = ordrestyringCase.customer.id;
                            var digitoolCustomer = customerRepo.GetSingle(x => x.Ordrestyring_Id == ordrestyringCase_CustomerId.ToString());
                            if (digitoolCustomer != null)
                            {
                                orderObj.CustomerId = digitoolCustomer.Id;
                            }

                            orderObj.CustomerEmail = ordrestyringCase.customer.email;

                            if (string.IsNullOrEmpty(orderObj.CustomerEmail))
                            {
                                orderObj.CustomerEmail = ordrestyringCase.customer.invoiceEmail;
                            }

                            if (string.IsNullOrEmpty(orderObj.CustomerPhone_Dialcode)) orderObj.CustomerPhone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;

                            orderObj.CustomerPhone = ordrestyringCase.customer.phoneNumber;

                        }

                        if (ordrestyringCase.caseType != null)
                        {
                            var orderTypeObj = allOrderTypes.FirstOrDefault(x => x.Name.ToLower() == ordrestyringCase.caseType.text.ToLower());
                            if (orderTypeObj == null) 
                            {
                                orderTypeObj = new OrderType();
                                orderTypeObj.Name = ordrestyringCase.caseType.text;
                                orderTypeObj.IsActive = true;

                                var defaultAvailableOrderTabs = new List<string>() { "details", "overview", "invoice" };
                                orderTypeObj.AvailableOrderTabs = JsonConvert.SerializeObject(defaultAvailableOrderTabs);

                                var defaultAvailableOrderPanels = new List<string>() { "advanced_resource_calendar", "budget_and_notifications", "pricing_options", "balances", "terms", "history" };
                                orderTypeObj.AvailableOrderPanels = JsonConvert.SerializeObject(defaultAvailableOrderTabs);

                                orderTypeObj = orderTypeRepo.Add(orderTypeObj);

                                allOrderTypes.Add(orderTypeObj);
                            }

                            orderObj.Type_Id = orderTypeObj.Id;
                        }

                        if (ordrestyringCase.status != null)
                        {
                            var orderStatusObj = allOrderStatus.FirstOrDefault(x => x.Name.ToLower() == ordrestyringCase.status.text.ToLower());
                            if (orderStatusObj == null)
                            {
                                orderStatusObj = new OrderStatusList();
                                orderStatusObj.Name = ordrestyringCase.status.text;

                                orderStatusObj = orderStatusListRepo.Add(orderStatusObj);

                                orderStatusObj.Status = orderStatusObj.Id;
                                orderStatusObj = orderStatusListRepo.Update(orderStatusObj);

                                allOrderStatus.Add(orderStatusObj);
                            }

                            orderObj.Status = orderStatusObj.Id;
                        }

                        if (ordrestyringCase.responsibleUser != null)
                        {
                            var userObj = allUsers.FirstOrDefault(x => x.UserName == ordrestyringCase.responsibleUser.email);
                            if (userObj != null)
                            {
                                orderObj.Responsible_Id = userObj.Id;
                            }
                        }

                        if(orderObj.Type_Id == null || orderObj.Type_Id == 0 || orderObj.Type_Id == 7 || orderObj.Type_Id == 8)//3.5.2024 as Kent mentioned in #22210, we will sync only order type of Tilb. VP = 8 or Varmepumpe = 7
                        {
                            // save order!
                            var url = $"api/orders";
                            var isPutMethod = false;
                            if (orderObj.Id != 0)
                            {
                                url += $"/{orderObj.Id}";
                                isPutMethod = true;
                            }
                            Log.Info($"{count}) syncing case {ordrestyringCase.id} to Digitool api : " + url);

                            // here I don't used User class, becuse in response date fields returned as string type
                            var serviceCall = new ServiceCallHelper<object>(_digitoolBaseUrl, url, accessToken, orderObj, isPutMethod);
                            if (serviceCall.Response != null)
                            {
                                ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                            }
                            Thread.Sleep(1000);
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Tenant: {tenant.Domain}, SyncCustomers() - Failed to sync customer from ordrestyring : {ordrestyringCase.id}, error: {ex.ToString()}");
                    }
                }
            }
        }

        private void makeSureSystemUser(User userObj, Tenant tenant, AdminDBRepository<SystemUser> systemUserRepository)
        {
            //update systemConfig
            if (!string.IsNullOrEmpty(userObj.UserName))
            {
                var systemUser = systemUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName)
                                                                            && x.UserName.ToLower() == userObj.UserName.ToLower());
                if (systemUser != null)
                {
                    systemUser.Name = userObj.Name;
                    systemUser.Email = userObj.Email;
                    systemUser.Phone = userObj.Mobile;
                    systemUserRepository.Update(systemUser);
                }
                else
                {
                    systemUser = new SystemUser();
                    systemUser.UserName = userObj.UserName;
                    systemUser.Name = userObj.Name;
                    systemUser.Email = userObj.Email;
                    systemUser.IsSharePointUser = true;
                    systemUser.AuthenticationMethod = 1;//sharepoint login
                    systemUser.Phone = userObj.Mobile;
                    var tenants = new List<string>();
                    tenants.Add(tenant.CustomerSubDomain);
                    systemUser.Tenants = JsonConvert.SerializeObject(tenants);
                    systemUserRepository.Add(systemUser);
                }
            }
        }

        private List<T> readAllRecords<T>(OrdrestyringQueryModel model, string apiKey)
        {
            var records = new List<T>();

            var limit = 200; // 200 is the maximum
            var page = 1;

            var hasNextPage = true;

            while (hasNextPage)
            {
                hasNextPage = false;

                model.variables.page = page;
                model.variables.limit = limit;

                var responseString = MakeAPIRequest(model, apiKey).Result;
                var response = JsonConvert.DeserializeObject< OrdrestyringPaginationResponseModel<T>>(responseString);
                if (response != null && response.data != null && response.data.result != null)
                {
                    if (response.data.result.items != null && response.data.result.items.Any())
                    {
                        records.AddRange(response.data.result.items);
                    }
                    if (response.data.result.total > 0 && records.Count < response.data.result.total)
                    {
                        hasNextPage = true;
                        page++;
                    }
                }

                Thread.Sleep(2000);
            }

            return records;
        }

        private async Task<string> MakeAPIRequest(object formData, string _apiKey)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response = new HttpResponseMessage();

                string method = "POST";
                var uri = new Uri(_baseUrl);


                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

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
                throw new Exception("Ordrestyring error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}
