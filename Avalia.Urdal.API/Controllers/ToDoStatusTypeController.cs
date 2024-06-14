using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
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
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoStatusTypeController : ControllerBase
    {
        private readonly IDBRepository<ToDoStatusType> _commonManipulations;
        public ToDoStatusTypeController(IDBRepository<ToDoStatusType> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ToDoStatusType>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.Name);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ToDoStatusType>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
            [FromServices] IPDOData<ToDoStatusType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ToDoStatusType>> Post(ToDoStatusType obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ToDoStatusType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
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
            var obj = await _commonManipulations.GetById(id);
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

        private async Task UpdateDefaultListItem(ToDoStatusType obj)
        {
            /*if ((obj.IsDefault != null && (bool)obj.IsDefault) || (obj.IsOpen != null && (bool)obj.IsOpen) || (obj.IsClosed != null && (bool)obj.IsClosed))
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.Id != obj.Id && ((x.IsDefault != null && (bool)x.IsDefault) || (obj.IsOpen != null && (bool)obj.IsOpen) || (obj.IsClosed != null && (bool)obj.IsClosed)));
                foreach (var item in allRecords)
                {
                    var param = new Dictionary<string, object>();
                    if (obj.IsDefault != null && (bool)obj.IsDefault)
                    {
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                    }
                    if (obj.IsOpen != null && (bool)obj.IsOpen)
                    {
                        param.Add(nameof(item.IsOpen).ToLower(), false);
                    }
                    if (obj.IsClosed != null && (bool)obj.IsClosed)
                    {
                        param.Add(nameof(item.IsClosed).ToLower(), false);
                    }
                    await _commonManipulations.Update(item, param);
                }
            }*/


            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }

        }

    }
}