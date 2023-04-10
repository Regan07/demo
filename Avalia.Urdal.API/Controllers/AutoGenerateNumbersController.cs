using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AutoGenerateNumbersController : ControllerBase
    {
        private readonly IDBRepository<AutoGenerateNumber> _commonManipulations;
        public AutoGenerateNumbersController(IDBRepository<AutoGenerateNumber> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<AutoGenerateNumber>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new AutoGenerateNumber();
            }
            return obj;
        }

        [HttpGet]
        [Route("get_next_number/{module}")]
        public async Task<ActionResult<int>> GetNextNumber(string module)
        {
            if (string.IsNullOrEmpty(module))
            {
                throw new Exception("Module Not Found");
            }

            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null) obj = new AutoGenerateNumber();
            switch (module)
            {
                case "machinechecklistcontrolnumber":
                    if (obj.MachineChecklistControlNumber == null) obj.MachineChecklistControlNumber = 0;
                    obj.MachineChecklistControlNumber = obj.MachineChecklistControlNumber + 1;
                    break;
            }

            if (obj.Id > 0)
            {
                obj = await _commonManipulations.Update(obj);
            }
            else
            {
                obj = await _commonManipulations.Add(obj);
            }

            return obj.MachineChecklistControlNumber;
        }
    }
}
