using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Helpers;
using System.IO;
using System.Net.Http.Headers;
using Dapper;
using static Avalia.Urdal.API.Models.PaginationWrapper;
using Avalia.Urdal.DTO;
using System.Diagnostics;
using Avalia.Urdal.API.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IDBRepository<Product> _dBRepository;
        private readonly IDBRepository<ProductAttachment> _productAttachmentRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IConfiguration _configuration;
        public ProductsController(IDBRepository<Product> dBRepository,
            IDBRepository<ProductAttachment> productAttachmentRepository,
            IDBRepository<ProductPriceHistory> productPriceHistoryRepository,
            ISyncForIntegrations syncForIntegrations,
            IConfiguration configuration)
        {
            _productPriceHistoryRepository = productPriceHistoryRepository;
            _configuration = configuration;
            _productAttachmentRepository = productAttachmentRepository;
            _dBRepository = dBRepository;
            _syncForIntegrations = syncForIntegrations;
        }

        [HttpGet]
        public ActionResult<List<Product>> Get()
        {
            return _dBRepository.GetAll().OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Product> Get(int id)
        {
            var obj = _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("check_is_product_number_available")]
        public bool checkProductNumberIsUsed(
            [FromServices] IPowerOfficeServices powerOfficeServices,
            string productnumber)
        {
            var _enabledIntegrations = _configuration.GetSection("EnabledIntegrations").Get<List<string>>();
            if(_enabledIntegrations != null && _enabledIntegrations.Contains(Integrations.POWEROFFICE))
            {
                var result = powerOfficeServices.checkProductNumberExist(productnumber);
                return result;
            }
            else
            {
                return true;//That's mean this company is not using PO and product number is available 
            }
        }

        [HttpGet]
        [Route("get_gastype_products")]
        public ActionResult<List<Product>> GetGasTypeProducts(
            [FromServices]IDBRepository<ProductType> productTypesRepository
            )
        {
            var productTypes = productTypesRepository.GetMultiple(x => x.GasType != null && (bool)x.GasType);
            var typeIds = productTypes.Select(x => x.Id).ToList();
            var products = _dBRepository.GetMultiple(x => x.TypeId != null && typeIds.Contains((int)x.TypeId)).ToList();
            return products;
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Product> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public ActionResult<PaginationResponse<ProductPaginationModel>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ProductPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@typeid", paginationRequest.TypeId);
            parameters.Add("@groupid", paginationRequest.GroupId);
            parameters.Add("@supplierid", paginationRequest.SupplierId);
            parameters.Add("@search", searchTerm);
            PaginationResponse<ProductPaginationModel> productsPaginationResult = new PaginationResponse<ProductPaginationModel>();
            productsPaginationResult.total = dBProcedureRepository.GetProductsPaginationCount(parameters);

            if (length < 0)
            {
                length = productsPaginationResult.total;
            }

            if (length == 0)
            {
                length = 1;//for safety
            }

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            productsPaginationResult.items = dBProcedureRepository.PaginateProducts(parameters);
            return productsPaginationResult;
        }

        [HttpPost]
        public ActionResult<Product> Post([FromServices] IProductServices productServices, 
            [FromServices] IAuthServices authServices, 
                                        Product obj)
        {
            // sync to integrations
            obj = _syncForIntegrations.On_ProductCreate(obj);
            var newObj = _dBRepository.Add(obj);
            // create price history
            productServices.HandlePriceHistoryUpdateOnProductUpdate(null, newObj, authServices.GetUserId());
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Product> Put([FromServices] IProductServices productServices,
            [FromServices] IAuthServices authServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetById(id);
            if (obj != null)
            {
                var oldObj = CommonHelper.Clone(obj);
                var newObj = _dBRepository.Update(obj, parameters);
                // updating price history
                productServices.HandlePriceHistoryUpdateOnProductUpdate(oldObj, newObj, authServices.GetUserId());
                //sync for integrations
                newObj = _syncForIntegrations.On_ProductUpdate(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetById(id);
            if (obj != null)
            {
                _syncForIntegrations.On_ProductDelete(obj);
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var products = _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (products != null && products.Count > 0)
                {
                    _syncForIntegrations.On_ProductDelete(products);

                    _productAttachmentRepository.GetMultiple(x => ids.ids.Contains(x.ProductId));
                    _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
                    return true;
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public ActionResult<string> Export([FromServices]IProductServices productServices,
            int? type_id, int? group_id)
        {
            var filePath = productServices.ExportProductsAsXlsx(type_id, group_id);
            return Path.GetFileName(filePath);
        }

      /*  [HttpPost]
        [Route("export_csv")]
        public ActionResult<string> ExportCSV([FromServices]IProductServices productServices,
            int? manufacturer_id, int? category_id)
        {
            var filePath = productServices.ExportProductsAsCsv(manufacturer_id, category_id);
            return Path.GetFileName(filePath);
        }*/

        [HttpPost]
        [Route("export_selected")]
        public ActionResult<string> Export([FromServices]IProductServices productServices,
            [FromBody] List<int> ids)
        {
            var filePath = productServices.ExportProductsAsXlsx(ids);
            return Path.GetFileName(filePath);
        }

        //[HttpPost]
        //[Route("export_selected_csv")]
        //public ActionResult<string> ExportCSV([FromServices]IProductServices productServices,
        //    [FromBody] List<int> ids)
        //{
        //    var filePath = productServices.ExportProductsAsCsv(ids);
        //    return Path.GetFileName(filePath);
        //}

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] IProductServices productServices)
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath();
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

                        productServices.ImportProducts(fullPath);
                    }
                }
            }
            return true;
        }

    }
}