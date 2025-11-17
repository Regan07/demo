using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class DefaultMailContentFilterDto
    {
        public List<int> ModuleIds { get; set; }
        public List<string> Languages { get; set; }
    }

    public class DefaultMailContentWithTranslationsDto
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public int? ModuleId { get; set; }
        public string Title { get; set; }
        public bool? AllowSubjectToEdit { get; set; }
        public string DefaultRecepients { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
        //
        public string Subject { get; set; }
        public string Content { get; set; }

        public string Language { get; set; }
    }

    public class DefaultMailContentTranslationDto
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public string Language { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
        
        // Template metadata (included when fetching single translation)
        public int? TemplateId { get; set; }
        public int? ModuleId { get; set; }
        public string Title { get; set; }
        public bool? AllowSubjectToEdit { get; set; }
        public string DefaultRecepients { get; set; }
    }
}
