using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TripletexController : Controller
    {
        private readonly ITripletexServices _tripletexServices;
        private readonly ILoggerManager _loggerManager;

        private readonly object _locker = new object();

        public TripletexController(ITripletexServices tripletexServices,
            ILoggerManager loggerManager)
        {
            _tripletexServices = tripletexServices;
            _loggerManager = loggerManager;
        }

        [HttpGet]
        [Route("print_all_events")]
        public ActionResult<bool> GetAllEvents()
        {
            var response = _tripletexServices.ListAllSubscribedEvents();
            _loggerManager.LogInfo("Subscribed events: " + response);
            return true;
        }

        [HttpPost]
        [Route("subscribe_to_all_events")]
        public ActionResult<bool> SubscribeToAllEvents()
        {
            _tripletexServices.SubscribeToEvents();
            return true;
        }

        [HttpDelete]
        [Route("delete_subscription/{id}")]
        public ActionResult<bool> DeleteSubscription(int id)
        {
            _tripletexServices.DeleteASubscription(id);
            return true;
        }

        [HttpPost]
        [Route("sync_all_customers")]
        public ActionResult<bool> Sync_All_Customers()
        {
            Task.Run(() => {
                _tripletexServices.SyncAllCustomersFromTripletex();
                _tripletexServices.SyncAllSuppliersFromTripletex();
            });
            return true;
        }

        [HttpPost]
        [Route("sync_all_products")]
        public ActionResult<bool> Sync_All_Products()
        {
            Task.Run(() => _tripletexServices.SyncAllProductsFromTripletex());
            return true;
        }

        [HttpPost]
        [Route("sync_unsynced_productsto_tripletex")]
        public ActionResult<bool> Sync_UnSynced_Products()
        {
            Task.Run(() => _tripletexServices.BulkSyncProductsToTripletex());
            return true;
        }

        [HttpPost]
        [Route("sync_all_orders")]
        public ActionResult<bool> Sync_All_Orders()
        {
            Task.Run(() => _tripletexServices.SyncAllOrdersFromTripletex());
            return true;
        }

        [HttpPost]
        [Route("sync_all_units")]
        public ActionResult<bool> Sync_All_Units()
        {
            Task.Run(() => _tripletexServices.SyncAllUnitFromTripletex());
            return true;
        }

        [HttpPost]
        [Route("sync_all_projects")]
        public ActionResult<bool> SyncAllProjects()
        {
            Task.Run(() => _tripletexServices.SyncAllProjectsFromTripletex());
            return true;
        }

        [HttpPost]
        [Route("project")]
        public ActionResult<bool> ProjectEvent(TripletexEventResponse model)
        {
            lock (_locker)
            {
                _loggerManager.LogInfo("project event is called");
                _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
                if (model != null && model.value != null)
                {
                    var strVal = model.value.ToString();
                    if (!string.IsNullOrEmpty(strVal))
                    {
                        _tripletexServices.SyncProjectFromTripletex(JsonConvert.DeserializeObject<TripletexProjectWithContact>(strVal));
                    }
                }
            }
           
            return true;
        }

        [HttpPost]
        [Route("sync_all_employees")]
        public ActionResult<bool> SyncAllEmployees()
        {
            Task.Run(() => _tripletexServices.SyncAllEmployees());
            return true;
        }

        [HttpPost]
        [Route("customer")]
        public ActionResult<bool> CustomerEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("customer event is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                var strVal = model.value.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                   // _tripletexServices.SyncCustomerFromTripletex(JsonConvert.DeserializeObject<TripletexCustomer>(strVal));
                }
            }
            return true;
        }

        [HttpPost]
        [Route("supplier")]
        public ActionResult<bool> SupplierEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("supplier event is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                var strVal = model.value.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var test = JsonConvert.DeserializeObject<TripletexCustomer>(strVal);
                    _loggerManager.LogInfo("Response DeserializeObject :" + JsonConvert.SerializeObject(test));
                   // _tripletexServices.SyncCustomerFromTripletex(JsonConvert.DeserializeObject<TripletexCustomer>(strVal));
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
        public ActionResult<bool> ProductEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("product event is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                var strVal = model.value.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    Task.Run(() => _tripletexServices.SyncAllUnitFromTripletex());
                    _tripletexServices.SyncProductFromTripletex(JsonConvert.DeserializeObject<TripletexSupplierProduct>(strVal), new List<Customer>());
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

        [HttpPost]
        [Route("order")]
        public ActionResult<bool> OrderEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("order event is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                var strVal = model.value.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    _tripletexServices.SyncOrderFromTripletex(JsonConvert.DeserializeObject<TripletexOrderWithLines>(strVal));
                }
            }
            return true;
        }



        [HttpPost]
        [Route("order_delete")]
        public ActionResult<bool> OrderDeleteEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("order delete is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            return true;
        }

        [HttpPost]
        [Route("contact")]
        public ActionResult<bool> CustomerContactEvent(TripletexEventResponse model)
        {
            _loggerManager.LogInfo("customer contact event is called");
            _loggerManager.LogInfo("Response :" + JsonConvert.SerializeObject(model));
            if (model != null && model.value != null)
            {
                var strVal = model.value.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var test = JsonConvert.DeserializeObject<TripletexContact>(strVal);
                    _loggerManager.LogInfo("Response DeserializeObject :" + JsonConvert.SerializeObject(test));
                    _tripletexServices.SyncContactByCustomer(JsonConvert.DeserializeObject<TripletexContact>(strVal));
                }
            }
            return true;
        }

        [Authorize]
        [HttpGet]
        [Route("get_employees")]
        public ActionResult<List<TripletexEmployee>> GetEmployees()
        {
            return _tripletexServices.GetTripletexEmployees();
        }
    }
}
