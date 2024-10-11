using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Spire.Doc.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

        private readonly IAuthServices _authServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;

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

            IAuthServices authServices,
            IChecklistApiServices checklistApiServices,
            IModuleFolderServices sharePointFolderServices,
            IDocumentManagementServices documentManagementServices,
            IDBProcedureRepository dBProcedureRepository,
            IOrderOverviewServices orderOverviewServices
            )
        {
            _authServices = authServices;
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

            _sharePointFolderServices = sharePointFolderServices;
            _inspectionRepository = inspectionRepository;
            _checklistApiServices = checklistApiServices;
            _documentManagementServices = documentManagementServices;
            _dBProcedureRepository = dBProcedureRepository;

            _orderOverviewServices = orderOverviewServices;
        }

        public async Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId)
        {
            DynamicParameters parameters2 = new DynamicParameters();
            parameters2.Add("@equipmentId", equipmentId);

            var query = @"Select 
			                    EID.Id,
			                    EID.EquipmentId,
			                    EID.ControlTypeId,
			                    EID.CalculatedLastVisitDate,
			                    EID.ServiceInterval,
			                    EID.ChecklistId,
			                    IIF(EID.CalculatedNextVisitDate IS NULL AND EID.CalculatedLastVisitDate IS NOT NULL, 
					                            IIF(InspectionControlType.SetDueDateToEndOfMonth = 1, EOMONTH(DATEADD(MONTH, IIF(EID.ServiceInterval IS NULL, 0, EID.ServiceInterval), EID.CalculatedLastVisitDate)), DATEADD(MONTH, IIF(EID.ServiceInterval IS NULL, 0, EID.ServiceInterval), EID.CalculatedLastVisitDate)), 
					                            EID.CalculatedNextVisitDate) 
							                            As CalculatedNextVisitDate,
                                InspectionControlType.Name As ControlTypeName,
                                InspectionForStatus.Id As InspectionId,
			                    IIF(EID.CalculatedNextVisitDate < CAST(GETDATE() AS DATE), 'overdue', InspectionForStatus.Status) AS Status
			                from EquipmentInspectionDetail As EID
                                LEFT JOIN InspectionControlType ON InspectionControlType.Id = EID.ControlTypeId
			                    LEFT JOIN Inspection As InspectionForStatus ON InspectionForStatus.Id = (
					                SELECT TOP 1 Inspection.Id
					                FROM Inspection
					                Where EquipmentId = EID.EquipmentId and TypeId = EID.ControlTypeId
					                ORDER BY
						                CASE 
							                WHEN Inspection.Status = 'not_approved' THEN 1
							                WHEN Inspection.Status = 'not_controlled' THEN 2
							                ELSE 3
						                END,
						                CASE 
							                WHEN Inspection.Status IN ('repaired_approved', 'approved') THEN 0
							                ELSE 1
						                END,
						                Inspection.Date DESC)

                            Where @equipmentId = 0 OR @equipmentId = EID.EquipmentId";
            var allInspectionDetails = await _dBProcedureRepository.ExecuteCustomScript<EquipmentInspectionDetailViewModel>(query, parameters2);

            return allInspectionDetails;
        }

        public async Task<SharePointIdAndAzurePath> UploadInspectionHistoryPdfToDMS(Inspection inspection, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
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
                        var inspection = await createInspectionUsingEquipment(equipment, equipmentInspectionDetail, model.OrderId ?? 0, model.InspectionDate);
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

        public async Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders, int controltype_id)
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
                                var inspection = await createInspectionUsingEquipment(equipment, equipmentInspectionDetail, order.Id, null);
                                if (inspection != null) createdInspections.Add(inspection);
                            }
                        }
                    }
                }
            }

            return createdInspections;
        }

        private async Task<Inspection> createInspectionUsingEquipment(Equipment equipment, EquipmentInspectionDetail inspectionDetail, int orderId, DateTime? inspectionDate)
        {
            if (inspectionDetail != null && inspectionDetail.ChecklistId != null && inspectionDetail.ChecklistId > 0)
            {
                var inspection = new Inspection
                {
                    EquipmentId = equipment.Id,
                    Date = DateTime.Now,
                    ChecklistTemplateId = inspectionDetail != null ? inspectionDetail.ChecklistId : 0,
                    CustomerId = equipment.Customer_Id,
                    Status = Constants.INSPECTION_STATUS_NOT_CONTROLLED,
                    TypeId = inspectionDetail != null ? inspectionDetail.ControlTypeId : 0
                };

                if (inspectionDate != null)
                {
                    inspection.Date = inspectionDate;
                }

                var serviceInternval = inspectionDetail.ServiceInterval ?? 0;

                inspection.NextInspection = serviceInternval > 0 ? inspection.Date.Value.AddMonths(serviceInternval) : inspection.Date;

                var nextInspectionYear = inspection.NextInspection.Value.Year;
                var nextInspectionMonth = inspection.NextInspection.Value.Month;

                var inspectionTypeObj = await _inspectionControlTypeRepository.GetById(inspection.TypeId ?? 0);

                bool setEndDateAsMonthEnd = inspectionTypeObj != null ? inspectionTypeObj.SetDueDateToEndOfMonth == true : true;

                if (setEndDateAsMonthEnd)
                {
                    inspection.NextInspection = new DateTime(nextInspectionYear, nextInspectionMonth, DateTime.DaysInMonth(nextInspectionYear, nextInspectionMonth));
                }

                var userId = _authServices.GetUserId();

                inspection.CreatedBy = userId;
                inspection.CreatedAt = DateTime.Now;
                inspection.ModifiedBy = inspection.CreatedBy;
                inspection.ModifiedAt = DateTime.Now;
                inspection.InspectedBy = userId;

                inspection.OrderId = orderId;

                var userSignatureObj = await _userSignatureRepo.GetSingle(x => x.UserId == inspection.InspectedBy);
                if (userSignatureObj != null && !string.IsNullOrEmpty(userSignatureObj.Signature))
                {
                    inspection.InspectorSignature = userSignatureObj.Signature;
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
                    var userId = _authServices.GetUserId();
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
                                Name = inspectionChecklistForm?.Name,
                                Checklist_Id = checklist._id,
                                Checklist_Template_Id = inspectionChecklistForm.Id,
                                IncludeFillAndDrain = inspectionChecklistForm.IncludeFillAndDrain,
                                Inspection_Id = inspection.Id,
                                Created_On = DateTime.Now,
                                Created_By = userId,
                                Updated_On = DateTime.Now,
                                Updated_By = userId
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

        public async Task AddProductsToOverviewWhenChecklistCompleted(Inspection inspectionObj, InspectionChecklist inspectionChecklist)
        {
            if (inspectionObj != null && inspectionChecklist != null && inspectionObj.OrderId != null && inspectionObj.OrderId > 0 && inspectionObj.EquipmentId != null && inspectionObj.EquipmentId > 0)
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
                        var drainFillObjs = await _drainFillRepository.GetMultiple(x => x.ChecklistId == inspectionChecklist.Id);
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
    }
}
