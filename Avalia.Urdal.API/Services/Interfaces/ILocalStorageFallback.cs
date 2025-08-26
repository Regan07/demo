using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces;

public interface ILocalStorageFallback
{
    Task<string> SaveFileLocally(string originalPath, string filePath, Dictionary<string, string> properties);
    Task<List<string>> GetPendingFiles();
   // Task<bool> TryMoveToAzure(string localFilePath, string originalAzurePath, Dictionary<string, string> properties);
    Task RemoveLocalFile(string localFilePath);
}
