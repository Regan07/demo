using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using GoApi.Invoices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.SharePoint.Client.RecordsRepository;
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
using System.Text;
using System.Threading.Tasks;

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
        private readonly IDBRepository<OrderEmployeeBudget> _orderEmployeeBudgetRepository;
        private readonly IDBRepository<Product> _productRepo;
        private readonly IDBRepository<OrderBuilding> _orderBuildingsRepo;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<OrderEearningAndDiscount> _orderEarningAndDiscountRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<ProductionOrder> _productionOrderRepository;
        private readonly IDBRepository<ProductionProduct> _productionProductRepository;
        private readonly IDBRepository<ProductWorkFlow> _workFlowRepo;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<TextTemplate> _textTemplateRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDBRepository<OrderHistory> _orderHistory;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<CommonSetting> _settingsRepository;
        private readonly IDBRepository<ModuleAttachmentFile> _moduleAttachmentFileRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<PackingListItem> _packingListItemRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderEquipmentRentalRepo;
        private readonly IDBRepository<OrderRentalEquipmentProduct> _orderRentalEquipmentProductRepo;
        private readonly IDBRepository<OrderIntegrationReference> _orderIntegrationReferenceRepo;
        private readonly IDBRepository<OrderRentalApproval> _orderRentalApprovalRepo;
        private readonly IDBRepository<Offer> _offerRepo;

        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly ICurrencyServices _currencyServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IOutlookServices _outlookServices;
        private readonly IOrderServices _orderServices;
        private readonly INotificationHangfireServices _notificationHangfireServices;
        private readonly IPdfMergerServices _pdfMergerServices;
        private readonly IMailServices _mailServices;

        private readonly IMapper _mapper;
        private int userId = 0;

        public OrdersController(IDBRepository<Order> dBRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            IDBRepository<OrderEmployeeBudget> orderEmployeeBudgetRepository,
            IDBRepository<Product> productRepo,
            IDBRepository<Customer> customerRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<OrderBuilding> orderBuildingsRepo,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<OrderChecklist> orderChecklistRepository,
            IDBRepository<OrderEearningAndDiscount> orderEarningAndDiscountRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<ProductionOrder> productionOrderRepository,
            IDBRepository<ProductionProduct> productionProductRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<TextTemplate> textTemplateRepository,
            IDBRepository<ProductWorkFlow> workFlowRepo,
            IDBRepository<Project> projectsRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<Offer> offerRepo,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepo,
            IDBRepository<OrderIntegrationReference> orderIntegrationReferenceRepo,
            IDBRepository<OrderRentalApproval> orderRentalApprovalRepo,
            IAzureBlobServices azureBlobServices,
            ICurrencyServices currencyServices,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices moduleFolderServices,
            ISyncForIntegrations syncForIntegrations,
            IOrderOverviewServices orderOverviewServices,
            IOrderServices orderServices,
            IOutlookServices outlookServices,
            INotificationHangfireServices notificationHangfireServices,
            IDBProcedureRepository dBProcedureRepository,
            IMapper mapper,
            IPdfMergerServices pdfMergerServices,
            IDBRepository<CommonSetting> commonSettingRepository,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<OrderHistory> orderHistory,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<CommonSetting> settingsRepository,
            IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<OrderRentalEquipment> orderEquipmentRentalRepo,
            IDBRepository<PackingListItem> packingListItemRepository,
            IMailServices mailServices
           )
        {
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _orderOverviewServices = orderOverviewServices;
            _checklistRepository = checklistRepository;
            _orderChecklistRepository = orderChecklistRepository;
            _orderBuildingsRepo = orderBuildingsRepo;
            _dBRepository = dBRepository;
            _authServices = authServices;
            _productRepo = productRepo;
            _orderEmployeeBudgetRepository = orderEmployeeBudgetRepository;
            _configuration = configuration;
            _customerRepository = customerRepository;
            _moduleFolderServices = moduleFolderServices;
            _syncForIntegrations = syncForIntegrations;
            _offerRepo = offerRepo;
            _orderEarningAndDiscountRepository = orderEarningAndDiscountRepository;
            _orderRentalEquipmentProductRepo = orderRentalEquipmentProductRepo;
            _documentManagementServices = documentManagementServices;
            _invoicesRepository = invoicesRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _currencyRepository = currencyRepository;
            _orderRentalApprovalRepo = orderRentalApprovalRepo;
            _currencyListRepository = currencyListRepository;
            _textTemplateRepository = textTemplateRepository;
            _projectsRepository = projectsRepository;
            _currencyServices = currencyServices;
            _systemConfigRepository = systemConfigRepository;
            _workFlowRepo = workFlowRepo;
            _productionOrderRepository = productionOrderRepository;
            _productionProductRepository = productionProductRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _orderIntegrationReferenceRepo = orderIntegrationReferenceRepo;
            _hoursRepository = hoursRepository;
            userId = _authServices.GetUserId();
            _orderServices = orderServices;
            _azureBlobServices = azureBlobServices;
            _outlookServices = outlookServices;
            _notificationHangfireServices = notificationHangfireServices;
            _mapper = mapper;
            _pdfMergerServices = pdfMergerServices;
            _commonSettingRepository = commonSettingRepository;
            _hostingEnvironment = hostingEnvironment;
            _orderHistory = orderHistory;
            _dBProcedureRepository = dBProcedureRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _settingsRepository = settingsRepository;
            _moduleAttachmentFileRepository = moduleAttachmentFileRepository;
            _inspectionRepository = inspectionRepository;
            _packingListItemRepository = packingListItemRepository;
            _orderEquipmentRentalRepo = orderEquipmentRentalRepo;

            _mailServices = mailServices;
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
        [Route("rest_orders/{id}")]
        public async Task<ActionResult<List<RestOrderModel>>> GetRestOrders(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int id)
        {
            try
            {
                var restOrderDetails = await dBProcedureRepository.GetRestOrderDetails(id);
                return Ok(restOrderDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving rest orders: {ex.Message}");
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
                    await _dBRepository.Update(obj, true);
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
            orderPaginationResult.total = 0;

            var orderList = orderPaginationResult.items.ToList();
            var currencies = await _currencyRepository.GetAll();
            var currenciesList = await _currencyListRepository.GetAll();
            foreach (var item in orderList)
            {
                var currency = currenciesList.FirstOrDefault(x => x.Id == (item.InvoiceCurrencyId ?? 0));
                item.Currency = currency != null ? currency.Name : "";

                var exchangeRate = item.InvoiceCurrencyId != null ? _orderServices.GetExchangeRate(item.InvoiceCurrencyId ?? 0, currencies) : 1;
                item.Total_ExVAT_NOK = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, item.Total_Ex_Vat ?? 0);
                item.Total_InclVAT_NOK = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, item.Total_Incl_Vat ?? 0);
            }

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

        private DynamicParameters constructOrderPaginationParams(OrderPaginationRequest paginationRequest)
        {

            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1; // for safety

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";
            string searchTerm = !string.IsNullOrEmpty(paginationRequest.search) ? paginationRequest.search : string.Empty;

            bool isExternalUser = _authServices.IsExternalEmployee();

            var orderListType = "all";
            if (isExternalUser)//if the user is an external user, need to do restriction from seeing all orders
            {
                orderListType = "my_order";
                // paginationRequest.OnlyMyOrders = true;
            }

            DynamicParameters parameters = new DynamicParameters();
            string responsible = string.Empty;
            if (paginationRequest.ResponsibleId != null && paginationRequest.ResponsibleId.Any())
            {
                responsible = JsonConvert.SerializeObject(paginationRequest.ResponsibleId);
            }
            parameters.Add("@responsibleid", responsible);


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

            string projectleadids = string.Empty;
            if (paginationRequest.ProjectLeadIds != null && paginationRequest.ProjectLeadIds.Any())
            {
                projectleadids = JsonConvert.SerializeObject(paginationRequest.ProjectLeadIds);
            }
            parameters.Add("@projectleadids", projectleadids);

            string ourReferenceIds = string.Empty;
            if (paginationRequest.OurReferenceIds != null && paginationRequest.OurReferenceIds.Any())
            {
                ourReferenceIds = JsonConvert.SerializeObject(paginationRequest.OurReferenceIds);
            }
            parameters.Add("@ourreferenceids", ourReferenceIds);

            // parameters.Add("@projectleadid", paginationRequest.ProjectLeadId);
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

            if (string.IsNullOrEmpty(paginationRequest.sortBy)) paginationRequest.sortBy = "number";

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

            int user_id = userId; 
            if (paginationRequest.UserId != null && paginationRequest.UserId > 0)
            {
                user_id = paginationRequest.UserId ?? 0;
                paginationRequest.OrderListType = "user";
            }
            parameters.Add("@user_id", user_id);
            
            if (!string.IsNullOrEmpty(paginationRequest.OrderListType))
            {
                orderListType = paginationRequest.OrderListType;
            }
            parameters.Add("@orderlistType", orderListType);

            parameters.Add("@canSeeOthersOrder", paginationRequest.UserCanSeeOthersOrder == true ? 1 : 0);
            parameters.Add("@canSeeUnAssigned", paginationRequest.UserCanSeeUnAssigned == true ? 1 : 0);

            // parameters.Add("@myOrderOnly", paginationRequest.OnlyMyOrders ? 1 : 0);
            // parameters.Add("@unAssignedOrderOnly", paginationRequest.OnlyUnAssignedOrders ? 1 : 0);

            parameters.Add("@havingSupplierInvoicesOnly", paginationRequest.HavingSupplierInvoicesOnly ? 1 : 0);

            parameters.Add("@equipmentid", paginationRequest.EquipmentId ?? 0);

            parameters.Add("@bookingsentconfirmation", paginationRequest.BookingSentConfirmation ?? 0);
            parameters.Add("@showInvoicedStateWithUninvoicedLinesOnly", paginationRequest.ShowInvoicedStateWithUninvoicedLinesOnly == true ? 1 : 0);
            parameters.Add("@servicecontractid", paginationRequest.ServiceContractId ?? 0);

            // LatestBookingStatus
            string latestBookingStatusIds = string.Empty;
            if (paginationRequest.LatestBookingStatus != null && paginationRequest.LatestBookingStatus.Count > 0)
            {
                latestBookingStatusIds = JsonConvert.SerializeObject(paginationRequest.LatestBookingStatus);
            }
            parameters.Add("@latestbookingstatus", latestBookingStatusIds);

            // Add cities filter using the same approach
            string citiesFilterIds = string.Empty;
            if (paginationRequest.CitiesFilter != null && paginationRequest.CitiesFilter.Any())
            {
                citiesFilterIds = JsonConvert.SerializeObject(paginationRequest.CitiesFilter);
            }
            parameters.Add("@citiesfilter", citiesFilterIds);

            parameters.Add("@enoughStockForPacking", paginationRequest.EnoughStockForPacking == true ? 1 : 0);
            parameters.Add("@customerwantservicecontract", Convert.ToInt32(paginationRequest.CustomerWantServiceContract));
            parameters.Add("@rentalinvoicetype", paginationRequest.RentalInvoiceType);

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
        public async Task<IEnumerable<UserActiveOrderPaginationModel>> GetUserActiveOrders(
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
        public async Task<IEnumerable<UserActiveOrderPaginationModel>> LiveSearchUserActiveOrders(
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

        [HttpPost]
        public async Task<ActionResult<Order>> Post(CreateOrderModel obj, int equipment_id, int building_id, string from_module,
                                                    bool isfromequipmentrental, bool isfrompartialcredit = false, int clonedorder = 0, string selectedequipments = "", bool includeEquipmentProducts = false)
        {
            var newObj = await _orderServices.CreateOrder(obj, equipment_id, building_id, from_module, isfromequipmentrental, isfrompartialcredit, clonedorder, selectedequipments, includeEquipmentProducts);

            return newObj;
        }

        [HttpPost]
        [Route("create_orders_from_equipment")]
        public async Task<IEnumerable<int>> CreateOrders(
            [FromBody] CreateOrderFromEquipmentsModel model)
        {
            var createdOrderIds = new List<int>();
            if (model != null)
            {
                if (model.CreateOneOrderPerCustomer == true)
                {
                    var orderId = await _orderServices.CreateSingleOrderFromEquipments(model);
                }
                else
                {
                    createdOrderIds = await _orderServices.CreateOrderFromEquipments(model);
                }
            }

            return createdOrderIds;
        }

        [HttpPost]
        [Route("create_store_sale")]
        public async Task<Order> CreateOrders([FromBody] Order order)
        {
            return await _orderServices.CreateStoreSaleOrder(order);
        }

        [HttpGet("get_product_with_stock/{value}")]
        public async Task<ActionResult<ProductsViewWithStock>> GetProductWithStock(string value)
        {
            return await _orderServices.GetProductView(value);
        }

        [HttpPost]
        [Route("set_order_as_fixed_price/{id}")]
        public async Task<ActionResult<bool>> SetOrderAsFixedPrice(int id, bool is_fixed_price)
        {
            var orderObj = await _dBRepository.GetById(id);
            if (orderObj != null)
            {
                orderObj.IsFixedPriceOrder = is_fixed_price;
                await _dBRepository.Update(orderObj);

                if (is_fixed_price == true)
                {
                    // mark all the products to be included in the package!
                    var allOrderOverview = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == id && x.IsFixedPriceRow != true && !(x.IsFixedPriceRow == true) && (x.Invoice_Id == null || x.Invoice_Id == 0));
                    allOrderOverview = allOrderOverview.Where(x => x.IsFixedPriceRow != true &&  (x.PackageId == null || x.PackageId == 0) && (x.MainPackageId == null || x.MainPackageId == 0));
                    var fixedPriceRows = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == id);
                    fixedPriceRows = fixedPriceRows.Where(x => x.IsFixedPriceRow == true).ToList();
                    if (allOrderOverview.Any() && fixedPriceRows.Count() == 0)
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

        [HttpPost]
        [Route("update_rental_invoice_type/{id}")]
        public async Task<ActionResult<bool>> UpdateRentalInvoiceType(int id, [FromQuery] string rentalinvoicetype)
        {
            var orderObj = await _dBRepository.GetById(id);
            if (orderObj != null)
            {
                orderObj.RentalInvoiceType = rentalinvoicetype;
                await _dBRepository.Update(orderObj);
                return Ok(true);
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
            var description = string.Empty;
            if (offerProducts.Any())
            {
                offerProducts = offerProducts.OrderBy(x => x.Order_Index).ToList();

                var productIds = offerProducts.Select(x => x.Product_Id).ToArray();
                var products = await productRepository.GetMultiple(x => productIds.Contains(x.Id));
                if (products.Any())
                {
                    foreach (var offerProduct in offerProducts)
                    {
                        var productObj = products.FirstOrDefault(x => x.Id == offerProduct.Product_Id);
                        if (productObj != null && !string.IsNullOrEmpty(productObj.StandardOfferText))
                        {
                            description += productObj.StandardOfferText;
                        }
                    }
                }
            }
            return description;
        }

        [HttpGet]
        [Route("get_overview_products_description_with_page_break/{id}")]
        public async Task<ActionResult<string>> OverviewProductsDescriptionWithPageBreak([FromServices] IDBRepository<OrderOverview> orderOverviewRepository,
                                                                            [FromServices] IDBRepository<Product> productRepository,
                                                                            int id)
        {
            var offerProducts = await orderOverviewRepository.GetMultiple(x => x.Order_Id == id);
            var description = string.Empty;
            if (offerProducts.Any())
            {
                offerProducts = offerProducts.OrderBy(x => x.Order_Index).ToList();

                var productIds = offerProducts.Select(x => x.Product_Id).ToArray();
                var products = await productRepository.GetMultiple(x => productIds.Contains(x.Id));
                if (products.Any())
                {
                    foreach (var offerProduct in offerProducts)
                    {
                        var productObj = products.FirstOrDefault(x => x.Id == offerProduct.Product_Id);
                        if (productObj != null && !string.IsNullOrEmpty(productObj.StandardOfferText))
                        {
                            description += productObj.StandardOfferText + "<div class=\"page-break\" style=\"page-break-after:always;\"><span style=\"display:none;\">&nbsp;</span></div>";
                        }
                    }
                }
            }
            return description;
        }


        [HttpGet]
        [Route("get_order_equipment_description")]
        public async Task<string> GetOrderEquipmentDescriptionContent(int order_id, int equipmentId)
        {
            var description = await _orderServices.GetOrderEquipmentDescriptionContent(order_id, equipmentId);

            return description;
        }

        [HttpGet]
        [Route("can_create_new_production_order/{order_id}")]
        public async Task<ActionResult<ProductionViaOrderModel>> IsNewPackageAddedToOrder(int order_id)
        {
            ProductionViaOrderModel orderModel = new ProductionViaOrderModel();
            var allOverviewList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            if (allOverviewList.Any())
            {
                orderModel.ProductionOrderId = allOverviewList.Max(x => x.ProductionOrderId);

                var involvedProducts = allOverviewList.Select(x => x.Product_Id).ToList();
                var productIdsList = await _productRepo.GetMultiple(x => involvedProducts.Contains(x.Id));
                var orderOverviewList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id
                    && (x.ProductionOrderId == null || x.ProductionOrderId == 0) && (x.ProductionProductId == null || x.ProductionProductId == 0));

                foreach (var item in orderOverviewList)
                {
                    var isProductionPack = isProductionPackage(item.Product_Id, productIdsList.ToList());
                    if (isProductionPack)
                    {
                        orderModel.CanCreateProduction = true;
                        return orderModel;
                    }
                }
            }

            return orderModel;
        }

        [HttpPost]
        [Route("sync_all_orders_to_cordel")]
        public bool SyncAllOrdersIntoCordel(
            [FromServices] ICordelHangfireServices cordelHangfireServices,
            [FromBody] CordelOrderSyncDate model
        )
        {
            var domain = _authServices.GetDomain();
            var userId = _authServices.GetUserId();

            Hangfire.BackgroundJob.Schedule(() => cordelHangfireServices.SyncAllOrdersTillDate(domain, model.CordelOrderSyncTillDate, userId), TimeSpan.FromSeconds(10));

            return true;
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
        [Route("create_production_order_from_sales/{order_id}/{addToExisting}/{productionId}")]
        public async Task<ActionResult<ProductionOrder>> CreateProductionOrderFromSales(int order_id, bool addToExisting, int productionId)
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
                var newObj = new ProductionOrder();
                if (addToExisting && productionId != 0)
                {
                    newObj = await _productionOrderRepository.GetById(productionId);
                }
                else
                {
                    string productionNumber = $"P{orderObj.Number}";
                    var sameOrders = await _productionOrderRepository.GetMultiple(x => x.Number.Contains(productionNumber));
                    if (sameOrders.Any() && sameOrders.Count() > 0)
                    {
                        int count = sameOrders.Count();
                        productionNumber = $"{productionNumber}_{count}";
                    }
                    ProductionOrder productionOrder = new ProductionOrder();
                    productionOrder.Number = productionNumber;
                    productionOrder.Status = Constants.ORDER_STATE_DRAFT;
                    productionOrder.Order_Date = orderObj.StartDate;
                    productionOrder.Start_Date = orderObj.StartDate;
                    productionOrder.End_Date = orderObj.EndDate;
                    productionOrder.Priority = Constants.ORDER_PRIORITY_MEDIUM;
                    productionOrder.SaleOrderId = orderObj.Id;
                    productionOrder.IsCreatedFromSaleOrder = true;
                    //sync to sharepoint
                    productionOrder = await _moduleFolderServices.SyncProductionOrder(productionOrder);
                    newObj = await _productionOrderRepository.Add(productionOrder);
                }
                // create productionproducts from sales order materials                       
                foreach (var material in orderOverviewList)
                {
                    var isProductionPack = isProductionPackage(material.Product_Id, productIdsList.ToList());
                    if (isProductionPack)
                    {
                        ProductionProduct product = new ProductionProduct();
                        product.Product_Id = material.Product_Id ?? 0;
                        product.Order_Id = newObj.Id;
                        product.Quantity = material.Qty;
                        product.Remaining_Qty = 0;
                        product = await updateWorflowRefInProductionProduct(product);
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

        private async Task<ProductionProduct> updateWorflowRefInProductionProduct(ProductionProduct productionProduct)
        {
            string states = string.Empty;
            var productObj = await _productRepo.GetSingle(x => x.Id == productionProduct.Product_Id);
            if (productObj != null && productObj.Workflow_Id != null)
            {
                var wfObj = await _workFlowRepo.GetSingle(x => x.Id == productObj.Workflow_Id);
                if (wfObj != null)
                {
                    productionProduct.Workflow_Id = wfObj.Id;
                    if (!string.IsNullOrEmpty(wfObj.States))
                    {
                        productionProduct.WorkflowStates = wfObj.States;
                    }
                }
            }

            return productionProduct;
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
                    obj.OrderDate = DateTime.Now;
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

                    obj = _orderServices.validateOrderParticipantAndResponsible(obj);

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
                            newObj.PriceFromByCustomerId = newObj.CustomerId;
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
                            newObj.PriceFromByCustomerId = newObj.CustomerId;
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
                    // await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);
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

        [HttpGet]
        [Route("get_related_tickets/{ticketId}")]
        public async Task<ActionResult<List<TicketWithOrder>>> GetRelatedTickets(int ticketId)
        {
            List<TicketWithOrder> ticketWithOrders = new List<TicketWithOrder>();
            var allRelatedOrders = await _dBRepository.GetMultiple(x => x.TicketId == ticketId);
            if (allRelatedOrders != null && allRelatedOrders.Count() > 0)
            {
                foreach (var order in allRelatedOrders)
                {
                    TicketWithOrder ticketWithOrder = new TicketWithOrder();
                    ticketWithOrder.Id = order.Id;
                    ticketWithOrder.Number = order.Number ?? 0;
                    ticketWithOrders.Add(ticketWithOrder);
                }
            }
            return ticketWithOrders;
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
                    if (model.FromResourcePlanner == true)
                    {
                        if (model.order_ids.Count > 0)
                        {
                            foreach (var orderid in model.order_ids)
                            {
                                var orderObj = await _dBRepository.GetById(orderid);
                                orderObj.IsCloned = true;
                                await _dBRepository.Update(orderObj);
                            }
                        }
                    }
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

        [HttpPut("{id}")]
        public async Task<ActionResult<Order>> Put(
            [FromServices] IDBRepository<ToDo> tasksRepository,
            int id, OrderWithBudgetEmployeeModel order, bool isfromequipmentrental,
            bool updateSettingIfCustomerChanged, bool isPriceOverwriteRequired, bool recalculatePrice)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var oldOrder = CommonHelper.Clone(obj);

                var orderObjForValidation = JsonConvert.SerializeObject(order);
                DTO_OrderSimplifiedModelWithCustomerAndInvoiceTo modelObj = JsonConvert.DeserializeObject<DTO_OrderSimplifiedModelWithCustomerAndInvoiceTo>(orderObjForValidation);

                var hasChecklistOnExisting = obj.ChecklistDefaultId != null && obj.ChecklistDefaultId > 0;
                var oldProjectId = obj.Project_Id;
                int oldCustomerId = obj.CustomerId;

                bool eventOccuresOnSpecificDay = obj.OccurOnSpecificDays ?? false;

                order.Number = obj.Number;
                order = (OrderWithBudgetEmployeeModel)_orderServices.validateOrderParticipantAndResponsible(order);

                order.Id = obj.Id;
                order.Created_On = obj.Created_On;
                order.Created_By = obj.Created_By;

                // sync to sharepoint
                if (string.IsNullOrEmpty(order.SharePoint_Id))
                {
                    order = (OrderWithBudgetEmployeeModel)await _moduleFolderServices.SyncOrderFolder(order);
                }
                // Now CoBuilder_Folder will store on server 
                if (string.IsNullOrEmpty(order.CoBuilder_Folder_SharePoint_Id))
                {
                    order = (OrderWithBudgetEmployeeModel)await _moduleFolderServices.SyncOrderCoBuilderFolder(order);
                }

                if (obj.Status != order.Status && order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                {
                    order.CompletedBy = userId;
                    order.CompletedOn = DateTime.Now;
                }

                var newObj = await _dBRepository.Update(order, true);

                if (order.OrderBudgetType == 2) // 2 = Per employee
                {
                    // Get userid of responsible and participants, and delete old users
                    List<int> budgetEmployeeUserIds = new List<int>();
                    var responsibleList = !string.IsNullOrEmpty(newObj.Responsible_Status) ? JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status) : null;
                    var participantList = !string.IsNullOrEmpty(newObj.Participant_Status) ? JsonConvert.DeserializeObject<List<OrderStateModel>>(newObj.Participant_Status) : null;
                    if (responsibleList != null && responsibleList.userid != 0) budgetEmployeeUserIds.Add((int)responsibleList.userid);
                    if (participantList != null)
                    {
                        foreach (var participantItem in participantList)
                        {
                            if (participantItem.userid != 0) budgetEmployeeUserIds.Add((int)participantItem.userid);
                        }
                    }
                    await _orderEmployeeBudgetRepository.DeleteMultiple(x => x.OrderId == order.Id && !budgetEmployeeUserIds.Contains(x.UserId));

                    if (order.Budget_Employees != null && order.Budget_Employees.Any())
                    {
                        foreach (var budgetEmployee in order.Budget_Employees)
                        {
                            OrderEmployeeBudget orderEmployeeBudget = await _orderEmployeeBudgetRepository.GetSingle(x => x.OrderId == order.Id && x.UserId == budgetEmployee.UserId);

                            if (orderEmployeeBudget == null)
                            {
                                budgetEmployee.OrderId = order.Id;
                                await _orderEmployeeBudgetRepository.Add(budgetEmployee);
                            }
                            else
                            {
                                orderEmployeeBudget.HoursEstimation = budgetEmployee.HoursEstimation;
                                orderEmployeeBudget.HoursNotifyPercentage = budgetEmployee.HoursNotifyPercentage;
                                orderEmployeeBudget.SumEstimation = budgetEmployee.SumEstimation;
                                orderEmployeeBudget.SumNotifyPercentage = budgetEmployee.SumNotifyPercentage;
                                orderEmployeeBudget.DoNotPermitToAdd = budgetEmployee.DoNotPermitToAdd;
                                await _orderEmployeeBudgetRepository.Update(orderEmployeeBudget);
                            }
                        }
                    }
                }

                if (!hasChecklistOnExisting)
                {
                    // create default checklists
                    await Task.Run(() => _orderServices.CreateDefaultChecklistsForOrders(new List<Order> { newObj }));
                }

                newObj.Updated_On = DateTime.Now;
                newObj.Updated_By = userId;

                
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
                }

                //check for response/participant status and set status to completed
                var systemObj = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool orderStatusFollowsResponsibleStatus = systemObj != null && systemObj.OrderStatusFollowsResponsibleStatus == true;

                newObj = await udpateMainStatusByParticipantOrResponsible(oldOrder, newObj, orderStatusFollowsResponsibleStatus);

                if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                {
                    newObj.UserWhoChangedToControlled = userId;
                }

                // when project is updated, we have to remove the isMainOrderFlag
                if (oldProjectId != null && (newObj.Project_Id == null || newObj.Project_Id != oldProjectId))
                {
                    newObj.IsMainOrder = false;
                }

                newObj.Description = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(newObj.Description);
                newObj.Tasks_Performed = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(newObj.Tasks_Performed);
                newObj.Internal_Comments = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(newObj.Internal_Comments);

                var updatedObj = await _dBRepository.Update(newObj);

                var newObjClone = CommonHelper.Clone(updatedObj);

                // send order status to project leader
                await _orderServices.SendOrderStatusToProjectLeader(obj, updatedObj);
                await _orderServices.SendOrderNotificationToResponsibleOrParticipant(obj, updatedObj);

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
                // Determine source customer based on OrderEarningAndDiscountAndSaleTypeFrom from frontend
                if (isPriceOverwriteRequired)
                {
                    if (newObj.OrderEarningAndDiscountAndSaleTypeFrom == Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER)
                    {
                        newObj = await updatePriceSettingForSelectedCustomer(newObj, newObj.InvoiceTo);
                    }
                    else
                    {
                        newObj = await updatePriceSettingForSelectedCustomer(newObj, newObj.CustomerId);
                    }
                }
                else if (oldCustomerId != newObj.CustomerId && updateSettingIfCustomerChanged)
                {
                    int customerOrInvoiceToId = newObj.CustomerId;
                    if (newObj.InvoiceTo != 0)
                    {
                        customerOrInvoiceToId = newObj.InvoiceTo;
                        newObj.OrderEarningAndDiscountAndSaleTypeFrom = Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER;
                    }
                    else
                    {
                        newObj.OrderEarningAndDiscountAndSaleTypeFrom = Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_CUSTOMER;
                    }
                    newObj = await updatePriceSettingForSelectedCustomer(newObj, customerOrInvoiceToId);
                }

                //if (oldOrder.Bank_Guarantee_Date != newObjClone.Bank_Guarantee_Date)
                //{
                //    var dbName = _authServices.GetDbName();
                //    await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObjClone.Id);
                //}

                await _orderServices.SendOrderNotificationFromSmsSetting(newObj, Constants.SMS_SETTING_NOTIFY_AT_ORDER_DATE_TIME_CHANGE, oldOrder);

                // sync order in outlook calendar
                await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(newObj));

                if (recalculatePrice)
                {
                    await recalcuateOverviewPrices(newObj.Id, newObj.PriceFromByCustomerId ?? 0);
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task recalcuateOverviewPrices(int orderId, int customerId)
        {
            var customerObj = await _customerRepository.GetById(customerId);
            if (customerObj != null && customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
            {
                var currencyObj = new Dictionary<string, object>();
                currencyObj.Add("invoicecurrencyid", customerObj.CurrencyId);
                await _orderOverviewServices.DoCurrencyRecalculation(orderId, currencyObj);
            }

            // recalculate vat!
            await _orderOverviewServices.DoVatReCalculation(orderId, null);
        }

        private async Task<Order> updateResponsible(int orderId, int userId)
        {
            var orderObj = await _dBRepository.GetById(orderId);
            if (orderObj == null) return null;

            // Quick exit if nothing to change
            if (orderObj.Responsible_Id == userId)
            {
                if (!string.IsNullOrEmpty(orderObj.Responsible_Status))
                {
                    try
                    {
                        var existing = JsonConvert.DeserializeObject<OrderStateModel>(orderObj.Responsible_Status);
                        if (existing != null && existing.userid == userId) return orderObj;
                    }
                    catch
                    {
                        // fall through to rebuild status if deserialization fails
                    }
                }
            }

            orderObj.Responsible_Id = userId;

            OrderStateModel responsibleState = null;
            if (!string.IsNullOrEmpty(orderObj.Responsible_Status))
            {
                try
                {
                    responsibleState = JsonConvert.DeserializeObject<OrderStateModel>(orderObj.Responsible_Status);
                }
                catch
                {
                    responsibleState = null;
                }
            }

            if (responsibleState == null)
            {
                responsibleState = new OrderStateModel
                {
                    userid = userId,
                    state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING
                };
            }
            else
            {
                // update userid and ensure state is meaningful
                if (responsibleState.userid != userId) responsibleState.userid = userId;
                if (responsibleState.state == 0 || responsibleState.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                {
                    responsibleState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                }
            }

            orderObj.Responsible_Status = JsonConvert.SerializeObject(responsibleState);

            return orderObj;
        }

        private async Task<Order> updateParticipant(int orderId, int userId)
        {
            var orderObj = await _dBRepository.GetById(orderId);
            if (orderObj == null) return null;

            // Participants list
            var currentOrderParticipants = new List<int>();
            if (!string.IsNullOrEmpty(orderObj.Participant))
            {
                try
                {
                    currentOrderParticipants = JsonConvert.DeserializeObject<List<int>>(orderObj.Participant) ?? new List<int>();
                }
                catch
                {
                    currentOrderParticipants = new List<int>();
                }
            }

            var participantsChanged = false;
            if (!currentOrderParticipants.Contains(userId))
            {
                currentOrderParticipants.Add(userId);
                orderObj.Participant = JsonConvert.SerializeObject(currentOrderParticipants);
                participantsChanged = true;
            }

            // Participant statuses (list)
            var participantStatusList = new List<OrderStateModel>();
            if (!string.IsNullOrEmpty(orderObj.Participant_Status))
            {
                try
                {
                    participantStatusList = JsonConvert.DeserializeObject<List<OrderStateModel>>(orderObj.Participant_Status) ?? new List<OrderStateModel>();
                }
                catch
                {
                    participantStatusList = new List<OrderStateModel>();
                }
            }

            var existingState = participantStatusList.FirstOrDefault(x => x.userid == userId);
            if (existingState == null)
            {
                participantStatusList.Add(new OrderStateModel { state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING, userid = userId });
                participantsChanged = true;
            }
            else
            {
                if (existingState.state == 0 || existingState.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                {
                    existingState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    participantsChanged = true;
                }
            }

            // Deduplicate by userid just in case
            participantStatusList = participantStatusList
                .GroupBy(x => x.userid)
                .Select(g => g.First())
                .ToList();

            if (participantsChanged || string.IsNullOrEmpty(orderObj.Participant_Status))
            {
                orderObj.Participant_Status = JsonConvert.SerializeObject(participantStatusList);
            }

            return orderObj;
        }

        private async Task<Order> updatePriceSettingForSelectedCustomer(Order newObj, int customerId)
        {
            var customerObj = await _customerRepository.GetById(customerId);
            if (customerObj != null)
            {
                newObj.HasFixedPrice = customerObj.HasFixedPrice;
                newObj.IsHourlyBased = customerObj.IsHourlyBased;
                newObj.PriceFromByCustomerId = customerId;
                newObj = await _dBRepository.Update(newObj);
            }
            // This will remove the existing prices from Order and add new!
            await _orderServices.CloneEarningAndDiscountsFromCustomer(newObj.Id, customerId, true);
            await _orderServices.CloneFixedPricingFromCustomerIntoOrder(newObj.Id, customerId, true);
            return newObj;
        }

        private async Task<Order> udpateMainStatusByParticipantOrResponsible(Order oldOrder, Order newObj, bool orderStatusFollowsResponsibleStatus)
        {
            oldOrder = _orderServices.validateOrderParticipantAndResponsible(oldOrder);
            newObj = _orderServices.validateOrderParticipantAndResponsible(newObj);

            var responisbleOrParicipantModified = _orderServices.CheckIsResponsibleOrParticipantModified(oldOrder, newObj);
            var responisbleModified = _orderServices.IsResponsibleStatusModified(oldOrder.Responsible_Status, newObj.Responsible_Status);

            var responsibleStatus = !string.IsNullOrEmpty(newObj.Responsible_Status) ? JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status) : null;
            var participantStatus = !string.IsNullOrEmpty(newObj.Participant_Status) ? JsonConvert.DeserializeObject<List<OrderStateModel>>(newObj.Participant_Status) : null;

            //check for response/participant status and set status to completed
            if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_ON_GOING && responisbleOrParicipantModified)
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
            if (responsibleStatus != null && responsibleStatus.userid != 0 && responsibleStatus.state != 0 && orderStatusFollowsResponsibleStatus && responisbleModified)
            {
                newObj.Status = responsibleStatus.state;
            }

            newObj = await _dBRepository.Update(newObj);

            return newObj;
        }

        [HttpPut]
        [Route("update_specific_properties/{id}")]
        public async Task<ActionResult<Order>> UpdateSpecific(
            [FromServices] IModuleFolderServices sharePointFolderServices,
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

                if (parameters.ContainsKey(nameof(Order.Responsible_Id).ToLower()))
                {
                    var responsibleId = CommonHelper.ParseStringToInt(parameters[nameof(Order.Responsible_Id).ToLower()].ToString());
                    var respOrderObj = await updateResponsible(id, responsibleId);
                    if (respOrderObj != null)
                    {
                        parameters.Add("Responsible_Status", respOrderObj.Responsible_Status);
                    }
                }

                if (parameters.ContainsKey(nameof(Order.Participant).ToLower()))
                {
                    var participantId = CommonHelper.ParseStringToInt(parameters[nameof(Order.Participant).ToLower()].ToString());
                    var respOrderObj = await updateParticipant(id, participantId);
                    if (respOrderObj != null)
                    {
                        parameters[nameof(Order.Participant).ToLower()] = respOrderObj.Participant;
                        parameters.Add("Participant_Status", respOrderObj.Participant_Status);
                    }
                }

                var newObj = await _dBRepository.Update(obj, parameters);

                // Start: Update status -> code from Order.HttpPut.{id}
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
                }
                var systemObj = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool orderStatusFollowsResponsibleStatus = systemObj != null && systemObj.OrderStatusFollowsResponsibleStatus == true;
                newObj = await udpateMainStatusByParticipantOrResponsible(obj, newObj, orderStatusFollowsResponsibleStatus);
                // End: Update status -> code from Order.HttpPut.{id}

                newObj.Updated_By = _authServices.GetUserId();
                newObj.Updated_On = DateTime.Now;
                //sync to sharepoint
                newObj = await sharePointFolderServices.SyncOrderFolder(newObj);
                newObj = await _dBRepository.Update(newObj);
                await _orderServices.SyncOrderResourcePlannings(newObj);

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

        [HttpPost]
        [Route("update_status/{id}")]
        public async Task<ActionResult<Order>> UpdateStatus(int id, int status)
        {
            var order = await _dBRepository.GetById(id);
            if (order != null)
            {
                //check for response/participant status and set status to completed
                var systemObj = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool orderStatusFollowsResponsibleStatus = systemObj != null && systemObj.OrderStatusFollowsResponsibleStatus == true;
                var newObj = await updateOrderStatus(order, status, orderStatusFollowsResponsibleStatus);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_update_status")]
        public async Task<ActionResult<bool>> BulkUpdateStatus(
            [FromBody] List<int> ids, int status)
        {
            if (ids != null && ids.Count > 0)
            {
                var orders = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                if (orders != null && orders.Any())
                {
                    var systemObj = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                    bool orderStatusFollowsResponsibleStatus = systemObj != null && systemObj.OrderStatusFollowsResponsibleStatus == true;
                    foreach (var order in orders)
                    {
                        var newObj = await updateOrderStatus(order, status, orderStatusFollowsResponsibleStatus);
                    }
                }
            }
            return true;
        }


        [HttpPost]
        [Route("sync_order_to_lakks_visma/{id}")]
        public async Task<ActionResult<Order>> SyncOrderToLakksVisma(int id)
        {
            var order = await _dBRepository.GetById(id);
            if (order != null)
            {
                order = await _syncForIntegrations.On_OrderCreate(order, true);
                return order;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("check_order_customer_and_related_changes")]
        public async Task<ActionResult<OrderComparisonResult>> CheckOrderCustomerAndRelatedChanges(
            [FromBody] OrderComparisonRequestModel request)
        {
            if (request != null && request.OrderId > 0 && request.OldCustomerId > 0 && request.NewCustomerId > 0)
            {
                var result = await _orderServices.CheckOrderCustomerAndRelatedChanges(request);
                return result;
            }
            return new OrderComparisonResult();
        }

        [HttpPost]
        [Route("update_mystatus/{id}")]
        public async Task<ActionResult<Order>> UpdateMyStatus(
            int id, string type, int userid, int status)
        {
            var order = await _dBRepository.GetById(id);
            if (order != null)
            {
                var oldOrder = CommonHelper.Clone(order);
                var responsibleStatus = !string.IsNullOrEmpty(order.Responsible_Status) ? JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status) : null;
                var participantStatus = !string.IsNullOrEmpty(order.Participant_Status) ? JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status) : null;

                if (type == "participant" && participantStatus != null)
                {
                    foreach (var orderState in participantStatus)
                    {
                        if (orderState.userid == userid)
                        {
                            orderState.state = status;
                        }
                    }
                    order.Participant_Status = JsonConvert.SerializeObject(participantStatus);
                    order = _orderServices.validateOrderParticipantAndResponsible(order);
                    order = await _dBRepository.Update(order);
                }

                if (type == "responsible" && responsibleStatus != null)
                {
                    if (responsibleStatus.userid == userid)
                    {
                        responsibleStatus.state = status;
                        order.Responsible_Id = userid;
                        order.Responsible_Status = JsonConvert.SerializeObject(responsibleStatus);
                    }
                    order = _orderServices.validateOrderParticipantAndResponsible(order);
                    order = await _dBRepository.Update(order);
                    //newObj = await updateOrderStatus(order, status, systemObj);
                }
                //check for response/participant status and set status to completed
                var systemObj = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool orderStatusFollowsResponsibleStatus = systemObj != null && systemObj.OrderStatusFollowsResponsibleStatus == true;
                order = await udpateMainStatusByParticipantOrResponsible(oldOrder, order, orderStatusFollowsResponsibleStatus);

                return order;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<Order> updateOrderStatus(Order order, int status, bool orderStatusFollowsResponsibleStatus)
        {
            if (order != null)
            {
                var oldOrder = CommonHelper.Clone(order);
                order.Status = status;

                order = _orderServices.validateOrderParticipantAndResponsible(order);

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

                newObj = await udpateMainStatusByParticipantOrResponsible(oldOrder, newObj, orderStatusFollowsResponsibleStatus);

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

            return order;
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
            await Task.Run(() => _orderServices.SendOrderNotificationToResponsibleOrParticipant(null, newObj));

            //auto add products
            await _orderOverviewServices.AutoAddProductsToOrderOnCreation(newObj, null, copySubModuleRecordsSelect.set_cost_as_zero == true);

            //add history
            await _orderServices.AddHistory(newObj, "Created from offer");

            await _orderServices.SendOrderNotificationFromSmsSetting(newObj, Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION);

            // sync order in outlook calendar
            await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(newObj));

            var dbName = _authServices.GetDbName();
            // await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);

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


                        foreach (var orderOverview in orderOverviews)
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
            [FromServices] IDBRepository<OrderIntegrationReference> orderIntegrationReferenceRepo,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await deleteOrderAndItsRelaltedRecords(obj);
                //var orderHasInvoices = await checkIfOrderHasInvoice(obj);
                //if (orderHasInvoices)
                //{
                //    throw new Exception("Order has invoices and cannot be deleted!");
                //}

                // await _dBRepository.Delete(obj, true);

                // Delete from OrderPaginationView table
                // await dBProcedureRepository.DeleteOrderFromPaginationView(obj.Id);

                //delete all orderlines
                // await _orderOverviewRepository.DeleteMultiple(x => x.Order_Id == obj.Id);

                // await _syncForIntegrations.On_OrderDelete(obj);

                //delete relation
                // await _orderEquipmentsRepository.DeleteMultiple(x => x.Order_Id == obj.Id);
                // await _orderBuildingsRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                // sync order in outlook calendar
                // await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(obj, true));

                //delete the rentals
                //var rentalEquipments = await _orderEquipmentRentalRepo.GetMultiple(x => x.OrderId == obj.Id);
                //foreach (var item in rentalEquipments)
                //{
                //    await _orderRentalEquipmentProductRepo.DeleteMultiple(x => x.RentalId == item.Id);
                //    await _orderRentalApprovalRepo.DeleteMultiple(x => x.OrderRentalEquipmentId == item.Id);

                //    await _orderEquipmentRentalRepo.Delete(item);
                //}
                
                //if(obj.Number != null && obj.Number != 0)
                //{
                //    //delete the integration references
                //    await _orderIntegrationReferenceRepo.DeleteMultiple(x => x.OrderNumber == obj.Number);
                //}

                ////delete the rentals
                //var parentOffers = await _offerRepo.GetMultiple(x => x.ChildOrderId == obj.Id);
                //foreach (var parentOffer in parentOffers)
                //{
                //   parentOffer.ChildOrderId = null;
                //    await _offerRepo.Update(parentOffer);  
                //}

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task deleteOrderAndItsRelaltedRecords(Order obj)
        {
            var orderHasInvoices = await checkIfOrderHasInvoice(obj);
            if (orderHasInvoices)
            {
                throw new Exception($"Order {obj.Number}, has invoices and cannot be deleted!");
            }

            await _syncForIntegrations.On_OrderDelete(obj);

            await _dBRepository.Delete(obj, true);
            
            //delete relation
            await _orderEquipmentsRepository.DeleteMultiple(x => x.Order_Id == obj.Id);

            await _orderBuildingsRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

            await _dBProcedureRepository.DeleteOrderFromPaginationView(obj.Id);

            //delete all orderlines
            await _orderOverviewRepository.DeleteMultiple(x => x.Order_Id == obj.Id);

            //delete the rentals
            var rentalEquipments = await _orderEquipmentRentalRepo.GetMultiple(x => x.OrderId == obj.Id);
            foreach (var item in rentalEquipments)
            {
                await _orderRentalEquipmentProductRepo.DeleteMultiple(x => x.RentalId == item.Id);
                await _orderRentalApprovalRepo.DeleteMultiple(x => x.OrderRentalEquipmentId == item.Id);

                await _orderEquipmentRentalRepo.Delete(item);
            }

            if (obj.Number != null && obj.Number != 0)
            {
                //delete the integration references
                await _orderIntegrationReferenceRepo.DeleteMultiple(x => x.OrderNumber == obj.Number);
            }

            //delete the rentals
            var parentOffers = await _offerRepo.GetMultiple(x => x.ChildOrderId == obj.Id);
            foreach (var parentOffer in parentOffers)
            {
                parentOffer.ChildOrderId = null;
                await _offerRepo.Update(parentOffer);
            }

            // sync order in outlook calendar
            await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(obj, true));
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IDBRepository<OrderIntegrationReference> orderIntegrationReferenceRepo,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await deleteOrderAndItsRelaltedRecords(obj);

                    //var orderHasInvoices = await checkIfOrderHasInvoice(obj);
                    //if (orderHasInvoices)
                    //{
                    //    throw new Exception($"Order {obj.Number}, has invoices and cannot be deleted!");
                    //}

                    //delete relation
                    // await _orderEquipmentsRepository.DeleteMultiple(x => x.Order_Id == obj.Id);

                    // await _orderBuildingsRepo.DeleteMultiple(x => x.Order_Id == obj.Id);

                    // await _syncForIntegrations.On_OrderDelete(obj);

                    // await _dBRepository.Delete(obj, true);

                    // await dBProcedureRepository.DeleteOrderFromPaginationView(obj.Id);

                    //delete all orderlines
                    // await _orderOverviewRepository.DeleteMultiple(x => x.Order_Id == obj.Id);

                    // sync order in outlook calendar
                    // await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(obj, true));

                    //delete the rentals
                    //var rentalEquipments = await _orderEquipmentRentalRepo.GetMultiple(x => x.OrderId == obj.Id);
                    //foreach (var item in rentalEquipments)
                    //{
                    //    await _orderRentalEquipmentProductRepo.DeleteMultiple(x => x.RentalId == item.Id);
                    //    await _orderRentalApprovalRepo.DeleteMultiple(x => x.OrderRentalEquipmentId == item.Id);

                    //    await _orderEquipmentRentalRepo.Delete(item);
                    //}

                    //if(obj.Number != null && obj.Number != 0)
                    //{
                    //    //delete the integration references
                    //    await _orderIntegrationReferenceRepo.DeleteMultiple(x => x.OrderNumber == obj.Number);
                    //}

                    ////delete the rentals
                    //var parentOffers = await _offerRepo.GetMultiple(x => x.ChildOrderId == obj.Id);
                    //foreach (var parentOffer in parentOffers)
                    //{
                    //    parentOffer.ChildOrderId = null;
                    //    await _offerRepo.Update(parentOffer);
                    //}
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
            if (invoices != null && invoices.Any())
            {
                return true;
            }

            return false;
        }

        private async Task<bool> checkIfOrderHasSubItems(List<int> orderIds)
        {
            var orderMaterials = await _orderOverviewRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
            if (orderMaterials != null && orderMaterials.Any()) return true;

            var hours = await _hoursRepository.GetMultiple(x => x.Order_Id != null && x.Order_Id > 0 && orderIds.Contains(x.Order_Id ?? 0));
            if (hours != null && hours.Any()) return true;

            var invoices = await _invoicesRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
            if (invoices != null && invoices.Any()) return true;

            return false;
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> Export(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IOrderServices orderServices,
            OrderPaginationRequest paginationRequest)
        {

            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;

            var parameters = constructOrderPaginationParams(paginationRequest);

            var orders = await dBProcedureRepository.PaginateOrders(parameters, false);

            var orderList = orders.ToList();
            var currencies = await _currencyRepository.GetAll();
            var currenciesList = await _currencyListRepository.GetAll();
            foreach (var item in orderList)
            {
                var currency = currenciesList.FirstOrDefault(x => x.Id == (item.InvoiceCurrencyId ?? 0));
                item.Currency = currency != null ? currency.Name : "";

                var exchangeRate = item.InvoiceCurrencyId != null ? _orderServices.GetExchangeRate(item.InvoiceCurrencyId ?? 0, currencies) : 1;
                item.Total_ExVAT_NOK = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, item.Total_Ex_Vat ?? 0);
                item.Total_InclVAT_NOK = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, item.Total_Incl_Vat ?? 0);
                item.Total_Cost_NOK = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, item.Total_Cost ?? 0);
            }

            var filePath = await orderServices.ExportOrdersAsXlsx(orderList, _authServices.GetSystemLang());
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
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
        [Route("modify_overview_from_checklist/{orderchecklist_id}/{orderId}")]
        public async Task ModifyOrderOverviewFromChecklist([FromServices] IOrderOverviewServices orderOverviewServices,
            int orderId,
            int orderchecklist_id,
            List<ChecklistOrderOverviewModel> models)
        {
            await orderOverviewServices.ModifyOrderOverviewRowsFromChecklist(orderId, orderchecklist_id, models);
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
            var reportFile = await _orderServices.GenerateReportExcel("Rapport_Ordreoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, filter.Columns);
            return Path.GetFileName(reportFile);
        }


        [HttpPost]
        [Route("pdf_share/{order_id}")]
        public async Task<ActionResult<bool>> Share(
            [FromServices] IMailShareHangfireServices mailShareHangfireServices,
             [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromBody] ShareAttachment share, int order_id)
        {
            var getOrder = await _dBRepository.GetById(order_id);
            if (getOrder == null)
            {
                return NotFound();
            }
            // If not already folder created
            getOrder = await _moduleFolderServices.SyncOrderFolder(getOrder);
            getOrder = await _dBRepository.Update(getOrder);


            var dbName = _authServices.GetDbName();
            var userId = _authServices.GetUserId();
            var lang = _authServices.GetSystemLang();
            var webRootPath = _hostingEnvironment.WebRootPath;
            bool include_checklists = share.ReportType == 3;
            bool separatePdfPerEquipment = (bool)share.SeparatePdfPerEquipment;

            var model = new HtmlContentModel()
            {
                Content = share.Content,
                FileName = share.FileName,
                ReportType = share.ReportType
            };

            //calling this to do the mail sending validation
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            var result = await mailShareHangfireServices.ConstructSendOrderConfirmationInMail(dbName, userId, lang, order_id, model, webRootPath, include_checklists, false, separatePdfPerEquipment, share);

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
            var mailId = _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, 
                                                    attachments, true, (int)ModuleIdConstants.ORDER, shareReportModel.Order_Id ?? 0);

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
                getTransferCount = await warehouseOrder.GetTotalCount(x => x.Type == Constants.ORDER_TYPE_TRANSFER && (x.Status != Constants.ORDER_STATE_RECEIVED) && myWarehouseIds.Contains(x.WarehouseId) && myWarehouseIds.Contains(x.DestinationWarehouseId ?? 0));
                getAdjustmentCount = await warehouseOrder.GetTotalCount(x => x.Type == Constants.ORDER_TYPE_ADJUSTMENT && (x.Status != Constants.ORDER_STATE_RECEIVED) && myWarehouseIds.Contains(x.WarehouseId));
                getOrderCount = await _dBRepository.GetTotalCount(x => x.Status != Constants.CUSTOMER_ORDER_STATUS_INVOICED && x.StoreSales != true);
                getStoreSaleCount = await _dBRepository.GetTotalCount(x => x.Status != Constants.CUSTOMER_ORDER_STATUS_INVOICED && x.StoreSales == true);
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

        [HttpGet]
        [Route("get_tabs_count/{order_id}")]
        public async Task<OrderTabsCountModel> GetOrderTabsCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int order_id)
        {
            return await dBProcedureRepository.GetOrderTabsCount(order_id);
        }

        [HttpGet("get_order_by_number/{number}")]
        public async Task<ActionResult<Order>> GetOrderByNumber(int number)
        {
            var getObj = await _dBRepository.GetSingle(x => x.Status != Constants.CUSTOMER_ORDER_STATUS_INVOICED && x.Number == number);
            if (getObj != null) return getObj;
            return null;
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
                            smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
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

        [HttpPost]
        [Route("print_labels/{id}/{type}")]
        public async Task<ActionResult<string>> PrintLabels(
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepository,
            [FromServices] IDBRepository<SystemConfiguration_V2> systemConfig2Repository,
            [FromServices] IAdminDBRepository<Tenant> tenantsRepository,
            int id, string type)
        {
            var orderObj = await _dBRepository.GetById(id);
            if (orderObj != null)
            {
                string tenantName = string.Empty;
                var tenantObj = await tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
                if (tenantObj != null)
                {
                    tenantName = tenantObj.Name;
                }
                string labelForImage = "ImageForLabelGeneration";
                var list = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == id);
                var systemConfig2 = await systemConfig2Repository.GetSingle(x => x.KeyName == labelForImage);
                var orderMaterials = list.ToList();
                if (type == Constants.MATERIAL_HOSE_LABEL)
                {
                    orderMaterials = orderMaterials.Where(x => !string.IsNullOrEmpty(x.GeneratedCode)).ToList();
                }
                var customer = await _customerRepository.GetSingle(x => x.Id == orderObj.CustomerId);
                if (customer != null)
                {
                    var address = await customerAddressRepository.GetSingle(x => x.Customer_Id == orderObj.CustomerId && x.Id == orderObj.DeliveryAddress);
                    if (address == null)
                    {
                        address = await customerAddressRepository.GetSingle(x => x.Customer_Id == customer.Id && x.Type != null && x.Type == Constants.CUSTOMER_POSTAL_ADDRESS);
                    }
                    var materials = new List<OrderOverview>();
                    double iter = (orderMaterials.Count / 50.0);
                    var getFractionCount = Math.Ceiling(iter);

                    var dbName = _authServices.GetDbName();
                    var tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    string orderFolder = tempPath + $"{dbName}_Labels_{orderObj.Number}/";

                    //delete the older files
                    CommonHelper.DeleteTempFiles(orderFolder, DateTime.Now, null, _authServices.GetDomain());
                    var firstFile = string.Empty;
                    for (int i = 0; i < getFractionCount; i++)
                    {
                        materials = orderMaterials.Skip(i * 50).Take(50).ToList();
                        var getContent = string.Empty;
                        if (type == Constants.MATERIAL_HOSE_LABEL)
                        {
                            getContent = constuctContentForHosePDF(orderObj, materials, tenantName);
                        }
                        else
                        {
                            getContent = await ConstuctContentForPDF(address, materials, customer, orderObj, systemConfig2);
                        }
                        if (i == 0)
                        {
                            firstFile = GeneratePintLabel(orderFolder, getContent, i + 1, type);
                        }
                        else
                        {
                            GeneratePintLabel(orderFolder, getContent, i + 1, type);
                        }
                    }
                    var fileName = $"labels_{orderObj.Number}.pdf";
                    var getFile = _pdfMergerServices.MergeDocuments(orderFolder, fileName, _authServices.GetDomain());
                    return Path.GetFileName(getFile);
                }

            }
            throw new Exception("Unable to create! Either the order or the customer is not found.");
        }

        [HttpGet]
        [Route("get_module_attachments")]
        public async Task<List<ModuleAttachments>> GetModuleAttachments(int recordId)
        {
            List<ModuleAttachments> moduleAttachments = new List<ModuleAttachments>();
            var _datas = await _moduleAttachmentFileRepository.GetMultiple(x => x.Record_Id == recordId && x.Module_Id == (int)ModuleIdConstants.ORDER);
            var _data = _datas.OrderBy(x => x.Position);
            foreach (var item in _data)
            {
                moduleAttachments.Add(new ModuleAttachments
                {
                    FileId = item.FilePath,
                    FileName = item.FileName,
                    Position = item.Position ?? 0,
                    Source = item.Storage_Types == 3 ? "image" : "document"
                });
            }
            return moduleAttachments;
        }

        [HttpPost]
        [Route("save_module_attachments")]
        public async Task<ActionResult<List<ModuleAttachmentFile>>> InvoiceAttachmentsFiles(ModuleAttachmentsRequest request)
        {
            var attachments = new List<ModuleAttachmentFile>();
            try
            {
                if (request.Attachments != null)
                {
                    await _moduleAttachmentFileRepository.DeleteMultiple(x => x.Record_Id == request.RecordId);
                    int _position = 0;
                    foreach (var item in request.Attachments)
                    {
                        var newObj = await _moduleAttachmentFileRepository.Add(new ModuleAttachmentFile
                        {
                            FileName = item.FileName,
                            FilePath = item.FileId, // sharepoint - sharepoit id, azure - file path
                            Module_Id = (int)ModuleIdConstants.ORDER,
                            Record_Id = request.RecordId,
                            Position = _position,
                            Storage_Types = item.Source == "image" ? 3 : 0
                        });
                        attachments.Add(newObj);
                        _position = _position + 1;
                    }
                }
            }
            catch
            {
            }
            return attachments;
        }

        [HttpPost]
        [Route("update_price_from_source/{order_id}/{source}")]
        public async Task<ActionResult<bool>> UpdatePriceFromSource(int order_id, string source)
        {
            return await _orderServices.UpdatePriceFromSource(order_id, source);
        }

        [HttpPost]
        [Route("send_the_offer")]
        public async Task<ActionResult<bool>> SendTheOffer(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,//need to change this
            [FromServices] IOfferServices offerServices,//need to change this
            [FromServices] IAdminDBRepository<Tenant> tenantsRepository,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigurationRepository,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IMailHistoryTrackingServices mailHistoryTrackingServices,
            OfferSendModel model)
        {
            var obj = await _dBRepository.GetById(model.OfferId);
            if (obj != null)
            {
                var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
                var partyName = commonSetting?.PartyName;

                var bodyContent = await offerServices.GetOfferMailBody(obj.Id, (model.Body ?? string.Empty), model.ForApproval, true);

                string subject = $"Vedlagt tilbud fra  {partyName}";
                if (!string.IsNullOrEmpty(model.Subject))
                {
                    subject = model.Subject;
                }

                var attachments = new List<AttachmentModel>();
                string pdfPath = await GeneratePdfWithContent(obj, model.HtmlContent);
                AttachmentModel attachmentModel = new AttachmentModel() { OriginalFileName = Path.GetFileName(pdfPath), PhysicalPath = pdfPath };
                attachments.Add(attachmentModel);

                var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                // 20882 Get AttachmentFiles
                var tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                if (model.SharepointAttachmentIds != null && model.SharepointAttachmentIds.Any())
                {
                    foreach (var attachmentId in model.SharepointAttachmentIds)
                    {
                        var downloadDir = Path.Combine(tempPath, Guid.NewGuid().ToString());
                        try
                        {
                            var filePath = await documentManagementServices.DownloadFile(attachmentId, null, downloadDir);
                            if (System.IO.File.Exists(filePath))
                            {
                                AttachmentModel spAttachment = new AttachmentModel() { OriginalFileName = Path.GetFileName(filePath), PhysicalPath = filePath };
                                attachments.Add(spAttachment);
                            }
                        }
                        catch
                        {
                            // file might be deleted
                        }
                    }
                }

                var orderId = model.OfferId;
                var preselectedAttachments = await _documentManagementServices.GetModuleAttachmentFiles((int)ModuleIdConstants.ORDER, orderId);
                attachments.AddRange(preselectedAttachments);

                //
                /*if (model.WithInspectionChecklist)
                {
                    var equipment = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == model.OfferId);
                    var inspection = await _inspectionRepository.GetSingle(x => x.EquipmentId == equipment.Id);
                    var checklist = await _inspectionChecklistRepository.GetSingle(x => x.Inspection_Id == inspection.Id);

                }*/

                var fromUser = model.FromMailAddress;
                if (string.IsNullOrEmpty(fromUser))
                {
                    fromUser = smtpConfiguration.From;
                }

                string mailId = await _mailServices.SendMail(smtpConfiguration, fromUser, model.To, null, null, subject, bodyContent, attachments, true, (int)ModuleIdConstants.ORDER, obj.Id);

                // obj.Status = Constants.CUSTOMER_OFFER_STATUS_SENT;

                if (model.ForApproval)
                {
                    obj.IsUserActionSubmitted = null;
                }

                // upload to dms
                await uploadOfferConfirmationOnDMS(obj, pdfPath);

                await _dBRepository.Update(obj);
                //add history
                string receipents = model.To != null ? JsonConvert.SerializeObject(model.To) : null;
                await addHistory(obj, "Sent", receipents, mailId);

                //add mail history tracking
                await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.ORDER, obj.Id, fromUser, model.To, null, null, subject, bodyContent, mailId, 0);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<string> GeneratePdfWithContent(Order obj, string htmlContent)
        {
            string offerNumber = string.Empty;
            if (obj.Number != null)
            {
                offerNumber = obj.Number.ToString();
            }

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }
            /*Adding Terms content header part*/

            string offerTemplateHeaderFileName = "offerHeader.txt";
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 4)
            {
                offerTemplateHeaderFileName = "offerHeader_scanlift.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
            {
                offerTemplateHeaderFileName = "offerHeader_Andheim.txt";
            }
            var headerTemplatepath = _hostingEnvironment.WebRootPath + "/HeaderTemplates/" + offerTemplateHeaderFileName;
            string headerString = string.Empty;
            if (System.IO.File.Exists(headerTemplatepath))
            {
                headerString = System.IO.File.ReadAllText(headerTemplatepath);
            }
            if (!string.IsNullOrEmpty(headerString))
            {
                string label = string.Empty;
                string customerName = string.Empty;

                var customerObj = await _customerRepository.GetById(obj.CustomerId);
                if (customerObj != null)
                {
                    customerName = customerObj.Name;
                }
                headerString = headerString.Replace("{{customer_or_lead}}", "Kunde : ");
                headerString = headerString.Replace("{{number_label}}", "Tilbudsnummer");
                headerString = headerString.Replace("{{order_offer_number}}", offerNumber);
                headerString = headerString.Replace("{{customer_name}}", customerName);
                headerString = headerString.Replace("{{Report_Logo}}", commonSetting.Report_Logo);
            }

            string offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterPageInfo.txt";
            if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 4)
            {
                offerTemplateFooterFileName = "/OrderPDFTemplates/ConfirmationReportFooterTemplate.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
            {
                offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterForAndheim.txt";
            }
            var footerTemplateFile = _hostingEnvironment.WebRootPath + offerTemplateFooterFileName;
            var footerText = string.Empty;
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }
            if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 4)
            {
                // If Scanlift offer template then use this footer
                var generalSetting = await _settingsRepository.GetSingle(x => x.Id != 0);
                if (generalSetting == null)
                {
                    generalSetting = new CommonSetting();
                }
                footerText = footerText.Replace("{{phone}}", generalSetting.ContactTelephone);
                footerText = footerText.Replace("{{company_information}}", generalSetting.Company_Information);
                footerText = footerText.Replace("{{post_address}}", generalSetting.Post_Address);
                footerText = footerText.Replace("{{email}}", generalSetting.ContactEmail);
                footerText = footerText.Replace("{{vat}}", generalSetting.VAT);
                footerText = footerText.Replace("{{organization_number}}", generalSetting.OrganizationNumber);
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
            {
                // If Scanlift offer template then use this footer
                var generalSetting = await _settingsRepository.GetSingle(x => x.Id != 0);
                if (generalSetting == null)
                {
                    generalSetting = new CommonSetting();
                }
                footerText = footerText.Replace("{{email}}", generalSetting.ContactEmail);
                footerText = footerText.Replace("{{organization_number}}", $"{generalSetting.OrganizationNumber} {generalSetting.OrganizationNumberPostFix}");
            }

            return GenerateOfferPdfReport(htmlContent, offerNumber, headerString, footerText);
        }


        private async Task uploadOfferConfirmationOnDMS(Order offer, string pdfPath)
        {
            string sharePointOrAzurePath = offer.SharePoint_Id;
            if (string.IsNullOrEmpty(sharePointOrAzurePath) && !string.IsNullOrEmpty(offer.AzureSharePath))
            {
                sharePointOrAzurePath = offer.AzureSharePath;
            }
            if (!string.IsNullOrEmpty(sharePointOrAzurePath))
            {
                await _documentManagementServices.UploadFile(sharePointOrAzurePath, pdfPath, new Dictionary<string, object>());
            }
        }

        private async Task addHistory(Order obj, string comments = null, string receipents = null, string mailId = null)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.OrderId = obj.Id;
            orderHistory.Status = obj.Status;
            orderHistory.UpdatedOn = DateTime.Now;
            orderHistory.UpdatedBy = _authServices.GetUserId();
            if (!string.IsNullOrEmpty(receipents))
            {
                orderHistory.Recipients = receipents;
            }

            if (!string.IsNullOrEmpty(comments))
            {
                orderHistory.Comments = comments;
            }
            else
            {
                orderHistory.Comments = "Updated";
            }
            orderHistory.MailId = mailId;
            await _orderHistory.Add(orderHistory);
        }

        private string GenerateOfferPdfReport(string content, string offerNumber, string headerString = "", string footerHtml = "")//, CommonSetting commonSetting
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string fileName = $"Tilbud_{offerNumber}.pdf";
            string filePath = tempDir + fileName;

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageHeaderHtml = headerString,
                PageFooterHtml = footerHtml
            });

            return filePath;
        }


        #region Privatemethods

        private async Task<int> getNumber()
        {
            var allRecords = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var systemConfig = (await _systemConfigRepository.GetAll()).FirstOrDefault();
            return OrderHelper.GetNextOrderNumber(allRecords, _authServices.GetDomain(), systemConfig);
        }

        private string GeneratePdfReport(string content, bool isLandscape, string fileName = null, bool canDecode = true)
        {
            isLandscape = true;
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
            [FromServices] IMailServices mailServices,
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
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());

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

                        await mailServices.SendMail(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, currentAttachments, false, (int)ModuleIdConstants.ORDER, order_id);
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

        private async Task<string> ConstuctContentForPDF(CustomerAddress address,
            List<OrderOverview> orderMaterials, Customer customer, Order orderObj, SystemConfiguration_V2 systemConfig2)
        {

            var overviewIds = orderMaterials.Select(x => x.Id).ToList();
            var allPackedProducts = await _packingListItemRepository.GetMultiple(x => overviewIds.Contains(x.OrderOverviewId));

            string addressFirstLine = string.Empty;
            string addressSecondLine = string.Empty;
            if (address != null)
            {
                addressFirstLine = $"{address.Address1 ?? string.Empty} {address.Address2 ?? string.Empty}";
                addressSecondLine = $"{address.PostCode ?? string.Empty} {address.City ?? string.Empty} {address.Country ?? string.Empty}";
            }

            string cmds = "^XA";
            cmds += "^CI28";
            cmds += "^FO450,75";
            if (systemConfig2 != null)
            {
                cmds += systemConfig2.Value;
            }
            cmds += "^CF0,40";
            cmds += "^TBN,450,90^LS5";
            cmds += "^FO15,30^FD{{customer_name}}^FS";
            cmds += "^CFJ,28";
            cmds += "^FO15,160^FD{{delivery_address_firstline}}^FS";
            cmds += "^CFJ,28";
            cmds += "^FO15,200^FD{{delivery_address_secondline}}^FS";
            cmds += "^FO15,250^GB660,2,2^FS";
            cmds += "^CFJ,23";
            cmds += "^FO15,270^FDYour ref^FS";
            cmds += "^FO180,270^FD{{your_reference}}^FS";

            cmds += "^FO15,320^FDOrder No^FS";
            cmds += "^FO180,320^FD{{order_number}}^FS";
            cmds += "^FO15,370^FDProduct No^FS";
            cmds += "^FO180,370^FD{{product_number}}^FS";
            cmds += "^FO15,420^FDDescription^FS";
            cmds += "^TBN,510,55^LS5";
            cmds += "^FO180,420^FD{{description}}^FS";
            cmds += "^FO15,495^FDQty^FS";
            cmds += "^FO180,495^FD{{qty}}^FS";
            cmds += "^BY3,2,70";
            cmds += "^FO15,540";
            cmds += "^BCN,70,N,N,N^FD{{product_barcode}}^FS^";

            cmds += "^XZ";

            StringBuilder pdfText = new StringBuilder();
            foreach (var item in orderMaterials)
            {
                string currentRecord = cmds;
                string barCode = string.Empty;
                currentRecord = currentRecord.Replace("{{customer_name}}", customer.Name);
                currentRecord = currentRecord.Replace("{{delivery_address_firstline}}", addressFirstLine);
                currentRecord = currentRecord.Replace("{{delivery_address_secondline}}", addressSecondLine);

                currentRecord = currentRecord.Replace("{{your_reference}}", orderObj.Your_Reference);
                currentRecord = currentRecord.Replace("{{order_number}}", orderObj.Number.ToString());

                currentRecord = currentRecord.Replace("{{product_number}}", item.Number);
                currentRecord = currentRecord.Replace("{{description}}", item.Description);

                string qty = string.Empty;
                if (allPackedProducts.Any())
                {
                    if (item.IsPackage != null && (bool)item.IsPackage)
                    {
                        var childItems = orderMaterials.Where(x => x.PackageId == item.Id).ToList();
                        var childPackedIds = childItems.Select(x => x.Id).ToList();
                        var childrenPackedItems = allPackedProducts.Where(x => childPackedIds.Contains(x.OrderOverviewId));
                        if (childrenPackedItems.Any())
                        {
                            decimal pickedQty = childrenPackedItems.Sum(x => x.PackedQty ?? 0);
                            qty = CommonHelper.FormatNumberToNorwegianFormat((double)pickedQty);
                        }
                    }
                    else if (item.Qty != null)
                    {
                        var packedItem = allPackedProducts.FirstOrDefault(x => x.OrderOverviewId == item.Id);
                        if (packedItem != null)
                        {
                            qty = CommonHelper.FormatNumberToNorwegianFormat((double)packedItem.PackedQty);
                        }
                    }
                }

                currentRecord = currentRecord.Replace("{{qty}}", qty);

                currentRecord = currentRecord.Replace("{{product_barcode}}", item.Number ?? string.Empty);

                pdfText.AppendLine(currentRecord);
            }
            return pdfText.ToString();
        }

        private string constuctContentForHosePDF(Order order, List<OrderOverview> orderMaterials, string sysName)
        {
            string cmds = "^XA";
            cmds += "^FO120,6^BQN,2,9^FDQA,{{code}}^FS";
            cmds += "^TBN,450,90^LS5";
            cmds += "^CFJ,20";
            cmds += "^FO10,230^FD{{sysName}} {{orderNo}} {{code}} {{yourRef}}^FS";
            cmds += "^XZ";

            cmds = cmds.Replace("{{sysName}}", sysName);

            StringBuilder pdfText = new StringBuilder();
            foreach (var item in orderMaterials)
            {
                string currentRecord = cmds;
                currentRecord = currentRecord.Replace("{{code}}", item.GeneratedCode ?? string.Empty);
                currentRecord = currentRecord.Replace("{{orderNo}}", order.Number.ToString());
                currentRecord = currentRecord.Replace("{{yourRef}}", order.Your_Reference ?? string.Empty);
                pdfText.AppendLine(currentRecord);
            }
            return pdfText.ToString();
        }

        private string GeneratePintLabel(string orderFolder, string getContent, int fileCount, string type)
        {
            if (!Directory.Exists(orderFolder))
            {
                Directory.CreateDirectory(orderFolder);
            }
            var getFileExists = $"{fileCount}_image_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".pdf";
            var filePath = Path.Combine(orderFolder, getFileExists);

            byte[] zpl = Encoding.UTF8.GetBytes(getContent);

            // adjust print density (8dpmm), label width (4 inches), label height (6 inches), and label index (0) as necessary
            
            string width = "3.34646"; // this value in inches
            string height = "4.92126"; // this value in inches

            if (type == Constants.MATERIAL_HOSE_LABEL)
            {
                width = "2.24409"; // this value in inches
                height = "1.25984"; // this value in inches
            }

            var url = $"http://api.labelary.com/v1/printers/8dpmm/labels/{width}x{height}/";
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Accept = "application/pdf"; // omit this line to get PNG images back
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = zpl.Length;

            var requestStream = request.GetRequestStream();
            requestStream.Write(zpl, 0, zpl.Length);
            requestStream.Close();
            if (zpl != null)
            {
                try { Array.Clear(zpl, 0, zpl.Length); } catch { }
                zpl = null;
            }

            try
            {
                var response = (HttpWebResponse)request.GetResponse();
                var responseStream = response.GetResponseStream();
                var fileStream = System.IO.File.Create(filePath); // change file name for PNG images
                responseStream.CopyTo(fileStream);
                fileStream.Close();
                responseStream.Close();
            }
            catch (Exception e)
            {
                throw e;
            }
            return filePath;
        }

        [HttpGet]
        [Route("check_integration_reference/{orderNumber}")]
        public async Task<ActionResult<OrderIntegrationReference>> CheckIntegrationReference(
            [FromServices] IDBRepository<OrderIntegrationReference> orderIntegrationReferenceRepo,
            int orderNumber)
        {
            var integrationRef = await orderIntegrationReferenceRepo.GetSingle(x => x.OrderNumber == orderNumber);
            
            if (integrationRef != null)
            {
                return Ok(integrationRef);
            }

            return null;
        }

        public class PricingChangeInfo
        {
            public bool HasChange { get; set; }
            public string ChangeType { get; set; }
            public int NewSourceCustomerId { get; set; }
        }
    }
}