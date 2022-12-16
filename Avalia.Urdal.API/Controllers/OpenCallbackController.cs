using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
        private readonly IConfiguration _configuration;
        public OpenCallbackController(ILoggerManager logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("sensors_data")]
        public async Task<ActionResult<bool>> SensorsEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            string domain, SensorCallbackPostModel model)//async Task<
        {

            _logger.LogInfo("sensors_data event is called, Domain : " + domain);
            _logger.LogInfo("sensors_data event is called, Data: " + JsonConvert.SerializeObject(model));
            if(domain == "avalia")
            {
                domain = "avalia_no";
            }
            var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
            if(tenantObj != null)
            {
                IEquipmentSensorServices equipmentSensorServices = new EquipmentSensorServices(_configuration, tenantObj.DBName);
                await equipmentSensorServices.RegisterSensorData(model);
            }
            else
            {
                throw new System.Exception($"No such tenant ({domain}) found!");
            }
            return true;
        }

        [HttpPost]
        [Route("receive_from_mailparser")]
        public async Task<ActionResult<bool>> ReceiveFromMailParser(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            string domain, [FromForm] SensorCallbackPostModel model)//async Task<
        {
            _logger.LogInfo("receive_from_mailparser event is called, Domain : " + domain);
            _logger.LogInfo("receive_from_mailparser event is called, Data: " + JsonConvert.SerializeObject(model));

            return true;
        }
    }
}
