using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using LazZiya.ImageResize;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    //[Authorize]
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
        private int userId = 0;
        public OrdersImageController(IErrorTrackerService errorTrackerService, IDBRepository<OrderImage> orderImage, IAuthServices authServices
            , IHostingEnvironment env, IConfiguration configuration)
        {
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

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<OrderImage> pDOData, PDOQuery query)//, Query query
        {
            try
            {
                var result = pDOData.Run(query);
                return result;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at Query ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpPost]
        public ActionResult<OrderImage> Post(OrderImage obj)
        {
            try
            {
                obj.Created_By = userId;
                obj.Created_On = DateTime.Now;
                var newObj = _orderImage.Add(obj);
                return newObj;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at POST ", ErrorPriority.Severe);
                throw;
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
                    ordImages.File_Path = obj.File_Path;
                    ordImages.Image_Url = obj.Image_Url;
                    ordImages.ImageType = obj.ImageType;
                    ordImages.Created_By = obj.Created_By;
                    ordImages.Created_On = obj.Created_On;
                    var newObj = _orderImage.Update(ordImages);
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
                _errorTrackerService.LogError(ex, this.GetType().Name + " at Delete ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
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
        }
        [HttpPost, DisableRequestSizeLimit]
        [Route("upload")]
        public ActionResult<bool> Upload() {
            try
            {
                bool _result = false;
                var files = Request.Form.Files;
               
                string filename = Request.Form["file_name"];
              
                OrderImage ordImage = new OrderImage();
                ordImage.Order_Id = Convert.ToInt32(Request.Form["order_id"]);
                if (files != null && files.Count > 0)
                {
                        var file = files[0];
                        string fileExtension = Path.GetExtension(file.FileName);
                   
                        ordImage.ImageType = fileExtension;
                        ordImage.File_Name = filename;
                        string filePath = this.GetPathAndFilename(ordImage.Order_Id.ToString(), DateTime.Now.ToString("yyyyMMddHHmmssfff") + fileExtension);
                        using (var stream = file.OpenReadStream())
                        {
                            try
                            {
                                var scaleImage = Image.FromStream(stream);
                                //returns Image file
                                var img = scaleImage.ScaleByHeight(scaleImage.Height); 
                                img.SaveAs(this._env.WebRootPath + filePath);
                                ordImage.File_Path = filePath;
                                ordImage.Image_Url = _configuration["WebAPIUrl"] + filePath;
                            //save in the database
                            ordImage.Created_By = userId;
                            ordImage.Created_On = DateTime.Now;
                            var newObj = _orderImage.Add(ordImage);
                            _result = true;
                        }
                            catch (Exception ex)
                            {

                            _result= false;
                            }
                        }
                    }
                
                return _result;

            }
            catch (Exception)
            {
         //       return false;
                throw;
            }
        }
        [HttpPost, DisableRequestSizeLimit]
        [Route("uploadbase64")]
        public ActionResult<bool> UploadImageBase64(Base64Image request)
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
        }
        [HttpPost, DisableRequestSizeLimit]
        [Route("RotateImage")]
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
                        scaleImage.SaveAs(this._env.WebRootPath + ordImage.File_Path);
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