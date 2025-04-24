using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        public DocumentFileNamesController(IDBRepository<DocumentFileName> dbRepository)
        {
            _dbRepository = dbRepository;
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
                    await _dbRepository.Update(item);
                }
            }
            return existingObjs;
        }
    }
}
