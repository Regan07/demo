﻿using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Buffers;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.Graph;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Services
{

    public class AzureStorageTemporarilyUnavailableException : Exception
    {
        public AzureStorageTemporarilyUnavailableException(string message) : base(message) { }
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class AzureStorageServices : IAzureStorageServices
    {
        private readonly IDBRepository<AzureStorageSetting> _azureStorageSettingsRepository;
        private readonly IDBRepository<OpenDocument> _openDocumentRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepo;

        private readonly IDBRepository<ProductOfferAttachment> _productOfferAttachmentRepository;
        private readonly IDBRepository<ProductInvoiceAttachment> _productInvoiceAttachmentRepository;
        private readonly IDBRepository<OfferAttachmentFile> _offerAttachmentFileRepository;
        private readonly IDBRepository<ModuleAttachmentFile> _moduleAttachmentFileRepository;
        private readonly IDBRepository<InvoiceAttachmentFile> _invoiceAttachmentFileRepository;
        private readonly IAzureStorageFailureTracker _failureTracker;
        private readonly ILocalStorageFallback _localStorageFallback;

        private readonly IAuthServices _authServices;
        private readonly IMapper _mapper;
        private readonly ILoggerManager _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly string _domain;
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;

        public AzureStorageServices(
            IConfiguration configuration,
            IDBRepository<AzureStorageSetting> azureStorageSettingsRepository,
            IDBRepository<OpenDocument> openDocumentRepository,
            IDBRepository<CommonSetting> commonSettingRepo,
            IDBRepository<ProductOfferAttachment> productOfferAttachmentRepository,
            IDBRepository<ProductInvoiceAttachment> productInvoiceAttachmentRepository,
            IDBRepository<OfferAttachmentFile> offerAttachmentFileRepository,
            IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepository,
            IDBRepository<InvoiceAttachmentFile> invoiceAttachmentFileRepository,
            IAzureStorageFailureTracker failureTracker,
            ILocalStorageFallback localStorageFallback,
            IAuthServices authServices,
            IMapper mapper,
            ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IServiceScopeFactory serviceScopeFactory)
        {
            _configuration = configuration;
            _azureStorageSettingsRepository = azureStorageSettingsRepository;
            _openDocumentRepository = openDocumentRepository;
            _productOfferAttachmentRepository = productOfferAttachmentRepository;
            _productInvoiceAttachmentRepository = productInvoiceAttachmentRepository;
            _offerAttachmentFileRepository = offerAttachmentFileRepository;
            _moduleAttachmentFileRepository = moduleAttachmentFileRepository;
            _invoiceAttachmentFileRepository = invoiceAttachmentFileRepository;
            _authServices = authServices;
            _commonSettingRepo = commonSettingRepo;
            _mapper = mapper;
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
            _failureTracker = failureTracker;
            _localStorageFallback = localStorageFallback;
            _smtpConfiguration = smtpConfiguration;
            _domain = _authServices.GetDomain();
        }

        //exclude from code coverage

        [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public AzureStorageServices(IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            ILoggerManager logger,
            IServiceScopeFactory serviceScopeFactory,
            Tenant tenant)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _domain = tenant.Domain;
            _mapper = mapper;
            _logger = logger;
            _azureStorageSettingsRepository = new DBRepository<AzureStorageSetting>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _openDocumentRepository = new DBRepository<OpenDocument>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productOfferAttachmentRepository = new DBRepository<ProductOfferAttachment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productInvoiceAttachmentRepository = new DBRepository<ProductInvoiceAttachment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _offerAttachmentFileRepository = new DBRepository<OfferAttachmentFile>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _moduleAttachmentFileRepository = new DBRepository<ModuleAttachmentFile>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _invoiceAttachmentFileRepository = new DBRepository<InvoiceAttachmentFile>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _commonSettingRepo = new DBRepository<CommonSetting>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _failureTracker = new AzureStorageFailureTracker(configuration, smtpConfiguration);
            _serviceScopeFactory = serviceScopeFactory; // Not used in this constructor
        }

        private async Task<AzureStorageSettingViewModel> getSetting()
        {
            var azureSetting = await _azureStorageSettingsRepository.GetSingle(x => x.Id != 0);
            if (azureSetting == null)
            {
                throw new Exception("No azure storage settings found!");
            }
            var result = _mapper.Map<AzureStorageSettingViewModel>(azureSetting);
            result.ShareName = getShareName();
            return result;
        }

        private string getShareName()
        {
            string domain = _domain;
            domain = domain.Replace("_", "-");
            if (domain.EndsWith("-"))
            {
                domain = domain.TrimEnd('-');
            }
            if (domain == "https---www-mklima-no")//had to do this to fix for multikima tenant
            {
                domain = "mklima-no";
            }
            string shareName = $"{domain}-share";
            return shareName;
        }

        public async Task MakeSureShare()
        {

            var setting = await getSetting();
            ShareClient share = new ShareClient(setting.ConnectionString, setting.ShareName);
            share.CreateIfNotExists();
        }

        public async Task<AzureStorageFolder> GetFolder(string path)
        {
            try
            {
                var setting = await getSetting();

                if (string.IsNullOrEmpty(path))
                {
                    path = string.Empty;
                }

                ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);

                AzureStorageFolder azureStorageFolder = new AzureStorageFolder();
                azureStorageFolder.Name = shareDirectoryClient.Name;
                azureStorageFolder.Path = shareDirectoryClient.Path;
                azureStorageFolder.ChildCount = shareDirectoryClient.GetFilesAndDirectories().Count();
                return azureStorageFolder;
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> CheckFileExists(string path, string fileName)
        {
            try
            {
                var setting = await getSetting();

                if (string.IsNullOrEmpty(path))
                {
                    path = string.Empty;
                }

                ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
                ShareFileClient file = shareDirectoryClient.GetFileClient(fileName);

                if (file != null && !string.IsNullOrEmpty(file.Path))
                {
                    return file.Path;
                }
            }
            catch
            {
                //
            }
            return null;
        }


        private void CreateDirectoriesIfNotExist(AzureStorageSettingViewModel setting, string destPath)
        {
            try
            {
                string[] directories = destPath.Split('/');

                // Iterate through each directory and create it if it doesn't exist
                var path = "";
                foreach (string directory in directories)
                {
                    path = path + directory;
                    ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
                    var parentFolderObj = shareDirectoryClient.CreateIfNotExistsAsync().Result;

                    path = path + "/";
                }
            }
            catch
            {
            }
        }

        public async Task<List<AzureStorageShareFileItem>> GetItems(string path)
        {

            try
            {
                var setting = await getSetting();

                if (string.IsNullOrEmpty(path))
                {
                    path = string.Empty;
                }

                ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
                var items = shareDirectoryClient.GetFilesAndDirectories();
                var folderItems = new List<AzureStorageShareFileItem>();
                if (items != null && items.Any())
                {
                    var parentFolderPAth = path;
                    if (!parentFolderPAth.StartsWith("/"))
                    {
                        parentFolderPAth = $"/{parentFolderPAth}";
                    }

                    var parentFolderPAthWithOutStartSlash = parentFolderPAth;
                    if (parentFolderPAthWithOutStartSlash.StartsWith("/"))
                    {
                        parentFolderPAthWithOutStartSlash = parentFolderPAthWithOutStartSlash.Substring(1);
                    }
                    var azurePathsWithoutSlash = items.Select(x => $"{parentFolderPAthWithOutStartSlash}/{x.Name}").ToList();

                    var azurePaths = items.Select(x => $"{parentFolderPAth}/{x.Name}").ToList();
                    var parentPaths = GetPathSegments(path);
                    if (parentPaths != null && parentPaths.Any())
                    {
                        azurePaths.AddRange(parentPaths);
                    }

                    var openDocuments = await _openDocumentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.AzurePath) && azurePaths.Contains(x.AzurePath));
                    var openDocumentPaths = openDocuments.Select(x => x.AzurePath);

                    // offer documents saved w/o starting slashes
                    var autoAddToOfferDocuments = await _productOfferAttachmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference)
                                                                                                            && (azurePaths.Contains(x.FileStorageReference)
                                                                                                                || azurePathsWithoutSlash.Contains(x.FileStorageReference)));

                    var autoAddToInvoiceDocuments = await _productInvoiceAttachmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference)
                                                                                                                && (azurePaths.Contains(x.FileStorageReference)
                                                                                                                || azurePathsWithoutSlash.Contains(x.FileStorageReference)));

                    foreach (var item in items)
                    {
                        var fullPath = $"{path}/{item.Name}";
                        if (!fullPath.StartsWith("/"))
                        {
                            fullPath = $"/{fullPath}";
                        }

                        var fullPathWithOutStartSlash = fullPath;
                        if (fullPathWithOutStartSlash.StartsWith("/"))
                        {
                            fullPathWithOutStartSlash = fullPathWithOutStartSlash.Substring(1);
                        }

                        var folderItem = new AzureStorageShareFileItem()
                        {
                            IsDirectory = item.IsDirectory,
                            Name = item.Name,
                            Id = item.Id,
                            Properties = item.Properties,
                            FileAttributes = item.FileAttributes,
                            PermissionKey = item.PermissionKey
                        };




                        var openDocumentObj = openDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.AzurePath) && x.AzurePath == fullPath);
                        if (openDocumentObj != null)
                        {
                            folderItem.ShowInPublic = openDocumentObj.ShowInPublic;
                            folderItem.ShowInCustomerPortal = openDocumentObj.ShowInCustomerPortal;
                        }

                        var autoAddToOfferDocumentObj = autoAddToOfferDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.FileStorageReference)
                                                                                                        && (x.FileStorageReference == fullPathWithOutStartSlash || x.FileStorageReference == fullPath));
                        var autoAddToInvoiceDocumentObj = autoAddToInvoiceDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.FileStorageReference)
                                                                                                        && (x.FileStorageReference == fullPathWithOutStartSlash || x.FileStorageReference == fullPath));

                        folderItem.IsAutoAddToInvoice = autoAddToInvoiceDocumentObj != null;
                        folderItem.IsAutoAddToOffer = autoAddToOfferDocumentObj != null;

                        folderItems.Add(folderItem);
                    }

                    var accessToParent = parentPaths != null && parentPaths.Any(path => openDocumentPaths.Contains(path));
                    var commonSettingObj = await _commonSettingRepo.GetSingle(x => x.Id != 0);
                    if (commonSettingObj != null && commonSettingObj.Show_All_Files_To_CustomerPortal == true)
                    {
                        accessToParent = true;
                    }

                    if (!accessToParent)
                    {
                        if (_authServices != null && _authServices.IsCustomerUser())
                        {
                            folderItems = folderItems.Where(x => x.ShowInCustomerPortal == true).ToList();
                        }
                    }


                    var documentIds = folderItems.Select(x => x.Id).ToList();

                    if (documentIds != null && documentIds.Any())
                    {
                        List<ShopifyProductImage> shopifyProductImageList = null;
                        using (var scope = _serviceScopeFactory.CreateScope())
                        {
                            IDBRepository<ShopifyProductImage> shoppifyProductImageRep = scope.ServiceProvider.GetRequiredService<IDBRepository<ShopifyProductImage>>();
                            var shopifyProductImages = await shoppifyProductImageRep.GetMultiple(x => documentIds.Contains(x.SharePointId));
                            shopifyProductImageList = shopifyProductImages.ToList();

                            if (shopifyProductImageList != null && shopifyProductImageList.Any())
                            {
                                foreach (var item in folderItems)
                                {
                                    var shoppifyProductImage = shopifyProductImageList.FirstOrDefault(x => x.SharePointId == item.Id);
                                    if (shoppifyProductImage != null)
                                    {
                                        item.ShopifyProductImage_SyncToShopify = shoppifyProductImage.SyncToShopify;
                                        item.ShopifyProductImage_IsMainThumbnail = shoppifyProductImage.IsMainThumbnail;
                                    }
                                }
                            }
                        }
                    }
                }


                return folderItems;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<string> GetPathSegments(string path)
        {
            var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            List<string> result = new List<string>();

            string currentPath = "";
            foreach (var part in parts)
            {
                currentPath += "/" + part;
                result.Add(currentPath);
            }

            return result;
        }

        public async Task<List<ShareFileItem>> GetChildrenDocuments(string path)
        {
            try
            {
                var setting = await getSetting();

                if (string.IsNullOrEmpty(path))
                {
                    path = string.Empty;
                }

                List<ShareFileItem> result = new List<ShareFileItem>();
                ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
                var items = shareDirectoryClient.GetFilesAndDirectories();

                foreach (var item in items)
                {
                    if (!item.IsDirectory)
                    {
                        result.Add(item);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<ShareDirectoryClient> FindOrCreateFolder(string path, string folderName, string oldNameInCaseToRename)
        {
            var setting = await getSetting();

            if (string.IsNullOrEmpty(path))
            {
                path = string.Empty;
            }

            if (!string.IsNullOrEmpty(folderName))
            {
                folderName = getSafeName(folderName);
            }

            ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
            await shareDirectoryClient.CreateIfNotExistsAsync();

            if (string.IsNullOrEmpty(folderName)) return shareDirectoryClient;

            if (!string.IsNullOrEmpty(oldNameInCaseToRename))
            {
                var isFolderExists = false;
                ShareDirectoryClient existingFolder = null;

                try
                {
                    //need to rename
                    existingFolder = shareDirectoryClient.GetSubdirectoryClient(oldNameInCaseToRename);
                    isFolderExists = await existingFolder.ExistsAsync();
                }
                catch
                {
                    isFolderExists = false;
                }

                if (isFolderExists)
                {

                    //check if there exists already a folder with name that we are trying to rename to now
                    var existingFolderWithTargetName = shareDirectoryClient.GetSubdirectoryClient(folderName);
                    var isTargetFolderExists = await existingFolderWithTargetName.ExistsAsync();

                    if (!isTargetFolderExists.Value)
                    {
                        // If there another folder exist with name of "folderName", it will throw the following issue
                        // "The specified resource already exists."
                        existingFolder = await existingFolder.RenameAsync(Path.Combine(path, folderName));
                        return existingFolder;
                    }
                }
            }

            var newSubFolder = shareDirectoryClient.GetSubdirectoryClient(folderName);
            await newSubFolder.CreateIfNotExistsAsync();
            return newSubFolder;
        }

        public async Task<ShareDirectoryClient> RenameFolder(string path, string folderName, string newFolderName)
        {
            var setting = await getSetting();

            if (string.IsNullOrEmpty(path))
            {
                path = string.Empty;
            }

            if (!string.IsNullOrEmpty(newFolderName))
            {
                newFolderName = getSafeName(newFolderName);
            }

            ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
            await shareDirectoryClient.CreateIfNotExistsAsync();
            var existingFolder = shareDirectoryClient.GetSubdirectoryClient(folderName);
            var isFolderExists = await existingFolder.ExistsAsync();
            if (isFolderExists.Value)
            {
                //check if there exists already a folder with name that we are trying to rename to now
                var existingFolderWithTargetName = shareDirectoryClient.GetSubdirectoryClient(newFolderName);
                var isTargetFolderExists = await existingFolderWithTargetName.ExistsAsync();

                if (!isTargetFolderExists.Value)
                {
                    await existingFolder.RenameAsync(Path.Combine(path, newFolderName));
                    return existingFolder;
                }
            }
            //if the older folder is not found , just create the new folder
            var newFolderObj = shareDirectoryClient.GetSubdirectoryClient(newFolderName);
            await newFolderObj.CreateIfNotExistsAsync();
            return newFolderObj;
        }

        public async Task<ShareFileClient> UploadFile(string destPath, string filePath, Dictionary<string, string> properties)
        {
            var retryAttempts = _configuration.GetValue<int>("AzureStorage:RetryAttempts", 3);
            var retryDelay = _configuration.GetValue<int>("AzureStorage:RetryDelaySeconds", 5);
            var fallbackEnabled = _configuration.GetValue<bool>("AzureStorage:FallbackToLocalStorage", true);

            Exception lastException = null;

            for (int attempt = 1; attempt <= retryAttempts; attempt++)
            {
                try
                {
                    var setting = await getSetting();

                    if (string.IsNullOrEmpty(destPath))
                    {
                        throw new Exception("Azure folder not found");
                    }

                    const int singleRangeThreshold = 256 * 1024; // 256 KB
                    ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, destPath);
                    CreateDirectoriesIfNotExist(setting, destPath);

                    string fileName = Path.GetFileName(filePath);
                    ShareFileClient file = shareDirectoryClient.GetFileClient(fileName);

                    // Use streaming FileStream with async-capable handle
                    using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 128 * 1024, FileOptions.SequentialScan | FileOptions.Asynchronous);
                    long length = stream.Length;

                    if (length == 0)
                    {
                        await file.CreateAsync(0);
                        await file.SetMetadataAsync(properties);
                        return file;
                    }

                    if (length <= singleRangeThreshold)
                    {
                        await file.CreateAsync(length);
                        // Position already 0
                        await file.UploadRangeAsync(new HttpRange(0, length), stream);
                        await file.SetMetadataAsync(properties);
                        return file;
                    }

                    // Fallback to chunked upload for larger files
                    // Close current stream before chunk helper re-opens (scope ends here)
                    stream.Close();
                    return await UploadFileAsChunks(destPath, filePath, properties);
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

        public async Task<ShareFileClient> UploadFileAsChunks(string destPath, string filePath, Dictionary<string, string> properties)
        {
            try
            {
                var setting = await getSetting();

                ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, destPath);
                // shareDirectoryClient.CreateIfNotExists();
                CreateDirectoriesIfNotExist(setting, destPath);

                string fileName = Path.GetFileName(filePath);
                var file = shareDirectoryClient.GetFileClient(fileName);

                using (FileStream stream = System.IO.File.OpenRead(filePath))
                {
                    file.Create(stream.Length);

                    // Use a larger chunk size (e.g., 256 KB) for better throughput; Azure Files allows up to 4 MiB per range.
                    const int chunkSize = 256 * 1024; // 256 KB
                    byte[] buffer = ArrayPool<byte>.Shared.Rent(chunkSize);
                    long offset = 0;
                    try
                    {
                        int bytesRead;
                        while ((bytesRead = stream.Read(buffer, 0, chunkSize)) > 0)
                        {
                            // Wrap existing buffer segment without copying.
                            using var uploadChunk = new MemoryStream(buffer, 0, bytesRead, writable: false);
                            var httpRange = new HttpRange(offset, bytesRead);
                            file.UploadRange(httpRange, uploadChunk);
                            offset += bytesRead;
                        }
                    }
                    finally
                    {
                        // Return buffer to pool and clear its contents to allow earlier GC reclamation of referenced data (at minor CPU cost)
                        ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
                    }
                }

                return file;
            }
                catch (Exception)
            {
                return null;
            }
        }

        public async Task CopyFolder(string sourcePath, string destPath)
        {
            var setting = await getSetting();

            ShareDirectoryClient sourceDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, sourcePath);
            ShareDirectoryClient destinationDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, destPath);

            await CopyDirectoryAsync(sourceDirectoryClient, destinationDirectoryClient);
        }


        private async Task CopyDirectoryAsync(ShareDirectoryClient source, ShareDirectoryClient destination)
        {
            var sourceFolderItems = source.GetFilesAndDirectoriesAsync();
            await foreach (var item in sourceFolderItems)
            {
                if (item.IsDirectory)
                {
                    var sourceSubdirectory = source.GetSubdirectoryClient(item.Name);
                    var destinationSubdirectory = destination.GetSubdirectoryClient(item.Name);

                    await destinationSubdirectory.CreateIfNotExistsAsync();
                    await CopyDirectoryAsync(sourceSubdirectory, destinationSubdirectory);
                }
                else
                {
                    var sourceFileClient = source.GetFileClient(item.Name);
                    var destinationFileClient = destination.GetFileClient(item.Name);

                    var sourceFileProperties = await sourceFileClient.GetPropertiesAsync();
                    await destinationFileClient.CreateAsync(sourceFileProperties.Value.ContentLength); // Create an empty file in the destination
                    var copyOperation = await destinationFileClient.StartCopyAsync(sourceFileClient.Uri);

                    await WaitForCopyOperationAsync(destinationFileClient, copyOperation);
                }
            }
        }

        private async Task WaitForCopyOperationAsync(ShareFileClient fileClient, ShareFileCopyInfo operation)
        {
            while (operation.CopyStatus == CopyStatus.Pending)
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
                //
                var ds = await fileClient.GetPropertiesAsync();
            }
        }


        public async Task<string> DownloadFile(string path, string fileName, string downloadDir = null, string fileNamePrefix = null)
        {
            var setting = await getSetting();
            ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
            shareDirectoryClient.CreateIfNotExists();
            ShareFileClient file = shareDirectoryClient.GetFileClient(fileName);

            if (string.IsNullOrEmpty(downloadDir))
            {
                downloadDir = CommonHelper.GetTempFolderPath(_domain);
            }

            if (!System.IO.Directory.Exists(downloadDir))
            {
                System.IO.Directory.CreateDirectory(downloadDir);
            }

            var newFileName = string.IsNullOrEmpty(fileNamePrefix) ? fileName : $"{fileNamePrefix}{fileName}";

            string localFilePath = Path.Combine(downloadDir, newFileName);
            // Download the file
            ShareFileDownloadInfo download = file.Download();
            using (FileStream stream = System.IO.File.OpenWrite(localFilePath))
            {
                download.Content.CopyTo(stream);
            }

            return localFilePath;
        }

        public async Task<string> DownloadFileWithOptionalDownloadPath(string filePath, string downloadDir = null)
        {
            var setting = await getSetting();
            ShareFileClient file = new ShareFileClient(setting.ConnectionString, setting.ShareName, filePath);

            if (string.IsNullOrEmpty(downloadDir))
            {
                downloadDir = CommonHelper.GetTempFolderPath(_domain);
            }

            if (!System.IO.Directory.Exists(downloadDir))
            {
                System.IO.Directory.CreateDirectory(downloadDir);
            }

            string localFilePath = Path.Combine(downloadDir, Path.GetFileName(filePath));
            // Download the file
            ShareFileDownloadInfo download = file.Download();
            using (FileStream stream = System.IO.File.OpenWrite(localFilePath))
            {
                download.Content.CopyTo(stream);
            }
            return localFilePath;
        }

        public async Task<bool> Delete(string path, bool isDirectory)
        {
            var setting = await getSetting();
            var isDeleted = false;
            if (isDirectory)
            {
                ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
                var deleted = await shareDirectoryClient.DeleteIfExistsAsync();
                isDeleted = deleted.Value;
            }
            else
            {
                ShareFileClient shareFileClient = new ShareFileClient(setting.ConnectionString, setting.ShareName, path);
                var deleted = await shareFileClient.DeleteIfExistsAsync();
                isDeleted = deleted.Value;
            }

            var pathWithOutStartSlash = path;
            if (pathWithOutStartSlash.StartsWith("/"))
            {
                pathWithOutStartSlash = pathWithOutStartSlash.Substring(1);
            }

            //
            var autoAddToOfferDocumnetObj = await _productOfferAttachmentRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference)
                                                                                                        && (x.FileStorageReference == path || x.FileStorageReference == pathWithOutStartSlash));

            //
            var autoAddToInvoiceDocumnetObj = await _productInvoiceAttachmentRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference)
                                                                                                         && (x.FileStorageReference == path || x.FileStorageReference == pathWithOutStartSlash));

            var offerAttachmentObj = await _offerAttachmentFileRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FilePath) && x.FilePath == pathWithOutStartSlash);

            var moduleAttachmentObj = await _moduleAttachmentFileRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FilePath) && x.FilePath == pathWithOutStartSlash);

            var invoiceAttachmentObj = await _invoiceAttachmentFileRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FilePath) && x.FilePath == pathWithOutStartSlash);

            return isDeleted;
        }

        private string getSafeName(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
                foreach (char c in invalidChars)
                {
                    name = name.Replace(c.ToString(), "_");
                }
                char[] defInvalidChars = new char[] { '~', '#', '%', '&', '*', '{', '}', '\\', ':', '<', '>', '?', '+', '/', '|', '“' };
                foreach (char c in defInvalidChars)
                {
                    name = name.Replace(c.ToString(), "_");
                }
                while (new List<string> { ".", "/", "*", "|", ":" }.Contains(name.Last().ToString()))
                {
                    name = name.Remove(name.Length - 1);
                }

                name = name.Trim(); // if whitespaces exists on folder name end, throws error.

            }

            return name;
        }
    }
}