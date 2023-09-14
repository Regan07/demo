using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentImagesController : ControllerBase
    {
        private readonly IDBRepository<EquipmentImage> _equipmentImageRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly ILoggerManager _logger;

        private int userId = 0;
        public EquipmentImagesController(
                IDBProcedureRepository dBProcedureRepository,
                IDBRepository<EquipmentImage> equipmentImageRepository,
                IAuthServices authServices,
                IConfiguration configuration,
                ILoggerManager logger)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _equipmentImageRepository = equipmentImageRepository;
            _authServices = authServices;
            userId = _authServices.GetUserId();
            _configuration = configuration;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IEnumerable<EquipmentImage>> Get()
        {
            var result = await _equipmentImageRepository.GetAll();
            return result.OrderBy(x => x.Id);
        }

        [HttpPost]
        [Route("filter")]
        public async Task<IEnumerable<EquipmentImageModel>> FilterImages(EquipmentImageSearchFilter filter)
        {
            var result = await _dBProcedureRepository.GetEquipmentImages(filter);

            if (result != null && result.Any())
            {
                result = result.OrderByDescending(x => x.Id).ToList();
            }

            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentImage>> Get(int id)
        {
            var obj = await _equipmentImageRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentImage>> Put(int id, EquipmentImage ordImages)
        {
            var obj = await _equipmentImageRepository.GetById(id);
            if (obj != null)
            {
                obj.File_Name = ordImages.File_Name;
                obj.Comment = ordImages.Comment;

                var newObj = await _equipmentImageRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<EquipmentImage> list)
        {
            if (list != null)
            {
                var listIds = list.Select(x => x.Id).ToList();
                var existObjs = await _equipmentImageRepository.GetMultiple(x => listIds.Contains(x.Id));
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var existObj = existObjs.FirstOrDefault(x => x.Id == list[i].Id);
                        if (existObj != null)
                        {
                            existObj.File_Name = list[i].File_Name;
                            existObj.Comment = list[i].Comment;
                            await _equipmentImageRepository.Update(list[i]);
                        }
                    }
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            try
            {
                var obj = await _equipmentImageRepository.GetById(id);
                if (obj != null)
                {
                    if (await _equipmentImageRepository.Delete(obj))
                    {
                        var targetPath = Path.Join(_configuration["FilesStorageLocation"], obj.File_Path);
                        if (System.IO.File.Exists(targetPath))
                        {
                            System.IO.File.Delete(targetPath);
                        }
                        return true;
                    }
                    return false;
                }
                else
                {
                    return NotFound();
                }
            }
            catch
            {
                throw;
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_chunk")]
        public async Task<ActionResult<bool>> UploadAsChunks()
        {
            try
            {
                bool _result = false;
                var files = Request.Form.Files;
                var equipmentId = Convert.ToInt32(Request.Form["record_id"]);
                bool isLastChunk = false;
                if (Request.Form.ContainsKey("is_last"))
                {
                    isLastChunk = Convert.ToBoolean(Request.Form["is_last"]);
                }

                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        // create the file in chunks first!
                        var rootDirectory = _configuration["FilesStorageLocation"];
                        string storagePath = CommonHelper.GetTempFolderPath();
                        if (!System.IO.Directory.Exists(storagePath))
                        {
                            System.IO.Directory.CreateDirectory(storagePath);
                        }

                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, equipmentId.ToString() + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Append))
                        {
                            await file.CopyToAsync(stream);
                            stream.Dispose();
                            stream.Close();
                        }

                        if (isLastChunk)
                        {
                            string domain = _authServices.GetDomain();
                            string finalFileName = $"{DateTime.Now.ToString("yyyyMMddHHmmssfff")}{Path.GetFileNameWithoutExtension(fileName)}";
                            string chunkFilePath = ModuleImagesHelper.GetEquipmentPathAndFilenameForChunk(domain, rootDirectory, equipmentId.ToString(), finalFileName);
                            chunkFilePath = Path.Join(rootDirectory, chunkFilePath);
                            System.IO.File.Move(fullPath, chunkFilePath, true);

                            string uploadImagePath = ModuleImagesHelper.GetEquipmentPathAndFilename(domain, rootDirectory, equipmentId.ToString(), finalFileName);
                            uploadImagePath = Path.Join(rootDirectory, uploadImagePath);
                            var savedImageResponse = ModuleImagesHelper.CompressImageUpdated(chunkFilePath, uploadImagePath);

                            if (savedImageResponse != null)
                            {
                                EquipmentImage ordImage = new EquipmentImage()
                                {
                                    Equipment_Id = equipmentId,
                                    ImageType = savedImageResponse.FileExtension,
                                    File_Name = Path.GetFileNameWithoutExtension(fileName),
                                    File_Path = uploadImagePath.Replace(rootDirectory, ""),
                                    Created_By = userId,
                                    Created_On = DateTime.Now.Date,
                                    Taken_Date = savedImageResponse.TakenAt,
                                    Taken_With = string.IsNullOrEmpty(savedImageResponse.TakenWith) ? string.Empty : Regex.Replace(savedImageResponse.TakenWith, @"[^0-9a-zA-Z:,]+", " ")
                                };
                                var newObj = await _equipmentImageRepository.Add(ordImage);
                            }

                            // Delete 2 days before created files
                            string mainPath = Path.Combine(rootDirectory, domain, $"{Constants.EQUIPMENT_LOCATION}_chunks");
                            CommonHelper.DeleteTempFiles(mainPath, DateTime.Now.AddDays(-2), null);
                        }
                    }
                }
                return _result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("rotateimage")]
        public async Task<ActionResult<bool>> RotateImage(BaseModel request)
        {
            bool _result = false;
            var ordImage = await _equipmentImageRepository.GetById(request.id);
            if (ordImage != null)
            {
                var rootDirectory = _configuration["FilesStorageLocation"];
                var targetPath = Path.Join(rootDirectory, ordImage.File_Path);
                _result = ModuleImagesHelper.RotateImage(targetPath);
            }

            return _result;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("convertimagetobase64")]
        public async Task<ActionResult<string>> ConvertToBase64(BaseModel request)
        {
            string base64content = "";
            var ordImage = await _equipmentImageRepository.GetById(request.id);
            if (ordImage != null)
            {
                var rootDirectory = _configuration["FilesStorageLocation"];
                var targetPath = Path.Join(rootDirectory, ordImage.File_Path);
                base64content = await CommonHelper.ConvertFileToBase64(targetPath);
                var mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(ordImage.File_Path));
                base64content = $"data:{mimeType};base64,{base64content}";
            }
            return base64content;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("saveeditedimage")]
        public async Task<ActionResult<bool>> SaveEditedImage(EditImageModel equipmentEditImage)
        {
            bool _result = false;
            var ordImage = await _equipmentImageRepository.GetById(equipmentEditImage.id);
            if (ordImage != null)
            {
                var rootDirectory = _configuration["FilesStorageLocation"];
                var targetPath = Path.Join(rootDirectory, ordImage.File_Path);

                string base64string = equipmentEditImage.base64content;
                string base64 = base64string.Substring(base64string.IndexOf(',') + 1);
                byte[] data = Convert.FromBase64String(base64);
                Image image;

                using (MemoryStream ms = new MemoryStream(data))
                {
                    image = Image.FromStream(ms);
                    image.Save(targetPath);
                }
            }
            return _result;
        }

    }
}