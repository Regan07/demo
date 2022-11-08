using Avalia.Urdal.API.Filters;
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
        private readonly ILogger _logger;
        public OpenCallbackController(ILogger logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [Route("sensors_data")]
        public ActionResult<bool> SensorsEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            string domain, object model)//async Task<
        {

            _logger.Info("sensors_data event is called, Domain : " + domain);
            _logger.Info("sensors_data event is called, Data: " + JsonConvert.SerializeObject(model));

            return true;
        }
    }
}
