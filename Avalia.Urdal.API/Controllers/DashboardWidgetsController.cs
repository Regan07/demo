using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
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
    public class DashboardWidgetsController : ControllerBase
    {
        private readonly IDBRepository<DashboardWidget> _commonManipulations;
        public DashboardWidgetsController(IDBRepository<DashboardWidget> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<DashboardWidget>>> BulkUpdate([FromBody] List<DashboardWidget> list)
        {
            var result = new List<DashboardWidget>();
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var obj  = await _commonManipulations.Update(list[i]);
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
    }
}