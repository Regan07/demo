using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using System.IO;
using System;
using System.Net.Http.Headers;
using OfficeOpenXml;
using System.Linq;
using Avalia.Urdal.DTO.Projections;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using Avalia.Urdal.DAL;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionProductsController : ControllerBase
    {
        private readonly IDBRepository<ProductionProduct> _commonManipulations;
        private readonly IDBRepository<Product> _productRepo;
        private readonly IDBRepository<ProductWorkFlow> _workFlowRepo;
        private readonly IAuthServices _authServices;

        public ProductionProductsController(IDBRepository<ProductionProduct> commonManipulations,
                                            IDBRepository<Product> productRepo,
                                            IDBRepository<ProductWorkFlow> workFlowRepo,
                                            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _productRepo = productRepo;
            _workFlowRepo = workFlowRepo;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductionProduct>> GetAsync()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_order/{id}")]
        public async Task<IEnumerable<ProductionProduct>> GetByOrderAsync(int id)//Order Id
        {
            var orderItems = await _commonManipulations.GetMultiple(x => x.Order_Id == id);
            return orderItems;
        }

        [HttpGet]
        [Route("get_defect_comments/{id}/{productId}")]
        public async Task<ActionResult<ProductionProduct>> GetDefectCommentsAsync(int id, int productId)
        {
            var orderItem = await _commonManipulations.GetSingle(x => x.Order_Id == id && x.Product_Id == productId);
            return orderItem;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionProduct>> GetAsync(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
        [Route("get_stock_availability/{order_id}")]
        public async Task<ActionResult<List<StockAvailabilityModel>>> GetStockAvailableAsync(
            [FromServices] IProductionOrderServices productionOrderServices,
            int order_id)
        {
            return await productionOrderServices.GetStockAvailabilities(order_id);
        }

        [HttpPost]
        public async Task<ActionResult<ProductionProduct>> Post(
            [FromServices] IDBRepository<Product> productReop,
            [FromServices] IDBRepository<ProductWorkFlow> _workFlowRepo,
            ProductionProduct obj)
        {
            if (obj.Id == 0)
            {
                obj = await updateWorflowRefInProductionProduct(obj);

                obj.CreatedOn = DateTime.Now;

                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
            else
            {
                var getObj = await _commonManipulations.GetById(obj.Id);
                if (getObj != null)
                {
                    obj.ImportedBatchNumber = getObj.ImportedBatchNumber;
                    var newObj = await _commonManipulations.Update(obj, new Dictionary<string, object>());
                    return newObj;
                }
                return null;
            }

        }

        private async Task<ProductionProduct> updateWorflowRefInProductionProduct(ProductionProduct productionProduct)
        {
            string states = string.Empty;
            var productObj = await _productRepo.GetSingle(x => x.Id == productionProduct.Product_Id);
            if (productObj != null && productObj.Workflow_Id != null)
            {
                var wfObj = await _workFlowRepo.GetSingle(x => x.Id == productObj.Workflow_Id);
                if (wfObj != null)
                {
                    productionProduct.Workflow_Id = wfObj.Id;
                    if (!string.IsNullOrEmpty(wfObj.States))
                    {
                        productionProduct.WorkflowStates = wfObj.States;
                    }
                }
            }

            return productionProduct;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<ProductionProduct>>> BulkSaveAsync(int id, ProductionProductBulkSave objs)
        {
            List<ProductionProduct> result = new List<ProductionProduct>();
            if (objs != null && objs.Items != null)
            {
                foreach (var item in objs.Items)
                {
                    if (item.Id == 0)
                    {
                        var obj = CommonHelper.Clone(item);

                        obj.Order_Id = id;

                        obj = await updateWorflowRefInProductionProduct(item);

                        obj.CreatedOn = DateTime.Now;

                        var newObj = await _commonManipulations.Add(obj);
                        result.Add(newObj);
                    }
                    else
                    {
                        var updatedObj = await _commonManipulations.Update(item, new Dictionary<string, object>());
                        result.Add(updatedObj);
                    }
                }
            }

            return result;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel/{order_id}")]
        public async Task<ActionResult<bool>> ImportExcel(
            [FromServices] IDBRepository<ProductionOrder> productionOrderRepo,
            int order_id)
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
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
                        var orderObj = productionOrderRepo.GetById(order_id);

                        if (orderObj == null)
                        {
                            return NotFound();
                        }

                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        var importedProducts = ExtractDataFromXlsx(fullPath);
                        await importProductionProducts(importedProducts, order_id);

                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return true;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_text/{order_id}")]
        public async Task<ActionResult<bool>> ImportText([FromServices] IDBRepository<ProductionOrder> productionOrderRepo,
                                                        [FromBody] ProductionProductImportFromText model,
                                                        int order_id)
        {
            var orderObj = productionOrderRepo.GetById(order_id);

            if (orderObj == null)
            {
                return NotFound();
            }

            var importedProducts = ExtractDataFromText(model.Content);
            await importProductionProducts(importedProducts, order_id);
            
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(int id)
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

        private List<ProductionProductViewModel> ExtractDataFromText(string content)
        {
            List<ProductionProductViewModel> models = new List<ProductionProductViewModel>();

            if (!string.IsNullOrEmpty(content))
            {
                // Splitting lines by newline character
                string[] lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                // Printing records and columns
                for (int i = 0; i < lines.Length; i++)
                {
                    ProductionProductViewModel model = new ProductionProductViewModel();
                    string[] columns = lines[i].Split('\t');
                    if (columns.Length >= 3 && columns.Length <= 4)
                    {
                        model.Product_Number = columns[0];
                        model.Description = columns[1];
                        model.Quantity = columns.Length >= 3 ? CommonHelper.ParseStringToDecimal(columns[2]) : 0;
                        model.ImportedBatchNumber = columns.Length == 4 ? columns[3] : null;
                        models.Add(model);
                    }
                }
            }

            return models;
        }


        private List<ProductionProductViewModel> ExtractDataFromXlsx(string filePath)
        {
            List<ProductionProductViewModel> models = new List<ProductionProductViewModel>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 0;//start from the 2nd row

                while (read)
                {
                    row++;
                    var productNumber = cells[$"A{row}"].Text;
                    if (!string.IsNullOrEmpty(productNumber))
                    {
                        ProductionProductViewModel model = new ProductionProductViewModel();
                        {
                            model.Product_Number = cells[$"A{row}"].Text;
                        }
                        {
                            model.Description = cells[$"B{row}"].Text;
                        }
                        {
                            model.Quantity = CommonHelper.ParseStringToDecimal(cells[$"C{row}"].Text);
                        }
                        {
                            model.ImportedBatchNumber = cells[$"D{row}"].Text;
                        }

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return models;
        }

        private async Task importProductionProducts(List<ProductionProductViewModel> importResults, int order_id)
        {
            var existingObjs = await _commonManipulations.GetAll();
            var allProducts = await _productRepo.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            foreach (var item in importResults)
            {
                try
                {
                    var obj = CommonHelper.Clone(item);

                    var productObj = allProducts.FirstOrDefault(x => !string.IsNullOrEmpty(x.Number) && x.Number.ToLower().Trim() == item.Product_Number.ToLower().Trim());

                    if (productObj != null)
                    {
                        // var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);

                        // if (existingObj == null) 
                            
                        var productionProduct = new ProductionProduct()
                        {
                            Product_Id = productObj.Id,
                            Quantity = obj.Quantity,
                            Description = obj.Description,
                            Order_Id = order_id,
                            ImportedBatchNumber = obj.ImportedBatchNumber
                        };


                        if (productionProduct.Id == 0)
                        {
                            productionProduct = await updateWorflowRefInProductionProduct(productionProduct);

                            productionProduct.CreatedOn = DateTime.Now;

                            productionProduct = await _commonManipulations.Add(productionProduct);
                        }
                        else
                        {
                            productionProduct = await _commonManipulations.Update(productionProduct);
                        }

                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }
    }
}
