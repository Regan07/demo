using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class FirstPageTemplateController : Controller
    {
        private readonly IDBRepository<FirstPageTemplate> _commonManipulations;
        public FirstPageTemplateController(IDBRepository<FirstPageTemplate> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<List<FirstPageTemplate>>> Get()
        {
            var listOfWorkflowStates = await _commonManipulations.GetAll();
            return listOfWorkflowStates.OrderBy(x => x.Title).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FirstPageTemplate>> Get(int id)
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

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<FirstPageTemplate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<FirstPageTemplate>> Post(FirstPageTemplate obj, [FromServices] IAuthServices authServices)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<FirstPageTemplate>> Put(int id, 
            [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                var updateDataModel = CommonHelper.Clone(newObj);
                var updated = await _commonManipulations.Update(updateDataModel);
                await UpdateDefaultListItem(newObj);
                return updated;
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private async Task UpdateDefaultListItem(FirstPageTemplate obj)
        {

            if (obj.Can_Download_As_Order_Detail_Report == true)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.Id != obj.Id && x.Can_Download_As_Order_Detail_Report == true);
                foreach (var item in allRecords)
                {
                    var param = new Dictionary<string, object>();
                    if (obj.Can_Download_As_Order_Detail_Report == true)
                    {
                        param.Add(nameof(item.Can_Download_As_Order_Detail_Report).ToLower(), false);
                    }
                    await _commonManipulations.Update(item, param);
                }
            }
        }

    }
}
