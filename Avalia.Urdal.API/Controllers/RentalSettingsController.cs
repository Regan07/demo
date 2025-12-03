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
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]

    public class RentalSettingsController : ControllerBase
    {
        private readonly IDBRepository<RentalSetting> _commonManipulations;
        private readonly IDBRepository<PricePeriodForRental> _pricePeriodRepository;
        public RentalSettingsController(
            IDBRepository<RentalSetting> commonManipulations,
            IDBRepository<PricePeriodForRental> pricePeriodRepository)
        {
            _commonManipulations = commonManipulations;
            _pricePeriodRepository = pricePeriodRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<RentalSetting>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RentalSetting>> Get(int id)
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
            [FromServices] IPDOData<RentalSetting> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<RentalSetting>> Post(RentalSetting obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await ManageQuarterlyPeriod(newObj.EnabledQuarterlyInvoicing);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RentalSetting>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await ManageQuarterlyPeriod(newObj.EnabledQuarterlyInvoicing);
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

        private async Task ManageQuarterlyPeriod(bool? enabledQuarterlyInvoicing)
        {
            var quarterlyPeriod = await _pricePeriodRepository.GetSingle(x => x.Value == "quarter");

            if (enabledQuarterlyInvoicing == true)
            {
                // Enable quarterly period - create if doesn't exist, activate if exists
                if (quarterlyPeriod == null)
                {
                    // Create new quarterly period
                    var newPeriod = new PricePeriodForRental
                    {
                        Name = "Quarterly",
                        Value = "quarterly",
                        IsActive = true
                    };
                    await _pricePeriodRepository.Add(newPeriod);
                }
                else if (quarterlyPeriod.IsActive != true)
                {
                    quarterlyPeriod.IsActive = true;
                    await _pricePeriodRepository.Update(quarterlyPeriod);
                }
            }
            else if (enabledQuarterlyInvoicing == false && quarterlyPeriod != null)
            {
                // Disable quarterly period if it exists
                quarterlyPeriod.IsActive = false;
                await _pricePeriodRepository.Update(quarterlyPeriod);
            }
        }

        
    }
}
