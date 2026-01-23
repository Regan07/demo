using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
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
        private readonly IChecklistApiServices _checklistApiServices;
        public AzureStorageSettingController(IDBRepository<AzureStorageSetting> dBRepository, IChecklistApiServices checklistApiServices)
        {
            _dBRepository = dBRepository;
            _checklistApiServices = checklistApiServices;
        }

        [HttpGet]
        public async Task<ActionResult<AzureStorageSetting>> Get()
        {
            return await _dBRepository.GetSingle(x => x.Id != 0);
        }

        [HttpPost]
        public async Task<ActionResult<AzureStorageSetting>> Post(
            [FromServices] IAuthServices authServices,
            [FromServices] IAzureStorageServices azureStorageServices,
            AzureStorageSetting model)
        {
            var record = await _dBRepository.GetSingle(x => x.Id != 0);

            if (record == null)
            {
                record = model;
                record = await _dBRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                record = await _dBRepository.Update(model);
            }

            //make sure share
            await azureStorageServices.MakeSureShare();

            try
            {
                var domain = authServices.GetDomain();
                await _checklistApiServices.SyncAzureConfigOnChecklistTenant(domain);
            } 
            catch
            {
                //
            }


            return record;
        }
    }
}
