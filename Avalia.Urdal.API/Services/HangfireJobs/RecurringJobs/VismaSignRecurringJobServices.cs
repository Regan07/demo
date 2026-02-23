using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NuGet.Packaging.Signing;
using Spire.Pdf.Graphics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class VismaSignRecurringJobServices : IVismaSignRecurringJobServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;
        private readonly ILoggerManager _loggerManager;

        public VismaSignRecurringJobServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISecondarySharePointGraphServices secondarySharePointGraphServices,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task UploadAllSignedDocumentToDms()
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var allTenants = await adminDBRepository.GetAll();

            if (allTenants.Any())
            {
                foreach (var tenant in allTenants)
                {
                    try
                    {
                        IDBRepository<EnabledIntegration> _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
                        var _enabledIntegrations = CustomerHelper.GetParsedEnabledIntegrations(integrationsObj);

                        if (_enabledIntegrations != null && _enabledIntegrations.Contains(Integrations.VISMA_SIGN))
                        {
                            IDBRepository<VismaSignTrack> vismaSignTrackRepository = new DBRepository<VismaSignTrack>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var signTracks = await vismaSignTrackRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId)
                                                                                                && x.DocumentUpdatedOnDms == null);

                            await UploadSignedDocumentsToDMS(signTracks, tenant, null);
                        }
                    }
                    catch (Exception ex)
                    {
                        _loggerManager.LogError($"VismaSignRecurringJobServices: UpdateSignedDocumentToDms() -> Domain: {tenant.Domain} Error: {ex.Message}, {ex.ToString()}");

                    }

                }
            }
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task UploadSignedDocumentsToDMS(IEnumerable<VismaSignTrack> signTracks, Tenant tenant, string dbName = "")
        {
            if (tenant == null && !string.IsNullOrEmpty(dbName))
            {
                tenant = await getTenantByDbName(dbName);
            }

            if (tenant == null) return;

            IDBRepository<VismaSignTrack> vismaSignTrackRepository = new DBRepository<VismaSignTrack>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            if (signTracks != null && signTracks.Any())
            {
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                var dmsType = CommonHelper.GetDMSType(tenant);

                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                {
                    if (sharePointSetting == null)
                    {
                        throw new Exception("No sharepoint setting found!");
                    }

                    var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

                    if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
                    {
                        throw new Exception("No super admin sharepoint token found! Please contact the administrator");
                    }
                }

                IVismaSignServices vismaSignServices = new VismaSignServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

                foreach (var signTrack in signTracks)
                {
                    var vismaSigningDocumentObj = await vismaSignServices.DocumentGet(signTrack.DocumentId);
                    if (vismaSigningDocumentObj != null && !string.IsNullOrEmpty(vismaSigningDocumentObj.downloadUrl) && vismaSigningDocumentObj.status == "signed")
                    {
                        var vismaSignedPdf = await vismaSignServices.DownloadDocument(signTrack.DocumentId, tenant.Domain);
                        if (File.Exists(vismaSignedPdf))
                        {
                            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                            {
                                if (!string.IsNullOrEmpty(signTrack.SharePointId))
                                {
                                    var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                                    var sharepointDocument = await _secondarySharePointGraphServices.UploadFileVersion(sharepointAccessToken, sharePointSetting, signTrack.SharePointId, vismaSignedPdf, new Dictionary<string, object>());

                                    if (sharepointDocument != null)
                                    {
                                        signTrack.DocumentUpdatedOnDms = DateTime.Now;
                                        await vismaSignTrackRepository.Update(signTrack);
                                    }
                                }
                            }
                            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                            {
                                if (!string.IsNullOrEmpty(signTrack.AzureSharePath))
                                {
                                    //
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
