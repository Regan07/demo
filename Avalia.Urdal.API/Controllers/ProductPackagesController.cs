using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Production;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductPackagesController : ControllerBase
    {
        private readonly IDBRepository<ProductPackage> _dBRepository;
        private readonly IDBRepository<Product> _productsManipulation;
        public ProductPackagesController(IDBRepository<ProductPackage> dBRepository,
            IDBRepository<Product> productsManipulation)
        {
            _dBRepository = dBRepository;
            _productsManipulation = productsManipulation;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductPackage>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductPackage>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
            [FromServices] IPDOData<ProductPackage> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductPackage>> Post(ProductPackage obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductPackage>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("get_contents_of_nested/{id}")]
        public async Task<ActionResult<List<NestedPackageView>>> GetPackageProducts(int id,
            [FromServices] IDBRepository<Customer> customerRepo)
        {
            List<NestedPackageView> listOfProducts = new List<NestedPackageView>();
            var objs = await _dBRepository.GetAll();
            var products = await _productsManipulation.GetAllWithProjection<DTO_ProductSimplifiedModelWithIsPackage>();
            var customers = await customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
            int paddingIndex = 1;
            NestedPackaeges(listOfProducts, customers, products.ToList(), objs.ToList(), id, paddingIndex, true);
            return listOfProducts;
        }

        private void NestedPackaeges(List<NestedPackageView> listOfProducts, IEnumerable<DTO_CustomerSimplifiedModel> customers, List<DTO_ProductSimplifiedModelWithIsPackage> products,
            List<ProductPackage> productPackage, int packageId, int paddingIndex, bool isMain)
        {
            var contents = productPackage.Where(x => x.PackageId == packageId).ToList();
            var isSameContent = true;
            for (int i = 0; i < contents.Count; i++)
            {
                NestedPackageView product = new NestedPackageView();
                var getProduct = products.FirstOrDefault(x => x.Id == contents[i].ProductId);
                if (getProduct != null)
                {
                    if (!isMain && i == 0 && isSameContent)
                    {
                        paddingIndex = paddingIndex + 2;
                    }
                    else
                    {
                        isSameContent = false;
                    }

                    product.ProductNumber = getProduct.Number;
                    product.ProductName = getProduct.Name;
                    product.ProductId = getProduct.Id;
                    product.UnitCost = contents[i].UnitCost;
                    product.SalesPrice = contents[i].SalesPrice;
                    product.Qty = contents[i].Qty;
                    product.Comments = contents[i].Comments;
                    product.PaddingIndex = paddingIndex;
                    var customerObj = customers.FirstOrDefault(x => x.Id == contents[i].SupplierId);
                    if (customerObj != null)
                    {
                        product.SupplierName = customerObj.Name;
                    }

                    listOfProducts.Add(product);
                    if (getProduct.IsPackage)
                    {
                        NestedPackaeges(listOfProducts, customers, products, productPackage, contents[i].ProductId, paddingIndex, false);
                    }
                }
            }
        }

        [HttpGet("get_package_products/{id}/{supplierId}")]
        public async Task<ActionResult<List<PackageProduct>>> GetPackageProducts(int id, int supplierId, int warehouseId,
            int warehouseOrderId,
            [FromServices] IDBRepository<ProductSupplier> productSuppliers,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkflowRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
            [FromServices] IDBRepository<UnitMatrix> unitMatrixRepository,
            [FromServices] IDBRepository<CurrencyList> currencyList,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepository,
            [FromServices] IDBRepository<Currency> currenciesRepository,
            [FromServices] IDBRepository<WarehouseOrder> warehouseOrdersRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] ICurrencyServices currencyServices,
            [FromServices] IMapper mapper)
        {
            List<PackageProduct> listOfProducts = new List<PackageProduct>();
            var objsEnum = await _dBRepository.GetMultiple(x => x.PackageId == id);
            var objs = objsEnum.ToList();

            IEnumerable<int> productIds = objs.Select(x => x.ProductId);
            if (productIds == null) productIds = new List<int>();

            var products = await _productsManipulation.GetMultiple(x => productIds.Contains(x.Id));

            var unitMatrixes = await unitMatrixRepository.GetMultiple(x => x.ProductId != null && x.ProductId != 0 && productIds.Contains((int)x.ProductId));

            var productUnits = await productUnitsRepository.GetAll();

            var productSuppliersObj = await productSuppliers.GetAll();
            var currencyListsObj = await currencyList.GetAll();
            var allWorkflows = await productWorkflowRepository.GetAll();

            var productDefaultWarehouses = await productWarehouseLocationRepository.GetMultiple(x => x.WarehouseId == warehouseId && productIds.Contains(x.ProductId));
            var productUnitMatrices = await unitMatrixRepository.GetMultiple(x => productIds.Contains(x.ProductId ?? 0));
            var listOfCurrencies = await currenciesRepository.GetAll();

            int supplierCurrencyId = 0;
            if (warehouseOrderId != 0)
            {
                var warehouseObj = await warehouseOrdersRepository.GetById(warehouseOrderId);
                if (warehouseObj != null && warehouseObj.CurrencyId != null && warehouseObj.CurrencyId != 0)
                {
                    supplierCurrencyId = (int)warehouseObj.CurrencyId;
                }
            }
            if (supplierCurrencyId == 0)
            {
                //if the supplier currency id is still empty, then take from the supplier
                var supplierObj = await customerRepository.GetById(supplierId);
                if (supplierObj != null && supplierObj.CurrencyId != null && supplierObj.CurrencyId != 0)
                {
                    supplierCurrencyId = (int)supplierObj.CurrencyId;
                }
            }
            if (supplierCurrencyId == 0)
            {
                //if supplier currency is still emptpy, then take the default currency of the tenant
                var defaultCurrencyName = await currencyServices.GetDefaultCurrency();
                var defaultCurrencyObj = currencyListsObj.FirstOrDefault(x => x.Name.ToLower() == defaultCurrencyName.ToLower());
                if (defaultCurrencyObj != null)
                {
                    supplierCurrencyId = defaultCurrencyObj.Id;
                }
            }

            for (int i = 0; i < objs.Count; i++)
            {
                PackageProduct product = new PackageProduct();
                var getProduct = products.FirstOrDefault(x => x.Id == objs[i].ProductId);

                if (getProduct != null)
                {
                    var productSerialize = JsonConvert.SerializeObject(getProduct);
                    ProductWithWorkflowWIN productObj = JsonConvert.DeserializeObject<ProductWithWorkflowWIN>(productSerialize);

                    var isGenerateWIN = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);
                    if (isGenerateWIN != null && isGenerateWIN.Is_Generate_WIN != null && (bool)isGenerateWIN.Is_Generate_WIN)
                    {
                        productObj.ProductWorkflow_Is_Generate_Win = true;
                    } else
                    {
                        productObj.ProductWorkflow_Is_Generate_Win = false;
                    }
                    product.Product = productObj;

                    product.UnitMatrices = new List<UnitMatrixViewModel>();

                    var productUnitMatrixes = unitMatrixes.Where(x => x.ProductId == getProduct.Id);
                    if(productUnitMatrixes != null && productUnitMatrixes.Any())
                    {
                        foreach (var item in productUnitMatrixes)
                        {
                            var matrixViewModel = mapper.Map<UnitMatrixViewModel>(item);
                            var productUnitObj = productUnits.FirstOrDefault(x => x.Id == matrixViewModel.UnitId);
                            if(productUnitObj != null)
                            {
                                matrixViewModel.ProductUnit_Name = productUnitObj.Name;
                            }
                            product.UnitMatrices.Add(matrixViewModel);
                        }
                    }

                    var getSupplier = productSuppliersObj.FirstOrDefault(x => x.ProductId == getProduct.Id && x.SupplierId == supplierId);
                    if (getSupplier != null)
                    {
                        product.CostPriceNok = getSupplier.RealCostNOK ?? 0;
                        product.ProductCostPriceNOK = getSupplier.RealCostNOK ?? 0;
                        var unitObj = product.UnitMatrices.FirstOrDefault(x => x.ProductId == productObj.Id && x.IsSupplier == true);
                        if (unitObj != null)
                        {
                            decimal qty = unitObj.Qty ?? 1;
                            // productObj.MinQty = unitObj.MinQty;
                            // productObj.OrderQty = unitObj.OrderQty;
                            var defaultWarehouseLocation = productDefaultWarehouses.FirstOrDefault(x => x.ProductId == getProduct.Id && unitObj.UnitId == x.UnitId);
                            if (defaultWarehouseLocation != null)
                            {
                                productObj.OrderQty = defaultWarehouseLocation.OrderQty;
                                productObj.MinQty = defaultWarehouseLocation.MinQty;
                            }

                            productObj.UnitId = unitObj.UnitId;
                            productObj.UnitQty = unitObj.Qty;
                            productObj.UnitMatrixId = unitObj.Id;

                            product.CostPriceNok = product.CostPriceNok / qty;
                            product.SupplierDiscount = product.CostPriceNok;
                        }

                        //if the product's currency is different then do the conversion
                        decimal supplierOrderExchangeRate = 0;
                        {
                            var currencies = listOfCurrencies.Where(x => x.CurrencyId == supplierCurrencyId);
                            var currencyListValues = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                            var currencyExchangeRate = currencyListValues.Find(x => x.ValidFrom <= DateTime.Today);
                            if (currencyExchangeRate != null)
                            {
                                supplierOrderExchangeRate = currencyExchangeRate.ExchangeRate;
                            }
                        }

                    
                        if (getSupplier.CurrencyId != null && getSupplier.CurrencyId != 0 && supplierCurrencyId != getSupplier.CurrencyId)
                        {
                            if (supplierOrderExchangeRate == 0)
                            {
                                supplierOrderExchangeRate = 1;
                            }

                            var netPrice = product.CostPriceNok;
                            netPrice /= supplierOrderExchangeRate;

                            netPrice = Math.Round(netPrice, 2, MidpointRounding.AwayFromZero);
                            product.SupplierDiscount = netPrice;
                        }
                        product.SupplierOrderCurrencyExchangeRate = supplierOrderExchangeRate;


                    
                    
                        product.SupplierId = getSupplier.SupplierId;
                        product.IsMainSupplier = getSupplier.IsMain;
                        var getSupplierCurrency = currencyListsObj.FirstOrDefault(x => x.Id == getSupplier.CurrencyId);
                        if (getSupplierCurrency != null)
                        {
                            product.SupplierCurrency = getSupplierCurrency.Name;
                        }
                        product.SupplierCurrencyId = getSupplier.CurrencyId;

                        listOfProducts.Add(product);
                    }
                }
            }

            return listOfProducts;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<bool>> BulkUpdate(
            [FromServices] IDBRepository<Product> productsRepository,
            int id, [FromBody] List<ProductPackage> list)
        {
            if (list != null && list.Count > 0)
            {
                var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithIsPackage>();
                var package = allProducts.FirstOrDefault(x => x.Id == id);
                if (package != null && package.IsPackage)
                {
                    //float costPrice = 0;
                    //float salePrice = 0;
                    //float basePrice = 0;
                    if (list != null && list.Count > 0)
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            list[i].PackageId = id;
                            //var productObj = allProducts.FirstOrDefault(x => x.Id == list[i].ProductId);
                            //float qty = list[i].Qty ?? 0;
                            //if (productObj != null)
                            //{
                            //    float basePerUnit = productObj.BasePrice ?? 0;
                            //    basePrice = basePrice + (qty * basePerUnit);
                            //}
                            //float costPerUnit = list[i].UnitCost ?? 0;
                            //float salePerUnit = list[i].SalesPrice ?? 0;
                            //costPrice = costPrice + (qty * costPerUnit);
                            //salePrice = salePrice + (qty * salePerUnit);
                            if (list[i].Id != 0)
                            {
                                await _dBRepository.Update(list[i]);
                            }
                            else
                            {
                                await _dBRepository.Add(list[i]);
                            }
                        }
                    }
                    //package.CostPrice = costPrice;
                    //package.SalesPrice = salePrice;
                    //package.BasePrice = basePrice;
                    //float grossMargin = 0;

                    //if (package.CostPrice > 0)
                    //{
                    //    grossMargin = ((salePrice - costPrice) / costPrice) * 100;
                    //}
                    //if (!Double.IsNaN(grossMargin))
                    //{
                    //    package.GrosMargin = grossMargin;
                    //}
                    //var getVat = package.VATId;
                    //package.SalesPriceIncVat = (package.SalesPrice * (getVat + 100) / 100);

                    //productsRepository.Update(package);
                }
            }

            return true;
        }

        [HttpGet]
        [Route("get_productpackage_winnumbers/{package_id}")]
        public async Task<ActionResult<List<PackageProductWinNumberModel>>> GetPackageProductWinNumberModelsAsync(
           [FromServices] IDBProcedureRepository dbProcedureRepository,
           int package_id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@package_id", package_id);
            var results = await dbProcedureRepository.GetPackageProductWinNumbers(dynamicParameters);
            return results;
        }

        [HttpGet]
        [Route("get_supplierproducts_packages")]
        public async Task<IEnumerable<SupplierProductPackage>> GetSupplierProductsAndPackages(int supplierid,
            string search_term, int warehouseId, int warehouseOrderId,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
            [FromServices] IDBRepository<UnitMatrix> unitMatrixRepository,
            [FromServices] IDBRepository<WarehouseOrder> warehouseOrdersRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] ICurrencyServices currencyServices,
            [FromServices] IDBRepository<CurrencyList> _currencyListManipulations,
            [FromServices] IDBRepository<Currency> currenciesRepository
            )
        {
            
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@supplierid", supplierid);
            parameters.Add("@search_term", search_term);
            var supplierProductPackages = await dBProcedureRepository.GetSupplierProductpakage(parameters);

            if (supplierProductPackages != null && supplierProductPackages.Any())
            {
                var listOfCurrencies = await currenciesRepository.GetAll();
                int supplierCurrencyId = 0;
                if(warehouseOrderId != 0)
                {
                    var warehouseObj = await warehouseOrdersRepository.GetById(warehouseOrderId);
                    if(warehouseObj != null && warehouseObj.CurrencyId != null && warehouseObj.CurrencyId != 0)
                    {
                        supplierCurrencyId = (int)warehouseObj.CurrencyId;
                    }
                }
                if(supplierCurrencyId == 0)
                {
                    //if the supplier currency id is still empty, then take from the supplier
                    var supplierObj = await customerRepository.GetById(supplierid);
                    if(supplierObj != null && supplierObj.CurrencyId != null && supplierObj.CurrencyId != 0)
                    {
                        supplierCurrencyId = (int)supplierObj.CurrencyId;
                    }
                }
                int defaultCurrencyId = 0;
                
                if (supplierCurrencyId == 0)
                {//if supplier currency is still emptpy, then take the default currency of the tenant
                    var defaultCurrencyName = await currencyServices.GetDefaultCurrency();
                    var defaultCurrencyObj = await _currencyListManipulations.GetSingle(x => x.Name.ToLower() == defaultCurrencyName.ToLower());
                    if (defaultCurrencyObj != null)
                    {
                        defaultCurrencyId = defaultCurrencyObj.Id;
                    }
                    supplierCurrencyId = defaultCurrencyId;
                }
                
                var productIds = supplierProductPackages.Select(p => p.ProductId).ToList();
                var productDefaultWarehouses = await productWarehouseLocationRepository.GetMultiple(x => x.WarehouseId == warehouseId && productIds.Contains(x.ProductId));
                var productUnitMatrices = await unitMatrixRepository.GetMultiple(x => productIds.Contains(x.ProductId ?? 0));

                foreach(var supplierProductPackage in supplierProductPackages) 
                {
                    var unitObj = productUnitMatrices.FirstOrDefault(x => x.ProductId == supplierProductPackage.ProductId && x.IsSupplier == true);
                    if (unitObj != null)
                    {
                        decimal qty = unitObj.Qty ?? 1;
                        // supplierProductPackage.MinQty = unitObj.MinQty;
                        // supplierProductPackage.OrderQty = unitObj.OrderQty;
                        var defaultWarehouseLocation = productDefaultWarehouses.FirstOrDefault(x => x.ProductId == supplierProductPackage.ProductId && unitObj.UnitId == x.UnitId);
                        if (defaultWarehouseLocation != null)
                        {
                           supplierProductPackage.OrderQty = defaultWarehouseLocation.OrderQty;
                           supplierProductPackage.MinQty = defaultWarehouseLocation.MinQty;
                        }
                        supplierProductPackage.UnitId = unitObj.UnitId;
                        supplierProductPackage.UnitQty = unitObj.Qty;
                        supplierProductPackage.UnitMatrixId = unitObj.Id;

                        supplierProductPackage.CostPriceNOK = supplierProductPackage.CostPriceNOK;
                        supplierProductPackage.Discounted = supplierProductPackage.Discounted;
                    }

                    //if the product's currency is different then do the conversion
                    decimal supplierOrderExchangeRate = 0;
                    {
                        var currencies = listOfCurrencies.Where(x => x.CurrencyId == supplierCurrencyId);
                        var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                        var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (currencyExchangeRate != null)
                        {
                            supplierOrderExchangeRate = currencyExchangeRate.ExchangeRate;
                        }
                    }

                    if (supplierProductPackage.SupplierCurrencyId != null && supplierProductPackage.SupplierCurrencyId != 0 && 
                        supplierCurrencyId != supplierProductPackage.SupplierCurrencyId)
                    {
                        if(supplierOrderExchangeRate == 0)
                        {
                            supplierOrderExchangeRate = 1;
                        }

                        var netPrice = supplierProductPackage.CostPriceNOK ?? 0;
                        netPrice /= supplierOrderExchangeRate;

                        netPrice = Math.Round(netPrice, 2, MidpointRounding.AwayFromZero);
                        supplierProductPackage.Discounted = netPrice;
                    }
                    supplierProductPackage.SupplierOrderCurrencyExchangeRate = supplierOrderExchangeRate;
                }
            }


            return supplierProductPackages;
        }


    }
}