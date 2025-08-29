using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]

    public class ListConfigurationController : ControllerBase
    {
        private readonly IDBRepository<ListConfiguration> _dbRepository;
        public ListConfigurationController(IDBRepository<ListConfiguration> dBRepository)
        {
            _dbRepository = dBRepository;
        }

        [HttpGet]
        [Route("get_by_module/{module}")]
        public async Task<ActionResult<ListConfiguration>> Get(string module, int userId)
        {
            var objs = await _dbRepository.GetMultiple(x => x.Module == module);
            if (objs != null && objs.Any())
            {
                if (userId > 0)
                {
                    var obj = objs.FirstOrDefault(x => x.UserId == userId);
                    if (obj == null)
                    {
                        var defaultConfig = objs.FirstOrDefault(x => x.UserId == -1);
                        if (defaultConfig != null)
                        {
                            obj = CommonHelper.Clone(defaultConfig);
                            obj.UserId = userId;
                            obj.Id = 0;
                            obj = await _dbRepository.Add(obj);
                        } else
                        {
                            return NotFound();
                        }
                    }
                    return obj;

                } else
                {
                    var defaultConfig = objs.FirstOrDefault();
                    if (defaultConfig != null)
                    {
                        return defaultConfig;
                    } else
                    {
                        return NotFound();
                    }
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("load_by_module/{module}")]
        public async Task<ActionResult<ListConfiguration>> LoadByModule(string module)
        {
            var obj = await _dbRepository.GetSingle(x => x.Module == module);
            return obj;
        }

        [HttpGet]
        [Route("load_by_module_with_custom/{module}")]
        public async Task<ActionResult<ListConfigurationWithCustom>> LoadByModuleWithCustom(string module)
        {
            var obj = await _dbRepository.GetSingle(x => x.Module == module);
            var customObj = await _dbRepository.GetSingle(x => x.Module == module + "_custom");

            var model = new ListConfigurationWithCustom();
            model.Default = obj;
            model.Custom = customObj;

            return model;
        }

        [HttpPost]
        [Route("post_by_module")]
        public async Task<ActionResult<ListConfiguration>> PostByModule(ListConfiguration obj)
        {
            var listObj = await _dbRepository.GetSingle(x => x.Module == obj.Module);
            if (listObj != null)
            {
                listObj.VisibleColumns = obj.VisibleColumns;
                var newObj = await _dbRepository.Update(listObj);
                return newObj;
            }
            else
            {
                var newObj = await _dbRepository.Add(obj);
                return newObj;
            }
        }

        [HttpPut]
        public async Task<ActionResult<ListConfiguration>> Put(ListConfiguration obj)
        {
            var listObj = await _dbRepository.GetById(obj.Id);
            if (listObj != null)
            {
                var newObj = await _dbRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
