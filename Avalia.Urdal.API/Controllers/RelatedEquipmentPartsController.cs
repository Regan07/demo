using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
    public class RelatedEquipmentPartsController : ControllerBase
    {
        private readonly IDBRepository<RelatedEquipmentParts> _commonManipulations;

        public RelatedEquipmentPartsController(IDBRepository<RelatedEquipmentParts> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<RelatedEquipmentParts>> Get()
        {
            return await _commonManipulations.GetAll();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<RelatedEquipmentParts>> Get(int id)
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
            [FromServices] IPDOData<RelatedEquipmentParts> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<RelatedEquipmentParts>> Post(RelatedEquipmentParts obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RelatedEquipmentParts>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<RelatedEquipmentParts>>> BulkUpdate(int id, [FromBody] List<RelatedEquipmentParts> list)
        {
            var result = new List<RelatedEquipmentParts>();
            if (list != null)
            {
                // Get all child equipment IDs from the list that need validation
                var childEquipmentIds = list.Where(x => x.ChildEquipmentId != 0 && x.ChildEquipmentId != null)
                                            .Select(x => x.ChildEquipmentId.Value)
                                            .Distinct()
                                            .ToList();

                // Fetch all existing relations for these child equipment IDs in one query
                IEnumerable<RelatedEquipmentParts> existingRelations = new List<RelatedEquipmentParts>();


                if (childEquipmentIds.Any()) 
                {
                    existingRelations = await _commonManipulations.GetMultiple(x => childEquipmentIds.Contains(x.ChildEquipmentId.Value));
                }
                    
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].EquipmentId != 0 || list[i].RelatedEquipmentTypeId != 0)
                    {
                        list[i].EquipmentId = id;
                        
                        // Validate that ChildEquipmentId is only associated with one parent
                        if (list[i].ChildEquipmentId != 0 && list[i].ChildEquipmentId != null)
                        {
                            var existingRelation = existingRelations.FirstOrDefault(x => x.ChildEquipmentId == list[i].ChildEquipmentId && x.Id != list[i].Id);
                            if (existingRelation != null)
                            {
                                return BadRequest(new { 
                                    message = $"Child equipment {list[i].ChildEquipmentId} is already associated with another parent equipment (ID: {existingRelation.EquipmentId}). A child can only have one parent." 
                                });
                            }
                        }
                        
                        var obj = new RelatedEquipmentParts();
                        if (list[i].Id != 0)
                        {
                            obj = await _commonManipulations.Update(list[i]);
                        }
                        else
                        {
                            obj = await _commonManipulations.Add(list[i]);
                        }
                        result.Add(obj);
                    }
                }
            }
            return result;
        }

        [HttpGet]
        [Route("get_by_equipment/{equipment_id}")]
        public async Task<IEnumerable<RelatedEquipmentParts>> GetByContact(int equipment_id)
        {
            return await _commonManipulations.GetMultiple(x => x.EquipmentId == equipment_id);
        }
    }
}
