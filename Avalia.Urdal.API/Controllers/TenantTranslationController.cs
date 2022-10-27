using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TenantTranslationController : ControllerBase
    {
        private readonly IDBRepository<Avalia.Urdal.DAL.Models.Translation> _dBRepository;
        public TenantTranslationController(IDBRepository<Avalia.Urdal.DAL.Models.Translation> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Avalia.Urdal.DAL.Models.Translation>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.SectionKey);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Avalia.Urdal.DAL.Models.Translation>> Get(int id)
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

        //[HttpPost]
        //public async Task<ActionResult<Translation>> Post(Translation obj)
        //{
        //    var newObj = await _dBRepository.Add(obj);
        //    return newObj;
        //}

        //[HttpPut("{id}")]
        //public async Task<ActionResult<Translation>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        //{
        //    var obj = await _dBRepository.GetById(id);
        //    if (obj != null)
        //    {
        //        var newObj = await _dBRepository.Update(obj, parameters);
        //        return newObj;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<Avalia.Urdal.DAL.Models.Translation> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        await _dBRepository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
