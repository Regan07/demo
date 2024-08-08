using Avalia.Urdal.API.Filters;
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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class RelatedEquipmentTypeController : ControllerBase
    {

        private readonly IDBRepository<RelatedEquipmentType> _dBRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;


        public RelatedEquipmentTypeController(IDBRepository<RelatedEquipmentType> dBRepository,
            IDBRepository<Equipment> equipmentRepository,
            ISyncForIntegrations syncForIntegrations)
        {
            _dBRepository = dBRepository;
            _equipmentRepository = equipmentRepository;

        }

        [HttpGet]
        public async Task<IEnumerable<RelatedEquipmentType>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RelatedEquipmentType>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
            [FromServices] IPDOData<RelatedEquipmentType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<RelatedEquipmentType>> Post(RelatedEquipmentType obj)
        {
            var newObj = await _dBRepository.Add(obj);
            await UpdateDefaultListItem(newObj);

            return newObj;
        }
        
        [HttpGet("getrelatedequipmenttypes/{equipmenttypeid}")]
        public async Task<ActionResult<IEnumerable<RelatedEquipmentType>>> GetRelatedEquipmentTypes(int equipmenttypeid)
        {
            var allObjects = await _dBRepository.GetAll();
            var relatedTypes = allObjects.Where(record => record.EquipmentType != null &&
                             record.EquipmentType.Trim('[', ']')
                                           .Split(',')
                                           .Select(s => s.Trim())
                                           .Select(int.Parse)
                                           .Contains(equipmenttypeid));
            return relatedTypes.ToList();
        }
        [HttpGet("getrelatedequipmenttypesforequipment/{equipmentid}")]
        public async Task<ActionResult<IEnumerable<RelatedEquipmentType>>> GetRelatedEquipmentTypeByEquipment(int equipmentid)
        {
            var equipmentObject = await _equipmentRepository.GetById(equipmentid);

            if (equipmentObject == null)
            {
                return NotFound();
            }

            if (equipmentObject.Type_Id != 0 && equipmentObject.Type_Id != null)
            {
                var allObjects = await _dBRepository.GetAll();
                var relatedTypes = allObjects.Where(record =>
                {
                    if (record.EquipmentType == null)
                        return false;

                    var equipmentTypeIds = record.EquipmentType
                        .Trim('[', ']')
                        .Split(',')
                        .Select(s => int.TryParse(s.Trim(), out var id) ? id : (int?)null)
                        .Where(id => id.HasValue)
                        .Select(id => id.Value)
                        .ToList();

                    return equipmentTypeIds.Contains((int)equipmentObject.Type_Id);
                });

                return Ok(relatedTypes.ToList());
            }
            else
            {
                // Return an empty list if Type_Id is 0
                return Ok(new List<RelatedEquipmentType>());
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RelatedEquipmentType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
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
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);
                return true;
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
                var addresses = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (addresses != null && addresses.Count() > 0)
                {
                    foreach (var address in addresses)
                    {
                        await _dBRepository.Delete(address);
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task UpdateDefaultListItem(RelatedEquipmentType obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _dBRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _dBRepository.Update(item, param);
                    }
                }
            }
        }
    }
}