using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistApiServices
    {
        Task<bool> IsChecklistCreatedOnDigitool(int checklistTemplateId);
        Task<string> DownloadFile(string fileName, string filePath);
        Task<bool> CopyChecklistsToAnotherTenant(ChecklistCopyToTenantRequest model);
        Task<ApiChecklistModel> CopyChecklist(string checklistRecordId);
        Task<AFForm> CopyChecklistsForms(string checklistRecordId);
    }
}
