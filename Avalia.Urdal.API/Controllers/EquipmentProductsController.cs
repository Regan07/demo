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

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
        public ActionResult<List<EquipmentProduct>> Get()
        {
            return _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<EquipmentProduct> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<EquipmentProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public ActionResult<EquipmentProduct> Post(EquipmentProduct obj)
        {
            var newObj = _commonManipulations.Add(obj);
            return newObj;
        }
        [HttpPost("bulk_save/{id}")]
        public ActionResult<List<EquipmentProduct>> Post(int id, [FromBody] List<EquipmentProduct> equipmentProducts)
        {
            var result = new List<EquipmentProduct>();
            equipmentProducts.ForEach(x =>
            {
                x.Equipment_Id = id;
                if (x.Id > 0)
                {
                    var obj = _commonManipulations.Update(x);
                    result.Add(obj);
                } else
                {
                    var obj = _commonManipulations.Add(x);
                    result.Add(obj);
                }
            });
            return result;
        }

        [HttpPut("{id}")]
        public ActionResult<EquipmentProduct> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
