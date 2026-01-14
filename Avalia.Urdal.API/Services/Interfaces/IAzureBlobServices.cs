using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAzureBlobServices
    {
        Task<List<DBAuditLog>> GetDBAuditLogArchiveAsync(string tableName, int recordId);
        Task<string> UploadFile(string filePath, int? expiresInDays = null);

        Task DeleteFile(string blobUrl);
        Task<string> UploadFileFromBase64(string base64Data);
        Task<string> ReplaceBase64ImagesByBlobUrl(string htmlContent);
    }
}
