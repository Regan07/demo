using System.Collections.Generic;
﻿using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistApiServices
    {
        Task<bool> IsChecklistCreatedOnDigitool(int checklistTemplateId);
        Task SyncAzureConfigOnChecklistTenant(string domain);
        Task<string> DownloadFile(string fileName, string filePath);
        Task<bool> CopyChecklistsToAnotherTenant(CopyModelFromTenantToTenant model);
        Task<ApiChecklistModel> CopyChecklist(string checklistRecordId);
        Task<AFForm> CopyChecklistsForms(string checklistRecordId);
        Task<T> CreateChecklists<T>(List<ChecklistAPISaveModel> models);
        Task<ChecklistApiTenant> CreateChecklistTenant(ChecklistApiTenant checklistTenant);
        Task<string> GenerateChecklistPdf(string formId, string checklistId, ChecklistAPI_HtmlContentModel model);
        Task<string> GetChecklistApiAccessToken();
        Task UpdateAttachment(string checklistDocumentId, IFormFile imageFile);
        Task<List<ChecklistAPI_ChecklistWithDocuments>> GetMultipleChecklistDocuments(ChecklistAPI_MultipleIds checklistRecordIds);
    }
}
