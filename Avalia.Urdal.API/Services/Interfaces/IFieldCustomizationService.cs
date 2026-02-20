using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    /// <summary>
    /// Service for managing FieldCustomization entries based on Module relationships
    /// </summary>
    public interface IFieldCustomizationService
    {
        /// <summary>
        /// Syncs FieldCustomization tab entries based on Module_Ids from a module
        /// </summary>
        /// <param name="module">The module to process</param>
        /// <returns>Task</returns>
        Task SyncModuleTabsAsync(Module module);

        /// <summary>
        /// Removes all tab entries in FieldCustomization for a specific module
        /// </summary>
        /// <param name="moduleId">The ID of the module</param>
        /// <returns>Task</returns>
        Task RemoveModuleTabsAsync(int moduleId);

        /// <summary>
        /// Updates tab entries when Module_Ids are changed
        /// </summary>
        /// <param name="oldModule">The module before update</param>
        /// <param name="newModule">The module after update</param>
        /// <returns>Task</returns>
        Task UpdateModuleTabsAsync(Module oldModule, Module newModule);
    }
}
