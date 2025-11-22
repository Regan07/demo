using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderChecklistsController : ControllerBase
    {
        private readonly IDBRepository<OrderChecklist> _dBRepository;
        private readonly ILoggerManager _logger;
        private readonly IDBProcedureRepository _dbRepositoryProcedure;
        private readonly IChecklistServices _checklistServices;
        public OrderChecklistsController(IDBRepository<OrderChecklist> dBRepository,
            IDBProcedureRepository dbRepositoryProcedure,
            IChecklistServices checklistServices,
            ILoggerManager logger)
        {
            _dBRepository = dBRepository;
            _logger = logger;
            _dbRepositoryProcedure = dbRepositoryProcedure;
            _checklistServices = checklistServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderChecklist>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }


        //[HttpGet]
        //[Route("get_all_module_checklists")]
        //public async Task<ActionResult<List<AllModulesChecklists>>> GetAllModuleChecklists(
        //    [FromServices] IDBRepository<Equipment> equipmentRepository,
        //    [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
        //    [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
        //    [FromServices] IDBRepository<User> usersRepository,
        //    [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
        //    [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
        //    [FromServices] IDBRepository<DrainFill> drainFillRepository,
        //    [FromServices] IDBRepository<Order> orderRepository,
        //    [FromServices] IDBRepository<Offer> offerRepository,
        //    [FromServices] IDBRepository<OfferChecklist> offerChecklistsRepository,
        //    [FromServices] IDBRepository<Product> productsRepository,
        //    [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
        //    [FromServices] IDBRepository<Event> eventRepository,
        //    [FromServices] IAuthServices authServices,
        //    [FromServices] IMapper mapper)
        //{
        //    List<AllModulesChecklists> checklists = new List<AllModulesChecklists>();
        //    var userId = authServices.GetUserId();
        //    /*Take all checklist template items*/
        //    var checklistTemplates = await checklistTemplatesRepository.GetAll();
        //    var orderChecklists = await _dBRepository.GetAll();
        //    var offerChecklists = await offerChecklistsRepository.GetAll();

        //    List<AllModuleChecklistCommonModule> allModuleChecklists = new List<AllModuleChecklistCommonModule>();
        //    allModuleChecklists.AddRange(mapper.Map<List<AllModuleChecklistCommonModule>>(orderChecklists));
        //    allModuleChecklists.AddRange(mapper.Map<List<AllModuleChecklistCommonModule>>(offerChecklists));

        //    var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
        //    var models = await equipmentModelRepo.GetAll();
        //    var fabricates = await equipmentFabricateRepo.GetAll();
        //    var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
        //    var allOrders = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointId>();
        //    var allOffers = await offerRepository.GetAllWithProjection<DTO_OfferSimplifiedModelWithProjectId>();
        //    var allDeviations = await eventRepository.GetAll();

        //    foreach (var item in allModuleChecklists)
        //    {
        //        AllModulesChecklists checklist = new AllModulesChecklists();
        //        checklist.Checklist_Id = item.Checklist_Id;
        //        checklist.Form_Id = item.Form_Id;
        //        checklist.Status = item.Status ?? 0;
        //        checklist.Id = item.Id;
        //        checklist.Name = item.Name;
        //        checklist.Order_Id = item.Order_Id;
        //        checklist.Offer_Id = item.Offer_Id;
        //        if (checklist.Order_Id > 0) checklist.ChecklistModule = (int)ModuleIdConstants.ORDER;
        //        else if (checklist.Offer_Id > 0) checklist.ChecklistModule = (int)ModuleIdConstants.OFFER;
        //        var orderObj = allOrders.FirstOrDefault(x => x.Id == item.Order_Id);
        //        if (orderObj != null)
        //        {
        //            checklist.Order_Number = orderObj.Number;
        //            checklist.Order_Name = orderObj.Name;
        //            checklist.Is_User_Included_In_Order = checkUserIncludedInOrder(orderObj, userId);
        //        }

        //        var offerObj = allOffers.FirstOrDefault(x => x.Id == item.Offer_Id);
        //        if (offerObj != null)
        //        {
        //            checklist.Offer_Number = offerObj.Number;
        //            checklist.Offer_Name = offerObj.Name;
        //            checklist.Is_User_Included_In_Order = offerObj.ProjectLead_Id == userId;
        //        }
        //        checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
        //        checklist.NameEdited = item.NameEdited;
        //        checklist.HasOpenDeviation = item.HasOpenDeviation;
        //        checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
        //        checklist.ShowWarningForOverview = item.ShowWarningForOverview ?? false;
        //        checklist.OrderOverviewProducts = item.OrderOverviewProducts;
        //        checklist.Updated_On = item.Updated_On;
        //        checklist.Updated_By = item.Updated_By ?? 0;
        //        var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
        //        if (userobj != null)
        //        {
        //            checklist.Updated_By_Name = userobj.Name;
        //            checklist.Updated_By_Initial = userobj.Initial;
        //        }
        //        checklist.Created_On = item.Created_On;
        //        checklist.Created_By = item.Created_By ?? 0;
        //        var createdUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
        //        if (createdUserobj != null)
        //        {
        //            checklist.Created_By_Name = createdUserobj.Name;
        //            checklist.Created_By_Initial = createdUserobj.Initial;
        //        }
        //        /* Set template obj */
        //        var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
        //        if (checklistTemplate != null)
        //        {
        //            checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
        //            checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
        //            checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
        //            checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
        //            checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
        //            checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false;
        //            checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
        //            checklist.AllowCustomizedChecklistDownloadName = checklistTemplate.AllowCustomizedChecklistDownloadName;
        //            checklist.CustomizedChecklistDownloadName = checklistTemplate.CustomizedChecklistDownloadName;
        //            checklist.Checklist_Template_Id = checklistTemplate.Id;
        //        }

        //        if (item.DeviationId != null && item.DeviationId != 0)
        //        {
        //            checklist.DeviationId = item.DeviationId;
        //            var deviationObj = allDeviations.FirstOrDefault(x => x.Id == item.DeviationId);
        //            if (deviationObj != null)
        //            {
        //                checklist.DeviationNumber = deviationObj.AutoNumber;
        //                checklist.DeviationTitle = deviationObj.Title;
        //            }
        //        }

        //        checklists.Add(checklist);
        //    }

        //    var equipmentChecklists = await equipmentChecklistRepository.GetAll();
        //    var equipments = await equipmentRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithMachineAndSharePointId>();
        //    foreach (var item in equipmentChecklists)
        //    {
        //        AllModulesChecklists checklist = new AllModulesChecklists();
        //        checklist.ChecklistModule = (int)ModuleIdConstants.EQUIPMENT;//equipment
        //        checklist.Checklist_Id = item.Checklist_Id;
        //        checklist.Form_Id = item.Form_Id;
        //        checklist.Status = item.Status ?? 0;
        //        checklist.Id = item.Id;
        //        checklist.Name = item.Name;
        //        checklist.Equipment_Id = item.Equipment_Id;
        //        checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
        //        checklist.HasOpenDeviation = item.HasOpenDeviation;
        //        checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
        //        checklist.NameEdited = item.NameEdited;

        //        var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.Equipment_Id);
        //        if (equipmentObj != null)
        //        {
        //            checklist.Equipment_Name = equipmentObj.Machine;
        //            checklist.Equipment_Number = equipmentObj.Number;
        //            checklist.Equipment_Serial_Number = equipmentObj.Serial_Number;
        //            checklist.Equipment_Barcode = equipmentObj.Barcode;
        //            checklist.Equipment_SharePoint_Id = equipmentObj.SharePoint_Id;

        //            var orderObj = allOrders.FirstOrDefault(x => x.Id == item.Order_Id);
        //            // dont set order id, equipment id both value, because in web, they using the difference
        //            if (orderObj != null)
        //            {
        //                checklist.Is_User_Included_In_Order = checkUserIncludedInOrder(orderObj, userId);
        //            }

        //            var offerObj = allOffers.FirstOrDefault(x => x.Id == item.Offer_Id);
        //            if (offerObj != null)
        //            {
        //                checklist.Is_User_Included_In_Order = offerObj.ProjectLead_Id == userId; ;
        //            }

        //            var modelObj = models.FirstOrDefault(x => x.Id == equipmentObj.Model_Id);
        //            if (modelObj != null)
        //            {
        //                checklist.Equipment_Model_Name = modelObj.Name;
        //            }
        //            var fabObj = fabricates.FirstOrDefault(x => x.Id == equipmentObj.Fabricate_Id);
        //            if (fabObj != null)
        //            {
        //                checklist.Equipment_Fabricate_Name = fabObj.Name;
        //            }
        //        }
        //        checklist.Order_Id = item.Order_Id ?? 0;
        //        checklist.Offer_Id = item.Offer_Id ?? 0;
        //        checklist.Updated_On = item.Updated_On;
        //        checklist.Updated_By = item.Updated_By ?? 0;
        //        var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
        //        if (userobj != null)
        //        {
        //            checklist.Updated_By_Name = userobj.Name;
        //            checklist.Updated_By_Initial = userobj.Initial;
        //        }
        //        checklist.Created_On = item.Created_On;
        //        checklist.Created_By = item.Created_By ?? 0;
        //        var createdUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
        //        if (createdUserobj != null)
        //        {
        //            checklist.Created_By_Name = createdUserobj.Name;
        //            checklist.Created_By_Initial = createdUserobj.Initial;
        //        }
        //        var drainAndFill = await drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
        //        if (drainAndFill != null)
        //        {
        //            var drainAndFillView = mapper.Map<DrainFillViewModel>(drainAndFill);
        //            var drainProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.DrainProductId);
        //            if (drainProduct != null)
        //            {
        //                drainAndFillView.DrainProductNumber = drainProduct.Number;
        //            }
        //            var fillProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.FillProductId);
        //            if (fillProduct != null)
        //            {
        //                drainAndFillView.FillProductNumber = fillProduct.Number;
        //            }
        //            checklist.DrainFill = drainAndFillView;
        //        }
        //        /* Set template obj */
        //        var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
        //        if (checklistTemplate != null)
        //        {
        //            checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
        //            checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
        //            checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
        //            checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
        //            checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
        //            checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false;
        //            checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
        //            checklist.Checklist_Template_Id = checklistTemplate.Id;
        //        }

        //        if (item.DeviationId != null && item.DeviationId != 0)
        //        {
        //            checklist.DeviationId = item.DeviationId;
        //            var deviationObj = allDeviations.FirstOrDefault(x => x.Id == item.DeviationId);
        //            if (deviationObj != null)
        //            {
        //                checklist.DeviationNumber = deviationObj.AutoNumber;
        //                checklist.DeviationTitle = deviationObj.Title;
        //            }
        //        }

        //        checklists.Add(checklist);
        //    }

        //    return checklists;
        //}

        //private bool checkUserIncludedInOrder(DTO_OrderSimplifiedModelWithParticipantsAndSharePointId order, int userId)
        //{
        //    if (order.Responsible_Id == userId)
        //    {
        //        return true;
        //    }
        //    if (order.ProjectLead_Id == userId)
        //    {
        //        return true;
        //    }
        //    if (!string.IsNullOrEmpty(order.Participant))
        //    {
        //        var orderParticipants = new List<int>();
        //        try
        //        {
        //            orderParticipants = JsonConvert.DeserializeObject<List<int>>(order.Participant);
        //        }
        //        catch
        //        {
        //            orderParticipants = new List<int>();
        //        }
        //        if (orderParticipants.Contains(userId))
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}


        [HttpGet]
        [Route("get_order_equipment_checklists/{order_id}")]
        public async Task<ActionResult<List<OrderEquipmentChecklist>>> GetOrderAndEquipmentChecklists(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<DrainFill> drainFillRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            [FromServices] IDBRepository<Event> eventsRepository,
            [FromServices] IDBRepository<SystemCertificate> systemCertificateRepository,
            [FromServices] IMapper mapper,
            int order_id, bool for_invoice_attachment = false)
        {
            List<OrderEquipmentChecklist> checklists = new List<OrderEquipmentChecklist>();
            /*Take all checklist template items*/
            var checklistTemplates = await checklistTemplatesRepository.GetAll();
            var orderChecklists = await _dBRepository.GetMultiple(x => x.Order_Id == order_id);
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var models = await equipmentModelRepo.GetAll();
            var fabricates = await equipmentFabricateRepo.GetAll();
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            var allDeviations = await eventsRepository.GetAll();
            var systemCertificates = await systemCertificateRepository.GetAll();

            foreach (var item in orderChecklists)
            {
                OrderEquipmentChecklist checklist = new OrderEquipmentChecklist();
                checklist.ChecklistModule = (int)ModuleIdConstants.ORDER;
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Status = item.Status ?? 0;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Order_Id = item.Order_Id;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                checklist.NameEdited = item.NameEdited;
                checklist.HasOpenDeviation = item.HasOpenDeviation;
                checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
                checklist.MachineServiceRadioStatus = item.MachineServiceRadioStatus;
                checklist.ShowWarningForOverview = item.ShowWarningForOverview ?? false;
                checklist.OrderOverviewProducts= item.OrderOverviewProducts;
                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By ?? 0;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                checklist.Created_On = item.Created_On;
                checklist.Created_By = item.Created_By ?? 0;
                var createdByUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                if (createdByUserobj != null)
                {
                    checklist.Created_By_Name = createdByUserobj.Name;
                    checklist.Created_By_Initial = createdByUserobj.Initial;
                }
                /* Set template obj */
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                    checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                    checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                    checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                    checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false;
                    checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                    checklist.AllowCustomizedChecklistDownloadName = checklistTemplate.AllowCustomizedChecklistDownloadName;
                    checklist.CustomizedChecklistDownloadName = checklistTemplate.CustomizedChecklistDownloadName;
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

                if (item.DeviationId != null && item.DeviationId != 0)
                {
                    checklist.DeviationId = item.DeviationId;
                    var deviationObj = allDeviations.FirstOrDefault(x => x.Id == item.DeviationId);
                    if (deviationObj != null)
                    {
                        checklist.DeviationNumber = deviationObj.AutoNumber;
                        checklist.DeviationTitle = deviationObj.Title;
                    }
                }

                checklists.Add(checklist);
            }

            var orderEquipments = await orderEquipmentRepository.GetMultiple(x => x.Order_Id == order_id);
            if (orderEquipments != null && orderEquipments.Count() > 0)
            {
                var orderEquipmentIds = orderEquipments.Select(x => x.Equipment_Id).ToList();
                List<EquipmentChecklist> equipmentChecklists = new List<EquipmentChecklist>();
                if(for_invoice_attachment)
                {
                    var equipmentChecklistsEnum = await equipmentChecklistRepository.GetMultiple(x => orderEquipmentIds.Contains(x.Equipment_Id) && x.Order_Id != null && x.Order_Id == order_id);
                    if(equipmentChecklistsEnum != null)
                    {
                        equipmentChecklists = equipmentChecklistsEnum.ToList();
                    }
                }
                else
                {
                    var equipmentChecklistsEnum = await equipmentChecklistRepository.GetMultiple(x => x.Order_Id == order_id);
                    if(equipmentChecklistsEnum != null)
                    {
                        equipmentChecklists = equipmentChecklistsEnum.ToList();
                    }
                }
                var equipments = await equipmentRepository.GetMultiple(x => orderEquipmentIds.Contains(x.Id));
                foreach (var equipment in equipments)
                {
                    var currentEquipmentChecklists = equipmentChecklists.Where(x => x.Equipment_Id == equipment.Id);
                    foreach (var item in currentEquipmentChecklists)
                    {
                        OrderEquipmentChecklist checklist = new OrderEquipmentChecklist();
                        checklist.ChecklistModule = (int)ModuleIdConstants.EQUIPMENT;
                        checklist.Checklist_Id = item.Checklist_Id;
                        checklist.Form_Id = item.Form_Id;
                        checklist.Status = item.Status ?? 0;
                        checklist.Id = item.Id;
                        checklist.Name = item.Name;
                        checklist.NameEdited = item.NameEdited;
                        checklist.Equipment_Id = item.Equipment_Id;
                        checklist.Equipment_Name = equipment.Machine;
                        checklist.Equipment_Number = equipment.Number;
                        checklist.Equipment_Serial_Number = equipment.Serial_Number;
                        checklist.Equipment_Barcode = equipment.Barcode;
                        checklist.Equipment_SharePoint_Id = equipment.SharePoint_Id;
                        checklist.Equipment_HourMeter = equipment.HourMeter;
                        checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                        checklist.HasOpenDeviation = item.HasOpenDeviation;
                        checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
                        checklist.MachineServiceRadioStatus = item.MachineServiceRadioStatus;
                        var modelObj = models.FirstOrDefault(x => x.Id == equipment.Model_Id);
                        if (modelObj != null)
                        {
                            checklist.Equipment_Model_Name = modelObj.Name;
                        }
                        var fabObj = fabricates.FirstOrDefault(x => x.Id == equipment.Fabricate_Id);
                        if (fabObj != null)
                        {
                            checklist.Equipment_Fabricate_Name = fabObj.Name;
                        }

                        // checklist.Order_Id = item.Order_Id ?? 0;
                        checklist.Updated_On = item.Updated_On;
                        checklist.Updated_By = item.Updated_By ?? 0;
                        var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                        if (userobj != null)
                        {
                            checklist.Updated_By_Name = userobj.Name;
                            checklist.Updated_By_Initial = userobj.Initial;
                        }
                        checklist.Created_On = item.Created_On;
                        checklist.Created_By = item.Created_By ?? 0;
                        var createdByUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                        if (createdByUserobj != null)
                        {
                            checklist.Created_By_Name = createdByUserobj.Name;
                            checklist.Created_By_Initial = createdByUserobj.Initial;
                        }
                        var drainAndFill = await drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
                        if (drainAndFill != null)
                        {
                            var drainAndFillView = mapper.Map<DrainFillViewModel>(drainAndFill);
                            var drainProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.DrainProductId);
                            if (drainProduct != null)
                            {
                                drainAndFillView.DrainProductNumber = drainProduct.Number;
                            }
                            var fillProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.FillProductId);
                            if (fillProduct != null)
                            {
                                drainAndFillView.FillProductNumber = fillProduct.Number;
                            }
                            checklist.DrainFill = drainAndFillView;
                        }

                        if (item.DeviationId != null && item.DeviationId != 0)
                        {
                            checklist.DeviationId = item.DeviationId;
                            var deviationObj = allDeviations.FirstOrDefault(x => x.Id == item.DeviationId);
                            if (deviationObj != null)
                            {
                                checklist.DeviationNumber = deviationObj.AutoNumber;
                                checklist.DeviationTitle = deviationObj.Title;
                            }
                        }

                        /* Set template obj */
                        var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                        if (checklistTemplate != null)
                        {
                            checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                            checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                            checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                            checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                            checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                            checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false;
                            checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                            checklist.AllowCustomizedChecklistDownloadName = checklistTemplate.AllowCustomizedChecklistDownloadName;
                            checklist.CustomizedChecklistDownloadName = checklistTemplate.CustomizedChecklistDownloadName;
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

                        checklists.Add(checklist);
                    }
                }
            }

            return checklists;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<OrderChecklist>> Post(
            [FromServices] IAuthServices authServices,
            OrderEquipmentChecklistRenameModel model)
        {
            if (!string.IsNullOrEmpty(model.Name))
            {
                var checklistObj = await _dBRepository.GetById(model.Id);
                if (checklistObj != null)
                {
                    checklistObj.Updated_On = DateTime.Now;
                    checklistObj.NameEdited = model.NameEdited;
                    checklistObj.Name = model.Name;
                    checklistObj.Updated_By = authServices.GetUserId();
                    return await _dBRepository.Update(checklistObj);
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                throw new Exception("Name Required");
            }
        }

        [HttpPost]
        public async Task<ActionResult<OrderChecklist>> Post(
            [FromServices] IUserAccessService userAccessServices,
            [FromServices] IAuthServices authServices,
            OrderChecklist obj)
        {
            var userId = authServices.GetUserId();
            obj.Created_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = userId;
            obj.Created_By_CertificateNumber = await userAccessServices.GetUserCertificateNumber(userId);
            var newObj = await _dBRepository.Add(obj);

            await _checklistServices.SyncChecklistName((int)ModuleIdConstants.ORDER, newObj.Id);
            
            newObj = await _dBRepository.GetById(newObj.Id);

            return newObj;
        }

        [HttpGet]
        [Route("move_to_order/{id}/{order_id}")]
        public async Task<ActionResult<bool>> MoveToOrder(int id, int order_id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Order_Id = order_id;
                await _dBRepository.Update(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderChecklist>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            int id, ChecklistSaveModel<OrderChecklist> checklistSaveModel)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null)
                {
                    if (checklistObj.Status != null) obj.Status = checklistObj.Status;
                    obj.HasOpenDeviation = checklistObj.HasOpenDeviation;
                    if (checklistObj.DeviationId != null) obj.DeviationId = checklistObj.DeviationId;
                    obj.ChecklistProgressPercentage = checklistObj.ChecklistProgressPercentage;
                    obj.ShowWarningForOverview = checklistObj.ShowWarningForOverview;
                    obj.OrderOverviewProducts = checklistObj.OrderOverviewProducts;
                    obj.MachineServiceRadioStatus = checklistObj.MachineServiceRadioStatus;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                await _checklistServices.SyncChecklistName((int)ModuleIdConstants.ORDER, newObj.Id);

                newObj = await _dBRepository.GetById(newObj.Id);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    //upload to sharepoint
                    var orderObj = await orderRepository.GetById(obj.Order_Id);

                    if (orderObj != null && !string.IsNullOrEmpty(checklistSaveModel.ReportFileName))
                    {
                        string filename = $"{orderObj.Number}-{DateTime.Now.ToString("dd.MM.yyyyHH:mm")}";

                        var userObj = await userRepository.GetById(obj.Updated_By ?? 0);
                        if (userObj != null)
                        {
                            filename = filename + "-" + userObj.Initial ?? string.Empty;
                        }
                        filename = filename + "-" + obj.Name;

                        filename = CommonHelper.getSafeNameForSharepoint(filename);
                        filename = filename + ".pdf";
                        string pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), filename);

                        if (await checklistApiServices.IsChecklistCreatedOnDigitool(newObj.Checklist_Template_Id ?? 0))
                        {
                            pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), checklistSaveModel.ReportFileName);
                        }
                        else
                        {
                            pdfFile = await checklistApiServices.DownloadFile(checklistSaveModel.ReportFileName, pdfFile);
                        }

                        if (System.IO.File.Exists(pdfFile))
                        {
                            orderObj = await sharePointFolderServices.SyncOrderFolder(orderObj);
                            await orderRepository.Update(orderObj);

                            string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                            var checklistFolderPath = await documentManagementServices.FindOrCreateFolder(orderObj.SharePoint_Id, orderObj.AzureSharePath, subFolderName);
                            if (!string.IsNullOrEmpty(checklistFolderPath))
                            {
                                var uploadedFile = await documentManagementServices.UploadFile(checklistFolderPath, pdfFile, new Dictionary<string, object>());
                                if (uploadedFile != null)
                                {
                                    newObj.SharePoint_Id = uploadedFile.SharePointId;
                                    newObj.AzureSharePath = uploadedFile.AzurePath;
                                    await _dBRepository.Update(newObj);
                                }
                            }
                        }
                        else
                        {
                            throw new Exception("No report file is found!");
                        }
                    }
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_updatedon/{id}")]
        public async Task<ActionResult<OrderChecklist>> UpdateUpdatedOn(int id, OrderChecklist record)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Updated_On = record.Updated_On;
                return await _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IAuthServices authServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                _logger.LogInfo($"{authServices.GetUserId()} is deletes checklist id: {obj.Id}, name: {obj.Name}");
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IAuthServices authServices,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var checklists = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var checklist in checklists)
                {
                    _logger.LogInfo($"{authServices.GetUserId()} is deletes checklist id: {checklist.Id}, name: {checklist.Name}");
                    await _dBRepository.Delete(checklist);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

    }
}