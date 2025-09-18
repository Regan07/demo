using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Services;

public class LocalStorageFallback : ILocalStorageFallback
{
    private readonly IConfiguration _configuration;
    private readonly string _localStoragePath;

    public LocalStorageFallback(IConfiguration configuration,
    IAuthServices authServices)
    {
        _configuration = configuration;
        _localStoragePath = _configuration.GetValue<string>("AzureStorage:LocalStoragePath");
        var domain = authServices.GetDomain();
        _localStoragePath = string.Format(_localStoragePath, domain);
    }
    
    public LocalStorageFallback(IConfiguration configuration, string domain)
    {
        _configuration = configuration;
        _localStoragePath = _configuration.GetValue<string>("AzureStorage:LocalStoragePath");
        _localStoragePath = string.Format(_localStoragePath, domain);
    }

    public async Task<string> SaveFileLocally(string originalPath, string filePath, Dictionary<string, string> properties)
    {
        if (!Directory.Exists(_localStoragePath))
            Directory.CreateDirectory(_localStoragePath);

        var fileName = Path.GetFileName(filePath);
        var localFileName = $"{Guid.NewGuid()}_{fileName}";
        var localFilePath = Path.Combine(_localStoragePath, localFileName);

        File.Copy(filePath, localFilePath);

        // Save metadata
        var metadataPath = localFilePath + ".metadata";
        var metadata = new
        {
            OriginalAzurePath = originalPath,
            Properties = properties,
            SavedAt = DateTime.Now
        };
        await File.WriteAllTextAsync(metadataPath, JsonConvert.SerializeObject(metadata));

        return localFilePath;
    }

    public async Task<List<string>> GetPendingFiles()
    {
        if (!Directory.Exists(_localStoragePath))
            return new List<string>();
            
        return Directory.GetFiles(_localStoragePath, "*.metadata").ToList();
    }

    // public async Task<bool> TryMoveToAzure(string localFilePath, string originalAzurePath, Dictionary<string, string> properties)
    // {
    //     try
    //     {
    //         var result = await _azureStorageServices.UploadFile(originalAzurePath, localFilePath, properties);
    //         return result != null;
    //     }
    //     catch
    //     {
    //         return false;
    //     }
    // }

    public async Task RemoveLocalFile(string localFilePath)
    {
        try
        {
            if (File.Exists(localFilePath))
                File.Delete(localFilePath);
                
            var metadataPath = localFilePath + ".metadata";
            if (File.Exists(metadataPath))
                File.Delete(metadataPath);
        }
        catch
        {
            // Log but don't throw
        }
    }
}
