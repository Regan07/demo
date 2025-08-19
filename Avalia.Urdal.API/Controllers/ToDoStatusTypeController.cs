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
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoStatusTypeController : ControllerBase
    {
        private readonly IToDoStatusTypeServices _toDoStatusTypeServices;
        public ToDoStatusTypeController(IToDoStatusTypeServices toDoStatusTypeServices)
        {
            _toDoStatusTypeServices = toDoStatusTypeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ToDoStatusType>> Get()
        {
            return await _toDoStatusTypeServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ToDoStatusType>> Get(int id)
        {
            var obj = await _toDoStatusTypeServices.GetById(id);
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
            var newObj = await _toDoStatusTypeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ToDoStatusType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _toDoStatusTypeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _toDoStatusTypeServices.Update(obj, parameters);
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
            var obj = await _toDoStatusTypeServices.GetById(id);
            if (obj != null)
            {
                return await _toDoStatusTypeServices.Delete(obj);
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
                return await _toDoStatusTypeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}