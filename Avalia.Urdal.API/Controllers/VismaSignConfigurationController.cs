using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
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
    public class VismaSignConfigurationController : ControllerBase
    {
        private readonly IDBRepository<VismaSignConfiguration> _commonManipulations;
        public VismaSignConfigurationController(IDBRepository<VismaSignConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<VismaSignConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new VismaSignConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<VismaSignConfiguration>> Post(VismaSignConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                return await _commonManipulations.Add(obj);
            }
            else
            {
                obj.Id = existingObj.Id;
                return await _commonManipulations.Update(obj);
            }
        }

        [HttpGet]
        [Route("get_file_signature_info")]
        public async Task<ActionResult<VismaSignDocumentViewModel>> Get(
            [FromServices] IVismaSignServices vismaSignServices,
            [FromServices] IDBRepository<VismaSignTrack> vismaSignTrackRepo,
            string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                var signExists = await vismaSignTrackRepo.GetSingle(x => x.FilePath == filePath);
                if (signExists != null)
                {
                    var documentObj = await vismaSignServices.DocumentGet(signExists.DocumentId);
                    return documentObj;
                }
            }
            return null;
        }

    }
}
