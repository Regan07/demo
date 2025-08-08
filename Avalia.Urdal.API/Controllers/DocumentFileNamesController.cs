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
    public class DocumentFileNamesController : ControllerBase
    {
        private readonly IDBRepository<DocumentFileName> _dbRepository;
        private readonly IAuthServices _authServices;

        public DocumentFileNamesController(IDBRepository<DocumentFileName> dbRepository,
            IAuthServices authServices)
        {
            _dbRepository = dbRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<DocumentFileName>> Get()
        {
            var result = await _dbRepository.GetAll();
            return result;
        }

        [HttpPost]
        public async Task<IEnumerable<DocumentFileName>> Post([FromBody] Dictionary<string, string> documentNames)
        {
            var existingObjs = await _dbRepository.GetAll();
            foreach (var item in existingObjs)
            {
                if (documentNames.ContainsKey(item.DocumentKey))
                {
                    var newValue = documentNames[item.DocumentKey];
                    item.DocumentName = newValue;
                    item.UpdatedOn = DateTime.Now;
                    item.UpdatedBy = _authServices.GetUserId();
                    await _dbRepository.Update(item);
                }
            }
            return existingObjs;
        }
    }
}
