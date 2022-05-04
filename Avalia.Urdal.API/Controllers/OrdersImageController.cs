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
using Avalia.Urdal.API.Filters;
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

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersImageController : ControllerBase
    {
        private readonly IDBRepository<OrderImage> _orderImage;
        private readonly IAuthServices _authServices;
        private readonly IErrorTrackerService _errorTrackerService;
        private readonly IHostingEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private int userId = 0;
        public OrdersImageController(IDBProcedureRepository dBProcedureRepository, IErrorTrackerService errorTrackerService, IDBRepository<OrderImage> orderImage, IAuthServices authServices
            , IHostingEnvironment env, IConfiguration configuration)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _orderImage = orderImage;
            _authServices = authServices;
            _errorTrackerService = errorTrackerService;
            userId = _authServices.GetUserId();
            _env = env;
            _configuration = configuration;
        }
        [HttpGet]
        public ActionResult<List<OrderImage>> Get()
        {
            return _orderImage.GetAll().OrderBy(x => x.Id).ToList();
        }
        [HttpPost]
        [Route("getorderimages")]
        public ActionResult<List<OrderImageModel>> GetOrderImages(OrderImageSearchFilter filter)
        {
            try
            {
                var result = _dBProcedureRepository.GetOrderImages(filter);

                if (result != null && result.Count > 0)
                {
                    result = result.OrderByDescending(x => x.Id).ToList();
                }

                return result;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at GetOrderImages ", ErrorPriority.Severe);
                throw;
            }

        }

        public static void CompressImage(Stream source, string targetPath)
        {
            using (var image = Image.FromStream(source))
            {
                float maxHeight = 2300;
                float maxWidth = 2300;
                int newWidth;
                int newHeight;
                Bitmap originalBMP = new Bitmap(image);
                int originalWidth = originalBMP.Width;
                int originalHeight = originalBMP.Height;

                if (originalWidth > maxWidth || originalHeight > maxHeight)
                {
                    // To preserve the aspect ratio  
                    float ratioX = (float)maxWidth / (float)originalWidth;
                    float ratioY = (float)maxHeight / (float)originalHeight;
                    float ratio = Math.Min(ratioX, ratioY);
                    newWidth = (int)(originalWidth * ratio);
                    newHeight = (int)(originalHeight * ratio);
                }
                else
                {
                    newWidth = (int)originalWidth;
                    newHeight = (int)originalHeight;

                }
                Bitmap bitMAP1 = new Bitmap(originalBMP, newWidth, newHeight);
                Graphics imgGraph = Graphics.FromImage(bitMAP1);

                imgGraph.SmoothingMode = SmoothingMode.AntiAlias;
                imgGraph.CompositingQuality = CompositingQuality.HighSpeed;
                imgGraph.InterpolationMode = InterpolationMode.HighQualityBicubic;

                imgGraph.DrawImage(originalBMP, 0, 0, newWidth, newHeight);

                /*if (extension == ".jpg")
                {
                    var codec = ImageCodecInfo.GetImageDecoders().FirstOrDefault(x => x.FormatID == ImageFormat.Jpeg.Guid);

                    var qualityParamId = System.Drawing.Imaging.Encoder.Quality;
                    var encoderParameters = new EncoderParameters(1);
                    encoderParameters.Param[0] = new EncoderParameter(qualityParamId, 50); // 50 - quality level , level 0 - 100
                            
                    bitMAP1.Save(targetPath, codec, encoderParameters);
                } else
                {
                    bitMAP1.Save(targetPath, image.RawFormat);
                }*/

                bitMAP1.Save(targetPath, image.RawFormat);

                bitMAP1.Dispose();
                imgGraph.Dispose();
                originalBMP.Dispose();
            }
        }

        [HttpGet("{id}")]
        public ActionResult<OrderImage> Get(int id)
        {
            var obj = _orderImage.GetSingle(x => x.Id == id);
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
        public ActionResult<OrderImage> Put(int id, OrderImage ordImages)
        {
            try
            {
                var obj = _orderImage.GetSingle(x => x.Id == id);
                if (obj != null)
                {
                    obj.File_Name = ordImages.File_Name;
                    obj.Comment = ordImages.Comment;

                    var newObj = _orderImage.Update(obj);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at PUT ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            try
            {
                var obj = _orderImage.GetSingle(x => x.Id == id);
                if (obj != null)
                {
                    if (_orderImage.Delete(obj))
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
            catch (Exception ex)
            {
                // _errorTrackerService.LogError(ex, this.GetType().Name + " at Delete ", ErrorPriority.Severe);
                throw;
            }
        }
        /*
        [HttpDelete]
        [Route("delete_multiple")]
        //note in use
        private ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            try
            {
                if (ids != null && ids.ids != null)
                {
                    return _orderImage.DeleteMultiple(x => ids.ids.Contains(x.Id));
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at DeleteMultiple ", ErrorPriority.Severe);
                throw;
            }
        }*/
        [HttpPost, DisableRequestSizeLimit]
        [Route("upload")]
        public ActionResult<bool> Upload()
        {
            try
            {
                bool _result = false;
                var files = Request.Form.Files;
                var orderId = Convert.ToInt32(Request.Form["order_id"]);

                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);

                        string filePath = getPathAndFilename(orderId.ToString(), DateTime.Now.ToString("yyyyMMddHHmmssfff") + fileExtension);
                        using (var stream = file.OpenReadStream())
                        {
                            try
                            {
                                var scaleImage = Image.FromStream(stream);

                                int exifOrientationID = 0x0112;
                                int orientation = 0;
                                if (scaleImage.PropertyIdList.Contains(exifOrientationID))
                                {
                                    orientation = scaleImage.GetPropertyItem(exifOrientationID).Value[0];
                                }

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
                                    catch {}
                                }

                                try
                                {
                                    if (new List<string> { ".png", ".jpg" }.Contains(fileExtension))
                                    {
                                        CompressImage(stream, this._env.WebRootPath + filePath); // compress and save
                                    }
                                    else
                                    {
                                        scaleImage.Save(this._env.WebRootPath + filePath);
                                    }
                                } catch
                                {
                                    // Image save alone existing method
                                    scaleImage.Save(this._env.WebRootPath + filePath);
                                }

                                if (stream != null)
                                {
                                    stream.Close();
                                }

                                scaleImage.Dispose();


                                //save in the database
                                OrderImage ordImage = new OrderImage()
                                {
                                    Order_Id = orderId,
                                    ImageType = fileExtension,
                                    File_Name = file.FileName,
                                    File_Path = filePath,
                                    Created_By = userId,
                                    Created_On = DateTime.Now.Date,
                                    Image_Url = _configuration["WebAPIUrl"] + filePath,
                                    Taken_With = Regex.Replace(taken_With, @"[^0-9a-zA-Z:,]+", " ")
                                };
                                if (dateTaken.HasValue) ordImage.Taken_Date = dateTaken;
                                var newObj = _orderImage.Add(ordImage);

                                /*if (scaleImage.HorizontalResolution == 72)
                                {
                                    CompressImageSizeClass.RotateFlipImage(this._env.WebRootPath + filePath, orientation);
                                }*/
                                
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
                //       return false;
                throw;
            }
        }

       
        [HttpPost, DisableRequestSizeLimit]
        [Route("rotateimage")]
        public ActionResult<bool> RotateImage(BaseModel request)
        {
            try
            {
                bool _result = false;
                var ordImage = _orderImage.GetSingle(x => x.Id == request.id);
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
        private string getPathAndFilename(string projectCode, string filename)
        {

            string mainPath = this._env.WebRootPath + "/projects/" + projectCode;
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return "/projects/" + projectCode + "/" + filename;
        }

    }
}