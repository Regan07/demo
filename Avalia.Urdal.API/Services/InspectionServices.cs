using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using Spire.Doc.Interface;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class InspectionServices : IInspectionServices
    {
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<InspectionChecklist> _inspectionChecklistRepository;
        private readonly IDBRepository<EquipmentInspectionDetail> _equipmentInspectionDetailRepository;
        private readonly IDBRepository<InspectionControlType> _inspectionControlTypeRepository;
        private readonly IDBRepository<UserSignature> _userSignatureRepo;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<DrainFill> _drainFillRepository;
        private readonly IDBRepository<OrderHourPricing> _orderHourPricingRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<UserSignature> _userSignatureRepository;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingsRepository;
        private readonly IDBRepository<InspectionHistory> _inspectionHistoryRepository;
        private readonly ISyncForIntegrations _syncForIntegrationService;

        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly int _userId = -1;
        public InspectionServices(
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepository,
            IDBRepository<InspectionControlType> inspectionControlTypeRepository,
            IDBRepository<InspectionChecklist> inspectionChecklistRepository,
            IDBRepository<UserSignature> userSignatureRepo,
            IDBRepository<Order> orderRepository,
            IDBRepository<DrainFill> drainFillRepository,
            IDBRepository<OrderHourPricing> orderHourPricingRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<UserSignature> userSignatureRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CommonSetting> commonSettingsRepository,
            IDBRepository<InspectionHistory> inspectionHistoryRepository,
            ISyncForIntegrations syncForIntegrationService,

            IAzureBlobServices azureBlobServices,
            IAuthServices authServices,
            IChecklistApiServices checklistApiServices,
            IModuleFolderServices sharePointFolderServices,
            IDocumentManagementServices documentManagementServices,
            IDBProcedureRepository dBProcedureRepository,
            IOrderOverviewServices orderOverviewServices,
            IChecklistApiConfiguration checklistApiConfiguration
            )
        {
            _userId = authServices.GetUserId();
            _orderEquipmentRepository = orderEquipmentRepository;
            _inspectionChecklistRepository = inspectionChecklistRepository;
            _equipmentRepository = equipmentRepository;
            _checklistRepository = checklistRepository;
            _userSignatureRepo = userSignatureRepo;
            _orderRepository = orderRepository;
            _drainFillRepository = drainFillRepository;
            _orderHourPricingRepository = orderHourPricingRepository;
            _usersRepository = usersRepository;
            _inspectionControlTypeRepository = inspectionControlTypeRepository;
            _equipmentInspectionDetailRepository = equipmentInspectionDetailRepository;
            _userSignatureRepository = userSignatureRepository;

            _azureBlobServices = azureBlobServices;

            _sharePointFolderServices = sharePointFolderServices;
            _inspectionRepository = inspectionRepository;
            _checklistApiServices = checklistApiServices;
            _documentManagementServices = documentManagementServices;
            _dBProcedureRepository = dBProcedureRepository;

            _orderOverviewServices = orderOverviewServices;
            _checklistApiConfiguration = checklistApiConfiguration;

            _authServices = authServices;
            _translationRepository = translationRepository;
            _commonSettingsRepository = commonSettingsRepository;
            _inspectionHistoryRepository = inspectionHistoryRepository;
            _syncForIntegrationService = syncForIntegrationService;
        }

        public DynamicParameters GetPaginationParams(InspectionSearchRequest paginationRequest)
        {
            int start = paginationRequest.page;
            if (paginationRequest.rowsPerPage < 0) paginationRequest.rowsPerPage = Int32.MaxValue;
            int length = paginationRequest.rowsPerPage;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }
            string searchTerm = string.Empty;
            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);


            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);

            var status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Any())
            {
                status = JsonConvert.SerializeObject(paginationRequest.Status);
            }
            parameters.Add("@status", status);
            // parameters.Add("@status", paginationRequest.Status ?? string.Empty);
            

            parameters.Add("@withoutOrderOnly", paginationRequest.WithoutOrderOnly == true ? 1 : 0);

            parameters.Add("@equipmentId", paginationRequest.EquipmentId ?? 0);
            parameters.Add("@orderId", paginationRequest.OrderId ?? 0);
            parameters.Add("@customerId", paginationRequest.CustomerId ?? 0);
            parameters.Add("@inspectedBy", paginationRequest.InspectedBy ?? 0);


            var orderDepartmentIds = string.Empty;
            if (paginationRequest.OrderDepartmentIds != null && paginationRequest.OrderDepartmentIds.Any())
            {
                orderDepartmentIds = JsonConvert.SerializeObject(paginationRequest.OrderDepartmentIds);
            }
            parameters.Add("@orderDepartmentIds", orderDepartmentIds);

            parameters.Add("@inspectionDateFrom", paginationRequest.InspectionDate_From);
            parameters.Add("@inspectionDateTill", paginationRequest.InspectionDate_Till);

            parameters.Add("@nextInspectionDateFrom", paginationRequest.NextInspectionDate_From);
            parameters.Add("@nextInspectionDateTill", paginationRequest.NextInspectionDate_Till);

            parameters.Add("@orderDateFrom", paginationRequest.OrderDate_From);
            parameters.Add("@orderDateTill", paginationRequest.OrderDate_Till);

            parameters.Add("@havingOrderFilter", paginationRequest.HavingOrderFilter ?? -1);

            parameters.Add("@typeId", paginationRequest.TypeId ?? 0);

            parameters.Add("@workTypeId", paginationRequest.WorkTypeId ?? 0);

            parameters.Add("@equipmentareaid", paginationRequest.EquipmentAreaId ?? 0);

            return parameters;
        }

        public async Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId)
        {
            var allInspectionDetails = await _dBProcedureRepository.ReadEquipmentInspectionDetails(equipmentId);
            
            return allInspectionDetails;
        }

        public async Task<SharePointIdAndAzurePath> UploadInspectionHistoryPdfToDMS(Inspection inspection, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string pdfPath = Path.Combine(tempDir, fileName);
            if (File.Exists(pdfPath) && inspection.ControlNumber != null)
            {
                string parentId = inspection.SharePoint_Id;
                if (string.IsNullOrEmpty(parentId))
                {
                    parentId = inspection.AzureSharePath;
                }
                if (!string.IsNullOrEmpty(parentId))
                {
                    string respectiveinspectionPath = await _documentManagementServices.FindOrCreateFolder(inspection.SharePoint_Id, inspection.AzureSharePath, Constants.INSPECTION_HISTORY);
                    if (!string.IsNullOrEmpty(respectiveinspectionPath))
                    {
                        var result = await _documentManagementServices.UploadFile(respectiveinspectionPath, pdfPath, null);
                        return result;
                    }
                }
            }
            return null;
        }


        public async Task<List<Inspection>> CreateInspectionsFromEquipment(CreateOrderFromEquipmentsModel model)
        {
            var createdInspections = new List<Inspection>();
            if (model != null && model.EquipmentIds != null && model.EquipmentIds.Any())
            {
                var allEquipments = await _equipmentRepository.GetMultiple(x => model.EquipmentIds.Contains(x.Id));
                var allEquipmentInspectionDetails = await _equipmentInspectionDetailRepository.GetMultiple(x => model.EquipmentIds.Contains(x.EquipmentId) && x.ControlTypeId == model.ControlTypeId);

                foreach (var equipment in allEquipments)
                {
                    var equipmentInspectionDetail = allEquipmentInspectionDetails.FirstOrDefault(x => x.EquipmentId == equipment.Id);
                    if (equipmentInspectionDetail != null)
                    {
                        var inspection = await createInspectionUsingEquipment(equipment, equipmentInspectionDetail, model.OrderId ?? 0, model.InspectionDate, model.InspectionBy, model.WorkTypeId ?? 0);
                        if (inspection != null) createdInspections.Add(inspection);
                    }
                }
            }

            return createdInspections;
        }

        public async Task UpdateOrderEquipmentRelation(Inspection newObj, bool isDelete = false)
        {
            // #23456:
            var orderEquipment = await _orderEquipmentRepository.GetSingle(x => x.Inspection_Id == newObj.Id);
            if (orderEquipment != null)
            {
                if (isDelete)
                {
                    await _orderEquipmentRepository.Delete(orderEquipment);
                }
                else
                {
                    if (newObj.OrderId != null && newObj.OrderId > 0)
                    {
                        orderEquipment.Order_Id = newObj.OrderId ?? 0;
                        orderEquipment = await _orderEquipmentRepository.Update(orderEquipment);
                    }
                    else
                    {
                        await _orderEquipmentRepository.Delete(orderEquipment);
                    }
                }
            }
            else
            {
                if (newObj.EquipmentId != null && newObj.EquipmentId > 0 && newObj.OrderId != null && newObj.OrderId > 0)
                {
                    if (orderEquipment == null)
                    {
                        orderEquipment = new OrderEquipment()
                        {
                            Order_Id = newObj.OrderId ?? 0,
                            Equipment_Id = newObj.EquipmentId ?? 0,
                            Inspection_Id = newObj.Id
                        };
                        await _orderEquipmentRepository.Add(orderEquipment);
                    }
                }
            }
        }

        public async Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders, int controltype_id, DateTime? inspectionDate, int? inspectionBy, int? workTypeId)
        {
            var createdInspections = new List<Inspection>();
            if (orders != null && orders.Any())
            {
                var orderIds = orders.Select(x => x.Id).ToList();

                var orderEquipments = await _orderEquipmentRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));

                var equipmentIds = orderEquipments.Select(x => x.Equipment_Id);

                var equipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
                var allEquipmentInspectionDetails = await _equipmentInspectionDetailRepository.GetMultiple(x => equipmentIds.Contains(x.EquipmentId) && x.ControlTypeId == controltype_id);

                foreach (var order in orders)
                {
                    var orderEquipment = orderEquipments.FirstOrDefault(x => x.Order_Id == order.Id);

                    if (orderEquipment != null)
                    {
                        var equipment = equipments.FirstOrDefault(x => x.Id == orderEquipment.Equipment_Id);
                        if (equipment != null)
                        {
                            var equipmentInspectionDetail = allEquipmentInspectionDetails.FirstOrDefault(x => x.EquipmentId == equipment.Id);
                            if (equipmentInspectionDetail != null)
                            {
                                var inspection = await createInspectionUsingEquipment(equipment, equipmentInspectionDetail, order.Id, inspectionDate, inspectionBy, workTypeId);
                                if (inspection != null) createdInspections.Add(inspection);
                            }
                        }
                    }
                }
            }

            return createdInspections;
        }

        private async Task<Inspection> createInspectionUsingEquipment(Equipment equipment, EquipmentInspectionDetail inspectionDetail, int orderId, DateTime? inspectionDate, int? inspectionBy, int? workTypeId)
        {
            if (inspectionDetail != null && inspectionDetail.ChecklistId != null && inspectionDetail.ChecklistId > 0)
            {
                var inspection = new Inspection
                {
                    EquipmentId = equipment.Id,
                    Date = DateTime.Now,
                    WorkTypeId = workTypeId,
                    ChecklistTemplateId = inspectionDetail != null ? inspectionDetail.ChecklistId : 0,
                    CustomerId = equipment.Customer_Id,
                    Status = Constants.INSPECTION_STATUS_NOT_CONTROLLED,
                    TypeId = inspectionDetail != null ? inspectionDetail.ControlTypeId : 0
                };

                if (inspectionDate != null)
                {
                    inspection.Date = inspectionDate;
                }

                var inspectionTypeObj = await _inspectionControlTypeRepository.GetById(inspection.TypeId ?? 0);

                inspection.NextInspection = await CalculateNextInspectionDate(equipment, inspectionTypeObj, inspection.Date.Value);

                // var userId = _authServices.GetUserId();

                inspection.CreatedBy = _userId;
                inspection.CreatedAt = DateTime.Now;
                inspection.ModifiedBy = inspection.CreatedBy;
                inspection.ModifiedAt = DateTime.Now;
                inspection.InspectedBy = _userId;

                if (inspectionBy != null && inspectionBy > 0)
                {
                    inspection.InspectedBy = inspectionBy;
                }

                inspection.OrderId = orderId;

                var userSignatureObj = await _userSignatureRepo.GetSingle(x => x.UserId == inspection.InspectedBy);
                if (userSignatureObj != null && !string.IsNullOrEmpty(userSignatureObj.Signature))
                {
                    if (string.IsNullOrEmpty(userSignatureObj.SignatureUrl) || string.IsNullOrWhiteSpace(userSignatureObj.SignatureUrl))
                    {
                        userSignatureObj = await SyncUserSignature(userSignatureObj.UserId, userSignatureObj.Signature);
                    }

                    inspection.InspectorSignature = userSignatureObj.SignatureUrl ?? userSignatureObj.Signature;
                }

                if (string.IsNullOrEmpty(inspection.ControlNumber)) inspection.ControlNumber = await _dBProcedureRepository.GetNextInspectionNumber();

                // sync to sharepoint
                inspection = await _sharePointFolderServices.SyncInspectionFolder(inspection);

                inspection = await _inspectionRepository.Add(inspection);

                // create checklist if selected
                if (inspectionDetail != null && inspectionDetail.ChecklistId != null && inspectionDetail.ChecklistId > 0)
                {
                    await CreateDefaultChecklists(inspection, inspectionDetail.ChecklistId ?? 0);
                }

                return inspection;
            }

            return null;
            
        }

        public async Task CreateDefaultChecklists(Inspection inspection, int checklistTemplateId)
        {
            if (inspection != null && checklistTemplateId > 0)
            {

                var inspectionChecklistForm = await _checklistRepository.GetById(checklistTemplateId);
                if (inspectionChecklistForm != null)
                {
                    //
                    string controlNumber = string.Empty;
                    string checklistFormName = string.Empty;
                    string userInitial = string.Empty;

                    var userObj = await _usersRepository.GetById(_userId);
                    if (userObj != null && !string.IsNullOrEmpty(userObj.Initial))
                    {
                        userInitial = userObj.Initial;
                    }
                
                    controlNumber = inspection.ControlNumber;
                    checklistFormName = inspectionChecklistForm?.Name;

                    string checklistName = inspectionChecklistForm?.Name;

                    var nameProps = new List<string>() { controlNumber, userInitial, checklistFormName };
                    var name = string.Join("-", nameProps.Where(x => !string.IsNullOrEmpty(x)));
                    if (!string.IsNullOrEmpty(name))
                    {
                        checklistName = name;
                    }

                    //
                    var checklistBulkSaveModel = new List<ChecklistAPISaveModel>() { };
                    checklistBulkSaveModel.Add(new ChecklistAPISaveModel()
                    {
                        Form_Id = inspectionChecklistForm.Form_Id,
                        Data = "{}"
                    });
                    try
                    {
                        var savedChecklists = await _checklistApiServices.CreateChecklists<List<ChecklistAPISaveModel>>(checklistBulkSaveModel);

                        if (savedChecklists != null && savedChecklists.Any())
                        {
                            var checklist = savedChecklists[0];
                            InspectionChecklist inspectionChecklistObj = new InspectionChecklist()
                            {
                                Form_Id = checklist.Form_Id,
                                Name = checklistName,
                                NameEdited = true,
                                Checklist_Id = checklist._id,
                                Checklist_Template_Id = inspectionChecklistForm.Id,
                                IncludeFillAndDrain = inspectionChecklistForm.IncludeFillAndDrain,
                                Inspection_Id = inspection.Id,
                                Created_On = DateTime.Now,
                                Created_By = _userId,
                                Updated_On = DateTime.Now,
                                Updated_By = _userId
                            };
                            await _inspectionChecklistRepository.Add(inspectionChecklistObj);
                        }
                    }
                    catch (Exception ex)
                    {
                        var exception = ex.ToString();
                    }
                }
            }
        }

        public async Task<DateTime> CalculateNextInspectionDate(Equipment equipment, InspectionControlType inspectionControlType, DateTime inspectionDate)
        {
            int serviceInterval = inspectionControlType.Interval ?? 0;


            var equipmentInspectionDetail = await _equipmentInspectionDetailRepository.GetSingle(x => x.EquipmentId == equipment.Id && x.ControlTypeId == inspectionControlType.Id);

            if(equipmentInspectionDetail != null)
            {
                serviceInterval = equipmentInspectionDetail.ServiceInterval ?? 0;
            }
            DateTime nextInspectionDate = inspectionDate.AddMonths(serviceInterval);
            //first calculate the next inspection from current selected inspection date and service interval, so this can be returned if in case last due does not exists
            
            if (Constants.INSPECTION_INTERVAL_TYPE_HOURLY == inspectionControlType.IntervalType)
            {
                nextInspectionDate = inspectionDate.AddHours(serviceInterval);
            }

            //check if currenty inspection type is "Yearly" and has last due date
            if (inspectionControlType.ControlType == Constants.INSPECTION_CONTROL_TYPE_YEARLY && equipmentInspectionDetail != null && equipmentInspectionDetail.CalculatedNextVisitDate != null)
            {
                var lastDueDate = equipmentInspectionDetail.CalculatedNextVisitDate.Value.Date;

                //now overwrite the nextinspectiondate with same date and month as lastDueDate, but with current inspection date's year

                int yearForCalculation = inspectionDate.Year;

                if(yearForCalculation < lastDueDate.Year)
                {
                    yearForCalculation = lastDueDate.Year;
                }

                int day = Math.Min(DateTime.DaysInMonth(yearForCalculation, lastDueDate.Month), lastDueDate.Day);
                nextInspectionDate = new DateTime(yearForCalculation, lastDueDate.Month, day);

                var numberOfMonthsGap = CommonHelper.GetNumberOfMonths(inspectionDate, nextInspectionDate);

                if(numberOfMonthsGap < 2)
                {
                    nextInspectionDate = nextInspectionDate.AddMonths(serviceInterval);
                }
            }

            bool setEndDateAsMonthEnd = inspectionControlType != null ? inspectionControlType.SetDueDateToEndOfMonth == true : true;

            if (setEndDateAsMonthEnd)//check if the date has to set to last date of the month and do it
            {
                nextInspectionDate = new DateTime(nextInspectionDate.Year, nextInspectionDate.Month, DateTime.DaysInMonth(nextInspectionDate.Year, nextInspectionDate.Month));
            }


            return nextInspectionDate;
        }

        public async Task AddProductsToOverviewWhenChecklistCompleted(Inspection inspectionObj, InspectionChecklist inspectionChecklist)
        {
            if (inspectionObj != null && inspectionChecklist != null && inspectionChecklist.IncludeFillAndDrain == true && inspectionObj.OrderId != null && inspectionObj.OrderId > 0 && inspectionObj.EquipmentId != null && inspectionObj.EquipmentId > 0)
            {
                var userObj = await _usersRepository.GetById(inspectionChecklist.Updated_By);
                if (userObj == null)
                {
                    userObj = new User();
                }

                var orderObj = await _orderRepository.GetById(inspectionObj.OrderId ?? 0);
                if (orderObj != null)
                {
                    var equipmentObj = await _equipmentRepository.GetById(inspectionObj.EquipmentId ?? 0);
                    if (equipmentObj != null)
                    {
                        var drainFillObjs = await _drainFillRepository.GetMultiple(x => x.ChecklistId == inspectionChecklist.Id && x.ModuleId != null && x.ModuleId == (int)ModuleIdConstants.INSPECTION);
                        if (drainFillObjs != null && drainFillObjs.Any())
                        {
                            foreach (var drainFillObj in drainFillObjs)
                            {
                                if (drainFillObj != null && orderObj.Id != 0)
                                {
                                    // Drain and fill!
                                    var drainFillObjForQty = _orderOverviewServices.ConstructProductsForDrainAndFill(drainFillObj, 0, false, false);
                                    decimal drainFillQty = drainFillObjForQty != null ? drainFillObjForQty.Qty : 0;

                                    var fixedSalePriceItems = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == orderObj.Id);
                                    await _orderOverviewServices.AddOrUpdateFromDrainFill(drainFillObj, drainFillQty, userObj.Initial, equipmentObj.Id, equipmentObj.Number, orderObj, fixedSalePriceItems);
                                }
                            }
                        }
                    }
                }
            }
        }

        public async Task<bool> InspectionHasMachineServiceChecklists(int id)
        {
            var allAreAutoCompleteChecklist = false;
            var existingObj = await _inspectionRepository.GetById(id);
            if (existingObj != null)
            {
                // check if inspection has any machineservice checklist
                var inspectionChecklists = await _inspectionChecklistRepository.GetMultiple(x => x.Inspection_Id == existingObj.Id);
                if (inspectionChecklists != null && inspectionChecklists.Any())
                {
                    var inspectionChecklistIds = inspectionChecklists.Select(x => x.Checklist_Template_Id).Distinct().ToList();
                    if (inspectionChecklistIds == null) inspectionChecklistIds = new List<int>();

                    var checklists = await _checklistRepository.GetMultipleWithProjection<CheckList>(x => inspectionChecklistIds.Contains(x.Id));
                    if(checklists.Any())
                    {
                        allAreAutoCompleteChecklist = !checklists.Any(x => x.ShowCompleteActionOnInspection == true);
                    }
                }
            }
            return allAreAutoCompleteChecklist;
        }


        public bool IsInspectionFilterApplied(List<InspectionSettingFilter> inspectionSettingFilters)
        {
            bool filterApplied = false;
            if (inspectionSettingFilters != null && inspectionSettingFilters.Any())
            {
                foreach (var filter in inspectionSettingFilters)
                {
                    if (filter.NextVisitFrom != null || filter.NextVisitTo != null)
                    {
                        filterApplied = true;
                    }

                    if (filter.LastVisitFrom != null || filter.LastVisitTo != null)
                    {
                        filterApplied = true;
                    }

                    if (filter.InspectionStatus != null && filter.InspectionStatus.Any())
                    {
                        filterApplied = true;
                    }
                }
            }

            return filterApplied;
        }

        public async Task<List<InspectionPaginationModel>> FilterInspecitons(List<InspectionSettingFilter> filters)
        {
            bool controlTypeFilterApplied = false;
            var result = new List<InspectionPaginationModel>();
            var filteredInspections = new Dictionary<int, IEnumerable<InspectionPaginationModel>>();
            var filteredInspectionIds = new Dictionary<int, IEnumerable<int>>();

            foreach (var filter in filters)
            {
                if ((filter.NextVisitFrom != null || filter.NextVisitTo != null)
                    || (filter.LastVisitFrom != null || filter.LastVisitTo != null)
                    || (filter.InspectionStatus != null && filter.InspectionStatus.Any()))
                {
                    controlTypeFilterApplied = true;
                    filter.IsFilterApplied = true;
                }

                if (filter.IsFilterApplied == true)
                {
                    var InspectionSearchRequest = new InspectionSearchRequest()
                    {
                        TypeId = filter.InspectionControlTypeId,
                        Status = filter.InspectionStatus,
                        InspectionDate_From = filter.LastVisitFrom,
                        InspectionDate_Till = filter.LastVisitTo,
                        NextInspectionDate_From = filter.NextVisitFrom,
                        NextInspectionDate_Till = filter.NextVisitTo,
                        page = 1,
                        rowsPerPage = -1
                    };
                    var parameters = GetPaginationParams(InspectionSearchRequest);
                    var inspecitons = await _dBProcedureRepository.PaginateInspections(parameters);

                    filteredInspections.Add(filter.InspectionControlTypeId ?? 0, inspecitons);

                    filteredInspectionIds.Add(filter.InspectionControlTypeId ?? 0, inspecitons.Select(x => x.Id));
                }
            }

            if (controlTypeFilterApplied)
            {
                // Find intersection of all filtered inspection IDs
                var intersectedIds = filteredInspectionIds.Values
                    .Aggregate((current, next) => current.Intersect(next));

                // Fetch inspections for the intersected IDs
                result = filteredInspections
                    .SelectMany(kv => kv.Value)
                    .Where(inspection => intersectedIds.Contains(inspection.Id))
                    .ToList();

                return result;

                //return equipmentInspectionDetails;
            }

            return result;
        }


        public async Task<bool> IsSameControlNumberExists(int inspectionId, string inspectionNumber)
        {
            if (string.IsNullOrWhiteSpace(inspectionNumber)) return false;
            var inspections = await _inspectionRepository.GetSingle(x => x.Id != inspectionId && x.ControlNumber == inspectionNumber);
            return inspections != null;
        }

        public async Task<UserSignature> SyncUserSignature(int userId, string signature)
        {
            var userSignature = await _userSignatureRepository.GetSingle(x => x.UserId == userId);

            string signatureUrl = null;

            if (!string.IsNullOrEmpty(signature) && !string.IsNullOrWhiteSpace(signature) && !signature.StartsWith("https://"))
            {
                string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                if (!Directory.Exists(storagePath))
                {
                    Directory.CreateDirectory(storagePath);
                }
                string newFileName = Guid.NewGuid() + ".png";
                string fileTempPath = Path.Combine(storagePath, newFileName);

                var base64Data = signature.Contains("base64,") ? signature.Substring(signature.IndexOf("base64,") + 7) : signature;
                byte[] bytes = Convert.FromBase64String(base64Data);

                await System.IO.File.WriteAllBytesAsync(fileTempPath, bytes);
                if (ModuleImagesHelper.CheckImageIsNotCorrupted(fileTempPath))
                {
                    signatureUrl = await _azureBlobServices.UploadFile(fileTempPath);
                }
            }

            if(signatureUrl != null)
            {
                if (userSignature != null)
                {
                    userSignature.Signature = signature;
                    userSignature.SignatureUrl = signatureUrl;
                    userSignature = await _userSignatureRepository.Update(userSignature);
                }
                else
                {
                    if (!string.IsNullOrEmpty(signature))
                    {
                        userSignature = new UserSignature() { UserId = userId, Signature = signature, SignatureUrl = signatureUrl };

                        userSignature = await _userSignatureRepository.Add(userSignature);
                    }
                }
            }
            

            return userSignature;
        }

        public async Task UpdateInspectionToFlexibleChecklist(Inspection inspectionObj)
        {
            var headerFields = new List<string> { "inspectioncontrollnumber" };
            var footerFields = new List<string> { "inspectioncontrollnumber" };

            var inspectionChecklists = await _inspectionChecklistRepository.GetMultiple(x => x.Inspection_Id == inspectionObj.Id);
            if (inspectionChecklists == null || !inspectionChecklists.Any()) return;

            List<int> templateIds = inspectionChecklists.Select(x => x.Checklist_Template_Id).ToList();
            var checklistTemplates = await _checklistRepository.GetMultiple(x => templateIds.Contains(x.Id));

            foreach (var checklist in inspectionChecklists)
            {
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == checklist.Checklist_Template_Id);
                if (checklistTemplate != null && checklistTemplate.AllowFlexibleHeaderAndFooter == true)
                {
                    var rawData = await getChecklistData(checklist.Checklist_Id);
                    if (string.IsNullOrWhiteSpace(rawData)) continue;

                    var checklistJObj = JObject.Parse(rawData);
                    var dataString = checklistJObj["data"]?.ToString();
                    if (string.IsNullOrWhiteSpace(dataString)) continue;

                    var innerDataJObj = JObject.Parse(dataString);
                    bool updated = false;

                    var firstPage = innerDataJObj?["MachineChecklistHeaderFooter"]?["firstpage"] as JObject;
                    if (firstPage != null)
                    {
                        foreach (var field in headerFields)
                        {
                            if (firstPage.ContainsKey(field))
                            {
                                firstPage[field] = inspectionObj.ControlNumber;
                                updated = true;
                            }
                        }
                    }

                    // Update footerpage (footer)
                    var footerPage = innerDataJObj?["MachineChecklistHeaderFooter"]?["footerpage"] as JObject;
                    if (footerPage != null)
                    {
                        foreach (var field in footerFields)
                        {
                            if (footerPage.ContainsKey(field))
                            {
                                footerPage[field] = inspectionObj.ControlNumber;
                                updated = true;
                            }
                        }
                    }

                    if (updated)
                    {
                        checklistJObj["data"] = innerDataJObj.ToString(Formatting.None);
                        string updatedJson = checklistJObj.ToString(Formatting.None);

                        await updateChecklist(checklist.Checklist_Id, updatedJson);
                    }
                }
            }
        }

        private async Task<string> getChecklistData(string checklistId)
        {
            string url = $"{_checklistApiConfiguration.Url}api/checklists/{checklistId}";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await _checklistApiServices.GetChecklistApiAccessToken());
            var result = await httpClient.GetAsync(url);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    return resultContent;
                }
            }
            return null;
        }

        public async Task updateChecklist(string checklistId, string model)
        {
            string url = $"{_checklistApiConfiguration.Url}api/checklists/{checklistId}";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("x-accesstoken", await _checklistApiServices.GetChecklistApiAccessToken());
                var data = new StringContent(model, Encoding.UTF8, "application/json");
                var response = await httpClient.PutAsync(url, data);
                await response.Content.ReadAsStringAsync();
            }
        }

        public async Task<IEnumerable<InspectionReportResult>> GetInspectionReport(InspectionReportFilter filter)
        {
            DynamicParameters parameters = new DynamicParameters();
            var customerIds = string.Empty;
            if (filter.CustomerIds != null && filter.CustomerIds.Any())
            {
                customerIds = JsonConvert.SerializeObject(filter.CustomerIds);
            }
            parameters.Add("@customerIds", customerIds);

            var inspectorIds = string.Empty;
            if (filter.InspectorIds != null && filter.InspectorIds.Any())
            {
                inspectorIds = JsonConvert.SerializeObject(filter.InspectorIds);
            }
            parameters.Add("@inspectorIds", inspectorIds);

            parameters.Add("@completedOnly", filter.CompletedOnly);
            parameters.Add("@lastInspectionFromDate", filter.LastInspectionFromDate != null ? CommonHelper.GetSQLDateTime((DateTime)filter.LastInspectionFromDate) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@lastInspectionTillDate", filter.LastInspectionTillDate != null ? CommonHelper.GetSQLDateTime((DateTime)filter.LastInspectionTillDate) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            var results = await _dBProcedureRepository.GetInspectionReport(parameters);
            return results;
        }

        public async Task<string> GetInspectionReportsAsXlsx(IEnumerable<InspectionReportResult> records)
        {
            string reportName = "Rapport_Inspeksjoner_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();


            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingsRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            var allUsers = await _usersRepository.GetAll();

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());
                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }

                row++;
                var columnIndex = 0;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipment", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.id", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.controlNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.inspectionDate", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.inspectedBy", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.category", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;

                    var statusText = "";
                    if (!string.IsNullOrEmpty(item.Status))
                    {
                        switch (item.Status)
                        {
                            case "not_controlled":
                                {
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.common.notControlled", lang, translations);
                                    break;
                                }
                            case "not_approved":
                                {
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.common.notApproved", lang, translations);
                                    break;
                                }
                            case "approved":
                                {
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.common.approved", lang, translations);
                                    break;
                                }
                            case "approved_with_remarks":
                                {
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.common.approvedWithRemarks", lang, translations);
                                    break;
                                }
                            case "repaired_approved":
                                {
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.common.repairedApproved", lang, translations);
                                    break;
                                }
                            case "repaired_approved_with_remarks":
                                {
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.common.repairedApprovedWithRemarks", lang, translations);
                                    break;
                                }
                            case "overdue":
                                {
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.common.Overdue", lang, translations);
                                    break;
                                }
                        }
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CustomerName;

                    columnIndex += 1;
                    string equipmentName = string.Join("-", new[] { item.EquipmentNumber, item.EquipmentMachine, item.EquipmentSerialNumber }.Where(s => !string.IsNullOrWhiteSpace(s)));
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Id;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ControlNumber;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.LastInspectionDate != null ? item.LastInspectionDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.InspectedByName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.EquipmentCategoryName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.EquipmentTypeName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = statusText;

                    //columnIndex += 1;
                    //string responsibleName = string.Empty;
                    //if (item.Order_Responsible_Id != null)
                    //{
                    //    var userObj = allUsers.FirstOrDefault(x => x.Id == item.Order_Responsible_Id);
                    //    if (userObj != null)
                    //    {
                    //        responsibleName = userObj.Name;
                    //    }
                    //}
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = responsibleName;
                }

                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }
            return filePath;
        }
        public async Task<int> CreateInspectionHistory(InspectionHistoryStatusModel inspectionHistoryStatusModel, string pdfPath)
        {
            if (inspectionHistoryStatusModel == null || inspectionHistoryStatusModel.InspectionId == 0)
            {
                return 0;
            }

            var inspectionObj = await _inspectionRepository.GetById(inspectionHistoryStatusModel.InspectionId);
            if (inspectionObj != null)
            {
                InspectionHistory inspectionHistory = null;
                if (inspectionHistoryStatusModel.InspectionHistoryId != null && inspectionHistoryStatusModel.InspectionHistoryId > 0)
                {
                    inspectionHistory = await _inspectionHistoryRepository.GetById(inspectionHistoryStatusModel.InspectionHistoryId.Value);
                }

                if (inspectionHistory == null)
                {
                    inspectionHistory = new InspectionHistory();
                }

                inspectionHistory.Inspection_Id = inspectionObj.Id;
                inspectionHistory.WorkTypeId = inspectionObj.WorkTypeId;
                inspectionHistory.Type = Constants.INSPECTION_HISTORY_TYPE_ARCHIVE;
                inspectionHistory.CreatedBy = _authServices.GetUserId();
                inspectionHistory.CreatedAt = DateTime.Now;
                inspectionHistory.Subject = String.Empty;
                inspectionHistory.FileName = String.Empty;
                inspectionHistory.StatusFrom = inspectionHistoryStatusModel.StatusFrom;
                inspectionHistory.StatusTo = inspectionHistoryStatusModel.StatusTo;

                if (!string.IsNullOrEmpty(pdfPath))
                {
                    string fileName = Path.GetFileName(pdfPath);
                    inspectionHistory.FileName = Path.GetFileNameWithoutExtension(fileName);

                    //upload the invoice pdf to sharepoint 
                    var docUploadResult = await UploadInspectionHistoryPdfToDMS(inspectionObj, fileName);
                    if (docUploadResult != null)
                    {
                        if (!string.IsNullOrEmpty(docUploadResult.SharePointId))
                        {
                            inspectionHistory.SharePointId = docUploadResult.SharePointId;
                        }
                        else if (!string.IsNullOrEmpty(docUploadResult.AzurePath))
                        {
                            inspectionHistory.AzurePath = docUploadResult.AzurePath;
                        }
                    }
                }

                if (inspectionHistory.Id > 0)
                {
                    inspectionHistory = await _inspectionHistoryRepository.Update(inspectionHistory);
                }
                else
                {
                    inspectionHistory = await _inspectionHistoryRepository.Add(inspectionHistory);
                }

                //add action & action documents on DigiQuip
                var tenantDomain = _authServices.GetDomain();
                if (!string.IsNullOrEmpty(pdfPath) && System.IO.File.Exists(pdfPath))
                {
                    await _syncForIntegrationService.SyncInspectionToDigiQuip(inspectionHistory.Id, inspectionObj, pdfPath, tenantDomain);
                    await _syncForIntegrationService.SyncInspectionToReginn(inspectionHistory.Id, inspectionObj, pdfPath, tenantDomain);
                }

                return inspectionHistory.Id;
            }
            return 0;
        }
    }
}
