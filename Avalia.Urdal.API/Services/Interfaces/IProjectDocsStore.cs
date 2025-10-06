using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Avalia.Urdal.API.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProjectDocsStore
    {
        Task<ModuleDto> CreateModuleAsync(CreateModuleRequest req, string user, string domain, CancellationToken ct);
        Task<IntegrationDto> CreateIntegrationAsync(CreateIntegrationRequest req, string user, string domain, CancellationToken ct);
        Task<DocumentDto> CreateDocumentAsync(CreateDocumentRequest req, string user, string domain, CancellationToken ct);
    Task<DocumentDto> UpdateDocumentAsync(UpdateDocumentRequest req, string user, string domain, CancellationToken ct);
        Task<ChecklistDto> CreateChecklistAsync(CreateChecklistRequest req, string user, string domain, CancellationToken ct);
        Task<ChecklistDto> UpdateChecklistAsync(UpdateChecklistRequest req, string user, string domain, CancellationToken ct);
        Task SubmitChecklistRunAsync(SubmitChecklistRunRequest req, string user, string domain, CancellationToken ct);
    Task<IReadOnlyList<ModuleDto>> GetModulesAsync(CancellationToken ct);
    Task<IReadOnlyList<IntegrationDto>> GetIntegrationsAsync(string relatedToId, CancellationToken ct);
    Task<IReadOnlyList<DocumentDto>> GetDocumentsAsync(string ownerType, string ownerId, CancellationToken ct);
    Task<IReadOnlyList<ChecklistDto>> GetChecklistsAsync(string ownerType, string ownerId, CancellationToken ct);
    Task<IReadOnlyList<ChecklistRunDto>> GetChecklistRunsAsync(string ownerType, string ownerId, string checklistId, CancellationToken ct);
    }
}
