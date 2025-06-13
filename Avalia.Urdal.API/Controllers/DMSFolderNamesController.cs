using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
    public class DMSFolderNamesController : ControllerBase
    {
        private readonly IDBRepository<ModuleFoldersForDMS> _dbRepository;
        private readonly IAuthServices _authServices;

        public DMSFolderNamesController(IDBRepository<ModuleFoldersForDMS> dbRepository,
            IAuthServices authServices)
        {
            _dbRepository = dbRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ModuleFoldersForDMS>> Get()
        {
            var result = await _dbRepository.GetAll();
            return result;
        }

        [HttpPost]
        public async Task<IEnumerable<ModuleFoldersForDMS>> Post([FromBody] Dictionary<int, string> folderNames)
        {
            var existingObjs = await _dbRepository.GetAll();
            foreach (var item in existingObjs)
            {
                if (folderNames.ContainsKey(item.Module_Id))
                {
                    var newValue = folderNames[item.Module_Id];
                    item.FolderName = newValue;
                    item.UpdatedAt = DateTime.Now;
                    item.UpdatedBy = _authServices.GetUserId();
                    await _dbRepository.Update(item);
                }
            }
            return existingObjs;
        }
    }
}
