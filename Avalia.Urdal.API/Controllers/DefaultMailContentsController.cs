using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultMailContentsController : ControllerBase
    {
        private readonly IDBRepository<DefaultMailContent> _commonManipulations;
        private readonly IDBRepository<DefaultMailContentTranslation> _translationRepository;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        public DefaultMailContentsController(
            IDBRepository<DefaultMailContent> commonManipulations,
            IDBRepository<DefaultMailContentTranslation> translationRepository,
            IDefaultMailContentServices defaultMailContentServices
            )
        {
            _commonManipulations = commonManipulations;
            _translationRepository = translationRepository;
            _defaultMailContentServices = defaultMailContentServices;

        }

       
        [HttpGet]
        [Route("get_with_translation")]
        public async Task<ActionResult<DefaultMailContentTranslationDto>> GetWithTranslations(string action, string language)
        {
            var template = await _commonManipulations.GetSingle(x => x.Action.Equals(action));
            if (template == null)
            {
                return NotFound($"Template with action '{action}' not found");
            }

            var translation = await _translationRepository.GetSingle(t => t.Action == action && t.Language == language);

            if (translation == null)
            {
                return NotFound($"Translation not found for action '{action}' and language '{language}'");
            }

            var result = new DefaultMailContentTranslationDto
            {
                Id = translation.Id,
                Action = translation.Action,
                Language = translation.Language,
                Subject = translation.Subject,
                Content = translation.Content,
                ModifiedOn = translation.ModifiedOn,
                ModifiedBy = translation.ModifiedBy,
                TemplateId = template.Id,
                ModuleId = template.ModuleId,
                Title = template.Title,
                AllowSubjectToEdit = template.AllowSubjectToEdit,
                DefaultRecepients = template.DefaultRecepients
            };

            return Ok(result);
        }

        [HttpPost]
        [Route("get_view")]
        public async Task<ActionResult<DefaultMailContentViewModel>> GetDefaultContent(
            [FromServices] IAuthServices authServices,
            MailContentGetModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Action))
            {
                return BadRequest("Invalid request data");
            }

            if (string.IsNullOrEmpty(model.Lang))
            {
                model.Lang = authServices.GetSystemLang();
            }

            var result = await _defaultMailContentServices.GetMailContentWithTranslation(
                model.Action, 
                model.Lang, 
                model.Module, 
                model.RecordId, 
                authServices.GetUserId());
            
            if (result == null)
            {
                return NotFound($"Template with action '{model.Action}' not found");
            }

            return result;
        }

        /// <summary>
        /// Get all templates with their translations
        /// Supports filtering by action (multi-select) and language (multi-select)
        /// Returns flattened records - one per language translation
        /// </summary>
        [HttpPost]
        [Route("get_all_with_translations")]
        public async Task<ActionResult<IEnumerable<DefaultMailContentTranslationDto>>> GetAllWithTranslations(
            [FromServices] IDBRepository<SystemConfiguration> systemConfigurationRepository,
            [FromBody] DefaultMailContentFilterDto filter
        )
        {
            List<string> _defaultLanguages = Constants.DEFAULT_LANGUAGES;

            // Get all templates
            var templates = await _commonManipulations.GetAll();

            // Filter by actions if provided
            if (filter?.ModuleIds != null && filter.ModuleIds.Any())
            {
                templates = templates.Where(t => filter.ModuleIds.Contains(t.ModuleId ?? 0)).ToList();
            }

            var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.LanguageOptions))
            {
                _defaultLanguages = JsonConvert.DeserializeObject<List<string>>(systemConfig.LanguageOptions);
            }

            // Get all translations
            var allTranslations = await _translationRepository.GetAll();

            // Filter translations by language if provided
            if (_defaultLanguages != null && _defaultLanguages.Any())
            {
                allTranslations = allTranslations.Where(t => _defaultLanguages.Contains(t.Language)).ToList();
            }

            // Filter translations by language if provided
            if (filter?.Languages != null && filter.Languages.Any())
            {
                allTranslations = allTranslations.Where(t => filter.Languages.Contains(t.Language)).ToList();
            }


            List<string> enabledModules = new List<string>();
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.EnabledModules))
            {
                enabledModules = JsonConvert.DeserializeObject<List<string>>(systemConfig.EnabledModules);
            }

            if (!enabledModules.Contains("offers"))
            {
                templates = templates.Where(x => x.ModuleId != (int)ModuleIdConstants.OFFER);
            }

            if (!enabledModules.Contains("orders"))
            {
                templates = templates.Where(x => x.ModuleId != (int)ModuleIdConstants.ORDER);
            }

            if (!enabledModules.Contains("invoice"))
            {
                templates = templates.Where(x => x.ModuleId != (int)ModuleIdConstants.INVOICE);
            }

            if (!enabledModules.Contains("warehouse"))
            {
                templates = templates.Where(x => x.ModuleId != (int)ModuleIdConstants.WAREHOUSE_ORDER);
            }

            if (!enabledModules.Contains("bookings"))
            {
                templates = templates.Where(x => x.ModuleId != (int)ModuleIdConstants.BOOKING);
            }

            // Flatten: return one record per language translation
            var result = templates
                .SelectMany(template => allTranslations
                    .Where(t => t.Action == template.Action)
                    .Select(t => new DefaultMailContentTranslationDto
                    {
                        Id = t.Id,
                        Action = t.Action,
                        Language = t.Language,
                        Subject = t.Subject,
                        Content = t.Content,
                        ModifiedOn = t.ModifiedOn,
                        ModifiedBy = t.ModifiedBy,
                        TemplateId = template.Id,
                        ModuleId = template.ModuleId,
                        Title = template.Title,
                        AllowSubjectToEdit = template.AllowSubjectToEdit,
                        DefaultRecepients = template.DefaultRecepients
                    }))
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Update template metadata and its translations
        /// </summary>
        [HttpPut]
        [Route("update_with_translations")]
        public async Task<ActionResult<bool>> UpdateWithTranslations(
            [FromServices] IAuthServices authServices,
            DefaultMailContentWithTranslationsDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Action))
            {
                return BadRequest("Invalid data");
            }

            // Update main template
            var existingTemplate = await _commonManipulations.GetSingle(x => x.Action.Equals(dto.Action));
            if (existingTemplate == null)
            {
                return NotFound($"Template with action '{dto.Action}' not found");
            }

            var existingTranslation = await _translationRepository.GetSingle(t => t.Action == existingTemplate.Action && t.Language == dto.Language);

            if (existingTranslation != null)
            {
                // Update existing translation
                existingTranslation.Subject = dto.Subject;
                existingTranslation.Content = dto.Content;

                existingTranslation.ModifiedOn = DateTime.Now;
                existingTranslation.ModifiedBy = authServices.GetUserId();

                await _translationRepository.Update(existingTranslation);
            }
            else
            {
                return BadRequest($"Translation not found for action '{dto.Action}' and language '{dto.Language}'. Translations can only be created by migrations.");
            }

            return Ok(true);
        }

    }
}
