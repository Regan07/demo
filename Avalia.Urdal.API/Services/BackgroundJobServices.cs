using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class BackgroundJobServices : IBackgroundJobServices
    {
        private readonly IDBRepository<BackgroundJob> _dBRepository;
        private readonly IAuthServices _authServices;
        public BackgroundJobServices(IDBRepository<BackgroundJob> dBRepository,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
        }

        public async Task<BackgroundJob> AddNewJob(BackgroundJobDetailModel payload)
        {
            var backgroundJob = new BackgroundJob();
            backgroundJob.CreatedAt = DateTime.Now;
            backgroundJob.CreatedBy = _authServices.GetUserId();
            backgroundJob.Status = Constants.BG_JOB_STATUS_NEW;

            switch(payload.Action) 
            {
                //case Constants.BG_JOB_ACTION_EXPENSE_REPORT_SHARE:
                //    if (payload.ExpensesReportShareObj != null)
                //    {
                //        backgroundJob.Action = payload.Action;
                //        backgroundJob.Model = JsonConvert.SerializeObject(payload.ExpensesReportShareObj);
                //    }
                //    break;

                case Constants.BG_JOB_ACTION_BULK_DOC_META_UPDATE:
                    if (payload.SharePointBulkUpdateMetaDataModel != null)
                    {
                        backgroundJob.Action = payload.Action;

                        var updateModel = new BackgroundJobBulkDocMetaUpdateModel();
                        updateModel.Properties = payload.SharePointBulkUpdateMetaDataModel.properties;
                        updateModel.Items = new List<BackgroundJobDocItem>();
                        foreach (var file in payload.SharePointBulkUpdateMetaDataModel.SharepointFiles)
                        {
                            updateModel.Items.Add(new BackgroundJobDocItem() { SharepointId = file.SharepointId, FileName = file.FileName, Status = Constants.BG_JOB_STATUS_NEW });
                        }

                        backgroundJob.Model = JsonConvert.SerializeObject(updateModel);
                    }
                    break;

                case Constants.BG_JOB_ACTION_BULK_DOC_HEADER_FOOTER_UPDATE:
                    if (payload.SharePointBulkUpdateMetaDataModel != null)
                    {
                        backgroundJob.Action = payload.Action;

                        var updateModel = new BackgroundJobBulkDocHFUpdateModel();
                        updateModel.TemplateId = payload.SharePointBulkUpdateMetaDataModel.TemplateId;
                        updateModel.Items = new List<BackgroundJobDocItem>();
                        foreach (var file in payload.SharePointBulkUpdateMetaDataModel.SharepointFiles)
                        {
                            updateModel.Items.Add(new BackgroundJobDocItem() { SharepointId = file.SharepointId, FileName = file.FileName, Status = Constants.BG_JOB_STATUS_NEW });
                        }

                        backgroundJob.Model = JsonConvert.SerializeObject(updateModel);
                    }
                    break;
                case Constants.BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS:
                    if (payload.FolderDocsSyncObj != null)
                    {
                        backgroundJob.Action = payload.Action;
                        backgroundJob.Model = JsonConvert.SerializeObject(payload.FolderDocsSyncObj);
                    }
                    break;
            }

            if (string.IsNullOrEmpty(backgroundJob.Action))
            {
                return null; // Action not defined
            }
            
            backgroundJob.Title = payload.Title;
            backgroundJob = await _dBRepository.Add(backgroundJob);

            return backgroundJob;
        }

    }
}
