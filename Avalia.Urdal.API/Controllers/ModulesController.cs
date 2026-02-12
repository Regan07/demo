using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ModulesController : ControllerBase
    {
        private readonly IDBRepository<Module> _commonManipulations;
        private readonly IFieldCustomizationService _fieldCustomizationService;
        private readonly ILoggerManager _logger;

        public ModulesController(
            IDBRepository<Module> commonManipulations,
            IFieldCustomizationService fieldCustomizationService,
            ILoggerManager logger)
        {
            _commonManipulations = commonManipulations;
            _fieldCustomizationService = fieldCustomizationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IEnumerable<Module>> Get()
        {
            var list = await _commonManipulations.GetAll();
            return list.Where(x => x.Type == 2);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Module>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Module> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Module>> Post(Module obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            
            // Sync FieldCustomization tabs if Module_Ids is present
            if (newObj != null && !string.IsNullOrWhiteSpace(newObj.Module_Ids))
            {
                try
                {
                    await _fieldCustomizationService.SyncModuleTabsAsync(newObj);
                }
                catch (System.Exception ex)
                {
                    // Log error but don't fail the whole operation
                    // The module was created successfully, just the tabs sync failed
                    // Consider using ILogger here if available
                    _logger.LogError($"Error syncing module tabs: {ex.Message}");
                }
            }
            
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Module>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                // Store the old module state before update
                var oldModule = new Module
                {
                    Id = obj.Id,
                    Name = obj.Name,
                    ModuleId = obj.ModuleId,
                    Module_Ids = obj.Module_Ids
                };

                var newObj = await _commonManipulations.Update(obj, parameters);
                
                // Update FieldCustomization tabs if Module_Ids changed
                if (newObj != null)
                {
                    try
                    {
                        await _fieldCustomizationService.UpdateModuleTabsAsync(oldModule, newObj);
                    }
                    catch (System.Exception ex)
                    {
                        // Log error but don't fail the whole operation
                        _logger.LogError($"Error updating module tabs: {ex.Message}");
                    }
                }
                
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                // Remove FieldCustomization tabs before deleting the module
                if (!string.IsNullOrWhiteSpace(obj.Module_Ids))
                {
                    try
                    {
                        await _fieldCustomizationService.RemoveModuleTabsAsync(id);
                    }
                    catch (System.Exception ex)
                    {
                        // Log error but continue with deletion
                        _logger.LogError($"Error removing module tabs: {ex.Message}");
                    }
                }
                
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                // Remove FieldCustomization tabs for all modules being deleted
                foreach (var id in ids.ids)
                {
                    try
                    {
                        var module = await _commonManipulations.GetById(id);
                        if (module != null && !string.IsNullOrWhiteSpace(module.Module_Ids))
                        {
                            await _fieldCustomizationService.RemoveModuleTabsAsync(id);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        // Log error but continue with deletion
                        _logger.LogError($"Error removing module tabs for module {id}: {ex.Message}");
                    }
                }
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<Module> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        // Get old module state before update
                        var oldModule = await _commonManipulations.GetById(list[i].Id);
                        var updatedModule = await _commonManipulations.Update(list[i]);
                        // Update tabs if Module_Ids changed
                        if (updatedModule != null && oldModule != null)
                        {
                            try
                            {
                                await _fieldCustomizationService.UpdateModuleTabsAsync(oldModule, updatedModule);
                            }
                            catch (System.Exception ex)
                            {
                                _logger.LogError($"Error updating module tabs in bulk_save: {ex.Message}");
                            }
                        }
                    }
                    else
                    {
                        var newModule = await _commonManipulations.Add(list[i]);
                        // Sync tabs for new module if Module_Ids present
                        if (newModule != null && !string.IsNullOrWhiteSpace(newModule.Module_Ids))
                        {
                            try
                            {
                                await _fieldCustomizationService.SyncModuleTabsAsync(newModule);
                            }
                            catch (System.Exception ex)
                            {
                                _logger.LogError($"Error syncing module tabs in bulk_save: {ex.Message}");
                            }
                        }
                    }
                }
            }
            return true;
        }
    }
}
