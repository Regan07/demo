using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Threading;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using static Avalia.Urdal.API.Models.PaginationWrapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;

        private readonly IDBRepository<Order> _dBRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<Building> _buildingRepository;
        private readonly IDBRepository<Product> _productRepo;
        private readonly IDBRepository<Hour> _hoursRepo;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<OrderStatusNotification> _orderStatusRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingsRepository;
        private readonly IDBRepository<OrderParticipantStatu> _orderParticipantStatusRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly ICommonSettingService _commonSettingService;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private int userId = 0;
        public OrdersController(IDBRepository<Order> dBRepository,
            IConfiguration configuration,
            IChecklistApiConfiguration checklistApiConfiguration,
            IAuthServices authServices,
            IDBRepository<Project> projectRepository,
            IDBRepository<Building> buildingRepository,
            IDBRepository<Product> productRepo,
            IDBRepository<Hour> hoursRepo,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<ProductTax> productTaxRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<OrderBuilding> orderBuildingsRepository,
            IDBRepository<OrderStatusNotification> orderStatusRepository,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<OrderChecklist> orderChecklistRepository,
            IDBRepository<OrderParticipantStatu> orderParticipantStatusRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IModuleFolderServices sharePointFolderServices,
            ISyncForIntegrations syncForIntegrations,
            ICommonSettingService commonSettingService,
            IOrderOverviewServices orderOverviewServices,
            ISmtpMailboxServices smtpMailboxServices
           )
        {
            _projectRepository = projectRepository;
            _systemConfigRepository = systemConfigRepository;
            _buildingRepository = buildingRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _orderBuildingsRepository = orderBuildingsRepository;
            _orderOverviewServices = orderOverviewServices;
            _checklistRepository = checklistRepository;
            _orderChecklistRepository = orderChecklistRepository;
            _dBRepository = dBRepository;
            _orderStatusRepository = orderStatusRepository;
            _authServices = authServices;
            _productRepo = productRepo;
            _configuration = configuration;
            _hoursRepo = hoursRepo;
            _workTypesRepository = workTypesRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _invoiceRepository = invoiceRepository;
            _customerRepository = customerRepository;
            _productTaxRepository = productTaxRepository;
            _usersRepository = usersRepository;
            _sharePointFolderServices = sharePointFolderServices;
            _checklistApiConfiguration = checklistApiConfiguration;
            _orderOverviewRepository = orderOverviewRepository;
            _orderParticipantStatusRepository = orderParticipantStatusRepository;
            _systemConfigRepository = systemConfigRepository;
            _syncForIntegrations = syncForIntegrations;
            _smtpMailboxServices = smtpMailboxServices;
            userId = _authServices.GetUserId();
            _commonSettingService = commonSettingService;
        }

        [HttpGet]
        public async Task<IEnumerable<Order>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                //sync to sharepoint
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    obj = await _sharePointFolderServices.SyncOrderFolder(obj);
                    await _dBRepository.Update(obj);
                }

                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_view/{id}")]
        public async Task<ActionResult<OrderDetailViewModel>> GetView(
             [FromServices] IDBProcedureRepository dBProcedureRepository,
            int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id);
            return await dBProcedureRepository.GetOrderDetailView(parameters);
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<OrderPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OrderPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@customerid", paginationRequest.CustomerId);
            string responsible = string.Empty;
            if (paginationRequest.ResponsibleId != null && paginationRequest.ResponsibleId.Count > 0)
            {
                responsible = string.Join(",", paginationRequest.ResponsibleId);
            }
            parameters.Add("@responsibleid", responsible);
            parameters.Add("@projectleadid", paginationRequest.ProjectLeadId);
            parameters.Add("@typeid", paginationRequest.TypeId);
            parameters.Add("@search", searchTerm);

            //restrict controlled & invoiced status orders to technician
            var userObj = await _usersRepository.GetById(userId);
            if (paginationRequest.CustomerId == 0 &&
                (paginationRequest.Status == null || paginationRequest.Status.Count == 0)
                && userObj != null && userObj.Role_Id == Constants.USER_ROLE_TECHNICIAN)
            {
                if (paginationRequest.Status == null)
                {
                    paginationRequest.Status = new List<int>();
                }
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED);
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATE_ONGOING);
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATE_COMPLETED);
            }

            string status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Count > 0)
            {
                status = string.Join(",", paginationRequest.Status.Select(x => x.ToString()));
            }
            parameters.Add("@status", status);

            parameters.Add("@fromdate", paginationRequest.DateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateFrom) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@tilldate", paginationRequest.DateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateTo) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"//CommonHelper.GetSQLDateTime(DateTime.Now)

             PaginationResponse<OrderPaginationModel> orderPaginationResult = new PaginationResponse<OrderPaginationModel>();

            if (length <= 0)
            {
                length = Int32.MaxValue;
            }

            if (length == 0)
            {
                length = 1;//for safety
            }

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);

            string ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Count > 0)
            {
                ids = string.Join(",", paginationRequest.Ids.Select(x => x.ToString()));
            }
            parameters.Add("@ids", ids);

            orderPaginationResult.items = await dBProcedureRepository.PaginateOrders(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Count() > 0 ? (int)orderPaginationResult.items.FirstOrDefault().Total : 0;
            return orderPaginationResult;
        }

        [HttpPost]
        [Route("paginate_filter_for_pwa")]
        public async Task<ActionResult<PaginationResponse<OrderPaginationModel>>> PaginateAndFilterForPwa(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OrderPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (length <= 0)
            {
                length = Int32.MaxValue;
            }

            if (length == 0)
            {
                length = 1;//for safety
            }

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            string responsible = string.Empty;
            if (paginationRequest.ResponsibleId != null && paginationRequest.ResponsibleId.Count > 0)
            {
                responsible = string.Join(",", paginationRequest.ResponsibleId);
            }

            string status = string.Empty;
            if (paginationRequest.Status == null || paginationRequest.Status.Count == 0)
            {
                if (paginationRequest.Status == null)
                {
                    paginationRequest.Status = new List<int>();
                }
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED);
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATE_ONGOING);
            }
            
            if (paginationRequest.Status != null && paginationRequest.Status.Count > 0)
            {
                status = string.Join(",", paginationRequest.Status.Select(x => x.ToString()));
            }

            string ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Count > 0)
            {
                ids = string.Join(",", paginationRequest.Ids.Select(x => x.ToString()));
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters.Add("@search", searchTerm);
            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);
            parameters.Add("@customerid", paginationRequest.CustomerId);
            parameters.Add("@responsibleid", responsible);
            parameters.Add("@projectleadid", paginationRequest.ProjectLeadId);
            parameters.Add("@typeid", paginationRequest.TypeId);
            parameters.Add("@status", status);
            parameters.Add("@fromdate", paginationRequest.DateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateFrom) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@tilldate", paginationRequest.DateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateTo) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"//CommonHelper.GetSQLDateTime(DateTime.Now)
            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);
            parameters.Add("@ids", ids);
            parameters.Add("@user_id", userId);

            PaginationResponse<OrderPaginationModel> orderPaginationResult = new PaginationResponse<OrderPaginationModel>();

            orderPaginationResult.items = await dBProcedureRepository.PaginateOrdersForPwa(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Count() > 0 ? (int)orderPaginationResult.items.FirstOrDefault().Total : 0;
            return orderPaginationResult;
        }

        [HttpGet]
        [Route("get_my_orders")]
        public async Task<IEnumerable<OrderPaginationModel>> GetMyOrders(
            [FromServices] IDBProcedureRepository dBProcedureRepository
            )
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@user_id", userId);
            return await dBProcedureRepository.GetMyOrders(parameters);
        }

        [HttpGet]
        [Route("get_my_orders_including_completed")]
        public async Task<IEnumerable<OrderPaginationModelWithCompleted>> GetMyOrdersIncludingCompleted(
            [FromServices] IDBProcedureRepository dBProcedureRepository
            )
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@user_id", userId);
            return await dBProcedureRepository.GetMyOrdersIncludingCompleted(parameters);
        }

        [HttpGet]
        [Route("get_user_active_orders/{user_id}")]
        public async Task<IEnumerable<OrderPaginationModel>> GetUserActiveOrders(
           [FromServices] IDBProcedureRepository dBProcedureRepository,
           int user_id
           )
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@user_id", user_id);
            return await dBProcedureRepository.GetMyOrdersWithGlobalState(parameters);
        }

        [HttpGet]
        [Route("get_unassigned_orders")]
        public async Task<IEnumerable<OrderPaginationModel>> GetUnAssignedOrders(
            [FromServices] IDBProcedureRepository dBProcedureRepository
            )
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@status", Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED);//unassigned
            return await dBProcedureRepository.GetOrders(parameters);
        }

        [HttpGet]
        [Route("get_equipment_related_orders/{equipment_id}")]
        public async Task<IEnumerable<OrderPaginationModel>> GetEquipmentRelated(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<User> _userRepository,
            [FromServices] IDBRepository<OrderType> _orderTypeRepository,
            int equipment_id)
        {
            List<OrderPaginationModel> result = new List<OrderPaginationModel>();
            var orderEquipments = await orderEquipmentRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            var orderIds = orderEquipments.Select(x => x.Order_Id);
            var orders = await _dBRepository.GetMultiple(x => orderIds.Contains(x.Id));
            var orderTypes = await _orderTypeRepository.GetAll();
            var users = await _userRepository.GetAll();
            var customers = await _customerRepository.GetAll();

            foreach (var item in orders.ToList())
            {
                OrderPaginationModel model = new OrderPaginationModel();
                model.Id = item.Id;
                model.Name = item.Name;
                model.Number = item.Number;
                model.Status = item.Status;

                var currentOrderParticipants = new List<int>();
                if (!string.IsNullOrEmpty(item.Participant))
                {
                    currentOrderParticipants = JsonConvert.DeserializeObject<List<int>>(item.Participant);
                    if (currentOrderParticipants == null)
                    {
                        currentOrderParticipants = new List<int>();
                    }
                }

                if (item.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                {
                    model.Is_My_Order_Or_UnAssigned = 2;//unassigned
                }
                else if (item.ProjectLead_Id == userId || item.Responsible_Id == userId || currentOrderParticipants.Contains(userId))
                {
                    model.Is_My_Order_Or_UnAssigned = 1;//my order
                }
                model.Description = item.Description;
                model.Tasks_Performed = item.Tasks_Performed;
                model.StartDate = item.StartDate;
                model.SharePoint_Id = item.SharePoint_Id;
                model.Responsible_Id = item.Responsible_Id ?? 0;
                var typeObj = orderTypes.FirstOrDefault(x => x.Id == item.Type_Id);
                if (typeObj != null)
                {
                    model.Type = typeObj.Name;
                }
                if (item.Participant != null)
                {
                    var userObjs = users.Where(x => currentOrderParticipants.Contains(x.Id)).Select(x => x.Name).ToList();
                    if (userObjs != null && userObjs.Count > 0)
                    {
                        model.Participant_Name = string.Join(",", userObjs);
                    }
                }
                if (item.Responsible_Id != null)
                {
                    var userObj = users.FirstOrDefault(x => x.Id == item.Responsible_Id);
                    if (userObj != null)
                    {
                        model.ResponsibleName = userObj.Name;
                    }
                }
                var customerObj = customers.FirstOrDefault(x => x.Id == item.CustomerId);
                if (customerObj != null)
                {
                    model.CustomerName = customerObj.Name;
                }
                model.CustomerId = item.CustomerId;

                result.Add(model);
            }
            return result;
        }

        [HttpGet]
        [Route("get_building_related_orders/{building_id}")]
        public async Task<IEnumerable<OrderPaginationModel>> GetBuildingRelated(
            [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
            [FromServices] IDBRepository<User> _userRepository,
            [FromServices] IDBRepository<OrderType> _orderTypeRepository,
            int building_id)
        {
            List<OrderPaginationModel> result = new List<OrderPaginationModel>();
            var orderEquipments = await orderBuildingRepository.GetMultiple(x => x.Building_Id == building_id);
            var orderIds = orderEquipments.Select(x => x.Order_Id);
            var orders = await _dBRepository.GetMultiple(x => orderIds.Contains(x.Id));
            var orderTypes = await _orderTypeRepository.GetAll();
            var users = await _userRepository.GetAll();
            var customers = await _customerRepository.GetAll();

            foreach (var item in orders.ToList())
            {
                OrderPaginationModel model = new OrderPaginationModel();
                model.Id = item.Id;
                model.Name = item.Name;
                model.Number = item.Number;
                model.Status = item.Status;
                var currentOrderParticipants = new List<int>();
                if (!string.IsNullOrEmpty(item.Participant))
                {
                    currentOrderParticipants = JsonConvert.DeserializeObject<List<int>>(item.Participant);
                    if (currentOrderParticipants == null)
                    {
                        currentOrderParticipants = new List<int>();
                    }
                }

                if (item.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                {
                    model.Is_My_Order_Or_UnAssigned = 2;//unassigned
                }
                else if (item.ProjectLead_Id == userId || item.Responsible_Id == userId || currentOrderParticipants.Contains(userId))
                {
                    model.Is_My_Order_Or_UnAssigned = 1;//my order
                }
                model.Description = item.Description;
                model.Tasks_Performed = item.Tasks_Performed;
                model.StartDate = item.StartDate;
                model.SharePoint_Id = item.SharePoint_Id;
                model.Responsible_Id = item.Responsible_Id ?? 0;
                model.Participant = item.Participant;
                var typeObj = orderTypes.FirstOrDefault(x => x.Id == item.Type_Id);
                if (typeObj != null)
                {
                    model.Type = typeObj.Name;
                }
                if (item.Participant != null)
                {
                    var userObjs = users.Where(x => currentOrderParticipants.Contains(x.Id)).Select(x => x.Name).ToList();
                    if (userObjs != null && userObjs.Count > 0)
                    {
                        model.Participant_Name = string.Join(",", userObjs);
                    }
                }
                if (item.Responsible_Id != null)
                {
                    var userObj = users.FirstOrDefault(x => x.Id == item.Responsible_Id);
                    if (userObj != null)
                    {
                        model.ResponsibleName = userObj.Name;
                    }
                }
                var customerObj = customers.FirstOrDefault(x => x.Id == item.CustomerId);
                if (customerObj != null)
                {
                    model.CustomerName = customerObj.Name;
                }
                result.Add(model);
            }
            return result;
        }

        [HttpGet]
        [Route("get_invoice_customer/{order_id}")]
        public async Task<ActionResult<Customer>> GetCustomerInvoice(int order_id)
        {
            var orderObj = await _dBRepository.GetById(order_id);
            if (orderObj == null)
            {
                return NotFound();
            }
            var customerObj = await _customerRepository.GetById(orderObj.CustomerId);
            if (customerObj != null)
            {
                if (customerObj.Company_Id != null && customerObj.Company_Id != 0)
                {
                    customerObj = await _customerRepository.GetById(customerObj.Company_Id ?? 0);
                }
            }
            return customerObj;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Order> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        private Order validateResponsibleStatus(Order obj)
        {
            if (!string.IsNullOrEmpty(obj.Responsible_Status))
            {
                var orderState = JsonConvert.DeserializeObject<OrderStateModel>(obj.Responsible_Status);
                if (orderState.userid != 0)
                {
                    obj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                }
                else
                {
                    obj.Responsible_Status = null;
                }
            }
            return obj;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> Post(Order obj, int equipment_id, int building_id, string from_module, bool isfromequipmentrental)
        {
            // remove tripletex reference from new orders
            obj.Tripletex_Id = null;
            obj.Tripletex_Url = null;
            obj = validateResponsibleStatus(obj);

            if (obj.Participant == "[]" || string.IsNullOrEmpty(obj.Participant))
            {
                obj.Participant = null;
            }
            List<int> participants = new List<int>();
            if (!string.IsNullOrEmpty(obj.Participant_Status))
            {
                var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(obj.Participant_Status);
                if (orderStates != null)
                {
                    foreach (var orderState in orderStates)
                    {
                        if (orderState.userid != 0)
                        {
                            participants.Add(orderState.userid);
                        }
                    }
                }
            }

            if (participants.Count > 0)
            {
                obj.Participant = JsonConvert.SerializeObject(participants);
            }
            else
            {
                obj.Participant = null;
            }

            obj.Updated_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;
            obj.Number = await getNumber();
            //sync to sharepoint
            obj = await _sharePointFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

            //var userObj = _usersRepository.GetById(userId);
            if (obj.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || obj.Status == null)
            {
                if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                {
                    obj.Status = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                }
            }

            if (obj.Status != Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || obj.Status == null)
            {
                if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                {
                    obj.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
                }
            }


            if (obj.Status == Constants.CUSTOMER_ORDER_STATE_CONTROLLED)
            {
                obj.UserWhoChangedToControlled = userId;
            }

            if (obj.Status == Constants.CUSTOMER_ORDER_STATE_COMPLETED)
            {
                obj.CompletedBy = userId;
                obj.CompletedOn = DateTime.Now;
            }

            obj = await _syncForIntegrations.On_OrderCreate(obj);

            if (from_module == "projects" && obj.Project_Id != null && obj.Project_Id > 0)
            {
                var projectObj = await _projectRepository.GetById(obj.Project_Id ?? 0);
                if (projectObj != null)
                {
                    obj.HoursEstimation = projectObj.HoursEstimation;
                    obj.HoursNotifyPercentage = projectObj.HoursNotifyPercentage;
                    obj.NotifyWhenHoursReach = projectObj.NotifyWhenHoursReach;

                    obj.SumEstimation = projectObj.SumEstimation;
                    obj.SumNotifyPercentage = projectObj.SumNotifyPercentage;
                    obj.NotifyWhenSumReach = projectObj.NotifyWhenSumReach;

                    obj.ExpectedCost = projectObj.ExpectedCost;
                    obj.ExpectedEarning = projectObj.ExpectedEarning;
                    obj.ExpectedSale = projectObj.ExpectedSale;
                }
            }

            if (from_module == "buildings" && building_id > 0)
            {
                var building = await _buildingRepository.GetSingle(x => x.Id == building_id);
                if (building != null)
                {
                    obj.ExpectedCost = building.ExpectedCost;
                    obj.ExpectedEarning = building.ExpectedEarning;
                    obj.ExpectedSale = building.ExpectedSale;

                    obj.HoursEstimation = building.HoursEstimation;
                    obj.HoursNotifyPercentage = building.HoursNotifyPercentage;
                    obj.NotifyWhenHoursReach = building.NotifyWhenHoursReach;

                    obj.SumEstimation = building.SumEstimation;
                    obj.SumNotifyPercentage = building.SumNotifyPercentage;
                    obj.NotifyWhenSumReach = building.NotifyWhenSumReach;

                    obj.Earning_Percentage = building.Products_Earning_Percentage;
                    obj.Hours_Earning_Percentage = building.Hours_Earning_Percentage;
                    obj.Hours_Discount = (double)(building.Hours_Discount ?? 0);
                    obj.Products_Discount = (double)(building.Products_Discount ?? 0);

                    obj.IsHourlyBased = building.IsHourlyBased;
                    obj.HourCostPrice = building.HourCostPrice;
                    obj.HourSalePrice = building.HourSalePrice;
                    obj.RoundTrip_Km = building.RoundTrip_Km;
                }
            }

            var newObj = await _dBRepository.Add(obj);
            if (equipment_id > 0)
            {
                //add orderequipment relation
                OrderEquipment orderEquipment = new OrderEquipment();
                orderEquipment.Order_Id = newObj.Id;
                orderEquipment.Equipment_Id = equipment_id;
                await _orderEquipmentsRepository.Add(orderEquipment);

                //include the equipment products to orderoverview
                var allProducts = await _productRepo.GetAll();
                _orderOverviewServices.AddProductsToOrderFromEquipment(equipment_id, newObj.Id, allProducts.ToList(), userId, isfromequipmentrental);
            }

            if (building_id > 0)
            {
                //add orderequipment relation
                OrderBuilding orderBuilding = new OrderBuilding();
                orderBuilding.Order_Id = newObj.Id;
                orderBuilding.Building_Id = building_id;
                await _orderBuildingsRepository.Add(orderBuilding);
            }


            //check for response/participant status and set status to completed
            if (newObj.Status == Constants.CUSTOMER_ORDER_STATE_ONGOING)
            {
                int state = Constants.CUSTOMER_ORDER_STATE_COMPLETED;
                if (!string.IsNullOrEmpty(newObj.Responsible_Status))
                {
                    var orderState = JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status);
                    if (orderState.userid != 0)
                    {
                        if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                        {
                            orderState.state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                            newObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                        }
                        if (orderState != null && orderState.state != Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                        {
                            state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                        }
                    }
                    else
                    {
                        newObj.Responsible_Status = null;
                    }
                }
                if (!string.IsNullOrEmpty(newObj.Participant_Status))
                {
                    var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(newObj.Participant_Status);
                    if (orderStates != null)
                    {
                        List<OrderStateModel> validStates = new List<OrderStateModel>();
                        foreach (var orderState in orderStates)
                        {
                            if (orderState.userid != 0)
                            {
                                if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                                {
                                    orderState.state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                }

                                if (orderState.state != Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                                {
                                    state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                }
                                validStates.Add(orderState);
                            }
                        }
                        if (validStates.Count > 0)
                        {
                            newObj.Participant_Status = JsonConvert.SerializeObject(validStates);
                        }
                    }
                }

                newObj.Status = state;

                newObj = await _dBRepository.Update(newObj);

                newObj = await _syncForIntegrations.On_OrderUpdate(newObj);
            }


            // send order status to project leader
            await Task.Run(() => sendOrderStatusToProjectLeader(null, newObj));

            //participant states in seperate table
            await Task.Run(() => manageParticipantStates(newObj));

            // create default checklists
            await Task.Run(() => createDefaultChecklists(new List<Order> { newObj }));

            return newObj;
        }



        [HttpPost]
        [Route("create_orders_from_equipment")]
        public async Task<IEnumerable<int>> CreateOrders(
            [FromServices] IDBRepository<Equipment> equipmentsRepository,
            [FromServices] IDBRepository<OrderType> orderTypesRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepository,
            [FromServices] IDBRepository<OrderCategory> orderCategoryRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentsRepository,
            [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromBody] List<int> equipment_ids, bool include_equipment_products
            )
        {
            List<int> createdOrderIds = new List<int>();
            var createdOrders = new List<Order>();
            if (equipment_ids != null && equipment_ids.Count > 0)
            {
                var allEquipments = await equipmentsRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
                var defaultType = await orderTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                var defaultCategory = await orderCategoryRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                var allProducts = await _productRepo.GetAll();
                var allCustomers = await customerRepository.GetAll();

                foreach (var equipment in allEquipments)
                {
                    Order obj = new Order();

                    obj.Name = String.Empty;

                    obj.StartDate = DateTime.Now;
                    obj.EndDate = obj.StartDate;
                    obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    obj.ProjectLead_Id = _authServices.GetUserId();

                    if (equipment.Customer_Id != null)
                    {
                        obj.CustomerId = equipment.Customer_Id ?? 0;
                        if (obj.CustomerId > 0)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.CustomerId);
                            if (customerObj != null)
                            {
                                if (string.IsNullOrEmpty(customerObj.Address))
                                {
                                    var customerAddresses = await customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                    if (customerAddresses != null && customerAddresses.Count() > 0)
                                    {
                                        var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                                        if (defaultAddress == null)
                                        {
                                            defaultAddress = customerAddresses.FirstOrDefault();
                                        }
                                        if (defaultAddress != null)
                                        {
                                            var addressProps = new List<string>() { defaultAddress.Address1, defaultAddress.Address2, defaultAddress.City, defaultAddress.PostCode };
                                            addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                                            obj.Address = String.Join(", ", addressProps.ToArray());
                                        }
                                    }
                                }
                                else
                                {
                                    var addressProps = new List<string>() { customerObj.Address, customerObj.City, customerObj.PostCode };
                                    addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                                    obj.Address = String.Join(", ", addressProps.ToArray());
                                }

                                obj.CustomerPhone = customerObj.Phone;
                                obj.CustomerEmail = customerObj.Email;
                            }
                        }
                    }

                    if (defaultType != null)
                    {
                        obj.Type_Id = defaultType.Id;
                    }

                    if (defaultCategory != null)
                    {
                        obj.Category_Id = defaultCategory.Id;
                    }

                    obj = validateResponsibleStatus(obj);

                    if (obj.Participant == "[]" || string.IsNullOrEmpty(obj.Participant))
                    {
                        obj.Participant = null;
                    }
                    List<int> participants = new List<int>();
                    if (!string.IsNullOrEmpty(obj.Participant_Status))
                    {
                        var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(obj.Participant_Status);
                        if (orderStates != null)
                        {
                            foreach (var orderState in orderStates)
                            {
                                if (orderState.userid != 0)
                                {
                                    participants.Add(orderState.userid);
                                }
                            }
                        }
                    }

                    if (participants.Count > 0)
                    {
                        obj.Participant = JsonConvert.SerializeObject(participants);
                    }
                    else
                    {
                        obj.Participant = null;
                    }

                    obj.Updated_By = userId;
                    obj.Updated_On = DateTime.Now;
                    obj.Created_By = userId;
                    obj.Created_On = DateTime.Now;
                    obj.Number = await getNumber();
                    //sync to sharepoint
                    obj = await _sharePointFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

                    //var userObj = _usersRepository.GetById(userId);
                    if (obj.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                        }
                    }

                    if (obj.Status != Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
                        }
                    }


                    if (obj.Status == Constants.CUSTOMER_ORDER_STATE_CONTROLLED)
                    {
                        obj.UserWhoChangedToControlled = userId;
                    }

                    if (obj.Status == Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                    {
                        obj.CompletedBy = userId;
                        obj.CompletedOn = DateTime.Now;
                    }

                    obj = await _syncForIntegrations.On_OrderCreate(obj);

                    var newObj = await _dBRepository.Add(obj);

                    createdOrders.Add(newObj);
                    createdOrderIds.Add(newObj.Id);

                    //add orderequipment relation
                    OrderEquipment orderEquipment = new OrderEquipment();
                    orderEquipment.Order_Id = newObj.Id;
                    orderEquipment.Equipment_Id = equipment.Id;
                    await orderEquipmentsRepository.Add(orderEquipment);

                    //add orderfacilityaddress relation
                    if (equipment.Building_Id != null && equipment.Building_Id != 0)
                    {
                        OrderBuilding building = new OrderBuilding();
                        building.Order_Id = newObj.Id;
                        building.Building_Id = (int)equipment.Building_Id;
                        await orderBuildingRepository.Add(building);
                    }

                    if (include_equipment_products)
                    {
                        //include the equipment products to orderoverview
                        orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId);
                    }
                }
            }
            if (createdOrderIds != null && createdOrderIds.Count > 0)
            {
                // return createdOrderIds[0];
                return createdOrderIds;
            }
            if (createdOrders != null && createdOrders.Count > 0)
            {
                // create default checklists
                await Task.Run(() => createDefaultChecklists(createdOrders));
            }
            return createdOrderIds;
        }

        [HttpPost]
        [Route("create_orders_from_facility")]
        public async Task<ActionResult<int>> CreateOrdersFromFacility(
           [FromServices] IDBRepository<Building> buildingRepository,
           [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepository,
           [FromServices] IDBRepository<OrderType> orderTypesRepository,
           [FromServices] IDBRepository<OrderCategory> orderCategoryRepository,
           [FromServices] IDBRepository<Equipment> equipmentsRepository,
           [FromServices] IDBRepository<OrderEquipment> orderEquipmentsRepository,
           [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
           [FromServices] IOrderOverviewServices orderOverviewServices,
           [FromBody] List<int> building_ids, bool include_equipment_products
           )
        {
            List<int> createdOrderIds = new List<int>();
            var createdOrders = new List<Order>();
            if (building_ids != null && building_ids.Count > 0)
            {
                var allBuildings = await buildingRepository.GetMultiple(x => building_ids.Contains(x.Id));
                var defaultType = await orderTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                var defaultCategory = await orderCategoryRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                var allProducts = await _productRepo.GetAll();
                foreach (var item in allBuildings)
                {
                    Order obj = new Order();

                    obj.Name = String.Empty;

                    obj.StartDate = DateTime.Now;
                    obj.EndDate = null;
                    obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    obj.ProjectLead_Id = _authServices.GetUserId();

                    var _mainCustomer = await customerBuildingRepository.GetSingle(x => x.Building_Id == item.Id && x.IsMainContact == true);
                    if (_mainCustomer == null)
                    {
                        _mainCustomer = await customerBuildingRepository.GetSingle(x => x.Building_Id == item.Id);
                    }
                    if (_mainCustomer != null)
                    {
                        obj.CustomerId = _mainCustomer.Customer_Id;
                    }

                    if (defaultType != null)
                    {
                        obj.Type_Id = defaultType.Id;
                    }

                    if (defaultCategory != null)
                    {
                        obj.Category_Id = defaultCategory.Id;
                    }

                    obj = validateResponsibleStatus(obj);

                    if (obj.Participant == "[]" || string.IsNullOrEmpty(obj.Participant))
                    {
                        obj.Participant = null;
                    }
                    List<int> participants = new List<int>();
                    if (!string.IsNullOrEmpty(obj.Participant_Status))
                    {
                        var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(obj.Participant_Status);
                        if (orderStates != null)
                        {
                            foreach (var orderState in orderStates)
                            {
                                if (orderState.userid != 0)
                                {
                                    participants.Add(orderState.userid);
                                }
                            }
                        }
                    }

                    if (participants.Count > 0)
                    {
                        obj.Participant = JsonConvert.SerializeObject(participants);
                    }
                    else
                    {
                        obj.Participant = null;
                    }

                    obj.Updated_By = userId;
                    obj.Updated_On = DateTime.Now;
                    obj.Created_By = userId;
                    obj.Created_On = DateTime.Now;
                    obj.Number = await getNumber();
                    //sync to sharepoint
                    obj = await _sharePointFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

                    //var userObj = _usersRepository.GetById(userId);
                    if (obj.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                        }
                    }

                    if (obj.Status != Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
                        }
                    }


                    if (obj.Status == Constants.CUSTOMER_ORDER_STATE_CONTROLLED)
                    {
                        obj.UserWhoChangedToControlled = userId;
                    }

                    if (obj.Status == Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                    {
                        obj.CompletedBy = userId;
                        obj.CompletedOn = DateTime.Now;
                    }

                    obj = await _syncForIntegrations.On_OrderCreate(obj);

                    var newObj = await _dBRepository.Add(obj);

                    createdOrders.Add(newObj);
                    createdOrderIds.Add(newObj.Id);

                    //set Visit date and time
                    item.Last_visit = DateTime.UtcNow;
                    if (item.ServiceInterval != null)
                    {
                        if (item.ServiceInterval != 0)
                        {
                            item.Planned_Visit = DateTime.UtcNow.AddMonths((int)item.ServiceInterval);
                        }
                    }
                    await buildingRepository.Update(item);

                    //add OrderBuilding relation
                    OrderBuilding orderBuilding = new OrderBuilding();
                    orderBuilding.Order_Id = newObj.Id;
                    orderBuilding.Building_Id = item.Id;
                    await orderBuildingRepository.Add(orderBuilding);

                    foreach (var equipment in (await equipmentsRepository.GetMultiple(x => x.Building_Id == item.Id)))
                    {
                        //add orderequipment relation
                        OrderEquipment orderEquipment = new OrderEquipment();
                        orderEquipment.Order_Id = newObj.Id;
                        orderEquipment.Equipment_Id = equipment.Id;
                        await orderEquipmentsRepository.Add(orderEquipment);

                        //
                        if (include_equipment_products)
                        {
                            //include the equipment products to orderoverview
                            orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId);
                        }
                    }
                }
            }
            if (createdOrderIds != null && createdOrderIds.Count > 0)
            {
                return createdOrderIds[0];
            }
            if (createdOrders != null && createdOrders.Count > 0)
            {
                // create default checklists
                await Task.Run(() => createDefaultChecklists(createdOrders));
            }
            return 0;
        }

        [HttpPost]
        [Route("copy_order")]
        public async Task<ActionResult<ResultBase>> CopyOrder(CopyOrderModel request)
        {
            try
            {
                if (request.order_ids != null && request.order_ids.Count > 0)
                {
                    var allOrders = await _dBRepository.GetMultiple(x => request.order_ids.Contains(x.Id));
                    foreach (var item in allOrders)
                    {
                        if (request.copy_as_sub_order == false)
                        {
                            item.Main_Order_Id = null;
                        }
                        else
                        {
                            item.Main_Order_Id = item.Id;
                        }
                        item.SharePoint_Id = null;
                        item.SharePoint_Link = null;
                        item.CoBuilder_Folder_SharePoint_Id = string.Empty;
                        item.CoBuilder_Folder_SharePoint_Link = string.Empty;
                        item.Tripletex_Id = null;
                        item.Tripletex_Url = null;
                        item.Number = null;
                        item.OfferId = null;
                        item.StartAt = null;
                        item.EndAt = null;
                        item.Id = 0;

                        await Post(item, 0, 0, null, false);
                    }
                    return new ResultBase { status = true, errorCode = (int)HttpStatusCode.OK };
                }
                else
                {
                    return new ResultBase { status = false, errorCode = (int)HttpStatusCode.OK, errorMessage = "ids are missing" };
                }
            }
            catch (Exception ex)
            {

                return new ResultBase { status = false, errorCode = (int)HttpStatusCode.BadRequest, errorMessage = ex.Message };
            }

        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Order>> Put(
            [FromServices] IDBRepository<ResourcePlanning> resourcePlanningRepository,
            int id, Order order, bool isfromequipmentrental)
        {
            var obj = await _dBRepository.GetById(id);

            var hasChecklistOnExisting = obj.ChecklistDefaultId != null && obj.ChecklistDefaultId > 0;
            if (obj != null)
            {
                var oldProjectId = obj.Project_Id;
                bool eventOccuresOnSpecificDay = obj.OccurOnSpecificDays ?? false;

                order.Number = obj.Number;
                order = validateResponsibleStatus(order);

                if (order.Participant == "[]" || string.IsNullOrEmpty(order.Participant))
                {
                    order.Participant = null;
                }
                List<int> participants = new List<int>();
                if (!string.IsNullOrEmpty(order.Participant_Status))
                {
                    var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                    if (orderStates != null)
                    {
                        foreach (var orderState in orderStates)
                        {
                            if (orderState.userid != 0)
                            {
                                participants.Add(orderState.userid);
                            }
                        }
                    }
                }

                if (participants.Count > 0)
                {
                    order.Participant = JsonConvert.SerializeObject(participants);
                }
                else
                {
                    order.Participant = null;
                }
                order.Id = obj.Id;
                order.Created_On = obj.Created_On;
                order.Created_By = obj.Created_By;

                // sync to sharepoint
                if (string.IsNullOrEmpty(order.SharePoint_Id))
                {
                    order = await _sharePointFolderServices.SyncOrderFolder(order);
                }
                // Now CoBuilder_Folder will store on server 
                if (string.IsNullOrEmpty(order.CoBuilder_Folder_SharePoint_Id))
                {
                    order = await _sharePointFolderServices.SyncOrderCoBuilderFolder(order);
                }

                if (obj.Status != order.Status && order.Status == Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                {
                    order.CompletedBy = userId;
                    order.CompletedOn = DateTime.Now;
                }

                var newObj = await _dBRepository.Update(order);


                if (!hasChecklistOnExisting)
                {
                    // create default checklists
                    await Task.Run(() => createDefaultChecklists(new List<Order> { newObj }));
                }

                newObj.Updated_On = DateTime.Now;
                newObj.Updated_By = userId;

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || newObj.Status == null)
                {
                    if ((newObj.Responsible_Id != null && newObj.Responsible_Id != 0) || !string.IsNullOrEmpty(newObj.Participant))
                    {
                        newObj.Status = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                    }
                }

                if (newObj.Status != Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || newObj.Status == null)
                {
                    if ((newObj.Responsible_Id == null || newObj.Responsible_Id == 0) && string.IsNullOrEmpty(newObj.Participant))
                    {
                        newObj.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
                    }
                }

                //check for response/participant status and set status to completed
                if (newObj.Status == Constants.CUSTOMER_ORDER_STATE_ONGOING)
                {
                    int state = Constants.CUSTOMER_ORDER_STATE_COMPLETED;
                    if (!string.IsNullOrEmpty(newObj.Responsible_Status))
                    {
                        var orderState = JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status);
                        if (orderState.userid != 0)
                        {
                            if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                            {
                                orderState.state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                newObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                            }
                            if (orderState != null && orderState.state != Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                            {
                                state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                            }
                        }
                        else
                        {
                            newObj.Responsible_Status = null;
                        }

                    }
                    if (!string.IsNullOrEmpty(newObj.Participant_Status))
                    {
                        var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(newObj.Participant_Status);
                        if (orderStates != null)
                        {
                            List<OrderStateModel> validStates = new List<OrderStateModel>();
                            foreach (var orderState in orderStates)
                            {
                                if (orderState.userid != 0)
                                {
                                    if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                                    {
                                        orderState.state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                    }

                                    if (orderState.state != Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                                    {
                                        state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                    }
                                    validStates.Add(orderState);
                                }
                            }
                            if (validStates.Count > 0)
                            {
                                newObj.Participant_Status = JsonConvert.SerializeObject(validStates);
                            }
                        }
                    }
                    newObj.Status = state;
                }

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATE_CONTROLLED)
                {
                    newObj.UserWhoChangedToControlled = userId;
                }

                // when project is updated, we have to remove the isMainOrderFlag
                if (oldProjectId != null)
                {
                    if (newObj.Project_Id == null || newObj.Project_Id != oldProjectId)
                    {
                        newObj.IsMainOrder = false;
                    }
                }

                var updatedObj = await _dBRepository.Update(newObj);

                if ((updatedObj.OccurOnSpecificDays == null || updatedObj.OccurOnSpecificDays == false) && obj.StartAt != updatedObj.StartAt || obj.EndAt != updatedObj.EndAt)
                {
                    if (!string.IsNullOrEmpty(updatedObj.StartAt) && !string.IsNullOrEmpty(updatedObj.EndAt))
                    {
                        var resourcePlans = await resourcePlanningRepository.GetMultiple(x => x.OrderId == updatedObj.Id);
                        if (resourcePlans != null && resourcePlans.Count() > 0)
                        {
                            foreach (var resourcePlan in resourcePlans)
                            {
                                resourcePlan.StartAt = updatedObj.StartAt;
                                resourcePlan.EndAt = updatedObj.EndAt;
                                await resourcePlanningRepository.Update(resourcePlan);
                            }
                        }
                    }
                }

                // send order status to project leader
                await Task.Run(() => sendOrderStatusToProjectLeader(obj, updatedObj));

                updatedObj = await _syncForIntegrations.On_OrderUpdate(updatedObj);

                //participant states in seperate table
                await Task.Run(() => manageParticipantStates(newObj));
                // 
                if (isfromequipmentrental)
                {
                    var orderEquipmentFirstRecord = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == order.Id);
                    if (orderEquipmentFirstRecord != null)
                    {
                        await _orderOverviewServices.UpdateOverViewItems(order.Id, orderEquipmentFirstRecord.Equipment_Id, isfromequipmentrental);
                    }
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("set_as_main_order/{project_id}/{order_id}")]
        public async Task<ActionResult<ResultBase>> SetAsMainCustomer(int project_id, int order_id, bool ismain)
        {
            try
            {
                var existingRecords = await _dBRepository.GetMultiple(x => x.Project_Id == project_id);
                if (ismain)
                {
                    foreach (var item in existingRecords)
                    {
                        item.IsMainOrder = item.Id == order_id ? true : false;

                        await _dBRepository.Update(item);
                    }
                }
                else
                {
                    var oldObj = existingRecords.FirstOrDefault(x => x.Id == order_id);
                    if (oldObj != null)
                    {
                        oldObj.IsMainOrder = false;
                        await _dBRepository.Update(oldObj);
                    }
                }
                return new ResultBase { status = true, errorCode = 0, errorMessage = "saved" };
            }
            catch (Exception ex)
            {
                return new ResultBase { status = false, errorCode = 1, errorMessage = ex.Message };
            }
        }

        [HttpPost]
        [Route("order_sharePoint_folders_create/{id}")]
        public async Task<bool> OrderSharePointFoldersSync(int id)
        {
            try
            {
                var order = await _dBRepository.GetById(id);
                //sync to sharepoint
                if (string.IsNullOrEmpty(order.SharePoint_Id))
                {
                    order = await _sharePointFolderServices.SyncOrderFolder(order);
                }
                // Now CoBuilder_Folder will store on server 
                if (string.IsNullOrEmpty(order.CoBuilder_Folder_SharePoint_Id))
                {
                    order = await _sharePointFolderServices.SyncOrderCoBuilderFolder(order);
                }
                await _dBRepository.Update(order);
                return true;
            }
            catch (Exception)
            {
                return true;
            }
        }
        [HttpPost]
        [Route("update_status/{id}")]
        public async Task<ActionResult<Order>> UpdateStatus(int id, int status)
        {
            var order = await _dBRepository.GetById(id);
            if (order != null)
            {
                order.Status = status;

                if (order.Participant == "[]" || string.IsNullOrEmpty(order.Participant))
                {
                    order.Participant = null;
                }
                List<int> participants = new List<int>();
                if (!string.IsNullOrEmpty(order.Participant_Status))
                {
                    var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                    if (orderStates != null)
                    {
                        foreach (var orderState in orderStates)
                        {
                            if (orderState.userid != 0)
                            {
                                participants.Add(orderState.userid);
                            }
                        }
                    }
                }

                if (participants.Count > 0)
                {
                    order.Participant = JsonConvert.SerializeObject(participants);
                }
                else
                {
                    order.Participant = null;
                }

                //sync to sharepoint
                if (string.IsNullOrEmpty(order.SharePoint_Id))
                {
                    order = await _sharePointFolderServices.SyncOrderFolder(order);
                }

                if (order.Status == Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                {
                    order.CompletedBy = userId;
                    order.CompletedOn = DateTime.Now;
                }

                var newObj = await _dBRepository.Update(order);

                newObj.Updated_On = DateTime.Now;
                newObj.Updated_By = userId;

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || newObj.Status == null)
                {
                    if ((newObj.Responsible_Id != null && newObj.Responsible_Id != 0) || !string.IsNullOrEmpty(newObj.Participant))
                    {
                        newObj.Status = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                    }
                }

                if (newObj.Status != Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || newObj.Status == null)
                {
                    if ((newObj.Responsible_Id == null || newObj.Responsible_Id == 0) && string.IsNullOrEmpty(newObj.Participant))
                    {
                        newObj.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
                    }
                }

                //check for response/participant status and set status to completed
                if (newObj.Status == Constants.CUSTOMER_ORDER_STATE_ONGOING)
                {
                    int state = Constants.CUSTOMER_ORDER_STATE_COMPLETED;
                    if (!string.IsNullOrEmpty(newObj.Responsible_Status))
                    {
                        var orderState = JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status);
                        if (orderState.userid != 0)
                        {
                            if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                            {
                                orderState.state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                newObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                            }
                            if (orderState != null && orderState.state != Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                            {
                                state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                            }
                        }
                        else
                        {
                            newObj.Responsible_Status = null;
                        }

                    }
                    if (!string.IsNullOrEmpty(newObj.Participant_Status))
                    {
                        var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(newObj.Participant_Status);
                        if (orderStates != null)
                        {
                            List<OrderStateModel> validStates = new List<OrderStateModel>();
                            foreach (var orderState in orderStates)
                            {
                                if (orderState.userid != 0)
                                {
                                    if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                                    {
                                        orderState.state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                    }

                                    if (orderState.state != Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                                    {
                                        state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                                    }
                                    validStates.Add(orderState);
                                }
                            }
                            if (validStates.Count > 0)
                            {
                                newObj.Participant_Status = JsonConvert.SerializeObject(validStates);
                            }
                        }
                    }
                    newObj.Status = state;
                }

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATE_CONTROLLED)
                {
                    newObj.UserWhoChangedToControlled = userId;
                }

                newObj = await _dBRepository.Update(newObj);

                // send order status to project leader
                await Task.Run(() => sendOrderStatusToProjectLeader(order, newObj));


                //participant states in seperate table
                await Task.Run(() => manageParticipantStates(newObj));

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_order_from_offer/{offer_id}")]
        public async Task<ActionResult<Order>> CreateFromOffer(
            [FromServices] IOfferServices offerServices,
            int offer_id)
        {
            var nextOrderNumber = await getNumber();
            return await offerServices.CreateOrderFromOffer(offer_id, nextOrderNumber);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            [FromServices] IDBRepository<OrderBuilding> orderBuildingsRepo,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);

                await _syncForIntegrations.On_OrderDelete(obj);

                //delete relation
                await orderEquipmentRepo.DeleteMultiple(x => x.Order_Id == obj.Id);
                await orderBuildingsRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            [FromServices] IDBRepository<OrderBuilding> orderBuildingsRepo,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    //delete relation
                    await orderEquipmentRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                    await orderBuildingsRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                    await _syncForIntegrations.On_OrderDelete(obj);

                    await _dBRepository.Delete(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> Export([FromServices] IOrderServices orderServices,
            OrderExportFilter model)
        {
            var filePath = await orderServices.ExportOrdersAsXlsx(model);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] IOrderServices orderServices)
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath();
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        orderServices.ImportOrders(fullPath);
                    }
                }
            }
            return true;
        }


        #region Private_Methods

        private async void manageParticipantStates(Order order)
        {
            var existingObjsEnumList = await _orderParticipantStatusRepository.GetMultiple(x => x.OrderId == order.Id);
            var existingObjs = existingObjsEnumList.ToList();
            List<int> addedUserIds = new List<int>();
            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                if (orderStates != null)
                {
                    foreach (var orderState in orderStates)
                    {
                        if (orderState.userid != 0)
                        {
                            addedUserIds.Add(orderState.userid);
                            var existingObj = existingObjs.FirstOrDefault(x => x.UserId == orderState.userid && x.State == orderState.state);
                            if (existingObj == null)
                            {
                                existingObj = new OrderParticipantStatu();
                                existingObj.UserId = orderState.userid;
                                existingObj.OrderId = order.Id;
                                existingObj.State = orderState.state;
                                existingObj = await _orderParticipantStatusRepository.Add(existingObj);
                                existingObjs.Add(existingObj);
                            }
                            else
                            {
                                existingObj.State = orderState.state;
                                await _orderParticipantStatusRepository.Update(existingObj);
                            }
                        }
                    }
                }

            }

            var deletableObjs = existingObjs.Where(x => !addedUserIds.Contains(x.UserId));
            foreach (var item in deletableObjs)
            {
                await _orderParticipantStatusRepository.Delete(item);
            }
        }

        #endregion

        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<OrderReportResult>> GetReports(OrderReportRequestModel request)
        {
            return await GetReportResult(request);
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderReportRequestModel filter)
        {
            var results = await GetReportResult(filter);
            return Path.GetFileName(GenerateExcel(results));
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareOrderReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await GetReportResult(shareReportModel);
                string xlsxFile = GenerateExcel(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await GetReportResult(shareReportModel);
                string xlsxFile = GenerateExcel(results);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Ordrerapport", string.Empty, attachments);
            return true;
        }

        [HttpGet("get_order_counts")]
        public ActionResult<OrdersTotal> GetTotalCount([FromServices] IDBRepository<WarehouseOrder> warehouseOrder,
            [FromServices] IDBRepository<CCSheet> ccsheetRepository,
            [FromServices] IDBRepository<Order> orderRepository)
        {
            var getSupplierCount = warehouseOrder.GetMultiple(x => x.Type == Constants.ORDER_TYPE_SUPPLIER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_RECEIVED)).Result.Count();
            var getTransferCount = warehouseOrder.GetMultiple(x => x.Type == Constants.ORDER_TYPE_TRANSFER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_RECEIVED)).Result.Count();
            var getAdjustmentCount = warehouseOrder.GetMultiple(x => x.Type == Constants.ORDER_TYPE_ADJUSTMENT && (x.Status != Constants.ORDER_STATE_RECEIVED)).Result.Count();
            var getOrderCount = 0; // orderRepository.GetMultiple(x => x.State == Constants.CUSTOMER_ORDER_STATUS_FOR_PRODUCTION && (x.StoreSales == null || (x.StoreSales != null && (bool)!x.StoreSales))).Count();
            var getStoreSaleCount = 0; // orderRepository.GetMultiple(x => x.State == Constants.CUSTOMER_ORDER_STATUS_FOR_PRODUCTION && (x.StoreSales != null && (bool)x.StoreSales)).Count();
            var getCCSheetCount = ccsheetRepository.GetMultiple(x => x.Status == Constants.CCSHEET_STATE_ON_GOING || (x.EditCount <= 1 && (x.HavingConflict != null && (bool)x.HavingConflict))).Result.Count();
            OrdersTotal ordersTotal = new OrdersTotal();
            ordersTotal.CCSheetTotal = getCCSheetCount;
            ordersTotal.CustomerOrderTotal = getOrderCount;
            ordersTotal.SupplierOrderTotal = getSupplierCount;
            ordersTotal.TransferOrderTotal = getTransferCount;
            ordersTotal.AdjustmentOrderTotal = getAdjustmentCount;
            ordersTotal.StoreSaleTotal = getStoreSaleCount;
            return ordersTotal;
        }

        #region Privatemethods

        private async Task createDefaultChecklists(List<Order> orders)
        {
            if (orders != null && orders.Count > 0)
            {
                var allChecklists = await _checklistRepository.GetAll();
                foreach (Order order in orders)
                {
                    if (order != null && order.ChecklistDefaultId != null && order.ChecklistDefaultId > 0)
                    {
                        var defaultChecklists = new List<CheckList>();

                        foreach (var checklist in allChecklists)
                        {
                            try
                            {
                                if (!string.IsNullOrEmpty(checklist.ChecklistDefaultIds) && checklist.ChecklistDefaultIds != "[]")
                                {
                                    var parsedDefaultIds = JsonConvert.DeserializeObject<List<int>>(checklist.ChecklistDefaultIds);
                                    if (parsedDefaultIds != null && parsedDefaultIds.Count > 0 && parsedDefaultIds.Contains(order.ChecklistDefaultId ?? 0))
                                    {
                                        defaultChecklists.Add(checklist);
                                    }
                                }
                            }
                            catch(Exception ex)
                            {

                            }
                        }

                        // defaultChecklists = _checklistRepository.GetMultiple(x => x.ChecklistDefaultId != null && x.ChecklistDefaultId == order.ChecklistDefaultId);
                        if (defaultChecklists != null && defaultChecklists.Count > 0)
                        {
                            var checklistBulkSaveModel = new List<ChecklistAPISaveModel>() { };
                            foreach (var checklist in defaultChecklists)
                            {
                                checklistBulkSaveModel.Add(new ChecklistAPISaveModel()
                                {
                                    Form_Id = checklist.Form_Id,
                                    Data = "{}"
                                });
                            }
                            var savedChecklists = await makePostRequest<List<ChecklistAPISaveModel>>(checklistBulkSaveModel);

                            if (savedChecklists != null && savedChecklists.Count > 0)
                            {
                                var orderChecklistBulkModel = new List<OrderChecklist>();
                                foreach (var checklist in savedChecklists)
                                {
                                    var newOrderCheckList = new OrderChecklist()
                                    {
                                        Form_Id = checklist.Form_Id,
                                        Name = defaultChecklists.Find(x => x.Form_Id == checklist.Form_Id)?.Name,
                                        Checklist_Id = checklist._id,
                                        Order_Id = order.Id,
                                        Updated_On = DateTime.Now,
                                        Updated_By = userId
                                    };
                                    orderChecklistBulkModel.Add(newOrderCheckList);
                                }

                                await _orderChecklistRepository.AddMultiple(orderChecklistBulkModel);
                            }
                        }
                    }

                }
            }
        }

        private async Task<T> makePostRequest<T>(List<ChecklistAPISaveModel> models)
        {
            string url = $"{_checklistApiConfiguration.Url}api/checklists/bulk_save";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("x-accesstoken", _checklistApiConfiguration.AuthToken);

                var json = JsonConvert.SerializeObject(models);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(url, data);
                var resposnseText = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(resposnseText);
            }
        }

        private async Task<int> getNumber()
        {
            int numStarts = 10000;

            var allRecords = await _dBRepository.GetAll();
            if (allRecords != null && allRecords.Count() > 0)
            {
                numStarts = allRecords.Max(x => x.Number ?? numStarts);
            }

            numStarts = numStarts + 1;

            return numStarts;
        }

        /* private Order syncToSharePoint(Order obj)
         {
             if (string.IsNullOrEmpty(obj.SharePoint_Id))
             {
                 string orderNumber = string.Empty;
                 if(obj.Number != null)
                 {
                     orderNumber = obj.Number.ToString();
                 }
                 var sPFolder = _sharePointServices.FindOrCreateFolder(userId, null, orderNumber);
                 if (sPFolder != null)
                 {
                     obj.SharePoint_Link = sPFolder.WebUrl;
                     obj.SharePoint_Id = sPFolder.Id;
                     _dBRepository.Update(obj);
                 }
             }
             return obj;
         }
         */

        private async Task sendOrderStatusToProjectLeader(Order oldOrderObj, Order newOrderObj)
        {
            if (newOrderObj.Status != null && newOrderObj.Status > 0)
            {
                var sendClosedNotification = oldOrderObj == null || oldOrderObj.Status == null || oldOrderObj.Status == 0
                       ? true
                       : (newOrderObj.Status != oldOrderObj.Status ? true : false);
                if (sendClosedNotification)
                {
                    var orderStatusObj = await _orderStatusRepository.GetSingle(x => x.DefaultId == newOrderObj.Status);
                    if (orderStatusObj != null && orderStatusObj.CanSendNotification == true && !string.IsNullOrEmpty(orderStatusObj.NotificationTemplate))
                    {
                        // send mail to project leader
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        var projectLeader = await _usersRepository.GetById(newOrderObj.ProjectLead_Id ?? 0);
                        if (projectLeader != null && !string.IsNullOrEmpty(projectLeader.Email))
                        {
                            var subject = $"Order status updated";
                            string webUrl = _configuration["WebUrl"];
                            string taskUrl = $"{webUrl}orders/{newOrderObj.Id}/detail";
                            string body = orderStatusObj.NotificationTemplate;

                            var moduleFieldValues = CommonHelper.ToDictionary<object>(newOrderObj);
                            body = ReplaceDocPlaceholdersWithValues(body, moduleFieldValues);
                            body += $"<br /> <a href='{taskUrl}'> Click here to view </a>";

                            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { projectLeader.Email }, null, null, subject, body, null);
                        }
                    }
                }
            }
        }

        private string ReplaceDocPlaceholdersWithValues(string content, Dictionary<string, object> properties)
        {
            foreach (var item in properties)
            {
                var replaceContent = item.Value != null ? item.Value.ToString() : string.Empty;
                content = content.Replace("{" + item.Key + "}", replaceContent);
            }
            return content;
        }

        private async Task<List<OrderReportResult>> GetReportResult(OrderReportRequestModel request)
        {
            List<OrderReportResult> results = new List<OrderReportResult>();

            //var getAllOrderProducts = _orderProductRepo.GetAll();
            var getAllOrders = await _dBRepository.GetAll();
            var getAllProducts = await _productRepo.GetAll();
            var commanSetting = _commonSettingService.Get();
            var getAllHours = await _hoursRepo.GetAll();
            var workTypes = await _workTypesRepository.GetAll();
            var allInvoices = await _invoiceRepository.GetAll();
            var allInvoiceItems = await _invoiceItemRepository.GetAll();
            var allCustomers = await _customerRepository.GetAll();
            var productTaxes = await _productTaxRepository.GetAll();
            var orderOverviewItems = await _orderOverviewRepository.GetAll();
            var allUsers = await _usersRepository.GetAll();
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);
            bool getHourCostFromEmployee = systemConfig != null ? systemConfig.Get_Hour_Cost_From_Employee : false;

            if (request != null)
            {
                if (request.Project_Id != null && request.Project_Id != 0)
                {
                    if (request.Include_Sub_Project == false)
                    {
                        //if ((bool)commanSetting.HasProjectModule)
                        //{
                        //    getAllOrders = getAllOrders.Where(x => x.Project_Id == request.Project_Id).ToList();
                        //}
                        //else
                        //{
                        //    getAllOrders = getAllOrders.Where(x => x.Id == request.Project_Id).ToList();
                        //}
                        getAllOrders = getAllOrders.Where(x => x.Id == request.Project_Id).ToList();

                    }
                    else if (request.Include_Sub_Project)
                    {
                        List<int> _ids = new List<int>();
                        _ids.Add((int)request.Project_Id);
                        var _subProjects = getAllOrders.Where(x => x.Main_Order_Id == request.Project_Id);
                        foreach (var item in _subProjects)
                        {
                            _ids.Add(item.Id);
                        }
                        getAllOrders = getAllOrders.Where(x => _ids.Contains(x.Id)).ToList();
                    }
                }
                if (request.Customers != null && request.Customers.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => request.Customers.Contains(x.CustomerId)).ToList();
                }
                if (request.Status != null && request.Status.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Status != null && request.Status.Contains((int)x.Status)).ToList();
                }
                if (request.StartDate != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On >= request.StartDate).ToList();
                }
                if (request.EndDate != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On <= request.EndDate).ToList();
                }
                if (request.Category_Id != null && request.Category_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Category_Id == request.Category_Id).ToList();
                }
                if (request.Type_Id != null && request.Type_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Type_Id == request.Type_Id).ToList();
                }
                if (request.CreatedBy != null && request.CreatedBy != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_By == request.CreatedBy).ToList();
                }
            }

            if (getAllOrders != null)
            {
                foreach (var order in getAllOrders)
                {
                    decimal materialCost = 0;

                    OrderReportResult reportItem = new OrderReportResult();
                    reportItem.Id = order.Id;

                    reportItem.CreatedBy = order.Created_By;
                    var createdByObj = allUsers.FirstOrDefault(x => x.Id == reportItem.CreatedBy);
                    if (createdByObj != null)
                    {
                        reportItem.CreatedByName = createdByObj.Name;
                        reportItem.CreatedByInitial = createdByObj.Initial;
                    }

                    reportItem.Name = order.Name;
                    reportItem.Number = order.Number.ToString();
                    reportItem.StartDate = order.StartDate != null ? order.StartDate.Value : (DateTime?)null;
                    reportItem.EndDate = order.EndDate != null ? order.EndDate.Value : (DateTime?)null;

                    reportItem.Status = order.Status ?? 0;
                    reportItem.Responsible_Id = order.Responsible_Id;
                    reportItem.SharePoint_Id = order.SharePoint_Id;
                    reportItem.ProjectLead_Id = order.ProjectLead_Id;
                    reportItem.Participant = order.Participant;


                    decimal discount = 0;
                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == order.CustomerId);
                    if (customerObj != null)
                    {
                        reportItem.Customer_Name = customerObj.Name;
                        if (customerObj.Hours_Discount_Rate != null)
                        {
                            discount = (decimal)customerObj.Hours_Discount_Rate;
                        }
                    }

                    reportItem.Products = new List<ProductView>();


                    //get from orderoverview
                    {
                        var getOrderProducts = orderOverviewItems.Where(x => x.Order_Id == order.Id
                        && x.Entry_Type != Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                        && x.Entry_Type != Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE).ToList();
                        if (getOrderProducts != null)
                        {
                            foreach (var orderProduct in getOrderProducts)
                            {
                                ProductView productView = new ProductView();

                                productView.Id = orderProduct.Product_Id ?? 0;
                                productView.Number = orderProduct.Number;
                                productView.Name = orderProduct.Description;
                                var qty = orderProduct.Qty ?? 0;
                                productView.Qty = (float)qty;
                                productView.Used = orderProduct.Created_On;
                                var prodPrice = orderProduct.Base_Price ?? 0;
                                productView.Price = (decimal)prodPrice;
                                var prodCost = orderProduct.Net_Price ?? 0;
                                productView.Cost = (decimal)prodCost;
                                if (orderProduct.Parent_Row == null)
                                {
                                    materialCost = materialCost + productView.Cost * (decimal)productView.Qty;
                                }

                                reportItem.Products.Add(productView);

                                decimal uninvoicedCost = 0;
                                if (orderProduct.Invoice_Id == null && orderProduct.Invoice_Item_Id == null)
                                {
                                    uninvoicedCost = orderProduct.Cost ?? 0;
                                }
                                reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                            }
                        }
                    }
                    reportItem.MaterialCost = materialCost;
                    // Get Total Hours Involved On An Order
                    reportItem.TotalHours = 0;

                    List<int> overviewHoursIds = new List<int>();
                    var getOverviewOrderHours = orderOverviewItems.Where(x => x.Order_Id == order.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR).ToList();
                    if (getOverviewOrderHours != null)
                    {
                        foreach (var hour in getOverviewOrderHours)
                        {
                            overviewHoursIds.Add(hour.Entry_Id);

                            var getHours = (decimal)hour.Qty;
                            reportItem.TotalHours += getHours;

                            reportItem.HoursCost += hour.Cost ?? 0;
                            decimal uninvoicedCost = 0;
                            if (hour.Invoice_Id == null && hour.Invoice_Item_Id == null)
                            {
                                uninvoicedCost = hour.Cost ?? 0;
                            }
                            reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                        }
                    }

                    var getOrderHours = getAllHours.Where(x => x.Order_Id == order.Id && !overviewHoursIds.Contains(x.Id)).ToList();
                    if (getOrderHours != null)
                    {
                        foreach (var hour in getOrderHours)
                        {
                            var getHours = (decimal)hour.Amount;
                            reportItem.TotalHours += getHours;

                            decimal workTypeCost = 0;
                            if (order.IsHourlyBased == true)
                            {
                                workTypeCost = order.HourCostPrice != null ? (decimal)order.HourCostPrice : 0;
                            }
                            else
                            {
                                if (getHourCostFromEmployee)
                                {
                                    var hourUserObj = allUsers.FirstOrDefault(x => x.Id == hour.User_Id);
                                    workTypeCost = hourUserObj != null && hourUserObj.Cost_Per_Hour != null ? (decimal)hourUserObj.Cost_Per_Hour : 0;
                                } else
                                {
                                    if (hour.Work_Id != null)
                                    {
                                        var workTypeObj = workTypes.FirstOrDefault(x => x.Id == hour.Work_Id);
                                        if (workTypeObj != null && workTypeObj.Price != null)
                                        {
                                            workTypeCost = (decimal)workTypeObj.Price;
                                        }
                                    }
                                }
                            }

                            reportItem.HoursCost += getHours * workTypeCost;
                            decimal uninvoicedCost = 0;
                            decimal uninvoicedQty = 0;
                            var invoiceItemObj = allInvoiceItems.FirstOrDefault(x => x.Hour_Ref_Id == hour.Id);
                            if (invoiceItemObj == null)
                            {
                                uninvoicedQty = getHours;
                                uninvoicedCost = getHours * workTypeCost;
                            }
                            //if (invoiceItemObj != null)
                            //{
                            //    decimal invoicedQty = invoiceItemObj.Qty ?? 0;
                            //    uninvoicedQty = getHours - invoicedQty;
                            //    uninvoicedCost = uninvoicedQty * workTypeCost;
                            //}
                            //else
                            //{
                            //    uninvoicedQty = getHours;
                            //    uninvoicedCost = getHours * workTypeCost;
                            //}
                            reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                        }
                    }



                    reportItem.Total_Cost = materialCost + reportItem.HoursCost;

                    //total invoiced
                    var invoices = allInvoices.Where(x => x.Order_Id == order.Id && x.Status == Constants.INVOICE_STATUS_COMPLETED);
                    foreach (var invoice in invoices)
                    {
                        var invoiceItems = allInvoiceItems.Where(x => x.Invoice_Id == invoice.Id);
                        reportItem.Invoiced_Excl_Vat = reportItem.Invoiced_Excl_Vat + (invoice.Total_Sum.GetValueOrDefault());
                        reportItem.Invoiced_Incl_Vat = reportItem.Invoiced_Incl_Vat + (invoice.Grand_Total.GetValueOrDefault());
                    }
                    reportItem.Total_Db = reportItem.Invoiced_Excl_Vat - reportItem.Total_Cost;
                    results.Add(reportItem);
                }
            }
            return results;
        }

        private string GenerateExcel(List<OrderReportResult> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_Ordreoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "Nummer";
                worksheet.Cells[$"B{row}"].Value = "Navn";
                worksheet.Cells[$"C{row}"].Value = "Startdato";
                worksheet.Cells[$"D{row}"].Value = "Sluttdato";
                worksheet.Cells[$"E{row}"].Value = "Status";
                worksheet.Cells[$"F{row}"].Value = "Timer logget";
                worksheet.Cells[$"G{row}"].Value = "Timekostnad";
                worksheet.Cells[$"H{row}"].Value = "Materialkostnad";
                worksheet.Cells[$"I{row}"].Value = "Faktura eks. MVA";
                worksheet.Cells[$"J{row}"].Value = "Faktura ink. MVA";
                worksheet.Cells[$"K{row}"].Value = "Total ufakturert kostnad";
                worksheet.Cells[$"L{row}"].Value = "Total kostnad";
                worksheet.Cells[$"M{row}"].Value = "Total DB";
                worksheet.Cells[$"N{row}"].Value = "Laget av";

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Number;
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    worksheet.Cells[$"B{row}"].Value = item.Customer_Name;
                    worksheet.Cells[$"B{row}"].AutoFitColumns();
                    worksheet.Cells[$"C{row}"].Value = item.StartDate != null ? Convert.ToDateTime(item.StartDate).ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"C{row}"].AutoFitColumns();
                    worksheet.Cells[$"D{row}"].Value = item.EndDate != null ? Convert.ToDateTime(item.EndDate).ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"D{row}"].AutoFitColumns();
                    worksheet.Cells[$"E{row}"].Value = CommonHelper.GetOrderStatus(item.Status ?? 0);
                    worksheet.Cells[$"E{row}"].AutoFitColumns();
                    {
                        var value = Math.Round(item.TotalHours, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"F{row}"].Value = value;
                            worksheet.Cells[$"F{row}"].AutoFitColumns();
                            worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }
                    {
                        var value = Math.Round(item.HoursCost, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"G{row}"].Value = value;
                            worksheet.Cells[$"G{row}"].AutoFitColumns();
                            worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                    {
                        var value = Math.Round(item.MaterialCost, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"H{row}"].Value = value;
                            worksheet.Cells[$"H{row}"].AutoFitColumns();
                            worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                    {
                        var value = Math.Round(item.Invoiced_Excl_Vat, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"I{row}"].Value = value;
                            worksheet.Cells[$"I{row}"].AutoFitColumns();
                            worksheet.Cells[$"I{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }
                    {
                        var value = Math.Round(item.Invoiced_Incl_Vat, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"J{row}"].Value = value;
                            worksheet.Cells[$"J{row}"].AutoFitColumns();
                            worksheet.Cells[$"J{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                    {
                        var value = Math.Round(item.Total_Uninvoiced_Cost, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"K{row}"].Value = value;
                            worksheet.Cells[$"K{row}"].AutoFitColumns();
                            worksheet.Cells[$"K{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                    {
                        var value = Math.Round(item.Total_Cost, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"L{row}"].Value = value;
                            worksheet.Cells[$"L{row}"].AutoFitColumns();
                            worksheet.Cells[$"L{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }
                    {
                        var value = Math.Round(item.Total_Db, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"M{row}"].Value = value;
                            worksheet.Cells[$"M{row}"].AutoFitColumns();
                            worksheet.Cells[$"M{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }
                    worksheet.Cells[$"N{row}"].Value = item.CreatedByInitial;
                    worksheet.Cells[$"N{row}"].AutoFitColumns();

                    var orderCell = worksheet.Cells[$"A{row}:M{row}"];
                    Color colFromHex = ColorTranslator.FromHtml("#ffbac0");
                    orderCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    orderCell.Style.Fill.BackgroundColor.SetColor(colFromHex);

                    /*row++;
                    var productCell = worksheet.Cells[$"A{row}:B{row}"];
                    productCell.Merge = true;
                    worksheet.Cells[$"A{row}"].Value = "Product";
                    var qtyCell = worksheet.Cells[$"C{row}:D{row}"];
                    qtyCell.Merge = true;
                    worksheet.Cells[$"C{row}"].Value = "Qty";
                    var dateCell = worksheet.Cells[$"E{row}:F{row}"];
                    dateCell.Merge = true;
                    worksheet.Cells[$"E{row}"].Value = "Date Used";
                    foreach (var product in item.Products)
                    {
                        row++;
                        var productValue = worksheet.Cells[$"A{row}:B{row}"];
                        productValue.Merge = true;
                        worksheet.Cells[$"A{row}"].Value = product.Name;
                        worksheet.Cells[$"A{row}"].AutoFitColumns();
                        var qtyValue = worksheet.Cells[$"C{row}:D{row}"];
                        qtyValue.Merge = true;
                        worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(product.Qty, 2));
                        worksheet.Cells[$"C{row}"].AutoFitColumns();
                        var dateValue = worksheet.Cells[$"E{row}:F{row}"];
                        dateValue.Merge = true;
                        worksheet.Cells[$"E{row}"].Value = product.Used != null ? Convert.ToDateTime(product.Used).ToString("dd.MM.yyyy") : string.Empty;
                        worksheet.Cells[$"E{row}"].AutoFitColumns();
                    }*/
                }
                package.Save();
            }
            return filePath;
        }

        private string GeneratePdfReport(string content, bool isLandscape)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_Ordre_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(content);

            var settings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (isLandscape)
            {
                settings.Orientation = PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(settings);

            return filePath;
        }

        #endregion
    }
}