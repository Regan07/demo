using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentProductsController : ControllerBase
    {

        private readonly IDBRepository<EquipmentProduct> _commonManipulations;
        public EquipmentProductsController(IDBRepository<EquipmentProduct> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentProduct>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentProduct>> Get(int id)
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
            [FromServices] IPDOData<EquipmentProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentProduct>> Post(EquipmentProduct obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }
        [HttpPost("bulk_save/{id}")]
        public async Task<IEnumerable<EquipmentProduct>> Post(int id, [FromBody] List<EquipmentProduct> equipmentProducts)
        {
            var result = new List<EquipmentProduct>();

            foreach (var x in equipmentProducts)
            {
                x.Equipment_Id = id;
                if (x.Id > 0)
                {
                    var obj = await _commonManipulations.Update(x);
                    result.Add(obj);
                }
                else
                {
                    var obj = await _commonManipulations.Add(x);
                    result.Add(obj);
                }
            }
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentProduct>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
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
    }
}
