using Avalia.Urdal.API.Filters;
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
    public class UserPreferencesController : ControllerBase
    {
        private readonly IDBRepository<UserPreference> _commonManipulations;
        private readonly IAuthServices _authServices;
        public UserPreferencesController(IDBRepository<UserPreference> commonManipulations, IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<UserPreference>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.UserId);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserPreference>> Get(int id)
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
        [Route("get_identifier_by_user/{userId}")]
        public async Task<IEnumerable<UserPreference>> GetByIdentifier(int userId,
             [FromBody] List<string> identifiers)
        {
            if (identifiers != null && identifiers.Count > 0)
            {
                var obj = await _commonManipulations.GetMultiple(x => x.UserId == userId && identifiers.Contains(x.Identifier));
                if (obj != null)
                {
                    return obj;
                }
            }
            return null;
        }

        [HttpPost]
        [Route("get_by_module/{module}")]
        public async Task<List<UserPreference>> GetByModule(string module)
        {
            if (string.IsNullOrEmpty(module))
            {
                throw new Exception("Module should be passed");
            }

            var userId = _authServices.GetUserId();
            var objs = await _commonManipulations.GetMultiple(x => x.UserId == userId && x.Identifier == module);

            var results = new List<UserPreference>();
            if (objs == null || !objs.Any())
            {
                var newUserPref = new UserPreference()
                {
                    UserId = userId,
                    Identifier = module,
                    Content = "{}",
                    FilterName = "Default",
                    IsDefault = true
                };
                
                newUserPref = await _commonManipulations.Add(newUserPref);
                results.Add(newUserPref);
            } else
            {
                results = objs.ToList();
            }
            
            return results;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<UserPreference> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<UserPreference>> Post(UserPreference obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            if (obj.IsDefault == true)
            {
                await UpdateDefaultListItem(obj);
            }
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<UserPreference>>> BulkSave([FromBody] List<UserPreference> list)
        {
            var result = new List<UserPreference>();
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var obj = await _commonManipulations.Update(list[i]);
                        result.Add(obj);
                    }
                    else
                    {
                        var obj = await _commonManipulations.Add(list[i]);
                        result.Add(obj);
                    }
                }
            }
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserPreference>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                if (obj.IsDefault == true)
                {
                    await UpdateDefaultListItem(newObj);
                }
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

        private async Task UpdateDefaultListItem(UserPreference obj)
        {
            if (obj.IsDefault == true)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefault == true && x.Identifier == obj.Identifier && x.UserId == obj.UserId);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id && obj.Identifier == item.Identifier)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}
