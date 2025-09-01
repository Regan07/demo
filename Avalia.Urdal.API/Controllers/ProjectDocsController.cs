using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [ApiController]
    [Route("api/project-docs")]
    [ServiceFilter(typeof(Avalia.Urdal.API.Filters.StaticTokenAuthFilter))]
    public class ProjectDocsController : ControllerBase
    {
        private readonly IProjectDocsStore _store;
        public ProjectDocsController(IProjectDocsStore store)
        {
            _store = store;
        }

        [HttpPost("module")]
        public async Task<ActionResult<ModuleDto>> CreateModule([FromBody] CreateModuleRequest req, CancellationToken ct)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Name required");
            var (user, domain) = GetUserAndDomain();
            var dto = await _store.CreateModuleAsync(req, user, domain, ct);
            return Ok(dto);
        }

        [HttpPost("integration")]
        public async Task<ActionResult<IntegrationDto>> CreateIntegration([FromBody] CreateIntegrationRequest req, CancellationToken ct)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.RelatedToId)) return BadRequest("Name and RelatedToId required");
            var (user, domain) = GetUserAndDomain();
            var dto = await _store.CreateIntegrationAsync(req, user, domain, ct);
            return Ok(dto);
        }

        [HttpPost("document")]
        public async Task<ActionResult<DocumentDto>> CreateDocument([FromBody] CreateDocumentRequest req, CancellationToken ct)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.OwnerType) || string.IsNullOrWhiteSpace(req.OwnerId) || string.IsNullOrWhiteSpace(req.Title))
                return BadRequest("OwnerType, OwnerId, Title required");
            var (user, domain) = GetUserAndDomain();
            var dto = await _store.CreateDocumentAsync(req, user, domain, ct);
            return Ok(dto);
        }

        [HttpPost("document/update")]
        public async Task<ActionResult<DocumentDto>> UpdateDocument([FromBody] UpdateDocumentRequest req, CancellationToken ct)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.DocumentId)) return BadRequest("DocumentId required");
            var (user, domain) = GetUserAndDomain();
            var dto = await _store.UpdateDocumentAsync(req, user, domain, ct);
            return Ok(dto);
        }

        [HttpPost("checklist")]
        public async Task<ActionResult<ChecklistDto>> CreateChecklist([FromBody] CreateChecklistRequest req, CancellationToken ct)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.OwnerType) || string.IsNullOrWhiteSpace(req.OwnerId) || string.IsNullOrWhiteSpace(req.Title))
                return BadRequest("OwnerType, OwnerId, Title required");
            var (user, domain) = GetUserAndDomain();
            var dto = await _store.CreateChecklistAsync(req, user, domain, ct);
            return Ok(dto);
        }

        [HttpPost("checklist/update")]
        public async Task<ActionResult<ChecklistDto>> UpdateChecklist([FromBody] UpdateChecklistRequest req, CancellationToken ct)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.ChecklistId)) return BadRequest("ChecklistId required");
            var (user, domain) = GetUserAndDomain();
            var dto = await _store.UpdateChecklistAsync(req, user, domain, ct);
            return Ok(dto);
        }

        [HttpPost("checklist/run")]
    public async Task<ActionResult> SubmitChecklistRun([FromBody] SubmitChecklistRunRequest req, CancellationToken ct)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.OwnerType) || string.IsNullOrWhiteSpace(req.OwnerId) || string.IsNullOrWhiteSpace(req.ChecklistId))
                return BadRequest("OwnerType, OwnerId, ChecklistId required");
            var (user, domain) = GetUserAndDomain();
            await _store.SubmitChecklistRunAsync(req, user, domain, ct);
            return Ok();
        }

        private (string user, string domain) GetUserAndDomain()
        {
            string user = string.Empty, domain = string.Empty;
            try
            {
                domain = HttpContext.User.FindFirst(Avalia.Urdal.BLL.Models.Constants.DOMAIN)?.Value ?? string.Empty;
                user = HttpContext.User.FindFirst(Avalia.Urdal.BLL.Models.Constants.USERNAME)?.Value ?? string.Empty;
            }
            catch { }
            return (user, domain);
        }

        [HttpGet("modules")] // flat list
        public async Task<ActionResult<System.Collections.Generic.IReadOnlyList<ModuleDto>>> GetModules(CancellationToken ct)
        {
            var list = await _store.GetModulesAsync(ct);
            return Ok(list);
        }

        public class ModuleTreeNode
        {
            public ModuleDto Module { get; set; }
            public System.Collections.Generic.List<ModuleTreeNode> Children { get; set; } = new();
        }

        [HttpGet("modules/tree")] // nested tree built from ParentId
        public async Task<ActionResult<System.Collections.Generic.IReadOnlyList<ModuleTreeNode>>> GetModuleTree(CancellationToken ct)
        {
            var list = await _store.GetModulesAsync(ct);
            var map = list.ToDictionary(m => m.Id, m => new ModuleTreeNode { Module = m });
            var roots = new System.Collections.Generic.List<ModuleTreeNode>();
            foreach (var m in list)
            {
                if (!string.IsNullOrEmpty(m.ParentId) && map.TryGetValue(m.ParentId, out var parent))
                    parent.Children.Add(map[m.Id]);
                else
                    roots.Add(map[m.Id]);
            }
            return Ok(roots);
        }

        [HttpGet("integrations")] // list integrations optionally filtered by relatedToId
        public async Task<ActionResult<System.Collections.Generic.IReadOnlyList<IntegrationDto>>> GetIntegrations([FromQuery] string relatedToId, CancellationToken ct)
        {
            var list = await _store.GetIntegrationsAsync(relatedToId, ct);
            return Ok(list);
        }

        [HttpGet("documents")] // list documents for an owner
        public async Task<ActionResult<System.Collections.Generic.IReadOnlyList<DocumentDto>>> GetDocuments([FromQuery] string ownerType, [FromQuery] string ownerId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(ownerType) || string.IsNullOrWhiteSpace(ownerId)) return BadRequest("ownerType and ownerId required");
            var list = await _store.GetDocumentsAsync(ownerType, ownerId, ct);
            return Ok(list);
        }

        [HttpGet("checklists")] // list checklists for an owner
        public async Task<ActionResult<System.Collections.Generic.IReadOnlyList<ChecklistDto>>> GetChecklists([FromQuery] string ownerType, [FromQuery] string ownerId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(ownerType) || string.IsNullOrWhiteSpace(ownerId)) return BadRequest("ownerType and ownerId required");
            var list = await _store.GetChecklistsAsync(ownerType, ownerId, ct);
            return Ok(list);
        }

        [HttpGet("checklist/runs")] // list runs for an owner and optional checklist
        public async Task<ActionResult<System.Collections.Generic.IReadOnlyList<ChecklistRunDto>>> GetChecklistRuns([FromQuery] string ownerType, [FromQuery] string ownerId, [FromQuery] string checklistId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(ownerType) || string.IsNullOrWhiteSpace(ownerId)) return BadRequest("ownerType and ownerId required");
            var list = await _store.GetChecklistRunsAsync(ownerType, ownerId, checklistId, ct);
            return Ok(list);
        }
    }
}
