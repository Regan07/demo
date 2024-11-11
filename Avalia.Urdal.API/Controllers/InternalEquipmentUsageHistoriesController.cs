using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InternalEquipmentUsageHistoriesController : ControllerBase
    {
        private readonly IDBRepository<InternalEquipmentUsageHistory> _commonManipulations;
        private readonly IAuthServices _authServices;
        public InternalEquipmentUsageHistoriesController(IDBRepository<InternalEquipmentUsageHistory> commonManipulations, IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InternalEquipmentUsageHistory>> Get(int id)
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

        [HttpGet("get_by_internalequipment/{equipmentid}")]
        public async Task<ActionResult<InternalEquipmentUsageHistory>> GetByEquipmentId(int equipmentid)
        {
            var obj = await _commonManipulations.GetMultiple(x => x.InternalEquipmentId == equipmentid);
            if (obj != null && obj.Any())
            {
                var latestRecord = obj
                    .OrderByDescending(record => record.Id)
                    .FirstOrDefault();
                return latestRecord;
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
            [FromServices] IPDOData<InternalEquipmentUsageHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<InternalEquipmentUsageHistory>> Post(InternalEquipmentUsageHistory obj)
        {
            var allHistory = await _commonManipulations.GetMultiple(x => x.InternalEquipmentId == obj.InternalEquipmentId);
            if (allHistory != null && allHistory.Any())
            {
                var latestRecord = allHistory
                    .OrderByDescending(record => record.Id)
                    .FirstOrDefault();
                if (latestRecord.CheckedInAt != null && latestRecord.CheckedOutAt != null)
                {
                    var newObj = await _commonManipulations.Add(obj);
                    return newObj;
                } 
                else
                {
                    throw new Exception("The equipment already checked out");
                }
            }
            else
            {
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InternalEquipmentUsageHistory>> Put(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                obj.CheckedInBy = _authServices.GetUserId();
                obj.CheckedInAt = DateTime.Now;
                var newObj = await _commonManipulations.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
    }
}