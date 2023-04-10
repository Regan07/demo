using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class FolderTemplatesController : ControllerBase
    {
        private readonly ISharePointGraphServices _sharePointServices;

        public FolderTemplatesController(ISharePointGraphServices sharePointServices)
        {
            _sharePointServices = sharePointServices;
        }

        [HttpGet]
        [Route("get_templates")]
        public async Task<IEnumerable<SharePointFolder>> Get()
        {
            var sPFolder = await _sharePointServices.FindOrCreateFolder(null, "Templates");
            if (sPFolder == null || string.IsNullOrEmpty(sPFolder.Id))
            {
                throw new Exception("Unable to find/create template folder");
            }
            return await _sharePointServices.GetChildrenFolders(sPFolder.Id);
        }

    }
}
