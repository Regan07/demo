using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentsController : ControllerBase
    {
        private readonly IDBRepository<Equipment> _dBRepository;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        private readonly IDBRepository<EquipmentHistory> _equipmentHistoriesRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentServiceContract> _equipmentServiceContractRepository;
        
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<OrderType> _orderTypeListRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderRentalEquipmentsRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<EquipmentProduct> _equipmentProductRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistProductRepository;
        private readonly IDBRepository<EquipmentDetailType> _equipmentDetailTypeRepository;

        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<OfferEquipment> _offerEquipmentsRepository;
        private readonly IInspectionServices _inspectionServices;
        private readonly IEquipmentHangfireServices _equipmentHangfireServices;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IBookingServices _bookingServices;
        private readonly IDBRepository<CustomerBuilding> _customerBuildingRepository;
        private readonly IDBRepository<Building> _buildingRepository;

        public EquipmentsController(IDBRepository<Equipment> dBRepository,
            IConnectionStringProvider connectionStringProvider,
            IAuthServices authServices,
            IMapper mapper,
            IDBProcedureRepository dBProcedureRepository,

            IDBRepository<EquipmentHistory> equipmentHistoriesRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            
            IDBRepository<Order> orderRepository,
            IDBRepository<User> userRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<OrderType> orderTypeListRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<OrderRentalEquipment> orderRentalEquipmentsRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<EquipmentProduct> equipmentProductRepository,
            
            IDBRepository<Offer> offerRepository,
            IDBRepository<OfferEquipment> offerEquipmentsRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistProductRepository,
            IInspectionServices inspectionServices,
            IEquipmentHangfireServices equipmentHangfireServices,
            IDBRepository<ServiceContract> serviceContractRepository,
            IBookingServices bookingServices,
            IDBRepository<EquipmentServiceContract> equipmentServiceContractRepository,
            IDBRepository<CustomerBuilding> customerBuildingRepository,
            IDBRepository<Building> buildingRepository,
            IDBRepository<EquipmentDetailType> equipmentDetailTypeRepository)
        {
            _authServices = authServices;
            _connectionStringProvider = connectionStringProvider;
            _dBRepository = dBRepository;
            _mapper = mapper;
            _equipmentHistoriesRepository = equipmentHistoriesRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _equipmentModelRepository = equipmentModelRepository;

            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _orderTypeListRepository = orderTypeListRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _orderRentalEquipmentsRepository = orderRentalEquipmentsRepository;
            _customersRepository = customersRepository;
            _productRepository = productRepository;
            _equipmentProductRepository = equipmentProductRepository;
            _offerRepository = offerRepository;
            _offerEquipmentsRepository = offerEquipmentsRepository;
            _equipmentChecklistProductRepository = equipmentChecklistProductRepository;
            _inspectionServices = inspectionServices;
            _equipmentHangfireServices = equipmentHangfireServices;
            _serviceContractRepository = serviceContractRepository;
            _bookingServices = bookingServices;
            _equipmentServiceContractRepository = equipmentServiceContractRepository;

            _customerBuildingRepository = customerBuildingRepository;
            _buildingRepository = buildingRepository;
            _equipmentDetailTypeRepository = equipmentDetailTypeRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Equipment>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Number).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Equipment>> Get(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    obj = await sharePointFolderServices.SyncEquipmentFolder(obj);
                }

                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("is_equipment_exists_with_same_serialnumber/{id}")]
        public async Task<ActionResult<bool>> IsCustomerExists(int id, string serialNumber)
        {
            if (string.IsNullOrEmpty(serialNumber)) return false;

            var doesEquipmentHaveSameSerialNumber = await _dBRepository.GetSingle(x => x.Id != id && x.Serial_Number == serialNumber);

            return (doesEquipmentHaveSameSerialNumber != null);
        }

        [HttpGet("is_equipment_exists_with_same_barcode/{id}")]
        public async Task<ActionResult<bool>> IsEquipmentExistsWithSameBarcode(int id, string barcode)
        {
            if (string.IsNullOrEmpty(barcode)) return false;

            var doesEquipmentHaveSameBarcode = await _dBRepository.GetSingle(x => x.Id != id && x.Barcode == barcode);

            return (doesEquipmentHaveSameBarcode != null);
        }

        [HttpGet("get_first_active_order/{equipment_id}")]
        public async Task<ActionResult<Order>> GetActiveOrders(int equipment_id)
        {
            var activeOrder = new Order();
            var equipmentObj = await _dBRepository.GetSingle(x => x.Id == equipment_id);
            if (equipmentObj == null)
            {
                return NotFound();
            }

            var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => x.Equipment_Id == equipmentObj.Id);

            if (orderEquipments != null && orderEquipments.Any())
            {
                var allOrderStatus = await _orderStatusListRepository.GetAll();

                var orderIds = orderEquipments.Select(x => x.Order_Id).ToList();

                var openStatusIds = allOrderStatus.Where(x => x.IsClosed != true).Select(x => x.Status).ToList();

                var orders = await _orderRepository.GetMultiple(x => orderIds.Contains(x.Id) && openStatusIds.Contains(x.Status ?? 0));

                if (orders != null && orders.Any())
                {
                    activeOrder = orders.First();
                }
            }

            return activeOrder;
        }


        [HttpPost("sostriggered/{device_id}")]
        public async Task<ActionResult<Equipment>> EquipmentSosTriggered(string device_id,
                                                                         [FromServices] IOrderServices orderServices,
                                                                         [FromServices] IDBRepository<EquipmentSosLog> equipmentSosLoogRepo,
                                                                         [FromBody] EquipmentSosTriggeredModel model)
        {
            var equipmentObj = await _dBRepository.GetSingle(x => !string.IsNullOrEmpty(x.TrackingDevice_Id) && x.TrackingDevice_Id == device_id);
            if (equipmentObj == null)
            {
                return NotFound();
            }

            equipmentObj.TrackingDevice_Sos = 1;
            equipmentObj.TrackingDevice_SosDate = DateTime.Now;
            equipmentObj.TrackingDevice_Sos_Data = model.Sos_Data;

            equipmentObj = await _dBRepository.Update(equipmentObj);

            var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => x.Equipment_Id == equipmentObj.Id);

            Order ongoingOrder = null;

            if (orderEquipments != null && orderEquipments.Any())
            {
                var allOrderStatus = await _orderStatusListRepository.GetAll();

                var orderIds = orderEquipments.Select(x => x.Order_Id).ToList();

                var openStatusIds = allOrderStatus.Where(x => x.IsClosed != true).Select(x => x.Status).ToList();

                var orders = await _orderRepository.GetMultiple(x => orderIds.Contains(x.Id) && openStatusIds.Contains(x.Status ?? 0));

                if (orders != null && orders.Any())
                {
                    ongoingOrder = orders.First();
                }
            }

            if (ongoingOrder == null)
            {
                ongoingOrder = new Order();
                ongoingOrder.Name = $"SOS - {equipmentObj.Machine}";
                ongoingOrder.StartDate = DateTime.Now;
                ongoingOrder.CustomerId = equipmentObj.Customer_Id ?? 0;
                var customerObj = await _customersRepository.GetById(ongoingOrder.CustomerId);
                if (customerObj != null)
                {
                    ongoingOrder.CustomerPhone = customerObj.Phone;
                    ongoingOrder.CustomerPhone_Dialcode = customerObj.Phone_Dialcode;

                    ongoingOrder.CustomerEmail = customerObj.Email;
                }

                var defaultOrderType = await _orderTypeListRepository.GetSingle(x => x.IsDefault == true);
                if (defaultOrderType != null)
                {
                    ongoingOrder.Type_Id = defaultOrderType.Id;
                }

                var orderSaveModel = JsonConvert.DeserializeObject<CreateOrderModel>(JsonConvert.SerializeObject(ongoingOrder));

                ongoingOrder = await orderServices.CreateOrder(orderSaveModel, equipmentObj.Id, 0, null, false);
                
                var equipmentSosLog = new EquipmentSosLog()
                {
                    OrderId = ongoingOrder.Id,
                    EquipmentId = equipmentObj.Id,
                    Action = "created",
                    Log = $"{equipmentObj.Machine} triggered SOS alert",
                    CreatedBy = _authServices.GetUserId(),
                    CreatedOn = DateTime.Now
                };

                equipmentSosLog = await equipmentSosLoogRepo.Add(equipmentSosLog);
            }

            return equipmentObj;
        }

        [HttpGet]
        [Route("get_total_eq_count_by_customer/{customer_id}")]
        public async Task<int> GetCountByCustomer(int customer_id)
        {
            return await _dBRepository.GetTotalCount(x => x.IsActive == true && x.Customer_Id != null && x.Customer_Id == customer_id);
        }

        [HttpGet]
        [Route("check_user_can_create_inspection_for_equipment/{equipmentid}")]
        public async Task<ActionResult<bool>> CheckUserHasAccessToCreateInspectionForEquipment(int equipmentid)
        {
            bool userCanCreateInspection = false;
            var obj = await _dBRepository.GetById(equipmentid);
            if (obj != null)
            {
                userCanCreateInspection = await checkUserCanCreateInspectionForEquipment(obj);
            }

            return userCanCreateInspection;
        }

        private async Task<bool> checkUserCanCreateInspectionForEquipment(Equipment obj)
        {
            bool userCanCreateInspection = false;
            if (obj.CategoryId != null && obj.CategoryId > 0)
            {
                var currentUser = _authServices.GetUserId();
                var userObj = await _userRepository.GetById(currentUser);
                if (userObj != null)
                {
                    List<int> categoryIdsList = new List<int>();
                    if (!string.IsNullOrEmpty(userObj.EquipmentCategoryIds))
                    {
                        try
                        {
                            categoryIdsList = JsonConvert.DeserializeObject<List<int>>(userObj.EquipmentCategoryIds);
                        }
                        catch
                        {
                            categoryIdsList = new List<int>();
                        }
                    }

                    if (categoryIdsList.Any())
                    {
                        if (categoryIdsList.Contains(obj.CategoryId ?? 0))
                        {
                            userCanCreateInspection = true;
                        }
                    }
                    else
                    {
                        userCanCreateInspection = true;
                    }
                }
            }
            else
            {
                userCanCreateInspection = true;
            }

            return userCanCreateInspection;
        }

        [HttpGet]
        [Route("get_parent")]
        public async Task<ActionResult<ParentEquipment>> GetParent(
            [FromServices] IDBRepository<RelatedEquipmentParts> relatedEquipmentPartRepo,
            int equipmentid)
        {
            var relatedEquipmentPartObj = await relatedEquipmentPartRepo.GetSingle(x => x.ChildEquipmentId == equipmentid);
            if (relatedEquipmentPartObj != null)
            {
                var parentEquipmentObj = await _dBRepository.GetById(relatedEquipmentPartObj.EquipmentId);
                if (parentEquipmentObj != null)
                {
                    var parentEquipment = new ParentEquipment()
                    {
                        Id = parentEquipmentObj.Id,
                        Machine = parentEquipmentObj.Machine,
                        Number = parentEquipmentObj.Number,
                        Serial_Number = parentEquipmentObj.Serial_Number
                    };

                    return parentEquipment;
                }
            }
            return null;
        }

        [HttpGet]
        [Route("remove_existing_child/{equipmentid}")]
        public async Task<ActionResult> RemoveExistingChild(
            [FromServices] IDBRepository<RelatedEquipmentParts> relatedEquipmentPartRepo,
            int equipmentid)
        {
            var relatedEquipmentPartObj = await relatedEquipmentPartRepo.GetSingle(x => x.ChildEquipmentId == equipmentid);
            if (relatedEquipmentPartObj != null)
            {
                relatedEquipmentPartObj.ChildEquipmentId = 0;
                await relatedEquipmentPartRepo.Update(relatedEquipmentPartObj);
                return Ok();
            }
            return null;
        }

        [HttpGet]
        [Route("get_with_building/{id}")]
        public async Task<ActionResult<EquipmentViewWithBuilding>> GetWithBuilding(
            [FromServices] IDBRepository<Building> _buildingRepository,
            [FromServices] IDBRepository<InspectionControlType> inspectionControlTypeRepository,
            [FromServices] IDBRepository<RelatedEquipmentParts> relatedEquipmentPartRepo,
            [FromServices] IDBRepository<User> userRepository,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                EquipmentViewWithBuilding model = new EquipmentViewWithBuilding();
                model = _mapper.Map<EquipmentViewWithBuilding>(obj);

                if (model.Model_Id != 0 && model.Model_Id != null)
                {
                    var modelObj = await _equipmentModelRepository.GetById(model.Model_Id ?? 0);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                }
                if (model.Fabricate_Id != 0 && model.Fabricate_Id != null)
                {
                    var fabricateObj = await _equipmentFabricateRepository.GetById(model.Fabricate_Id ?? 0);
                    if (fabricateObj != null)
                    {
                        model.Fabricate_Name = fabricateObj.Name;
                    }
                }
                if (model.Customer_Id != 0 && model.Customer_Id != null)
                {
                    var customerObj = await _customersRepository.GetById(model.Customer_Id ?? 0);
                    if (customerObj != null)
                    {
                        model.CustomerEmail = customerObj.Email;
                        model.CustomerName = customerObj.Name;
                    }
                }

                var relatedEquipmentPartObj = await relatedEquipmentPartRepo.GetSingle(x => x.ChildEquipmentId == obj.Id);
                if (relatedEquipmentPartObj != null)
                {
                    var parentEquipmentObj = await _dBRepository.GetById(relatedEquipmentPartObj.EquipmentId);
                    if (parentEquipmentObj != null)
                    {
                        model.ParentEquipment = new ParentEquipment()
                        {
                            Id = parentEquipmentObj.Id,
                            Machine = parentEquipmentObj.Machine,
                            Number = parentEquipmentObj.Number,
                            Serial_Number = parentEquipmentObj.Serial_Number
                        };

                        if (parentEquipmentObj.Model_Id != 0 && parentEquipmentObj.Model_Id != null)
                        {
                            var modelObj = await _equipmentModelRepository.GetById(parentEquipmentObj.Model_Id ?? 0);
                            if (modelObj != null)
                            {
                                model.ParentEquipment.Model_Name = modelObj.Name;
                            }
                        }
                        if (parentEquipmentObj.Fabricate_Id != 0 && parentEquipmentObj.Fabricate_Id != null)
                        {
                            var fabricateObj = await _equipmentFabricateRepository.GetById(parentEquipmentObj.Fabricate_Id ?? 0);
                            if (fabricateObj != null)
                            {
                                model.ParentEquipment.Fabricate_Name = fabricateObj.Name;
                            }
                        }
                        if (model.Customer_Id != 0 && model.Customer_Id != null)
                        {
                            var customerObj = await _customersRepository.GetById(parentEquipmentObj.Customer_Id ?? 0);
                            if (customerObj != null)
                            {
                                model.ParentEquipment.CustomerName = customerObj.Name;
                            }
                        }
                    }

                }

                model.InspectionDetails = await _inspectionServices.ReadEquipmentInspectionDetails(obj.Id);

                var defaultInspectionType = await inspectionControlTypeRepository.GetSingle(x => x.IsDefault == true);
                model.DefaultControlTypeId = defaultInspectionType != null ? defaultInspectionType.Id : 0;

                var building = await _buildingRepository.GetById(model.Building_Id ?? 0);
                model.Building = building;

                model.UserCanCreateInspection = await checkUserCanCreateInspectionForEquipment(obj);
               
                if (model.UpdatedBy != null && model.UpdatedBy > 0)
                {
                    model.UpdatedByUser = await userRepository.GetById(model.UpdatedBy ?? 0);
                }

                // IsDailyChecklistCreated
                if (model != null && model.Daily_Checklist_Id != null && model.Daily_Checklist_Id != 0)
                {
                    var userId = _authServices.GetUserId();
                    var userDailyChecklist = await _equipmentChecklistProductRepository.GetSingle(x => x.Equipment_Id == model.Id 
                                                                                                        && x.Checklist_Template_Id == model.Daily_Checklist_Id 
                                                                                                        && x.Created_By == userId 
                                                                                                        && (x.Created_On != null && x.Created_On.Value.Date == DateTime.Now.Date));
                    if (userDailyChecklist != null)
                    {
                        model.IsDailyChecklistCreated = true;
                        model.CurrentUserDailyChecklistId = userDailyChecklist.Id;
                        model.CurrentUserDailyChecklistStatus = userDailyChecklist.Status;
                    }
                }

                List<EquipmentServiceContract> equipmentServiceContracts = (List<EquipmentServiceContract>)await _equipmentServiceContractRepository.GetMultiple(x => x.EquipmentId == model.Id);
                int[] equipmentServiceContractIds = equipmentServiceContracts.Select(x => x.ServiceContractId).ToArray();
                model.ServiceContractId = equipmentServiceContractIds;

                return model;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_unrelated/{order_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetUnrelated(
            int order_id, bool show_all = false)
        {
           return await GetUnrelatedOrderEquipments(order_id, show_all);
        }

        [HttpGet]
        [Route("get_building_related_equipments/{order_id}/{buildingId}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetBuildingRelatedEquipments(
            int order_id, int buildingId)
        {
            return await getEquipmentsRelatedToBuilding(order_id, buildingId);
        }

        [HttpGet]
        [Route("get_unrelated_by_search/{order_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedBySearch(
            int order_id, bool show_all = false, string search = "")
        {
            var unrelatedOrderEquipment = await GetUnrelatedOrderEquipments(order_id, show_all);
            search = search ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                unrelatedOrderEquipment = unrelatedOrderEquipment.Where(x =>
                    (x.Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Serial_Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Fabricate_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Model_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Barcode ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
            return unrelatedOrderEquipment.Take(50);
        }

        [HttpGet]
        [Route("get_by_customer/{customer_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetCustomerEquipments(
            [FromServices] IDBRepository<Customer> _customerRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            int customer_id, bool show_all = false)
        {
            List<EquipmentViewModel> equipmentsResult = new List<EquipmentViewModel>();
            var customerObj = await _customerRepository.GetById(customer_id);
            if (customerObj != null)
            {
                var models = await equipmentModelRepo.GetAll();
                var fabricates = await equipmentFabricateRepo.GetAll();
                var equipments = await _dBRepository.GetAll();
                if (!show_all)
                {
                    equipments = equipments.Where(x => x.Customer_Id == customer_id);
                }
                // EquipmentViewModel used in lots of places, will change to getAllProjection later
                foreach (var item in equipments)
                {
                    EquipmentViewModel model = new EquipmentViewModel();
                    model = _mapper.Map<EquipmentViewModel>(item);
                    var modelObj = models.FirstOrDefault(x => x.Id == item.Model_Id);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                    var fabObj = fabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id);
                    if (fabObj != null)
                    {
                        model.Fabricate_Name = fabObj.Name;
                    }
                    equipmentsResult.Add(model);
                }
            }
            return equipmentsResult;
        }

        [HttpGet]
        [Route("get_unrelated_rental_equipments/{order_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedRentalEquipments(
            int order_id, bool show_all = false)
        {
            return await GetUnrelatedRentalEquipmentList(order_id, show_all);
        }

        [HttpGet]
        [Route("get_unrelated_servicecontract_equipments_by_search/{servicecontract_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedServiceContractEquipments(
            int servicecontract_id, bool show_all = false, string search = "")
        {
            var unrelatedEquipments = await GetUnrelatedServiceContractEquipmentList(servicecontract_id, show_all);
            search = search ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                unrelatedEquipments = unrelatedEquipments.Where(x =>
                    (x.Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Serial_Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Fabricate_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Model_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Barcode ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
            return unrelatedEquipments.Take(50);
        }

        [HttpGet]
        [Route("get_open_inspection/{equipment_id}")] // 
        public async Task<Inspection> GetOpenInspection(
            [FromServices] IDBRepository<InspectionControlType> inspectionControlTypeRepository,
            [FromServices] IDBRepository<Inspection> inspectionRepository,
            int equipment_id, int typeId)
        {
            Inspection openInspection = null;
            if (equipment_id > 0 && typeId > 0)
            {
                var inspectionControlType = await inspectionControlTypeRepository.GetById(typeId);
                if (inspectionControlType != null)
                {
                    // Get Equipment inspection status
                    var notControlledInspection = await inspectionRepository.GetSingle(x => x.EquipmentId == equipment_id 
                                                                                        && x.TypeId == inspectionControlType.Id
                                                                                        && x.Status == Constants.INSPECTION_STATUS_NOT_CONTROLLED
                                                                                        && x.Date != null);

                    if (notControlledInspection != null)
                    {
                        openInspection = notControlledInspection;
                    }

                    //if (allInspections != null && allInspections.Any())
                    //{
                    //    var notApprovedInspection = allInspections.FirstOrDefault(x => x.Status == Constants.INSPECTION_STATUS_NOT_APPROVED);
                    //    if (notApprovedInspection != null) openInspection = notApprovedInspection;
                    //    else
                    //    {
                    //        var notControlledInspection = allInspections.FirstOrDefault(x => x.Status == Constants.INSPECTION_STATUS_NOT_CONTROLLED);
                    //        if (notControlledInspection != null) openInspection = notControlledInspection;
                    //        else // Find last completed inspection status and set, it can be either approved or repaired_approved
                    //        {
                    //            var lastCompletedInspection = allInspections.OrderByDescending(x => x.Date).FirstOrDefault();
                    //            if (lastCompletedInspection != null) openInspection = lastCompletedInspection;
                    //        }
                    //    }
                    //}
                }
            }
            return openInspection;
        }

        [HttpGet]
        [Route("get_unrelated_rental_equipments_by_search/{order_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedRentalEquipmentsBySearch(
            int order_id, bool show_all = false, string search = "")
        {
            var unrelatedRentalEquipments = await GetUnrelatedRentalEquipmentList(order_id, show_all);
            search = search ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                unrelatedRentalEquipments = unrelatedRentalEquipments.Where(x =>
                    (x.Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Serial_Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Fabricate_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Model_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Barcode ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
            return unrelatedRentalEquipments.Take(50);
        }

        [HttpGet]
        [Route("get_all_sos_equipments")]
        public async Task<ActionResult<List<EquipmentSosTrackingResponse>>> GetAllSosEquipments()
        {
            var equipmentsResult = new List<EquipmentSosTrackingResponse>();

            var sosEquipments = await _dBRepository.GetMultipleWithProjection<DTO_EquipmentSosTrackingSimplifiedModel>(x => x.TrackingDevice_Sos == 1);

            if (sosEquipments != null && sosEquipments.Any())
            {
                var equipmentIds = sosEquipments.Select(x => x.Id).ToList();
                var customerIds = sosEquipments.Where(x => x.Customer_Id != null && x.Customer_Id > 0).Select(x => x.Customer_Id).ToList();

                var allOrderStatus = await _orderStatusListRepository.GetAll();
                
                var customers = await _customersRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPhone>(x => customerIds.Contains(x.Id));

                var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => equipmentIds.Contains(x.Equipment_Id));

                var openStatusIds = allOrderStatus.Where(x => x.IsClosed != true).Select(x => x.Status).ToList();

                var orderIds = orderEquipments.Select(x => x.Order_Id).ToList();
                var orders = await _orderRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModelForSosResponse>(x => orderIds.Contains(x.Id) && openStatusIds.Contains(x.Status ?? 0));

                foreach(var sosEquipment in sosEquipments)
                {
                    
                    var sosEquipmentViewModel = new EquipmentSosTrackingResponse()
                    {
                        Id = sosEquipment.Id,
                        Machine = sosEquipment.Machine,
                        Customer_Id = sosEquipment.Customer_Id,
                        TrackingDevice_Id = sosEquipment.TrackingDevice_Id,
                        TrackingDevice_Sos = sosEquipment.TrackingDevice_Sos,
                        TrackingDevice_SosDate = sosEquipment.TrackingDevice_SosDate,
                        TrackingDevice_Sos_Data = sosEquipment.TrackingDevice_Sos_Data,
                        Orders = new List<EquipmentSosTrackingOrderViewModel>()
                    };

                    if (sosEquipmentViewModel.Customer_Id != null && sosEquipmentViewModel.Customer_Id > 0)
                    {
                        var customerObj = customers.FirstOrDefault(x => x.Id == sosEquipmentViewModel.Customer_Id);
                        if (customerObj != null)
                        {
                            sosEquipmentViewModel.Customer_Name = customerObj.Name;
                            sosEquipmentViewModel.Customer_Phone = customerObj.Phone;
                            sosEquipmentViewModel.Customer_Phone_Dialcode = customerObj.Phone_Dialcode;
                        }
                    }


                    var equipmentOrdersRelations = orderEquipments.Where(x => x.Equipment_Id == sosEquipment.Id);
                    if (equipmentOrdersRelations != null && equipmentOrdersRelations.Any())
                    {
                        var equipmentOrderIds = equipmentOrdersRelations.Select(x => x.Order_Id);
                        var equipmentOrders = orders.Where(x => equipmentOrderIds.Contains(x.Id)).ToList();

                        if (equipmentOrders != null && equipmentOrders.Any())
                        {
                            foreach(var equipmentOrder in equipmentOrders)
                            {
                                EquipmentSosTrackingOrderViewModel equipmentOrderViewModel = JsonConvert.DeserializeObject<EquipmentSosTrackingOrderViewModel>(JsonConvert.SerializeObject(equipmentOrder));

                                if (equipmentOrderViewModel.Status != null && equipmentOrderViewModel.Status > 0)
                                {
                                    var statusObj = allOrderStatus.FirstOrDefault(x => x.Status == equipmentOrderViewModel.Status);
                                    if (statusObj != null)
                                    {
                                        equipmentOrderViewModel.Status_Color = statusObj.Color;
                                        equipmentOrderViewModel.Status_Name = statusObj.Name;
                                    }
                                }

                                sosEquipmentViewModel.Orders.Add(equipmentOrderViewModel);
                            }
                        }
                    }

                    equipmentsResult.Add(sosEquipmentViewModel);
                }
            }

            return equipmentsResult;
        }

        [HttpGet]
        [Route("get_unrelated_offer_equipments/{offer_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedOfferEquipments(
            int offer_id, bool show_all = false)
        {
            return await GetUnrelatedOfferEquipmentList(offer_id, show_all);
        }

        [HttpGet]
        [Route("get_unrelated_offer_equipments_by_search/{offer_id}")]
        public async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedOfferEquipmentsBySearch(
            int offer_id, bool show_all = false, string search = "")
        {
            var unrelatedOfferEquipments = await GetUnrelatedOfferEquipmentList(offer_id, show_all);
            search = search ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                unrelatedOfferEquipments = unrelatedOfferEquipments.Where(x =>
                    (x.Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Serial_Number ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Fabricate_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Model_Name ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Barcode ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
            return unrelatedOfferEquipments.Take(50);
        }

        [HttpPost]
        [Route("add_facility_to_customer/{customer_id}/{building_id}")]
        public async Task<bool> AddFacilityToCustomer(int customer_id, int building_id)
        {
            var facilityAddress = await _customerBuildingRepository.GetSingle(x => x.Customer_Id == customer_id && x.Building_Id == building_id);
            if (facilityAddress == null)
            {
                var customerBuildingObj = new CustomerBuilding();
                customerBuildingObj.Customer_Id = customer_id;
                customerBuildingObj.Building_Id = building_id;

                await _customerBuildingRepository.Add(customerBuildingObj);
            }
            return true;
        }

        [HttpPost]
        [Route("order_equipments_paginate_filter")]
        public async Task<ActionResult<PaginationResponse<EquipmentViewWithChecklists>>> PaginateAndFilter(
            [FromBody] EquipmentPaginationRequest paginationRequest,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistsRepo,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            [FromServices] IDBRepository<SystemCertificate> systemCertificateRepository)
        {
            var parameters = await _equipmentHangfireServices.GetPaginateParameters(_authServices.GetDbName(), paginationRequest);

            PaginationResponse<EquipmentPaginationModel> equipmentPaginateResponse = new PaginationResponse<EquipmentPaginationModel>();
            equipmentPaginateResponse.items = await _dBProcedureRepository.PaginateEquipments(parameters);

            PaginationResponse<EquipmentViewWithChecklists> paginationResponse = new PaginationResponse<EquipmentViewWithChecklists>();
            List<EquipmentViewWithChecklists> listOfEquipmentViewWithChecklists = new List<EquipmentViewWithChecklists>();

            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            /*Take all checklist template items*/
            var checklistTemplates = await checklistTemplatesRepository.GetAll();
            var orderChecklists = await equipmentChecklistsRepo.GetMultiple(x => x.Order_Id == paginationRequest.Order_Id);
            var systemCertificates = await systemCertificateRepository.GetAll();


            foreach (var item in equipmentPaginateResponse.items)
            {
                Equipment equipment = await _dBRepository.GetById(item.Id);
                if (equipment != null) item.Unit_Placement = equipment.Unit_Placement;

                EquipmentViewWithChecklists equipmentViewWithChecklists = new EquipmentViewWithChecklists();

                equipmentViewWithChecklists.Equipment = item;
                equipmentViewWithChecklists.Checklists = new List<EquipmentChecklistViewModel>();

                //get all checklists
                var equipmentChecklists = orderChecklists.Where(x => x.Equipment_Id == item.Id);

                foreach (var checklistItem in equipmentChecklists)
                {
                    EquipmentChecklistViewModel checklist = new EquipmentChecklistViewModel();
                    checklist.Checklist_Id = checklistItem.Checklist_Id;
                    checklist.Form_Id = checklistItem.Form_Id;
                    checklist.Id = checklistItem.Id;
                    checklist.Name = checklistItem.Name;
                    checklist.Equipment_Id = checklistItem.Equipment_Id;
                    checklist.Status = checklistItem.Status ?? 0;
                    checklist.SharePoint_Id = checklistItem.SharePoint_Id;
                    checklist.ChecklistModule = (int)ModuleIdConstants.EQUIPMENT;
                    // checklist.Order_Id = checklistItem.Order_Id ?? 0;
                    checklist.IncludeFillAndDrain = checklistItem.IncludeFillAndDrain;
                    checklist.Updated_On = checklistItem.Updated_On;
                    checklist.Updated_By = checklistItem.Updated_By ?? 0;
                    checklist.HasOpenDeviation = checklistItem.HasOpenDeviation;
                    checklist.ChecklistProgressPercentage = checklistItem.ChecklistProgressPercentage;
                    var userobj = users.FirstOrDefault(x => x.Id == checklistItem.Updated_By);
                    if (userobj != null)
                    {
                        checklist.Updated_By_Name = userobj.Name;
                        checklist.Updated_By_Initial = userobj.Initial;
                    }
                    checklist.Created_On = checklistItem.Created_On;
                    checklist.Created_By = checklistItem.Created_By ?? 0;
                    var createdUserobj = users.FirstOrDefault(x => x.Id == checklistItem.Created_By);
                    if (createdUserobj != null)
                    {
                        checklist.Created_By_Name = createdUserobj.Name;
                        checklist.Created_By_Initial = createdUserobj.Initial;
                    }

                    /* Set template obj */
                    var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == checklistItem.Checklist_Template_Id);
                    if (checklistTemplate != null)
                    {
                        checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                        checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                        checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                        checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                        checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                        checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                        checklist.Checklist_Template_Id = checklistTemplate.Id;
                        checklist.AllowFlexibleHeaderAndFooter = checklistTemplate.AllowFlexibleHeaderAndFooter;
                        checklist.HeaderId = checklistTemplate.HeaderId;
                        checklist.FooterId = checklistTemplate.FooterId;
                        checklist.CertificateId = checklistTemplate.CertificateId;
                        checklist.CheckPointLabels = checklistTemplate.CheckPointLabels;

                        var systemCertificateObj = systemCertificates.FirstOrDefault(x => x.Id == checklistTemplate.CertificateId);
                        if (systemCertificateObj != null)
                        {
                            checklist.CertificateLogo = systemCertificateObj.CertificateLogo;
                        }
                    }

                    equipmentViewWithChecklists.Checklists.Add(checklist);
                }
                listOfEquipmentViewWithChecklists.Add(equipmentViewWithChecklists);
            }
            paginationResponse.items = listOfEquipmentViewWithChecklists;

            paginationResponse.total = 0; //equipmentPaginateResponse.items != null && equipmentPaginateResponse.items.Any() ? equipmentPaginateResponse.items.FirstOrDefault().Total : 
            return paginationResponse;
        }


        [HttpPost]
        [Route("get_equipments_by_barcode")]
        public async Task<ActionResult<List<EquipmentViewModel>>> GetEquipmentsByBarcode([FromBody] EquipmentSearchByBarCodeModel obj)
        {
            List<EquipmentViewModel> equipmentsResult = new List<EquipmentViewModel>();
            if (obj != null && !string.IsNullOrEmpty(obj.Term))
            {
                var models = await _equipmentModelRepository.GetAll();
                var fabricates = await _equipmentFabricateRepository.GetAll();
                var equipments = await _dBRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerId>(x => 
                                                                                        (!string.IsNullOrEmpty(x.Barcode) && x.Barcode.ToLower().Trim() == obj.Term.ToLower().Trim())
                                                                                        || (!string.IsNullOrEmpty(x.Serial_Number) && x.Serial_Number.ToLower().Trim() == obj.Term.ToLower().Trim()));
                foreach (var item in equipments)
                {
                    EquipmentViewModel model = new EquipmentViewModel();
                    model = _mapper.Map<EquipmentViewModel>(item);
                    var modelObj = models.FirstOrDefault(x => x.Id == item.Model_Id);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                    var fabObj = fabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id);
                    if (fabObj != null)
                    {
                        model.Fabricate_Name = fabObj.Name;
                    }
                    equipmentsResult.Add(model);
                }
            }
            return equipmentsResult;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Equipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_next_pnr")]
        public async Task<ActionResult<int>> GetNextPnr()
        {
            var nextAvailablePnr = await getNextPnrNumber();
            return nextAvailablePnr;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<EquipmentPaginationModel>>> PaginateAndFilter(
            EquipmentPaginationRequest paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1; // for safety

            var parameters = await _equipmentHangfireServices.GetPaginateParameters(_authServices.GetDbName(), paginationRequest);
            PaginationResponse<EquipmentPaginationModel> productsPaginationResult = new PaginationResponse<EquipmentPaginationModel>();
            productsPaginationResult.items = await _dBProcedureRepository.PaginateEquipments(parameters);

            foreach (var item in productsPaginationResult.items)
            {
                if (!string.IsNullOrEmpty(item.ServiceContractIds))
                {
                    int[] serviceContractIds = item.ServiceContractIds.Split(',').Select(s => int.TryParse(s, out var n) ? (int?)n : null).Where(n => n.HasValue).Select(n => n.Value).ToArray();
                    if (serviceContractIds.Any())
                    {
                        List<ServiceContract> serviceContracts = (List<ServiceContract>)await _serviceContractRepository.GetMultiple(x => serviceContractIds.Contains(x.Id));
                        item.ServiceContracts = serviceContracts;
                    }
                }
            }

            productsPaginationResult.total = 0; // productsPaginationResult.items != null && productsPaginationResult.items.Any() ? (int)productsPaginationResult.items.FirstOrDefault().Total : 
            var paginateItemsCount = productsPaginationResult.items != null && productsPaginationResult.items.Any() ? productsPaginationResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                productsPaginationResult.HasNextPage = true;

                // to remove the last item from list
                var list = productsPaginationResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                productsPaginationResult.items = list.AsEnumerable();
            }
            return productsPaginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            EquipmentPaginationRequest paginationRequest)
        {
            var parameters = await _equipmentHangfireServices.GetPaginateParameters(_authServices.GetDbName(), paginationRequest);

            return await _dBProcedureRepository.GetPaginateEquipmentsCount(parameters);
        }

        private async Task<EquipmentRequestModel> saveFabricateAndModelFromDigiquipAsset(EquipmentRequestModel obj)
        {
            if (obj.DigiQuipAsset != null && obj.DigiQuipAsset.asset_type != null && !string.IsNullOrEmpty(obj.DigiQuipId))
            {
                if (obj.Fabricate_Id == null || obj.Fabricate_Id == 0)
                {
                    // Digiquip Brand -> Digitool Fabricate 
                    var brandName = obj.DigiQuipAsset.asset_type.brand;
                    if (!string.IsNullOrEmpty(brandName))
                    {
                        var fabricateObj = await _equipmentFabricateRepository.GetSingle(x => x.Name.ToLower().Trim() == brandName.ToLower().Trim());
                        if (fabricateObj == null)
                        {
                            fabricateObj = new EquipmentFabricate()
                            {
                                Name = brandName,
                                IsActive = true
                            };
                            fabricateObj = await _equipmentFabricateRepository.Add(fabricateObj);
                        }

                        obj.Fabricate_Id = fabricateObj.Id;
                    }
                }

                if (obj.Model_Id == null || obj.Model_Id == 0)
                {
                    var modelName = obj.DigiQuipAsset.asset_type.model;
                    if (!string.IsNullOrEmpty(modelName))
                    {
                        var modelObj = await _equipmentModelRepository.GetSingle(x => x.Name.ToLower().Trim() == modelName.ToLower().Trim());
                        if (modelObj == null)
                        {
                            modelObj = new EquipmentModel()
                            {
                                Name = modelName,
                                IsActive = true
                            };
                            modelObj = await _equipmentModelRepository.Add(modelObj);
                        }
                        obj.Model_Id = modelObj.Id;
                    }
                }
            }

            return obj;   
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentViewWithBuilding>> Post(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepository,
            [FromServices] IDBRepository<EquipmentImage> equipmentImagesRepository,
            [FromServices] IDBRepository<User> userRepository,
            EquipmentRequestModel obj, int? temporary_id)
        {
            obj.UpdatedBy = _authServices.GetUserId();

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true ? true : false;

            if (equipmenntAsMachine)
            {
                if (obj.Pnr != null && obj.Pnr > 0)
                {
                    var samePnrEquipment = await _dBRepository.GetSingle(x => x.Pnr == obj.Pnr);
                    if (samePnrEquipment != null)
                    {
                        // don't change this message, web has conditions with message content
                        throw new Exception("Pnr Exists with another equipment. Please generate new one");
                    }
                }
            }

            

            var nextNumber = await getNextNumber();
            if (nextNumber != 0)
            {
                obj.Number = nextNumber.ToString();
            }

            obj = await saveFabricateAndModelFromDigiquipAsset(obj);

            var newObj = await _dBRepository.Add(obj);

            await _equipmentServiceContractRepository.DeleteMultiple(x => x.EquipmentId == newObj.Id);
            if (obj.ServiceContractId != null && obj.ServiceContractId.Any())
            {
                foreach (var serviceContractId in obj.ServiceContractId)
                {
                    var equipmentServiceContract = new EquipmentServiceContract
                    {
                        EquipmentId = newObj.Id,
                        ServiceContractId = serviceContractId
                    };
                    await _equipmentServiceContractRepository.Add(equipmentServiceContract);
                }
            }

            //check for images uploaded during creation
            if (temporary_id != null && temporary_id != 0)
            {
                var images = await equipmentImagesRepository.GetMultiple(x => x.Equipment_Id == temporary_id);
                if(images != null && images.Count() > 0)
                {
                    foreach (var image in images)
                    {
                        image.Equipment_Id = newObj.Id;
                        await equipmentImagesRepository.Update(image);
                    }
                }
            }

            //sync to sharepoint
            newObj = await sharePointFolderServices.SyncEquipmentFolder(newObj);
            await _dBRepository.Update(newObj);

            //add history
            await addHistory(newObj, "Created");

            //sync to ERP
            await _equipmentHangfireServices.SyncEquipmentsToErp(_authServices.GetDbName(), new List<int> { newObj.Id });

            //read the equipment obj once, after calling sync equipment to erp
            newObj = await _dBRepository.GetById(newObj.Id);


            //check for customer building existense
            if (newObj.Building_Id != null && newObj.Customer_Id != null)
            {
                var customerBuilding = await customerBuildingRepository.GetSingle(x => x.Customer_Id == newObj.Customer_Id && x.Building_Id == newObj.Building_Id);
                if (customerBuilding == null)
                {
                    customerBuilding = new CustomerBuilding();
                    customerBuilding.Building_Id = (int)newObj.Building_Id;
                    customerBuilding.Customer_Id = (int)newObj.Customer_Id;
                    await customerBuildingRepository.Add(customerBuilding);
                }
            }

            EquipmentViewWithBuilding model = new EquipmentViewWithBuilding();
            model = _mapper.Map<EquipmentViewWithBuilding>(newObj);

            if (model.UpdatedBy != null && model.UpdatedBy > 0)
            {
                model.UpdatedByUser = await userRepository.GetById(model.UpdatedBy ?? 0);
            }

            return model;
        }

        [HttpPost]
        [Route("have_active_booking")]
        public async Task<ActionResult<bool>> HaveActiveBooking(ModuleHaveBookingRequest request)
        {
            return await _bookingServices.HaveActiveBooking((int)ModuleIdConstants.EQUIPMENT, request.EquipmentId, request.FacilityId ?? 0, null);
        }

        [HttpPost]
        [Route("cancel_active_booking/{id}")]
        public async Task<ActionResult<bool>> CancelActiveBooking(int id)
        {
            return await _bookingServices.CancelActiveBooking((int)ModuleIdConstants.EQUIPMENT, id);
        }

        private async Task<int> getNextPnrNumber()
        {
            int numStarts = 1000;

            var allRecords = await _dBRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithPnr>();
            if (allRecords != null && allRecords.Any())
            {
                numStarts = allRecords.Max(x => x.Pnr ?? 0);
            }

            if (numStarts == 0) numStarts = 1000;

            numStarts = numStarts + 1;

            return numStarts;
        }


        [HttpPost]
        [Route("bulk_update_customer/{customer_id}")]
        public async Task<bool> BulkUpdateCustomer(
            int customer_id, [FromBody] List<int> equipment_ids)
        {
            if(customer_id != 0 && equipment_ids != null && equipment_ids.Count > 0)
            {
                var equipments = await _dBRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
                foreach (var equipment in equipments)
                {
                    equipment.Customer_Id = customer_id;
                    await _dBRepository.Update(equipment, true);
                }
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => _equipmentHangfireServices.Hangfire_InsertChangeLogAndRunProcedureToUpdateEquipmentPaginationView(_authServices.GetDbName(), equipment_ids)),
                    new Hangfire.States.EnqueuedState("critical")
                );
            }
            return true;
        }

        [HttpPost]
        [Route("check_equipment_have_prooducts")]
        public async Task<ActionResult<bool>> CheckEquipmentHaveProducts(
            [FromServices] IDBRepository<EquipmentProduct> equipmentProductRepository,
            [FromBody] List<int> equipmentIds
            )
        {
            var equipmentHasProduct = false;

            if (equipmentIds != null && equipmentIds.Any())
            {
                var equipmentProduct = await equipmentProductRepository.GetSingle(x => equipmentIds.Contains(x.Equipment_Id));
                if (equipmentProduct != null)
                {
                    equipmentHasProduct = true;
                }
            }

            return equipmentHasProduct;
        }

        [HttpPost]
        [Route("copy_equipments")]
        public async Task<ActionResult<List<int>>> CopyEquipments(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<EquipmentProduct> equipmentProductRepository,
            [FromServices] IDBRepository<EquipmentPart> equipmentPartRepository,
            [FromServices] IDBRepository<EquipmentDetailType> equipmentDetailTypesRepository,
            [FromServices] IDBRepository<EquipmentRefrigerantDetail> equipmentRefrigerantDetailRepository,
            [FromServices] IDBRepository<RelatedEquipmentParts> relatedEquipmentPartRepository,
            [FromBody] List<int> equipmentIds)
        {
            var copiedNewEquipmentIds = new List<int>();
            if (equipmentIds != null && equipmentIds.Any())
            {
                var userId = _authServices.GetUserId();

                var allEquipments = await _dBRepository.GetMultiple(x => equipmentIds.Contains(x.Id));

                var allEquipmentProducts = await equipmentProductRepository.GetAll();
                var allEquipmentParts = await equipmentPartRepository.GetAll();
                var allEquipmentDetailTypes = await equipmentDetailTypesRepository.GetAll();
                var allEquipmentRefrigerantDetails = await equipmentRefrigerantDetailRepository.GetAll();
                var allEquipmentRelatedParts = await relatedEquipmentPartRepository.GetAll();

                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);

                var nextAvailablePnr = await getNextPnrNumber();

                foreach (var equipmentId in equipmentIds)
                {
                    var equipment = allEquipments.FirstOrDefault(x => x.Id == equipmentId);
                    if (equipment != null)
                    {
                        var newObj = CommonHelper.Clone(equipment);
                        newObj.Id = 0;
                        newObj.SharePoint_Id = null;
                        newObj.SharePoint_Link = null;
                        newObj.UpdatedBy = userId;

                        int equipmentCloneNumber = 1;

                        bool createNumber = true;
                        var nextNumber = await getNextNumber();
                        if (nextNumber != 0)
                        {
                            newObj.Number = nextNumber.ToString();
                            createNumber = false;
                        }

                        if (newObj.Pnr != null &&  newObj.Pnr > 0)
                        {
                            newObj.Pnr = nextAvailablePnr;
                            nextAvailablePnr++;
                        }

                        if (!string.IsNullOrEmpty(newObj.Machine))
                        {
                            newObj.Machine = $"{newObj.Machine} ({equipmentCloneNumber})";
                            while (allEquipments.Any(x => x.Machine == newObj.Machine))
                            {
                                equipmentCloneNumber++;
                                newObj.Machine = $"{newObj.Machine} ({equipmentCloneNumber})";
                            }
                        }
                        else if (!string.IsNullOrEmpty(newObj.Number) && createNumber)
                        {
                            newObj.Number = $"{newObj.Number} ({equipmentCloneNumber})";
                            while (allEquipments.Any(x => x.Number == newObj.Number))
                            {
                                equipmentCloneNumber++;
                                newObj.Number = $"{newObj.Number} ({equipmentCloneNumber})";
                            }
                        }
                        else if (!string.IsNullOrEmpty(newObj.Serial_Number))
                        {
                            newObj.Serial_Number = $"{newObj.Serial_Number} ({equipmentCloneNumber})";
                            while (allEquipments.Any(x => x.Serial_Number == newObj.Serial_Number))
                            {
                                equipmentCloneNumber++;
                                newObj.Serial_Number = $"{newObj.Serial_Number} ({equipmentCloneNumber})";
                            }
                        }
                        // 20672 - empty the fields mentioned in the task, do this if Equipment inspection type is default inspection
                        if (systemConfig != null && systemConfig.InspectionBy == Constants.EQUIPMENT_DEFAULT_INSPECTION)
                        {
                            newObj.Barcode = string.Empty;
                            newObj.Serial_Number = string.Empty;
                            newObj.HourMeter = null;
                            newObj.FollowUp = null;
                        }

                        newObj.Serial_Number = string.Empty; // #27707 - serial number should always be empty

                        //sync to sharepoint
                        newObj = await sharePointFolderServices.SyncEquipmentFolder(newObj);
                        newObj = await _dBRepository.Add(newObj);

                        //add history
                        await addHistory(newObj, "Created");

                        //sync to ERP
                        await _equipmentHangfireServices.SyncEquipmentsToErp(_authServices.GetDbName(), new List<int> { newObj.Id });

                        //read the equipment obj once, after calling sync equipment to erp
                        newObj = await _dBRepository.GetById(newObj.Id);

                        //copy the equipment products 
                        var equipmentProducts = allEquipmentProducts.Where(x => x.Equipment_Id == equipment.Id);
                        if (equipmentProducts.Any())
                        {
                            List<EquipmentProduct> products = new List<EquipmentProduct>();
                            foreach (var item in equipmentProducts)
                            {
                                item.Id = 0;
                                item.Equipment_Id = newObj.Id;
                                products.Add(item);
                            }
                            await equipmentProductRepository.AddMultiple(products);
                        }

                        //copy the equipment details
                        var equipmentDetailTypes = allEquipmentDetailTypes.Where(x => x.EquipmentId == equipment.Id);
                        if (equipmentDetailTypes.Any())
                        {
                            List<EquipmentDetailType> detailTypes = new List<EquipmentDetailType>();
                            foreach (var item in equipmentDetailTypes)
                            {
                                item.Id = 0;
                                item.EquipmentId = newObj.Id;
                                detailTypes.Add(item);
                            }
                            await equipmentDetailTypesRepository.AddMultiple(detailTypes);
                        }

                        // copy refrigerent details
                        var equipmentRefrigerantDetails = allEquipmentRefrigerantDetails.Where(x => x.EquipmentId == equipment.Id);
                        if (equipmentRefrigerantDetails.Any())
                        {
                            List<EquipmentRefrigerantDetail> refrigerantDetails = new List<EquipmentRefrigerantDetail>();
                            foreach (var item in equipmentRefrigerantDetails)
                            {
                                item.Id = 0;
                                item.EquipmentId = newObj.Id;
                                refrigerantDetails.Add(item);
                            }
                            await equipmentRefrigerantDetailRepository.AddMultiple(refrigerantDetails);
                        }

                        // copy refrigerent details
                        var equipmentParts = allEquipmentParts.Where(x => x.EquipmentId == equipment.Id);
                        if (equipmentParts.Any())
                        {
                            List<EquipmentPart> parts = new List<EquipmentPart>();
                            foreach (var item in equipmentParts)
                            {
                                item.Id = 0;
                                item.EquipmentId = newObj.Id;
                                parts.Add(item);
                            }
                            await equipmentPartRepository.AddMultiple(parts);
                        }

                        // #27707 - copy related equipments
                        var relatedEquipmentParts = allEquipmentRelatedParts.Where(x => x.EquipmentId == equipment.Id);
                        if (relatedEquipmentParts.Any())
                        {
                            List<RelatedEquipmentParts> relatedParts = new List<RelatedEquipmentParts>();
                            foreach (var item in relatedEquipmentParts)
                            {
                                item.Id = 0;
                                item.EquipmentId = newObj.Id;
                                relatedParts.Add(item);
                            }
                            await relatedEquipmentPartRepository.AddMultiple(relatedParts);
                        }

                        copiedNewEquipmentIds.Add(newObj.Id);
                    }
                }
            }
            return copiedNewEquipmentIds;
        }

        [HttpPost]
        [Route("clean_up_sharepoint_folders")]
        public async Task<ActionResult<bool>> CleanUpSharePointFolders(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IAuthServices authServices,
            [FromServices] ILoggerManager logger)
        {

            var allEquipments = await _dBRepository.GetAll();
            var userId = authServices.GetUserId();

            foreach (var item in allEquipments)
            {
                try
                {

                    item.SharePoint_Id = null;
                    item.SharePoint_Link = null;
                    var newObj = await sharePointFolderServices.SyncEquipmentFolder(item);
                    await _dBRepository.Update(newObj);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex.ToString());
                }
            }
            return true;
        }

        [HttpPost]
        [Route("get_equipment_rental_calendar_view")]
        public async Task<ActionResult<RentalCalendarView>>  GetRentalCalendarView(
            [FromServices] IDBRepository<RentalSetting> rentalSettingRepo,
            EquipmentResourceViewFilter filter)
        {
            var result = new RentalCalendarView();

            var allRentalEquipments = await _dBRepository.GetMultiple(x => x.AvailableForRental == true);
            //apply main filter here
            if (filter.EquipmentCategoryId > 0)
            {
                allRentalEquipments = allRentalEquipments.Where(x => x.CategoryId == filter.EquipmentCategoryId);
            }

            if (filter.EquipmentTypeId > 0)
            {
                allRentalEquipments = allRentalEquipments.Where(x => x.Type_Id == filter.EquipmentTypeId);
            }

            if (filter.DetailFilters != null && filter.DetailFilters.Any())
            {
                var equipmentIds = allRentalEquipments.Select(x => x.Id).ToList();
                var allEquipmentDetailTypes = await _equipmentDetailTypeRepository.GetMultiple(x => equipmentIds.Contains(x.EquipmentId));

                foreach (var detailFilter in filter.DetailFilters)
                {
                    if (detailFilter.EquipmentDetailId > 0)
                    {
                        var matchingDetailTypeIds = allEquipmentDetailTypes
                            .Where(x => x.EquipmentDetailId == detailFilter.EquipmentDetailId);

                        // Filter by Text value
                        if (!string.IsNullOrEmpty(detailFilter.EquipmentDetailText))
                        {
                            matchingDetailTypeIds = matchingDetailTypeIds.Where(x =>
                                !string.IsNullOrEmpty(x.Text) &&
                                x.Text.Contains(detailFilter.EquipmentDetailText, StringComparison.OrdinalIgnoreCase));
                        }

                        // Filter by Numeric value range
                        if (detailFilter.EquipmentDetailNumericValueFrom.HasValue)
                        {
                            matchingDetailTypeIds = matchingDetailTypeIds.Where(x =>
                                x.NumericValue.HasValue &&
                                x.NumericValue >= detailFilter.EquipmentDetailNumericValueFrom.Value);
                        }

                        if (detailFilter.EquipmentDetailNumericValueTill.HasValue && detailFilter.EquipmentDetailNumericValueTill.Value > 0)
                        {
                            matchingDetailTypeIds = matchingDetailTypeIds.Where(x =>
                                x.NumericValue.HasValue &&
                                x.NumericValue <= detailFilter.EquipmentDetailNumericValueTill.Value);
                        }

                        // Filter by Option values (expects JSON array like ["Pi4ftB6Z3w","ZYKoSJIshe"])
                        if (!string.IsNullOrEmpty(detailFilter.EquipmentDetailOptionValues))
                        {
                            List<string> optionValues;
                            try
                            {
                                optionValues = JsonConvert.DeserializeObject<List<string>>(detailFilter.EquipmentDetailOptionValues) ?? new List<string>();
                            }
                            catch
                            {
                                // Fallback to comma-split if input is not valid JSON
                                optionValues = detailFilter.EquipmentDetailOptionValues
                                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(o => o.Trim())
                                    .ToList();
                            }

                            if (optionValues.Any())
                            {
                                var optionValuesLower = optionValues.Select(o => o.ToLowerInvariant()).ToList();
                                matchingDetailTypeIds = matchingDetailTypeIds.Where(x =>
                                    !string.IsNullOrEmpty(x.OptionValue) &&
                                    optionValuesLower.Contains(x.OptionValue.ToLowerInvariant()));
                            }
                        }

                        var matchingEquipmentIds = matchingDetailTypeIds.Select(x => x.EquipmentId).ToList();
                        allRentalEquipments = allRentalEquipments.Where(x => matchingEquipmentIds.Contains(x.Id));
                    }
                }
            }

            var orders = await getRentalOrders(filter, allRentalEquipments);

            var equipments = await getEquipmentsForRental(allRentalEquipments);

            if (filter.AvailableOnly == true)
            {
                // Filter equipment by AvailableOnDate if specified
                if (filter.AvailableOnDate.HasValue)
                {
                    var availableOnDate = filter.AvailableOnDate.Value.Date;
                    var equipmentIdsRentedOnDate = orders
                        .Where(x => x.RentStart != null && x.RentEnd != null &&
                                availableOnDate >= x.RentStart.Value.Date &&
                                availableOnDate <= x.RentEnd.Value.Date)
                        .Select(x => x.EquipmentId)
                        .ToList();

                    if (equipmentIdsRentedOnDate.Any())
                    {
                        equipments = equipments.Where(x => !equipmentIdsRentedOnDate.Contains(x.Id));
                    }
                }
                //else
                //{
                //    var equipmentIds = orders.Select(x => x.EquipmentId).ToList();
                //    if (equipmentIds.Any())
                //    {
                //        equipments = equipments.Where(x => !equipmentIds.Contains(x.Id));
                //    }
                //}
            }

            var rentalSetting = await rentalSettingRepo.GetSingle(x => x.Id != 0);
            var rentalNameChoices = new List<string>();
            if (rentalSetting != null)
            {
                try
                {
                    rentalNameChoices = JsonConvert.DeserializeObject<List<string>>(rentalSetting.CalendarNameChoices);
                }
                catch
                {
                    rentalNameChoices = new List<string>();
                }
            }
            if (!string.IsNullOrEmpty(filter.Search))
            {
                if (rentalNameChoices != null && rentalNameChoices.Any())
                {
                    equipments = equipments.Where(x => (rentalNameChoices.Contains("machine") && !string.IsNullOrEmpty(x.Machine) && x.Machine.ToLower().Contains(filter.Search.ToLower()))
                                                    || (rentalNameChoices.Contains("number") && !string.IsNullOrEmpty(x.Number) && x.Number.ToLower().Contains(filter.Search.ToLower()))
                                                    || (rentalNameChoices.Contains("serial_number") && !string.IsNullOrEmpty(x.Serial_Number) && x.Serial_Number.ToLower().Contains(filter.Search.ToLower()))
                                                    || (rentalNameChoices.Contains("fabricate_name") && !string.IsNullOrEmpty(x.Fabricate_Name) && x.Fabricate_Name.ToLower().Contains(filter.Search.ToLower()))
                                                    || (rentalNameChoices.Contains("model_name") && !string.IsNullOrEmpty(x.Model_Name) && x.Model_Name.ToLower().Contains(filter.Search.ToLower()))
                                                    || (rentalNameChoices.Contains("pnr") && x.Pnr != null && x.Pnr.ToString().Contains(filter.Search.ToLower()))
                                                    || (rentalNameChoices.Contains("location") && !string.IsNullOrEmpty(x.Location) && x.Location.ToLower().Contains(filter.Search.ToLower()))
                                                    );
                } else
                {

                    equipments = equipments.Where(x => (!string.IsNullOrEmpty(x.Machine) && x.Machine.ToLower().Contains(filter.Search.ToLower())) 
                                                    || (!string.IsNullOrEmpty(x.Serial_Number) && x.Serial_Number.ToLower().Contains(filter.Search.ToLower())));
                }
            }

            if (filter.SortDescending == true)
            {
                equipments = equipments.OrderByDescending(x => x.Id).ToList();
            } else
            {
                equipments = equipments.OrderBy(x => x.Id).ToList();
            }

            result.Equipments = equipments;
            result.RentalOrders = orders;

            return result;
        }

        private async Task<IEnumerable<EquipmentViewForRental>> getEquipmentsForRental(IEnumerable<Equipment> rentalEquipments)
        {
            var allEquipmentProducts = await _equipmentProductRepository.GetAll();
            var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithSalePriceAndVatAndInsuranceRate>();

            var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
            var allEquipmentModels = await _equipmentModelRepository.GetAll();
            
            var result = new List<EquipmentViewForRental>();
            foreach (var equipment in rentalEquipments)
            {
                var equipmentForRentalObj = JsonConvert.DeserializeObject<EquipmentViewForRental>(JsonConvert.SerializeObject(equipment));
                var equipmentProductObj = allEquipmentProducts.FirstOrDefault(x => x.Equipment_Id == equipment.Id && x.IsRentalProduct);
                if (equipmentProductObj != null)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == equipmentProductObj.ProductId);
                    if (productObj != null)
                    {
                        equipmentForRentalObj.ProductSalePrice = productObj.SalesPrice ?? 0;
                        if (equipmentProductObj.PricePeriod == Constants.RENTAL_PRICE_PERIOD_MONTH)
                        {
                            equipmentForRentalObj.ProductSalePrice = equipmentForRentalObj.ProductSalePrice / 31;
                        }

                        equipmentForRentalObj.ProductSalePrice_Month = equipmentForRentalObj.ProductSalePrice * 31;

                        equipmentForRentalObj.ProductInsuranceRate = productObj.InsuranceRate ?? 0;

                        var priceWithInsurance = equipmentForRentalObj.ProductSalePrice + ((equipmentForRentalObj.ProductSalePrice * equipmentForRentalObj.ProductInsuranceRate) / 100);
                        decimal Vat = productObj.VATId ?? 25;
                        equipmentForRentalObj.PriceInclInsuranceAndVat = priceWithInsurance + ((priceWithInsurance * Vat) / 100);
                    }
                }

                if (equipmentForRentalObj.Fabricate_Id != null && equipmentForRentalObj.Fabricate_Id > 0)
                {
                    equipmentForRentalObj.Fabricate_Name = allEquipmentFabricates.FirstOrDefault(x => x.Id == equipmentForRentalObj.Fabricate_Id)?.Name;
                }

                if (equipmentForRentalObj.Model_Id != null && equipmentForRentalObj.Model_Id > 0)
                {
                    equipmentForRentalObj.Model_Name = allEquipmentModels.FirstOrDefault(x => x.Id == equipmentForRentalObj.Model_Id)?.Name;
                }

                equipmentForRentalObj.Title = "";

                result.Add(equipmentForRentalObj);
            }
            return result;
        }

        private async Task<IEnumerable<OrderWithRentalEquipments>> getRentalOrders(EquipmentResourceViewFilter filter, IEnumerable<Equipment> allEquipments)
        {
            List<OrderWithRentalEquipments> result = new List<OrderWithRentalEquipments>();
            var allOrderRentalEquipments = await _orderRentalEquipmentsRepository.GetMultiple(x => x.RentStart != null);
            if(allOrderRentalEquipments != null)
            {
                foreach (var item in allOrderRentalEquipments)
                {
                    if(item.RentEnd == null)
                    {
                        item.RentEnd = filter.End.Date;//need to set this date to end date so that it gets visible on the calendar
                    }
                }
            }
            var orderRentalEquipment = allOrderRentalEquipments.Where(x => x.RentStart != null && x.RentEnd != null &&
                                                                ((x.RentStart >= filter.Start && x.RentStart <= filter.End) ||
                                                                    (x.RentEnd >= filter.Start && x.RentEnd <= filter.End) ||
                                                                    (filter.Start >= x.RentStart && filter.Start <= x.RentEnd) ||
                                                                    (filter.End >= x.RentStart && filter.End <= x.RentEnd))
                                                                );

            var equipmentIds = allEquipments.Select(x => x.Id).ToList();
            orderRentalEquipment = orderRentalEquipment.Where(x => equipmentIds.Contains(x.EquipmentId));

            /*if (filter.AvailableOnly)
            {
                orderRentalEquipment = orderRentalEquipment.Where(x => !(x.RentEnd == null || x.RentEnd.Value.Date >= DateTime.Now.Date));
            }*/

            var rentalEquipmentsOnOrder = new List<OrderWithRentalEquipments>();
            if (orderRentalEquipment.Any())
            {
                var allOrders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndYourReference>();
                var orderStatusList = await _orderStatusListRepository.GetAll();
                var rentalOrderType = await _orderTypeListRepository.GetSingle(x => x.IsRental != null && (bool)x.IsRental);
                var userId = _authServices.GetUserId();
                var allOrderEquipmetns = await _orderEquipmentsRepository.GetAll();
                var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                result = JsonConvert.DeserializeObject<List<OrderWithRentalEquipments>>(JsonConvert.SerializeObject(orderRentalEquipment));


                foreach (var orderRental in result)
                {
                    var orderObj = allOrders.FirstOrDefault(x => x.Id == orderRental.OrderId);
                    if (orderObj != null)
                    {
                        var orderStatusObj = orderStatusList.FirstOrDefault(x => x.Status == orderObj.Status);
                        if (orderStatusObj != null) orderRental.OrderStatusColor = orderStatusObj.Color;
                        orderRental.EquipmentIds = new List<int>();
                        orderRental.Is_User_Included_In_Order = checkUserIncludedInOrder(orderObj, userId);
                        var orderEquipments = allOrderEquipmetns.Where(x => x.Order_Id == orderObj.Id);
                        if (orderEquipments.Any())
                        {
                            orderRental.EquipmentIds = orderEquipments.Select(x => x.Equipment_Id).Distinct().ToList();
                        }
                        orderRental.OrderNumber = orderObj.Number != null ? orderObj.Number.ToString() : string.Empty;
                        orderRental.OrderCustomerName = allCustomers.FirstOrDefault(x => x.Id == orderObj.CustomerId)?.Name;
                        orderRental.OrderCustomerId = orderObj.CustomerId;
                        orderRental.OrderSharepointId = orderObj.SharePoint_Id;
                        orderRental.Your_Reference = orderObj.Your_Reference;

                        if (rentalOrderType != null && orderObj.Type_Id == rentalOrderType.Id)
                        {
                            rentalEquipmentsOnOrder.Add(orderRental);
                        }
                    }
                }
            }

            return rentalEquipmentsOnOrder;
        }

        private bool checkUserIncludedInOrder(DTO_OrderSimplifiedModelWithParticipantsAndSharePointId order, int userId)
        {
            if (order.Responsible_Id == userId)
            {
                return true;
            }
            if (order.ProjectLead_Id == userId)
            {
                return true;
            }
            if (!string.IsNullOrEmpty(order.Participant))
            {
                var orderParticipants = new List<int>();
                try
                {
                    orderParticipants = JsonConvert.DeserializeObject<List<int>>(order.Participant);
                }
                catch
                {
                    orderParticipants = new List<int>();
                }
                if (orderParticipants.Contains(userId))
                {
                    return true;
                }
            }
            return false;
        }

        private async Task<bool> CheckPnrExistsOnAnotherEquipment(int equipmentId, int? pnr)
        {
            bool pnrExistsOnAnother = false;
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true;

            if (equipmenntAsMachine)
            {
                if (pnr != null && pnr > 0)
                {
                    var samePnrEquipment = await _dBRepository.GetSingle(x => x.Id != equipmentId && x.Pnr == pnr);
                    if (samePnrEquipment != null)
                    {
                        pnrExistsOnAnother = true;
                    }
                }
            }
            return pnrExistsOnAnother;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentViewWithBuilding>> Put(
            [FromServices] IModuleFolderServices moduleFolderServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepository,
            [FromServices] IEquipmentReportServices equipmentReportServices,
            int id, EquipmentRequestModel parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var oldAzurePath = obj.AzureSharePath ?? string.Empty;
                var pnrExistsOnAnother = await CheckPnrExistsOnAnotherEquipment(id, parameters.Pnr);
                if (pnrExistsOnAnother)
                {
                    // don't change this message, web has conditions with message content
                    throw new Exception("Pnr Exists with another equipment. Please generate new one");
                }

                parameters = await saveFabricateAndModelFromDigiquipAsset(parameters);

                var newObj = await _dBRepository.Update(parameters);

                // update service contracts if any
                await _equipmentServiceContractRepository.DeleteMultiple(x => x.EquipmentId == newObj.Id);
                if (parameters.ServiceContractId != null && parameters.ServiceContractId.Any())
                {
                    foreach (var serviceContractId in parameters.ServiceContractId)
                    {
                        var equipmentServiceContract = new EquipmentServiceContract
                        {
                            EquipmentId = newObj.Id,
                            ServiceContractId = serviceContractId
                        };
                        await _equipmentServiceContractRepository.Add(equipmentServiceContract);
                    }
                }

                //if the equipment was flagged as Rental EQ earlier, but is been removed now, then set all its products as not rental products
                await equipmentReportServices.RemoveRentalOrNormalProductsWhenFlagChanges(obj, newObj);

                //check for customer building existense
                if (newObj.Building_Id != null && newObj.Customer_Id != null)
                {
                    var customerBuilding = await customerBuildingRepository.GetSingle(x => x.Customer_Id == newObj.Customer_Id
                                    && x.Building_Id == newObj.Building_Id);
                    if (customerBuilding == null)
                    {
                        customerBuilding = new CustomerBuilding();
                        customerBuilding.Building_Id = (int)newObj.Building_Id;
                        customerBuilding.Customer_Id = (int)newObj.Customer_Id;
                        await customerBuildingRepository.Add(customerBuilding);
                    }
                }

                newObj.UpdatedBy = _authServices.GetUserId();
                //sync to sharepoint
                newObj = await moduleFolderServices.SyncEquipmentFolder(newObj);
                newObj = await _dBRepository.Update(newObj);

                var newAzurePath = newObj.AzureSharePath ?? string.Empty;

                //sync to ERP
                await _equipmentHangfireServices.SyncEquipmentsToErp(_authServices.GetDbName(), new List<int> { newObj.Id });
                //read the equipment obj once, after calling sync equipment to erp
                newObj = await _dBRepository.GetById(newObj.Id);

                //add history
                await addHistory(newObj);

                try
                {
                    //if azure path changed, then sync the inspection and document paths
                    if (oldAzurePath != newAzurePath)
                    {
                        oldAzurePath = oldAzurePath.Replace("/", "\\");
                        newAzurePath = newAzurePath.Replace("/", "\\");

                        if (oldAzurePath != newAzurePath)
                        {
                            // have to implement
                            await documentManagementServices.CopyFolder(string.Empty, string.Empty, oldAzurePath, newAzurePath);

                            await moduleFolderServices.SyncEquipmentRelatedInspectionAndDocumentsPaths(newObj.Id);
                        }
                    }

                } 
                catch(Exception ex) 
                {
                    //
                }
                

                EquipmentViewWithBuilding model = new EquipmentViewWithBuilding();
                model = _mapper.Map<EquipmentViewWithBuilding>(newObj);

                if (model.UpdatedBy != null && model.UpdatedBy > 0)
                {
                    model.UpdatedByUser = await userRepository.GetById(model.UpdatedBy ?? 0);
                }

                return model;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_specific_properties/{id}")]
        public async Task<ActionResult<EquipmentViewWithBuilding>> UpdateSpecific(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepository,
            [FromServices] IEquipmentReportServices equipmentReportServices,
            int id, Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var originalObj = CommonHelper.Clone(obj);
                if (parameters.ContainsKey(nameof(Equipment.Pnr).ToLower()))
                {
                    var pnrValue = CommonHelper.ParseStringToInt(parameters[nameof(Equipment.Pnr).ToLower()].ToString());
                    if (pnrValue != 0)
                    {
                        var pnrExistsOnAnother = await CheckPnrExistsOnAnotherEquipment(id, pnrValue);
                        if (pnrExistsOnAnother)
                        {
                            // don't change this message, web has conditions with message content
                            throw new Exception("Pnr Exists with another equipment. Please generate new one");
                        }
                    }
                }

                var newObj = await _dBRepository.Update(obj, parameters);
                
                var updatedEquipmentObj = CommonHelper.Clone(newObj);

                // Serialize both objects to JSON strings and compare
                string originalJson = JsonConvert.SerializeObject(originalObj, Formatting.None);
                string updatedJson = JsonConvert.SerializeObject(updatedEquipmentObj, Formatting.None);
                // Check if any of the properties specified in parameters actually changed
                bool hasChanges = !string.Equals(originalJson, updatedJson, StringComparison.Ordinal);
                if (hasChanges)
                {
                    //if the equipment was flagged as Rental EQ earlier, but is been removed now, then set all its products as not rental products
                    await equipmentReportServices.RemoveRentalOrNormalProductsWhenFlagChanges(obj, newObj);

                    //check for customer building existense
                    if (newObj.Building_Id != null && newObj.Customer_Id != null)
                    {
                        var customerBuilding = await customerBuildingRepository.GetSingle(x => x.Customer_Id == newObj.Customer_Id
                                        && x.Building_Id == newObj.Building_Id);
                        if (customerBuilding == null)
                        {
                            customerBuilding = new CustomerBuilding();
                            customerBuilding.Building_Id = (int)newObj.Building_Id;
                            customerBuilding.Customer_Id = (int)newObj.Customer_Id;
                            await customerBuildingRepository.Add(customerBuilding);
                        }
                    }

                    newObj.UpdatedBy = _authServices.GetUserId();
                    //sync to sharepoint
                    newObj = await sharePointFolderServices.SyncEquipmentFolder(newObj);
                    newObj = await _dBRepository.Update(newObj);

                    await addHistory(newObj);
                    
                    //sync to ERP
                    await _equipmentHangfireServices.SyncEquipmentsToErp(_authServices.GetDbName(), new List<int> { newObj.Id });
                }

                //read the equipment obj once, after calling sync equipment to erp
                newObj = await _dBRepository.GetById(newObj.Id);

                EquipmentViewWithBuilding model = new EquipmentViewWithBuilding();
                model = _mapper.Map<EquipmentViewWithBuilding>(newObj);

                if (model.UpdatedBy != null && model.UpdatedBy > 0)
                {
                    model.UpdatedByUser = await userRepository.GetById(model.UpdatedBy ?? 0);
                }

                return model;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("updatefollowup/{id}")]
        public async Task<ActionResult<bool>> UpdateFollowUp(int id, Equipment equipment)
        {
            bool isSet = false;
            var obj = await _dBRepository.GetById(id);
            if (obj != null && equipment.FollowUp != null)
            {
                obj.FollowUp = equipment.FollowUp;
                await _dBRepository.Update(obj);

                //add history
                await addHistory(obj);

                //sync to ERP
                await _equipmentHangfireServices.SyncEquipmentsToErp(_authServices.GetDbName(), new List<int> { obj.Id });

                isSet = true;
            }
            return isSet;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int id)
        {
            var orderEquipment = await orderEquipmentRepo.GetSingle(x => x.Equipment_Id == id);
            if (orderEquipment != null)
            {
                throw new Exception("Cannot delete! Equipment is used in Orders.");
            }

            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var result = await _dBRepository.Delete(obj, true);

                await dBProcedureRepository.DeleteEquipmentFromPaginationView(obj.Id);

                return result;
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
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                var allOrderEquipments = await orderEquipmentRepo.GetAll();
                foreach (var obj in objs)
                {
                    var orderEquipment = allOrderEquipments.FirstOrDefault(x => x.Equipment_Id == obj.Id);
                    if (orderEquipment != null)
                    {
                        var equipmentRef = !string.IsNullOrEmpty(obj.Number) ? $"'{obj.Number}' " : !string.IsNullOrEmpty(obj.Machine) ? $"'{obj.Machine}' " : string.Empty;
                        throw new Exception($"Cannot delete! Equipment {equipmentRef}is used in Orders.");
                    }

                    await _dBRepository.Delete(obj, true);
                    await dBProcedureRepository.DeleteEquipmentFromPaginationView(obj.Id);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_order_equipment/{order_id}")]
        public async Task<ActionResult<EquipmentViewModel>> GetOrderEquipment(int order_id,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo)
        {
            var orderEquipment = await orderEquipmentRepository.GetSingle(x => x.Order_Id == order_id);
            if (orderEquipment != null)
            {
                var equipment = await _dBRepository.GetById(orderEquipment.Equipment_Id);
                if (equipment != null)
                {
                    EquipmentViewModel model = new EquipmentViewModel();
                    model = _mapper.Map<EquipmentViewModel>(equipment);
                    var modelObj = await equipmentModelRepo.GetSingle(x => x.Id == equipment.Model_Id);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                    var fabObj = await equipmentFabricateRepo.GetSingle(x => x.Id == equipment.Fabricate_Id);
                    if (fabObj != null)
                    {
                        model.Fabricate_Name = fabObj.Name;
                    }
                    return model;
                }
            }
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
            if (model.ids != null && model.ids.Any())
            {
                var objs = await _dBRepository.GetMultiple(x => model.ids.Contains(x.Id));
                if (objs != null && objs.Any())
                {
                    var customerIds = objs.Select(x =>  x.Customer_Id).ToList();
                    var allCustomers = await customerRepo.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPhone>(x => customerIds.Contains(x.Id));
                    var smsList = new List<SmsSendModel>();
                    foreach (var obj in objs)
                    {
                        if (obj.Customer_Id != null)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.Customer_Id);
                            if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                            {
                                var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                                smsModel.ModuleId = (int)ModuleIdConstants.EQUIPMENT;
                                smsModel.RecordId = obj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.EQUIPMENT, obj.Id);
                                smsList.Add(smsModel);
                            }
                        }
                    }

                    if (smsList.Any())
                    {
                        await smsServices.SendMessage(smsList);
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<ProductExportResultModel>> ExportEquipments(EquipmentPaginationRequest paginationRequest)
        {
            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;
            
            var lang = _authServices.GetSystemLang();
            var userId = _authServices.GetUserId();

            return await _equipmentHangfireServices.ExportEquipmentsAsXlsx(_authServices.GetDbName(), paginationRequest, userId, lang);
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(EquipmentBulkUpdate bulkUpdate)
        {
            if (bulkUpdate != null && bulkUpdate.RecordIds.Any() && !string.IsNullOrEmpty(bulkUpdate.EditedProperty))
            {
                var updateableRecords = await _dBRepository.GetMultiple(x => bulkUpdate.RecordIds.Contains(x.Id));
                if (updateableRecords != null && updateableRecords.Any())
                {
                    var userId = _authServices.GetUserId();
                    foreach (var model in updateableRecords)
                    {
                        var oldObj = CommonHelper.Clone(model);

                        if (bulkUpdate.EditedProperty == "next_visit")
                        {
                            model.CalculatedNextVisitDate = bulkUpdate.CalculatedNextVisitDate;
                        }
                        else if (bulkUpdate.EditedProperty == "customer_id")
                        {
                            model.Customer_Id = bulkUpdate.Customer_Id;
                        }
                        else if (bulkUpdate.EditedProperty == "isactive")
                        {
                            model.IsActive = bulkUpdate.IsActive;
                        }
                        else // Bulk update of fields
                        {
                            if (!string.IsNullOrEmpty(bulkUpdate.EditedProperty) && !string.IsNullOrWhiteSpace(bulkUpdate.EditedProperty))
                            {
                                var editedFields = bulkUpdate.EditedProperty.Split(",");
                                if (editedFields != null && editedFields.Length > 0)
                                {
                                    foreach(string fieldName in editedFields)
                                    {
                                        switch(fieldName)
                                        {
                                            case "customer_id":
                                                model.Customer_Id = bulkUpdate.Customer_Id;
                                                break;
                                            case "building_id":
                                                model.Building_Id = bulkUpdate.Building_Id;
                                                break;
                                            case "number":
                                                model.Number = bulkUpdate.Number;
                                                break;
                                            case "machine":
                                                model.Machine = bulkUpdate.Machine;
                                                break;
                                            case "categoryid":
                                                model.CategoryId = bulkUpdate.CategoryId;
                                                break;
                                            case "type_id":
                                                model.Type_Id = bulkUpdate.Type_Id;
                                                break;
                                            case "fabricate_id":
                                                model.Fabricate_Id = bulkUpdate.Fabricate_Id;
                                                break;
                                            case "model_id":
                                                model.Model_Id = bulkUpdate.Model_Id;
                                                break;
                                            case "year":
                                                model.Year = bulkUpdate.Year;
                                                break;
                                            case "hourmeter":
                                                model.HourMeter = bulkUpdate.HourMeter;
                                                break;
                                            case "location":
                                                model.Location = bulkUpdate.Location;
                                                break;
                                            case "daily_checklist_id":
                                                model.Daily_Checklist_Id = bulkUpdate.Daily_Checklist_Id;
                                                break;
                                            case "swl":
                                                model.Swl = bulkUpdate.Swl;
                                                break;
                                            case "deactivatenotification":
                                                model.DeactivateNotification = bulkUpdate.DeactivateNotification;
                                                break;
                                            case "unit_placement":
                                                model.Unit_Placement = bulkUpdate.Unit_Placement;
                                                break;
                                            case "info":
                                                model.Info = bulkUpdate.Info;
                                                break;
                                            case "comment":
                                                model.Comment = bulkUpdate.Comment;
                                                break;
                                            case "isactive":
                                                model.IsActive = bulkUpdate.IsActive;
                                                break;
                                        }
                                    }
                                }
                            }
                            
                        }

                        model.UpdatedBy = userId;
                        var newObj = await _dBRepository.Update(model);
                    }
                }
                return true;
            }
            return false;
        }


        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_profile/{equipment_id}")]
        public async Task<ActionResult<string>> UploadProfile([FromServices] IAzureBlobServices azureBlobServices, int equipment_id)
        {
            var obj = await _dBRepository.GetById(equipment_id);
            if (obj != null)
            {
                var files = Request.Form.Files;
                if (files != null && files.Any())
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

                            if (ModuleImagesHelper.CheckImageIsNotCorrupted(fullPath))
                            {
                                if (!string.IsNullOrEmpty(obj.ProfileImageUrl))
                                {
                                    await azureBlobServices.DeleteFile(obj.ProfileImageUrl);
                                }

                                obj.ProfileImageUrl = await azureBlobServices.UploadFile(fullPath);

                                if (!string.IsNullOrEmpty(obj.ProfileImageUrl))
                                {
                                    await _dBRepository.Update(obj);

                                    return obj.ProfileImageUrl;
                                }
                            }
                            else
                            {
                                throw new Exception("uploaded image is corrupted...!");
                            }

                        }
                    }
                }
                else
                {
                    throw new Exception("Import file is missing!");
                }
            }
            else
            {
                return NotFound();
            }
            return null;
        }

        [HttpGet]
        [Route("check_if_equipment_exists")]
        public async Task<ActionResult<bool>> CheckIfEquipmentExists(int equipmentId, int orderId)
        {
            var relatedObjs = await _orderRentalEquipmentsRepository.GetSingle(x => x.OrderId == orderId && x.EquipmentId == equipmentId);
            return relatedObjs != null;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] IEquipmentReportServices equipmentReportServices)
        {
            var files = Request.Form.Files;
            if (files != null && files.Any())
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
                        await _equipmentHangfireServices.ImportEquipments(_authServices.GetDbName(), _authServices.GetUserId(), fullPath);

                        // await equipmentReportServices.ImportEquipments(fullPath);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return true;
        }


        private async Task addHistory(Equipment obj, string comments = null)
        {
            EquipmentHistory hisitoryObj = new EquipmentHistory();
            hisitoryObj.EquipmentId = obj.Id;
            hisitoryObj.UpdatedOn = DateTime.Now;
            hisitoryObj.UpdatedBy = _authServices.GetUserId();
            if (!string.IsNullOrEmpty(comments))
            {
                hisitoryObj.Comments = comments;
            }
            else
            {
                hisitoryObj.Comments = "Updated";
            }
            await _equipmentHistoriesRepository.Add(hisitoryObj);
        }

        private async Task<int> getNextNumber()
        {
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.MakeEquipmentNumberAutoIncrement != null && (bool)systemConfig.MakeEquipmentNumberAutoIncrement)
            {
                var nextNumber = systemConfig.NextEquipmentNumber ?? 0;

                var lastEquipmentNumber = await _dBProcedureRepository.GetLastEquipmentNumber();

                if (lastEquipmentNumber >= nextNumber)
                {
                    nextNumber = lastEquipmentNumber + 1;
                }
                return nextNumber;
            }
            return 0;
        }

        // we have the same method in equipment hangfire services as well

        private async Task<List<EquipmentViewModel>> GetUnrelatedOrderEquipments(int order_id, bool show_all)
        {
            List<EquipmentViewModel> equipmentsResult = new List<EquipmentViewModel>();
            var orderObj = await _orderRepository.GetById(order_id);
            if (orderObj != null)
            {
                var models = await _equipmentModelRepository.GetAll();
                var fabricates = await _equipmentFabricateRepository.GetAll();
                var equipments = await _dBRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerId>(x => x.IsActive == true);
                if (!show_all)
                {
                    equipments = equipments.Where(x => x.Customer_Id != null && x.Customer_Id == orderObj.CustomerId);
                }
                var relatedObjs = await _orderEquipmentsRepository.GetMultiple(x => x.Order_Id == order_id);
                if (relatedObjs != null && relatedObjs.Count() > 0)
                {
                    var relatedIds = relatedObjs.Select(x => x.Equipment_Id);
                    equipments = equipments.Where(x => !relatedIds.Contains(x.Id));
                }
                foreach (var item in equipments)
                {
                    EquipmentViewModel model = new EquipmentViewModel();
                    model = _mapper.Map<EquipmentViewModel>(item);
                    var modelObj = models.FirstOrDefault(x => x.Id == item.Model_Id);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                    var fabObj = fabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id);
                    if (fabObj != null)
                    {
                        model.Fabricate_Name = fabObj.Name;
                    }
                    equipmentsResult.Add(model);
                }

            }

            return equipmentsResult;
        }

        private async Task<List<EquipmentViewModel>> getEquipmentsRelatedToBuilding(int order_id, int buildingId)
        {
            List<EquipmentViewModel> equipmentsResult = new List<EquipmentViewModel>();
            if (buildingId != 0)
            {
                var orderObj = await _orderRepository.GetById(order_id);
                if (orderObj != null)
                {
                    var models = await _equipmentModelRepository.GetAll();
                    var fabricates = await _equipmentFabricateRepository.GetAll();
                    var equipments = await _dBRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerId>(x => x.IsActive == true && x.Building_Id == buildingId);
                    var relatedObjs = await _orderEquipmentsRepository.GetMultiple(x => x.Order_Id == order_id);
                    if (relatedObjs != null && relatedObjs.Count() > 0)
                    {
                        var relatedIds = relatedObjs.Select(x => x.Equipment_Id);
                        equipments = equipments.Where(x => !relatedIds.Contains(x.Id));
                    }
                    foreach (var item in equipments)
                    {
                        EquipmentViewModel model = new EquipmentViewModel();
                        model = _mapper.Map<EquipmentViewModel>(item);
                        var modelObj = models.FirstOrDefault(x => x.Id == item.Model_Id);
                        if (modelObj != null)
                        {
                            model.Model_Name = modelObj.Name;
                        }
                        var fabObj = fabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id);
                        if (fabObj != null)
                        {
                            model.Fabricate_Name = fabObj.Name;
                        }
                        equipmentsResult.Add(model);
                    }

                }
            }
            return equipmentsResult;
        }

        private async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedOfferEquipmentList(int offer_id, bool show_all = false)
        {
            List<EquipmentViewModel> equipmentsResult = new List<EquipmentViewModel>();
            var offerObj = await _offerRepository.GetById(offer_id);
            if (offerObj != null)
            {
                var models = await _equipmentModelRepository.GetAll();
                var fabricates = await _equipmentFabricateRepository.GetAll();
                var equipments = await _dBRepository.GetMultiple(x => x.IsActive == true);//not changing this, since this might require some changes in front-end as well

                if (!show_all)
                {
                    equipments = equipments.Where(x => x.Customer_Id != null && x.Customer_Id == offerObj.Customer_Id);
                }

                var relatedObjs = await _offerEquipmentsRepository.GetMultiple(x => x.Offer_Id == offer_id);
                if (relatedObjs != null && relatedObjs.Any())
                {
                    var relatedIds = relatedObjs.Select(x => x.Equipment_Id);
                    equipments = equipments.Where(x => !relatedIds.Contains(x.Id));
                }

                foreach (var item in equipments)
                {
                    EquipmentViewModel model = new EquipmentViewModel();
                    model = _mapper.Map<EquipmentViewModel>(item);
                    var modelObj = models.FirstOrDefault(x => x.Id == item.Model_Id);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                    var fabObj = fabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id);
                    if (fabObj != null)
                    {
                        model.Fabricate_Name = fabObj.Name;
                    }
                    equipmentsResult.Add(model);
                }

            }

            return equipmentsResult;
        }

        private async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedRentalEquipmentList(int order_id, bool show_all = false)
        {
            List<EquipmentViewModel> equipmentsResult = new List<EquipmentViewModel>();
            var orderObj = await _orderRepository.GetById(order_id);
            if (orderObj != null)
            {
                var models = await _equipmentModelRepository.GetAll();
                var fabricates = await _equipmentFabricateRepository.GetAll();
                IEnumerable<Equipment> equipments = await _dBRepository.GetMultiple(x => x.AvailableForRental);
                if (!show_all)
                {
                    equipments = equipments.Where(x => x.Customer_Id != null && x.Customer_Id == orderObj.CustomerId);
                }
                var relatedObjs = await _orderRentalEquipmentsRepository.GetMultiple(x => x.OrderId == order_id);
                if (relatedObjs != null && relatedObjs.Count() > 0)
                {
                    //var relatedIds = relatedObjs.Select(x => x.EquipmentId);
                    //equipments = equipments.Where(x => !relatedIds.Contains(x.Id));
                }
                foreach (var item in equipments)
                {
                    EquipmentViewModel model = new EquipmentViewModel();
                    model = _mapper.Map<EquipmentViewModel>(item);
                    var modelObj = models.FirstOrDefault(x => x.Id == item.Model_Id);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                    var fabObj = fabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id);
                    if (fabObj != null)
                    {
                        model.Fabricate_Name = fabObj.Name;
                    }
                    equipmentsResult.Add(model);
                }

            }

            return equipmentsResult;
        }

        private async Task<IEnumerable<EquipmentViewModel>> GetUnrelatedServiceContractEquipmentList(int servicecontract_id, bool show_all = false)
        {
            List<EquipmentViewModel> equipmentsResult = new List<EquipmentViewModel>();
            var serviceContractObj = await _serviceContractRepository.GetById(servicecontract_id);
            if (serviceContractObj != null)
            {
                var models = await _equipmentModelRepository.GetAll();
                var fabricates = await _equipmentFabricateRepository.GetAll();

                List<EquipmentServiceContract> equipmentServiceContracts = (List<EquipmentServiceContract>)await _equipmentServiceContractRepository.GetMultiple(x => x.ServiceContractId == servicecontract_id);
                List<int> equipmentServiceContractIds = equipmentServiceContracts.Select(x => x.EquipmentId).ToList();

                IEnumerable<Equipment> equipments = await _dBRepository.GetMultiple(x => !equipmentServiceContractIds.Contains(x.Id));


                if (!show_all)
                {
                    equipments = equipments.Where(x => x.Customer_Id != null && x.Customer_Id == serviceContractObj.CustomerId);
                }

                foreach (var item in equipments)
                {
                    EquipmentViewModel model = new EquipmentViewModel();
                    model = _mapper.Map<EquipmentViewModel>(item);
                    var modelObj = models.FirstOrDefault(x => x.Id == item.Model_Id);
                    if (modelObj != null)
                    {
                        model.Model_Name = modelObj.Name;
                    }
                    var fabObj = fabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id);
                    if (fabObj != null)
                    {
                        model.Fabricate_Name = fabObj.Name;
                    }
                    equipmentsResult.Add(model);
                }

            }

            return equipmentsResult;
        }

        [HttpPost]
        [Route("sync_eqs_to_erp")]
        public ActionResult<bool> SyncEquipmentToErp(bool sync_only_failed = false)//
        {
            new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => _equipmentHangfireServices.BulkSyncAllEquipmentToErp(_authServices.GetDbName(), sync_only_failed)),
                new Hangfire.States.EnqueuedState("critical")
            );
            return true;
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<IEnumerable<EquipmentSelectSearchResult>>> SearchEquipments([FromBody] EquipmentSearchRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchTerm", request?.SearchTerm ?? "");
            parameters.Add("@customerId", request?.CustomerId ?? 0);
            parameters.Add("@limit", request?.Limit ?? 50);

            var results = await _dBProcedureRepository.SearchEquipments(parameters);
            return Ok(results);
        }
    }
}
