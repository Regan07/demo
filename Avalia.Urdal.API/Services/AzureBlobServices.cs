using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Files.Shares.Models;
using Azure.Storage.Files.Shares;
using Azure.Storage; // for StorageTransferOptions
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.IdentityModel.Tokens;
using ProcessDrive.Libs.PDOData;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.BLL.Models;

namespace Avalia.Urdal.API.Services
{
    public class AzureBlobServices : IAzureBlobServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IDBRepository<AzureStorageSetting> _azureStorageRepository;
        private readonly IDBRepository<DBAuditLogArchive> _dbAuditLogArchiveRepository;
        private readonly IAzureStorageFailureTracker _failureTracker;
        private readonly ILoggerManager _logger;
        private string _domain = string.Empty;
            private static readonly Regex Base64ImageRegex = new Regex(@"data:image/(?<type>[^;]+);base64,(?<data>[A-Za-z0-9+/=]+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        public AzureBlobServices(IConfiguration configuration,
                                 IConnectionStringProvider connectionStringProvider,
                                 IDBBackgroundActionsManager backgroundActionsManager,
                                 IAuthServices authServices,
                                 IAzureStorageFailureTracker failureTracker,
                                    ILoggerManager logger,
                                 IDBRepository<AzureStorageSetting> azureStorageRepository,
                                 IDBRepository<DBAuditLogArchive> dbAuditLogArchiveRepository)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _azureStorageRepository = azureStorageRepository;
            _domain = authServices.GetDomain();
            _failureTracker = failureTracker;
            _logger = logger;
            _dbAuditLogArchiveRepository = dbAuditLogArchiveRepository;
        }

        public AzureBlobServices(IConfiguration configuration, ISmtpConfiguration smtpConfiguration, ILoggerManager logger,
         IDBBackgroundActionsManager backgroundActionsManager, IConnectionStringProvider connectionStringProvider, string domain, Tenant tenant)
        {
            _domain = domain;
            _logger = logger;
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _azureStorageRepository = new DBRepository<AzureStorageSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _dbAuditLogArchiveRepository = new DBRepository<DBAuditLogArchive>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
             _failureTracker = new AzureStorageFailureTracker(configuration, smtpConfiguration);
        }

        #region DBAuditLogArchive

        public async Task<List<DBAuditLog>> GetDBAuditLogArchiveAsync(string tableName, int recordId)
        {
            List<DBAuditLog> dBAuditLogs = new List<DBAuditLog>();
            var dbAuditLogArchives = await _dbAuditLogArchiveRepository.GetMultiple(x => x.TableName == tableName && x.RecordId == recordId);
            if(dbAuditLogArchives != null && dbAuditLogArchives.Any())
            {
                var _azureSetting = await _azureStorageRepository.GetSingle(x => x.Id != 0);
                if (_azureSetting != null && !string.IsNullOrEmpty(_azureSetting.ConnectionString))
                {
                    BlobServiceClient blobServiceClient = new BlobServiceClient(_azureSetting.ConnectionString);

                    // Get a BlobContainerClient for your container
                    string containerName = GetAzureBlobContainerName();
                    BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                    await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                    // Get a reference to the blob
                    foreach (var item in dbAuditLogArchives)
                    {
                        
                        string blobUrl = item.FileName;

                        BlobClient blobClient = containerClient.GetBlobClient(Path.GetFileName(blobUrl));
                        if (await blobClient.ExistsAsync())
                        {
                            var response = await blobClient.DownloadContentAsync();
                            string json = response.Value.Content.ToString();
                            if(!string.IsNullOrEmpty(json))
                            {
                                var logs = JsonConvert.DeserializeObject<List<DBAuditLog>>(json);
                                if (logs != null && logs.Any())
                                {
                                    dBAuditLogs.AddRange(logs);
                                }
                            }
                            
                        }
                    }
                    
                }
            }
            return dBAuditLogs;
        }

        #endregion

    public async Task<string> UploadFile(string filePath, int? expiresInDays = null) // fileName should be guid
        {
            var retryAttempts = _configuration.GetValue<int>("AzureStorage:RetryAttempts", 3);
            var retryDelay = _configuration.GetValue<int>("AzureStorage:RetryDelaySeconds", 5);
            var fallbackEnabled = _configuration.GetValue<bool>("AzureStorage:FallbackToLocalStorage", true);

            Exception lastException = null;

            for (int attempt = 1; attempt <= retryAttempts; attempt++)
            {
                try
                {
                    string imageUrl = string.Empty;
                    var _azureSetting = await _azureStorageRepository.GetSingle(x => x.Id != 0);
                    if (_azureSetting != null && !string.IsNullOrEmpty(_azureSetting.ConnectionString) && System.IO.File.Exists(filePath))
                    {
                        BlobServiceClient blobServiceClient = new BlobServiceClient(_azureSetting.ConnectionString);

                        // Get a BlobContainerClient for your container
                        string containerName = GetAzureBlobContainerName();
                        BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                        /*BlobUploadOptions options = new BlobUploadOptions
                        {

                            HttpHeaders = new BlobHttpHeaders
                            {
                                ContentType = getContentType(filePath), // Set the appropriate content type for your image
                                ContentDisposition = "inline" // Set to "inline" for browser display
                            }
                        };*/


                        using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 128 * 1024, FileOptions.SequentialScan | FileOptions.Asynchronous);
                        BlobClient blobClient = new BlobClient(_azureSetting.ConnectionString, containerName, Path.GetFileName(filePath));

                        var headers = new BlobHttpHeaders
                        {
                            ContentType = GetContentType(filePath),
                            ContentDisposition = "inline"
                        };
                        await blobClient.UploadAsync(fs, new BlobUploadOptions
                        {
                            HttpHeaders = headers,
                            TransferOptions = new StorageTransferOptions
                            {
                                InitialTransferSize = 256 * 1024,
                                MaximumTransferSize = 4 * 1024 * 1024
                            }
                        });

                        
                        if (expiresInDays != null && expiresInDays > 0)
                        {
                            // Set expiration (optional)
                            await blobClient.SetMetadataAsync(new Dictionary<string, string>
                            {
                                ["ExpiresOn"] = DateTime.Now.AddDays((int)expiresInDays).ToString("O")
                            });
                        }

                        Uri blobUri = blobClient.Uri;
                        imageUrl = blobUri.ToString();
                    }

                    return imageUrl;
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    _logger.LogError($"Azure Storage upload attempt {attempt} failed: {ex.Message}");

                    if (attempt < retryAttempts)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(retryDelay * attempt)); // Exponential backoff
                        continue;
                    }

                    // All retries failed
                    await _failureTracker.RecordFailure("UploadFile", ex);

                    // if (fallbackEnabled)
                    // {
                    //     try
                    //     {
                    //         var localFilePath = await _localStorageFallback.SaveFileLocally(destPath, filePath, properties);
                    //         _logger.LogWarn($"File saved locally due to Azure Storage failure: {localFilePath}");

                    //         // Return a mock ShareFileClient or create a wrapper that indicates local storage
                    //         throw new AzureStorageTemporarilyUnavailableException("Storing of the files is not possible at the moment. File has been saved locally and will be uploaded when service is restored.");
                    //     }
                    //     catch (Exception localEx)
                    //     {
                    //         _logger.LogError($"Local storage fallback also failed: {localEx.Message}");
                    //         throw new Exception("Storing of the files is not possible at the moment", lastException);
                    //     }
                    // }
                    // else
                    // {
                    throw new Exception("Storing of the files is not possible at the moment, please try after sometime.", lastException);
                    //}
                }
            }
            return null;
        }

        public async Task DeleteFile(string blobUrl)
        {
            var _azureSetting = await _azureStorageRepository.GetSingle(x => x.Id != 0);
            if (_azureSetting != null && !string.IsNullOrEmpty(_azureSetting.ConnectionString) && !string.IsNullOrEmpty(blobUrl))
            {
                BlobServiceClient blobServiceClient = new BlobServiceClient(_azureSetting.ConnectionString);

                // Get a BlobContainerClient for your container
                string containerName = GetAzureBlobContainerName();
                BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                // Get a reference to the blob
                BlobClient blobClient = containerClient.GetBlobClient(Path.GetFileName(blobUrl));

                // Delete the blob
                await blobClient.DeleteIfExistsAsync();
            }
        }

        public string GetAzureBlobContainerName()
        {
            string dbNamePrefix = _configuration["DBNamePrefix"];
            string customerDomain = _domain;
            string containerName = CommonHelper.GetAzureBlobContainerName(dbNamePrefix, customerDomain);
            //if (customerDomain == "https___www_mklima_no_")//had to do this to fix for multikima tenant
            //{
            //    customerDomain = "mklima-no";
            //}
            //string containerName = $"{dbNamePrefix}{customerDomain}";

            //containerName = containerName.Replace("_", "-");

            return containerName;
        }

        public async Task<string> UploadFileFromBase64(string base64Data)
        {
            var filePath = ModuleImagesHelper.SaveImageFromBase64(base64Data);
            string imageUrl = await UploadFile(filePath);
            return imageUrl;
        }

        public async Task<string> ReplaceBase64ImagesByBlobUrl(string htmlContent)
        {
            if (string.IsNullOrEmpty(htmlContent)) return string.Empty;
            if (!htmlContent.Contains("data:image/", StringComparison.OrdinalIgnoreCase)) return htmlContent; // fast path

            var matches = Base64ImageRegex.Matches(htmlContent);
            if (matches.Count == 0) return htmlContent;

            var sb = new System.Text.StringBuilder(htmlContent.Length + 256);
            int lastIndex = 0;
            foreach (Match match in matches)
            {
                if (!match.Success) continue;
                if (match.Index > lastIndex)
                {
                    sb.Append(htmlContent, lastIndex, match.Index - lastIndex);
                }
                string replacement = match.Value;
                try
                {
                    string url = await UploadFileFromBase64(match.Value);
                    if (!string.IsNullOrWhiteSpace(url)) replacement = url;
                }
                catch (Exception ex)
                {
                    _logger?.LogWarn($"Failed to upload inline image: {ex.Message}");
                }
                sb.Append(replacement);
                lastIndex = match.Index + match.Length;
            }
            if (lastIndex < htmlContent.Length)
            {
                sb.Append(htmlContent, lastIndex, htmlContent.Length - lastIndex);
            }
            return sb.ToString();
        }

        private static string GetContentType(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            return ext switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }

    }
}
