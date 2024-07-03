using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class WorkflowStatesController : Controller
    {
        private readonly IDBRepository<WorkflowState> _commonManipulations;
        private readonly IDBRepository<ProductWorkFlow> _productWorkFlowManipulations;
        public WorkflowStatesController(IDBRepository<WorkflowState> commonManipulations,
            IDBRepository<ProductWorkFlow> productWorkFlowManipulations)
        {
            _commonManipulations = commonManipulations;
            _productWorkFlowManipulations = productWorkFlowManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<List<WorkflowState>>> Get()
        {
            var listOfWorkflowStates = await _commonManipulations.GetAll();
            return listOfWorkflowStates.OrderBy(x => x.Position).ThenBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkflowState>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("has_first_last_steps")]
        public async Task<ActionResult<WorkTypeWithStep>> CheckWorkTypeHaveFirstAndLast()
        {
            var objs = await _commonManipulations.GetAll();
            if (objs != null)
            {
                WorkTypeWithStep typeWithStep = new WorkTypeWithStep();
                typeWithStep.HasFirstStep = objs.Any(x => x.IsFirstStep);
                typeWithStep.HasLastStep = objs.Any(x => x.IsLastStep);
                return typeWithStep;
            }
            else
            {
                return new WorkTypeWithStep();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<WorkflowState> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<WorkflowState>> Post(WorkflowState obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateFirstAndLastListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WorkflowState>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateFirstAndLastListItem(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var allProductWorkFlows = await _productWorkFlowManipulations.GetAll();
                foreach (var id in ids.ids)
                {
                    bool inUse = allProductWorkFlows.Any(x => x.States != null && x.States.Contains(id.ToString()));

                    if (inUse)
                    {
                        throw new System.Exception("Workflow state is in use!");
                    } else
                    {
                        var obj = await _commonManipulations.GetSingle(x => x.Id == id);

                        await _commonManipulations.Delete(obj);
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task UpdateFirstAndLastListItem(WorkflowState obj)
        {
            if (obj.IsFirstStep)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsFirstStep);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsFirstStep).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
            if (obj.IsLastStep)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsLastStep);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsLastStep).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}
