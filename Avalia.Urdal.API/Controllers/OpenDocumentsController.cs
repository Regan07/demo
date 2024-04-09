using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpenDocumentsController : ControllerBase
    {
        private readonly IDBRepository<OpenDocument> _dBRepository;
        public OpenDocumentsController(IDBRepository<OpenDocument> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<ActionResult<OpenDocument>> Get()
        {
            return await _dBRepository.GetSingle(x => x.Id != 0);
        }

        [HttpPost]
        public async Task<ActionResult<OpenDocument>> Post(OpenDocument model)
        {
            if (!string.IsNullOrEmpty(model.AzurePath) || !string.IsNullOrEmpty(model.SharePointId))
            {
                var record = await _dBRepository.GetSingle(x => model.AzurePath == x.AzurePath 
                                                                || model.SharePointId == x.SharePointId);
                if (record != null)
                {
                    record = await _dBRepository.Update(model);
                }
                else
                {
                    record = await _dBRepository.Add(model);
                }

                return record;
            } 
            else
            {
                throw new Exception("Sharepoint or AzurePath should be there...");
            }
        }
    }
}
