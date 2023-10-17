using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Models.Production;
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
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class ModuleImageHangfireServices : IModuleImageHangfireServices
    {
        private readonly IConfiguration _configuration;

        public ModuleImageHangfireServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task ProcessModuleImages(string dbName, string domain, string imagePath, int moduleId, int moduleImageId, bool readProps = true)
        {
            if (File.Exists(imagePath))
            {
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.ORDER:
                        {
                            IDBRepository<OrderImage> _imageRepository = new DBRepository<OrderImage>(_configuration, dbName);
                            var imageObj = await _imageRepository.GetSingle(x => x.Id == moduleImageId);
                            if (imageObj != null)
                            {
                                imageObj.IsUnderProcessing = true;
                                imageObj = await _imageRepository.Update(imageObj);

                                ModuleImageProperties imageProperties = await ProcessImage(imagePath, domain, dbName);

                                if (imageProperties != null)
                                {
                                    if (readProps)
                                    {
                                        imageObj.Taken_Date = imageProperties.TakenAt;
                                        imageObj.Taken_With = string.IsNullOrEmpty(imageProperties.TakenWith) ? string.Empty : Regex.Replace(imageProperties.TakenWith, @"[^0-9a-zA-Z:,]+", " ");
                                    }

                                    if (!string.IsNullOrEmpty(imageProperties.BlobUrl))
                                    {
                                        imageObj.File_Path = imageProperties.BlobUrl;
                                    }
                                }

                                imageObj.IsUnderProcessing = false;
                                imageObj = await _imageRepository.Update(imageObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        {
                            IDBRepository<OfferImage> _imageRepository = new DBRepository<OfferImage>(_configuration, dbName);
                            var imageObj = await _imageRepository.GetSingle(x => x.Id == moduleImageId);
                            if (imageObj != null)
                            {
                                imageObj.IsUnderProcessing = true;
                                imageObj = await _imageRepository.Update(imageObj);

                                ModuleImageProperties imageProperties = await ProcessImage(imagePath, domain, dbName);

                                if (imageProperties != null)
                                {
                                    if (readProps)
                                    {
                                        imageObj.Taken_Date = imageProperties.TakenAt;
                                        imageObj.Taken_With = string.IsNullOrEmpty(imageProperties.TakenWith) ? string.Empty : Regex.Replace(imageProperties.TakenWith, @"[^0-9a-zA-Z:,]+", " ");
                                    }

                                    if (!string.IsNullOrEmpty(imageProperties.BlobUrl))
                                    {
                                        imageObj.File_Path = imageProperties.BlobUrl;
                                    }
                                }

                                imageObj.IsUnderProcessing = false;
                                imageObj = await _imageRepository.Update(imageObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        {
                            IDBRepository<EquipmentImage> _imageRepository = new DBRepository<EquipmentImage>(_configuration, dbName);
                            var imageObj = await _imageRepository.GetSingle(x => x.Id == moduleImageId);
                            if (imageObj != null)
                            {
                                imageObj.IsUnderProcessing = true;
                                imageObj = await _imageRepository.Update(imageObj);

                                ModuleImageProperties imageProperties = await ProcessImage(imagePath, domain, dbName);

                                if (imageProperties != null)
                                {
                                    if (readProps)
                                    {
                                        imageObj.Taken_Date = imageProperties.TakenAt;
                                        imageObj.Taken_With = string.IsNullOrEmpty(imageProperties.TakenWith) ? string.Empty : Regex.Replace(imageProperties.TakenWith, @"[^0-9a-zA-Z:,]+", " ");
                                    }

                                    if (!string.IsNullOrEmpty(imageProperties.BlobUrl))
                                    {
                                        imageObj.File_Path = imageProperties.BlobUrl;
                                    }
                                }

                                imageObj.IsUnderProcessing = false;
                                imageObj = await _imageRepository.Update(imageObj);
                            }
                        }
                        break;
                }
            }
        }

        public async Task<ModuleImageProperties> ProcessImage(string imagePath, string domain, string dbName)
        {
            var props = ModuleImagesHelper.ReadPropertiesFromImage(imagePath);

            ModuleImagesHelper.CompressImage(imagePath);

            IAzureBlobServices azureBlobServices = new AzureBlobServices(_configuration, domain, dbName);

            props.BlobUrl = await azureBlobServices.UploadFile(imagePath);

           /* if (!string.IsNullOrEmpty(props.BlobUrl))
            {
                File.Delete(imagePath);
            }*/

            return props;
        }
    }
}
