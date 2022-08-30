using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class UniMicroSettingsController : ControllerBase
    {
        private readonly IDBRepository<UniMicroSetting> _commonManipulations;
        public UniMicroSettingsController(IDBRepository<UniMicroSetting> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<UniMicroSetting>> Get()
        {
            return _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<UniMicroSetting> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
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
        public ActionResult<UniMicroSetting> Post(UniMicroSetting obj)
        {
            var newObj = _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<UniMicroSetting> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
