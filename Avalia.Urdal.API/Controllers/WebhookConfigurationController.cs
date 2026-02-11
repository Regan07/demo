using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/webhookconfiguration")]
    [ApiController]
    public class WebhookConfigurationController : ControllerBase
    {
        private readonly IDBRepository<WebhookConfiguration> _webhookConfigRepository;
        private readonly IDBRepository<WebhookLog> _webhookLogRepository;
        private readonly IWebhookServices _webhookServices;
        private readonly IAuthServices _authServices;

        public WebhookConfigurationController(
            IDBRepository<WebhookConfiguration> webhookConfigRepository,
            IDBRepository<WebhookLog> webhookLogRepository,
            IWebhookServices webhookServices,
            IAuthServices authServices)
        {
            _webhookConfigRepository = webhookConfigRepository;
            _webhookLogRepository = webhookLogRepository;
            _webhookServices = webhookServices;
            _authServices = authServices;
        }

        /// <summary>
        /// Get all webhook configurations
        /// </summary>
        [HttpGet]
        public async Task<IEnumerable<WebhookConfiguration>> Get()
        {
            return await _webhookConfigRepository.GetAll();
        }

        /// <summary>
        /// Get webhook configuration by id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<WebhookConfiguration>> Get(int id)
        {
            var obj = await _webhookConfigRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            return NotFound();
        }

        /// <summary>
        /// Query webhook configurations with pagination and filtering
        /// </summary>
        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<WebhookConfiguration> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        /// <summary>
        /// Create new webhook configuration
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<WebhookConfiguration>> Post([FromBody] WebhookConfigurationDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid webhook configuration data");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Name is required");
            }

            if (string.IsNullOrWhiteSpace(dto.ApiUrl))
            {
                return BadRequest("API URL is required");
            }

            if (!Uri.IsWellFormedUriString(dto.ApiUrl, UriKind.Absolute))
            {
                return BadRequest("Invalid API URL format");
            }

            if (string.IsNullOrWhiteSpace(dto.Module))
            {
                return BadRequest("Module is required");
            }

            if (string.IsNullOrWhiteSpace(dto.Events))
            {
                return BadRequest("At least one event must be selected");
            }

            var webhookConfig = new WebhookConfiguration
            {
                Name = dto.Name,
                ApiUrl = dto.ApiUrl,
                AuthHeaderKey = dto.AuthHeaderKey,
                AuthHeaderValue = dto.AuthHeaderValue,
                Module = dto.Module,
                Events = dto.Events,
                IsActive = dto.IsActive ?? true,
                RetryCount = dto.RetryCount ?? 3,
                TimeoutSeconds = dto.TimeoutSeconds ?? 30,
                CreatedBy = _authServices.GetUserId(),
                CreatedDate = DateTime.Now
            };

            var result = await _webhookConfigRepository.Add(webhookConfig);
            return Ok(result);
        }

        /// <summary>
        /// Update existing webhook configuration
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<WebhookConfiguration>> Put(int id, [FromBody] WebhookConfigurationDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid webhook configuration data");
            }

            var existing = await _webhookConfigRepository.GetById(id);
            if (existing == null)
            {
                return NotFound();
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Name is required");
            }

            if (string.IsNullOrWhiteSpace(dto.ApiUrl))
            {
                return BadRequest("API URL is required");
            }

            if (!Uri.IsWellFormedUriString(dto.ApiUrl, UriKind.Absolute))
            {
                return BadRequest("Invalid API URL format");
            }

            if (string.IsNullOrWhiteSpace(dto.Module))
            {
                return BadRequest("Module is required");
            }

            if (string.IsNullOrWhiteSpace(dto.Events))
            {
                return BadRequest("At least one event must be selected");
            }

            existing.Name = dto.Name;
            existing.ApiUrl = dto.ApiUrl;
            existing.AuthHeaderKey = dto.AuthHeaderKey;
            existing.AuthHeaderValue = dto.AuthHeaderValue;
            existing.Module = dto.Module;
            existing.Events = dto.Events;
            existing.IsActive = dto.IsActive ?? existing.IsActive;
            existing.RetryCount = dto.RetryCount ?? existing.RetryCount;
            existing.TimeoutSeconds = dto.TimeoutSeconds ?? existing.TimeoutSeconds;
            existing.ModifiedBy = _authServices.GetUserId();
            existing.ModifiedDate = DateTime.Now;

            var result = await _webhookConfigRepository.Update(existing);
            return Ok(result);
        }

        /// <summary>
        /// Delete webhook configuration
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existing = await _webhookConfigRepository.GetById(id);
            if (existing == null)
            {
                return NotFound();
            }

            await _webhookConfigRepository.Delete(existing);
            return Ok(new { message = "Webhook configuration deleted successfully" });
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _webhookConfigRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Test webhook configuration
        /// </summary>
        [HttpPost("test")]
        public async Task<ActionResult> TestWebhook([FromBody] WebhookConfigurationDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid webhook configuration data");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(dto.ApiUrl))
            {
                return BadRequest("API URL is required");
            }

            if (!Uri.IsWellFormedUriString(dto.ApiUrl, UriKind.Absolute))
            {
                return BadRequest("Invalid API URL format");
            }

            // Create a temporary webhook configuration object for testing
            var webhookConfig = new WebhookConfiguration
            {
                Name = dto.Name ?? "Test Webhook",
                ApiUrl = dto.ApiUrl,
                AuthHeaderKey = dto.AuthHeaderKey,
                AuthHeaderValue = dto.AuthHeaderValue,
                Module = dto.Module ?? "Test",
                Events = dto.Events ?? "Test",
                TimeoutSeconds = dto.TimeoutSeconds ?? 30
            };

            try
            {
                var result = await _webhookServices.TestWebhookAsync(webhookConfig);
                return Ok(new { success = true, message = "Webhook test successful", result });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = "Webhook test failed", error = ex.Message });
            }
        }

        /// <summary>
        /// Get webhook logs for a specific configuration (without payload/response for performance)
        /// </summary>
        [HttpGet("{id}/logs")]
        public async Task<IEnumerable<object>> GetLogs(int id, [FromQuery] int? pageSize = 50, [FromQuery] int? page = 1)
        {
            var logs = await _webhookLogRepository.GetMultiple(x => x.WebhookConfigurationId == id);
            return logs.OrderByDescending(x => x.TriggeredAt)
                      .Skip(((page ?? 1) - 1) * (pageSize ?? 50))
                      .Take(pageSize ?? 50)
                      .Select(x => new
                      {
                          x.Id,
                          x.WebhookConfigurationId,
                          x.Module,
                          x.Event,
                          x.EntityId,
                          x.ResponseStatus,
                          x.ErrorMessage,
                          x.TriggeredAt,
                          x.CompletedAt,
                          x.IsSuccess,
                          x.AttemptNumber
                      });
        }

        /// <summary>
        /// Get single webhook log details with payload and response
        /// </summary>
        [HttpGet("{id}/logs/{logId}")]
        public async Task<ActionResult<WebhookLog>> GetLogDetails(int id, int logId)
        {
            var log = await _webhookLogRepository.GetSingle(x => x.Id == logId && x.WebhookConfigurationId == id);
            if (log == null)
            {
                return NotFound();
            }
            return Ok(log);
        }

        /// <summary>
        /// Get all webhook logs with filters
        /// </summary>
        [HttpGet("logs")]
        public async Task<IEnumerable<WebhookLog>> GetAllLogs(
            [FromQuery] int? webhookConfigId = null,
            [FromQuery] string module = null,
            [FromQuery] bool? isSuccess = null,
            [FromQuery] int? pageSize = 50,
            [FromQuery] int? page = 1)
        {
            var logs = await _webhookLogRepository.GetAll();

            if (webhookConfigId.HasValue)
            {
                logs = logs.Where(x => x.WebhookConfigurationId == webhookConfigId.Value);
            }

            if (!string.IsNullOrWhiteSpace(module))
            {
                logs = logs.Where(x => x.Module == module);
            }

            if (isSuccess.HasValue)
            {
                logs = logs.Where(x => x.IsSuccess == isSuccess.Value);
            }

            return logs.OrderByDescending(x => x.TriggeredAt)
                      .Skip(((page ?? 1) - 1) * (pageSize ?? 50))
                      .Take(pageSize ?? 50);
        }

        /// <summary>
        /// Get available modules for webhook configuration
        /// </summary>
        [HttpGet("modules")]
        public ActionResult<IEnumerable<object>> GetModules()
        {
            var modules = new List<object>
            {
                new { value = "Customer", label = "Customer" },
                new { value = "Contact", label = "Contact" },
                new { value = "Order", label = "Order" },
                new { value = "Offer", label = "Offer" },
                new { value = "Equipment", label = "Equipment" },
                new { value = "ServiceContract", label = "Service Contract" }
            };

            return Ok(modules);
        }

        /// <summary>
        /// Get available events for webhook configuration
        /// </summary>
        [HttpGet("events")]
        public ActionResult<IEnumerable<object>> GetEvents()
        {
            var events = new List<object>
            {
                new { value = "Create", label = "Create" },
                new { value = "Update", label = "Update" },
                new { value = "Delete", label = "Delete" }
            };

            return Ok(events);
        }
    }
}
