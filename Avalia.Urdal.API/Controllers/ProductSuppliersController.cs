using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductSuppliersController : ControllerBase
    {
        private readonly IDBRepository<ProductSupplier> _dBRepository;
        private readonly IDBRepository<WarehouseOrder> _orderRepository;
        private readonly IDBRepository<WarehouseOrderItem> _orderItemsRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<GrossMargin> _grossMarginRepository;
        private readonly IProductServices _productServices;
        private readonly ISyncForIntegrations _syncForIntegrations;

        public ProductSuppliersController(IDBRepository<ProductSupplier> dBRepository,
            IDBRepository<WarehouseOrder> orderRepository,
            IDBRepository<WarehouseOrderItem> orderItemsRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<GrossMargin> grossMarginRepository,
            IProductServices productServices,
            ISyncForIntegrations syncForIntegrations)
        {
            _dBRepository = dBRepository;
            _orderRepository = orderRepository;
            _orderItemsRepository = orderItemsRepository;
            _productRepository = productRepository;
            _grossMarginRepository = grossMarginRepository;
            _productServices = productServices;
            _syncForIntegrations = syncForIntegrations;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductSupplier>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductSupplier>> Get(int id)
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
        [HttpGet("{product_id}/{supplier_id}")]
        public async Task<ActionResult<ProductSupplier>> Get(int product_id, int supplier_id)
        {
            var obj = await _dBRepository.GetSingle(x => x.ProductId == product_id && x.SupplierId == supplier_id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return new ProductSupplier();
            }
        }

        [HttpGet]
        [Route("is_exists/{product_id}/{supplier_id}")]
        public async Task<ActionResult<bool>> CheckExistence(int product_id, int supplier_id)
        {
            var obj = await _dBRepository.GetSingle(x => x.ProductId == product_id && x.SupplierId == supplier_id);
            if (obj != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ProductSupplier> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_suppliers_for_orderbilling/{order_id}")]
        public async Task<ActionResult<List<ProductSupplierViewModel>>> GetSuppliersForOrderBilling(
            [FromServices] IDBRepository<OrderOverview> orderMaterialsRepository,
            [FromServices] IDBRepository<Customer> customersRepository,
            [FromServices] IMapper mapper,
            int order_id)
        {
            List<ProductSupplierViewModel> result = new List<ProductSupplierViewModel>();
            var materials = await orderMaterialsRepository.GetMultiple(x => x.Order_Id == order_id);
            if (materials != null && materials.Count() > 0)
            {
                var products = materials.Select(x => x.Product_Id).ToList();
                var suppliers = await _dBRepository.GetMultiple(x => x.ProductId != null && products.Contains(x.ProductId ?? 0));
                var allCustomers = await customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                foreach (var supplier in suppliers)
                {
                    ProductSupplierViewModel supplierViewModel = mapper.Map<ProductSupplierViewModel>(supplier);
                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == supplier.SupplierId);
                    if (customerObj != null)
                    {
                        supplierViewModel.SupplierName = customerObj.Name;
                    }
                    result.Add(supplierViewModel);
                }
            }
            return result;
        }

        [HttpGet]
        [Route("get_main_supplier_currency/{product_id}")]
        public async Task<ActionResult<ProductPricingCurrencyViewModel>> GetMainSupplierCurrency(int product_id,
            [FromServices] IDBRepository<CurrencyList> currencyListRepository,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigurationRepository)
        {
            ProductPricingCurrencyViewModel result = new ProductPricingCurrencyViewModel();
            var defaultCurrency = await systemConfigurationRepository.GetSingle(x => x.DefaultCurrency != null && x.DefaultCurrency != "");
            if (defaultCurrency != null) {
                var currencyObj = await currencyListRepository.GetSingle(x => x.Name == defaultCurrency.DefaultCurrency);
                if (currencyObj != null)
                {
                    result.DefaultCurrencyId = currencyObj.Id;
                }
                var supplier = await _dBRepository.GetSingle(x => x.ProductId != null && x.ProductId == product_id && x.IsMain);
                if (supplier != null)
                {
                    result.MainSupplierRealCost = supplier.RealCost ?? 0;
                    if (supplier.CurrencyId != null)
                    {
                        result.MainSupplierCurrencyId = supplier.CurrencyId ?? 0;
                    }
                }
            }
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductSupplier>> Post(ProductSupplier obj)
        {
            if(obj.SupplierId != 0)
            {
                bool isExists = await checkIfSupplierExists(obj);
                if (isExists) throw new Exception("Supplier already exists!!!");
                else
                {
                    obj.Active = true;
                    var newObj = await _dBRepository.Add(obj);
                    await UpdateMainSupplierItem(newObj);

                    await syncToTripletex(newObj.ProductId ?? 0, null);

                    return newObj;
                }
            }
            return null;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductSupplier>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                await UpdateMainSupplierItem(newObj);

                if(!newObj.IsMain)//don't call this if this is main supplier, since the integration sync would have got called in above line itself
                {
                    await syncToTripletex(newObj.ProductId ?? 0, null);
                }


                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("set_supplier_from_orderline/{orderline_id}/{supplier_id}")]
        public async Task<ActionResult<bool>> SetSupplierFromOrderOverview(
            [FromServices] IDBRepository<OrderOverview> orderOverviewRepository,
            [FromServices] IDBRepository<Customer> customersRepository,
            [FromServices] IDBRepository<UnitMatrix> unitMatrixRepository,
            [FromServices] IDBRepository<Currency> currencyRepository,
            int orderline_id, int supplier_id)
        {
            var obj = await orderOverviewRepository.GetById(orderline_id);
            if (obj != null && obj.Product_Id != null)
            {
                obj.SupplierId = supplier_id;

                var supplierObj = await _dBRepository.GetSingle(x => x.ProductId == obj.Product_Id && x.SupplierId == supplier_id);
                var productObj = await _productRepository.GetById((int)obj.Product_Id);
                var customerObj = await customersRepository.GetById(supplier_id);
                if (supplierObj == null && productObj != null && customerObj != null)
                {
                    supplierObj = new ProductSupplier();
                    supplierObj.ProductId = obj.Product_Id;
                    supplierObj.SupplierId = supplier_id;
                    supplierObj.ArticleName = productObj.Name;
                    supplierObj.ArticleNumber = productObj.Number;
                    supplierObj.CurrencyId = customerObj.CurrencyId;
                    decimal costPrice = 0;
                    if (obj.Net_Price != null)
                    {
                        costPrice = obj.Net_Price ?? 0;
                    }
                    supplierObj.RealCostNOK = costPrice;

                    decimal exchangeRate = 1;
                    if (supplierObj.CurrencyId != null)
                    {
                        var currencyHistories = await currencyRepository.GetMultiple(x => x.CurrencyId == supplierObj.CurrencyId);
                        var currencyObj = currencyHistories.OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom.Date <= DateTime.Now.Date);

                        if (currencyObj != null)
                        {
                            exchangeRate = currencyObj.ExchangeRate;
                        }
                    }

                    if (costPrice != 0)
                    {
                        var actualCost = Math.Round(costPrice / exchangeRate, 2, MidpointRounding.AwayFromZero);
                        supplierObj.SupplierPrice = actualCost;
                        supplierObj.SupplierDiscount = 0;
                        supplierObj.Discounted = actualCost;
                        supplierObj.RealCost = actualCost;
                    }

                    if (productObj.UnitId != null || obj.Unit_Id != null)
                    {
                        var unitId = 0;
                        if (productObj.UnitId != null)
                        {
                            unitId = (int)productObj.UnitId;
                        }
                        else if (obj.Unit_Id != null)
                        {
                            unitId = (int)obj.Unit_Id;
                        }
                        var unitmatrixObj = await unitMatrixRepository.GetSingle(x => x.ProductId == productObj.Id && x.UnitId == unitId);
                        if (unitmatrixObj != null)
                        {
                            supplierObj.UnitId = unitmatrixObj.Id;
                        }
                    }

                    await _dBRepository.Add(supplierObj);

                    await syncToTripletex(supplierObj.ProductId ?? 0, null);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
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

        [HttpGet("check_stock_used/{id}/{productid}")]
        public async Task<ActionResult<bool>> checkIfStockUsedBySupplier(int id, int productid)
        {
            var getSupplier = await _dBRepository.GetSingle(x => x.SupplierId == id);
            if (getSupplier != null)
            {
                var supplierOnStockObj = await _orderRepository.GetSingle(x => x.SupplierId == getSupplier.SupplierId);
                if (supplierOnStockObj != null)
                {
                    var getAllItems = await _orderItemsRepository.GetMultiple(x => x.OrderId == supplierOnStockObj.Id);
                    var getItem = getAllItems.ToList().Find(x => x.ProductId == productid);
                    if (supplierOnStockObj != null && getItem != null) return true;
                    else return false;
                }
                else return false;
            }
            else return false;
        }

        private async Task<bool> checkIfSupplierExists(ProductSupplier obj)
        {
            var supplierList = await _dBRepository.GetMultiple(x => x.ProductId == obj.ProductId && x.SupplierId == obj.SupplierId);
            return supplierList.Count() > 0;
        }

        private async Task syncToTripletex(int productId, Product product)
        {
            if(product == null)
            {
                product = await _productRepository.GetById(productId);
            }
            if(product != null)
            {
                var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
                if (enabledIntegrations != null && enabledIntegrations.Contains(Integrations.TRIPLETEX))
                {
                    //sync to integration once
                    await _syncForIntegrations.On_ProductUpdate(product);
                }
            }
        }

        private async Task UpdateMainSupplierItem(ProductSupplier obj)
        {
            if (obj.IsMain)
            {
                var getProduct = await _productRepository.GetSingle(x => x.Id == obj.ProductId && !x.IsPackage);
                if (getProduct != null)
                {
                    var oldObject = CommonHelper.Clone<Product>(getProduct);

                    if (getProduct.Group_Id != null && getProduct.Group_Id > 0)
                    {
                        var grossMarginObj = await _grossMarginRepository.GetSingle(x => x.Group_Id == getProduct.Group_Id && x.Supplier_Id == obj.SupplierId);
                        if (grossMarginObj != null && grossMarginObj.Gross_Margin != null)
                        {
                            getProduct.GrosMargin = grossMarginObj.Gross_Margin;
                        }
                    }
                   
                    getProduct.CostPrice = obj.RealCostNOK;
                    decimal? salesPrice = 0;
                    if (getProduct.SalesPrice != 0)
                    {
                        salesPrice = obj.RealCostNOK;
                    }

                    if (getProduct.GrosMargin != null && getProduct.GrosMargin > 0)
                    {
                        salesPrice = (obj.RealCostNOK * (getProduct.GrosMargin / 100)) + (obj.RealCostNOK ?? 0);
                    }

                    
                    var vatValue = getProduct.VATId;
                    getProduct.SalesPrice = salesPrice;
                    getProduct.SalesPriceIncVat = (getProduct.SalesPrice * (vatValue + 100) / 100) ?? 0;
                    getProduct.Supplier_Id = obj.SupplierId;
                    getProduct = await _productRepository.Update(getProduct);

                    //sync to integration once
                    await syncToTripletex(getProduct.Id, getProduct);

                    //need to update the price history
                    await _productServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldObject, getProduct, null);

                    // sync to integrations!
                    await _syncForIntegrations.On_ProductUpdateAndSyncFixedPrice(new List<int> { getProduct.Id });
                }
                var allRecords = await _dBRepository.GetMultiple(x => x.IsMain && x.ProductId == obj.ProductId);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsMain).ToLower(), false);
                        await _dBRepository.Update(item, param);
                    }
                }
            }
        }
    }
}