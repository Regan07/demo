using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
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
    public class MaterialSettingsController : Controller
    {
        private readonly IMaterialSettingServices _materialSettingServices;
        public MaterialSettingsController(IMaterialSettingServices materialSettingServices)
        {
            _materialSettingServices = materialSettingServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<MaterialSetting>>> Get()
        {
            var result = await _materialSettingServices.GetAll();
            return result.ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MaterialSetting>> Get(int id)
        {
            var obj = await _materialSettingServices.GetById(id);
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
            [FromServices] IPDOData<MaterialSetting> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<MaterialSetting>> Post(MaterialSetting obj)
        {
            var newObj = await _materialSettingServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MaterialSetting>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _materialSettingServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _materialSettingServices.Update(obj, parameters);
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
            var obj = await _materialSettingServices.GetById(id);
            if (obj != null)
            {
                return await _materialSettingServices.Delete(obj);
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
                return await _materialSettingServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
