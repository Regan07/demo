using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NLog;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]/{domain}/")]
    [ApiController]
    public class OpenCallbackController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        public OpenCallbackController(ILoggerManager logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [Route("sensors_data")]
        public ActionResult<bool> SensorsEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            string domain, SensorCallbackPostModel model)//async Task<
        {

            _logger.LogInfo("sensors_data event is called, Domain : " + domain);
            _logger.LogInfo("sensors_data event is called, Data: " + JsonConvert.SerializeObject(model));

            //var tenantObj = _

            return true;
        }
    }
}
