using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.DTO;
using Microsoft.Extensions.Configuration;

namespace DigitoolService.Lib
{
    public class LakksVismaServices
    {

        string baseUrl = string.Empty;
        string openApiSecret = string.Empty;
        string username = string.Empty;
        string password = string.Empty;
        string token = string.Empty;

        private readonly IConfiguration _configuration;

        // Documnetation Link
        // https://crm.lakkspesialisten.no/swagger/ui/index#/

        public LakksVismaServices(IConfiguration configuration)
        {
            _configuration = configuration;
            // Call Digitool Api to sync the orderoverview rows!
            baseUrl = "https://api.digitool.no/";// System.Configuration.ConfigurationManager.AppSettings["APIUrl"];
        }


        //public void SyncAllCustomersFromVismaLakks(Tenant tenant)
        //{
        //    Log.Info("Lakks all customers syncing is starting..");
        //    DBRepository<EnabledIntegration> enableIntegrationsRepo = new DBRepository<EnabledIntegration>(tenant.DBName);
        //    var enabledIntegrations = enableIntegrationsRepo.GetSingle(x => x.Id > 0);
        //    if (enabledIntegrations != null && !string.IsNullOrEmpty(enabledIntegrations.Integrations))
        //    {
        //        var integrations = JsonConvert.DeserializeObject<List<string>>(enabledIntegrations.Integrations);

        //        if (integrations.Count > 0 && integrations.Contains(Integrations.VISMA_LAKKS))
        //        {
        //            DBRepository<VismaLakksApiConfiguration> vismaLakksRep = new DBRepository<VismaLakksApiConfiguration>(tenant.DBName);
        //            var vismaLakksConfig = vismaLakksRep.GetSingle(x => x.Id != 0);
        //            if (vismaLakksConfig != null && !string.IsNullOrEmpty(vismaLakksConfig.API_Key) && !string.IsNullOrEmpty(vismaLakksConfig.API_Url))
        //            {
        //                SyncAllCustomersFromVismaIntoDigitool(vismaLakksConfig, tenant);

        //            }
        //        }
        //    }
        //}

        //public void ManuallyFixContactSyncForSuppliers(Tenant tenant)
        //{
        //    Console.WriteLine("Syncing all contacts..");


        //    VismaLakksApiConfiguration vismaLakksConfig = new VismaLakksApiConfiguration();
        //    vismaLakksConfig.API_Url = "https://crm.lakkspesialisten.no/";
        //    vismaLakksConfig.CompanyNo = 1;
        //    vismaLakksConfig.API_Key = "c86476c2-a4e2-4e12-9248-a8a6bfa906fd";
        //    var records = readAllRecordsFromVisma<VismaLakksContact>(vismaLakksConfig, "api/Contact");

        //    if (records.Count > 0)
        //    {
        //        DBRepository<Contact> contactRepo = new DBRepository<Contact>(tenant);
        //        var allContacts = contactRepo.GetMultiple(x => x.VismaBusiness_Id != null);


        //        DBRepository<Customer> customerRepo = new DBRepository<Customer>(tenant);
        //        var allCustomers = customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModelWithVismaBusniess>();

        //        foreach (var record in records)
        //        {
        //            if (record.ContactFor != null && record.ContactFor > 0)
        //            {
        //                var contactCustomer = allCustomers.FirstOrDefault(x => x.VismaBusiness_Associate_Id != null && x.VismaBusiness_Associate_Id == record.ContactFor);
        //                if (contactCustomer != null)
        //                {
        //                    try
        //                    {
        //                        var contact = allContacts.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.AssociateNo);
        //                        if (contact == null) contact = new Contact();

        //                        contact.VismaBusiness_Id = record.AssociateNo.ToString();
        //                        contact.Customer_Id = contactCustomer.Id;

        //                        string firstName = string.Empty;
        //                        string lastName = string.Empty;
        //                        CommonHelper.GetFirstAndLastNameFromName(record.Name, out firstName, out lastName);

        //                        contact.FirstName = firstName;
        //                        contact.LastName = lastName;
        //                        if (!string.IsNullOrEmpty(contact.Phone_Dialcode)) contact.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;

        //                        contact.Email = record.EmailAddress;
        //                        contact.Title = record.Title;
        //                        contact.MobilePhone = record.MobilePhone;
        //                        contact.Telephone = record.Phone;

        //                        contact.IsActive = true;
        //                        /* if (contact.Id == 0)
        //                         {
        //                             contactRepo.Add(contact);
        //                         }*/

        //                        if (contact.Id == 0)
        //                        {
        //                            contactRepo.Add(contact);
        //                        }
        //                        else
        //                        {
        //                            contactRepo.Update(contact);
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        Log.Error($"Tenant: {tenant.Domain}, SyncCustomersFromVismaIntoDigitool() - Failed to sync contact from visma : {record.AssociateNo}, error: {ex.ToString()}");
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        //public void SetAssociateNumberOnAllSuppliers(Tenant tenant)
        //{
        //    Console.WriteLine("Doing SetAssociateNumberOnAllSuppliers...");

        //    VismaLakksApiConfiguration vismaLakksConfig = new VismaLakksApiConfiguration();
        //    vismaLakksConfig.API_Url = "https://crm.lakkspesialisten.no/";
        //    vismaLakksConfig.CompanyNo = 1;
        //    vismaLakksConfig.API_Key = "c86476c2-a4e2-4e12-9248-a8a6bfa906fd";
        //    var actorRecords = readAllRecordsFromVisma<VismaLakksActor>(vismaLakksConfig, "api/Dme/Actor", true);

        //    var supplierActors = actorRecords.Where(x => ((x.SupNo != null && x.SupNo > 0) || (x.NwSupNo != null && x.NwSupNo > 0)));
        //    DBRepository<Customer> customerRepo = new DBRepository<Customer>(tenant);
        //    var allCustomers = customerRepo.GetMultiple(x => x.VismaBusiness_Id != null && x.VismaBusiness_Associate_Id == null);

        //    foreach (var record in supplierActors)
        //    {
        //        var supplierNumber = (record.SupNo != null && record.SupNo > 0) ? record.SupNo : ((record.NwSupNo != null && record.NwSupNo > 0) ? record.NwSupNo : 0);
        //        try
        //        {

        //            if (supplierNumber > 0)
        //            {
        //                var customer = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == supplierNumber);
        //                if(customer != null)
        //                {

        //                    customer.VismaBusiness_Associate_Id = record.ActNo;
        //                    customerRepo.Update(customer);
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine(ex.ToString());
        //        }
        //    }

        //}

        //public void Test()
        //{
        //    VismaLakksApiConfiguration vismaLakksConfig = new VismaLakksApiConfiguration();
        //    vismaLakksConfig.API_Url = "https://crm.lakkspesialisten.no/";
        //    vismaLakksConfig.CompanyNo = 1;
        //    vismaLakksConfig.API_Key = "c86476c2-a4e2-4e12-9248-a8a6bfa906fd";

        //    //var actorRecords = readAllRecordsFromVisma<VismaLakksActor>(vismaLakksConfig, "api/Dme/Actor", true);

        //    var records = readAllRecordsFromVisma<VismaLakksContact>(vismaLakksConfig, "api/Contact");
        //}

        public void SyncFromVismaLakks(Tenant tenant)
        {
            Log.Info("Lakks syncing is starting..");
            DBRepository<EnabledIntegration> enableIntegrationsRepo = new DBRepository<EnabledIntegration>(_configuration, tenant);
            var enabledIntegrations = enableIntegrationsRepo.GetSingle(x => x.Id > 0);
            if (enabledIntegrations != null && !string.IsNullOrEmpty(enabledIntegrations.Integrations))
            {
                var integrations = JsonConvert.DeserializeObject<List<string>>(enabledIntegrations.Integrations);

                if (integrations.Count > 0 && integrations.Contains(Integrations.VISMA_LAKKS))
                {
                    DBRepository<VismaLakksApiConfiguration> vismaLakksRep = new DBRepository<VismaLakksApiConfiguration>(_configuration, tenant);
                    var vismaLakksConfig = vismaLakksRep.GetSingle(x => x.Id != 0);
                    if (vismaLakksConfig != null && !string.IsNullOrEmpty(vismaLakksConfig.API_Key) && !string.IsNullOrEmpty(vismaLakksConfig.API_Url)
                        && (vismaLakksConfig.LastSyncedAt == null || vismaLakksConfig.LastSyncedAt.Value.Date != DateTime.Now.Date))
                    {
                        var currentTime = DateTime.Now;


                        var username = _configuration["Digitool_Username"];
                        var password = _configuration["Password"];
                        string accessToken = DigitoolAuthTokenHelper.AuthenticateForLakks(baseUrl, tenant.CustomerSubDomain, username, password);
                        if (!string.IsNullOrEmpty(accessToken))
                        {

                            var actorRecords = readAllRecordsFromVisma<VismaLakksActor>(vismaLakksConfig, "api/Dme/Actor", true);

                            var employeesActors = actorRecords.Where(x => (x.EmpNo != null && x.EmpNo > 0) || (x.NwEmpNo != null && x.NwEmpNo > 0));

                            //var customers = actorRecords.Where(x => ((x.CustNo != null && x.CustNo > 0) || (x.NwCustNo != null && x.NwCustNo > 0)) 
                            //                                    && ((x.SupNo == 0 || x.SupNo == null) || (x.NwSupNo == 0 || x.NwSupNo == null)));

                            var supplierActors = actorRecords.Where(x => ((x.SupNo != null && x.SupNo > 0) || (x.NwSupNo != null && x.NwSupNo > 0))
                                                                //removing this condition so all suppliers will get added as own record, eventhough they exists as customer, as asked by Kent on 10.11.2023
                                                                // && ((x.CustNo == 0 || x.CustNo == null) || (x.NwCustNo == 0 || x.NwCustNo == null))
                                                                );

                            token = accessToken;

                            SyncEmployeesFromVismaIntoDigitool(vismaLakksConfig, tenant, employeesActors);

                            SyncSuppliersFromVismaIntoDigitool(vismaLakksConfig, tenant, supplierActors);

                            SyncCustomersFromVismaIntoDigitool(vismaLakksConfig, tenant);

                            SyncContactsFromVismaIntoDigitool(vismaLakksConfig, tenant);

                            SyncProductsFromVismaIntoDigitool(vismaLakksConfig, tenant);

                            SyncProductPrices(vismaLakksConfig, tenant);

                            //29.4.2025: 25945 as said here we will stop syncing orders
                            //SyncOrdersFromVismaIntoDigitool(vismaLakksConfig, tenant);

                            vismaLakksConfig.LastSyncedAt = currentTime;
                            vismaLakksConfig = vismaLakksRep.Update(vismaLakksConfig);
                        }
                        else
                        {
                            Log.Error("NO Auth response returned!");
                        }
                    }
                }
            }
        }

