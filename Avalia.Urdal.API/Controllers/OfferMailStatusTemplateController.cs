using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferMailStatusTemplateController : Controller
    {
        private readonly IDBRepository<OfferMailStatusTemplate> _commonManipulations;
        public OfferMailStatusTemplateController(IDBRepository<OfferMailStatusTemplate> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<OfferMailStatusTemplate>> Get()
        {
            var getAll = await _commonManipulations.GetAll();
            return getAll.FirstOrDefault(x => x.Id != 0);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OfferMailStatusTemplate>> Get(int id)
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

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public async Task<ActionResult<OfferMailStatusTemplate>> Post(
            [FromServices] IAuthServices authServices,
            OfferMailStatusTemplate obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                obj.ModifiedBy = authServices.GetUserId();
                obj.ModifiedOn = DateTime.Now;
                existingObj = await _commonManipulations.Update(obj);
            }

            return existingObj;
        }
    }
}
