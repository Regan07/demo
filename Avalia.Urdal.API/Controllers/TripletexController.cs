using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{

    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]/{domain}/")]
    [ApiController]
    public class TripletexController : Controller
    {
        //private readonly ITripletexServices _tripletexServices;
        private readonly ILoggerManager _loggerManager;
        private readonly IConfiguration _configuration;

        private readonly string _tripletexDateFormat = "yyyy-MM-dd";

        private readonly object _locker = new object();

        public TripletexController(
            //ITripletexServices tripletexServices,
            ILoggerManager loggerManager,
            IConfiguration configuration)
        {
            // _tripletexServices = tripletexServices;
            _loggerManager = loggerManager;
            _configuration = configuration;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        [Route("print_all_events")]
        public async Task<ActionResult<bool>> GetAllEvents(
           [FromServices] ITripletexServices _tripletexServices
            )
        {
            var response = await _tripletexServices.ListAllSubscribedEvents();
            _loggerManager.LogInfo("Subscribed events: " + response);
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("subscribe_to_all_events")]
        public async Task<ActionResult<bool>> SubscribeToAllEvents(
            [FromServices] ITripletexServices _tripletexServices,
            [FromServices] IAuthServices _authServices
            )
        {
            var domain = _authServices.GetDomain();
            await _tripletexServices.SubscribeToEvents(domain);
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("subscribe_to_product_events")]
        public async Task<ActionResult<bool>> SubscribeToProductEvents(
            [FromServices] ITripletexServices _tripletexServices,
            [FromServices] IAuthServices _authServices
            )
        {
            var domain = _authServices.GetDomain();
            await _tripletexServices.SubscribeToProductEvents(domain);
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpDelete]
        [Route("delete_subscription/{id}")]
        public async Task<ActionResult<bool>> DeleteSubscription(
            [FromServices] ITripletexServices _tripletexServices,
            int id)
        {
            await _tripletexServices.DeleteASubscription(id);
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_all_customers")]
        public ActionResult<bool> Sync_All_Customers(
            [FromServices] ITripletexServices _tripletexServices,
            bool sync_only_new
            )
        {
            Task.Run(() =>
            {
                _tripletexServices.SyncAllCustomersFromTripletex(sync_only_new);
                _tripletexServices.SyncAllSuppliersFromTripletex(sync_only_new);
            });
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_all_products")]
        public ActionResult<bool> Sync_All_Products([FromServices] ITripletexServices _tripletexServices, bool sync_only_new)
        {
            Task.Run(() => _tripletexServices.SyncAllProductsFromTripletex(sync_only_new));
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_unsynced_productsto_tripletex")]
        public ActionResult<bool> Sync_UnSynced_Products([FromServices] ITripletexServices _tripletexServices)
        {
            Task.Run(() => _tripletexServices.BulkSyncProductsToTripletex());
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_unsynced_customersto_tripletex")]
        public ActionResult<bool> Sync_UnSynced_Customers([FromServices] ITripletexServices _tripletexServices)
        {
            Task.Run(() => _tripletexServices.BulkSyncCustomersAndContactsToTripletex());
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_all_orders")]
        public ActionResult<bool> Sync_All_Orders([FromServices] ITripletexServices _tripletexServices)
        {
            Task.Run(() => _tripletexServices.SyncAllOrdersFromTripletex());
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_all_units")]
        public ActionResult<bool> Sync_All_Units([FromServices] ITripletexServices _tripletexServices)
        {
            Task.Run(() => _tripletexServices.SyncAllUnitFromTripletex());
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_all_projects")]
        public ActionResult<bool> SyncAllProjects([FromServices] ITripletexServices _tripletexServices)
        {
            Task.Run(() => _tripletexServices.SyncAllProjectsFromTripletex());
            return true;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_all_employees")]
        public ActionResult<bool> SyncAllEmployees([FromServices] ITripletexServices _tripletexServices)
        {
            Task.Run(() => _tripletexServices.SyncAllEmployees());
            return true;
        }


        [HttpPost]
        [Route("project")]
        public async Task<ActionResult<bool>> ProjectEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            string domain, TripletexEventResponse model)
        {

            _loggerManager.LogInfo("project event is called: " + domain);
            var tenant = await adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
            if (tenant != null)
            {
                _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
                if (model != null && model.value != null)
                {
                    var strVal = model.value.ToString();
                    if (!string.IsNullOrEmpty(strVal))
                    {
                        await syncProjectFromTripletex(tenant, JsonConvert.DeserializeObject<TripletexProjectWithContact>(strVal));
                    }
                }
            }
            else
            {
                _loggerManager.LogInfo("NO Tenant found");
            }

            return true;
        }

        private async Task syncProjectFromTripletex(Tenant tenant, TripletexProjectWithContact item)
        {
            string connString = tenant.ConnectionString;
            string dbName = tenant.DBName;
            IDBRepository<Project> _projectsRepository = new DBRepository<Project>(_configuration, dbName);
            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, dbName);
            IDBRepository<Contact> _contactRepository = new DBRepository<Contact>(_configuration, dbName);
            IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, dbName);
            var project = await _projectsRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.id.ToString());
            if (project == null)
            {
                project = new Project();
            }
            int number = 0;
            if (int.TryParse(item.number, out number))
            {
                project.Number = number;
            }
            project.Name = item.name;
            DateTime startDate;
            if (!string.IsNullOrEmpty(item.startDate)
                && DateTime.TryParseExact(item.startDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
            {
                project.StartDate = startDate;
            }
            DateTime endDate;
            if (!string.IsNullOrEmpty(item.endDate)
                && DateTime.TryParseExact(item.endDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
            {
                project.EndDate = endDate;
            }

            if (item.customer != null)
            {
                var customerObj = await _customerRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.customer.id.ToString());
                if (customerObj != null)
                {
                    project.Customer_Id = customerObj.Id;
                }
            }

            project.Tripletex_Id = item.id.ToString();
            project.Tripletex_Url = item.url;

            project.Status = 2;
            project.Description = item.description;

            if (item.contact != null)
            {
                var contactObj = await _contactRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.contact.id.ToString());
                if (contactObj != null)
                {
                    project.Contact_Id = contactObj.Id;
                }
            }

            if (item.projectManager != null)
            {
                var userObj = await _usersRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.projectManager.id.ToString());
                if (userObj != null)
                {
                    project.ProjectLead_Id = userObj.Id;

                }
            }

            project.Updated_On = DateTime.Now;
            if (project.Id == 0)
            {
                project.Created_On = DateTime.Now;
                await _projectsRepository.Add(project);
            }
            else
            {
                await _projectsRepository.Update(project);
            }
        }

        [HttpPost]
        [Route("customer")]
        public async Task<ActionResult<bool>> CustomerEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IMapper _mapper,
            string domain,
            TripletexEventResponse model)
        {
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                _loggerManager.LogInfo("customer event is called: " + domain);
                var tenant = await adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                if (tenant != null)
                {
                    var strVal = model.value.ToString();
                    if (!string.IsNullOrEmpty(strVal))
                    {
                        ITripletexServices tripletexServices = new TripletexServices(_configuration, _mapper, _loggerManager, tenant.DBName);
                        await tripletexServices.SyncCustomerFromTripletex(JsonConvert.DeserializeObject<TripletexCustomer>(strVal));
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("supplier")]
        public async Task<ActionResult<bool>> SupplierEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IMapper _mapper,
            string domain,
            TripletexEventResponse model)
        {
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                _loggerManager.LogInfo("supplier event is called: " + domain);
                var tenant = await adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                if (tenant != null)
                {
                    var strVal = model.value.ToString();
                    if (!string.IsNullOrEmpty(strVal))
                    {
                        ITripletexServices tripletexServices = new TripletexServices(_configuration, _mapper, _loggerManager, tenant.DBName);
                        await tripletexServices.SyncCustomerFromTripletex(JsonConvert.DeserializeObject<TripletexCustomer>(strVal));
                    }
                }
            }
            return true;
        }


        [HttpPost]
        [Route("customer_delete")]
        public ActionResult<bool> CustomerDeleteEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("customer delete is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            return true;
        }

        [HttpPost]
        [Route("product")]
        public async Task<ActionResult<bool>> ProductEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IMapper _mapper,
            string domain,
            TripletexEventResponse model)
        {
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                _loggerManager.LogInfo("product event is called " + domain);
                var tenant = await adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                if (tenant != null)
                {
                    var strVal = model.value.ToString();
                    if (!string.IsNullOrEmpty(strVal))
                    {
                        ITripletexServices tripletexServices = new TripletexServices(_configuration, _mapper, _loggerManager, tenant.DBName);
                        IEnumerable<DTO_CustomerSimplifiedModelWithTripletexId> customers = new List<DTO_CustomerSimplifiedModelWithTripletexId>();
                        await tripletexServices.SyncProductFromTripletex(JsonConvert.DeserializeObject<TripletexSupplierProduct>(strVal), customers);
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("product_delete")]
        public ActionResult<bool> ProductDeleteEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("product delete is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            return true;
        }

        //[HttpPost]
        //[Route("order")]
        //public ActionResult<bool> OrderEvent(TripletexEventResponse model)
        //{
        //    _loggerManager.LogInfo("order event is called");
        //    _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
        //    if (model != null && model.value != null)
        //    {
        //        var strVal = model.value.ToString();
        //        if (!string.IsNullOrEmpty(strVal))
        //        {
        //            _tripletexServices.SyncOrderFromTripletex(JsonConvert.DeserializeObject<TripletexOrderWithLines>(strVal));
        //        }
        //    }
        //    return true;
        //}





        [HttpPost]
        [Route("order_delete")]
        public ActionResult<bool> OrderDeleteEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("order delete is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            return true;
        }

        //[HttpPost]
        //[Route("contact")]
        //public ActionResult<bool> CustomerContactEvent(TripletexEventResponse model)
        //{
        //    _loggerManager.LogInfo("customer contact event is called");
        //    _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
        //    if (model != null && model.value != null)
        //    {
        //        var strVal = model.value.ToString();
        //        if (!string.IsNullOrEmpty(strVal))
        //        {
        //            var test = JsonConvert.DeserializeObject<TripletexContact>(strVal);
        //            _loggerManager.LogInfo("Response DeserializeObject :" + JsonConvert.SerializeObject(test));
        //            _tripletexServices.SyncContactByCustomer(JsonConvert.DeserializeObject<TripletexContact>(strVal));
        //        }
        //    }
        //    return true;
        //}

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        [Route("get_employees")]
        public async Task<ActionResult<List<TripletexEmployee>>> GetEmployees([FromServices] ITripletexServices _tripletexServices)
        {
            return await _tripletexServices.GetTripletexEmployees();
        }

    }
}