        public void ReadEmployees()
        {
            VismaLakksApiConfiguration vismaLakksConfig = new VismaLakksApiConfiguration();
            vismaLakksConfig.API_Key = "c86476c2-a4e2-4e12-9248-a8a6bfa906fd";
            vismaLakksConfig.API_Url = "https://crm.lakkspesialisten.no/";
            vismaLakksConfig.CompanyNo = 1;

            var actorRecords = readAllRecordsFromVisma<VismaLakksActor>(vismaLakksConfig, "api/Dme/Actor", true);

            var employeesActors = actorRecords.Where(x => (x.EmpNo != null && x.EmpNo > 0) || (x.NwEmpNo != null && x.NwEmpNo > 0));
        }

        public void SyncEmployeesFromVismaIntoDigitool(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant, IEnumerable<VismaLakksActor> vismaLakksEmployeeActors)
        {
            Log.Info("Syncing all employees..");
            var records = readAllRecordsFromVisma<VismaLakksEmployee>(vismaLakksConfig, "api/Employee", true);
            if (records.Count > 0)
            {
                DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
                string digitoolAdminConnString = "Server=vm-avaliacrm\\SQLEXPRESS;initial catalog=DigitoolAdmin;User Id=developer;Password=VNXpp9wXjRbweAfr7kfY4QJK;MultipleActiveResultSets=True;TrustServerCertificate=true;";

                AdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(digitoolAdminConnString);
                var allUsers = userRepo.GetAll();

                foreach (var record in records)
                {
                    if (string.IsNullOrEmpty(record.EmailAddress) || string.IsNullOrWhiteSpace(record.EmailAddress))
                    {
                        record.EmailAddress = $"temp{record.EmployeeNo}@lakkspesialisten.no";
                    }
                    try
                    {
                        var user = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.EmployeeNo);

                        if (user == null || user.Id == 0)
                        {
                            user = new User();

                            user.VismaBusiness_Id = record.EmployeeNo.ToString();
                            user.Employee_Number = record.EmployeeNo.ToString();
                            user.IsVismaSeller = false;

                            var vismaActor = vismaLakksEmployeeActors.FirstOrDefault(x => x.EmpNo != null && x.EmpNo == record.EmployeeNo);
                            if (vismaActor != null)
                            {
                                if (vismaActor.TSGrNo != null && vismaActor.TSGrNo >= 0)
                                {
                                    user.IsVismaSeller = false;
                                    user.IsSystemUser = false;
                                }
                                else
                                {
                                    user.IsVismaSeller = true;
                                    user.IsSystemUser = true;
                                }
                            }

                            var addressFields = new List<string>() { record.AddressLine1, record.AddressLine2, record.PostalArea, record.PostCode };
                            user.Address = string.Join(" ", addressFields.Where(x => !string.IsNullOrEmpty(x)));

                            user.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
                            user.Mobile = record.MobilePhone;
                            user.Email = record.EmailAddress;
                            user.UserName = record.EmailAddress;
                            user.Name = record.Name;
                            user.Is_Employee = true;
                            user.Initial = CommonHelper.GetInitialFromName(user.Name);

                            var url = $"api/users";
                            var isPutMethod = false;
                            //I think it is enough to sync only new users
                            if (user.Id == 0)
                            {
                                user.Is_Active = true;

                                //add systemUser
                                SystemUser systemUser = new SystemUser();
                                systemUser.IsSharePointUser = true;
                                systemUser.AuthenticationMethod = 1;//sharepoint login
                                systemUser.Email = user.UserName;
                                systemUser.UserName = user.UserName;
                                systemUser.Name = user.Name;
                                var serviceCallForSystemUser = new ServiceCallHelper<object>(baseUrl, "api/systemusers/create_new", token, systemUser, false);


                                // here I don't used User class, becuse in response date fields returned as string type

                                var serviceCall = new ServiceCallHelper<object>(baseUrl, url, token, user, isPutMethod);
                                if (serviceCall.Response != null)
                                {
                                    ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                                }

                                Thread.Sleep(1000);
                            }
                            //else
                            //{
                            //    url += $"/{user.Id}";
                            //    isPutMethod = true;
                            //}
                        }
                        else
                        {
                            var addressFields = new List<string>() { record.AddressLine1, record.AddressLine2, record.PostalArea, record.PostCode };
                            user.Address = string.Join(" ", addressFields.Where(x => !string.IsNullOrEmpty(x)));

                            user.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
                            user.Mobile = record.MobilePhone;
                            user.Email = record.EmailAddress;
                            user.UserName = record.EmailAddress;
                            user.Name = record.Name;
                            user.Is_Employee = true;
                            user.Initial = CommonHelper.GetInitialFromName(user.Name);

                            var vismaActor = vismaLakksEmployeeActors.FirstOrDefault(x => x.EmpNo != null && x.EmpNo == record.EmployeeNo);
                            if (vismaActor != null)
                            {
                                if (vismaActor.TSGrNo != null && vismaActor.TSGrNo > 0)
                                {
                                    user.IsVismaSeller = false;
                                    user.IsSystemUser = false;
                                }
                                else
                                {
                                    user.IsVismaSeller = true;
                                    user.IsSystemUser = true;
                                }
                            }
                            userRepo.Update(user);

                            //update systemConfig
                            if (!string.IsNullOrEmpty(user.UserName) && (user.IsVismaSeller == null || user.IsVismaSeller == false))
                            {
                                var systemUser = systemUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName)
                                                                                            && x.UserName.ToLower() == user.UserName.ToLower());
                                if (systemUser != null)
                                {
                                    systemUser.Name = user.Name;
                                    systemUser.Email = user.Email;
                                    systemUser.Phone = user.Mobile;
                                    systemUserRepository.Update(systemUser);
                                }
                                else
                                {
                                    systemUser = new SystemUser();
                                    systemUser.UserName = user.UserName;
                                    systemUser.Name = user.Name;
                                    systemUser.Email = user.Email;
                                    systemUser.IsSharePointUser = true;
                                    systemUser.AuthenticationMethod = 1;//sharepoint login
                                    systemUser.Phone = user.Mobile;
                                    var tenants = new List<string>();
                                    tenants.Add(tenant.CustomerSubDomain);
                                    systemUser.Tenants = JsonConvert.SerializeObject(tenants);
                                    systemUserRepository.Add(systemUser);
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("SyncEmployeesFromVismaIntoDigitool() " + ex.ToString());
                    }
                }
            }
        }



        //public void SyncAllCustomersFromVismaIntoDigitool(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        //{
        //    Log.Info("Syncing all customers..");
        //    var records = readAllRecordsFromVisma<VismaLakksCustomer>(vismaLakksConfig, "api/Customer");

        //    if (records.Count > 0)
        //    {
        //        DBRepository<Customer> customerRepo = new DBRepository<Customer>(tenant.DBName);
        //        DBRepository<CustomerSaleType> customerSaleTypeRepo = new DBRepository<CustomerSaleType>(tenant.DBName);
        //        DBRepository<User> userRepo = new DBRepository<User>(tenant.DBName);
        //        var allUsers = userRepo.GetAll();

        //        var allCustomers = customerRepo.GetMultiple(x => x.VismaBusiness_Id != null);

        //        foreach (var record in records)
        //        {

        //            try
        //            {
        //                var customer = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.CustomerNo);
        //                if (customer == null) customer = new Customer();

        //                customer.VismaBusiness_Id = record.CustomerNo.ToString();
        //                customer.OrganizationNumber = record.CompanyNo;
        //                customer.Custom_Number = record.CustomerNo;
        //                customer.VismaBusiness_Associate_Id = record.AssociateNo;

        //                customer.Name = record.Name;

        //                customer.Email = record.EmailAddress;
        //                customer.Invoice_Email = record.EmailAddress;

        //                if (string.IsNullOrEmpty(customer.Phone_Dialcode)) customer.Phone_Dialcode = "+47";
        //                customer.Phone = record.Phone;

        //                customer.Address = record.AddressLine1;
        //                customer.PostCode = record.PostCode;
        //                customer.City = record.PostalArea;

        //                customer.Description = record.Information1;

        //                if (record.SellerNo != null && record.SellerNo != 0)
        //                {
        //                    var userObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.SellerNo);
        //                    if (userObj != null)
        //                    {
        //                        customer.ResponsibleId = userObj.Id;
        //                    }
        //                }

        //                var url = $"api/customers";
        //                var isPutMethod = false;
        //                if (customer.Id == 0)
        //                {
        //                    customer.PaymentMethod = Constants.CUSTOMER_PAYMENT_METHOD_EMAIL;
        //                    customer.Language = "no";
        //                    customer.IsActive = true;
        //                    customer.IsCustomer = true;
        //                    customerRepo.Add(customer);
        //                }
        //                else
        //                {
        //                    url += $"/{customer.Id}";
        //                    isPutMethod = true;
        //                    customerRepo.Update(customer);
        //                }
        //                //Log.Info("making call to Digitool api : " + url);
        //                //var serviceCall = new ServiceCallHelper<Customer>(baseUrl, url, token, customer, isPutMethod);
        //                //if (serviceCall.Response != null)
        //                //{
        //                //    ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
        //                //}

        //            }
        //            catch (Exception ex)
        //            {
        //                Log.Error($"Tenant: {tenant.Domain}, SyncCustomersFromVismaIntoDigitool() - Failed to sync customer from visma : {record.CustomerNo}, error: {ex.ToString()}");
        //            }

        //            Thread.Sleep(1000);
        //        }
        //    }
        //}

