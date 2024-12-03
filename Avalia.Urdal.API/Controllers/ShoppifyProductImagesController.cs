using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppifyProductImagesController : Controller
    {
        private readonly IDBRepository<ShopifyProductImage> _commonManipulations;
        public ShoppifyProductImagesController(IDBRepository<ShopifyProductImage> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpPost]
        public async Task<ActionResult<ShopifyProductImage>> Post(
            [FromServices] IDBRepository<Product> productRepo,
            [FromServices] IShopifyProductServices shopifyServices,
            [FromServices] IAuthServices authServices,
            [FromServices] ISharePointGraphServices sharePointServices,
            ShopifyProductImage obj)
        {
            if (obj.ProductId > 0)
            {
                var productObj = await productRepo.GetById(obj.ProductId);
                if (productObj != null)
                {
                    if (productObj.ShopifyId == null || productObj.ShopifyId == 0)
                    {
                        throw new Exception("Product not synced to shoppify");
                    }

                    var record = await _commonManipulations.GetSingle(x => obj.SharePointId == x.SharePointId);

                    bool isMainThumbnailChanged = true;

                    if (record != null)
                    {
                        if (record.IsMainThumbnail != obj.IsMainThumbnail && obj.IsMainThumbnail == true)
                        {
                            isMainThumbnailChanged = true;
                        }

                        record.Id = record.Id;
                        record.SyncToShoppify = obj.SyncToShoppify;
                        record.IsMainThumbnail = obj.IsMainThumbnail;
                        record = await _commonManipulations.Update(record);
                    }
                    else
                    {
                        if (obj.IsMainThumbnail == true)
                        {
                            isMainThumbnailChanged = true;
                        }
                        record = await _commonManipulations.Add(obj);
                    }

                    var userId = authServices.GetUserId();

                    if (record.SyncToShoppify == true)
                    {
                        if (!string.IsNullOrEmpty(record.SharePointId))
                        {
                            if (record.ShopifyId == 0)
                            {
                                var documentPath = await sharePointServices.DownloadFile(record.SharePointId);
                                if (!string.IsNullOrEmpty(documentPath) && System.IO.File.Exists(documentPath))
                                {
                                    var shoppifyProductImage = await shopifyServices.AddProductImage(productObj.ShopifyId ?? 0, documentPath);
                                    // update the existing record                                
                                    if (shoppifyProductImage != null && shoppifyProductImage.Id > 0)
                                    {
                                        record.ShopifyId = shoppifyProductImage.Id ?? 0;
                                        await _commonManipulations.Update(record);
                                    }
                                }
                            }
                            else
                            {
                                // don't need to do anything
                            }
                        }
                    }
                    else
                    {
                        if (record.ShopifyId > 0)
                        {
                            // delete the existing
                            await shopifyServices.DeleteProductImage(productObj.ShopifyId ?? 0, record.ShopifyId);
                        }
                    }

                    // updating the image as first
                    if (isMainThumbnailChanged && record.IsMainThumbnail == true)
                    {
                        var productImages = await _commonManipulations.GetMultiple(x => x.ProductId == productObj.Id);
                        if (productImages != null && productImages.Any())
                        {
                            foreach (var image in productImages)
                            {
                                if (image.Id == record.Id)
                                {
                                    image.IsMainThumbnail = true;
                                }
                                else
                                {
                                    image.IsMainThumbnail = false;
                                }

                                await _commonManipulations.Update(image);
                            }
                        }

                        await shopifyServices.SetImageAsProductsFirstImage(productObj.ShopifyId ?? 0, record.ShopifyId);
                    }

                    return record;
                }
            }

            return null;

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
