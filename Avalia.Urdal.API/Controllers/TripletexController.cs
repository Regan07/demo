using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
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
        private readonly IAdminDBRepository<Tenant> _adminRepository;
        private readonly IMapper _mapper;

        private readonly string _tripletexDateFormat = "yyyy-MM-dd";

        private readonly object _locker = new object();

        public TripletexController(
            //ITripletexServices tripletexServices,
            ILoggerManager loggerManager,
            IConfiguration configuration,
            IAdminDBRepository<Tenant> adminRepository,
            IMapper mapper)
        {
            // _tripletexServices = tripletexServices;
            _loggerManager = loggerManager;
            _configuration = configuration;
            _adminRepository = adminRepository;
            _mapper = mapper;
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
        [Route("sync_all_ledger_accounts")]
        public async Task<ActionResult<bool>> SyncAllLedgerAccounts([FromServices] ITripletexServices _tripletexServices)
        {
            await _tripletexServices.SyncAllLedgerAccounts();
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

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("sync_all_project_worktypes")]
        public ActionResult<bool> Sync_All_Worktypes([FromServices] ITripletexServices _tripletexServices)
        {
            Task.Run(() => _tripletexServices.SyncAllProjectWorkTypesFromTripletex());
            return true;
        }


        [HttpPost]
        [Route("project")]
        public ActionResult<bool> ProjectEvent(
           [FromServices] ITripletexHangfireServices tripletexHangfireServices,
            string domain, TripletexEventResponse model)
        {
            _loggerManager.LogInfo("project event is called: " + domain);
            Hangfire.BackgroundJob.Schedule(() => tripletexHangfireServices.SyncProjectFromTripletex(domain, model), TimeSpan.FromSeconds(10));
            return true;
        }


        [HttpPost]
        [Route("customer")]
        public ActionResult<bool> CustomerEvent(
            [FromServices] ITripletexHangfireServices tripletexHangfireServices,
            string domain,
            TripletexEventResponse model)
        {
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                _loggerManager.LogInfo("customer event is called: " + domain);
                Hangfire.BackgroundJob.Schedule(() => tripletexHangfireServices.SyncCustomerFromTripletexWithHangfire(domain, model), TimeSpan.FromSeconds(10));
            }
            return true;
        }

        [HttpPost]
        [Route("supplier")]
        public ActionResult<bool> SupplierEvent(
            [FromServices] ITripletexHangfireServices tripletexHangfireServices,
            string domain,
            TripletexEventResponse model)
        {
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                _loggerManager.LogInfo("supplier event is called: " + domain);
                Hangfire.BackgroundJob.Schedule(() => tripletexHangfireServices.SyncCustomerFromTripletexWithHangfire(domain, model), TimeSpan.FromSeconds(10));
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
        public ActionResult<bool> ProductEvent(
           [FromServices] ITripletexHangfireServices tripletexHangfireServices,
            string domain,
            TripletexEventResponse model)
        {
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                _loggerManager.LogInfo("product event is called " + domain);
                Hangfire.BackgroundJob.Schedule(() => tripletexHangfireServices.SyncProductFromTripletexWithHangfire(domain, model), TimeSpan.FromSeconds(10));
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
