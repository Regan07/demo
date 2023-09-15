using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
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
    public class DashboardChartsController : ControllerBase
    {
        private readonly IDBRepository<DashboardChart> _commonManipulations;
        public DashboardChartsController(IDBRepository<DashboardChart> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        [Route("get_dashboard_charts")]
        public async Task<IEnumerable<DashboardChart>> GetAllCharts()
        {
            var results = await _commonManipulations.GetMultiple(x => x.Module == Constants.DASHBOARD_CHART);
            return results.ToList().OrderBy(x => x.SortOrder);
        }

        [HttpGet]
        [Route("get_project_dashboard_charts")]
        public async Task<IEnumerable<DashboardChart>> GetProjectCharts()
        {
            var results = await _commonManipulations.GetMultiple(x => x.Module == Constants.PROJECT_CHART);
            return results.ToList().OrderBy(x => x.SortOrder);
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<DashboardChart>>> BulkUpdate([FromBody] List<DashboardChart> list)
        {
            var result = new List<DashboardChart>();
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
    }
}
