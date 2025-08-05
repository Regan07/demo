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
    public class LeadAddressesController : ControllerBase
    {

        private readonly IDBRepository<LeadAddress> _dBRepository;
        private readonly IDBRepository<Lead> _leadsRepository;

        public LeadAddressesController(IDBRepository<LeadAddress> dBRepository,
            IDBRepository<Lead> leadsRepository,
            ISyncForIntegrations syncForIntegrations)
        {
            _dBRepository = dBRepository;
            _leadsRepository = leadsRepository;
        }

        [PublicEndpoint]
        [HttpGet]
        public async Task<IEnumerable<LeadAddress>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [PublicEndpoint]
        [HttpGet]
        [Route("get_first_or_default/{lead_id}")]
        public async Task<ActionResult<LeadAddress>> GetFirstOrDefault(int lead_id)
        {
            //read the postal address
            var address = await _dBRepository.GetSingle(x => x.Lead_Id == lead_id && x.IsDefault != null && (bool)x.IsDefault);
            if (address == null)
            {
                address = await _dBRepository.GetSingle(x => x.Type == 1 && x.Lead_Id == lead_id);
            }
            if (address == null)
            {
                address = await _dBRepository.GetSingle(x => x.Lead_Id == lead_id);
            }
            return address;
        }

        [PublicEndpoint]
        [HttpGet("{id}")]
        public async Task<ActionResult<LeadAddress>> Get(int id)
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
            [FromServices] IPDOData<LeadAddress> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<LeadAddress>> Post(
            [FromBody] LeadAddress obj, bool createBuilding)
        {
            var newObj = await _dBRepository.Add(obj);

            if (newObj.IsDefault == true)
            {
                var customerObj = await _leadsRepository.GetById(newObj.Lead_Id);

                if (customerObj != null)
                {
                    customerObj.Address = newObj.Address1;
                    customerObj.PostCode = newObj.PostCode;
                    customerObj.City = newObj.City;

                    await _leadsRepository.Update(customerObj);
                }
            }

            if (createBuilding)
            {
               //
            }

            await UpdateDefaultListItem(newObj);

            return newObj;
        }

        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<LeadAddress>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                bool? isDefaultOnExist = obj.IsDefault;
                var newObj = await _dBRepository.Update(obj, parameters);

                if (isDefaultOnExist != true && newObj.IsDefault == true)
                {
                    var customerObj = await _leadsRepository.GetById(newObj.Lead_Id);

                    if (customerObj != null)
                    {
                        customerObj.Address = newObj.Address1;
                        customerObj.PostCode = newObj.PostCode;
                        customerObj.City = newObj.City;

                        await _leadsRepository.Update(customerObj);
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

        [PublicEndpoint]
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

        [PublicEndpoint]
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

        private async Task UpdateDefaultListItem(LeadAddress obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _dBRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault && x.Lead_Id == obj.Lead_Id);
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