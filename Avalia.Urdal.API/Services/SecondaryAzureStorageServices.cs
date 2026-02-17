using AutoMapper;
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
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.Graph;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using GenFu.ValueGenerators.Internet;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Avalia.Urdal.API.Services
{
    public class SecondaryAzureStorageServices : ISecondaryAzureStorageServices
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IDBRepository<AzureStorageSetting> _azureStorageSettingsRepository;
        private readonly IDBRepository<OpenDocument> _openDocumentRepository;


        public SecondaryAzureStorageServices(IMapper mapper, IConfiguration configuration, IDBBackgroundActionsManager backgroundActionsManager, IConnectionStringProvider connectionStringProvider, Tenant tenant)
        {
            _mapper = mapper;
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _azureStorageSettingsRepository = new DBRepository<AzureStorageSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _openDocumentRepository = new DBRepository<OpenDocument>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        private async Task<AzureStorageSettingViewModel> getSetting(string domain)
        {
            var azureSetting = await _azureStorageSettingsRepository.GetSingle(x => x.Id != 0);
            if (azureSetting == null)
            {
                throw new Exception("No azure storage settings found!");
            }
            var result = _mapper.Map<AzureStorageSettingViewModel>(azureSetting);
            result.ShareName = getShareName(domain);
            return result;
        }

        private string getShareName(string domain)
        {
            // string domain = _authServices.GetDomain();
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

        public async Task MakeSureShare(string domain)
        {

            var setting = await getSetting(domain);
            ShareClient share = new ShareClient(setting.ConnectionString, setting.ShareName);
            share.CreateIfNotExists();
        }

        public async Task<AzureStorageFolder> GetFolder(string domain, string path)
        {
            var setting = await getSetting(domain);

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

        private void CreateDirectoriesIfNotExist(AzureStorageSettingViewModel setting, string destPath)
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

        public async Task<List<AzureStorageShareFileItem>> GetItems(string domain, string path)
        {

            var setting = await getSetting(domain);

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

                    var accessToParent = parentPaths != null && parentPaths.Any(path => openDocumentPaths.Contains(path));

                    if (accessToParent)
                    {
                        folderItem.ShowInPublic = true;
                        folderItem.ShowInCustomerPortal = true;
                    }
                    else
                    {
                        var openDocumentObj = openDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.AzurePath) && x.AzurePath == fullPath);
                        if (openDocumentObj != null)
                        {
                            folderItem.ShowInPublic = openDocumentObj.ShowInPublic;
                            folderItem.ShowInCustomerPortal = openDocumentObj.ShowInCustomerPortal;
                        }
                    }

                    folderItems.Add(folderItem);
                }
            }

            return folderItems;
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



        public async Task<List<ShareFileItem>> GetChildrenDocuments(string domain, string path)
        {
            var setting = await getSetting(domain);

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


        public async Task<ShareDirectoryClient> FindOrCreateFolder(string domain, string path, string folderName, string oldNameInCaseToRename)
        {
            var setting = await getSetting(domain);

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
                //need to rename
                var existingFolder = shareDirectoryClient.GetSubdirectoryClient(oldNameInCaseToRename);
                var isFolderExists = await existingFolder.ExistsAsync();
                if (isFolderExists.Value)
                {
                    // If there another folder exist with name of "folderName", it will throw the following issue
                    // "The specified resource already exists."
                    existingFolder = await existingFolder.RenameAsync(Path.Combine(path, folderName));
                    return existingFolder;
                }
            }

            var newSubFolder = shareDirectoryClient.GetSubdirectoryClient(folderName);
            await newSubFolder.CreateIfNotExistsAsync();
            return newSubFolder;
        }

        

        public async Task<ShareDirectoryClient> RenameFolder(string domain, string path, string folderName, string newFolderName)
        {
            var setting = await getSetting(domain);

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
                await existingFolder.RenameAsync(Path.Combine(path, newFolderName));
                return existingFolder;
            }
            else
            {
                //if the older folder is not found , just create the new folder
                var newFolderObj = shareDirectoryClient.GetSubdirectoryClient(newFolderName);
                await newFolderObj.CreateIfNotExistsAsync();
                return newFolderObj;
            }
        }

        public async Task<ShareFileClient> UploadFile(string domain, string destPath, string filePath, Dictionary<string, string> properties)
        {
            var setting = await getSetting(domain);

            if (string.IsNullOrEmpty(destPath))
            {
                throw new Exception("Azure folder not found");
            }

            long length = new System.IO.FileInfo(filePath).Length;
            if (length < 4 * 1024)
            {

                ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, destPath);
                // shareDirectoryClient.CreateIfNotExists();
                CreateDirectoriesIfNotExist(setting, destPath);

                // Get a reference to a file and upload it
                string fileName = Path.GetFileName(filePath);
                ShareFileClient file = shareDirectoryClient.GetFileClient(fileName);
                using (FileStream stream = System.IO.File.OpenRead(filePath))
                {
                    file.Create(stream.Length);
                    file.UploadRange(
                        new HttpRange(0, stream.Length),
                        stream);
                }
                file.SetMetadata(properties);
                return file;
            }
            else
            {
                return await UploadFileAsChunks(domain, destPath, filePath, properties);
            }
        }

        public async Task<ShareFileClient> UploadFileAsChunks(string domain, string destPath, string filePath, Dictionary<string, string> properties)
        {
            var setting = await getSetting(domain);

            ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, destPath);
            // shareDirectoryClient.CreateIfNotExists();
            CreateDirectoriesIfNotExist(setting, destPath);

            string fileName = Path.GetFileName(filePath);
            var file = shareDirectoryClient.GetFileClient(fileName);

            using (FileStream stream = System.IO.File.OpenRead(filePath))
            {
                file.Create(stream.Length);
                int blockSize = 1 * 1024;
                long offset = 0;//Define http range offset
                BinaryReader reader = new BinaryReader(stream);
                while (true)
                {
                    byte[] buffer = reader.ReadBytes(blockSize);
                    if (buffer.Length == 0)
                        break;

                    MemoryStream uploadChunk = new MemoryStream();
                    uploadChunk.Write(buffer, 0, buffer.Length);
                    uploadChunk.Position = 0;

                    HttpRange httpRange = new HttpRange(offset, buffer.Length);
                    var resp = file.UploadRange(httpRange, uploadChunk);
                    offset += buffer.Length;//Shift the offset by number of bytes already written
                }

                reader.Close();
            }

            return file;
        }

        public async Task CopyFolder(string domain, string sourcePath, string destPath)
        {
            var setting = await getSetting(domain);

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
                } else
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


        public async Task<string> DownloadFile(string domain, string path, string fileName, string downloadDir = null, string fileNamePrefix = null)
        {
            var setting = await getSetting(domain);
            ShareDirectoryClient shareDirectoryClient = new ShareDirectoryClient(setting.ConnectionString, setting.ShareName, path);
            shareDirectoryClient.CreateIfNotExists();
            ShareFileClient file = shareDirectoryClient.GetFileClient(fileName);

            if (string.IsNullOrEmpty(downloadDir))
            {
                downloadDir = CommonHelper.GetTempFolderPath(domain);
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

        public async Task<string> DownloadFileWithOptionalDownloadPath(string domain, string filePath, string downloadDir = null)
        {
            var setting = await getSetting(domain);
            ShareFileClient file = new ShareFileClient(setting.ConnectionString, setting.ShareName, filePath);

            if (string.IsNullOrEmpty(downloadDir))
            {
                downloadDir = CommonHelper.GetTempFolderPath(domain);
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

        public async Task<bool> Delete(string domain, string path, bool isDirectory)
        {
            var setting = await getSetting(domain);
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
