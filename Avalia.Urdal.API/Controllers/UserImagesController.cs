//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Net.Http.Headers;
//using System.Threading.Tasks;
//using Avalia.Urdal.API.Filters;
//using Avalia.Urdal.API.Helpers;
//using Avalia.Urdal.API.Models;
//using Avalia.Urdal.DAL.Interfaces;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Avalia.Urdal.DAL.Models;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace Avalia.Urdal.API.Controllers
//{
//    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
//    [ServiceFilter(typeof(WebVersionCheckingFilter))]
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserImagesController : ControllerBase
//    {
//        private readonly IDBRepository<UserImage> _commonManipulations;

//        public UserImagesController(IDBRepository<UserImage> commonManipulations)
//        {
//            _commonManipulations = commonManipulations;
//        }

//        [HttpGet("{id}")]
//        public async Task<ActionResult<UserImage>> Get(int id)
//        {
//            var obj = await _commonManipulations.GetById(id);
//            if (obj != null)
//            {
//                return obj;
//            }
//            else
//            {
//                return NotFound();
//            }
//        }
//        [HttpGet]
//        [Route("get_by_User/{id}")]
//        public async Task<ActionResult<UserImage>> GetByUser(int id)
//        {
//            var obj = await _commonManipulations.GetById(id);
//            if (obj != null)
//            {
//                return obj;
//            }
//            else
//            {
//                return null;
//            }
//        }

//        [HttpGet]
//        [Route("download/{id}")]
//        public async Task<IActionResult> Download(int id)//file name
//        {
//            var obj = await _commonManipulations.GetById(id);
//            if (obj != null)
//            {
//                string webRootPath = _hostingEnvironment.WebRootPath;
//                string fullPath = Path.Combine(webRootPath, obj.FilePath);
//                if (!System.IO.File.Exists(fullPath))
//                {
//                    return Content("File not exists!");
//                }

//                var memory = new MemoryStream();
//                using (var stream = new FileStream(fullPath, FileMode.Open))
//                {
//                    await stream.CopyToAsync(memory);
//                }
//                memory.Position = 0;
//                string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(fullPath));
//                return File(memory, mimeType, Path.GetFileName(fullPath));
//            }
//            else
//            {
//                return NotFound();
//            }
//        }

//        [HttpPost, DisableRequestSizeLimit]
//        [Route("upload/{id}")]
//        public async Task<ActionResult<UserImage>> Upload(int id)//part id
//        {
//            string filePath = null;
//            var files = Request.Form.Files;
//            if (files != null && files.Count > 0)
//            {
//                var file = files[0];
//                string folderName = "Images";
//                string webRootPath = _hostingEnvironment.WebRootPath;
//                string newPath = Path.Combine(webRootPath, folderName);
//                if (!Directory.Exists(newPath))
//                {
//                    Directory.CreateDirectory(newPath);
//                }
//                if (file.Length > 0)
//                {
//                    string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
//                    string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
//                    string fullPath = Path.Combine(newPath, newFileName);
//                    using (var stream = new FileStream(fullPath, FileMode.Create))
//                    {
//                        await file.CopyToAsync(stream);
//                    }
//                    filePath = $"{folderName}/{newFileName}";
//                }
//            }
//            var existingObj = await _commonManipulations.GetById(id);
//            if(existingObj == null)
//            {
//                UserImage partImage = new UserImage();
//                partImage.UserId = id;
//                partImage.FilePath = filePath;
//                return await _commonManipulations.Add(partImage);
//            }
//            else
//            {
//                existingObj.FilePath = filePath;
//                return await _commonManipulations.Update(existingObj, new Dictionary<string, object>());
//            }
//        }

//        [HttpDelete("{id}")]
//        public async Task<ActionResult<bool>> Delete(int id)
//        {
//            var obj = await _commonManipulations.GetById(id);
//            if (obj != null)
//            {
//                string webRootPath = _hostingEnvironment.WebRootPath;
//                string fullPath = Path.Combine(webRootPath, obj.FilePath);
//                if (System.IO.File.Exists(fullPath))
//                {
//                    System.IO.File.Delete(fullPath);
//                }
//                return await _commonManipulations.Delete(obj);
//            }
//            else
//            {
//                return NotFound();
//            }
//        }

//        [HttpDelete("delete_multiple")]
//        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
//        {
//            if (ids != null && ids.ids != null)
//            {
//                foreach (var id in ids.ids)
//                {
//                    var obj = await _commonManipulations.GetById(id);
//                    if (obj != null)
//                    {
//                        string webRootPath = _hostingEnvironment.WebRootPath;
//                        string fullPath = Path.Combine(webRootPath, obj.FilePath);
//                        if (System.IO.File.Exists(fullPath))
//                        {
//                            System.IO.File.Delete(fullPath);
//                        }
//                        return await _commonManipulations.Delete(obj);
//                    }
//                }
//            }
//            return true;
//        }
//    }
//}