using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.ViewModels;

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
        private readonly IErrorTrackerService _errorTrackerService;
        private readonly IWebHostEnvironment _env;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private int userId = 0;
        public EquipmentImagesController(
                IDBProcedureRepository dBProcedureRepository,
                IErrorTrackerService errorTrackerService, 
                IDBRepository<EquipmentImage> equipmentImageRepository, 
                IAuthServices authServices,
                IWebHostEnvironment env)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _equipmentImageRepository = equipmentImageRepository;
            _authServices = authServices;
            _errorTrackerService = errorTrackerService;
            userId = _authServices.GetUserId();
            _env = env;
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

            if (result != null && result.Count() > 0)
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
                        if (System.IO.File.Exists(this._env.WebRootPath + obj.File_Path))
                        {
                            System.IO.File.Delete(this._env.WebRootPath + obj.File_Path);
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
        [Route("upload")]
        public async Task<ActionResult<bool>> Upload()
        {
            try
            {
                bool _result = false;
                var files = Request.Form.Files;
                var equipmentId = Convert.ToInt32(Request.Form["record_id"]);

                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);
                        string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + fileExtension;

                        string filePath = getPathAndFilename(equipmentId.ToString(), fileName);
                        using (var stream = file.OpenReadStream())
                        {
                            try
                            {
                                var scaleImage = Image.FromStream(stream);

                                string taken_With = string.Empty;
                                DateTime? dateTaken = null;
                                ASCIIEncoding encoding = new ASCIIEncoding();
                                PropertyItem[] propItems = scaleImage.PropertyItems;
                                if (propItems.Count() >= 1)
                                {
                                    taken_With = encoding.GetString(propItems[1].Value);
                                    try
                                    {
                                        PropertyItem propItem = scaleImage.GetPropertyItem(36867);
                                        string enCode_dateTaken = Encoding.UTF8.GetString(propItem.Value);
                                        dateTaken = DateTime.ParseExact(enCode_dateTaken.Trim('\0'), "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture);
                                    }
                                    catch { }
                                }

                                scaleImage.Save(this._env.WebRootPath + filePath);
                                long length = new FileInfo(this._env.WebRootPath + filePath).Length;


                                if (length > 1737598 && new List<string> { ".png", ".jpg" }.Contains(fileExtension))
                                {
                                    try
                                    {
                                        string SourcePath = Path.Combine(CommonHelper.GetTempFolderPath(), fileName);
                                        if (System.IO.File.Exists(SourcePath)) System.IO.File.Delete(SourcePath);
                                        scaleImage.Save(SourcePath);
                                        string DestPath = this._env.WebRootPath + filePath;
                                        await Task.Run(() => CompressImage(SourcePath, DestPath));
                                    }
                                    catch { }
                                }
                                

                                if (stream != null)
                                {
                                    stream.Close();
                                }

                                scaleImage.Dispose();

                                //save in the database
                                EquipmentImage ordImage = new EquipmentImage()
                                {
                                    Equipment_Id = equipmentId,
                                    ImageType = fileExtension,
                                    File_Name = file.FileName,
                                    File_Path = filePath,
                                    Created_By = userId,
                                    Created_On = DateTime.Now.Date,
                                    Taken_With = Regex.Replace(taken_With, @"[^0-9a-zA-Z:,]+", " ")
                                };
                                if (dateTaken.HasValue) ordImage.Taken_Date = dateTaken;
                                var newObj = await _equipmentImageRepository.Add(ordImage);

                                _result = true;
                            }
                            catch (Exception ex)
                            {
                                _errorTrackerService.LogError(ex, this.GetType().Name + " at upload image ", ErrorPriority.Severe);
                                _result = false;
                            }
                        }

                    }

                }

                return _result;

            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at upload image ", ErrorPriority.Severe);
                throw;
            }
        }

        private void CompressImage(string SourcePath, string DestPath)
        {
            long length = new FileInfo(SourcePath).Length;
            long compressLevel = 95;

            while (length > 1737598 && compressLevel >= 10)
            {
                using (Bitmap bmp1 = new Bitmap(SourcePath))
                {
                    var jpgEncoder = ImageCodecInfo.GetImageDecoders().First(codec => codec.FormatID == ImageFormat.Jpeg.Guid);
                    System.Drawing.Imaging.Encoder QualityEncoder = System.Drawing.Imaging.Encoder.Quality;
                    EncoderParameters myEncoderParameters = new EncoderParameters(1);
                    EncoderParameter myEncoderParameter = new EncoderParameter(QualityEncoder, compressLevel);
                    myEncoderParameters.Param[0] = myEncoderParameter;
                    bmp1.Save(DestPath, jpgEncoder, myEncoderParameters);
                    length = new FileInfo(DestPath).Length;
                    compressLevel = compressLevel - 3;
                }
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("rotateimage")]
        public async Task<ActionResult<bool>> RotateImage(BaseModel request)
        {
            try
            {
                bool _result = false;
                var ordImage = await _equipmentImageRepository.GetById(request.id);
                if (ordImage != null)
                {

                    byte[] bytes = System.IO.File.ReadAllBytes(this._env.WebRootPath + ordImage.File_Path);
                    Image scaleImage;
                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        scaleImage = Image.FromStream(ms);
                        scaleImage.RotateFlip(RotateFlipType.Rotate90FlipXY);
                        scaleImage.Save(this._env.WebRootPath + ordImage.File_Path);
                        _result = true;
                    }
                    scaleImage = null;
                }

                return _result;

            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at RotateImage ", ErrorPriority.Severe);
                throw;
            }
        }
        private string getPathAndFilename(string equipmentId, string filename)
        {
            var domain = _authServices.GetDomain();
            string mainPath = Path.Combine(this._env.WebRootPath, domain, Constants.EQUIPMENT_LOCATION, equipmentId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{domain}/{Constants.EQUIPMENT_LOCATION}/{equipmentId}/{filename}";
        }

    }
}