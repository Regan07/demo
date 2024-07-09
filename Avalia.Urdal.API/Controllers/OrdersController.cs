using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services;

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

        private readonly IDBRepository<Order> _dBRepository;
        private readonly IDBRepository<Product> _productRepo;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<OrderEearningAndDiscount> _orderEarningAndDiscountRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<ProductionOrder> _productionOrderRepository;
        private readonly IDBRepository<ProductionProduct> _productionProductRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<TextTemplate> _textTemplateRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Project> _projectsRepository;

        private readonly ICurrencyServices _currencyServices;

        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IOutlookServices _outlookServices;
        private readonly IOrderServices _orderServices;
        private readonly INotificationHangfireServices _notificationHangfireServices;

        private readonly IMapper _mapper;
        private int userId = 0;

        public OrdersController(IDBRepository<Order> dBRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            IDBRepository<Product> productRepo,
            IDBRepository<Customer> customerRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<OrderChecklist> orderChecklistRepository,
            IDBRepository<OrderParticipantStatu> orderParticipantStatusRepository,
            IDBRepository<OrderEearningAndDiscount> orderEarningAndDiscountRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<ProductionOrder> productionOrderRepository,
            IDBRepository<ProductionProduct> productionProductRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<TextTemplate> textTemplateRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<Hour> hoursRepository,
            ICurrencyServices currencyServices,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices moduleFolderServices,
            ISyncForIntegrations syncForIntegrations,
            IOrderOverviewServices orderOverviewServices,
            ISmtpMailboxServices smtpMailboxServices,
            IOrderServices orderServices,
            IOutlookServices outlookServices,
            INotificationHangfireServices notificationHangfireServices,
            IMapper mapper
           )
        {
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _orderOverviewServices = orderOverviewServices;
            _checklistRepository = checklistRepository;
            _orderChecklistRepository = orderChecklistRepository;
            _dBRepository = dBRepository;
            _authServices = authServices;
            _productRepo = productRepo;
            _configuration = configuration;
            _customerRepository = customerRepository;
            _moduleFolderServices = moduleFolderServices;
            _syncForIntegrations = syncForIntegrations;
            _orderEarningAndDiscountRepository = orderEarningAndDiscountRepository;
            _documentManagementServices = documentManagementServices;
            _invoicesRepository = invoicesRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _currencyListRepository = currencyListRepository;
            _textTemplateRepository = textTemplateRepository;
            _projectsRepository = projectsRepository;
            _currencyServices = currencyServices;
            _productionOrderRepository = productionOrderRepository;
            _productionProductRepository = productionProductRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _hoursRepository = hoursRepository;
            userId = _authServices.GetUserId();
            _orderServices = orderServices;
            _outlookServices = outlookServices;
            _notificationHangfireServices = notificationHangfireServices;
            _mapper = mapper;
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
                    obj = await _moduleFolderServices.SyncOrderFolder(obj);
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
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                //sync to sharepoint
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    obj = await _moduleFolderServices.SyncOrderFolder(obj);
                    await _dBRepository.Update(obj);
                }

            }
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id);
            return await dBProcedureRepository.GetOrderDetailView(parameters);
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<OrderPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OrderPaginationRequest paginationRequest, bool fromPwa)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1; // for safety

            var parameters = constructOrderPaginationParams(paginationRequest);

            PaginationResponse<OrderPaginationModel> orderPaginationResult = new PaginationResponse<OrderPaginationModel>();

            orderPaginationResult.items = await dBProcedureRepository.PaginateOrders(parameters, fromPwa);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Count() > 0 ? (orderPaginationResult.items.FirstOrDefault().Total ?? 0 ): 0;

            var paginateItemsCount = orderPaginationResult.items != null && orderPaginationResult.items.Any() ? orderPaginationResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                orderPaginationResult.HasNextPage = true;

                // to remove the last item from list
                var list = orderPaginationResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                orderPaginationResult.items = list.AsEnumerable();
            }

            return orderPaginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OrderPaginationRequest paginationRequest, bool fromPwa)
        {
            var parameters = constructOrderPaginationParams(paginationRequest);

            return await dBProcedureRepository.GetPaginateOrdersCount(parameters, fromPwa);
        }

        private DynamicParameters constructOrderPaginationParams (OrderPaginationRequest paginationRequest)
        {

            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1; // for safety

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";
            string searchTerm = !string.IsNullOrEmpty(paginationRequest.search) ? paginationRequest.search : string.Empty;

            bool isExternalUser = _authServices.IsExternalEmployee();

            if (isExternalUser)//if the user is an external user, need to do restriction from seeing all orders
            {
                paginationRequest.OnlyMyOrders = true;
            }

            DynamicParameters parameters = new DynamicParameters();
            string responsible = string.Empty;
            if (paginationRequest.ResponsibleId != null && paginationRequest.ResponsibleId.Any())
            {
                responsible = string.Join(",", paginationRequest.ResponsibleId);
            }


            string type = string.Empty;
            if (paginationRequest.TypeId != null && paginationRequest.TypeId.Any())
            {
                type = JsonConvert.SerializeObject(paginationRequest.TypeId);
            }
            parameters.Add("@typeIds", type);

            string projectIds = string.Empty;
            if (paginationRequest.ProjectIds != null && paginationRequest.ProjectIds.Any())
            {
                projectIds = JsonConvert.SerializeObject(paginationRequest.ProjectIds);
            }
            parameters.Add("@projectIds", projectIds);

            string departmentIds = string.Empty;
            if (paginationRequest.Department_Ids != null && paginationRequest.Department_Ids.Any())
            {
                departmentIds = JsonConvert.SerializeObject(paginationRequest.Department_Ids);
            }
            parameters.Add("@departmentIds", departmentIds);

            parameters.Add("@customerid", paginationRequest.CustomerId);
            parameters.Add("@responsibleid", responsible);
            parameters.Add("@projectleadid", paginationRequest.ProjectLeadId);
            parameters.Add("@projectaddressid", paginationRequest.ProjectAddress_Id ?? 0);
            parameters.Add("@search", searchTerm);

            string status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Any())
            {
                status = JsonConvert.SerializeObject(paginationRequest.Status);
            }
            parameters.Add("@status", status);

            string standard = string.Empty;
            if (paginationRequest.Standard != null && paginationRequest.Standard.Any())
            {
               standard = JsonConvert.SerializeObject(paginationRequest.Standard);
            }
            parameters.Add("@standardIds", standard);

            parameters.Add("@fromdate", paginationRequest.DateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@tilldate", paginationRequest.DateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateTo) : "9999-01-01 00:00:00");

            
            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);

            string ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Any())
            {
                ids = JsonConvert.SerializeObject(paginationRequest.Ids);
            }
            parameters.Add("@ids", ids);

            parameters.Add("@user_id", userId);
            parameters.Add("@myOrderOnly", paginationRequest.OnlyMyOrders ? 1 : 0);
            parameters.Add("@unAssignedOrderOnly", paginationRequest.OnlyUnAssignedOrders ? 1 : 0);
            parameters.Add("@havingSupplierInvoicesOnly", paginationRequest.HavingSupplierInvoicesOnly ? 1 : 0);

            parameters.Add("@equipmentid", paginationRequest.EquipmentId ?? 0);

            return parameters;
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
        [Route("get_open_orders_by_customer/{customer_id}")]
        public async Task<IEnumerable<CustomerOpenOrderViewModel>> GetOpenOrdersByCustomer([FromServices] IDBProcedureRepository dBProcedureRepository,
                                                                                   int customer_id)
        {
            return await dBProcedureRepository.GetOpenOrdersForSpecificCustomer(customer_id);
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
            parameters.Add("@search", string.Empty);
            parameters.Add("@limit", int.MaxValue);
            return await dBProcedureRepository.GetMyOrdersWithGlobalState(parameters);
        }

        [HttpGet]
        [Route("get_user_active_orders_by_search/{user_id}")]
        public async Task<IEnumerable<OrderPaginationModel>> LiveSearchUserActiveOrders(
           [FromServices] IDBProcedureRepository dBProcedureRepository,
           int user_id,
           string search_term
           )
        {
            if (search_term == null) search_term = string.Empty;
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@user_id", user_id);
            parameters.Add("@search", search_term);
            parameters.Add("@limit", 50); // limit set to only top 50
            return await dBProcedureRepository.GetMyOrdersWithGlobalState(parameters);
        }

        [HttpGet]
        [Route("get_unassigned_orders")]
        public async Task<IEnumerable<OrderPaginationModel>> GetUnAssignedOrders(
            [FromServices] IDBProcedureRepository dBProcedureRepository
            )
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@status", Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED);//unassigned
            return await dBProcedureRepository.GetOrders(parameters);
        }

        [HttpGet]
        [Route("get_equipment_related_orders/{equipment_id}")]
        public async Task<IEnumerable<OrderPaginationModel>> GetEquipmentRelated(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<User> _userRepository,
            [FromServices] IDBRepository<OrderType> _orderTypeRepository,
            [FromServices] IDBRepository<OrderStatusList> _orderStatusRepository,
            int equipment_id)
        {
            List<OrderPaginationModel> result = new List<OrderPaginationModel>();
            var orderEquipments = await orderEquipmentRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            var orderIds = orderEquipments.Select(x => x.Order_Id);
            var orders = await _dBRepository.GetMultiple(x => orderIds.Contains(x.Id));
            var orderTypes = await _orderTypeRepository.GetAll();
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var customers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
            var orderStatusList = await _orderStatusRepository.GetAll();

            foreach (var item in orders)
            {
                OrderPaginationModel model = new OrderPaginationModel();
                model.Id = item.Id;
                model.Name = item.Name;
                model.Number = item.Number;
                model.Status = item.Status;
                if (model.Status != null && model.Status != 0)
                {
                    var orderStatus = orderStatusList.FirstOrDefault(x => x.Status == model.Status);
                    if (orderStatus != null) model.Status_Name = orderStatus.Name;
                }
                var currentOrderParticipants = new List<int>();
                if (!string.IsNullOrEmpty(item.Participant))
                {
                    currentOrderParticipants = JsonConvert.DeserializeObject<List<int>>(item.Participant);
                    if (currentOrderParticipants == null)
                    {
                        currentOrderParticipants = new List<int>();
                    }
                }

                if (item.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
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
            [FromServices] IDBRepository<OrderStatusList> _orderStatusRepository,
            int building_id)
        {
            List<OrderPaginationModel> result = new List<OrderPaginationModel>();
            var orderEquipments = await orderBuildingRepository.GetMultiple(x => x.Building_Id == building_id);
            var orderIds = orderEquipments.Select(x => x.Order_Id);
            var orders = await _dBRepository.GetMultiple(x => orderIds.Contains(x.Id));
            var orderTypes = await _orderTypeRepository.GetAll();
            var orderStatusList = await _orderStatusRepository.GetAll();
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var customers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();

            foreach (var item in orders)
            {
                OrderPaginationModel model = new OrderPaginationModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Number = item.Number,
                    Status = item.Status
                };
                if (model.Status != null && model.Status != 0)
                {
                    var orderStatus = orderStatusList.FirstOrDefault(x => x.Status == model.Status);
                    if (orderStatus != null) model.Status_Name = orderStatus.Name;
                }
                var currentOrderParticipants = new List<int>();
                if (!string.IsNullOrEmpty(item.Participant))
                {
                    currentOrderParticipants = JsonConvert.DeserializeObject<List<int>>(item.Participant);
                    if (currentOrderParticipants == null)
                    {
                        currentOrderParticipants = new List<int>();
                    }
                }

                if (item.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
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
        [Route("add_history")]
        public async Task<bool> AddOrderHistory(AddHistoryForOrder historyForOrder)
        {
            var orderObj = await _dBRepository.GetById(historyForOrder.OrderId);
            if (orderObj != null)
            {
                await _orderServices.AddHistory(orderObj, historyForOrder.Comments);
                return true;
            }
            return false;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Order> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        private Order validateOrderParticipantAndResponsible(Order order)
        {
            if (order.Participant == "[]" || string.IsNullOrEmpty(order.Participant))
            {
                order.Participant = null;
            }

            List<OrderStateModel> participants_status = new List<OrderStateModel>();
            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                if (orderStates != null && orderStates.Any())
                {
                    orderStates = orderStates.Where(x => x.userid != 0).ToList();
                    foreach (var orderState in orderStates)
                    {
                        participants_status.Add(new OrderStateModel()
                        {
                            userid = orderState.userid,
                            state = (orderState.state == 0 ? 2 : orderState.state)
                        });
                    }
                }
            }

            if (participants_status.Any())
            {
                order.Participant_Status = JsonConvert.SerializeObject(participants_status);
                order.Participant = JsonConvert.SerializeObject(participants_status.Select(x => x.userid));
            }
            else
            {
                order.Participant_Status = null;
                order.Participant = null;
            }

            if (!string.IsNullOrEmpty(order.Responsible_Status))
            {
                var orderState = JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status);
                if (orderState.userid != 0)
                {
                    if (orderState.state == 0) orderState.state = 2;
                    order.Responsible_Status = JsonConvert.SerializeObject(orderState);
                }
                else
                {
                    order.Responsible_Status = null;
                }
            }

            return order;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> Post(Order obj, int equipment_id, int building_id, string from_module,
                                                    bool isfromequipmentrental, bool isfrompartialcredit = false)
        {
            var newObj = await _orderServices.CreateOrder(obj, equipment_id, building_id, from_module, isfromequipmentrental, isfrompartialcredit);

            return newObj;
        }

        [HttpPost]
        [Route("create_orders_from_equipment")]
        public async Task<IEnumerable<int>> CreateOrders(
            [FromServices] IDBRepository<Equipment> equipmentsRepository,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigRepository,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepository,
            [FromServices] IDBRepository<OrderType> orderTypesRepository,
            [FromServices] IDBRepository<OrderStandard> orderStandardRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IDBRepository<Contact> contactRepository,
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepository,
            [FromServices] IDBRepository<OrderCategory> orderCategoryRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentsRepository,
            [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
            [FromServices] IDBRepository<Translation> translationRepository,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromBody] List<int> equipment_ids,
            bool include_equipment_products, 
            int orderType)
        {
            List<int> createdOrderIds = new List<int>();
            var createdOrders = new List<Order>();
            if (equipment_ids != null && equipment_ids.Count > 0)
            {
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                if (nokCurrency == null) nokCurrency = new CurrencyList();

                var allEquipments = await equipmentsRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
                var equipmentCustomerIds = allEquipments.Where(x => x.Customer_Id != null && x.Customer_Id > 0).Select(x => x.Customer_Id ?? 0);


                OrderType defaultType = null;

                if (orderType > 0)
                {
                    defaultType = await orderTypesRepository.GetById(orderType);
                }

                if (defaultType == null)
                {
                    defaultType = await orderTypesRepository.GetSingle(x => x.IsDefault == true);
                }
                var defaultCategory = await orderCategoryRepository.GetSingle(x => x.IsDefault == true);
                var defaultOrderStandard = await orderStandardRepository.GetSingle(x => x.IsDefault == true);
                var allCustomers = await customerRepository.GetMultiple(x => equipmentCustomerIds.Contains(x.Id));

                var systemConfig = await systemConfigRepository.GetSingle(x => x.Id != 0);
                var equipmentAsMachineEnabled = false;
                if (systemConfig != null)
                {
                    equipmentAsMachineEnabled = systemConfig.Equipment_As_Machine ?? false;
                }
                var allFabricates = new List<EquipmentFabricate>().AsEnumerable();
                var allModels = new List<EquipmentModel>().AsEnumerable();
                var transltionObjsForDescription = new List<Translation>().AsEnumerable();

                if (equipmentAsMachineEnabled)
                {
                    allFabricates = await equipmentFabricateRepository.GetAll();
                    allModels = await equipmentModelRepository.GetAll();
                    transltionObjsForDescription = await translationRepository.GetMultiple(x => (x.SectionKey == "equipment" && x.Key == "serialNumber")
                                                                                                            || (x.SectionKey == "equipment" && x.Key == "hourmeter")
                                                                                                            || (x.SectionKey == "equipment" && x.Key == "producer")
                                                                                                            || (x.SectionKey == "products" && x.Key == "model")
                                                                                                            || (x.SectionKey == "equipment" && x.Key == "pnr"));
                }

                foreach (var equipment in allEquipments)
                {
                    Order obj = new Order();

                    obj.Name = String.Empty;

                    obj.StartDate = DateTime.Now;
                    obj.EndDate = obj.StartDate;
                    obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    obj.ProjectLead_Id = _authServices.GetUserId();

                    Customer customerObj = null;

                    if (equipment.Customer_Id != null)
                    {
                        obj.CustomerId = equipment.Customer_Id ?? 0;
                        if (obj.CustomerId > 0)
                        {
                            customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.CustomerId);
                            if (customerObj != null)
                            {
                                // Address
                                var customerAddresses = await customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                if (customerAddresses != null && customerAddresses.Any())
                                {
                                    var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault == true);
                                    if (defaultAddress == null)
                                    {
                                        defaultAddress = customerAddresses.FirstOrDefault();
                                    }
                                    if (defaultAddress != null)
                                    {
                                        var addressProps = new List<string>() { defaultAddress.Address1, defaultAddress.Address2, defaultAddress.City, defaultAddress.PostCode };
                                        addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                                        // obj.Address = String.Join(", ", addressProps.ToArray());

                                        obj.DeliveryAddress = defaultAddress.Id;
                                        obj.ProjectAddressId = defaultAddress.Id;
                                    }
                                }
                                // we don't have the address field any more
                                //else
                                //{

                                //    var addressProps = new List<string>() { customerObj.Address, customerObj.City, customerObj.PostCode };
                                //    addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                                //    obj.Address = String.Join(", ", addressProps.ToArray());
                                //}


                                obj.CustomerPhone = customerObj.Phone;
                                obj.CustomerEmail = customerObj.Email;
                                if (customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                                {
                                    obj.InvoiceCurrencyId = customerObj.CurrencyId;
                                }
                                else
                                {
                                    obj.InvoiceCurrencyId = nokCurrency.Id;
                                }

                                // payment term
                                if (customerObj.Company_Id > 0)
                                {
                                    var invoiceCustomerObj = allCustomers.FirstOrDefault(x => x.Id == customerObj.Company_Id);
                                    if (invoiceCustomerObj != null)
                                    {
                                        obj.Payment_Term = invoiceCustomerObj.PaymentTerm;
                                    }
                                    else
                                    {
                                        obj.Payment_Term = customerObj.PaymentTerm;
                                    }
                                }

                                // payment method
                                obj.PaymentMethod = customerObj.PaymentMethod;

                                // invoice rental period
                                obj.RentalInvoicePeriod = customerObj.RentalInvoicePeriod;
                                
                                // Set default contact
                                var defaultContact = await contactRepository.GetSingle(x => x.Customer_Id == customerObj.Id && x.Id != 0);
                                if (defaultContact != null)
                                {
                                    obj.Contact_Id = defaultContact.Id;
                                }
                            }
                        }
                        else
                        {
                            obj.InvoiceCurrencyId = nokCurrency.Id;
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

                    if (defaultOrderStandard != null)
                    {
                        obj.Standard_Id = defaultOrderStandard.Id;
                    }

                    obj = validateOrderParticipantAndResponsible(obj);

                    obj.Updated_By = userId;
                    obj.Updated_On = DateTime.Now;
                    obj.Created_By = userId;
                    obj.Created_On = DateTime.Now;
                    obj.Number = await getNumber();
                    //sync to sharepoint
                    obj = await _moduleFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

                    //var userObj = _usersRepository.GetById(userId);
                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }
                    }

                    if (obj.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                        }
                    }


                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                    {
                        obj.UserWhoChangedToControlled = userId;
                    }

                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                    {
                        obj.CompletedBy = userId;
                        obj.CompletedOn = DateTime.Now;
                    }

                    obj = await _syncForIntegrations.On_OrderCreate(obj);

                    if (equipmentAsMachineEnabled)
                    {
                        obj.Description = await GetOrderEquipmentDescriptionContent(0, equipment.Id);
                    }


                    var newObj = await _dBRepository.Add(obj);

                    if (newObj.Project_Id > 0)
                    {
                        var projectObj = await _projectsRepository.GetById(newObj.Project_Id ?? 0);
                        if (projectObj != null)
                        {
                            newObj.HasFixedPrice = projectObj.HasFixedPrice;
                            newObj.IsHourlyBased = projectObj.IsHourlyBased;
                            newObj = await _dBRepository.Update(newObj);
                        }
                        // clone the earnings and discounts from project
                        await _orderServices.CloneEarningAndDiscountsFromProject(newObj.Id, newObj.Project_Id ?? 0);
                        await _orderServices.CloneFixedPricingFromProjectIntoOrder(newObj.Id, newObj.Project_Id ?? 0);
                    }
                    else if (newObj.CustomerId > 0)
                    {
                        if (customerObj != null)
                        {
                            newObj.HasFixedPrice = customerObj.HasFixedPrice;
                            newObj.IsHourlyBased = customerObj.IsHourlyBased;
                            newObj = await _dBRepository.Update(newObj);
                        }
                        await _orderServices.CloneEarningAndDiscountsFromCustomer(newObj.Id, newObj.CustomerId);
                        await _orderServices.CloneFixedPricingFromCustomerIntoOrder(newObj.Id, newObj.CustomerId);
                    }

                    //do auto add products
                    await _orderOverviewServices.AutoAddProductsToOrderOnCreation(newObj, null);

                    //add history
                    await _orderServices.AddHistory(newObj, "Created from equipment");

                    await _orderServices.SendOrderNotificationFromSmsSetting(newObj);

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

                    if (include_equipment_products && !equipment.AvailableForRental)//add this if only it is not available for rental
                    {
                        var allProducts = await _productRepo.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                        //include the equipment products to orderoverview
                        await orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId);
                    }

                    var dbName = _authServices.GetDbName();
                    await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);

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
                await Task.Run(() => _orderServices.CreateDefaultChecklistsForOrders(createdOrders));
            }

            return createdOrderIds;
        }

        [HttpPost]
        [Route("set_order_as_fixed_price/{id}")]
        public async Task<ActionResult<bool>> SetOrderAsFixedPrice(int id, bool is_fixed_price)
        {
            var orderObj = await _dBRepository.GetById(id);
            if(orderObj != null)
            {
                orderObj.IsFixedPriceOrder = is_fixed_price;
                await _dBRepository.Update(orderObj);

                if (is_fixed_price == true)
                {
                    // mark all the products to be included in the package!
                    var allOrderOverview = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == id && !(x.IsFixedPriceRow == true) && (x.Invoice_Id == null || x.Invoice_Id == 0));
                    allOrderOverview = allOrderOverview.Where(x => (x.PackageId == null || x.PackageId == 0) && (x.MainPackageId == null || x.MainPackageId == 0));
                    if (allOrderOverview.Any())
                    {
                        foreach (var item in allOrderOverview)
                        {
                            item.AddToFixedPriceRow = true;
                            await _orderOverviewRepository.Update(item);
                        }
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("is_fixedprice_order/{id}")]
        public async Task<ActionResult<bool>> IsFixedPriceOrder(int id)
        {
            var orderObj = await _dBRepository.GetById(id);
            if (orderObj != null)
            {
                return orderObj.IsFixedPriceOrder == true;
            }
            else
            {
                return false;
            }
        }

        [HttpGet]
        [Route("get_related_equipment_description/{id}")]
        public async Task<ActionResult<string>> EquipmentDescription([FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
             [FromServices] IDBRepository<Equipment> equipmentRepository,
            int id)
        {
            var orderEquipmentObj = await orderEquipmentRepository.GetSingle(x => x.Order_Id == id);
            var description = string.Empty;
            if (orderEquipmentObj != null)
            {
                var equipmentObj = await equipmentRepository.GetSingle(x => x.Id == orderEquipmentObj.Equipment_Id);
                if (equipmentObj != null)
                {
                    description = equipmentObj.Description;
                }
            }
            return description;
        }

        [HttpGet]
        [Route("get_overview_products_description/{id}")]
        public async Task<ActionResult<string>> OverviewProductsDescription([FromServices] IDBRepository<OrderOverview> orderOverviewRepository,
                                                                            [FromServices] IDBRepository<Product> productRepository,
                                                                            int id)
        {
            var offerProducts = await orderOverviewRepository.GetMultiple(x => x.Order_Id == id);
            var description = String.Empty;
            if (offerProducts.Any())
            {
                var productIds = offerProducts.Select(x => x.Product_Id).ToArray();
                var products = await productRepository.GetMultiple(x => productIds.Contains(x.Id));
                if (products.Any())
                {
                    foreach (var product in products)
                    {
                        description += product.StandardOfferText;
                    }
                }
            }
            return description;
        }


        [HttpGet]
        [Route("get_order_equipment_description")]
        public async Task<string> GetOrderEquipmentDescriptionContent(int order_id, int equipmentId)
        {
            var description = string.Empty;
            var templateContent = await _textTemplateRepository.GetSingle(x => x.Action == "equipment_order_description");
            if (templateContent != null)
            {
                description = templateContent.Content;
            }

            if (equipmentId == 0 && order_id > 0)
            {
                var firstOrderEquipment = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == order_id);
                if (firstOrderEquipment != null)
                {
                    equipmentId = firstOrderEquipment.Equipment_Id;
                }
            }

            var moduleFields = _moduleFolderServices.GetModuleFieldsByModule((int)ModuleIdConstants.EQUIPMENT);
            if (moduleFields != null && moduleFields.Any())
            {
                var moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues((int)ModuleIdConstants.EQUIPMENT, equipmentId, new Dictionary<string, string>());

                foreach (var moduleField in moduleFields)
                {
                    string placeholder = "{" + moduleField.Name + "}";
                    if (description.Contains(placeholder))
                    {
                        var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                        var valueToSet = keyValuePair.Value != null ? keyValuePair.Value.ToString() : "";
                        valueToSet = valueToSet.Replace(System.Environment.NewLine, "<br/>");
                        description = description.Replace(placeholder, valueToSet);
                    }
                }
            }

            return description;
        }

        [HttpGet]
        [Route("can_create_new_production_order/{order_id}")]
        public async Task<ActionResult<bool>> IsNewPackageAddedToOrder(int order_id)
        {
            var allOverviewList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            var involvedProducts = allOverviewList.Select(x => x.Product_Id).ToList();
            var productIdsList = await _productRepo.GetMultiple(x => involvedProducts.Contains(x.Id));
            var orderOverviewList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id
                && (x.ProductionOrderId == null || x.ProductionOrderId == 0) && (x.ProductionProductId == null || x.ProductionProductId == 0));

            foreach (var item in orderOverviewList)
            {
                var isProductionPack = isProductionPackage(item.Product_Id, productIdsList.ToList());
                if (isProductionPack)
                {
                    return true;
                }
            }

            return false;
        }

        private bool isProductionPackage(int? productId, List<Product> products)
        {
            if (productId == null) return false;
            var resultedProduct = products.FirstOrDefault(x => x.Id == productId && x.IsPackage);
            if (resultedProduct != null)
            {
                return resultedProduct.Workflow_Id != null && resultedProduct.Workflow_Id != 0;
            }
            else
            {
                return false;
            }
        }

        [HttpGet]
        [Route("create_production_order_from_sales/{order_id}")]
        public async Task<ActionResult<ProductionOrder>> CreateProductionOrderFromSales(int order_id,
            [FromServices] IProductionOrderServices productionOrderServices)
        {
            var orderObj = await _dBRepository.GetById(order_id);
            if (orderObj == null)
            {
                return NotFound();
            }

            var allOverviewList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            var involvedProducts = allOverviewList.Select(x => x.Product_Id).ToList();
            var productIdsList = await _productRepo.GetMultiple(x => involvedProducts.Contains(x.Id));

            var orderOverviewList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id && x.Product_Id != null
                && (x.ProductionOrderId == null || x.ProductionOrderId == 0) && (x.ProductionProductId == null || x.ProductionProductId == 0));

            var productionPackExists = false;
            foreach (var item in orderOverviewList)
            {
                var isProductionPack = isProductionPackage(item.Product_Id, productIdsList.ToList());
                if (isProductionPack)
                {
                    productionPackExists = true;
                    break;
                }
            }

            if (productionPackExists && orderOverviewList.Count() > 0)
            {
                ProductionOrder productionOrder = new ProductionOrder();
                productionOrder.Number = $"P{orderObj.Number}";// await productionOrderServices.GetOrderNumber();
                productionOrder.Status = BLL.Models.Constants.ORDER_STATE_DRAFT;
                productionOrder.Order_Date = orderObj.StartDate;
                productionOrder.Start_Date = orderObj.StartDate;
                productionOrder.End_Date = orderObj.EndDate;
                productionOrder.Priority = BLL.Models.Constants.ORDER_PRIORITY_MEDIUM;
                productionOrder.SaleOrderId = orderObj.Id;
                productionOrder.IsCreatedFromSaleOrder = true;
                //sync to sharepoint
                productionOrder = await _moduleFolderServices.SyncProductionOrder(productionOrder);
                var newObj = await _productionOrderRepository.Add(productionOrder);
                // create productionproducts from sales order materials                       
                foreach (var material in orderOverviewList)
                {
                    var isProductionPack = isProductionPackage(material.Product_Id, productIdsList.ToList());
                    if(isProductionPack)
                    {
                        ProductionProduct product = new ProductionProduct();
                        product.Product_Id = material.Product_Id ?? 0;
                        product.Order_Id = newObj.Id;
                        product.Quantity = material.Qty;
                        product.Remaining_Qty = 0;
                        var addedProductionItem = await _productionProductRepository.Add(product);

                        // adding production refs on OrderOverview!
                        material.ProductionOrderId = newObj.Id;
                        material.ProductionProductId = addedProductionItem.Id;
                        await _orderOverviewRepository.Update(material);
                    }
                }
                return newObj;
            }
            else
            {
                return new ProductionOrder() { Id = 0 };
            }
        }


        [HttpPost]
        [Route("create_orders_from_facility")]
        public async Task<ActionResult<IEnumerable<int>>> CreateOrdersFromFacility(
           [FromServices] IDBRepository<Building> buildingRepository,
           [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepository,
           [FromServices] IDBRepository<OrderType> orderTypesRepository,
           [FromServices] IDBRepository<OrderCategory> orderCategoryRepository,
           [FromServices] IDBRepository<Equipment> equipmentsRepository,
           [FromServices] IDBRepository<OrderEquipment> orderEquipmentsRepository,
           [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
           [FromServices] IDBRepository<OrderHourPricing> orderHourPricingRepository,
           [FromServices] IDBRepository<BuildingHourPricing> buildingHourPricingRepository,
           [FromServices] IOrderOverviewServices orderOverviewServices,
           [FromBody] List<int> building_ids, bool include_equipment_products
           )
        {
            List<int> createdOrderIds = new List<int>();
            var createdOrders = new List<Order>();
            if (building_ids != null && building_ids.Any())
            {
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                if (nokCurrency == null) nokCurrency = new CurrencyList();

                var allBuildings = await buildingRepository.GetMultiple(x => building_ids.Contains(x.Id));
                var allBuildingHourPricings = await buildingHourPricingRepository.GetMultiple(x => building_ids.Contains(x.BuildingId));
                var defaultType = await orderTypesRepository.GetSingle(x => x.IsDefault == true);
                var defaultCategory = await orderCategoryRepository.GetSingle(x => x.IsDefault == true);
                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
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

                    obj = validateOrderParticipantAndResponsible(obj);

                    obj.Updated_By = userId;
                    obj.Updated_On = DateTime.Now;
                    obj.Created_By = userId;
                    obj.Created_On = DateTime.Now;
                    // 17431 - facilty address comments to order internal comments 
                    obj.Internal_Comments = item.Comment;
                    obj.Number = await getNumber();
                    //sync to sharepoint
                    obj = await _moduleFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

                    //var userObj = _usersRepository.GetById(userId);
                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }
                    }

                    if (obj.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                        }
                    }


                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                    {
                        obj.UserWhoChangedToControlled = userId;
                    }

                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                    {
                        obj.CompletedBy = userId;
                        obj.CompletedOn = DateTime.Now;
                    }

                    if (obj.CustomerId > 0)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.CustomerId);
                        if (customerObj != null && customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                        {
                            obj.InvoiceCurrencyId = customerObj.CurrencyId;
                        }
                        else
                        {
                            obj.InvoiceCurrencyId = nokCurrency.Id;
                        }
                    }
                    else
                    {
                        obj.InvoiceCurrencyId = nokCurrency.Id;
                    }

                    obj = await _syncForIntegrations.On_OrderCreate(obj);

                    obj.HasFixedPrice = item.HasFixedPrice;
                    obj.IsHourlyBased = item.IsHourlyBased;

                    var newObj = await _dBRepository.Add(obj);

                    // clone pricing options
                    var buildingHourPricings = allBuildingHourPricings.Where(x => x.BuildingId == item.Id);
                    if (buildingHourPricings != null && buildingHourPricings.Any())
                    {
                        var orderHourPricings = new List<OrderHourPricing>();
                        foreach (var buildingHourPricing in buildingHourPricings)
                        {
                            var offerHourPricing = new OrderHourPricing()
                            {
                                OrderId = newObj.Id,
                                Type = buildingHourPricing.Type,
                                ProductId = buildingHourPricing.ProductId,
                                WorkTypeId = buildingHourPricing.WorkTypeId,
                                SalePrice = buildingHourPricing.SalePrice
                            };
                            orderHourPricings.Add(offerHourPricing);
                        }

                        await orderHourPricingRepository.AddMultiple(orderHourPricings);
                    }


                    if (newObj.Project_Id > 0)
                    {
                        var projectObj = await _projectsRepository.GetById(newObj.Project_Id ?? 0);
                        if (projectObj != null)
                        {
                            newObj.HasFixedPrice = projectObj.HasFixedPrice;
                            newObj.IsHourlyBased = projectObj.IsHourlyBased;
                            newObj = await _dBRepository.Update(newObj);
                        }
                        // clone the earnings and discounts from project
                        await _orderServices.CloneEarningAndDiscountsFromProject(newObj.Id, newObj.Project_Id ?? 0);
                        await _orderServices.CloneFixedPricingFromProjectIntoOrder(newObj.Id, newObj.Project_Id ?? 0);
                    }
                    else if (newObj.CustomerId > 0)
                    {
                        var customerObj = await _customerRepository.GetById(newObj.CustomerId);
                        if (customerObj != null)
                        {
                            newObj.HasFixedPrice = customerObj.HasFixedPrice;
                            newObj.IsHourlyBased = customerObj.IsHourlyBased;
                            newObj = await _dBRepository.Update(newObj);
                        }
                        await _orderServices.CloneEarningAndDiscountsFromCustomer(newObj.Id, newObj.CustomerId);
                        await _orderServices.CloneFixedPricingFromCustomerIntoOrder(newObj.Id, newObj.CustomerId);
                    }

                    //do auto add products
                    await _orderOverviewServices.AutoAddProductsToOrderOnCreation(newObj, item);

                    //add history
                    await _orderServices.AddHistory(newObj, "Created from facility");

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
                            var allProducts = await _productRepo.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                            //include the equipment products to orderoverview
                            await orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId);
                        }
                    }

                    var dbName = _authServices.GetDbName();
                    await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);
                }
            }
            if (createdOrderIds != null && createdOrderIds.Any())
            {
                return createdOrderIds;
            }
            if (createdOrders != null && createdOrders.Any())
            {
                // create default checklists
                await Task.Run(() => _orderServices.CreateDefaultChecklistsForOrders(createdOrders));
            }
            return createdOrderIds;
        }

        [HttpPost]
        [Route("copy_order")]
        public async Task<ActionResult<ResultBase>> CopyOrder(
            [FromBody] CopyOrderModel model)
        {
            try
            {
                if (model.order_ids != null && model.order_ids.Any())
                {
                    await _orderServices.CopyOrder(model);
                 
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

        //[HttpPost]
        //[Route("create_partial_credit_order_from_invoice/{invoice_id}")]
        //public async Task<ActionResult<Order>> CreatePartialCreditOrder([FromServices] IDBRepository<InvoiceItem> invoiceItemRepository, int invoice_id)
        //{
        //    var invoiceItems = await invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoice_id);
        //    if (invoiceItems != null && invoiceItems.Count() > 0)
        //    {
        //        var invoiceObj = await _invoicesRepository.GetById(invoice_id);
        //        if (invoiceObj != null)
        //        {
        //            var orderObj = await _dBRepository.GetById(invoiceObj.Order_Id);

        //            if (orderObj != null)
        //            {
        //                var item = CommonHelper.Clone(orderObj);
        //                item.SharePoint_Id = null;
        //                item.SharePoint_Link = null;
        //                item.CoBuilder_Folder_SharePoint_Id = string.Empty;
        //                item.CoBuilder_Folder_SharePoint_Link = string.Empty;
        //                item.UniMicro_Id = 0;
        //                item.Cordel_Id = null;
        //                item.PowerOfficeId = null;
        //                item.PcKasse_Id = null;
        //                item.Ordrestyring_Id = null;
        //                item.Tripletex_Id = null;
        //                item.Tripletex_Url = null;
        //                item.VismaBusiness_Id = null;
        //                item.BankGuaranteeReminderJobId = null;
        //                item.Number = null;
        //                item.ParentOfferId = null;
        //                item.ChildOfferId = null;
        //                item.Id = 0;
        //                item.AzureSharePath = null;

        //                //
        //                item.Parent_Invoice_Id = invoice_id;

        //                var newOrder = await _orderServices.CreateOrder(item, 0, 0, null, false, true);

        //                if (newOrder != null)
        //                {
        //                    await _orderOverviewServices.CreateOrderOverviewsFromInvoiceItems(newOrder, invoiceItems);

        //                    return newOrder;
        //                }
        //            }

        //        }
        //    }

        //    return null;
        //}

        [HttpPut("{id}")]
        public async Task<ActionResult<Order>> Put(
            [FromServices] IDBRepository<ResourcePlanning> resourcePlanningRepository,
            [FromServices] IDBRepository<ToDo> tasksRepository,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigRepository,
            int id, Order order, bool isfromequipmentrental,
            bool updateSettingIfCustomerChanged)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var oldObjClone = CommonHelper.Clone(obj);

                var hasChecklistOnExisting = obj.ChecklistDefaultId != null && obj.ChecklistDefaultId > 0;
                var oldProjectId = obj.Project_Id;
                int oldCustomerId = obj.CustomerId;

                bool eventOccuresOnSpecificDay = obj.OccurOnSpecificDays ?? false;

                order.Number = obj.Number;
                order = validateOrderParticipantAndResponsible(order);

                order.Id = obj.Id;
                order.Created_On = obj.Created_On;
                order.Created_By = obj.Created_By;

                // sync to sharepoint
                if (string.IsNullOrEmpty(order.SharePoint_Id))
                {
                    order = await _moduleFolderServices.SyncOrderFolder(order);
                }
                // Now CoBuilder_Folder will store on server 
                if (string.IsNullOrEmpty(order.CoBuilder_Folder_SharePoint_Id))
                {
                    order = await _moduleFolderServices.SyncOrderCoBuilderFolder(order);
                }

                if (obj.Status != order.Status && order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                {
                    order.CompletedBy = userId;
                    order.CompletedOn = DateTime.Now;
                }

                var newObj = await _dBRepository.Update(order);


                if (!hasChecklistOnExisting)
                {
                    // create default checklists
                    await Task.Run(() => _orderServices.CreateDefaultChecklistsForOrders(new List<Order> { newObj }));
                }

                newObj.Updated_On = DateTime.Now;
                newObj.Updated_By = userId;

                var oldResponsibleStatus = !string.IsNullOrEmpty(obj.Responsible_Status) ? JsonConvert.DeserializeObject<OrderStateModel>(obj.Responsible_Status) : null;
                var responsibleStatus = !string.IsNullOrEmpty(newObj.Responsible_Status) ? JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status) : null;
                var participantStatus = !string.IsNullOrEmpty(newObj.Participant_Status) ? JsonConvert.DeserializeObject<List<OrderStateModel>>(newObj.Participant_Status) : null;

                // When Responsible/Participant are not required on OrderStatus, then just update the Status with what is selected by the User!
                var statusObj = await _orderStatusListRepository.GetSingle(x => x.Status == newObj.Status && !x.IsResponsibleOrParticipantRequired);
                if (statusObj != null)
                {
                    newObj.Status = statusObj.Status;

                    //eventhough the above condition gets passed, still for to_be_assigned state if the participant or responsible is found, then can change the status to ongoing
                    if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || newObj.Status == null)
                    {
                        if ((newObj.Responsible_Id != null && newObj.Responsible_Id != 0) || !string.IsNullOrEmpty(newObj.Participant))
                        {
                            newObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }
                    }
                }
                else
                {
                    if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || newObj.Status == null)
                    {
                        if ((newObj.Responsible_Id != null && newObj.Responsible_Id != 0) || !string.IsNullOrEmpty(newObj.Participant))
                        {
                            newObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }
                    }

                    if (newObj.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || newObj.Status == null)
                    {
                        if ((newObj.Responsible_Id == null || newObj.Responsible_Id == 0) && string.IsNullOrEmpty(newObj.Participant))
                        {
                            newObj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                        }
                    }

                    ////check for response/participant status and set status to ongoing
                    //if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                    //{
                    //    if (responsibleStatus != null && responsibleStatus.userid != 0 && responsibleStatus.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                    //    {
                    //        newObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    //    }

                    //    // when OrderCompleteOnResponsibleCompletion is enabled and if the responsible status is completed, just complete the order
                    //    // H
                    //    var systemObj = await systemConfigRepository.GetSingle(x => x.Id > 0);
                    //    if (systemObj != null && !systemObj.OrderCompleteOnResponsibleCompletion)
                    //    {
                    //        if (participantStatus != null && participantStatus.Any(x => x.userid != 0 && x.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED))
                    //        {
                    //            newObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    //        }
                    //    }
                    //}
                }

                //check for response/participant status and set status to completed
                if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_ON_GOING)
                {
                    bool responsibleOrParticipantIsSet = false;
                    int state = Constants.CUSTOMER_ORDER_STATUS_COMPLETED;
                    if (responsibleStatus != null && responsibleStatus.userid != 0)
                    {
                        responsibleOrParticipantIsSet = true;
                        if (responsibleStatus.state == 0 || responsibleStatus.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                        {
                            responsibleStatus.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }
                        if (responsibleStatus.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                        {
                            state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }

                        newObj.Responsible_Status = JsonConvert.SerializeObject(responsibleStatus);
                    }
                    else
                    {
                        newObj.Responsible_Status = null;
                    }

                    if (participantStatus != null)
                    {
                        List<OrderStateModel> validStates = new List<OrderStateModel>();
                        foreach (var orderState in participantStatus)
                        {
                            if (orderState.userid != 0)
                            {
                                if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                                {
                                    orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                }

                                if (orderState.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                                {
                                    state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                }
                                validStates.Add(orderState);
                            }
                        }
                        if (validStates.Count > 0)
                        {
                            responsibleOrParticipantIsSet = true;
                            newObj.Participant_Status = JsonConvert.SerializeObject(validStates);
                        }
                    }

                    // participant and responsible are found the set the status
                    if (responsibleOrParticipantIsSet)
                    {
                        newObj.Status = state;
                    }
                }

                // when UpdateOrderStatusByResponsibleStatus is enabled and if the responsible status is completed, just complete the order
                if (responsibleStatus != null && responsibleStatus.userid != 0 && responsibleStatus.state != 0)
                {
                    var statusChanged = true;
                    if (oldResponsibleStatus != null && oldResponsibleStatus.state == responsibleStatus.state)
                    {
                        statusChanged = false;
                    }

                    if (statusChanged)
                    {
                        var systemObj = await systemConfigRepository.GetSingle(x => x.Id > 0);
                        if (systemObj != null && systemObj.OrderStatusFollowsResponsibleStatus == true)
                        {
                            newObj.Status = responsibleStatus.state;
                        }
                    }
                }

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                {
                    newObj.UserWhoChangedToControlled = userId;
                }

                // when project is updated, we have to remove the isMainOrderFlag
                if (oldProjectId != null && (newObj.Project_Id == null || newObj.Project_Id != oldProjectId))
                {
                    newObj.IsMainOrder = false;
                }

                var updatedObj = await _dBRepository.Update(newObj);

                var newObjClone = CommonHelper.Clone(updatedObj);

                //if ((updatedObj.OccurOnSpecificDays == null || updatedObj.OccurOnSpecificDays == false) && obj.StartAt != updatedObj.StartAt || obj.EndAt != updatedObj.EndAt)
                //{
                //    if (!string.IsNullOrEmpty(updatedObj.StartAt) && !string.IsNullOrEmpty(updatedObj.EndAt))
                //    {
                //        var resourcePlans = await resourcePlanningRepository.GetMultiple(x => x.OrderId == updatedObj.Id);
                //        if (resourcePlans != null && resourcePlans.Count() > 0)
                //        {
                //            foreach (var resourcePlan in resourcePlans)
                //            {
                //                resourcePlan.StartAt = updatedObj.StartAt;
                //                resourcePlan.EndAt = updatedObj.EndAt;
                //                await resourcePlanningRepository.Update(resourcePlan);
                //            }
                //        }
                //    }
                //}

                // send order status to project leader
                await _orderServices.SendOrderStatusToProjectLeader(obj, updatedObj);

                updatedObj = await _syncForIntegrations.On_OrderUpdate(updatedObj);

                //participant states in seperate table
                await _orderServices.ManageParticipantStates(newObj);

                // sync order's resource plannings
                await _orderServices.SyncOrderResourcePlannings(newObj);
                // 
                if (isfromequipmentrental)
                {
                    var orderEquipmentFirstRecord = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == order.Id);
                    if (orderEquipmentFirstRecord != null)
                    {
                        await _orderOverviewServices.UpdateOverViewItems(order.Id, orderEquipmentFirstRecord.Equipment_Id, isfromequipmentrental);
                    }
                }

                //add history
                await _orderServices.AddHistory(newObj);

                if (oldCustomerId != newObj.CustomerId)
                {
                    // move the order folder to new customer
                    await _moduleFolderServices.MoveFolderToCustomerFolder(newObj.CustomerId, newObj.SharePoint_Id, (int)ModuleIdConstants.ORDER);

                    if (updateSettingIfCustomerChanged)
                    {
                        // var orderEarningAndDiscounts = await _orderEarningAndDiscountRepository.DeleteMultiple(x => x.OrderId == newObj.Id);
                        var customerObj = await _customerRepository.GetById(newObj.CustomerId);
                        if (customerObj != null)
                        {
                            newObj.HasFixedPrice = customerObj.HasFixedPrice;
                            newObj.IsHourlyBased = customerObj.IsHourlyBased;
                            newObj = await _dBRepository.Update(newObj);
                        }
                        await _orderServices.CloneEarningAndDiscountsFromCustomer(newObj.Id, newObj.CustomerId);
                        await _orderServices.CloneFixedPricingFromCustomerIntoOrder(newObj.Id, newObj.CustomerId);
                    }

                    //then need to change customer in all tasks of this order
                    var tasks = await tasksRepository.GetMultiple(x => x.ProjectId != null && x.ProjectId == newObj.Id);
                    if (tasks != null)
                    {
                        foreach (var item in tasks)
                        {
                            item.CustomerId = newObj.CustomerId;
                            await tasksRepository.Update(item);
                        }
                    }
                }

                if (oldObjClone.Bank_Guarantee_Date != newObjClone.Bank_Guarantee_Date)
                {
                    var dbName = _authServices.GetDbName();
                    await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObjClone.Id);
                }

                // sync order in outlook calendar
                await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(newObj));

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_specific_properties/{id}")]
        public async Task<ActionResult<Order>> UpdateSpecific(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepository,
            int id, Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (parameters.ContainsKey(nameof(Order.Number).ToLower()))
                {
                    var orderNumber = CommonHelper.ParseStringToInt(parameters[nameof(Order.Number).ToLower()].ToString());
                    if (orderNumber != 0)
                    {
                        throw new Exception("Number can't be changed...");
                    }
                }


                var newObj = await _dBRepository.Update(obj, parameters);

                newObj.Updated_By = _authServices.GetUserId();
                //sync to sharepoint
                newObj = await sharePointFolderServices.SyncOrderFolder(newObj);
                newObj = await _dBRepository.Update(newObj);


                //add history
                await _orderServices.AddHistory(newObj);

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

        //[HttpPost]
        //[Route("order_sharePoint_folders_create/{id}")]
        //public async Task<bool> OrderSharePointFoldersSync(int id)
        //{
        //    try
        //    {
        //        var order = await _dBRepository.GetById(id);
        //        //sync to sharepoint
        //        if (string.IsNullOrEmpty(order.SharePoint_Id))
        //        {
        //            order = await _moduleFolderServices.SyncOrderFolder(order);
        //        }
        //        // Now CoBuilder_Folder will store on server 
        //        if (string.IsNullOrEmpty(order.CoBuilder_Folder_SharePoint_Id))
        //        {
        //            order = await _moduleFolderServices.SyncOrderCoBuilderFolder(order);
        //        }
        //        await _dBRepository.Update(order);
        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return true;
        //    }
        //}
        [HttpPost]
        [Route("update_status/{id}")]
        public async Task<ActionResult<Order>> UpdateStatus(
            [FromServices] IDBRepository<SystemConfiguration> systemConfigRepository,
            int id, int status)
        {
            var order = await _dBRepository.GetById(id);
            if (order != null)
            {
                order.Status = status;

                order = validateOrderParticipantAndResponsible(order);

                //sync to sharepoint
                if (string.IsNullOrEmpty(order.SharePoint_Id))
                {
                    order = await _moduleFolderServices.SyncOrderFolder(order);
                }

                if (order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                {
                    order.CompletedBy = userId;
                    order.CompletedOn = DateTime.Now;
                }

                var newObj = await _dBRepository.Update(order);

                var oldResponsibleStatus = !string.IsNullOrEmpty(order.Responsible_Status) ? JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status) : null;
                var responsibleStatus = !string.IsNullOrEmpty(newObj.Responsible_Status) ? JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status) : null;

                newObj.Updated_On = DateTime.Now;
                newObj.Updated_By = userId;

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || newObj.Status == null)
                {
                    if ((newObj.Responsible_Id != null && newObj.Responsible_Id != 0) || !string.IsNullOrEmpty(newObj.Participant))
                    {
                        newObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    }
                }

                if (newObj.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || newObj.Status == null)
                {
                    if ((newObj.Responsible_Id == null || newObj.Responsible_Id == 0) && string.IsNullOrEmpty(newObj.Participant))
                    {
                        newObj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                    }
                }

                //check for response/participant status and set status to completed
                if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_ON_GOING)
                {
                    int state = Constants.CUSTOMER_ORDER_STATUS_COMPLETED;
                    if (!string.IsNullOrEmpty(newObj.Responsible_Status))
                    {
                        var orderState = JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status);
                        if (orderState.userid != 0)
                        {
                            if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                            {
                                orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                newObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                            }
                            if (orderState != null && orderState.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                            {
                                state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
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
                                    if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                                    {
                                        orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                    }

                                    if (orderState.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                                    {
                                        state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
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


                // when UpdateOrderStatusByResponsibleStatus is enabled and if the responsible status is completed, just complete the order
                if (responsibleStatus != null && responsibleStatus.userid != 0 && responsibleStatus.state != 0)
                {
                    var statusChanged = true;
                    if (oldResponsibleStatus != null && oldResponsibleStatus.state == responsibleStatus.state)
                    {
                        statusChanged = false;
                    }

                    if (statusChanged)
                    {
                        var systemObj = await systemConfigRepository.GetSingle(x => x.Id > 0);
                        if (systemObj != null && systemObj.OrderStatusFollowsResponsibleStatus == true)
                        {
                            newObj.Status = responsibleStatus.state;
                        }
                    }
                }

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                {
                    newObj.UserWhoChangedToControlled = userId;
                }

                newObj = await _dBRepository.Update(newObj);

                // send order status to project leader
                await Task.Run(() => _orderServices.SendOrderStatusToProjectLeader(order, newObj));


                //participant states in seperate table
                await Task.Run(() => _orderServices.ManageParticipantStates(newObj));

                //add history
                await _orderServices.AddHistory(newObj);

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
            [FromBody] CopySubModuleRecordsSelect copySubModuleRecordsSelect,
            int offer_id)
        {
            var nextOrderNumber = await getNumber();
            var newObj = await offerServices.CreateOrderFromOffer(offer_id, nextOrderNumber, copySubModuleRecordsSelect);

            await _syncForIntegrations.On_OrderUpdate(newObj);

            // send order status to project leader
            await Task.Run(() => _orderServices.SendOrderStatusToProjectLeader(null, newObj));

            //auto add products
            await _orderOverviewServices.AutoAddProductsToOrderOnCreation(newObj, null);

            //add history
            await _orderServices.AddHistory(newObj, "Created from offer");

            await Task.Run(() => _orderServices.SendOrderNotificationFromSmsSetting(newObj));

            // sync order in outlook calendar
            await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(newObj));

            var dbName = _authServices.GetDbName();
            await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);

            return newObj;
        }

        [HttpPost]
        [Route("change_state_of_costprice_to_saleprice_config/{order_id}")]
        public async Task<ActionResult<Order>> EnableOrDisableSetCostPriceTo(int order_id, bool makeEnabled = true)
        {
            var order = await _dBRepository.GetById(order_id);
            if (order != null)
            {
                order.SetCostPriceToSalePriceAutomatically = makeEnabled;
                order = await _dBRepository.Update(order);

                //var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);

                //if (orderOverviews != null && orderOverviews.Any())
                //{
                //    var ids = orderOverviews.Select(x => x.Id).ToList();
                //    await _orderOverviewServices.DoBulkCostPriceToSalePriceUpdate(order_id, ids);
                //}

                return order;
            }
            else
            {
                return NotFound();
            }

        }

        [HttpPost]
        [Route("save_fixed_price_lines/{order_id}")]
        public async Task<ActionResult<Order>> SaveFixedPriceOrderLines([FromBody] List<int> orderOverViewIds, int order_id)
        {
            var order = await _dBRepository.GetById(order_id);
            if (order != null)
            {
                if (orderOverViewIds != null && orderOverViewIds.Any())
                {
                    var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id
                                                                                            && (x.Invoice_Id == null || x.Invoice_Id == 0));
                    if (orderOverviews != null && orderOverviews.Any())
                    {
                        order.IncludeSelectedAndExcludeNewOrderlines = true;
                        order = await _dBRepository.Update(order);


                        foreach(var orderOverview in orderOverviews)
                        {
                            orderOverview.Is_Excluded = !orderOverViewIds.Contains(orderOverview.Id);

                            await _orderOverviewRepository.Update(orderOverview);
                        }
                    }
                }
                else
                {
                    throw new Exception("No orderlines selected !");
                }

                return order;
            }
            else
            {
                return NotFound();
            }

        }

        [HttpPost("has_sub_items")]
        public async Task<ActionResult<bool>> HasSubItems([FromBody] List<int> ids)
        {
            return await checkIfOrderHasSubItems(ids);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            [FromServices] IDBRepository<OrderBuilding> orderBuildingsRepo,
            [FromServices] IDBRepository<OrderRentalEquipment> orderEquipmentRentalRepo,
            [FromServices] IDBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepo,
            [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalRepo,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var orderHasInvoices = await checkIfOrderHasInvoice(obj);
                if (orderHasInvoices)
                {
                    throw new Exception("Order has invoices and cannot be deleted!");
                }

                await _dBRepository.Delete(obj);

                //delete all orderlines
                await _orderOverviewRepository.DeleteMultiple(x => x.Order_Id == obj.Id);

                await _syncForIntegrations.On_OrderDelete(obj);

                //delete relation
                await orderEquipmentRepo.DeleteMultiple(x => x.Order_Id == obj.Id);
                await orderBuildingsRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                // sync order in outlook calendar
                await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(obj, true));

                //delete the rentals
                var rentalEquipments = await orderEquipmentRentalRepo.GetMultiple(x => x.OrderId == obj.Id);
                foreach (var item in rentalEquipments)
                {
                    await orderRentalEquipmentProductRepo.DeleteMultiple(x => x.RentalId == item.Id);
                    await orderRentalApprovalRepo.DeleteMultiple(x => x.OrderRentalEquipmentId == item.Id);

                    await orderEquipmentRentalRepo.Delete(item);
                }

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
            [FromServices] IDBRepository<OrderRentalEquipment> orderEquipmentRentalRepo,
            [FromServices] IDBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepo,
            [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalRepo,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    var orderHasInvoices = await checkIfOrderHasInvoice(obj);
                    if (orderHasInvoices)
                    {
                        throw new Exception("Order has invoices and cannot be deleted!");
                    }

                    //delete relation
                    await orderEquipmentRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                    await orderBuildingsRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                    await _syncForIntegrations.On_OrderDelete(obj);

                    await _dBRepository.Delete(obj);

                    //delete all orderlines
                    await _orderOverviewRepository.DeleteMultiple(x => x.Order_Id == obj.Id);

                    // sync order in outlook calendar
                    await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(obj, true));

                    //delete the rentals
                    var rentalEquipments = await orderEquipmentRentalRepo.GetMultiple(x => x.OrderId == obj.Id);
                    foreach (var item in rentalEquipments)
                    {
                        await orderRentalEquipmentProductRepo.DeleteMultiple(x => x.RentalId == item.Id);
                        await orderRentalApprovalRepo.DeleteMultiple(x => x.OrderRentalEquipmentId == item.Id);

                        await orderEquipmentRentalRepo.Delete(item);
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<bool> checkIfOrderHasInvoice(Order order)
        {
            var invoices = await _invoicesRepository.GetMultiple(x => x.Order_Id == order.Id);
            if (invoices != null && invoices.Count() > 0)
            {
                return true;
            }
            return false;
        }

        private async Task<bool> checkIfOrderHasSubItems(List<int> orderIds)
        {
            var orderMaterials = await _orderOverviewRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
            if (orderMaterials != null && orderMaterials.Count() > 0) return true;

            var hours = await _hoursRepository.GetMultiple(x => x.Order_Id != null && x.Order_Id > 0 && orderIds.Contains(x.Order_Id ?? 0));
            if (hours != null && hours.Count() > 0) return true;

            var invoices = await _invoicesRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
            if (invoices != null && invoices.Count() > 0) return true;

            return false;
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
        public async Task<ActionResult<bool>> ImportExcel(
            [FromServices] IOrderServices orderServices)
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

                        var userId = _authServices.GetUserId();

                        await orderServices.ImportOrders(fullPath, userId);
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("modify_orderoverview_from_checklist/{orderId}")]
        public async Task ModifyOrderOverviewFromChecklist([FromServices] IOrderOverviewServices orderOverviewServices,
            int orderId, List<ChecklistOrderOverviewModel> models)
        {
            await orderOverviewServices.ModifyOrderOverviewRowsFromChecklist(orderId, models);
        }


        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<OrderReportResult>> GetReports(OrderReportRequestModel request)
        {
            return await _orderServices.GetReportResult(request);
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderReportRequestModel filter)
        {
            var results = await _orderServices.GetReportResult(filter);
            return Path.GetFileName(await _orderServices.GenerateReportExcel("Rapport_Ordreoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, filter.Columns));
        }


        [HttpPost]
        [Route("pdf_share/{order_id}")]
        public async Task<ActionResult<bool>> Share([FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailHistoryTrackingServices mailHistoryTrackingServices,
             int order_id,
             ShareAttachment share)
        {
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + share.FileName;
            if (!System.IO.File.Exists(filePath))
            {
                return false;
            }
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            if (!string.IsNullOrEmpty(share.VisibleFileName))
            {
                attachment.OriginalFileName = share.VisibleFileName;
            }

            attachment.PhysicalPath = filePath;
            attachments.Add(attachment);
            // add attached files to mail
            string storagePath = getSaleOrderTempLocation(order_id, Constants.ATTACHMENT_SALE);
            string storagePathSP = Path.Combine(storagePath + Constants.ATTACHMENT_SHAREPOINT);
            // to be included on mail attachment
            if (Directory.Exists(storagePathSP))
            {
                foreach (string file in Directory.EnumerateFiles(storagePathSP))
                {
                    AttachmentModel attachmentSub = new AttachmentModel();
                    attachmentSub.OriginalFileName = Path.GetFileName(file);
                    attachmentSub.PhysicalPath = file;
                    attachments.Add(attachmentSub);
                }
            }

            // to be included on sharepoint while sync
            List<string> filePaths = new List<string>();
            if (Directory.Exists(storagePath))
            {
                foreach (string file in Directory.EnumerateFiles(storagePath))
                {
                    filePaths.Add(file);
                }
            }

            string body = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
            }

            var fromUser = share.FromMailAddress;
            if (string.IsNullOrEmpty(fromUser))
            {
                fromUser = _smtpConfiguration.From;
            }


            var getOrder = await _dBRepository.GetById(order_id);

            if(getOrder == null)
            {
                getOrder = new Order();
            }

            var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, attachments);
            // await addWarehouseOrderTrackingActivity(order_id, "Sent", share.To);

            //add history
            string receipents = share.To != null ? JsonConvert.SerializeObject(share.To) : null;
            await _orderServices.AddHistory(getOrder, "SentConfirmation", receipents, mailId);

            //add mail history tracking
            await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.ORDER, getOrder.Id, fromUser, share.To, null, null, share.Subject, body, mailId, 0);


            if (getOrder != null && (filePaths != null && filePaths.Count > 0))
            {
                var userId = _authServices.GetUserId();
                Dictionary<string, object> props = new Dictionary<string, object>();
                props.Add("Name", "FileLeafRef");

                // If not already folder created
                getOrder = await _moduleFolderServices.SyncOrderFolder(getOrder);
                getOrder = await _dBRepository.Update(getOrder);

                // Upload files to order sharepoint folder
                string parentId = null;
                if (!string.IsNullOrEmpty(getOrder.SharePoint_Id))
                {
                    parentId = getOrder.SharePoint_Id;
                }
                else if (!string.IsNullOrEmpty(getOrder.AzureSharePath))
                {
                    parentId = getOrder.AzureSharePath;
                }

                // Sync files to sharepoint/azure
                foreach (var currentFilePath in filePaths)
                {
                    await _documentManagementServices.UploadFile(parentId, currentFilePath, props);
                }

                // delete files from order after uploading them to sharepoint
                CommonHelper.DeleteDirectoryFiles(storagePath);
                Directory.Delete(storagePath, true);

                CommonHelper.DeleteDirectoryFiles(storagePathSP);
                Directory.Delete(storagePathSP, true);
            }
            return true;
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareOrderReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            var pdfName = "Rapport_Ordre_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            
            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            
            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var results = await _orderServices.GetReportResult(shareReportModel);
                string xlsxFile = await _orderServices.GenerateReportExcel("Rapport_Ordreoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, shareReportModel.Columns);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Ordrerapport";
            var mailId = MailSender.SendMailByApiKey(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);

            ////add history
            //string receipents = shareReportModel.To != null ? JsonConvert.SerializeObject(shareReportModel.To) : null;
            //await _orderServices.AddHistory(getOrder, "SentConfirmation", receipents, mailId);

            ////add mail history tracking
            //await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.ORDER, getOrder.Id, fromUser, share.To, null, null, share.Subject, body, mailId, 0);
            return true;
        }


        [HttpPost, DisableRequestSizeLimit]
        [Route("attachment_upload/{orderId}")]
        public async Task<ActionResult<bool>> Upload(int orderId)//order id
        {
            var files = Request.Form.Files;
            var sharepointFiles = Request.Form.Keys != null && Request.Form.Keys.Count > 0 ? Request.Form.Keys.ToList() : new List<string>();
            string storagePath = getSaleOrderTempLocation(orderId, Constants.ATTACHMENT_SALE);
            string storagePathSP = Path.Combine(storagePath + Constants.ATTACHMENT_SHAREPOINT); // this is to store attached file with sharepoint files, when share get it from SHAREPOINT folder, when sync get from storagePath folder
            // before adding files to order folder (delete all the existing files)
            CommonHelper.DeleteDirectoryFiles(storagePath);
            CommonHelper.DeleteDirectoryFiles(storagePathSP);
            
            if (!Directory.Exists(storagePath)) Directory.CreateDirectory(storagePath);
            if (!Directory.Exists(storagePathSP)) Directory.CreateDirectory(storagePathSP);
            
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, fileName);
                        string fullPathSP = Path.Combine(storagePathSP, fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        using (var stream = new FileStream(fullPathSP, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }
            // Download files from sharepoint and save it on local to be added on attachment
            if (sharepointFiles != null && sharepointFiles.Count > 0)
            {
                string folderAzurePath = string.Empty;
                var getOrder = await _dBRepository.GetSingle(x => x.Id == orderId);
                if (getOrder != null)
                {
                    if (!string.IsNullOrEmpty(getOrder.AzureSharePath))
                    {
                        folderAzurePath = getOrder.AzureSharePath;
                    }
                    else
                    {
                        getOrder = await _moduleFolderServices.SyncOrderFolder(getOrder);
                        getOrder = await _dBRepository.Update(getOrder);
                        folderAzurePath = getOrder.AzureSharePath;
                    }
                }

                foreach (var sharepointFile in sharepointFiles)
                {
                    await _documentManagementServices.DownloadFile(sharepointFile, Path.Combine(folderAzurePath ?? string.Empty, sharepointFile), storagePathSP);
                }
            }
            return true;
        }

        [HttpGet]
        [Route("check_if_order_has_incomplete_checklist/{order_id}")]
        public async Task<ActionResult<bool>> CheckIfOrderHasIncompleteChecklist(int order_id)
        {
            bool OrderHasIncompleteChecklist = false;
            var orderObj = await _dBRepository.GetById(order_id);
            if (orderObj == null)
            {
                return NotFound();
            }
            
           
            var mustCompleteChecklistTemplates = await _checklistRepository.GetMultiple(x => x.MustCompleteToCloseOrderAndEnterHours == true);
            if (mustCompleteChecklistTemplates != null && mustCompleteChecklistTemplates.Any())
            {
                var mustCompleteChecklistTemplateIds = mustCompleteChecklistTemplates.Select(x => x.Id);

                var hasIncompleteChecklists = await _orderChecklistRepository.GetMultiple(x => x.Order_Id == order_id 
                                                                                                && mustCompleteChecklistTemplateIds.Contains(x.Checklist_Template_Id ?? 0) 
                                                                                                && x.Status != Constants.CHECKLIST_STATUS_COMPLETED);
                if (hasIncompleteChecklists != null && hasIncompleteChecklists.Any())
                {
                    OrderHasIncompleteChecklist = true;
                }
            }

            return OrderHasIncompleteChecklist;
        }

        private string getSaleOrderTempLocation(int orderId, string type)
        {
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], _authServices.GetDomain(), type, orderId.ToString());
            if (!Directory.Exists(storagePath))
            {
                Directory.CreateDirectory(storagePath);
            }
            return storagePath;
        }

        [HttpGet("get_order_counts")]
        public async Task<ActionResult<OrdersTotal>> GetTotalCount([FromServices] IDBRepository<WarehouseOrder> warehouseOrder,
            [FromServices] IDBRepository<CCSheet> ccsheetRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IWarehouseServices warehousServices)
        {
            var myWarehouses = await warehousServices.GetMyWarehouses();
            var getSupplierCount = 0;
            var getTransferCount = 0;
            var getAdjustmentCount = 0;
            var getOrderCount = 0;
            var getStoreSaleCount = 0;
            var getCCSheetCount = 0;
            if (myWarehouses != null && myWarehouses.Count() > 0)
            {
                var myWarehouseIds = myWarehouses.Select(x => x.Id);
                getSupplierCount = await warehouseOrder.GetTotalCount(x => x.Type == Constants.ORDER_TYPE_SUPPLIER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_RECEIVED) && myWarehouseIds.Contains(x.WarehouseId));
                getTransferCount = await warehouseOrder.GetTotalCount(x => x.Type == Constants.ORDER_TYPE_TRANSFER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_REQUEST && x.Status != Constants.ORDER_STATE_RECEIVED) && myWarehouseIds.Contains(x.WarehouseId) && myWarehouseIds.Contains(x.DestinationWarehouseId ?? 0));
                getAdjustmentCount = await warehouseOrder.GetTotalCount(x => x.Type == Constants.ORDER_TYPE_ADJUSTMENT && (x.Status != Constants.ORDER_STATE_RECEIVED) && myWarehouseIds.Contains(x.WarehouseId));
                getOrderCount = await orderRepository.GetTotalCount(); // orderRepository.GetMultiple(x => x.State == Constants.CUSTOMER_ORDER_STATUS_FOR_PRODUCTION && (x.StoreSales == null || (x.StoreSales != null && (bool)!x.StoreSales))).Count();
                getCCSheetCount = await ccsheetRepository.GetTotalCount(x => (x.Status == Constants.CCSHEET_STATE_ON_GOING || (x.EditCount <= 1 && (x.HavingConflict != null && (bool)x.HavingConflict))) && myWarehouseIds.Contains(x.WarehouseId));
            }
            OrdersTotal ordersTotal = new OrdersTotal
            {
                CCSheetTotal = getCCSheetCount,
                CustomerOrderTotal = getOrderCount,
                SupplierOrderTotal = getSupplierCount,
                TransferOrderTotal = getTransferCount,
                AdjustmentOrderTotal = getAdjustmentCount,
                StoreSaleTotal = getStoreSaleCount
            };
            return ordersTotal;
        }

        [HttpPost]
        [Route("send_sms_to_customers")]
        public async Task<ActionResult<bool>> SendSmsToEquipmentCustomers(
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromServices] ISmsServices smsServices,
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            EquipmentCustomerSendSmsModel model)
        {
            if (model.ids != null && model.ids.Count > 0)
            {
                var objs = await _dBRepository.GetMultiple(x => model.ids.Contains(x.Id));
                if (objs != null && objs.Count() > 0)
                {
                    var customerIds = objs.Select(x => x.CustomerId);
                    var allCustomers = await customerRepo.GetMultiple(x => customerIds.Contains(x.Id));
                    var smsList = new List<SmsSendModel>();
                    foreach (var obj in objs)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.CustomerId);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                        {
                            var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                            var smsModel = new SmsSendModel();
                            smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                            smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                            smsModel.RecordId = customerObj.Id;
                            smsModel.ScheduleType = model.ScheduleType;
                            smsModel.SendAfterHours = model.SendAfterHours;
                            smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                            smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.ORDER, obj.Id);
                            smsList.Add(smsModel);
                        }
                    }

                    if (smsList.Count > 0)
                    {
                        await smsServices.SendMessage(smsList);
                    }
                }
            }
            return true;
        }

        #region Privatemethods

        private async Task<int> getNumber()
        {
            var allRecords = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            return OrderHelper.GetNextOrderNumber(allRecords);
        }

        private string GeneratePdfReport(string content, bool isLandscape, string fileName = null, bool canDecode = true)
        {
            isLandscape = true;
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_Ordre_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (!string.IsNullOrEmpty(fileName))
            {
                filePath = Path.Combine(tempDir, fileName);
            }
            string htmlContent = string.Empty;
            if (canDecode)
            {
                htmlContent = CommonHelper.Base64Decode(content);
            }
            else
            {
                htmlContent = content;
            }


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

        #region PriceRequest

        [HttpPost]
        [Route("pricerequest_share/{order_id}")]
        public async Task<ActionResult<bool>> PriceRequestShare([FromServices] ISmtpMailboxServices smtpMailboxServices,
             [FromServices] IDBRepository<OrderOverview> orderOverviewRepository,
             [FromServices] IDBRepository<Contact> contactsRepository,
             [FromServices] IDBRepository<OrderPriceRequest> orderPriceRequestRepository,
             int order_id,
             OrderPriceRequestShare share, bool isresend)
        {
            if (share.SupplierId == 0)
            {
                return false;
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            List<AttachmentModel> attachments = new List<AttachmentModel>();

            // add attached files to mail
            string storagePath = getOrderTempLocation(order_id);
            string storagePathSP = Path.Combine(storagePath + Constants.ATTACHMENT_SHAREPOINT);
            // to be included on mail attachment
            if (Directory.Exists(storagePathSP))
            {
                foreach (string file in Directory.EnumerateFiles(storagePathSP))
                {
                    AttachmentModel attachmentSub = new AttachmentModel();
                    attachmentSub.OriginalFileName = Path.GetFileName(file);
                    attachmentSub.PhysicalPath = file;
                    attachments.Add(attachmentSub);
                }
            }
            // to be included on sharepoint while sync
            List<string> filePaths = new List<string>();
            if (Directory.Exists(storagePath))
            {
                foreach (string file in Directory.EnumerateFiles(storagePath))
                {
                    filePaths.Add(file);
                }
            }

            string body = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
            }

            var fromUser = share.FromMailAddress;
            if (string.IsNullOrEmpty(fromUser))
            {
                fromUser = _smtpConfiguration.From;
            }
            string tempDir = CommonHelper.GetTempFolderPath();

            var supplierObj = await _customerRepository.GetById(share.SupplierId);

            share.To = new List<string>();

            //take emails from contacts of the supplier
            if (supplierObj != null && share.SupplierContactIds != null && share.SupplierContactIds.Count > 0)
            {
                var contacts = await contactsRepository.GetMultiple(x => x.Customer_Id == supplierObj.Id);
                if (contacts != null && contacts.Count() > 0)
                {
                    contacts = contacts.Where(x => share.SupplierContactIds.Contains(x.Id));
                    foreach (var contact in contacts)
                    {
                        if (!string.IsNullOrEmpty(contact.Email))
                        {
                            share.To.Add(contact.Email);
                        }
                    }
                }
            }
            string filePath = string.Empty;
            if ((supplierObj != null && !string.IsNullOrEmpty(supplierObj.Email)) || share.To.Count > 0)
            {
                string htmlContent = CommonHelper.Base64Decode(share.HtmlContent);
                //need to replace the placeholders
                htmlContent = htmlContent.Replace("{{supplier_name}}", supplierObj.Name ?? String.Empty);
                htmlContent = htmlContent.Replace("{{supplier_address}}", supplierObj.Address ?? String.Empty);
                htmlContent = htmlContent.Replace("{{supplier_postcode}}", supplierObj.PostCode ?? String.Empty);
                htmlContent = htmlContent.Replace("{{supplier_city}}", supplierObj.City ?? String.Empty);
                htmlContent = htmlContent.Replace("{{supplier_country}}", supplierObj.Country ?? String.Empty);

                if (supplierObj != null && !string.IsNullOrEmpty(supplierObj.Email))
                {
                    share.To.Add(supplierObj.Email);
                }
                if (share.To.Count > 0)
                {
                    filePath = GeneratePdfReport(htmlContent, false, "Prisforespørsel_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf", false);
                    if (System.IO.File.Exists(filePath))
                    {
                        List<AttachmentModel> currentAttachments = new List<AttachmentModel>();

                        AttachmentModel attachment = new AttachmentModel();
                        attachment.OriginalFileName = Path.GetFileName(filePath);
                        attachment.PhysicalPath = filePath;
                        currentAttachments.Add(attachment);

                        if (attachments != null && attachments.Count > 0)
                        {
                            currentAttachments.AddRange(attachments);
                        }

                        MailSender.SendMailAsync(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, currentAttachments);
                    }
                }
            }

            OrderPriceRequest orderPriceRequest = new OrderPriceRequest();
            orderPriceRequest.Subject = share.Subject;
            orderPriceRequest.DateOn = DateTime.Now;
            orderPriceRequest.FromEmail = fromUser;
            orderPriceRequest.OrderId = order_id;
            orderPriceRequest.SelectedOrderlineIds = JsonConvert.SerializeObject(share.SelectedOrderLineIds);
            orderPriceRequest.ToEmail = JsonConvert.SerializeObject(share.To);
            orderPriceRequest.SentBy = userId;
            orderPriceRequest.SupplierId = share.SupplierId;
            if (share.SupplierContactIds != null && share.SupplierContactIds.Count > 0)
            {
                orderPriceRequest.ContactIds = JsonConvert.SerializeObject(share.SupplierContactIds);
            }

            if (share.SelectedDocumentIds == null)
            {
                share.SelectedDocumentIds = new List<string>();
            }

            var getOrder = await _dBRepository.GetById(order_id);
            string parentId = null;
            if (getOrder != null)
            {

                if (!string.IsNullOrEmpty(getOrder.SharePoint_Id))
                {
                    parentId = getOrder.SharePoint_Id;
                }
                else if (!string.IsNullOrEmpty(getOrder.AzureSharePath))
                {
                    parentId = getOrder.AzureSharePath;
                }
                Dictionary<string, object> props = new Dictionary<string, object>();
                props.Add("Name", "FileLeafRef");
                if (System.IO.File.Exists(filePath))
                {
                    //upload the pdf to sharepoint/azure
                    var fileUploadResult = await _documentManagementServices.UploadFile(parentId, filePath, props);
                    if (fileUploadResult != null)
                    {
                        orderPriceRequest.SharePointId = fileUploadResult.SharePointId;
                        orderPriceRequest.AzurePath = fileUploadResult.AzurePath;
                    }
                }

                await _orderServices.AddHistory(getOrder, "Price request sent");

                if (filePaths != null && filePaths.Count > 0)
                {
                    var userId = _authServices.GetUserId();

                    // If not already folder created
                    getOrder = await _moduleFolderServices.SyncOrderFolder(getOrder);
                    getOrder = await _dBRepository.Update(getOrder);
                    // Task.Run(() =>
                    //{
                    // Upload files to order sharepoint folder

                    // Sync files to sharepoint/azure
                    foreach (var currentFilePath in filePaths)
                    {
                        var fileUploadResult = await _documentManagementServices.UploadFile(parentId, currentFilePath, props);
                        if (fileUploadResult != null)
                        {
                            if (!string.IsNullOrEmpty(fileUploadResult.SharePointId))
                            {
                                share.SelectedDocumentIds.Add(fileUploadResult.SharePointId);
                            }
                            else if (!string.IsNullOrEmpty(fileUploadResult.AzurePath))
                            {
                                share.SelectedDocumentIds.Add(fileUploadResult.AzurePath);
                            }
                        }
                    }

                    // delete files from order after uploading them to sharepoint
                    DirectoryInfo di = new DirectoryInfo(storagePath);

                    foreach (FileInfo file in di.GetFiles())
                    {
                        file.Delete();
                    }

                    Directory.Delete(storagePath, true);

                    DirectoryInfo diSP = new DirectoryInfo(storagePathSP);
                    foreach (FileInfo file in diSP.GetFiles())
                    {
                        file.Delete();
                    }
                    Directory.Delete(storagePathSP, true);
                    //});
                }
            }

            if (!isresend)
            {
                orderPriceRequest.Attachments = JsonConvert.SerializeObject(share.SelectedDocumentIds);

                orderPriceRequest = await orderPriceRequestRepository.Add(orderPriceRequest);
            }

            //need to set the orderlines as price request sent
            if (share.SelectedOrderLineIds != null && share.SelectedOrderLineIds.Count > 0)
            {
                var allOrderLines = await orderOverviewRepository.GetMultiple(x => share.SelectedOrderLineIds.Contains(x.Id));
                foreach (var item in share.SelectedOrderLineIds)
                {
                    var orderlineObj = allOrderLines.FirstOrDefault(x => x.Id == item);
                    if (orderlineObj != null)
                    {
                        orderlineObj.IsSentForPriceRequest = true;
                        await orderOverviewRepository.Update(orderlineObj);
                    }
                }
            }

            return true;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("pricerequest_attachment_upload/{orderId}")]
        public async Task<ActionResult<bool>> PriceRequestUpload(int orderId, string type)//order id
        {
            var files = Request.Form.Files;
            var sharepointFiles = Request.Form.Keys != null && Request.Form.Keys.Count > 0 ? Request.Form.Keys.ToList() : new List<string>();
            string storagePath = getOrderTempLocation(orderId);
            string storagePathSP = Path.Combine(storagePath + Constants.ATTACHMENT_SHAREPOINT); // this is to store attached file with sharepoint files, when share get it from SHAREPOINT folder, when sync get from storagePath folder
            // before adding files to order folder (delete all the existing files)
            if (Directory.Exists(storagePath))
            {
                DirectoryInfo dir = new DirectoryInfo(storagePath);
                foreach (FileInfo fi in dir.GetFiles())
                {
                    fi.Delete();
                }
            }
            if (Directory.Exists(storagePathSP))
            {
                DirectoryInfo dir = new DirectoryInfo(storagePathSP);
                foreach (FileInfo fi in dir.GetFiles())
                {
                    fi.Delete();
                }
            }
            if (files != null && files.Count > 0)
            {
                if (!Directory.Exists(storagePath))
                {
                    Directory.CreateDirectory(storagePath);
                }
                if (!Directory.Exists(storagePathSP))
                {
                    Directory.CreateDirectory(storagePathSP);
                }
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, fileName);
                        string fullPathSP = Path.Combine(storagePathSP, fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        using (var stream = new FileStream(fullPathSP, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }
            // Download files from sharepoint and save it on local to be added on attachment
            if (sharepointFiles != null && sharepointFiles.Count > 0)
            {
                if (!Directory.Exists(storagePathSP))
                {
                    Directory.CreateDirectory(storagePathSP);
                }
                string folderAzurePath = string.Empty;
                var getOrder = await _dBRepository.GetById(orderId);
                if (getOrder != null)
                {
                    if (!string.IsNullOrEmpty(getOrder.AzureSharePath))
                    {
                        folderAzurePath = getOrder.AzureSharePath;
                    }
                    else
                    {
                        getOrder = await _moduleFolderServices.SyncOrderFolder(getOrder);
                        getOrder = await _dBRepository.Update(getOrder);
                        folderAzurePath = getOrder.AzureSharePath;
                    }
                }

                foreach (var sharepointFile in sharepointFiles)
                {
                    await _documentManagementServices.DownloadFile(sharepointFile, Path.Combine(folderAzurePath ?? string.Empty, sharepointFile), storagePathSP);
                }
            }
            return true;
        }

        private string getOrderTempLocation(int orderId)
        {
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], _authServices.GetDomain(), Constants.CUSTOMER_ORDER_TYPE_ORDER, orderId.ToString());
            if (!Directory.Exists(storagePath))
            {
                Directory.CreateDirectory(storagePath);
            }
            return storagePath;
        }

        #endregion PriceRequest

    }
}