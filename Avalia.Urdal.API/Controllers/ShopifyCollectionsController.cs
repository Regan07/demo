using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.BLL.Models;
using System.Net.Http.Headers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopifyCollectionsController : ControllerBase
    {
        private readonly IDBRepository<ShopifyCollection> _shopifyCollectionRepository;
        private readonly IShopifyProductServices _shopifyServices;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IAuthServices _authServices;
        public ShopifyCollectionsController(IDBRepository<ShopifyCollection> shopifyCollectionRepository,
            IShopifyProductServices shopifyServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            IAzureBlobServices azureBlobServices,
            IAuthServices authServices)
        {
            _shopifyCollectionRepository = shopifyCollectionRepository;
            _shopifyServices = shopifyServices;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _azureBlobServices = azureBlobServices;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<ShopifyCollection>>> Get()
        {
            var list = await _shopifyCollectionRepository.GetAll();
            return list.OrderBy(x => x.Title).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShopifyCollection>> Get(int id)
        {
            var obj = await _shopifyCollectionRepository.GetSingle(x => x.Id == id);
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ShopifyCollection> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload/{id}")]
        public async Task<ActionResult<bool>> Upload(int id)
        {
            var obj = await _shopifyCollectionRepository.GetById(id);
            if (obj == null)
            {
                return NotFound();
            }

            if (obj != null)
            {
                var files = Request.Form.Files;
                if (files != null && files.Any())
                {
                    for (int i = 0; i < files.Count; i++)
                    {
                        var file = files[i];
                        string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                        if (!Directory.Exists(storagePath))
                        {
                            Directory.CreateDirectory(storagePath);
                        }
                        if (file.Length > 0)
                        {
                            string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                            string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                            string fullPath = Path.Combine(storagePath, newFileName);
                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            if (ModuleImagesHelper.CheckImageIsNotCorrupted(fullPath))
                            {
                                if (!string.IsNullOrEmpty(obj.ImagePath))
                                {
                                    await _azureBlobServices.DeleteFile(obj.ImagePath);
                                }

                                obj.ImagePath = await _azureBlobServices.UploadFile(fullPath);

                                if (!string.IsNullOrEmpty(obj.ImagePath))
                                {
                                    await _shopifyCollectionRepository.Update(obj);

                                    await _shopifyServices.AddOrUpdateCollection(obj);
                                }
                            }
                            else
                            {
                                throw new Exception("uploaded image is corrupted...!");
                            }

                        }
                    }
                }
                else
                {
                    throw new Exception("No file found!");
                }
            }

            return true;
        }

        [HttpGet]
        [Route("download/{id}")]
        public async Task<string> Download(int id)//file name
        {
            var obj = await _shopifyCollectionRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj.ImagePath;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        public async Task<ActionResult<ShopifyCollection>> Post(ShopifyCollection obj)
        {
            var shopifyCollectionObj = await _shopifyServices.AddOrUpdateCollection(obj);
            if (shopifyCollectionObj != null)
            {
                obj.ShopifyId = shopifyCollectionObj.Id;
            }
            var newObj = await _shopifyCollectionRepository.Add(obj);

            await _shopifyServices.CheckIfProductsShouldBeSyncedToCollections(0, obj.ProductGroupId ?? 0, newObj.ShopifyId);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ShopifyCollection>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _shopifyCollectionRepository.GetSingle(x => x.Id == id);
            int oldProductGroupId = obj.ProductGroupId ?? 0;
            if (obj != null)
            {
                if (parameters != null && parameters.ContainsKey(nameof(ShopifyCollection.ImagePath).ToLower()))
                {
                    parameters.Remove(nameof(ShopifyCollection.ImagePath).ToLower());
                }
                var newObj = await _shopifyCollectionRepository.Update(obj, parameters);

                var shopifyCollectionObj = await _shopifyServices.AddOrUpdateCollection(newObj);
                if (shopifyCollectionObj != null && (newObj.ShopifyId == null || newObj.ShopifyId == 0))
                {
                    newObj.ShopifyId = shopifyCollectionObj.Id;
                    await _shopifyCollectionRepository.Update(newObj);
                }

                await _shopifyServices.CheckIfProductsShouldBeSyncedToCollections(oldProductGroupId, newObj.ProductGroupId ?? 0, newObj.ShopifyId);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("import_all_from_shopify")]
        public async Task<ActionResult<bool>> ImportAll()
        {
            await _shopifyServices.ImportAllShopifyCollections();
            return true;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _shopifyCollectionRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _shopifyCollectionRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("delete_image/{id}")]
        public async Task<ActionResult<bool>> DeleteImage(int id)
        {
            var obj = await _shopifyCollectionRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (!string.IsNullOrEmpty(obj.ImagePath))
                {
                    await _azureBlobServices.DeleteFile(obj.ImagePath);

                    obj.ImagePath = null;
                    await _shopifyCollectionRepository.Update(obj);
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _shopifyCollectionRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
