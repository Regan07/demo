using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WebPagesController : ControllerBase
    {
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        public WebPagesController(IAdminDBRepository<Tenant> tenantsRepository,
            IAuthServices authServices,
            IConfiguration configuration)
        {
            _tenantsRepository = tenantsRepository;
            _authServices = authServices;
            _configuration = configuration;
        }

        private void makeSureSuperAdmin()
        {
            var userName = _authServices.GetUserName();
            if (!Constants.SuperAdmins.Contains(userName))
            {
                throw new Exception("Unauthorized access!");
            }
        }

        [HttpGet("{tenant_id}")]
        public async Task<ActionResult<List<WebPage>>> Get(int tenant_id)
        {
            makeSureSuperAdmin();

            var tenantObj = await getTenant(tenant_id);
            IDBRepository<WebPage> dBRepository = new DBRepository<WebPage>(_configuration, tenantObj.DBName);
            var allRecords = await dBRepository.GetAll();
            return allRecords.OrderBy(x =>x.Is_Setting_Page ?? false).OrderBy(x =>x.Order_No ?? 0).ToList();
        }

        [HttpPost("{tenant_id}")]
        public async Task<ActionResult<bool>> Post(
            int tenant_id,
            [FromBody] List<WebPage> models)
        {
            makeSureSuperAdmin();

            var tenantObj = await getTenant(tenant_id);
            IDBRepository<WebPage> dBRepository = new DBRepository<WebPage>(_configuration, tenantObj.DBName);

            foreach (var item in models)
            {
                if(item.Id != 0)
                {
                    await dBRepository.Update(item);
                }
            }

            return true;
        }


        private async Task<Tenant> getTenant(int tenantId)
        {
            var tenantObj = await _tenantsRepository.GetById(tenantId);
            if(tenantObj == null)
            {
                throw new Exception("No tenant is found");
            }
            return tenantObj;
        }
    }
}
