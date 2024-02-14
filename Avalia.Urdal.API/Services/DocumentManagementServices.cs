using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class DocumentManagementServices : IDocumentManagementServices
    {
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly IAuthServices _authServices;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        public DocumentManagementServices(ISharePointGraphServices sharePointGraphServices,
            IAzureStorageServices azureStorageServices,
            IAuthServices authServices,
            IAdminDBRepository<Tenant> tenantsRepository)
        {
            _sharePointGraphServices = sharePointGraphServices;
            _azureStorageServices = azureStorageServices;
            _authServices = authServices;
            _tenantsRepository = tenantsRepository;
        }


        private async Task<int> getDMSType()
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            if (tenantObj == null)
            {
                throw new Exception("No such tenant found!");
            }

            int type = Constants.DMS_TYPE_SHAREPOINT;
            if (tenantObj.NotUsingSharePoint != null && (bool)tenantObj.NotUsingSharePoint)
            {
                type = Constants.DMS_TYPE_AZURE_SHARE;
            }
            return type;
        }

        public async Task<bool> RenameFolder(string sharePointId, string azurePath, string oldName, string newName)
        {
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                var folderObj = await _sharePointGraphServices.RenameFolder(sharePointId, newName);
                if (folderObj != null)
                {
                    return true;
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureStorageServices.FindOrCreateFolder(azurePath, newName, oldName);
                return true;
            }
            return true;
        }

        public async Task<string> FindOrCreateFolder(string sharePointId, string azurePath, string name)
        {
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                var folder = await _sharePointGraphServices.FindOrCreateFolder(sharePointId, name);
                if (folder != null)
                {
                    return folder.Id;
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                var folder = await _azureStorageServices.FindOrCreateFolder(azurePath, name, null);
                return folder.Path;
            }
            return null;
        }

        public async Task<List<SharePointIdAndAzurePath>> GetOnlyChildrenDocumentPaths(string sharePointId, string azurePath)
        {
            List<SharePointIdAndAzurePath> result = new List<SharePointIdAndAzurePath>();

            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                var folderItems = await _sharePointGraphServices.GetChildrenDocuments(sharePointId);
                foreach (var item in folderItems)
                {
                    SharePointIdAndAzurePath sharePointIdAndAzurePath = new SharePointIdAndAzurePath();
                    sharePointIdAndAzurePath.SharePointId = item.Id;
                    result.Add(sharePointIdAndAzurePath);
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                var documents = await _azureStorageServices.GetChildrenDocuments(azurePath);
                foreach (var item in documents)
                {
                    SharePointIdAndAzurePath sharePointIdAndAzurePath = new SharePointIdAndAzurePath();
                    sharePointIdAndAzurePath.AzurePath = Path.Combine(azurePath, item.Name);
                    result.Add(sharePointIdAndAzurePath);
                }
            }
            return result;
        }

        public async Task<string> GetFilePath(string pathOrSharePointId)
        {
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                return await _sharePointGraphServices.GetFilePath(pathOrSharePointId);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                return Path.GetFileName(pathOrSharePointId);
            }
            return null;
        }

        public async Task<List<SharePointField>> GetAllFields()
        {
            var result = new List<SharePointField>();
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                return await _sharePointGraphServices.GetAllFields();
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
            }
            return result;
        }

        public async Task<SharePointIdAndAzurePath> UploadFile(string path, string filePath, Dictionary<string, object> properties)
        {
            SharePointIdAndAzurePath result = new SharePointIdAndAzurePath();
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                var file = await _sharePointGraphServices.UploadFile(path, new List<string> { filePath }, properties);
                if (file != null && file.Count > 0)
                {
                    result.SharePointId = file[0].Id;
                    result.SharepointWebUrl = file[0].WebUrl;
                }

            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                var azureProperties = new Dictionary<string, string>();
                if (properties == null)
                {
                    properties = new Dictionary<string, object>();
                }
                foreach (var item in properties)
                {
                    azureProperties.Add(item.Key, item.Value.ToString());
                }
                var folder = await _azureStorageServices.UploadFile(path, filePath, azureProperties);
                result.AzurePath = folder.Path;
            }
            return result;
        }

        public async Task<string> DownloadFile(string sharePointId, string azurePath, string downloadPath = null)
        {
            SharePointIdAndAzurePath result = new SharePointIdAndAzurePath();
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                return await _sharePointGraphServices.DownloadFile(sharePointId, downloadPath);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                return await _azureStorageServices.DownloadFileWithOptionalDownloadPath(azurePath, downloadPath);
            }
            return null;
        }

        public async Task CopyFolder(string sharePointSourceFolder, string sharePointDestFolder, string azureSourceFolder, string azureDestFolder)
        {
            SharePointIdAndAzurePath result = new SharePointIdAndAzurePath();
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                await _sharePointGraphServices.CopyFolder(sharePointSourceFolder, sharePointDestFolder);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                // have to implement
                await _azureStorageServices.CopyFolder(azureSourceFolder, azureDestFolder);
            }
        }
    }
}
