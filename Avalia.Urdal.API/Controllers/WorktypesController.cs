using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WorktypesController : ControllerBase
    {
        private readonly IDBRepository<WorkType> _commonManipulations;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IErrorTrackerService _errorTrackerService;
        public WorktypesController(IDBRepository<WorkType> commonManipulations,
            ISyncForIntegrations syncForIntegrations,
            IErrorTrackerService errorTrackerService)
        {
            _commonManipulations = commonManipulations;
            _syncForIntegrations = syncForIntegrations;
            _errorTrackerService = errorTrackerService;
        }

        [HttpGet]
        public ActionResult<List<WorkType>> Get()
        {
            return _commonManipulations.GetAll().OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<WorkType> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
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
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<WorkType> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<WorkType> Post(WorkType obj)
        {
            try
            {
                var allExistingObjs = _commonManipulations.GetAll();
                if (allExistingObjs.Any(x => x.Number == obj.Number))
                {
                    throw new Exception("Arbeidstype med samme nummer eksisterer allerede!");
                }
                obj = _syncForIntegrations.AddUpdateWorkType_As_ProductInPO(obj);
                var newObj = _commonManipulations.Add(obj);
                UpdateDefaultListItem(newObj);
                return newObj;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at POST ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpPut("{id}")]
        public ActionResult<WorkType> Put(int id, WorkType obj)
        {
            try
            {
                var allExistingObjs = _commonManipulations.GetAll();
                if (allExistingObjs.Any(x => x.Id != id && x.Number == obj.Number))
                {
                    throw new Exception("Arbeidstype med samme nummer eksisterer allerede!");
                }
                var existingObj = _commonManipulations.GetSingle(x => x.Id == id);
                if (obj != null)
                {
                    obj.Id = existingObj.Id;
                    var newObj = _commonManipulations.Update(obj);

                    newObj = _syncForIntegrations.AddUpdateWorkType_As_ProductInPO(newObj);

                    UpdateDefaultListItem(newObj);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at PUT ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete([FromServices] IDBRepository<Hour> hourRepository, int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var hourUsingWorktype = hourRepository.GetSingle(x => x.Work_Id != null && x.Work_Id == id);
                if (hourUsingWorktype != null) throw new Exception("This Worktype used in hours, so can't delete it ..."); 
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple([FromServices] IDBRepository<Hour> hourRepository, MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var hourUsingWorktype = hourRepository.GetSingle(x => x.Work_Id != null && ids.ids.Contains(x.Work_Id ?? 0));
                if (hourUsingWorktype != null) throw new Exception("One of the worktype used in hours, so can't delete it ...");
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private void UpdateDefaultListItem(WorkType obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = _commonManipulations.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}
