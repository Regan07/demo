using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EnabledIntegrationsController : ControllerBase
    {

        private readonly IDBRepository<EnabledIntegration> _dbRepository;

        public EnabledIntegrationsController(IDBRepository<EnabledIntegration> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<string>> Get()
        {
            List<string> integrations = new List<string>();
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if(record != null && !string.IsNullOrEmpty(record.Integrations))
            {
                integrations = JsonConvert.DeserializeObject<List<string>>(record.Integrations);
            }
            return integrations;
        }
    }
}
