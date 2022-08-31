using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AirExtractAndSuppliesController : ControllerBase
    {
        private readonly IDBRepository<AirExtractAndSupply> _dBRepository;
        public AirExtractAndSuppliesController(IDBRepository<AirExtractAndSupply> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<AirExtractAndSupply>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AirExtractAndSupply>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
            [FromServices] IPDOData<AirExtractAndSupply> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpGet]
        [Route("get_count/{equipment_Id}")]
        public async Task<ActionResult<int>> GetCount(int equipment_id)
        {
            var records = await _dBRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            return records.Count();
        }

        [HttpPost]
        public async Task<ActionResult<AirExtractAndSupply>> Post(AirExtractAndSupply obj)
        {
            if(obj.Qty != 0 && obj.Supplier_Id != null && obj.Supplier_Id != 0)
            {
                var newObj = await _dBRepository.Add(obj);
                return newObj;
            }
            return null;
            
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AirExtractAndSupply>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<bool>> BulkUpdate(int id, [FromBody] List<AirExtractAndSupply> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if(list[i].Qty != 0 && list[i].Supplier_Id != null && list[i].Supplier_Id != 0)
                    {
                        list[i].Equipment_Id = id;
                        if (list[i].Id != 0)
                        {
                            await _dBRepository.Update(list[i]);
                        }
                        else
                        {
                            await _dBRepository.Add(list[i]);
                        }
                    }
                    
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}