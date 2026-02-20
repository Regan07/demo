using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.IdentityModel.Tokens;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class DocumentManagementServices : IDocumentManagementServices
    {
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly IAuthServices _authServices;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IDBRepository<OfferAttachmentFile> _offerAttachmentFileRepository;
        private readonly IDBRepository<ModuleAttachmentFile> _moduleAttachmentFileRepository;

        public DocumentManagementServices(ISharePointGraphServices sharePointGraphServices,
            IAzureStorageServices azureStorageServices,
            IAuthServices authServices,
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBRepository<OfferAttachmentFile> offerAttachmentFileRepository,
            IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepository)
        {
            _sharePointGraphServices = sharePointGraphServices;
            _azureStorageServices = azureStorageServices;
            _authServices = authServices;
            _tenantsRepository = tenantsRepository;
            _offerAttachmentFileRepository = offerAttachmentFileRepository;
            _moduleAttachmentFileRepository = moduleAttachmentFileRepository;
        }
        public async Task<List<AttachmentModel>> GetModuleAttachmentFiles(int moduleId, int record)
        {
            var attachments = new List<AttachmentModel>();

            List<ModuleAttachments> _attachmentFiles = new List<ModuleAttachments>();
            if (moduleId == (int)ModuleIdConstants.OFFER)
            {
                var _datas = await _offerAttachmentFileRepository.GetMultiple(x => x.Offer_Id == record);
                var _data = _datas.OrderBy(x => x.Position);
                foreach (var item in _data)
                {
                    _attachmentFiles.Add(new ModuleAttachments
                    {
                        FileId = item.FilePath,
                        FileName = item.FileName,
                        Position = item.Position ?? 0,
                        Source = item.Storage_Types == 3 ? "image" : "document"
                    });
                }
            }
            else if (moduleId == (int)ModuleIdConstants.ORDER || moduleId == (int)ModuleIdConstants.INSPECTION)
            {
                var _datas = await _moduleAttachmentFileRepository.GetMultiple(x => x.Record_Id == record && x.Module_Id == moduleId);
                var _data = _datas.OrderBy(x => x.Position);
                foreach (var item in _data)
                {
                    _attachmentFiles.Add(new ModuleAttachments
                    {
                        FileId = item.FilePath,
                        FileName = item.FileName,
                        Position = item.Position ?? 0,
                        Source = item.Storage_Types == 3 ? "image" : "document"
                    });
                }
            }


            if (_attachmentFiles != null && _attachmentFiles.Any())
            {
                var tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                foreach (var item in _attachmentFiles)
                {
                    var filePath = string.Empty;
                    if (item.Source == "image")
                    {
                        if (item.FileId.StartsWith("https://"))
                        {
                            filePath = await CommonHelper.SaveImageFromUrl(item.FileId, _authServices.GetDomain()); // it should be azure blob url
                        } 
                        else
                        {
                            //
                        }
                    } 
                    else
                    {
                        if (!string.IsNullOrEmpty(item.FileId))
                        {
                            try
                            {
                                var downloadDir = Path.Combine(tempPath, Guid.NewGuid().ToString());
                                filePath = await DownloadFile(item.FileId, item.FileId, downloadDir);
                            }
                            catch (Exception ex)
                            {
                                // file might be deleted
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        var attachment = new AttachmentModel() { 
                            OriginalFileName = Path.GetFileName(filePath),
                            PhysicalPath = filePath 
                        };
                        attachments.Add(attachment);
                    }
                }
            }

            return attachments;
        }

        public async Task<List<AttachmentModel>> GetDocumentAttachment(string document)
        {
            var attachments = new List<AttachmentModel>();

            var filePath = string.Empty;
            var tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());

            if (!string.IsNullOrEmpty(document))
            {
                try
                {
                    var downloadDir = Path.Combine(tempPath, Guid.NewGuid().ToString());
                    filePath = await DownloadFile(document, document, downloadDir);
                }
                catch (Exception ex)
                {
                    // file might be deleted
                }
            }

            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                var attachment = new AttachmentModel()
                {
                    OriginalFileName = Path.GetFileName(filePath),
                    PhysicalPath = filePath
                };
                attachments.Add(attachment);
            }

            return attachments;
        }

        public async Task<int> getDMSType()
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
                if(folder != null)
                {
                    return folder.Path;
                }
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

        public async Task<string> DownloadFile(string sharePointId, string azurePath, string downloadDir = null)
        {
            SharePointIdAndAzurePath result = new SharePointIdAndAzurePath();
            int dmsType = await getDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                return await _sharePointGraphServices.DownloadFile(sharePointId, downloadDir);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                return await _azureStorageServices.DownloadFileWithOptionalDownloadPath(azurePath, downloadDir);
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
