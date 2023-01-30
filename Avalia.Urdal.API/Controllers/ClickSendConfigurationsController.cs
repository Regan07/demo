using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ClickSendConfigurationsController : ControllerBase
    {
        private readonly IDBRepository<ClickSendConfiguration> _dBRepository;
        public ClickSendConfigurationsController(IDBRepository<ClickSendConfiguration> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<ActionResult<ClickSendConfiguration>> Get()
        {
            var obj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new ClickSendConfiguration();
            }
            return obj;
        }

        [HttpPost]
        public async Task<ActionResult<ClickSendConfiguration>> Post(ClickSendConfiguration obj)
        {
            var existingObj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                return await _dBRepository.Add(obj);
            }
            else
            {
                obj.Id = existingObj.Id;
                return await _dBRepository.Update(obj);
            }
        }
    }
}
