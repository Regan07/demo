using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class ModuleImageHangfireServices : IModuleImageHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider  _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _loggerManager;

        public ModuleImageHangfireServices(IConfiguration configuration, 
                                            IConnectionStringProvider connectionStringProvider,
                                            IDBBackgroundActionsManager backgroundActionsManager, 
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task ProcessModuleImages(string dbName, string domain, int moduleId, int moduleImageId, bool readProps = true)
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var tenant = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
                if (tenant == null)
                {
                    return;
                }

                var rootDirectory = _configuration["FilesStorageLocation"];
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.ORDER:
                        {
                            IDBRepository<OrderImage> _imageRepository = new DBRepository<OrderImage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var imageObj = await _imageRepository.GetSingle(x => x.Id == moduleImageId);
                            if (imageObj != null)
                            {
                                var imageCompletePath = System.IO.Path.Join(rootDirectory, imageObj.File_Path);
                                if (File.Exists(imageCompletePath))
                                {
                                    imageObj.IsUnderProcessing = true;
                                    imageObj = await _imageRepository.Update(imageObj);
                                    ModuleImageProperties imageProperties = await ProcessImage(imageCompletePath, domain, tenant);

                                    if (imageProperties != null)
                                    {
                                        if (readProps)
                                        {
                                            imageObj.Taken_Date = imageProperties.TakenAt;
                                            imageObj.Taken_With = string.IsNullOrEmpty(imageProperties.TakenWith) ? string.Empty : Regex.Replace(imageProperties.TakenWith, @"[^0-9a-zA-Z:,]+", " ");
                                        }

                                        if (!string.IsNullOrEmpty(imageProperties.BlobUrl))
                                        {
                                            imageObj.Image_Url = imageObj.File_Path;
                                            imageObj.File_Path = imageProperties.BlobUrl;
                                        }
                                    }

                                    imageObj.IsUnderProcessing = false;
                                    imageObj = await _imageRepository.Update(imageObj);
                                    
                                   /* if (imageObj.File_Path.StartsWith("https://")) 
                                    {
                                        Hangfire.BackgroundJob.Schedule(() => CommonHelper.DeleteSpecificFile(imageCompletePath), TimeSpan.FromDays(1));
                                    }*/
                                }

                            }
                        }
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        {
                            IDBRepository<OfferImage> _imageRepository = new DBRepository<OfferImage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var imageObj = await _imageRepository.GetSingle(x => x.Id == moduleImageId);
                            if (imageObj != null)
                            {
                                var imageCompletePath = System.IO.Path.Join(rootDirectory, imageObj.File_Path);
                                if (File.Exists(imageCompletePath))
                                {
                                    imageObj.IsUnderProcessing = true;
                                    imageObj = await _imageRepository.Update(imageObj);

                                    ModuleImageProperties imageProperties = await ProcessImage(imageCompletePath, domain, tenant);

                                    if (imageProperties != null)
                                    {
                                        if (readProps)
                                        {
                                            imageObj.Taken_Date = imageProperties.TakenAt;
                                            imageObj.Taken_With = string.IsNullOrEmpty(imageProperties.TakenWith) ? string.Empty : Regex.Replace(imageProperties.TakenWith, @"[^0-9a-zA-Z:,]+", " ");
                                        }

                                        if (!string.IsNullOrEmpty(imageProperties.BlobUrl))
                                        {
                                            imageObj.Image_Url = imageObj.File_Path;
                                            imageObj.File_Path = imageProperties.BlobUrl;
                                        }
                                    }

                                    imageObj.IsUnderProcessing = false;
                                    imageObj = await _imageRepository.Update(imageObj);

                                   /* if (imageObj.File_Path.StartsWith("https://"))
                                    {
                                        Hangfire.BackgroundJob.Schedule(() => CommonHelper.DeleteSpecificFile(imageCompletePath), TimeSpan.FromDays(1));
                                    }*/
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        {
                            IDBRepository<EquipmentImage> _imageRepository = new DBRepository<EquipmentImage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var imageObj = await _imageRepository.GetSingle(x => x.Id == moduleImageId);
                            if (imageObj != null)
                            {
                                var imageCompletePath = System.IO.Path.Join(rootDirectory, imageObj.File_Path);
                                if (File.Exists(imageCompletePath))
                                {
                                    imageObj.IsUnderProcessing = true;
                                    imageObj = await _imageRepository.Update(imageObj);

                                    ModuleImageProperties imageProperties = await ProcessImage(imageCompletePath, domain, tenant);

                                    if (imageProperties != null)
                                    {
                                        if (readProps)
                                        {
                                            imageObj.Taken_Date = imageProperties.TakenAt;
                                            imageObj.Taken_With = string.IsNullOrEmpty(imageProperties.TakenWith) ? string.Empty : Regex.Replace(imageProperties.TakenWith, @"[^0-9a-zA-Z:,]+", " ");
                                        }

                                        if (!string.IsNullOrEmpty(imageProperties.BlobUrl))
                                        {
                                            imageObj.Image_Url = imageObj.File_Path;
                                            imageObj.File_Path = imageProperties.BlobUrl;
                                        }
                                    }

                                    imageObj.IsUnderProcessing = false;
                                    imageObj = await _imageRepository.Update(imageObj);

                                   /* if (imageObj.File_Path.StartsWith("https://"))
                                    {
                                        Hangfire.BackgroundJob.Schedule(() => CommonHelper.DeleteSpecificFile(imageCompletePath), TimeSpan.FromDays(1));
                                    }*/
                                }
                            }
                        }
                        break;
                }
            }
            catch(Exception ex)
            {
                _loggerManager.LogError($"ProcessModuleImages() - db : {dbName}, moduleid : {moduleId}, moduleImgId : {moduleImageId}, Error: {ex.ToString()}");
            }
        }

        public async Task<ModuleImageProperties> ProcessImage(string imagePath, string domain, Tenant tenant)
        {
            string copiedImagePath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), System.IO.Path.GetFileName(imagePath));
            File.Copy(imagePath, copiedImagePath, true);
            
            ModuleImagesHelper.CompressImage(copiedImagePath);
            var compressedImagePath = imagePath;

            if (checkImageIsNotCorrupted(copiedImagePath))
            {

              compressedImagePath = copiedImagePath;
            }

            var props = ModuleImagesHelper.ReadPropertiesFromImage(compressedImagePath);

            IAzureBlobServices azureBlobServices = new AzureBlobServices(_configuration, _backgroundActionsManager, domain, tenant);

            props.BlobUrl = await azureBlobServices.UploadFile(compressedImagePath);

            return props;
        }

        private bool checkImageIsNotCorrupted(string imagePath)
        {
            try
            {
                using (var bitmap = new Bitmap(imagePath))
                {
                    // If the image is loaded successfully, it is not corrupted
                    return true;
                }
            }
            catch (Exception ex)
            {
                // If an exception is thrown while loading the image, it is corrupted
                return false;
            }
        }
    }
}
