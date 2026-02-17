using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class ModuleImageHangfireServices : IModuleImageHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider  _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _loggerManager;
        private readonly ISmtpConfiguration _smtpConfiguration;

        public ModuleImageHangfireServices(IConfiguration configuration,
                                            IConnectionStringProvider connectionStringProvider,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            ILoggerManager loggerManager,
                                            ISmtpConfiguration smtpConfiguration)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _loggerManager = loggerManager;
            _smtpConfiguration = smtpConfiguration;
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

        // Method to fix image orientation
        private void FixImageOrientation(string imagePath)
        {
            const int OrientationId = 0x0112; // EXIF "Orientation" tag
            string tempFile = null;

            using (var image = Image.FromFile(imagePath))
            {
                if (image.PropertyIdList.Contains(OrientationId))
                {
                    var orientation = (int)image.GetPropertyItem(OrientationId).Value[0];

                    // Rotate image based on orientation value
                    switch (orientation)
                    {
                        case 3:
                            image.RotateFlip(RotateFlipType.Rotate180FlipNone);
                            break;
                        case 6:
                            image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                            break;
                        case 8:
                            image.RotateFlip(RotateFlipType.Rotate270FlipNone);
                            break;
                    }

                    // Remove the orientation tag after fixing
                    image.RemovePropertyItem(OrientationId);

                    // Save the corrected image back to the file
                    // image.Save(imagePath, ImageFormat.Jpeg); // Save in JPEG format; adjust if needed
                    // Save to a temporary file first
                    tempFile = Path.GetTempFileName();
                    image.Save(tempFile, ImageFormat.Jpeg);
                }
            }

            if (tempFile != null)
            {
                // Overwrite the original image safely
                File.Copy(tempFile, imagePath, overwrite: true);
                File.Delete(tempFile);
            }
        }


        public async Task<ModuleImageProperties> ProcessImage(string imagePath, string domain, Tenant tenant)
        {
            var fileExtension = Path.GetExtension(imagePath)?.ToLower();
            string compressedImagePath = imagePath;

            if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
            {
                try
                {
                    // This handles dimensions, compression, and orientation for ALL images
                    ModuleImagesHelper.CompressImageByHeight(imagePath, 1080, 75, tenant.Domain);

                    // Check if the file is STILL too large after the first compression
                    var fileInfo = new FileInfo(imagePath);
                    if (fileInfo.Length > 1 * 1024 * 1024) // Still > 1MB after first compression
                    {
                        // Only then use the more aggressive compression
                        compressedImagePath = CompressImage(imagePath, tenant.Domain);
                    }
                    else
                    {
                        // First method was sufficient - file is now small enough
                        compressedImagePath = imagePath;
                    }
                }
                catch
                {
                    // Fallback to other compression method
                    compressedImagePath = CompressImage(imagePath, tenant.Domain);
                }
            }
            else
            {
                // For non-standard formats, use the other method
                compressedImagePath = CompressImage(imagePath, tenant.Domain);
            }
            var props = ModuleImagesHelper.ReadPropertiesFromImage(compressedImagePath);
            
            IAzureBlobServices azureBlobServices = new AzureBlobServices(_configuration, _smtpConfiguration, _loggerManager, _backgroundActionsManager, _connectionStringProvider, domain, tenant);

            props.BlobUrl = await azureBlobServices.UploadFile(compressedImagePath);

            return props;
        }

        public string CompressImage(string imagePath, string tenantDomain, bool forceRenamingOfFile = false)
        {
            string copiedImagePath = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), Path.GetFileName(imagePath));
            if(forceRenamingOfFile)
            {
                copiedImagePath = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), Guid.NewGuid().ToString() + Path.GetExtension(imagePath));
            }
            File.Copy(imagePath, copiedImagePath, true);

            ModuleImagesHelper.CompressImage(copiedImagePath, tenantDomain);
            var compressedImagePath = imagePath;

            // Fix orientation of the image
            FixImageOrientation(copiedImagePath);

            if (checkImageIsNotCorrupted(copiedImagePath))
            {
                compressedImagePath = copiedImagePath;
                if(forceRenamingOfFile)
                {
                    if(File.Exists(imagePath))
                    {
                        File.Delete(imagePath);
                    }
                    File.Move(copiedImagePath, imagePath);
                    compressedImagePath = imagePath;
                }
            }

            return compressedImagePath;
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
