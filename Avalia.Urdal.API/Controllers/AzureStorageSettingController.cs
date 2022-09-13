using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AzureStorageSettingController : ControllerBase
    {
        private readonly IDBRepository<AzureStorageSetting> _dBRepository;
        public AzureStorageSettingController(IDBRepository<AzureStorageSetting> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<ActionResult<AzureStorageSetting>> Get()
        {
            return await _dBRepository.GetSingle(x => x.Id != 0);
        }

        [HttpPost]
        public async Task<ActionResult<AzureStorageSetting>> Post(AzureStorageSetting model)
        {
            var record = await _dBRepository.GetSingle(x => x.Id != 0);

            if (record == null)
            {
                record = model;
                return await _dBRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                return await _dBRepository.Update(model);
            }
        }
    }
}
