using System.Collections.Generic;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingAddressesController : ControllerBase
    {
        private readonly IDBRepository<BuildingAddress> _dBRepository;
        private readonly IDBRepository<Building> _buildingsRepository;

        public BuildingAddressesController(IDBRepository<BuildingAddress> dBRepository,
            IDBRepository<Building> buildingsRepository)
        {
            _dBRepository = dBRepository;
            _buildingsRepository = buildingsRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<BuildingAddress>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("get_first_or_default/{building_id}")]
        public async Task<ActionResult<BuildingAddress>> GetFirstOrDefault(int building_id)
        {
            //read the postal address
            var address = await _dBRepository.GetSingle(x => x.BuildingId == building_id && x.IsDefault != null && (bool)x.IsDefault);
            
            if (address == null)
            {
                address = await _dBRepository.GetSingle(x => x.BuildingId == building_id);
            }
            return address;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingAddress>> Get(int id)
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
            [FromServices] IPDOData<BuildingAddress> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<BuildingAddress>> Post(BuildingAddress obj)
        {
            var newObj = await _dBRepository.Add(obj);

            if (newObj.IsDefault == true)
            {
                var buildingObj = await _buildingsRepository.GetById(newObj.BuildingId);

                if (buildingObj != null)
                {
                    buildingObj.Address = newObj.Address1;
                    buildingObj.Zip = newObj.PostCode;
                    buildingObj.City = newObj.City;

                    await _buildingsRepository.Update(buildingObj);
                }
            }

            await UpdateDefaultListItem(newObj);


            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BuildingAddress>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                bool? isDefaultOnExist = obj.IsDefault;
                var newObj = await _dBRepository.Update(obj, parameters);

                if (isDefaultOnExist != true && newObj.IsDefault == true)
                {
                    var buildingObj = await _buildingsRepository.GetById(newObj.BuildingId);

                    if (buildingObj != null)
                    {
                        buildingObj.Address = newObj.Address1;
                        buildingObj.Zip = newObj.PostCode;
                        buildingObj.City = newObj.City;

                        await _buildingsRepository.Update(buildingObj);
                    }
                }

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

        private async Task UpdateDefaultListItem(BuildingAddress obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _dBRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault && x.BuildingId == obj.BuildingId);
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