        //public void TestCustomerUpdate(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        //{
        //    Log.Info("Syncing all customers..");
        //    var records = readAllRecordsFromVisma<VismaLakksCustomer>(vismaLakksConfig, "api/Customer/10486");

        //    if (records.Count > 0)
        //    {
        //        DBRepository<Customer> customerRepo = new DBRepository<Customer>(tenant.DBName);
        //        DBRepository<CustomerSaleType> customerSaleTypeRepo = new DBRepository<CustomerSaleType>(tenant.DBName);
        //        DBRepository<User> userRepo = new DBRepository<User>(tenant.DBName);
        //        var allUsers = userRepo.GetAll();

        //        var allCustomers = customerRepo.GetMultiple(x => x.VismaBusiness_Id != null);

        //        foreach (var record in records)
        //        {

        //            try
        //            {
        //                var customer = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.CustomerNo);
        //                if (customer == null) customer = new Customer();

        //                customer.VismaBusiness_Id = record.CustomerNo.ToString();
        //                customer.OrganizationNumber = record.CompanyNo;
        //                customer.Custom_Number = record.CustomerNo;
        //                customer.VismaBusiness_Associate_Id = record.AssociateNo;

        //                customer.Name = record.Name;

        //                customer.Email = record.EmailAddress;
        //                customer.Invoice_Email = record.EmailAddress;

        //                if (string.IsNullOrEmpty(customer.Phone_Dialcode)) customer.Phone_Dialcode = "+47";
        //                customer.Phone = record.Phone;

        //                customer.Address = record.AddressLine1;
        //                customer.PostCode = record.PostCode;
        //                customer.City = record.PostalArea;

        //                customer.Description = record.Information1;

        //                if (record.SellerNo != null && record.SellerNo != 0)
        //                {
        //                    var userObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.SellerNo);
        //                    if (userObj != null)
        //                    {
        //                        customer.ResponsibleId = userObj.Id;
        //                    }
        //                }

        //                var url = $"api/customers";
        //                var isPutMethod = false;
        //                if (customer.Id == 0)
        //                {
        //                    customer.PaymentMethod = Constants.CUSTOMER_PAYMENT_METHOD_EMAIL;
        //                    customer.Language = "no";
        //                    customer.IsActive = true;
        //                    customer.IsCustomer = true;
        //                }
        //                else
        //                {
        //                    url += $"/{customer.Id}";
        //                    isPutMethod = true;
        //                }
        //                Log.Info("making call to Digitool api : " + url);
        //                token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyX3VzZXJuYW1lIjoicnViYW5AcHJvY2Vzc2RyaXZlLmNvbSIsInVzZXJfaWQiOiIzIiwiaXNfYWRtaW4iOiJGYWxzZSIsInVzZXJfcm9sZSI6IiIsImZyb21fcHdhIjoiRmFsc2UiLCJkb21haW4iOiJ1cmRhbCIsImRibmFtZSI6IlVyZGFsIiwiaXNfc2hhcmVwb2ludF91c2VyIjoiVHJ1ZSIsImF2YWlsYWJsZV90ZW5hbnRzIjoie1widXJkYWxcIjpcIlByb2Nlc3NEcml2ZVwiLFwiYXZhbGlhX25vXCI6XCJBdmFsaWFcIixcInByb2Nlc3Nkcml2ZV90ZXN0X2NvbVwiOlwiUEQgdGVzdCAxXCJ9IiwiaXNfc2hhcmVwb2ludF91c2VyX2Zyb21fYW5vdGhlcl9kb21haW4iOiJGYWxzZSIsImlzX2V4dGVybmFsX2VtcGxveWVlIjoiRmFsc2UiLCJqdGkiOiIyNjJjOWQ0Ni1lOTk5LTRlYTEtYWMyNi1mNjY4ZGQ1MGU3YjIiLCJuYmYiOjE3MDU3NDIxNDcsImV4cCI6MTcwNjI2MDU0NywiaXNzIjoiQXZhbGlhQVMiLCJhdWQiOiJTeXN0ZW1Vc2VycyJ9.nC34UI-fGpGexWUnxDF-8BbJNNEcIhHVhLmcqTG7XxU";
        //                var serviceCall = new ServiceCallHelper<Customer>("https://localhost:44315/", url, token, customer, isPutMethod);
        //                if (serviceCall.Response != null)
        //                {
        //                    ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
        //                }

        //            }
        //            catch (Exception ex)
        //            {
        //                Log.Error($"Tenant: {tenant.Domain}, SyncCustomersFromVismaIntoDigitool() - Failed to sync customer from visma : {record.CustomerNo}, error: {ex.ToString()}");
        //            }

        //            Thread.Sleep(1000);
        //        }
        //    }
        //}

        public void SyncCustomersFromVismaIntoDigitool(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        {
            Log.Info("Syncing all customers..");
            var records = readAllRecordsFromVisma<VismaLakksCustomer>(vismaLakksConfig, "api/Customer");

            if (records.Count > 0)
            {
                DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
                DBRepository<CustomerSaleType> customerSaleTypeRepo = new DBRepository<CustomerSaleType>(_configuration, tenant);
                DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
                var allUsers = userRepo.GetAll();

                var allCustomers = customerRepo.GetMultiple(x => x.VismaBusiness_Id != null);

                foreach (var record in records)
                {

                    try
                    {
                        var customer = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.CustomerNo);
                        if (customer == null) customer = new Customer();

                        customer.VismaBusiness_Id = record.CustomerNo.ToString();
                        customer.OrganizationNumber = record.CompanyNo;
                        customer.Custom_Number = record.CustomerNo;
                        customer.VismaBusiness_Associate_Id = record.AssociateNo;

                        customer.Name = record.Name;

                        customer.Email = record.EmailAddress;
                        customer.Invoice_Email = record.EmailAddress;

                        if (string.IsNullOrEmpty(customer.Phone_Dialcode)) customer.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;

                        if(!string.IsNullOrEmpty(record.Phone) && !string.IsNullOrWhiteSpace(record.Phone))
                        {
                            customer.Phone = record.Phone;
                        }

                        customer.Address = record.AddressLine1;
                        customer.PostCode = record.PostCode;
                        customer.City = record.PostalArea;

                        customer.Description = record.Information1;

                        if (record.SellerNo != null && record.SellerNo != 0)
                        {
                            var userObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.SellerNo);
                            if (userObj != null)
                            {
                                customer.ResponsibleId = userObj.Id;
                            }
                        }

                        var url = $"api/customers";
                        var isPutMethod = false;
                        if (customer.Id == 0)
                        {
                            customer.PaymentMethod = Constants.CUSTOMER_PAYMENT_METHOD_EMAIL;
                            customer.Language = "no";
                            customer.IsActive = true;
                            customer.IsCustomer = true;
                        }
                        else
                        {
                            url += $"/{customer.Id}";
                            isPutMethod = true;
                        }
                        Log.Info("making call to Digitool api : " + url);
                        var serviceCall = new ServiceCallHelper<Customer>(baseUrl, url, token, customer, isPutMethod);
                        if (serviceCall.Response != null)
                        {
                            ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                        }

                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Tenant: {tenant.Domain}, SyncCustomersFromVismaIntoDigitool() - Failed to sync customer from visma : {record.CustomerNo}, error: {ex.ToString()}");
                    }

                    Thread.Sleep(1000);
                }
            }
        }

