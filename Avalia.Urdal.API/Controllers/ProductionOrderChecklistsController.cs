using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionOrderChecklistsController : ControllerBase
    {
        private readonly IDBRepository<ProductionOrderChecklist> _dBRepository;
        private readonly ILoggerManager _logger;
        private readonly IChecklistServices _checklistServices;
        public ProductionOrderChecklistsController(IDBRepository<ProductionOrderChecklist> dBRepository,
            IChecklistServices checklistServices,
            ILoggerManager logger)
        {
            _dBRepository = dBRepository;
            _logger = logger;
            _checklistServices = checklistServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductionOrderChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionOrderChecklist>> Get(int id)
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
            [FromServices] IPDOData<ProductionOrderChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductionOrderChecklist>> Post(ProductionOrderChecklist obj,
            [FromServices] IUserAccessService userAccessServices,
             [FromServices] IAuthServices authServices)
        {
            var userId = authServices.GetUserId();
            obj.Created_On = DateTime.UtcNow;
            obj.Created_By = userId;
            obj.Updated_On = DateTime.UtcNow;
            obj.Updated_By = userId;
            obj.Created_By_CertificateNumber = await userAccessServices.GetUserCertificateNumber(userId);
            var newObj = await _dBRepository.Add(obj);

            await _checklistServices.SyncChecklistName((int)ModuleIdConstants.PRODUCTION_ORDER, newObj.Id);
            
            newObj = await _dBRepository.GetById(newObj.Id);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductionOrderChecklist>> PutAsync(int id, 
            [FromBody] ChecklistSaveModel<ProductionOrderChecklist> checklistSaveModel,
            [FromServices] IAuthServices authServices)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null)
                {
                    obj.Status = checklistObj.Status;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                await _checklistServices.SyncChecklistName((int)ModuleIdConstants.PRODUCTION_ORDER, newObj.Id);

                newObj = await _dBRepository.GetById(newObj.Id);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<ProductionOrderChecklist>> Post(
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


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(int id,
             [FromServices] IAuthServices authServices)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids,
             [FromServices] IAuthServices authServices)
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