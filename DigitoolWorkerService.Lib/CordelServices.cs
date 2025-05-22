using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Model;
using DigitoolService.Lib.Services;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DigitoolService.Lib
{
    public class CordelServices
    {
        private readonly IConfiguration _configuration;
        public CordelServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void SyncFromCordel(Tenant tenant)
        {
            DBRepository<EnabledIntegration> enableIntegrationsRepo = new DBRepository<EnabledIntegration>(_configuration, tenant);
            var enabledIntegrations = enableIntegrationsRepo.GetSingle(x => x.Id > 0);
            if (enabledIntegrations != null && !string.IsNullOrEmpty(enabledIntegrations.Integrations))
            {
                var integrations = JsonConvert.DeserializeObject<List<string>>(enabledIntegrations.Integrations);

                if (integrations.Count > 0 && integrations.Contains(Integrations.CORDEL))
                {
                    DBRepository<CordelConfiguration> cordelConfigRepo = new DBRepository<CordelConfiguration>(_configuration, tenant);
                    var cordelConfig = cordelConfigRepo.GetSingle(x => x.Id > 0);
                    var currentTime = DateTime.Now;
                        
                    if (cordelConfig != null)
                    {
                        Log.Info("Doing Cordel integration for tenant: " + tenant.Domain);

                        if (!cordelConfig.BaseUrl.EndsWith("/")) cordelConfig.BaseUrl = cordelConfig.BaseUrl + "/";
                        string baseUrl = $"{cordelConfig.BaseUrl}api/{cordelConfig.APIKey}/";

                        var lastSyncQueryParam = cordelConfig.LastSyncedAt == null ? string.Empty : $"?fromLastUpdated={cordelConfig.LastSyncedAt.Value.ToString("yyyy-MM-ddTHH:mm")}";
                            
                        var custoemrsGetUrl = new Uri(baseUrl + $"Customers{lastSyncQueryParam}");
                        SyncCustomersFromCordel(custoemrsGetUrl, tenant);

                        var ordersGetUrl = new Uri(baseUrl + $"orders{lastSyncQueryParam}");
                        SyncOrdersFromCordel(ordersGetUrl, tenant);

                        cordelConfig.LastSyncedAt = currentTime;
                        cordelConfigRepo.Update(cordelConfig);
                    }
                }
            }
        }


        private void SyncCustomersFromCordel(Uri uri, Tenant tenant)
        {
            var response = MakeAPIRequest("GET", uri, null).Result;
            var cordelCustoemrsSimplifiedList = JsonConvert.DeserializeObject<List<CordelCustomerSimplified>>(response);
            if (cordelCustoemrsSimplifiedList != null && cordelCustoemrsSimplifiedList.Count > 0)
            {
                foreach (var cordelCustomerSimplified in cordelCustoemrsSimplifiedList)
                {
                    response = MakeAPIRequest("GET", new Uri(cordelCustomerSimplified.Href), null).Result;
                    var cordelCustomers = JsonConvert.DeserializeObject<List<CordelCustomer>>(response);

                    if (cordelCustomers != null && cordelCustomers.Count > 0)
                    {
                        var customerObj = syncCustomerToDigiTool(cordelCustomers[0], tenant);

                        Thread.Sleep(2000); // 
                    }
                }
            }
        }

        private void SyncOrdersFromCordel (Uri uri, Tenant tenant)
        {
            var response = MakeAPIRequest("GET", uri, null).Result;
            var cordelOrdersSimplifiedList = JsonConvert.DeserializeObject<List<CordelOrderSimplified>>(response);

            if (cordelOrdersSimplifiedList != null && cordelOrdersSimplifiedList.Count > 0)
            {
                DBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, tenant);
                DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
                DBRepository<OrderType> orderTypeRepo = new DBRepository<OrderType>(_configuration, tenant);

                var defaultOrderType = orderTypeRepo.GetSingle(x => x.IsDefault == true);
                var allUsers = userRepo.GetAll();


                foreach (var cordelOrderSimplified in cordelOrdersSimplifiedList)
                {
                    response = MakeAPIRequest("GET", new Uri(cordelOrderSimplified.Href), null).Result;
                    var cordelOrder = JsonConvert.DeserializeObject<CordelOrder>(response);

                    if (cordelOrder != null)
                    {
                        var order = orderRepo.GetSingle(x => (x.Cordel_Id != null && x.Cordel_Id == cordelOrder.OrderNumber) || (x.Number != null && x.Number == cordelOrder.OrderNumber));
                        if (order == null) order = new Order();

                        order = mapFromCordelOrder(cordelOrder, order, tenant, allUsers);

                        if (order.Id > 0)
                        {
                            order = orderRepo.Update(order);
                        }
                        else
                        {
                            if (defaultOrderType != null)
                            {
                                order.Type_Id = defaultOrderType.Id;
                            }

                            order = orderRepo.Add(order);
                        }

                        // syncOrderMaterialsToDigitool(cordelOrder.Materials, order, tenant);

                        // syncWorkingHoursToDigitool(cordelOrder.WorkingHours, order, tenant);

                        Thread.Sleep(2000); 
                    }
                }
            }
        }

        private void syncWorkingHoursToDigitool(List<CordelWorkingHour> WorkingHours, Order order, Tenant tenant)
        {
            if (WorkingHours != null && WorkingHours.Count > 0)
            {
                DBRepository<WorkType> workTypeRepo = new DBRepository<WorkType>(_configuration, tenant);
                DBRepository<Hour> hourRepo = new DBRepository<Hour>(_configuration, tenant);
                DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);

                var allUsers = userRepo.GetAll();
                var allWorkTypes = workTypeRepo.GetAll();

                foreach (var workingHour in WorkingHours)
                {
                    var hour = hourRepo.GetSingle(x => x.Cordel_Id == workingHour.Id);
                    if (hour == null) hour = new Hour();

                    hour = mapFromCordelWorkingHour(workingHour, hour);

                    // sync worktypes
                    if (workingHour.WorkingHourCategory != null)
                    {
                        var workType = allWorkTypes.FirstOrDefault(x => x.Cordel_Id == workingHour.WorkingHourCategory.Id);
                        if (workType == null) workType = new WorkType();

                        workType = mapFromCordelWorkingHourCategory(workingHour.WorkingHourCategory, workType);

                        if (workType.Id > 0)
                        {
                            workType = workTypeRepo.Update(workType);
                        }
                        else
                        {
                            workType = workTypeRepo.Add(workType);
                        }

                        hour.Work_Id = workType.Id;
                    }

                    // sync employees
                    if (workingHour.Employee != null && !string.IsNullOrEmpty(workingHour.Employee.Email))
                    {
                        var user = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Email) && x.Email.Trim().ToLower() == workingHour.Employee.Email.Trim().ToLower());

                        if (user != null)
                        {
                            user = mapFromCordelEmployee(workingHour.Employee, user);

                            user = userRepo.Update(user);

                            hour.User_Id = user.Id;
                        }
                    }

                    hour.Order_Id = order.Id;
                    if (hour.Id > 0)
                    {
                        hour = hourRepo.Update(hour);
                    }
                    else
                    {
                        hour = hourRepo.Add(hour);
                    }
                }
            }
        }

        private void syncOrderMaterialsToDigitool(List<CordelMaterial> cordelMaterials, Order order, Tenant tenant)
        {
            if (cordelMaterials != null && cordelMaterials.Count > 0)
            {
                DBRepository<OrderOverview> orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);
                DBRepository<Product> productRepo = new DBRepository<Product>(_configuration, tenant);

                var orderOverviews = new List<OrderOverview>();
                var currentOrderViews = orderOverviewRepository.GetMultiple(x => x.Order_Id == order.Id);

                foreach (var material in cordelMaterials)
                {
                    var existOrderOverview = currentOrderViews.FirstOrDefault(x => x.Cordel_Id == material.Id);
                    if (existOrderOverview == null) existOrderOverview = new OrderOverview();
                    var orderOverview = mapFromCordelMaterial(material, existOrderOverview);
                    orderOverview.Order_Id = order.Id;

                    if (material.Product != null)
                    {
                        var product = productRepo.GetSingle(x => x.Cordel_Id.ToString() == material.Product.ProductNumber);
                        if (product == null) product = new Product();
                        product = mapFromCordelProduct(material.Product, product);

                        if (product.Id > 0)
                        {
                            product = productRepo.Update(product);
                        }
                        else
                        {
                            product = productRepo.Add(product);
                        }

                        orderOverview.Product_Id = product.Id;
                    }

                    orderOverviews.Add(orderOverview);
                }

                OrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration);
                orderOverviewServices.AddOrUpdateFromOverviews(orderOverviews, tenant);
            }
        }

        private Customer syncCustomerToDigiTool(CordelCustomer cordelCustomer, Tenant tenant)
        {
            DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
            var customer = customerRepo.GetSingle(x => x.Cordel_Id != null && x.Cordel_Id == cordelCustomer.CustomerNumber);
            if (customer == null) customer = new Customer();

            customer = mapFromCordelCustomer(cordelCustomer, customer);

            if (customer.Id > 0)
            {
                customer = customerRepo.Update(customer);
            }
            else
            {
                customer = customerRepo.Add(customer);
            }


            if (cordelCustomer.Contacts != null && cordelCustomer.Contacts.Count > 0)
            {
                DBRepository<Contact> contactRepo = new DBRepository<Contact>(_configuration, tenant);
                var allContacts  = contactRepo.GetMultiple(x => x.Customer_Id == customer.Id);

                foreach (var cordelContact in cordelCustomer.Contacts)
                {
                    var contact = allContacts.FirstOrDefault(x => x.Cordel_Id == cordelContact.Id);
                    if (contact == null) contact = new Contact();

                    contact = mapFromCordelContact(cordelContact, contact);
                    contact.Customer_Id = customer.Id;
                    if (contact.Id > 0)
                    {
                        contact = contactRepo.Update(contact);
                    }
                    else
                    {
                        contact = contactRepo.Add(contact);
                    }
                }
            }

            return customer;
        }

        private Customer mapFromCordelCustomer (CordelCustomer cordelCustomer, Customer customer)
        {
            customer.Name = $"{cordelCustomer.FirstName} {cordelCustomer.SurName}";
            customer.Email = cordelCustomer.Email;
            customer.Phone = cordelCustomer.Mobile;
            customer.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
            customer.Cordel_Id = cordelCustomer.CustomerNumber;
            customer.Custom_Number = cordelCustomer.CustomerNumber;
            customer.OrganizationNumber = cordelCustomer.OrganisationNumber;

            if (cordelCustomer.PostalAddress != null)
            {
                var addressProps = new List<string>() { cordelCustomer.PostalAddress.Street, cordelCustomer.PostalAddress.Street2, cordelCustomer.PostalAddress.Street3 }.FindAll(x => !string.IsNullOrEmpty(x));
                customer.Address = String.Join(", ", addressProps.ToArray());
                customer.City = cordelCustomer.PostalAddress.PostalPlace;
                customer.PostCode = cordelCustomer.PostalAddress.PostalCode;
            }

            if (customer.Id == 0)
            {
                customer.IsActive = true;
                customer.IsCustomer = true;
            }

            return customer;
        }

        private Product mapFromCordelProduct(CordelProduct cordelProduct, Product product)
        {
            product.Name = cordelProduct.Description;
            product.Number = cordelProduct.ProductNumber;
            product.Cordel_Id = cordelProduct.ProductNumber;
            if (cordelProduct.Prices != null && cordelProduct.Prices.Count > 0)
            {
                product.CostPrice = cordelProduct.Prices[0].NetUnitPrice;
                product.SalesPrice = cordelProduct.Prices[0].SalesPrice;
            }
            
            if (product.Id == 0) product.IsActive = true;

            return product;
        }

        private OrderOverview mapFromCordelMaterial(CordelMaterial cordelMaterial, OrderOverview orderOverview) 
        {
            orderOverview.Cordel_Id = cordelMaterial.Id;
            orderOverview.Qty = cordelMaterial.Quantity;
            orderOverview.Net_Price = cordelMaterial.Price;
            orderOverview.Base_Price = cordelMaterial.Price;
            orderOverview.Description = cordelMaterial.Description;

            return orderOverview;
        }

        private Order mapFromCordelOrder(CordelOrder cordelOrder, Order order, Tenant tenant, List<User> allUsers)
        {
            order.Number = cordelOrder.OrderNumber;
            order.StartDate = cordelOrder.StartDate;
            order.EndDate = cordelOrder.EndDate;
            order.Description = cordelOrder.Note;
            order.Internal_Comments = cordelOrder.InternalNote;
            order.Cordel_Id = cordelOrder.OrderNumber;
            order.InvoiceReference = cordelOrder.OurReference;
            order.Your_Reference = cordelOrder.Tag;

            if (cordelOrder.Customer != null)
            {
                var customerObj = syncCustomerToDigiTool(cordelOrder.Customer, tenant);
                order.CustomerId = customerObj.Id;
            }

            if (cordelOrder.InvoiceCustomer != null)
            {
                var customerObj = syncCustomerToDigiTool(cordelOrder.InvoiceCustomer, tenant);
                order.InvoiceTo = customerObj.Id;
            }

            if ((allUsers != null && allUsers.Count > 0) && cordelOrder.Officer != null && (!string.IsNullOrEmpty(cordelOrder.Officer.Name) || !string.IsNullOrEmpty(cordelOrder.Officer.Email)))
            {
                var userObj = allUsers.FirstOrDefault(x => ( !string.IsNullOrEmpty(x.Email) && x.Email.ToLower() == cordelOrder.Officer.Email.ToLower()) 
                                                                || (!string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == cordelOrder.Officer.Email.ToLower()));
                if(userObj == null && !string.IsNullOrEmpty(cordelOrder.Officer.Name))
                {
                    userObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == cordelOrder.Officer.Name.ToLower());
                }
                if (userObj != null)
                {
                    order.ProjectLead_Id = userObj.Id;
                }
            }

            //add participant
            if(cordelOrder.Participants != null && cordelOrder.Participants.Count > 0)
            {

                List<OrderStateModel> participantStates = new List<OrderStateModel>();
                List<int> participants = new List<int>();
                foreach (var participant in cordelOrder.Participants)
                {
                    if(participant.Employee != null && (!string.IsNullOrEmpty(participant.Employee.Name) || !string.IsNullOrEmpty(participant.Employee.Email)))
                    {
                        var userObj = allUsers.FirstOrDefault(x => (!string.IsNullOrEmpty(x.Email) && x.Email.ToLower() == participant.Employee.Email.ToLower())
                                                                || (!string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == participant.Employee.Email.ToLower()));
                        if (userObj == null && !string.IsNullOrEmpty(participant.Employee.Name))
                        {
                            userObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == participant.Employee.Name.ToLower());
                        }

                        if (userObj != null)
                        {
                            if (participant.MainResponsibility)
                            {
                                //add as the response in Digitool
                                order.Responsible_Id = userObj.Id;
                                if(participant.Finished)
                                {
                                    OrderStateModel orderStateModel = new OrderStateModel();
                                    orderStateModel.userid = userObj.Id;
                                    orderStateModel.state = Constants.CUSTOMER_ORDER_STATUS_COMPLETED;
                                    order.Responsible_Status = JsonConvert.SerializeObject(orderStateModel);
                                }
                                else if(order.Id == 0)
                                {
                                    //it is a new order, so set the status of the resonsible to ongoing
                                    OrderStateModel orderStateModel = new OrderStateModel();
                                    orderStateModel.userid = userObj.Id;
                                    orderStateModel.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                    order.Responsible_Status = JsonConvert.SerializeObject(orderStateModel);
                                }
                            }
                            else
                            {
                                //add as a participant in Digitool
                                if (participant.Finished)
                                {
                                    OrderStateModel orderStateModel = new OrderStateModel();
                                    orderStateModel.userid = userObj.Id;
                                    orderStateModel.state = Constants.CUSTOMER_ORDER_STATUS_COMPLETED;
                                    participantStates.Add(orderStateModel);
                                    participants.Add(userObj.Id);
                                }
                                else if (order.Id == 0)
                                {
                                    //it is a new order, so set the status of the resonsible to ongoing
                                    OrderStateModel orderStateModel = new OrderStateModel();
                                    orderStateModel.userid = userObj.Id;
                                    orderStateModel.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                    participantStates.Add(orderStateModel);
                                    participants.Add(userObj.Id);
                                }
                            }
                        }
                    }
                }

                if(participants.Count > 0)
                {
                    order.Participant = JsonConvert.SerializeObject(participants);
                    order.Participant_Status = JsonConvert.SerializeObject(participantStates);
                }
            }

            return order;
        }

        private Contact mapFromCordelContact(CordelContact cordelContact, Contact contact)
        {
            contact.Cordel_Id = cordelContact.Id;
            contact.FirstName = cordelContact.Name;
            contact.Email = cordelContact.Email;
            contact.MobilePhone = cordelContact.Mobile;

            return contact;
        }

        private Hour mapFromCordelWorkingHour(CordelWorkingHour cordelWorkingHour, Hour hour)
        {
            hour.Cordel_Id = cordelWorkingHour.Id;
            hour.Start_Date = cordelWorkingHour.Date;
            hour.End_Date = cordelWorkingHour.Date;

            hour.Amount = cordelWorkingHour.Quantity;

            if (hour.Amount == 0)
            {
                var calculateHours = (Convert.ToDateTime(hour.End_Date) - Convert.ToDateTime(hour.Start_Date));
                hour.Amount = (decimal)calculateHours.TotalHours;
            }
            
            hour.To_Invoice = hour.Amount;
            hour.Comments = cordelWorkingHour.Note;

            return hour;
        }

        private User mapFromCordelEmployee(CordelEmployee cordelEmployee, User user)
        {
            user.Cordel_Id = cordelEmployee.EmployeeNumber;
            user.Email = cordelEmployee.Email;
            user.Name = cordelEmployee.Name;
            user.Mobile = cordelEmployee.Telephone;
            if (user.Id == 0)
            {
                user.Is_Active = true;
            }

            return user;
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

        private async Task<string> MakeAPIRequest(string method, Uri uri, object formData)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response = new HttpResponseMessage();
                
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
