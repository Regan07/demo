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

                /*try
                {
                    string src = @"C:\Users\ProcessDrive\Downloads\pexels-pixabay-235986.jpg"; //source image location
                    string outDir = @"C:\Temp\result.png";

                    Compressimage(src, outDir);  //main progress to compress image

                } catch { }*/

                return result;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at GetOrderImages ", ErrorPriority.Severe);
                throw;
            }

        }

        public static void Compressimage(string source, string targetPath)
        {
            try
            {
                Stream sourcePath = new FileStream(source, FileMode.OpenOrCreate);
                using (var image = Image.FromStream(sourcePath))
                {
                    float maxHeight = 900;
                    float maxWidth = 900;
                    int newWidth;
                    int newHeight;
                    string extension;
                    Bitmap originalBMP = new Bitmap(sourcePath);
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
                    extension = Path.GetExtension(targetPath);
                    if (new List<string> { ".png", ".gif", ".jpg" }.Contains(extension))
                    {
                        imgGraph.SmoothingMode = SmoothingMode.AntiAlias;
                        imgGraph.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        imgGraph.DrawImage(originalBMP, 0, 0, newWidth, newHeight);

                        if (extension == ".jpg")
                        {
                            ImageCodecInfo jpgEncoder = GetEncoder(ImageFormat.Jpeg);
                            System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
                            EncoderParameters myEncoderParameters = new EncoderParameters(1);
                            EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, 50); // 50 - compression level, level 0 - 100
                            myEncoderParameters.Param[0] = myEncoderParameter;
                            bitMAP1.Save(targetPath, jpgEncoder, myEncoderParameters);
                        } else
                        {
                            bitMAP1.Save(targetPath, image.RawFormat);
                        }

                        bitMAP1.Dispose();
                        imgGraph.Dispose();
                        originalBMP.Dispose();
                    }
                }

            }
            catch (Exception)
            {
                throw;

            }
        }

        public static ImageCodecInfo GetEncoder(ImageFormat format)
        {

            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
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
        /*
      [HttpPost]
      [Route("query")]
      public ActionResult<dynamic> Query(
        [FromServices] ITenantProvider tenantProvider,
        [FromServices] IPDOData<OrderImage> pDOData, PDOQuery query)//, Query query
      {
          try
          {
              var result = pDOData.Run(tenantProvider.GetDBName(), query);
              return result;
          }
          catch (Exception ex)
          {
              _errorTrackerService.LogError(ex, this.GetType().Name + " at Query ", ErrorPriority.Severe);
              throw;
          }
      }

      [HttpPost]
      //Not in use
      private ActionResult<OrderImage> Post(OrderImage obj)
      {
          try
          {
              obj.Created_By = userId;
              obj.Created_On = DateTime.Now.Date;
              var newObj = _orderImage.Add(obj);
              return newObj;
          }
          catch (Exception ex)
          {
              _errorTrackerService.LogError(ex, this.GetType().Name + " at POST ", ErrorPriority.Severe);
              throw;
          }
      }
      */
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

                string filename = Request.Form["file_name"];

                OrderImage ordImage = new OrderImage();
                ordImage.Order_Id = Convert.ToInt32(Request.Form["order_id"]);
                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);

                        ordImage.ImageType = fileExtension;
                        ordImage.File_Name = filename;
                        string filePath = this.GetPathAndFilename(ordImage.Order_Id.ToString(), DateTime.Now.ToString("yyyyMMddHHmmssfff") + fileExtension);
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
                                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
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
                                    catch
                                    {
                                    }
                                }
                                ordImage.Taken_With = Regex.Replace(taken_With, @"[^0-9a-zA-Z:,]+", " ");

                                //returns CompressImageSize
                                // CompressImageSizeClass.CompressImageSize(0.6, stream, this._env.WebRootPath + filePath);
                                scaleImage.Save(this._env.WebRootPath + filePath);
                                ordImage.File_Path = filePath;
                                ordImage.Image_Url = _configuration["WebAPIUrl"] + filePath;

                                //save in the database
                                if (dateTaken.HasValue)
                                {
                                    ordImage.Taken_Date = dateTaken;
                                    // Do something with dt.Value
                                }

                                ordImage.Created_By = userId;
                                ordImage.Created_On = DateTime.Now.Date;
                                var newObj = _orderImage.Add(ordImage);

                                if (scaleImage.HorizontalResolution == 72)
                                {
                                    CompressImageSizeClass.RotateFlipImage(this._env.WebRootPath + filePath, orientation);
                                }
                                if (stream != null)
                                {
                                    // stream.Flush();
                                    stream.Close();
                                }

                                scaleImage.Dispose();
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

        /*[HttpPost, DisableRequestSizeLimit]
        [Route("uploadbase64")]
        //this function is not more in the use
        private ActionResult<bool> UploadImageBase64(Base64Image request)
        {
            try
            {
                bool _result = false;
                var ordImage = _orderImage.GetSingle(x => x.Id == request.id);
                if (ordImage != null)
                {
                   
                    byte[] bytes = Convert.FromBase64String(request.stringBase64);
                    Image scaleImage;
                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        scaleImage = Image.FromStream(ms);
                        PropertyItem[] propItems = scaleImage.PropertyItems;
                        // Convert the value of the second property to a string, and display
                        // it.
                        System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                        //foreach (var item in propItems)
                        //{
                        //    if (DateTime.TryParse(encoding.GetString(item.Value), out DateTime Temp) == true)
                        //    {
                        //        string _date = encoding.GetString(item.Value);
                        //    }
                        //    else
                        //    {
                        //        string manufacturer = encoding.GetString(item.Value);
                        //    }
                            
                        //}

                        if (propItems.Count() >= 1)
                        {
                            string manufacturer = encoding.GetString(propItems[1].Value);
                            //PropertyItem propItem = scaleImage.GetPropertyItem(36867);
                            //string dateTaken = Encoding.UTF8.GetString(propItem.Value);
                            //var _data = DateTime.ParseExact(dateTaken.Trim('\0'), "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture);
                        }
                        if (propItems.Count() >= 7)
                        {
                            string date = encoding.GetString(propItems[7].Value);
                            try
                            {
                                var _data = DateTime.ParseExact(date.Trim('\0'), "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture);
                            }
                            catch 
                            {
                            }
                           
                        }

                        scaleImage.RotateFlip(RotateFlipType.Rotate90FlipXY);
                        var img = scaleImage.ScaleByHeight(scaleImage.Height);
                        img.SaveAs(this._env.WebRootPath + ordImage.File_Path);
                        //if (string.IsNullOrEmpty(ordImage.File_Path))
                        //{
                        //    string fileNewName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".png" ;
                        //    string filePath = this.GetPathAndFilename(ordImage.Order_Id.ToString(), fileNewName);
                        //    img.SaveAs(this._env.WebRootPath + filePath);
                        //}
                        //else
                        //{
                        //    img.SaveAs(this._env.WebRootPath + ordImage.File_Path);
                        //}
                        _result = true;
                    }

                }

                return _result;

            }
            catch (Exception)
            {
                //       return false;
                throw;
            }
        }*/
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
        private string GetPathAndFilename(string projectCode, string filename)
        {

            string _mainPath = this._env.WebRootPath + "/projects/" + projectCode;
            if (!Directory.Exists(_mainPath))
            {
                Directory.CreateDirectory(_mainPath);
            }
            return "/projects/" + projectCode + "/" + filename;
        }

    }
}