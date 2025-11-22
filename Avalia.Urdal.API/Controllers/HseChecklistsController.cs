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
    public class HseChecklistsController : ControllerBase
    {
        private readonly IDBRepository<HseChecklist> _dBRepository;
        private readonly IDBProcedureRepository _dbRepositoryProcedure;
        private readonly ILoggerManager _logger;
        private readonly IChecklistServices _checklistServices;
        public HseChecklistsController(IDBRepository<HseChecklist> dBRepository,
            ILoggerManager logger,
            IChecklistServices checklistServices,
            IDBProcedureRepository dbRepositoryProcedure)
        {
            _dBRepository = dBRepository;
            _logger = logger;
            _dbRepositoryProcedure = dbRepositoryProcedure;
            _checklistServices = checklistServices;
        }

        [HttpGet]
        public async Task<IEnumerable<HseChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HseChecklist>> Get(int id)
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

        
        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<HseChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<HseChecklist>> Post(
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
        public async Task<ActionResult<HseChecklist>> Post(
            [FromServices] IUserAccessService userAccessServices,
            [FromServices] IAuthServices authServices,
            HseChecklist obj)
        {
            var userId =  authServices.GetUserId();
            obj.Created_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = userId;
            obj.Created_By_CertificateNumber = await userAccessServices.GetUserCertificateNumber(userId);
            var newObj = await _dBRepository.Add(obj);

            await _checklistServices.SyncChecklistName((int)ModuleIdConstants.HSE, newObj.Id);
            
            newObj = await _dBRepository.GetById(newObj.Id);

            return newObj;
        }

        /*[HttpGet]
        [Route("move_to_offer/{id}/{offer_id}")]
        public async Task<ActionResult<bool>> MoveToOffer(int id, int offer_id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Update(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }*/

        [HttpPut("{id}")]
        public async Task<ActionResult<HseChecklist>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IModuleFolderServices moduleFolderServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            int id, ChecklistSaveModel<HseChecklist> checklistSaveModel)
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
                    obj.Assigned_To = checklistObj.Assigned_To;
                    obj.Deadline_Date = checklistObj.Deadline_Date;
                    obj.Category_Id = checklistObj.Category_Id;
                    obj.Period_Id = checklistObj.Period_Id;
                    obj.MachineServiceRadioStatus = checklistObj.MachineServiceRadioStatus;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                await _checklistServices.SyncChecklistName((int)ModuleIdConstants.HSE, newObj.Id);

                newObj = await _dBRepository.GetById(newObj.Id);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    if (!string.IsNullOrEmpty(checklistSaveModel.ReportFileName))
                    {
                        string filename = $"{checklistObj.NameEdited}-{DateTime.Now.ToString("dd.MM.yyyyHH:mm")}";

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
                            var sharepointIdOrAzurePath = await moduleFolderServices.FindHseBaseFolderId();

                            if (!string.IsNullOrEmpty(sharepointIdOrAzurePath))
                            {
                                string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                var checklistFolderPath = await documentManagementServices.FindOrCreateFolder(sharepointIdOrAzurePath, sharepointIdOrAzurePath, subFolderName);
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
        public async Task<ActionResult<HseChecklist>> UpdateUpdatedOn(int id, HseChecklist record)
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