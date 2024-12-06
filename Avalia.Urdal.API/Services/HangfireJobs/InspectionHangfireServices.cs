using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using NuGet.Packaging.Signing;
using Avalia.Urdal.API.Interfaces;
using Humanizer;
using Microsoft.SharePoint.Client.RecordsRepository;
using RtfPipe.Tokens;
using Spire.Doc;
using System.Reflection;
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.DAL.AdminModels;
using System.IO;
using System.IO.Compression;
using AutoMapper;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class InspectionHangfireServices : IInspectionHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly ILoggerManager _loggerManager;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;

        private readonly IMapper _mapper;

        public InspectionHangfireServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            IGraphAPIConfiguration graphAPIConfiguration,
                                            ILoggerManager loggerManager,
                                            IMapper mapper,
                                            ISecondarySharePointGraphServices secondarySharePointGraphServices)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _graphAPIConfiguration = graphAPIConfiguration;
            _loggerManager = loggerManager;
            _mapper = mapper;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
        }


        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        private async Task<string> getSharePointAccessToken(SharePointSetting sharePointSetting, IDBRepository<SharePointSetting> _sharePointSettingRepository)
        {
            if (sharePointSetting.AccessTokenExpiresAt <= DateTime.Now)
            {
                string clientId = _graphAPIConfiguration.ClientId;
                string secretKey = _graphAPIConfiguration.SecretKey;
                string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                string scopes = _graphAPIConfiguration.Scopes;
                string url = _graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, sharePointSetting.RefreshToken, callBackUrl, scopes);
                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                {

                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    sharePointSetting.AccessToken = authResult.AccessToken;
                    sharePointSetting.RefreshToken = authResult.RefreshToken;
                    sharePointSetting.AccessTokenExpiresAt = expiresIn;
                    await _sharePointSettingRepository.Update(sharePointSetting);

                    return sharePointSetting.AccessToken;
                }
                else
                {
                    throw new Exception("Somethign went wrong while creating authtoken for sharepoint!");
                }
            }
            else
            {
                return sharePointSetting.AccessToken;
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task DoBulkInspectionChecklistsShare(ShareInspectionChecklistAttachment model, string dbName, int userId)
        {
            var tenant = await getTenantByDbName(dbName);

            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            IDBRepository<InspectionHistory> _inspectionHistoryRepository = new DBRepository<InspectionHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Inspection> _inspectionRepository = new DBRepository<Inspection>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DefaultMailContent> _defaultMailContentRepository = new DBRepository<DefaultMailContent>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var pdfFilePaths = new List<string>();
            if (model.Inspection_Ids != null && model.Inspection_Ids.Any())
            {
                var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

                //add notification
                await notificationSaverServices.AddNotification("Multiple Inspections mail sending initialized", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                var inspectionHistories = await _inspectionHistoryRepository.GetMultiple(x => model.Inspection_Ids.Contains(x.Inspection_Id));

                var tempPath = CommonHelper.GetTempFolderPath();
                string filesLocation = tempPath + $"order_{Guid.NewGuid()}/";
                var dmsType = getDMSType(tenant);

                var sharepointAccessToken = "";
                ISecondaryAzureStorageServices azureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant.Domain, tenant);

                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                {
                    if (sharePointSetting == null)
                    {
                        throw new Exception("No sharepoint setting found!");
                    }

                    sharepointAccessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

                    if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
                    {
                        throw new Exception("No super admin sharepoint token found! Please contact the administrator");
                    }
                }
                else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                {

                }

                foreach (var inspection_id in model.Inspection_Ids)
                {
                    var inspectionHistory = inspectionHistories
                                                        .Where(x => x.Inspection_Id == inspection_id)
                                                        .OrderByDescending(x => x.Id)
                                                        .FirstOrDefault();
                    if (inspectionHistory != null)
                    {
                        string docSharePointId = inspectionHistory.SharePointId;
                        string azureFilePath = inspectionHistory.AzurePath;

                        if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
                        {
                            try
                            {
                                var filePath = string.Empty;

                                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                                {
                                    if (!string.IsNullOrEmpty(docSharePointId))
                                    {
                                        sharepointAccessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                                        filePath = await _secondarySharePointGraphServices.DownloadFile(docSharePointId, sharepointAccessToken, sharePointSetting);
                                    }
                                } else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                                {
                                    if (!string.IsNullOrEmpty(azureFilePath))
                                    {
                                        filePath = await azureStorageServices.DownloadFileWithOptionalDownloadPath(tenant.Domain, azureFilePath);
                                    }
                                }

                                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                                {
                                    string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                                    if (System.IO.File.Exists(destFilePath))
                                    {
                                        System.IO.File.Delete(destFilePath);
                                    }
                                    string destDirectory = Path.GetDirectoryName(destFilePath);
                                    if (!Directory.Exists(destDirectory))
                                    {
                                        Directory.CreateDirectory(destDirectory);
                                    }
                                    System.IO.File.Copy(filePath, destFilePath);

                                    //var inspectionObj = await _inspectionRepository.GetSingle(x => x.Id == inspection_id);
                                    //inspectionObj.LastMailSent = DateTime.Now;
                                    //await _inspectionRepository.Update(inspectionObj);
                                    
                                    pdfFilePaths.Add(filePath);
                                }
                            }
                            catch (Exception ex)
                            {
                                //
                            }
                        }
                    }
                }
            }

            List<ArchiveFile> archiveFiles = new List<ArchiveFile>();
            foreach (var filePath in pdfFilePaths)
            {
                var getFile = getArchiveFile(filePath);
                archiveFiles.Add(getFile);
            }

            var rootDirectory = _configuration["FilesStorageLocation"];
            string filename = "InspectionChecklist_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".zip";
            string uploadFilePath = GetInspectionChecklistFolderPath(tenant.Domain, rootDirectory, filename);
            string finalPath = Path.GetFileName(CreateZipFile(uploadFilePath, archiveFiles));
            // string domain = _authServices.GetDomain();
            string fileUrl = _configuration["WebAPIUrl"] + tenant.Domain + "/ArchievedMailAttachments/" + finalPath;

            // var _smtpConfiguration = await _sm.GetSmtpConfiguration();

            var fromUser = model.FromMailAddress;
            if (string.IsNullOrEmpty(fromUser))
            {
                fromUser = _smtpConfiguration.From;
            }

            string body = string.Empty;
            if (!string.IsNullOrEmpty(model.Body))
            {
                body = model.Body;
            }

            var standardFooterObj = await _defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
            var standardFooter = "";
            if (standardFooterObj != null)
            {
                standardFooter = standardFooterObj.Content;
            }

            body = body.Replace("{LinkOrButtonToDownloadFile}", fileUrl);
            body = body.Replace("{standard_footer}", standardFooter);

            var mailId = MailSender.SendMailByApiKey(_smtpConfiguration, _smtpConfiguration.From, model.To, model.Cc, model.Bcc, model.Subject, body, null);

            //add notification
            await notificationSaverServices.AddNotification("Multiple Inspections mail sent", userId, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);
        }

        public int getDMSType(Tenant tenantObj)
        {
            int type = Constants.DMS_TYPE_SHAREPOINT;
            if (tenantObj.NotUsingSharePoint != null && (bool)tenantObj.NotUsingSharePoint)
            {
                type = Constants.DMS_TYPE_AZURE_SHARE;
            }
            return type;
        }

        private string CreateZipFile(string zipPath, List<ArchiveFile> fileList)
        {
            byte[] result;

            using (var packageStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(packageStream, ZipArchiveMode.Create, true))
                {
                    foreach (var virtualFile in fileList)
                    {
                        //Create a zip entry for each attachment
                        var zipFile = archive.CreateEntry(virtualFile.Name + "." + virtualFile.Extension);
                        using (var sourceFileStream = new MemoryStream(virtualFile.FileBytes))
                        using (var zipEntryStream = zipFile.Open())
                        {
                            sourceFileStream.CopyTo(zipEntryStream);
                        }
                    }
                }
                result = packageStream.ToArray();
            }
            System.IO.File.WriteAllBytes(zipPath, result);
            return zipPath;
        }

        private ArchiveFile getArchiveFile(string filePath)
        {
            return new ArchiveFile
            {
                Name = Path.GetFileNameWithoutExtension(filePath),
                Extension = Path.GetExtension(filePath).Replace(".", ""),
                FileBytes = System.IO.File.ReadAllBytes(filePath)
            };
        }

        public static string GetInspectionChecklistFolderPath(string domain, string webRootPath, string fileName)
        {
            string mainPath = Path.Combine(webRootPath, domain, "ArchievedMailAttachments");

            if (!System.IO.Directory.Exists(mainPath))
            {
                System.IO.Directory.CreateDirectory(mainPath);
            }

            string path = Path.Combine(mainPath, fileName);
            return path;
        }
    }
}
