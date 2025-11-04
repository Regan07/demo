using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class ProjectDocsStore : IProjectDocsStore
    {
        private readonly string _root;
        private static readonly JsonSerializerOptions _jsonOpts = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            PropertyNameCaseInsensitive = true
        };

        public ProjectDocsStore()
        {
            var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            _root = Path.Combine(programData, "Urdal", "docs");
            Directory.CreateDirectory(_root);
        }

        public async Task<ModuleDto> CreateModuleAsync(CreateModuleRequest req, string user, string domain, CancellationToken ct)
        {
            var id = "mod_" + Guid.NewGuid().ToString("N");
            var dto = new ModuleDto
            {
                Id = id,
                Name = req.Name?.Trim(),
                ParentId = string.IsNullOrWhiteSpace(req.ParentId) ? null : req.ParentId,
                Description = req.Description ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user,
                Domain = domain
            };
            await AppendAsync(new ProjectDocEvent
            {
                type = "module",
                id = id,
                ts = dto.CreatedAt,
                user = user,
                domain = domain,
                name = dto.Name,
                parentId = dto.ParentId,
                description = dto.Description
            }, ct);
            return dto;
        }

        public async Task<IntegrationDto> CreateIntegrationAsync(CreateIntegrationRequest req, string user, string domain, CancellationToken ct)
        {
            var id = "int_" + Guid.NewGuid().ToString("N");
            var dto = new IntegrationDto
            {
                Id = id,
                Name = req.Name?.Trim(),
                RelatedToId = req.RelatedToId,
                Description = req.Description ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user,
                Domain = domain
            };
            await AppendAsync(new ProjectDocEvent
            {
                type = "integration",
                id = id,
                ts = dto.CreatedAt,
                user = user,
                domain = domain,
                name = dto.Name,
                relatedToId = dto.RelatedToId,
                description = dto.Description
            }, ct);
            return dto;
        }

        public async Task<DocumentDto> CreateDocumentAsync(CreateDocumentRequest req, string user, string domain, CancellationToken ct)
        {
            var id = "doc_" + Guid.NewGuid().ToString("N");
            var dto = new DocumentDto
            {
                Id = id,
                OwnerType = req.OwnerType,
                OwnerId = req.OwnerId,
                Title = req.Title?.Trim(),
                Content = req.Content ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user,
                Domain = domain
            };
            await AppendAsync(new ProjectDocEvent
            {
                type = "document",
                id = id,
                ts = dto.CreatedAt,
                user = user,
                domain = domain,
                ownerType = dto.OwnerType,
                ownerId = dto.OwnerId,
                title = dto.Title,
                content = dto.Content
            }, ct);
            return dto;
        }

        public async Task<DocumentDto> UpdateDocumentAsync(UpdateDocumentRequest req, string user, string domain, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            await AppendAsync(new ProjectDocEvent
            {
                type = "document_update",
                id = req.DocumentId,
                ts = now,
                user = user,
                domain = domain,
                documentId = req.DocumentId,
                newTitle = string.IsNullOrWhiteSpace(req.Title) ? null : req.Title.Trim(),
                newContent = req.Content ?? string.Empty
            }, ct);
            // Return a lightweight dto; the reader reconstructs latest
            return new DocumentDto { Id = req.DocumentId, Title = req.Title, Content = req.Content, CreatedAt = now, CreatedBy = user, Domain = domain };
        }

        public async Task<ChecklistDto> CreateChecklistAsync(CreateChecklistRequest req, string user, string domain, CancellationToken ct)
        {
            var id = "chk_" + Guid.NewGuid().ToString("N");
            var dto = new ChecklistDto
            {
                Id = id,
                OwnerType = req.OwnerType,
                OwnerId = req.OwnerId,
                Title = req.Title?.Trim(),
                Checkpoints = req.Checkpoints ?? new System.Collections.Generic.List<ChecklistCheckpointDto>(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user,
                Domain = domain
            };
            // Ensure each checkpoint has a stable Id
            if (dto.Checkpoints != null)
            {
                foreach (var cp in dto.Checkpoints)
                {
                    if (string.IsNullOrWhiteSpace(cp.Id)) cp.Id = "cpi_" + Guid.NewGuid().ToString("N");
                }
            }
            await AppendAsync(new ProjectDocEvent
            {
                type = "checklist",
                id = id,
                ts = dto.CreatedAt,
                user = user,
                domain = domain,
                ownerType = dto.OwnerType,
                ownerId = dto.OwnerId,
                title = dto.Title,
                checkpoints = dto.Checkpoints
            }, ct);
            return dto;
        }

        public async Task<ChecklistDto> UpdateChecklistAsync(UpdateChecklistRequest req, string user, string domain, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.ChecklistId)) throw new ArgumentException("ChecklistId required");
            var dto = new ChecklistDto
            {
                Id = req.ChecklistId,
                Title = req.Title?.Trim(),
                Checkpoints = req.Checkpoints ?? new System.Collections.Generic.List<ChecklistCheckpointDto>(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = user,
                Domain = domain
            };
            // Ensure stable Ids on checkpoints
            if (dto.Checkpoints != null)
            {
                foreach (var cp in dto.Checkpoints)
                {
                    if (string.IsNullOrWhiteSpace(cp.Id)) cp.Id = "cpi_" + Guid.NewGuid().ToString("N");
                }
            }
            await AppendAsync(new ProjectDocEvent
            {
                type = "checklist_update",
                id = dto.Id,
                ts = dto.CreatedAt,
                user = user,
                domain = domain,
                title = dto.Title,
                checkpoints = dto.Checkpoints
            }, ct);
            return dto;
        }

        public async Task SubmitChecklistRunAsync(SubmitChecklistRunRequest req, string user, string domain, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.OwnerType) || string.IsNullOrWhiteSpace(req.OwnerId) || string.IsNullOrWhiteSpace(req.ChecklistId))
                throw new ArgumentException("OwnerType, OwnerId, ChecklistId required");
            var now = DateTime.UtcNow;
            // Normalize run items: ensure each has either ItemId or Index (fallback to array position)
            var normalizedItems = new System.Collections.Generic.List<ChecklistRunItemDto>();
            if (req.Items != null)
            {
                for (int i = 0; i < req.Items.Count; i++)
                {
                    var it = req.Items[i] ?? new ChecklistRunItemDto();
                    // If neither id nor index provided, fallback to the provided sequence index
                    if (string.IsNullOrWhiteSpace(it.ItemId) && !it.Index.HasValue)
                        it.Index = i;
                    normalizedItems.Add(new ChecklistRunItemDto
                    {
                        ItemId = string.IsNullOrWhiteSpace(it.ItemId) ? null : it.ItemId,
                        Index = it.Index,
                        Done = it.Done
                    });
                }
            }
            await AppendAsync(new ProjectDocEvent
            {
                type = "checklist_run",
                id = Guid.NewGuid().ToString("N"),
                ts = now,
                user = user,
                domain = domain,
                ownerType = req.OwnerType,
                ownerId = req.OwnerId,
                checklistId = req.ChecklistId,
                runCheckpoints = normalizedItems ?? new System.Collections.Generic.List<ChecklistRunItemDto>(),
                developerName = string.IsNullOrWhiteSpace(req.DeveloperName) ? null : req.DeveloperName,
                prReference = string.IsNullOrWhiteSpace(req.PrReference) ? null : req.PrReference,
                notes = string.IsNullOrWhiteSpace(req.Notes) ? null : req.Notes,
                createdAt = now,
                modifiedAt = now
            }, ct);
        }

        // New storage model: one file per category (forever), not daily-rotated files.
        // Categories:
        //  - Structure (modules, integrations): project-structure.ndjson
        //  - Documents (document, document_update): project-documents.ndjson
        //  - Checklists (checklist, checklist_update): project-checklists.ndjson
        //  - Runs (checklist_run): project-runs.ndjson
        private string GetCategoryFile(string eventType)
        {
            if (string.Equals(eventType, "module", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(eventType, "integration", StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(_root, "project-structure.ndjson");
            }
            if (string.Equals(eventType, "document", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(eventType, "document_update", StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(_root, "project-documents.ndjson");
            }
            if (string.Equals(eventType, "checklist", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(eventType, "checklist_update", StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(_root, "project-checklists.ndjson");
            }
            if (string.Equals(eventType, "checklist_run", StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(_root, "project-runs.ndjson");
            }
            return Path.Combine(_root, "project-misc.ndjson");
        }

        private async Task AppendAsync(ProjectDocEvent e, CancellationToken ct)
        {
            var file = GetCategoryFile(e.type ?? string.Empty);
            Directory.CreateDirectory(Path.GetDirectoryName(file) ?? _root);
            var line = JsonSerializer.Serialize(e, _jsonOpts) + "\n";
            var bytes = Encoding.UTF8.GetBytes(line);
            using var fs = new FileStream(file, FileMode.Append, FileAccess.Write, FileShare.Read, 8192, useAsync: true);
            await fs.WriteAsync(bytes, 0, bytes.Length, ct);
        }

        public async Task<System.Collections.Generic.IReadOnlyList<ModuleDto>> GetModulesAsync(CancellationToken ct)
        {
            var list = new System.Collections.Generic.List<ModuleDto>();
            await foreach (var ev in ReadEvents(new[] { "module" , "integration" }, ct))
            {
                if (ev.type == "module")
                {
                    list.Add(new ModuleDto
                    {
                        Id = ev.id,
                        Name = ev.name,
                        ParentId = ev.parentId,
                        Description = ev.description,
                        CreatedAt = ev.ts,
                        CreatedBy = ev.user,
                        Domain = ev.domain
                    });
                }
            }
            return list;
        }

        public async Task<System.Collections.Generic.IReadOnlyList<IntegrationDto>> GetIntegrationsAsync(string relatedToId, CancellationToken ct)
        {
            var list = new System.Collections.Generic.List<IntegrationDto>();
            await foreach (var ev in ReadEvents(new[] { "integration" }, ct))
            {
                if (ev.type == "integration" && (string.IsNullOrEmpty(relatedToId) || ev.relatedToId == relatedToId))
                {
                    list.Add(new IntegrationDto
                    {
                        Id = ev.id,
                        Name = ev.name,
                        RelatedToId = ev.relatedToId,
                        Description = ev.description,
                        CreatedAt = ev.ts,
                        CreatedBy = ev.user,
                        Domain = ev.domain
                    });
                }
            }
            return list;
        }

        public async Task<System.Collections.Generic.IReadOnlyList<DocumentDto>> GetDocumentsAsync(string ownerType, string ownerId, CancellationToken ct)
        {
            var list = new System.Collections.Generic.List<DocumentDto>();
            var map = new System.Collections.Generic.Dictionary<string, DocumentDto>();
            await foreach (var ev in ReadEvents(new[] { "document", "document_update" }, ct))
            {
                if (ev.type == "document" &&
                    (string.IsNullOrEmpty(ownerType) || string.Equals(ev.ownerType, ownerType, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(ownerId) || string.Equals(ev.ownerId, ownerId, StringComparison.Ordinal)))
                {
                    map[ev.id] = new DocumentDto
                    {
                        Id = ev.id,
                        OwnerType = ev.ownerType,
                        OwnerId = ev.ownerId,
                        Title = ev.title,
                        Content = ev.content,
                        CreatedAt = ev.ts,
                        CreatedBy = ev.user,
                        Domain = ev.domain
                    };
                }
                else if (ev.type == "document_update" && !string.IsNullOrEmpty(ev.id) && map.TryGetValue(ev.id, out var doc))
                {
                    if (!string.IsNullOrWhiteSpace(ev.newTitle)) doc.Title = ev.newTitle;
                    if (ev.newContent != null) doc.Content = ev.newContent;
                }
            }
            list.AddRange(map.Values);
            return list;
        }

        public async Task<System.Collections.Generic.IReadOnlyList<ChecklistDto>> GetChecklistsAsync(string ownerType, string ownerId, CancellationToken ct)
        {
            var list = new System.Collections.Generic.List<ChecklistDto>();
            var map = new System.Collections.Generic.Dictionary<string, ChecklistDto>();
            await foreach (var ev in ReadEvents(new[] { "checklist", "checklist_update" }, ct))
            {
                if (ev.type == "checklist" &&
                    (string.IsNullOrEmpty(ownerType) || string.Equals(ev.ownerType, ownerType, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(ownerId) || string.Equals(ev.ownerId, ownerId, StringComparison.Ordinal)))
                {
                    var dto = new ChecklistDto
                    {
                        Id = ev.id,
                        OwnerType = ev.ownerType,
                        OwnerId = ev.ownerId,
                        Title = ev.title,
                        Checkpoints = ev.checkpoints ?? new System.Collections.Generic.List<ChecklistCheckpointDto>(),
                        CreatedAt = ev.ts,
                        CreatedBy = ev.user,
                        Domain = ev.domain
                    };
                    map[dto.Id] = dto;
                }
                else if (ev.type == "checklist_update" && !string.IsNullOrEmpty(ev.id) && map.TryGetValue(ev.id, out var existing))
                {
                    if (!string.IsNullOrWhiteSpace(ev.title)) existing.Title = ev.title;
                    if (ev.checkpoints != null) existing.Checkpoints = ev.checkpoints;
                }
            }
            list.AddRange(map.Values);
            return list;
        }

        public async Task<System.Collections.Generic.IReadOnlyList<ChecklistRunDto>> GetChecklistRunsAsync(string ownerType, string ownerId, string checklistId, CancellationToken ct)
        {
            var list = new System.Collections.Generic.List<ChecklistRunDto>();
            await foreach (var ev in ReadEvents(new[] { "checklist_run" }, ct))
            {
                if (ev.type == "checklist_run")
                {
                    if (!string.IsNullOrEmpty(ownerType) && !string.Equals(ev.ownerType, ownerType, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!string.IsNullOrEmpty(ownerId) && !string.Equals(ev.ownerId, ownerId, StringComparison.Ordinal)) continue;
                    if (!string.IsNullOrEmpty(checklistId) && !string.Equals(ev.checklistId, checklistId, StringComparison.Ordinal)) continue;
                    list.Add(new ChecklistRunDto
                    {
                        Id = ev.id,
                        OwnerType = ev.ownerType,
                        OwnerId = ev.ownerId,
                        ChecklistId = ev.checklistId,
                        Items = ev.runCheckpoints ?? new System.Collections.Generic.List<ChecklistRunItemDto>(),
                        DeveloperName = ev.developerName,
                        PrReference = ev.prReference,
                        Notes = ev.notes,
                        CreatedAt = ev.createdAt ?? ev.ts,
                        ModifiedAt = ev.modifiedAt,
                        CreatedBy = ev.user,
                        Domain = ev.domain
                    });
                }
            }
            // newest first
            list.Sort((a, b) => DateTime.Compare(b.CreatedAt, a.CreatedAt));
            return list;
        }

        // Backward-compatible reader with new category-based files.
        // If the corresponding category file exists, read from it; else, fall back to scanning old daily files.
        private async IAsyncEnumerable<ProjectDocEvent> ReadEvents(string[] types, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
        {
            // choose file by the first type (all provided belong to the same category by our mapping)
            string probeType = types != null && types.Length > 0 ? types[0] : string.Empty;
            var categoryFile = GetCategoryFile(probeType);
            if (File.Exists(categoryFile))
            {
                await foreach (var ev in ReadEventsFromFile(categoryFile, ct))
                {
                    // filter by types
                    foreach (var t in types)
                    {
                        if (string.Equals(ev.type, t, StringComparison.OrdinalIgnoreCase))
                        {
                            yield return ev;
                            break;
                        }
                    }
                }
                yield break;
            }
            // fallback to old storage
            await foreach (var ev in ReadAllEvents(ct))
            {
                foreach (var t in types)
                {
                    if (string.Equals(ev.type, t, StringComparison.OrdinalIgnoreCase))
                    {
                        yield return ev;
                        break;
                    }
                }
            }
        }

        private async IAsyncEnumerable<ProjectDocEvent> ReadEventsFromFile(string file, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
        {
            if (!File.Exists(file)) yield break;
            using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 8192, useAsync: true);
            using var sr = new StreamReader(fs, Encoding.UTF8);
            while (!sr.EndOfStream)
            {
                ct.ThrowIfCancellationRequested();
                var line = await sr.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;
                ProjectDocEvent e;
                try { e = JsonSerializer.Deserialize<ProjectDocEvent>(line, _jsonOpts); }
                catch { continue; }
                if (e != null) yield return e;
            }
        }

        private async IAsyncEnumerable<ProjectDocEvent> ReadAllEvents([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
        {
            if (!Directory.Exists(_root)) yield break;
            foreach (var yearDir in Directory.EnumerateDirectories(_root))
            {
                foreach (var file in Directory.EnumerateFiles(yearDir, "project-docs-*.ndjson"))
                {
                    using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 8192, useAsync: true);
                    using var sr = new StreamReader(fs, Encoding.UTF8);
                    while (!sr.EndOfStream)
                    {
                        ct.ThrowIfCancellationRequested();
                        var line = await sr.ReadLineAsync();
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        ProjectDocEvent e;
                        try { e = JsonSerializer.Deserialize<ProjectDocEvent>(line, _jsonOpts); }
                        catch { continue; }
                        if (e != null) yield return e;
                    }
                }
            }
        }
    }
}
