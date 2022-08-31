using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    
    public class ToDoListTypeController : ControllerBase
    {
        private readonly IDBRepository<ToDoList> _toDoList;
        public ToDoListTypeController(IDBRepository<ToDoList> toDoList)
        {
            _toDoList = toDoList;
        }
        [HttpGet]
        public async Task<IEnumerable<ToDoList>> Get()
        {
            var result = await _toDoList.GetAll();
            return result.OrderBy(x => x.Title);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ToDoList>> Get(int id)
        {
            var obj = await _toDoList.GetSingle(x => x.Id == id);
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
            [FromServices] IPDOData<ToDoList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ToDoList>> Post(ToDoList obj)
        {
            var newObj = await _toDoList.Add(obj);
            UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ToDoList>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _toDoList.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _toDoList.Update(obj, parameters);
                UpdateDefaultListItem(newObj);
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
            var obj = await _toDoList.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _toDoList.Delete(obj);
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
                return await _toDoList.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private async void UpdateDefaultListItem(ToDoList obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _toDoList.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _toDoList.Update(item, param);
                    }
                }
            }
        }
    }
}
