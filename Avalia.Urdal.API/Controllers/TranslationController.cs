using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]

    public class TranslationController : ControllerBase
    {
        private readonly IAdminDBRepository<Translation> _dBRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public TranslationController(IAdminDBRepository<Translation> dBRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IConfiguration configuration)
        {
            _dBRepository = dBRepository;
            _tenantsRepository = tenantsRepository;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
        }
        [HttpGet]
        public async Task<IEnumerable<Translation>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.SectionKey);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("{id}")]
        public async Task<ActionResult<Translation>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate(
            [FromBody] List<Translation> list)
        {
            if (list != null)
            {
                List<Translation> changedWords = new List<Translation>();
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var changedWord = await _dBRepository.Update(list[i]);
                        changedWords.Add(changedWord);
                    }
                    else
                    {
                        var changedWord = await _dBRepository.Add(list[i]);
                        changedWords.Add(changedWord);
                    }
                }
                //update translation on all tenants
                if (changedWords.Count > 0)
                {
                    await updateTranslationsOnAllOtherTenants(changedWords);
                }
            }
            return true;
        }

        private async Task updateTranslationsOnAllOtherTenants(List<Translation> changedWords)
        {
            var allTenants = await _tenantsRepository.GetAll();
            foreach (var tenant in allTenants)
            {
                IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var allWords = await translationsRepository.GetAll();
                foreach (var changedWord in changedWords)
                {
                    var word = allWords.FirstOrDefault(x => x.SectionKey == changedWord.SectionKey && x.Key == changedWord.Key);
                    if (word != null)
                    {
                        word.En_Value = changedWord.En_Value;
                        word.No_Value = changedWord.No_Value;
                        word.Po_Value = changedWord.Po_Value;
                        word.Sw_Value = changedWord.Sw_Value;
                        await translationsRepository.Update(word);
                    }
                }
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
