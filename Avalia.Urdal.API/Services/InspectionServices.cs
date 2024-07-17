using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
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
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<InspectionChecklist> _inspectionChecklistRepository;
        private readonly IDBRepository<UserSignature> _userSignatureRepo;

        private readonly IAuthServices _authServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        public InspectionServices(
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<InspectionChecklist> inspectionChecklistRepository,
            IDBRepository<UserSignature> userSignatureRepo,

            IAuthServices authServices,
            IChecklistApiServices checklistApiServices,
            IModuleFolderServices sharePointFolderServices,
            IDocumentManagementServices documentManagementServices,
            IDBProcedureRepository dBProcedureRepository
            )
        {
            _authServices = authServices;
            _inspectionChecklistRepository = inspectionChecklistRepository;
            _equipmentRepository = equipmentRepository;
            _checklistRepository = checklistRepository;
            _userSignatureRepo = userSignatureRepo;

            _sharePointFolderServices = sharePointFolderServices;
            _inspectionRepository = inspectionRepository;
            _checklistApiServices = checklistApiServices;
            _documentManagementServices = documentManagementServices;
            _dBProcedureRepository = dBProcedureRepository;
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


        public async Task<List<Inspection>> CreateInspectionsFromEquipment(List<int> equipment_ids)
        {
            var createdInspections = new List<Inspection>();
            if (equipment_ids != null && equipment_ids.Any())
            {
                var allEquipments = await _equipmentRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
                foreach (var equipment in allEquipments )
                {
                    var inspection = new Inspection();

                    inspection.EquipmentId = equipment.Id;
                    inspection.Date = DateTime.Now;
                    inspection.ChecklistTemplateId = equipment.Checklist_Id;
                    inspection.CustomerId = equipment.Customer_Id;
                    inspection.Status = Constants.INSPECTION_STATUS_NOT_CONTROLLED;

                    var serviceInternval = equipment.ServiceInterval ?? 0;

                    inspection.NextInspection = serviceInternval > 0 ? inspection.Date.Value.AddMonths(serviceInternval) : inspection.Date;

                    var userId = _authServices.GetUserId();

                    inspection.CreatedBy = userId;
                    inspection.CreatedAt = DateTime.Now;
                    inspection.ModifiedBy = inspection.CreatedBy;
                    inspection.ModifiedAt = DateTime.Now;
                    inspection.InspectedBy = userId;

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
                    if (inspection != null && inspection.ChecklistTemplateId != null && inspection.ChecklistTemplateId > 0)
                    {
                        await CreateDefaultChecklists(inspection);
                    }

                    createdInspections.Add(inspection);
                }
            }

            return createdInspections;
        }

        public async Task CreateDefaultChecklists(Inspection inspection)
        {
            if (inspection != null && inspection.ChecklistTemplateId != null && inspection.ChecklistTemplateId > 0)
            {
                var inspectionChecklistForm = await _checklistRepository.GetById(inspection.ChecklistTemplateId ?? 0);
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
    }
}
