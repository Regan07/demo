using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Avalia.Urdal.API.Models
{
    public class CreateModuleRequest
    {
        public string Name { get; set; }
        public string ParentId { get; set; } // optional: null or existing module id
        public string Description { get; set; }
    }

    public class CreateIntegrationRequest
    {
        public string Name { get; set; }
        public string RelatedToId { get; set; } // required: module/submodule id
        public string Description { get; set; }
    }

    public class CreateDocumentRequest
    {
        public string OwnerType { get; set; } // module | integration
        public string OwnerId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; } // markdown/plain
    }

    public class UpdateDocumentRequest
    {
        public string DocumentId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
    }

    public class ModuleDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ParentId { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string Domain { get; set; }
    }

    public class IntegrationDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RelatedToId { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string Domain { get; set; }
    }

    public class DocumentDto
    {
        public string Id { get; set; }
        public string OwnerType { get; set; }
        public string OwnerId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string Domain { get; set; }
    }

    public class ChecklistCheckpointDto
    {
        public string Id { get; set; } // stable id for referencing in runs
        public string Content { get; set; }
        public string Importance { get; set; }
    }

    public class CreateChecklistRequest
    {
        public string OwnerType { get; set; } // module | integration
        public string OwnerId { get; set; }
        public string Title { get; set; }
        public List<ChecklistCheckpointDto> Checkpoints { get; set; }
    }

    public class ChecklistDto
    {
        public string Id { get; set; }
        public string OwnerType { get; set; }
        public string OwnerId { get; set; }
        public string Title { get; set; }
        public List<ChecklistCheckpointDto> Checkpoints { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string Domain { get; set; }
    }

    public class UpdateChecklistRequest
    {
        public string ChecklistId { get; set; }
        public string Title { get; set; }
        public List<ChecklistCheckpointDto> Checkpoints { get; set; }
    }

    public class ChecklistRunItemDto
    {
    [JsonProperty("itemid")]
    [JsonPropertyName("itemId")]
    public string ItemId { get; set; } // preferred stable reference to a checkpoint
    [JsonProperty("index")]
    [JsonPropertyName("index")]
    public int? Index { get; set; } // fallback when ItemId is not available
    [JsonProperty("done")]
    [JsonPropertyName("done")]
    public bool Done { get; set; }
    }

    public class SubmitChecklistRunRequest
    {
        public string OwnerType { get; set; }
        public string OwnerId { get; set; }
        public string ChecklistId { get; set; }
        public List<ChecklistRunItemDto> Items { get; set; }
    [JsonProperty("developername")]
    [JsonPropertyName("developerName")]
    public string DeveloperName { get; set; }
    [JsonProperty("prreference")]
    [JsonPropertyName("prReference")]
    public string PrReference { get; set; }
    [JsonProperty("notes")]
    [JsonPropertyName("notes")]
    public string Notes { get; set; }
    }

    public class ChecklistRunDto
    {
        public string Id { get; set; }
        public string OwnerType { get; set; }
        public string OwnerId { get; set; }
        public string ChecklistId { get; set; }
        public List<ChecklistRunItemDto> Items { get; set; }
        public string DeveloperName { get; set; }
        public string PrReference { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string CreatedBy { get; set; }
        public string Domain { get; set; }
    }

    // NDJSON event (append-only)
    public class ProjectDocEvent
    {
        public string type { get; set; } // module | integration | document
        public string id { get; set; }
        public DateTime ts { get; set; }
        public string user { get; set; }
        public string domain { get; set; }
        public string name { get; set; }
        public string parentId { get; set; } // for module
        public string relatedToId { get; set; } // for integration
        public string description { get; set; }
        public string ownerType { get; set; } // for document
        public string ownerId { get; set; }
        public string title { get; set; }
        public string content { get; set; }
    // For document_update
    public string documentId { get; set; }
    public string newTitle { get; set; }
    public string newContent { get; set; }
        public List<ChecklistCheckpointDto> checkpoints { get; set; } // for checklist
        public string checklistId { get; set; } // for checklist_run
        public List<ChecklistRunItemDto> runCheckpoints { get; set; } // for checklist_run
    public string developerName { get; set; } // for checklist_run
    public string prReference { get; set; } // for checklist_run
    public string notes { get; set; } // for checklist_run
    public DateTime? createdAt { get; set; } // for checklist_run
    public DateTime? modifiedAt { get; set; } // for checklist_run
    }
}
