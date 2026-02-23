using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    /// <summary>
    /// Service for managing FieldCustomization entries based on Module relationships
    /// Handles automatic creation/deletion of tab entries when Module_Ids are modified
    /// </summary>
    public class FieldCustomizationService : IFieldCustomizationService
    {
        private readonly IDBRepository<FieldCustomization> _fieldCustomizationRepository;
        private readonly IDBRepository<Module> _moduleRepository;
        private readonly ILoggerManager _logger;

        public FieldCustomizationService(
            IDBRepository<FieldCustomization> fieldCustomizationRepository,
            IDBRepository<Module> moduleRepository,
            ILoggerManager logger)
        {
            _fieldCustomizationRepository = fieldCustomizationRepository;
            _moduleRepository = moduleRepository;
            _logger = logger;
        }

        /// <summary>
        /// Syncs FieldCustomization tab entries based on Module_Ids from a module
        /// </summary>
        public async Task SyncModuleTabsAsync(Module module)
        {
            if (module == null) return;

            try
            {
                await createTabsForModules(module);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error syncing module tabs for module {module?.Id}: {ex.Message}");
            }
        }

        /// <summary>
        /// Removes all tab entries in FieldCustomization for a specific module
        /// </summary>
        public async Task RemoveModuleTabsAsync(int moduleId)
        {
            try
            {
                var module = await _moduleRepository.GetById(moduleId);
                if (module == null) return;

                var moduleIds = parseModuleIds(module.Module_Ids);
                if (!moduleIds.Any()) return;

                await deleteTabsForModules(module, moduleIds);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing module tabs for module {moduleId}: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates tab entries when Module_Ids are changed
        /// Removes tabs from modules no longer referenced and creates tabs in newly referenced modules
        /// </summary>
        public async Task UpdateModuleTabsAsync(Module oldModule, Module newModule)
        {
            if (oldModule == null || newModule == null) return;

            try
            {
                var oldModuleIds = parseModuleIds(oldModule.Module_Ids);
                var newModuleIds = parseModuleIds(newModule.Module_Ids);

                if (oldModuleIds.SequenceEqual(newModuleIds)) return;

                var removedModuleIds = oldModuleIds.Except(newModuleIds).ToList();
                var addedModuleIds = newModuleIds.Except(oldModuleIds).ToList();

                // Remove tabs from modules that are no longer referenced
                if (removedModuleIds.Any())
                {
                    await deleteTabsForModules(newModule, removedModuleIds);
                }

                // Create tabs in newly referenced modules
                if (addedModuleIds.Any())
                {
                    // Create a temporary module with only the added IDs to avoid recreating existing tabs
                    var moduleForAddition = new Module
                    {
                        Id = newModule.Id,
                        Name = newModule.Name,
                        Module_Ids = JsonConvert.SerializeObject(addedModuleIds)
                    };
                    await createTabsForModules(moduleForAddition);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating module tabs for module {newModule?.Id}: {ex.Message}");
            }
        }

        #region Helper Methods

        /// <summary>
        /// Creates tab entries for a list of modules
        /// For each module ID in module.Module_Ids, creates a tab entry in FieldCustomization for that target module
        /// </summary>
        private async Task createTabsForModules(Module module)
        {
            if (module == null)
            {
                return;
            }

            var moduleIds = parseModuleIds(module.Module_Ids);
            if (!moduleIds.Any())
            {
                return;
            }

            foreach (var moduleId in moduleIds)
            {
                try
                {
                    // Convert the integer module ID to module name using enum
                    var refModuleIdentifier = getModuleIdentifierFromId(moduleId);
                    if (string.IsNullOrWhiteSpace(refModuleIdentifier))
                    {
                        continue;
                    }

                    // Get the label from the referenced module if available
                    var label = !string.IsNullOrWhiteSpace(module.Name) ? module.Name : refModuleIdentifier;
                    var tabFieldName = $"custom_tile_{module.Id}";

                    // Check if tab already exists to avoid duplicates
                    var existingTab = await _fieldCustomizationRepository.GetMultiple(fc =>
                        fc.Module == refModuleIdentifier &&
                        fc.FieldName == tabFieldName &&
                        fc.Type == "tab");

                    var maxOrderIndex = await _fieldCustomizationRepository.GetMultiple(x => x.Module == refModuleIdentifier && x.Type == "tab");
                    var orderIndex = maxOrderIndex.Any() ? maxOrderIndex.Max(x => x.OrderIndex) + 1 : 1;

                    if (existingTab.Any())
                    {
                        continue;
                    }

                    var newTab = new FieldCustomization
                    {
                        Module = refModuleIdentifier,
                        FieldName = tabFieldName,
                        Label = label,
                        OrderIndex = orderIndex,
                        IsVisible = true,
                        IsVisibleInPwa = false,
                        IsRequired = false,
                        Type = "tab"
                    };

                    await _fieldCustomizationRepository.Add(newTab);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error creating tab for module ID {moduleId} from module {module.Id}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Deletes tab entries for a list of modules
        /// For each module ID provided, deletes the corresponding tab entry from FieldCustomization
        /// </summary>
        private async Task deleteTabsForModules(Module moduleRef, List<int> moduleIds)
        {
            if (moduleRef == null)
            {
                return;
            }

            if (moduleIds == null || !moduleIds.Any())
            {
                return;
            }

            foreach (var moduleId in moduleIds)
            {
                try
                {
                    // Convert the integer module ID to module name using enum
                    var refModuleIdentifier = getModuleIdentifierFromId(moduleId);
                    if (string.IsNullOrWhiteSpace(refModuleIdentifier))
                    {
                        continue;
                    }

                    // Get the label from the referenced module if available
                    var label = !string.IsNullOrWhiteSpace(moduleRef.Name) ? moduleRef.Name : refModuleIdentifier;
                    var tabFieldName = $"custom_tile_{moduleRef.Id}";

                    var tabsToDelete = await _fieldCustomizationRepository.GetMultiple(fc =>
                        fc.Module == refModuleIdentifier &&
                        fc.Type == "tab" &&
                        fc.FieldName == tabFieldName);

                    if (!tabsToDelete.Any())
                    {
                        continue;
                    }

                    foreach (var tab in tabsToDelete)
                    {
                        try
                        {
                            await _fieldCustomizationRepository.Delete(tab);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error deleting tab {tab.Id} with field name {tabFieldName}: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error processing deletion for module ID {moduleId} from module {moduleRef.Id}: {ex.Message}");
                }
            }

        }

        /// <summary>
        /// Parses Module_Ids JSON string to list of integers
        /// </summary>
        private List<int> parseModuleIds(string moduleIdsJson)
        {
            if (string.IsNullOrWhiteSpace(moduleIdsJson)) return new List<int>();

            try
            {
                // Try to deserialize as JSON array
                var ids = JsonConvert.DeserializeObject<List<int>>(moduleIdsJson);
                return ids ?? new List<int>();
            }
            catch
            {
                // If JSON parsing fails, try comma-separated values
                try
                {
                    return moduleIdsJson.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(id => int.Parse(id.Trim())).ToList();
                }
                catch
                {
                    return new List<int>();
                }
            }
        }

        /// <summary>
        /// Converts a module ID integer to its module name identifier
        /// Uses ModuleIdConstants enum to get the proper module name
        /// (e.g., 1 -> 'order', 2 -> 'customer', 3 -> 'equipment')
        /// </summary>
        private string getModuleIdentifierFromId(int moduleId)
        {
            if (Enum.IsDefined(typeof(ModuleIdConstants), moduleId))
            {
                return ((ModuleIdConstants)moduleId).ToString().ToLower();
            }

            return null;
        }

        #endregion
    }
}
