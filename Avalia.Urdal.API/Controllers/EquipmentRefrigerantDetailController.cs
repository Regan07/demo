using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Interfaces;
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
    public class EquipmentRefrigerantDetailController : ControllerBase
    {
        private readonly IDBRepository<EquipmentRefrigerantDetail> _commonManipulations;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public EquipmentRefrigerantDetailController(IDBRepository<EquipmentRefrigerantDetail> commonManipulations,
            ISyncForIntegrations syncForIntegrations)
        {
            _commonManipulations = commonManipulations;
            _syncForIntegrations = syncForIntegrations;
        }


        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<EquipmentRefrigerantDetail> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost("bulk_save/{id}")]
        public async Task<IEnumerable<EquipmentRefrigerantDetail>> Post(int id, [FromBody] List<EquipmentRefrigerantDetail> equipmentRefrigerantDetails)
        {
            var result = new List<EquipmentRefrigerantDetail>();
            var equipmentRefrigerants = await _commonManipulations.GetMultiple(x => x.EquipmentId == id);
            if (equipmentRefrigerants.Count() > equipmentRefrigerantDetails.Count)
            {
                var threshold = equipmentRefrigerantDetails.Count;
                equipmentRefrigerants = equipmentRefrigerants.Where(x => x.CircleNo > threshold);
                // Delete the filtered records
                foreach (var record in equipmentRefrigerants)
                {
                    await _commonManipulations.Delete(record);
                }
            }
            foreach (var item in equipmentRefrigerantDetails)
            {
                item.EquipmentId = id;
                if (item.Id > 0)
                {
                    var updatedObj = await _commonManipulations.Update(item);
                    result.Add(updatedObj);
                 }
                else
                {
                    var obj = await _commonManipulations.Add(item);
                    result.Add(obj);
                }
            }
            return result;
        }
    }
}