        public void SyncSuppliersFromVismaIntoDigitool(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant, IEnumerable<VismaLakksActor> vismaLakksSupplierActors)
        {
            if (vismaLakksSupplierActors.Any())
            {
                DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
                var allCustomers = customerRepo.GetMultiple(x => x.VismaBusiness_Id != null);

                foreach (var record in vismaLakksSupplierActors)
                {
                    var supplierNumber = (record.SupNo != null && record.SupNo > 0) ? record.SupNo : ((record.NwSupNo != null && record.NwSupNo > 0) ? record.NwSupNo : 0);
                    try
                    {

                        if (supplierNumber > 0)
                        {
                            var customer = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == supplierNumber) ?? new Customer();

                            customer.VismaBusiness_Id = supplierNumber.ToString();
                            customer.Custom_Number = supplierNumber;

                            customer.VismaBusiness_Associate_Id = record.ActNo;

                            customer.Name = record.Nm;

                            customer.Email = record.MailAd;
                            if (!string.IsNullOrEmpty(customer.Email)) customer.Email = customer.Email.Trim();
                            customer.Invoice_Email = customer.Email;

                            if (string.IsNullOrEmpty(customer.Phone_Dialcode)) customer.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
                            customer.Phone = record.Phone;

                            if (!string.IsNullOrEmpty(customer.Phone)) customer.Phone = customer.Phone.Trim();

                            customer.Address = record.Ad1;
                            if (!string.IsNullOrEmpty(customer.Address)) customer.Address = customer.Address.Trim();

                            if (string.IsNullOrEmpty(customer.Address)) customer.Address = record.Ad2;
                            if (!string.IsNullOrEmpty(customer.Address)) customer.Address = customer.Address.Trim();

                            customer.City = record.PArea;

                            var url = $"api/customers";
                            var isPutMethod = false;
                            if (customer.Id == 0)
                            {
                                customer.PaymentMethod = Constants.CUSTOMER_PAYMENT_METHOD_EMAIL;
                                customer.Language = "no";
                                customer.IsSupplier = true;
                                customer.IsActive = true;
                            }
                            else
                            {
                                url += $"/{customer.Id}";
                                isPutMethod = true;
                            }
                            Log.Info("making call to Digitool api : " + url);
                            var serviceCall = new ServiceCallHelper<Customer>(baseUrl, url, token, customer, isPutMethod);
                            if (serviceCall.Response != null)
                            {
                                ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Tenant: {tenant.Domain}, SyncSuppliersFromVismaIntoDigitool() - Failed to sync supplier from visma : {supplierNumber}, error: {ex.ToString()}");
                    }

                }
            }
        }

        public void SyncContactsFromVismaIntoDigitool(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        {
            Log.Info("Syncing all contacts..");
            var records = readAllRecordsFromVisma<VismaLakksContact>(vismaLakksConfig, "api/Contact");

            if (records.Count > 0)
            {
                DBRepository<Contact> contactRepo = new DBRepository<Contact>(_configuration, tenant);
                var allContacts = contactRepo.GetMultiple(x => x.VismaBusiness_Id != null);


                DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
                var allCustomers = customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModelWithVismaBusniess>();

                foreach (var record in records)
                {
                    if (record.ContactFor != null && record.ContactFor > 0)
                    {
                        var contactCustomers = allCustomers.Where(x => x.VismaBusiness_Associate_Id != null && x.VismaBusiness_Associate_Id == record.ContactFor);
                        if(contactCustomers != null)
                        {
                            foreach (var contactCustomer in contactCustomers)
                            {
                                if (contactCustomer != null)
                                {
                                    try
                                    {
                                        var contact = allContacts.FirstOrDefault(x => x.Customer_Id == contactCustomer.Id && !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == record.AssociateNo);
                                        if (contact == null) contact = new Contact();

                                        contact.VismaBusiness_Id = record.AssociateNo.ToString();
                                        contact.Customer_Id = contactCustomer.Id;

                                        string firstName = string.Empty;
                                        string lastName = string.Empty;
                                        CommonHelper.GetFirstAndLastNameFromName(record.Name, out firstName, out lastName);

                                        contact.FirstName = firstName;
                                        contact.LastName = lastName;
                                        if (!string.IsNullOrEmpty(contact.Phone_Dialcode)) contact.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;

                                        contact.Email = record.EmailAddress;
                                        contact.Title = record.Title;
                                        contact.MobilePhone = record.MobilePhone;
                                        contact.Telephone = record.Phone;

                                        contact.IsActive = true;
                                        /* if (contact.Id == 0)
                                         {
                                             contactRepo.Add(contact);
                                         }*/

                                        var url = $"api/contacts";
                                        var isPutMethod = false;
                                        if (contact.Id == 0)
                                        {
                                            contact.IsActive = true;
                                        }
                                        else
                                        {
                                            url += $"/{contact.Id}";
                                            isPutMethod = true;
                                        }

                                        var serviceCall = new ServiceCallHelper<Contact>(baseUrl, url, token, contact, isPutMethod);
                                        if (serviceCall.Response != null)
                                        {
                                            ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error($"Tenant: {tenant.Domain}, SyncCustomersFromVismaIntoDigitool() - Failed to sync contact from visma : {record.AssociateNo}, error: {ex.ToString()}");
                                    }
                                }

                                Thread.Sleep(1000);
                            }
                        }
                    }
                }
            }
        }

        public void SyncProductsFromVismaIntoDigitool(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        {
            Log.Info("Syncing products...");

            //var records = readAllRecordsFromVisma<VismaLakksProduct>(vismaLakksConfig, "api/Product");

            //if (records.Count > 0)
            //{
            DBRepository<Product> productRepo = new DBRepository<Product>(_configuration, tenant);
            var allProducts = productRepo.GetAll();

            int recordsCount = 0;

            var limit = 1000;
            var offset = 8000;//need to be set back to 0

            var hasNextPage = true;

            int count = 0;

            while (hasNextPage)
            {
                hasNextPage = false;

                var urlWithQueryParam = $"api/Product?limit={limit}&offset={offset}";

                if (vismaLakksConfig.LastSyncedAt != null)
                {
                    urlWithQueryParam += $"&changedDate={vismaLakksConfig.LastSyncedAt.Value.AddDays(-1).ToString("yyyy-MM-dd HH:mm")}";
                }

                Log.Info("Making request : " + urlWithQueryParam);

                var responseString = MakeAPIRequest(vismaLakksConfig, "GET", urlWithQueryParam, null).Result;
                var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksProduct>>(responseString);
                if (response != null)
                {
                    if (response.Item != null && response.Item.Count > 0)
                    {
                        Log.Info("Current items count = " +  response.Item.Count);
                        recordsCount = recordsCount + response.Item.Count;

                        Log.Info("Records count so far =" + recordsCount);

                        foreach (var record in response.Item)
                        {
                            try
                            {
                                var product = allProducts.FirstOrDefault(x => !string.IsNullOrEmpty(x.Number) && x.Number == record.ProductNo);

                                if (product == null) product = new Product();

                                product.VismaBusiness_Id = record.ProductNo;

                                product.Number = record.ProductNo;
                                product.Name = record.Description;
                                product.Barcode = record.EanItemNo;
                                product.UniMicro_Id = record.DefaultSalesUnitsNo ?? 0;
                                product.EarningGroupId = record.Group12;

                                // productRepo.Add(product);

                                //get price matrix and set 
                                var priceMatrix = GetProductPriceMatrix(vismaLakksConfig, record.ProductNo);
                                if (priceMatrix != null)
                                {
                                    product.CostPrice = priceMatrix.CostPriceInCurrency;
                                    product.SalesPrice = priceMatrix.SalesPrice1InCurrency;
                                    product.VATId = 25;
                                    if (product.VATId != null && product.VATId != 0 && product.SalesPrice != null && product.SalesPrice != 0)
                                    {
                                        product.SalesPriceIncVat = product.SalesPrice + (product.SalesPrice * product.VATId / 100);
                                    }
                                }

                                count++;

                                var url = $"api/products";
                                var isPutMethod = false;
                                if (product.Id == 0)
                                {
                                    product.IsActive = true;
                                    product.StockItem = true;

                                    product.CreatedAt = DateTime.Now;
                                    product.UpdatedAt = DateTime.Now;

                                    product = productRepo.Add(product);
                                    Log.Info($"{count}) {product.Id} newly added!");
                                }
                                else
                                {
                                    url += $"/{product.Id}";
                                    isPutMethod = true;

                                    product.UpdatedAt = DateTime.Now;

                                    productRepo.Update(product);
                                    Log.Info($"{count}) {product.Id} is updated!");
                                }

                                // here I don't used User class, becuse in response date fields returned as string type

                               // var serviceCall = new ServiceCallHelper<object>(baseUrl, url, token, product, isPutMethod);//19.03.2025 - commenting this our for better speed
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"Tenant: {tenant.Domain}, SyncProductsFromVismaIntoDigitool() - Failed to sync product from visma : {record.ProductNo}, error: {ex.ToString()}");
                            }
                        }
                    }
                    if (response.Meta != null && response.Meta.Total > 0)
                    {
                        if (recordsCount < response.Meta.Total)
                        {
                            hasNextPage = true; // for testing set it as false
                            offset += 1000;
                        }
                    }
                }

                Thread.Sleep(2000);
            }
        }

        public VismaLakksProductPriceMatrix GetProductPriceMatrix(VismaLakksApiConfiguration vismaLakksConfig, string productNo)
        {
            if (!string.IsNullOrEmpty(productNo))
            {
                string url = $"api/PriceMatrix?productNo={productNo}";
                var response = MakeAPIRequest(vismaLakksConfig, "GET", url, null).Result;
                if (!string.IsNullOrEmpty(response))
                {
                    var matrixesResult = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksProductPriceMatrix>>(response);
                    if(matrixesResult != null && matrixesResult.Item != null)
                    {
                        var matrixes = matrixesResult.Item;
                        if (matrixes != null && matrixes.Count > 0)
                        {
                            matrixes = matrixes.OrderByDescending(x => x.ChangedDate).ToList();
                            var matrixForProduct = matrixes.FirstOrDefault(x => !string.IsNullOrEmpty(x.ProductNo) && x.ProductNo == productNo && x.CustomerNo == 0 && x.SupplierNo == 0);
                            return matrixForProduct;
                        }
                    }
                }
               
            }
            return null;
        }

        public void SyncProductPrices(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        {
            DBRepository<Product> productRepo = new DBRepository<Product>(_configuration, tenant);

            Log.Info("Syncing SyncProductPrices()..");

            string url = "api/PriceMatrix";
            var matrixes = readAllRecordsFromVisma<VismaLakksProductPriceMatrix>(vismaLakksConfig, url);
            if (matrixes != null && matrixes.Count > 0)
            {
                matrixes = matrixes.OrderBy(x => x.ChangedDate).ToList();
                var matrixForProducts = matrixes.Where(x => !string.IsNullOrEmpty(x.ProductNo) && x.CustomerNo == 0 && x.SupplierNo == 0);
                foreach (var priceMatrix in matrixForProducts)
                {
                    try
                    {
                        var productObj = productRepo.GetSingle(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && x.VismaBusiness_Id == priceMatrix.ProductNo);
                        if (productObj != null)
                        {

                            productObj.CostPrice = priceMatrix.CostPriceInCurrency;
                            productObj.SalesPrice = priceMatrix.SalesPrice1InCurrency;
                            productObj.VATId = 25;
                            if (productObj.VATId != null && productObj.VATId != 0 && productObj.SalesPrice != null && productObj.SalesPrice != 0)
                            {
                                productObj.SalesPriceIncVat = productObj.SalesPrice + (productObj.SalesPrice * productObj.VATId / 100);
                            }

                            var productUpdateUrl = $"api/products";
                            var isPutMethod = false;
                            if (productObj.Id == 0)
                            {
                                productObj.IsActive = true;
                                productObj.StockItem = true;

                                productObj.CreatedAt = DateTime.Now;
                                productObj.UpdatedAt = DateTime.Now;

                                productRepo.Add(productObj);
                            }
                            else
                            {
                                url += $"/{productObj.Id}";
                                isPutMethod = true;

                                productObj.UpdatedAt = DateTime.Now;

                                productRepo.Update(productObj);
                            }

                            // here I don't used User class, becuse in response date fields returned as string type

                            //var serviceCall = new ServiceCallHelper<object>(baseUrl, productUpdateUrl, token, productObj, isPutMethod);
                        }
                    }
                    catch(Exception ex)
                    {
                        Log.Error($"SyncProductPrices(): ProductNo: {priceMatrix.ProductNo} : " + ex.ToString());
                    }
                }
            }
        }

        public void SyncOrdersFromVismaIntoDigitool(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        {
            Log.Info("Syncing orders..");

            DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
            DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
            DBRepository<Contact> contactRepo = new DBRepository<Contact>(_configuration, tenant);
            DBRepository<CurrencyList> currencyRepocurrencyRepo = new DBRepository<CurrencyList>(_configuration, tenant);
            DBRepository<Product> productRepo = new DBRepository<Product>(_configuration, tenant);

            var allVismaCustomers = customerRepo.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithVismaBusniess>(x => !string.IsNullOrEmpty(x.VismaBusiness_Id));
            var allVismaEmployees = userRepo.GetMultipleWithProjection<DTO_UserimplifiedModelWithVismaBusniess>(x => !string.IsNullOrEmpty(x.VismaBusiness_Id));
            var nokCurrency = currencyRepocurrencyRepo.GetSingle(x => x.Name == "NOK");
            var allVismaContacts = contactRepo.GetMultipleWithProjection<DTO_ContactSimplifiedModelWithVismaBusniess>(x => !string.IsNullOrEmpty(x.VismaBusiness_Id));
            var allProducts = productRepo.GetAllWithProjection<DTO_ProductSimplifiedModelWithVismaBusniess>();

            var records = readAllRecordsFromVisma<VismaLakksOrder>(vismaLakksConfig, "api/SalesOrder");

            if (records.Count > 0)
            {
                // sync orders
                var vismaOrders = records.Where(x => x.OrderType == null || x.OrderType != 5);
                if (vismaOrders.Any())
                {
                    DBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, tenant);
                    DBRepository<OrderProduct> orderProductRepo = new DBRepository<OrderProduct>(_configuration, tenant);
                    DBRepository<OrderType> orderTypeRepo = new DBRepository<OrderType>(_configuration, tenant);

                    var defaultOrderType = orderTypeRepo.GetSingle(x => x.IsDefault == true);

                    // save order and get the Id and save order lines
                    foreach (var record in vismaOrders)
                    {
                        try
                        {
                            var orderNo = record.OrderNo.ToString();

                            var orderObj = orderRepository.GetSingle(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && x.VismaBusiness_Id == orderNo);
                            orderObj = mapVismaOrderToDigitoolOrder(record, orderObj, allVismaCustomers, allVismaEmployees, allVismaContacts, defaultOrderType, nokCurrency);
                            // save order!
                            var url = $"api/orders";
                            var isPutMethod = false;
                            if (orderObj.Id != 0)
                            {
                                url += $"/{orderObj.Id}";
                                isPutMethod = true;
                            }

                            var serviceCall = new ServiceCallHelper<DTO_Identity>(baseUrl, url, token, orderObj, isPutMethod);
                            if (serviceCall.Response != null)
                            {
                                var savedOrder = serviceCall.Response;
                                if (record.Orderlines.Any())
                                {
                                    List<OrderProduct> orderProducts = new List<OrderProduct>();

                                    var currentOrderProducts = orderProductRepo.GetMultiple(x => x.OrderId == savedOrder.Id);
                                    foreach (var orderLine in record.Orderlines)
                                    {
                                        var orderProduct = currentOrderProducts.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == orderLine.LineNo);
                                        var orderProductObj = mapVismaOrderLineToDigitoolOrderOverview(savedOrder.Id, orderProduct, orderLine, allProducts.ToList());
                                        orderProducts.Add(orderProductObj);
                                    }
                                    // save order lines!
                                    var orderLineService = new ServiceCallHelper<object>(baseUrl, $"api/orderproducts/bulk_save/{savedOrder.Id}?fromVismaLakksSync=true", token, orderProducts, false);
                                    if (serviceCall.Response != null)
                                    {
                                        // saved the order lines!
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"Tenant: {tenant.Domain}, SyncOrdersFromVismaIntoDigitool() - Failed to sync order from visma : {record.OrderNo}, error: {ex.ToString()}");
                        }

                        Thread.Sleep(2000);
                    }
                }

                // sync offers 
                // #19328 --> consider order type 5 as offers
                var vismaoffers = records.Where(x => x.OrderType != null && x.OrderType == 5);
                if (vismaoffers.Any())
                {
                    DBRepository<Offer> offerRepository = new DBRepository<Offer>(_configuration, tenant);
                    DBRepository<OfferProduct> offerProductRepo = new DBRepository<OfferProduct>(_configuration, tenant);

                    var allOrderProducts = offerProductRepo.GetAllWithProjection<DTO_OfferProductSimplifiedModelWithVismaSync>();

                    foreach (var record in vismaoffers)
                    {
                        try
                        {
                            var orderNo = record.OrderNo.ToString();

                            var offerObj = offerRepository.GetSingle(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && x.VismaBusiness_Id == orderNo);
                            offerObj = mapVismaOrderToDigitoolOffer(record, offerObj, allVismaCustomers, allVismaEmployees, allVismaContacts, nokCurrency);
                            // save order!
                            var url = $"api/offer";
                            var isPutMethod = false;
                            if (offerObj.Id != 0)
                            {
                                url += $"/{offerObj.Id}";
                                isPutMethod = true;
                            }

                            var serviceCall = new ServiceCallHelper<DTO_Identity>(baseUrl, url, token, offerObj, isPutMethod);
                            if (serviceCall.Response != null)
                            {
                                var savedOrder = serviceCall.Response;
                                if (record.Orderlines.Any())
                                {
                                    List<OfferProduct> offerProducts = new List<OfferProduct>();
                                    var currentOfferProducts = offerProductRepo.GetMultiple(x => x.OrderId == savedOrder.Id);
                                    foreach (var orderLine in record.Orderlines)
                                    {
                                        decimal? vat = 0;
                                        var offerProduct = currentOfferProducts.FirstOrDefault(x => x.VismaBusiness_Id == orderLine.LineNo.ToString());
                                        var offerProductObj = mapVismaOrderLineToDigitoolOfferOrderOverview(savedOrder.Id, offerProduct, orderLine, allProducts.ToList(), out vat);
                                        offerProducts.Add(offerProductObj);
                                    }

                                    // offer product vat set from visma order line, missing in bulk save 

                                    // save order lines!
                                    var orderLineService = new ServiceCallHelper<object>(baseUrl, $"api/offerproducts/bulk_save/{savedOrder.Id}?fromVismaLakksSync=true", token, offerProducts, false);
                                    if (serviceCall.Response != null)
                                    {
                                        // saved the order lines!
                                    }
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                }
            }
        }

        public void SyncOrdersFromVismaIntoDigitoolFirstTime(VismaLakksApiConfiguration vismaLakksConfig, Tenant tenant)
        {
            DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
            DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
            DBRepository<Contact> contactRepo = new DBRepository<Contact>(_configuration, tenant);
            DBRepository<CurrencyList> currencyRepocurrencyRepo = new DBRepository<CurrencyList>(_configuration, tenant);
            DBRepository<Product> productRepo = new DBRepository<Product>(_configuration, tenant);

            var allVismaCustomers = customerRepo.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithVismaBusniess>(x => x.VismaBusiness_Id != null);
            var allVismaEmployees = userRepo.GetMultipleWithProjection<DTO_UserimplifiedModelWithVismaBusniess>(x => x.VismaBusiness_Id != null);
            var nokCurrency = currencyRepocurrencyRepo.GetSingle(x => x.Name == "NOK");
            var allVismaContacts = contactRepo.GetMultipleWithProjection<DTO_ContactSimplifiedModelWithVismaBusniess>(x => x.VismaBusiness_Id != null); // VISMA Id is missing on Contact make sure!
            var allProducts = productRepo.GetAllWithProjection<DTO_ProductSimplifiedModelWithVismaBusniess>();

            // var records = readAllRecordsFromVisma<VismaLakksOrder>(vismaLakksConfig, "api/SalesOrder");

            var limit = 1000;
            var offset = 0;

            var hasNextPage = true;

            int readCount = 0;

            while (hasNextPage)
            {
                hasNextPage = false;

                var urlWithQueryParam = $"api/SalesOrder?limit={limit}&offset={offset}&createdDate={DateTime.Now.AddMonths(-24).ToString("yyyy-MM-dd HH:mm")}";

                if (vismaLakksConfig.LastSyncedAt != null)
                {
                    urlWithQueryParam += $"&changedDate={vismaLakksConfig.LastSyncedAt.Value.ToString("yyyy-MM-dd HH:mm")}";
                }

                var responseStringForMainItems = MakeAPIRequest(vismaLakksConfig, "GET", urlWithQueryParam, null).Result;
                var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrder>>(responseStringForMainItems);

                if (response != null)
                {
                    if (response.Item != null && response.Item.Count > 0)
                    {
                        var records = response.Item;
                        readCount = readCount + records.Count;

                        if (records.Count > 0)
                        {
                            // sync orders
                            var vismaOrders = records.Where(x => x.OrderType == null || x.OrderType != 5);
                            if (vismaOrders.Any())
                            {
                                DBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, tenant);
                                DBRepository<OrderProduct> orderProductRepo = new DBRepository<OrderProduct>(_configuration, tenant);
                                DBRepository<OrderType> orderTypeRepo = new DBRepository<OrderType>(_configuration, tenant);

                                var defaultOrderType = orderTypeRepo.GetSingle(x => x.IsDefault == true);
                                var allOrders = orderRepository.GetAll();
                                var allOrderProducts = orderProductRepo.GetAll();

                                // save order and get the Id and save order lines
                                foreach (var vismaOrder in vismaOrders)
                                {
                                    // Log.Info("order: " + JsonConvert.SerializeObject(vismaOrder));
                                    try
                                    {
                                        var responseString = MakeAPIRequest(vismaLakksConfig, "GET", $"api/SalesOrder/{vismaOrder.OrderNo}", null).Result;
                                        var recordResponse = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrder>>(responseString);
                                        var record = recordResponse.Item.FirstOrDefault();

                                        // Log.Info("order single: " + JsonConvert.SerializeObject(record));
                                        var orderNo = record.OrderNo.ToString();
                                        var order = allOrders.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && x.VismaBusiness_Id == orderNo);
                                        order = mapVismaOrderToDigitoolOrder(record, order, allVismaCustomers, allVismaEmployees, allVismaContacts, defaultOrderType, nokCurrency);
                                        // save order!
                                        order = orderRepository.Add(order);
                                        List<OrderProduct> orderProducts = new List<OrderProduct>();
                                        foreach (var orderLine in record.Orderlines)
                                        {
                                            var orderProduct = allOrderProducts.FirstOrDefault(x => x.VismaBusiness_Id == orderLine.LineNo.ToString());
                                            var orderProductObj = mapVismaOrderLineToDigitoolOrderOverview(order.Id, orderProduct, orderLine, allProducts.ToList());
                                            orderProductObj = orderProductRepo.Add(orderProductObj);
                                            orderProducts.Add(orderProductObj);
                                        }
                                        if (orderProducts.Count > 0)
                                        {
                                            AddOrUpdateFromProduct(tenant, orderProducts);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error($"Tenant: {tenant.Domain}, SyncOrdersFromVismaIntoDigitool() - Failed to sync order from visma : {vismaOrder.OrderNo}, error: {ex.ToString()}");
                                    }

                                }
                            }

                            // sync offers 
                            // #19328 --> consider order type 5 as offers
                            var vismaoffers = records.Where(x => x.OrderType != null && x.OrderType == 5);
                            if (vismaoffers.Any())
                            {
                                DBRepository<Offer> offerRepository = new DBRepository<Offer>(_configuration, tenant);
                                DBRepository<OfferProduct> offerProductRepo = new DBRepository<OfferProduct>(_configuration, tenant);

                                var allOrderProducts = offerProductRepo.GetAll();

                                foreach (var vismaOffer in vismaoffers)
                                {
                                    // Log.Info("offer: " + JsonConvert.SerializeObject(vismaOffer));
                                    try
                                    {
                                        var responseString = MakeAPIRequest(vismaLakksConfig, "GET", $"api/SalesOrder/{vismaOffer.OrderNo}", null).Result;
                                        var recordResponse = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrder>>(responseString);
                                        var record = recordResponse.Item.FirstOrDefault();

                                        // Log.Info("offer single: " + JsonConvert.SerializeObject(record));
                                        var orderNo = record.OrderNo.ToString();
                                        var offer = offerRepository.GetSingle(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && x.VismaBusiness_Id == orderNo);
                                        offer = mapVismaOrderToDigitoolOffer(record, offer, allVismaCustomers, allVismaEmployees, allVismaContacts, nokCurrency);
                                        // save order!
                                        offer = offerRepository.Add(offer);

                                        List<OfferProduct> offerProducts = new List<OfferProduct>();
                                        foreach (var orderLine in record.Orderlines)
                                        {
                                            var offerProduct = allOrderProducts.FirstOrDefault(x => x.VismaBusiness_Id == orderLine.LineNo.ToString());
                                            decimal? vat = 0;
                                            var offerProductObj = mapVismaOrderLineToDigitoolOfferOrderOverview(offer.Id, offerProduct, orderLine, allProducts.ToList(), out vat);
                                            offerProductObj = offerProductRepo.Add(offerProductObj);
                                            var offerProductObjStr = JsonConvert.SerializeObject(offerProductObj);
                                            var offerProductWithVat = JsonConvert.DeserializeObject<OfferProduct>(offerProductObjStr);
                                            offerProductWithVat.Vat = vat;
                                            offerProducts.Add(offerProductWithVat);
                                        }
                                        if (offerProducts.Count > 0)
                                        {
                                            AddOrUpdateFromProductForOffer(tenant, offerProducts);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error($"Tenant: {tenant.Domain}, SyncOrdersFromVismaIntoDigitool() - Failed to sync offer from visma : {vismaOffer.OrderNo}, error: {ex.ToString()}");
                                    }
                                }
                            }
                        }
                    }
                    if (response.Meta != null && response.Meta.Total > 0)
                    {
                        if (readCount <= response.Meta.Total)
                        {
                            hasNextPage = true; // for testing set it as false
                            offset += 1000;
                        }
                    }
                }

                Thread.Sleep(2000);
            }

        }

        public List<OrderOverview> AddOrUpdateFromProduct(Tenant tenant, List<OrderProduct> orderProducts)
        {
            DBRepository<Order> _ordersRepository = new DBRepository<Order>(_configuration, tenant);
            DBRepository<Customer> _customersRepository = new DBRepository<Customer>(_configuration, tenant);
            DBRepository<CustomerSaleType> _customerSaleTypesRepository = new DBRepository<CustomerSaleType>(_configuration, tenant);
            DBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);
            DBRepository<ProductUnit> _unitsRepository = new DBRepository<ProductUnit>(_configuration, tenant);
            DBRepository<Currency> _currencyRepository = new DBRepository<Currency>(_configuration, tenant);
            DBRepository<SalesAccount> _salesAccountsRepository = new DBRepository<SalesAccount>(_configuration, tenant);
            DBRepository<ProductTax> _productTaxRepository = new DBRepository<ProductTax>(_configuration, tenant);
            DBRepository<Product> _productsRepository = new DBRepository<Product>(_configuration, tenant);

            List<OrderOverview> results = new List<OrderOverview>();
            if (orderProducts != null && orderProducts.Count > 0)
            {
                int orderId = orderProducts.FirstOrDefault().OrderId;
                var orderObj = _ordersRepository.GetById(orderId);
                CustomerSaleType customerSaleTypeObj = null;

                if (orderObj != null && orderObj.CustomerId != 0)
                {
                    var customerObj = _customersRepository.GetById(orderObj.CustomerId);
                    if (customerObj != null && customerObj.SaleTypeId != null)
                    {
                        customerSaleTypeObj = _customerSaleTypesRepository.GetById((int)customerObj.SaleTypeId);
                    }
                }

                var orderOverviewsAsync = _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                var orderOverviews = orderOverviewsAsync.ToList();

                var defaultUnit = _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

                // Get currency exchange rate & apply the calculation!
                var currencies = _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                decimal exchangeRate = 1;
                if (currencyExchangeRateObj != null)
                {
                    exchangeRate = currencyExchangeRateObj.ExchangeRate;
                }

                SalesAccount defaultSaleAccount = _salesAccountsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

                var allProductTaxes = _productTaxRepository.GetAll();

                ProductTax defaultVat = null;
                if (defaultSaleAccount != null && defaultSaleAccount.VatId != null && defaultSaleAccount.VatId != 0)
                {
                    defaultVat = allProductTaxes.FirstOrDefault(x => x.Id == (int)defaultSaleAccount.VatId);
                }

                foreach (var orderProduct in orderProducts)
                {
                    orderId = orderProduct.OrderId;
                    OrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (orderOverview == null)
                    {
                        orderOverview = new OrderOverview();
                    }
                    orderOverview.Order_Id = orderProduct.OrderId;
                    orderOverview.Entry_Id = orderProduct.Id;
                    orderOverview.Earning_Percentage = orderProduct.Earning_Percentage;
                    orderOverview.Supplier_InvoiceNumber = orderProduct.Supplier_InvoiceNumber;
                    orderOverview.Supplier_InvoiceId = orderProduct.Supplier_InvoiceId;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
                    orderOverview.ProductGroupId = orderProduct.ProductGroupId;
                    orderOverview.ExpenseId = orderProduct.ExpenseId;
                    orderOverview.ExpenseItemId = orderProduct.ExpenseItemId;
                    orderOverview.CheckListFormId = orderProduct.CheckListFormId;
                    orderOverview.CheckListRowId = orderProduct.CheckListRowId;
                    orderOverview.EquipmentRentalId = orderProduct.EquipmentRentalId;
                    orderOverview.EquipmentRentalProductId = orderProduct.EquipmentRentalProductId;
                    orderOverview.PcKasse_Id = orderProduct.PcKasse_Id;
                    orderOverview.VismaBusiness_Id = orderProduct.VismaBusiness_Id;
                    var productObj = _productsRepository.GetById(orderProduct.ProductId ?? 0);
                    int additionalRateTaxProductId = 0;
                    if (productObj != null)
                    {
                        orderOverview.Product_Id = productObj.Id;
                        orderOverview.SaleAccountId = productObj.SalesAccountId;
                        orderOverview.Is_Rate = productObj.Is_Rate;
                        if (string.IsNullOrEmpty(orderProduct.ProductNumber))
                        {
                            orderOverview.Number = productObj.Number;
                        }
                        else
                        {
                            orderOverview.Number = orderProduct.ProductNumber;
                        }
                        if (string.IsNullOrEmpty(orderProduct.Product_Text))
                        {
                            orderOverview.Description = productObj.Name;
                        }
                        else
                        {
                            orderOverview.Description = orderProduct.Product_Text;
                        }


                        var unitObj = _unitsRepository.GetById(productObj.UnitId ?? 0);
                        if (unitObj != null)
                        {
                            orderOverview.Unit_Id = unitObj.Id;
                        }

                        orderOverview.Vat = orderProduct.Vat;
                        orderOverview.VatCode = productObj.VatCode;
                    }
                    else
                    {
                        orderOverview.Description = orderProduct.Product_Text;
                        orderOverview.Number = orderProduct.ProductNumber;

                        if (defaultUnit != null)
                        {
                            orderOverview.Unit_Id = defaultUnit.Id;
                        }

                        if (defaultSaleAccount != null)
                        {
                            orderOverview.SaleAccountId = defaultSaleAccount.Id;
                        }

                        orderOverview.Vat = orderProduct.Vat;
                    }

                    orderOverview.Comments = orderProduct.Comments;
                    orderOverview.InternalComments = orderProduct.InternalComments;
                    orderOverview.Qty = orderProduct.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = orderProduct.Qty;
                    orderOverview.Net_Price = orderProduct.Cost != null ? orderProduct.Cost : 0;
                    orderOverview.Base_Price = orderProduct.Price != null ? orderProduct.Price : 0;

                    orderOverview.Discount = orderProduct.Discount ?? 0;//7.6.2022 changed discount setting as per #15053

                    //orderride the values by customer sale type
                    if (customerSaleTypeObj != null)
                    {
                        if (customerSaleTypeObj.DefaultVatValue != null)
                        {
                            orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                            orderOverview.VatCode = customerSaleTypeObj.VatCode;
                        }
                        if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                        {
                            orderOverview.Base_Price = orderOverview.Net_Price;
                        }
                    }

                    ////if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //    else
                    //    {
                    //        orderOverview.Discount = 0;
                    //    }
                    //}
                    //else
                    //{
                    //    orderOverview.Discount = 0;
                    //}
                    orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);
                    orderOverview.Created_On = orderProduct.DateUsed == null ? DateTime.Now.Date : orderProduct.DateUsed;
                    orderOverview.Created_By = orderProduct.UserId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = orderProduct.UserId;

                    orderOverview.SupplierId = orderProduct.Supplier_Id;
                    orderOverview.BatchNumber = orderProduct.BatchNumber;
                    orderOverview.WarehouseId = orderProduct.WarehouseId;
                    orderOverview.LocationId = orderProduct.LocationId;

                    if (orderOverview.Id == 0)
                    {
                        orderOverview = _orderOverviewRepository.Add(orderOverview);


                        orderOverviews.Add(orderOverview);
                    }
                    else
                    {
                        orderOverview = _orderOverviewRepository.Update(orderOverview);
                    }

                    results.Add(orderOverview);

                }
                //set order index
                //SetOrderIndex(orderOverviews);
            }


            return results;
        }

        public OrderOverview DoAllSummingForOrderOverview(OrderOverview orderOverview, decimal previousCurrencyExchangeRate = 0, decimal activeCurrencyExchangeRate = 0)
        {
            decimal costPrice = orderOverview.Net_Price ?? 0;
            decimal salePrice = orderOverview.Base_Price ?? 0;

            // Currency logic should work only when we add Product
            if ((orderOverview.Invoice_Id == null || orderOverview.Invoice_Id == 0) && (orderOverview.Id == 0 || previousCurrencyExchangeRate > 0) && activeCurrencyExchangeRate != 0)
            {
                // It shouldn't be Invoiced && (it should be new product || it can be existing product, since we change the currency on the UI)
                if (previousCurrencyExchangeRate != 0)
                {
                    costPrice *= previousCurrencyExchangeRate;
                    salePrice *= previousCurrencyExchangeRate;
                }
                costPrice /= activeCurrencyExchangeRate;
                salePrice /= activeCurrencyExchangeRate;

                costPrice = Math.Round(costPrice, 2, MidpointRounding.AwayFromZero);
                salePrice = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero);
                orderOverview.Net_Price = costPrice;
                orderOverview.Base_Price = salePrice;
            }

            orderOverview.Cost = orderOverview.Qty * costPrice;
            decimal qty = orderOverview.Qty ?? 0;
            decimal vat = orderOverview.Vat ?? 0;
            if (vat != 0)
            {
                vat = vat / 100;
            }

            if (orderOverview.Discount == null)
            {
                orderOverview.Discount = 0;
            }
            if (orderOverview.Earning_Percentage == null)
            {
                orderOverview.Earning_Percentage = 0;
            }

            //new calculation from front-end logic

            if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
            {
                salePrice = salePrice + Math.Round(((salePrice * (orderOverview.Earning_Percentage ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);
            }

            var sumExVat = Math.Round(qty * salePrice * (1 - (orderOverview.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);

            var sumIncVat = sumExVat * (1 + vat);
            var sumVat = sumExVat * vat;
            orderOverview.Sum_Ex_Vat = sumExVat;
            orderOverview.Price = sumIncVat;
            if (orderOverview.Cost != null)
            {
                orderOverview.DB = orderOverview.Sum_Ex_Vat - orderOverview.Cost;
            }
            if (orderOverview.DB != null)
            {
                if (sumExVat == 0)
                {
                    sumExVat = 1;
                }
                orderOverview.DG = orderOverview.DB * 100 / sumExVat;
            }
            return orderOverview;
        }


        public void AddOrUpdateFromProductForOffer(Tenant tenant, List<OfferProduct> orderProducts)
        {
            if (orderProducts != null && orderProducts.Count > 0)
            {

                DBRepository<Offer> _ordersRepository = new DBRepository<Offer>(_configuration, tenant);
                DBRepository<Customer> _customersRepository = new DBRepository<Customer>(_configuration, tenant);
                DBRepository<CustomerSaleType> _customerSaleTypesRepository = new DBRepository<CustomerSaleType>(_configuration, tenant);
                DBRepository<OfferOrderOverview> _orderOverviewRepository = new DBRepository<OfferOrderOverview>(_configuration, tenant);
                DBRepository<ProductUnit> _unitsRepository = new DBRepository<ProductUnit>(_configuration, tenant);
                DBRepository<Currency> _currencyRepository = new DBRepository<Currency>(_configuration, tenant);
                DBRepository<SalesAccount> _salesAccountsRepository = new DBRepository<SalesAccount>(_configuration, tenant);
                DBRepository<ProductTax> _productTaxRepository = new DBRepository<ProductTax>(_configuration, tenant);
                DBRepository<Product> _productsRepository = new DBRepository<Product>(_configuration, tenant);

                int offerId = orderProducts.FirstOrDefault().OrderId;
                var offerObj = _ordersRepository.GetById(offerId);
                var item = _orderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
                var orderOverviews = item.ToList();

                // Get currency exchange rate & apply the calculation!
                var currencies = _currencyRepository.GetMultiple(x => x.CurrencyId == offerObj.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                decimal exchangeRate = 1;
                if (currencyExchangeRateObj != null)
                {
                    exchangeRate = currencyExchangeRateObj.ExchangeRate;
                }

                foreach (var orderProduct in orderProducts)
                {
                    OfferOrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (orderOverview == null)
                    {
                        orderOverview = new OfferOrderOverview();
                    }
                    orderOverview.Offer_Id = orderProduct.OrderId;
                    orderOverview.Entry_Id = orderProduct.Id;
                    orderOverview.VismaBusiness_Id = orderProduct.VismaBusiness_Id;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
                    var productObj = _productsRepository.GetById(orderProduct.ProductId ?? 0);
                    // decimal productTax = 0;
                    if (productObj != null)
                    {
                        orderOverview.Product_Id = productObj.Id;
                        orderOverview.Is_Rate = productObj.Is_Rate;
                        orderOverview.Number = productObj.Number;
                        orderOverview.Description = productObj.Name;

                        if (string.IsNullOrEmpty(orderProduct.Product_Text))
                        {
                            orderOverview.Description = productObj.Name;
                        }
                        else
                        {
                            orderOverview.Description = orderProduct.Product_Text;
                        }

                        // productTax = productObj.Tax ?? 0;

                        var unitObj = _unitsRepository.GetById(productObj.UnitId ?? 0);
                        if (unitObj != null)
                        {
                            orderOverview.Unit_Id = unitObj.Id;
                        }

                        orderOverview.Vat = orderProduct.Vat;
                    }
                    else
                    {
                        orderOverview.Description = orderProduct.Product_Text;
                        orderOverview.Vat = orderProduct.Vat;
                    }

                    orderOverview.Comments = orderProduct.Comments;
                    orderOverview.Qty = (decimal)orderProduct.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = (decimal)orderProduct.Qty;
                    orderOverview.Net_Price = orderProduct.Cost != null ? (decimal)orderProduct.Cost : 0;
                    orderOverview.Base_Price = orderProduct.Price != null ? (decimal)orderProduct.Price : 0;
                    orderOverview.Discount = orderProduct.Discount ?? 0;
                    orderOverview.Earning_Percentage = orderProduct.Earning_Percentage ?? 0;
                    //if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = await getInvoiceCustomer(orderOverview.Offer_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //}

                    orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);
                    orderOverview.Created_On = orderProduct.DateUsed;
                    orderOverview.Created_By = orderProduct.UserId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = orderProduct.UserId;
                    if (orderOverview.Id == 0)
                    {
                        orderOverview = _orderOverviewRepository.Add(orderOverview);

                        //set order
                        orderOverviews.Add(orderOverview);
                    }
                    else
                    {
                        orderOverview = _orderOverviewRepository.Update(orderOverview);
                    }

                    //9/5/23 commenting this out since no one wants this anymore
                    //if (productTax > 0)
                    //{
                    //    //add productTaxRow
                    //   // await addOrUpdateProductTaxRow(orderOverview, productTax);
                    //}
                }
                //set order index
                //SetOrderIndex(orderOverviews);
            }
        }

        public OfferOrderOverview DoAllSummingForOrderOverview(OfferOrderOverview orderOverview, decimal previousCurrencyExchangeRate = 0, decimal activeCurrencyExchangeRate = 0)
        {
            decimal costPrice = orderOverview.Net_Price ?? 0;
            decimal salePrice = orderOverview.Base_Price ?? 0;

            // Currency logic should work only when we add Product
            if ((orderOverview.Id == 0 || previousCurrencyExchangeRate > 0) && activeCurrencyExchangeRate != 0)
            {
                // It shouldn't be Invoiced && (it should be new product || it can be existing product, since we change the currency on the UI)
                if (previousCurrencyExchangeRate != 0)
                {
                    costPrice *= previousCurrencyExchangeRate;
                    salePrice *= previousCurrencyExchangeRate;
                }
                costPrice /= activeCurrencyExchangeRate;
                salePrice /= activeCurrencyExchangeRate;

                costPrice = Math.Round(costPrice, 2, MidpointRounding.AwayFromZero);
                salePrice = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero);
                orderOverview.Net_Price = costPrice;
                orderOverview.Base_Price = salePrice;
            }

            orderOverview.Cost = orderOverview.Qty * costPrice;

            decimal qty = orderOverview.Qty ?? 0;
            decimal vat = orderOverview.Vat ?? 0;
            if (vat != 0)
            {
                vat = vat / 100;
            }

            //new calculation from front-end logic
            if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
            {
                salePrice = salePrice + Math.Round(((salePrice * (decimal)orderOverview.Earning_Percentage) / 100), 2, MidpointRounding.AwayFromZero);
            }

            var sumExVat = Math.Round(qty * salePrice * (1 - (orderOverview.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);

            var sumIncVat = sumExVat * (1 + vat);
            var sumVat = sumExVat * vat;
            orderOverview.Sum_Ex_Vat = sumExVat;
            orderOverview.Price = sumIncVat;
            if (orderOverview.Cost != null)
            {
                orderOverview.DB = orderOverview.Sum_Ex_Vat - orderOverview.Cost;
            }
            if (orderOverview.DB != null)
            {
                if (sumExVat == 0)
                {
                    sumExVat = 1;
                }
                orderOverview.DG = orderOverview.DB * 100 / sumExVat;
            }
            return orderOverview;
        }


        private Order mapVismaOrderToDigitoolOrder(VismaLakksOrder lakksOrder,
            Order digitoolOrder,
            List<DTO_CustomerSimplifiedModelWithVismaBusniess> customers,
            List<DTO_UserimplifiedModelWithVismaBusniess> users,
            List<DTO_ContactSimplifiedModelWithVismaBusniess> contacts,
            OrderType orderType,
            CurrencyList nokCurrency)
        {
            if (lakksOrder == null) return null;

            if (digitoolOrder == null) digitoolOrder = new Order();

            digitoolOrder.Cordel_Id = lakksOrder.OrderType;
            // Get customer
            if (lakksOrder.CustomerNo > 0)
            {
                var customer = customers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == lakksOrder.CustomerNo);
                if (customer != null)
                {
                    digitoolOrder.CustomerId = customer.Id;
                    digitoolOrder.CustomerEmail = customer.Email;
                    digitoolOrder.CustomerPhone = customer.Phone;
                    digitoolOrder.CustomerPhone_Dialcode = customer.Phone_Dialcode;
                }
            }

            // Get user
            if (lakksOrder.EmployeeNo != null && lakksOrder.EmployeeNo > 0)
            {
                var user = users.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == lakksOrder.EmployeeNo);
                if (user != null)
                {
                    digitoolOrder.Responsible_Id = user.Id;
                    digitoolOrder.ProjectLead_Id = user.Id;
                };
            }

            // Get contact
            if (lakksOrder.DeliveryAssociateNo != null && lakksOrder.DeliveryAssociateNo > 0)
            {
                var contact = contacts.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == lakksOrder.DeliveryAssociateNo);
                if (contact != null)
                {
                    digitoolOrder.Contact_Id = contact.Id;
                }
            }

            digitoolOrder.VismaBusiness_Id = lakksOrder.OrderNo.ToString();
            digitoolOrder.Number = lakksOrder.OrderNo;
            digitoolOrder.StartDate = lakksOrder.OrderDate;


            digitoolOrder.Your_Reference = lakksOrder.YourReference;
            digitoolOrder.InvoiceCurrencyId = nokCurrency != null ? nokCurrency.Id : 0; // but make sure!

            List<string> addresses = new List<string>();
            addresses.AddRange(new[] { lakksOrder.AddressLine1, lakksOrder.AddressLine2, lakksOrder.PostArea, lakksOrder.PostCode });

            digitoolOrder.Address = string.Join(",", addresses);

            if(orderType != null)
            {
                digitoolOrder.Type_Id = orderType.Id;
            }
            digitoolOrder.Created_On = lakksOrder.CreatedDate;
            digitoolOrder.Updated_On = lakksOrder.ChangedDate;
            return digitoolOrder;
        }

        private Offer mapVismaOrderToDigitoolOffer(VismaLakksOrder lakksOrder,
            Offer digitoolOffer,
            List<DTO_CustomerSimplifiedModelWithVismaBusniess> customers,
            List<DTO_UserimplifiedModelWithVismaBusniess> users,
            List<DTO_ContactSimplifiedModelWithVismaBusniess> contacts,
            CurrencyList nokCurrency)
        {
            if (lakksOrder == null) return null;

            if (digitoolOffer == null) digitoolOffer = new Offer();

            digitoolOffer.Type = lakksOrder.OrderType;
            // Get customer
            if (lakksOrder.CustomerNo > 0)
            {
                var customer = customers.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == lakksOrder.CustomerNo);
                if (customer != null)
                {
                    digitoolOffer.Customer_Id = customer.Id;
                    /* digitoolOffer.CustomerEmail = customer.Email;
                     digitoolOffer.CustomerPhone = customer.Phone;
                     digitoolOffer.CustomerPhone_Dialcode = customer.Phone_Dialcode;*/
                }
            }

            // Get user
            if (lakksOrder.EmployeeNo != null && lakksOrder.EmployeeNo > 0)
            {
                var user = users.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == lakksOrder.EmployeeNo);
                if (user != null)
                {
                    // digitoolOffer.Responsible_Id = user.Id;
                    digitoolOffer.ProjectLead_Id = user.Id;
                };
            }

            // Get contact
            if (lakksOrder.DeliveryAssociateNo != null && lakksOrder.DeliveryAssociateNo > 0)
            {
                var contact = contacts.FirstOrDefault(x => !string.IsNullOrEmpty(x.VismaBusiness_Id) && CommonHelper.ParseStringToInt(x.VismaBusiness_Id) == lakksOrder.DeliveryAssociateNo);
                if (contact != null)
                {
                    digitoolOffer.Contact_Id = contact.Id;
                }
            }

            digitoolOffer.Name = string.Empty; // 
            digitoolOffer.VismaBusiness_Id = lakksOrder.OrderNo.ToString();
            digitoolOffer.Number = lakksOrder.OrderNo;
            digitoolOffer.StartDate = lakksOrder.OrderDate;


            digitoolOffer.Your_Reference = lakksOrder.YourReference;
            digitoolOffer.InvoiceCurrencyId = nokCurrency != null ? nokCurrency.Id : 0; // but make sure!

            /*List<string> addresses = new List<string>();
            addresses.AddRange(new[] { lakksOrder.AddressLine1, lakksOrder.AddressLine2, lakksOrder.PostArea, lakksOrder.PostCode });

            digitoolOffer.Address = string.Join(",", addresses);

            digitoolOffer.Type_Id = orderType.Id;*/

            digitoolOffer.Created_On = lakksOrder.CreatedDate;
            digitoolOffer.Updated_On = lakksOrder.ChangedDate;
            return digitoolOffer;
        }

        private OrderProduct mapVismaOrderLineToDigitoolOrderOverview(int orderId,
            OrderProduct orderProduct,
            VismaLakksOrderline lakksOrderline,
            List<DTO_ProductSimplifiedModelWithVismaBusniess> products)
        {
            if (lakksOrderline == null) return null;

            if (orderProduct == null) orderProduct = new OrderProduct();

            orderProduct.OrderId = orderId;
            orderProduct.VismaBusiness_Id = lakksOrderline.LineNo.ToString();

            // Get product
            if (!string.IsNullOrEmpty(lakksOrderline.ProductNo))
            {
                var product = products.FirstOrDefault(x => x.VismaBusiness_Id == lakksOrderline.ProductNo);
                if (product != null)
                {
                    orderProduct.ProductId = product.Id;
                }
            }

            orderProduct.ProductNumber = lakksOrderline.ProductNo;
            orderProduct.Product_Text = lakksOrderline.Description;
            orderProduct.Qty = lakksOrderline.TotalQuantity ?? 0;
            orderProduct.Vat = lakksOrderline.VatRate;
            orderProduct.Cost = lakksOrderline.UnitNetAmountInCurrency;
            orderProduct.Price = lakksOrderline.UnitNetAmountInCurrency;
            orderProduct.DateUsed = lakksOrderline.CreatedDate;

            if (orderProduct.Qty == 0 && orderProduct.Cost == 0)
            {
                orderProduct.Qty = 1;
                orderProduct.Cost = lakksOrderline.TotalNetAmountInCurrency;
                orderProduct.Price = lakksOrderline.TotalNetAmountInCurrency;
            }

            return orderProduct;
        }

        private OfferProduct mapVismaOrderLineToDigitoolOfferOrderOverview(int orderId,
            OfferProduct offerProduct,
            VismaLakksOrderline lakksOrderline,
            List<DTO_ProductSimplifiedModelWithVismaBusniess> products, out decimal? vat)
        {
            vat = 0;
            if (lakksOrderline == null) return null;

            if (offerProduct == null) offerProduct = new OfferProduct();

            offerProduct.OrderId = orderId;
            offerProduct.VismaBusiness_Id = lakksOrderline.LineNo.ToString();

            // Get product
            if (!string.IsNullOrEmpty(lakksOrderline.ProductNo))
            {
                var product = products.FirstOrDefault(x => x.VismaBusiness_Id == lakksOrderline.ProductNo);
                if (product != null)
                {
                    offerProduct.ProductId = product.Id;
                }
            }

            // offerProduct.ProductNumber = lakksOrderline.ProductNo;
            offerProduct.Product_Text = lakksOrderline.Description;
            offerProduct.Qty = lakksOrderline.TotalQuantity ?? 0;
            vat = lakksOrderline.VatRate;
            offerProduct.Cost = lakksOrderline.UnitNetAmountInCurrency;
            offerProduct.Price = lakksOrderline.UnitNetAmountInCurrency;
            offerProduct.DateUsed = lakksOrderline.CreatedDate;

            if (offerProduct.Qty == 0 && offerProduct.Cost == 0)
            {
                offerProduct.Qty = 1;
                offerProduct.Cost = lakksOrderline.TotalNetAmountInCurrency;
                offerProduct.Price = lakksOrderline.TotalNetAmountInCurrency;
            }

            return offerProduct;
        }

        private List<T> readAllRecordsFromVisma<T>(VismaLakksApiConfiguration vismaLakksConfig, string url, bool dontDoChangedDateFilter = false)
        {
            var records = new List<T>();

            var limit = 1000;
            var offset = 0;

            var hasNextPage = true;

            while (hasNextPage)
            {
                hasNextPage = false;

                var urlWithQueryParam = $"{url}?limit={limit}&offset={offset}";

                if (vismaLakksConfig.LastSyncedAt != null && !dontDoChangedDateFilter)
                {
                    urlWithQueryParam += $"&changedDate={vismaLakksConfig.LastSyncedAt.Value.AddDays(-1).ToString("yyyy-MM-dd HH:mm")}";
                }
                Log.Info("calling service : " + urlWithQueryParam);
                var responseString = MakeAPIRequest(vismaLakksConfig, "GET", urlWithQueryParam, null).Result;
               // System.IO.File.AppendAllText("c://temp/lakkscontacts.txt", responseString);
                var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<T>>(responseString);
                if (response != null)
                {
                    if (response.Item != null && response.Item.Count > 0)
                    {
                        records.AddRange(response.Item);
                    }
                    if (response.Meta != null && response.Meta.Total > 0)
                    {
                        if (records.Count < response.Meta.Total)
                        {
                            hasNextPage = true;
                            offset += 1000;
                        }
                    }
                }

                Thread.Sleep(2000);
            }

            return records;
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
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}