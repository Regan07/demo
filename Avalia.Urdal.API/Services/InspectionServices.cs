using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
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

        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;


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

            IAuthServices authServices,
            IChecklistApiServices checklistApiServices,
            IModuleFolderServices sharePointFolderServices,
            IDocumentManagementServices documentManagementServices,
            IDBProcedureRepository dBProcedureRepository
            )
        {
            _userId = authServices.GetUserId();
            _orderEquipmentRepository = orderEquipmentRepository;
            _inspectionChecklistRepository = inspectionChecklistRepository;
            _equipmentRepository = equipmentRepository;
            _checklistRepository = checklistRepository;
            _userSignatureRepo = userSignatureRepo;
            _inspectionControlTypeRepository = inspectionControlTypeRepository;
            _equipmentInspectionDetailRepository = equipmentInspectionDetailRepository;

            _sharePointFolderServices = sharePointFolderServices;
            _inspectionRepository = inspectionRepository;
            _checklistApiServices = checklistApiServices;
            _documentManagementServices = documentManagementServices;
            _dBProcedureRepository = dBProcedureRepository;
        }

        public async Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId)
        {
            var allInspectionDetails = await _dBProcedureRepository.ReadEquipmentInspectionDetails(equipmentId);
            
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
                        string newPdfPath = Path.Combine(tempDir, $"{Path.GetFileNameWithoutExtension(pdfPath)}-{DateTime.Now.ToString("dd.MM.yyyy HH.mm.ss")}.pdf");

                        if (File.Exists(newPdfPath))
                        {
                            File.Delete(newPdfPath);
                        }

                        File.Copy(pdfPath, newPdfPath, true);

                        if (File.Exists(newPdfPath))
                        {
                            var result = await _documentManagementServices.UploadFile(respectiveinspectionPath, newPdfPath, null);
                            return result;
                        }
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

                var inspectionTypeObj = await _inspectionControlTypeRepository.GetById(inspection.TypeId ?? 0);

                inspection.NextInspection = await CalculateNextInspectionDate(equipment, inspectionTypeObj, inspection.Date.Value);

                // var userId = _authServices.GetUserId();

                inspection.CreatedBy = _userId;
                inspection.CreatedAt = DateTime.Now;
                inspection.ModifiedBy = inspection.CreatedBy;
                inspection.ModifiedAt = DateTime.Now;
                inspection.InspectedBy = _userId;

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

            //first calculate the next inspection from current selected inspection date and service interval, so this can be returned if in case last due does not exists
            DateTime nextInspectionDate = inspectionDate.AddMonths(serviceInterval);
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

                nextInspectionDate = new DateTime(yearForCalculation, lastDueDate.Month, lastDueDate.Day);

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

    }
}
