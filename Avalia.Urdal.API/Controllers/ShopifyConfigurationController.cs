using Avalia.Urdal.API.Filters;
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
    public class ShopifyConfigurationController : Controller
    {
        private readonly IDBRepository<ShopifyConfiguration> _commonManipulations;
        public ShopifyConfigurationController(IDBRepository<ShopifyConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ShopifyConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new ShopifyConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<ShopifyConfiguration>> Post(ShopifyConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.ShopUrl = obj.ShopUrl;
                existingObj.AccessToken = obj.AccessToken;
                existingObj = await _commonManipulations.Update(existingObj);
            }


            return existingObj;
        }
    }
}
