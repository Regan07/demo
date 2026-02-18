using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ProductionDAL;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IDBRepository<Product> _dBRepository;
        private readonly IDBRepository<ProductAttachment> _productAttachmentRepository;
        private readonly IDBRepository<Stock> _stocksRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IDBRepository<WarehouseOrderItem> _warehouseOrderItemsRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<UnitMatrix> _unitMatrixRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<OrderEearningAndDiscount> _orderEarningAndDiscountRepository;
        private readonly IDBRepository<OfferEarningAndDiscount> _offerEarningAndDiscountRepository;
        private readonly IDBRepository<ProductWorkFlow> _productWorkflowRepository;
        private readonly IDBRepository<ProductHistory> _productHistoryRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private readonly IDBRepository<ProductFavorite> _productFavoriteRepository;
        private readonly IProductServices _productServices;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        public ProductsController(IDBRepository<Product> dBRepository,
            IDBRepository<ProductAttachment> productAttachmentRepository,
            IDBRepository<Stock> stocksRepository,
            IDBRepository<WarehouseOrderItem> warehouseOrderItemsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<UnitMatrix> unitMatrixRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<OrderEearningAndDiscount> orderEarningAndDiscountRepository,
            IDBRepository<OfferEarningAndDiscount> offerEarningAndDiscountRepository,
            IDBRepository<ProductWorkFlow> productWorkflowRepository,
            IDBRepository<ProductHistory> productHistoryRepository,
            ISyncForIntegrations syncForIntegrations,
            IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
            IDBRepository<ProductFavorite> productFavoriteRepository,
            IProductServices productServices,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _stocksRepository = stocksRepository;
            _configuration = configuration;
            _productAttachmentRepository = productAttachmentRepository;
            _dBRepository = dBRepository;
            _warehouseOrderItemsRepository = warehouseOrderItemsRepository;
            _orderEarningAndDiscountRepository = orderEarningAndDiscountRepository;
            _offerEarningAndDiscountRepository = offerEarningAndDiscountRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _productSupplierRepository = productSupplierRepository;
            _currencyListRepository = currencyListRepository;
            _productHistoryRepository = productHistoryRepository;
            _unitMatrixRepository = unitMatrixRepository;
            _syncForIntegrations = syncForIntegrations;
            _productWorkflowRepository = productWorkflowRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
            _productFavoriteRepository = productFavoriteRepository;
            _productServices = productServices;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Product>> Get()
        {
            var list = await _dBRepository.GetAll();
            return list.OrderBy(x => x.Name);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductWithWorkFlow>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var currentUserId = _authServices.GetUserId();
                var product = JsonConvert.SerializeObject(obj);
                var productObj = JsonConvert.DeserializeObject<ProductWithWorkFlow>(product);
                if (productObj.Workflow_Id != null && productObj.Workflow_Id != 0)
                {
                    var workFlowObj = await _productWorkflowRepository.GetSingle(x => x.Id == productObj.Workflow_Id);
                    if (workFlowObj != null)
                    {
                        productObj.ProductWorkflow_States = workFlowObj.States;
                    }
                }
                var favorite = await _productFavoriteRepository.GetSingle(x => x.UserId == currentUserId && x.ProductId == id);
                productObj.IsFavorite = favorite != null ? favorite.Id : null;
                return productObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("check_is_product_number_available")]
        public async Task<bool> checkProductNumberIsUsed(
            [FromServices] IPowerOfficeServices powerOfficeServices,
            string productnumber)
        {
            var _enabledIntegrations = _configuration.GetSection("EnabledIntegrations").Get<List<string>>();
            if (_enabledIntegrations != null && _enabledIntegrations.Contains(Integrations.POWEROFFICE))
            {
                var result = await powerOfficeServices.checkProductNumberExist(productnumber);
                return result;
            }
            else
            {
                return true;//That's mean this company is not using PO and product number is available 
            }
        }

        [HttpGet]
        [Route("isbatchused/{productId}")]
        public async Task<bool> checkProductNumberIsUsed(
            [FromServices] IDBRepository<WarehouseReceivedOrder> warehouseReceivedOrderRepo,
            int productId)
        {
            var batchStocks = await warehouseReceivedOrderRepo.GetSingle(x => x.ProductId == productId && !string.IsNullOrEmpty(x.BatchNumber) && (x.ReceivedQty + x.AdjustedQty) > 0);
            return batchStocks != null;
        }

        [HttpGet]
        [Route("get_gastype_products")]
        public async Task<IEnumerable<ProductWithDefaultWarehouseAndLocationId>> GetGasTypeProducts(
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationsManipulations,
            [FromServices] IMapper mapper
            )
        {
            var products = await _dBRepository.GetMultiple(x => x.Type == Constants.PRODUCT_TYPE_GAS);
            if (products == null)
            {
                products = new List<ProductWithDefaultWarehouseAndLocationId>();
            }
            var productIds = products.Select(x => x.Id).ToList();

            // Get saleunit products!
            var saleProductWithUnits = await _unitMatrixRepository.GetMultiple(x => x.ProductId != null && productIds.Contains(x.ProductId ?? 0) && x.IsSaleUnit == true);
            if (saleProductWithUnits.Any())
            {
                var saleProductIds = saleProductWithUnits.Select(x => x.ProductId).ToList();

                products = products.Where(x => saleProductIds.Contains(x.Id)).ToList();

                var productsList = mapper.Map<List<ProductWithDefaultWarehouseAndLocationId>>(products);
                foreach (var product in productsList)
                {
                    var defaultWarehouse = await productWarehouseLocationsManipulations.GetSingle(x => x.ProductId == product.Id);
                    if (defaultWarehouse != null)
                    {
                        product.DefaultWarehouseId = defaultWarehouse.WarehouseId;
                        product.DefaultLocationId = defaultWarehouse.LocationId;
                    }
                }
                return productsList;
            }
            return new List<ProductWithDefaultWarehouseAndLocationId>();
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Product> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpGet("get_history/{productId}")]
        public async Task<ActionResult<List<ProductHistoryResponse>>> GetHistoryForProduct(int productId,
            [FromServices] IDBRepository<ProductPriceHistory> _productPriceHistory,
            [FromServices] IDBRepository<Customer> _customerRepo,
            [FromServices] IDBRepository<User> _usersRepo
            )
        {
            List<ProductHistoryResponse> histories = new List<ProductHistoryResponse>();
            if (productId > 0)
            {
                var alUsers = await _usersRepo.GetAll();
                var productDetailChangeHistories = await _productHistoryRepository.GetMultiple(x => x.ProductId == productId);
                if (productDetailChangeHistories != null && productDetailChangeHistories.Any())
                {
                    foreach (var detailHistory in productDetailChangeHistories)
                    {
                        User createdBy = alUsers.FirstOrDefault(x => x.Id == detailHistory.CreatedBy);

                        ProductHistoryResponse historyRecord = new ProductHistoryResponse()
                        {
                            RecordType = "metadata",
                            CreatedOn = detailHistory.CreatedOn,
                            CreatedByName = createdBy != null ? createdBy.Name : string.Empty,
                            WayOfUpdate = detailHistory.WayOfUpdate,
                            DetailHistory_Comments = detailHistory.Comments
                        };

                        histories.Add(historyRecord);
                    }
                }

                var productPriceChangeHistories = await _productPriceHistory.GetMultiple(x => x.ProductId == productId);
                if (productPriceChangeHistories != null && productPriceChangeHistories.Any())
                {
                    var supplierIds = productPriceChangeHistories.Select(x => x.SupplierId).Distinct();
                    var suppliers = await _customerRepo.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => supplierIds.Contains(x.Id));

                    foreach (var priceHistory in productPriceChangeHistories)
                    {
                        var createdBy = alUsers.FirstOrDefault(x => x.Id == priceHistory.UpdatedBy);
                        var supplier = suppliers.FirstOrDefault(x => x.Id == priceHistory.SupplierId);

                        ProductHistoryResponse historyRecord = new ProductHistoryResponse()
                        {
                            RecordType = "price",
                            CreatedOn = priceHistory.CreatedAt,
                            CreatedByName = createdBy != null ? createdBy.Name : string.Empty,
                            WayOfUpdate = priceHistory.WayOfUpdate,
                            //
                            PriceHistory_SupplierPrice = priceHistory.SupplierPrice,
                            PriceHistory_RealCostNOK = priceHistory.RealCostNOK,
                            PriceHistory_SalePrice = priceHistory.SalePrice,
                            PriceHistory_PriceValidFrom = priceHistory.PriceValidFrom,
                            PriceHistory_SupplierId = priceHistory.SupplierId,
                            //
                            PriceHistory_SupplierName = supplier != null ? supplier.Name : string.Empty,
                        };

                        histories.Add(historyRecord);
                    }
                }
            }

            // histories = histories.OrderByDescending(x => x.CreatedOn).ToList();
            return histories.OrderByDescending(x => x.CreatedOn).ToList();
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ProductPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ProductPaginationRequest paginationRequest)
        {
            var paginationResult = new PaginationResponse<ProductPaginationModel>();

            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1; // for safety

            var parameters = constructProductPaginationParams(paginationRequest);

            bool doSimplifiedPagination = false;
            var systemConfigObj = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.ENABLE_SIMPLIFIED_PRODUCT_PAGINATION);
            if(systemConfigObj != null && !string.IsNullOrEmpty(systemConfigObj.Value) && systemConfigObj.Value == "true")
            {
                doSimplifiedPagination = true;
            }

            paginationResult.items = await dBProcedureRepository.PaginateProducts(parameters, doSimplifiedPagination);
            //if (doSimplifiedPagination)
            //{
            //    paginationResult.items = await dBProcedureRepository.PaginateProductsSimplified(parameters);
            //}
            //else
            //{
            //    paginationResult.items = await dBProcedureRepository.PaginateProducts(parameters, doSimplifiedPagination);
            //}

            // paginationResult.total = paginationResult.items == null || paginationResult.items.Count() == 0 ? 0 : paginationResult.items.FirstOrDefault().Total;
            var paginateItemsCount = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                paginationResult.HasNextPage = true;

                // to remove the last item from list
                var list = paginationResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                paginationResult.items = list.AsEnumerable();
            }

            return paginationResult;
        }


        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ProductPaginationRequest paginationRequest)
        {
            var parameters = constructProductPaginationParams(paginationRequest);


            bool doSimplifiedPagination = false;
            var systemConfigObj = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.ENABLE_SIMPLIFIED_PRODUCT_PAGINATION);
            if (systemConfigObj != null && !string.IsNullOrEmpty(systemConfigObj.Value) && systemConfigObj.Value == "true")
            {
                doSimplifiedPagination = true;
            }
            if(doSimplifiedPagination)
            {
                return await dBProcedureRepository.GetPaginateProductsCountSimplified(parameters);
            }
            else
            {
                return await dBProcedureRepository.GetPaginateProductsCount(parameters);
            }
            
        }

        private DynamicParameters constructProductPaginationParams(ProductPaginationRequest paginationRequest)
        {
            var currentUserId = _authServices.GetUserId();

            string searchTerm = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";//0 - ASC , 1 - DESC
            
            int start = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@groupId", paginationRequest.GroupId);
            parameters.Add("@categoryId", paginationRequest.CategoryId);
            parameters.Add("@whatToShow", paginationRequest.WhatToShow);
            int isMailSupplier = 0;
            int supplierId = 0;
            if (paginationRequest.MainSupplier != 0)
            {
                isMailSupplier = 1;
                supplierId = paginationRequest.MainSupplier;
            }
            else
            {
                supplierId = paginationRequest.SubSupplier;
            }
            parameters.Add("@supplierId", supplierId);
            parameters.Add("@isMainSupplier", isMailSupplier);
            parameters.Add("@status", paginationRequest.Status);
            //
            parameters.Add("@isStockItem", paginationRequest.ShowStockItemOnly);
            parameters.Add("@isForRent", paginationRequest.ShowRentItemOnly);
            parameters.Add("@type", paginationRequest.Type);

            parameters.Add("@search", searchTerm);

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (start * rowsPerPage) - rowsPerPage;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            parameters.Add("@isfavorite", paginationRequest.IsFavorite);
            parameters.Add("@userid", currentUserId);

            parameters.Add("@hasReplacement", paginationRequest.HasReplacement);
            parameters.Add("@isReplacement", paginationRequest.IsReplacement);
            parameters.Add("@hasAlternatives", paginationRequest.HasAlternatives);

            return parameters;
        }

        [HttpGet]
        [Route("generate_number")]
        public async Task<string> GetNextProductNumber(
            [FromServices] IDBRepository<ProductSetting> productSettingRepository
            )
        {
            var setting = await productSettingRepository.GetSingle(x => x.Id != 0);
            decimal nextNumber = 1000;
            string prefix = string.Empty;
            if (setting != null)
            {
                nextNumber = setting.Number ?? nextNumber;
                prefix = setting.Prefix ?? string.Empty;
            }
            else
            {
                setting = new ProductSetting();
                setting.Number = nextNumber;
                setting.Prefix = prefix;
                setting = await productSettingRepository.Add(setting);
            }

            bool canLoop = true;
            var allProducts = await _dBRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();

            string number = $"{prefix}{nextNumber}";
            while (canLoop)
            {
                number = $"{prefix}{nextNumber}";
                if (allProducts.Any(x => x.Number != null && x.Number == number))
                {
                    nextNumber++;
                }
                else
                {
                    canLoop = false;
                    break;
                }
            }

            setting.Number = nextNumber + 1;
            await productSettingRepository.Update(setting);

            return number;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Post(Product obj, bool from2WaySync = false)
        {
            //make sure the product creation is not allowed for "visma_lakks"
            await canCreateEditProduct();

            if (obj != null)
            {
                obj.CreatedAt = DateTime.Now;
                obj.CreatedBy = _authServices.GetUserId();
                obj.UpdatedAt = DateTime.Now;
                obj.UpdatedBy = _authServices.GetUserId();
            }
            // sync to integrations
            var newObj = await _dBRepository.Add(obj);
            
            await _productServices.AddProductHistory(newObj.Id, Constants.PRODUCT_CREATED, Constants.PRODUCT_UPDATE_BY_DIRECT_UPDATE);

            if(!from2WaySync)
            {
                // sync to integrations
                newObj = await _syncForIntegrations.On_ProductCreate(newObj);
            }

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> Put(
            int id, [FromBody] Dictionary<string, object> parameters, bool from2WaySync = false)
        {

            await canCreateEditProduct();

            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var oldObj = CommonHelper.Clone(obj);
                string oldName = obj.Name;
                obj.UpdatedAt = DateTime.Now;
                obj.UpdatedBy = _authServices.GetUserId();

                if(parameters.Any())
                {
                    // Handle shopifyvarientid in both lowercase and uppercase
                    var shopifyVarientIdKey = parameters.Keys.FirstOrDefault(k => k.Equals("shopifyvarientid", StringComparison.OrdinalIgnoreCase));
                    if (!string.IsNullOrEmpty(shopifyVarientIdKey))
                    {
                        var paramShopifyVarientId = parameters[shopifyVarientIdKey];
                        if (obj.ShopifyVarientId != null && obj.ShopifyVarientId != 0 && paramShopifyVarientId == null)
                        {
                            parameters[nameof(obj.ShopifyVarientId)] = obj.ShopifyVarientId;
                        }
                    }
                }
                
                var newObj = await _dBRepository.Update(obj, parameters);
                
                var priceHistoryAdded = await _productServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldObj, newObj, null);
                if (!priceHistoryAdded)
                {
                    await _productServices.AddProductHistory(newObj.Id, Constants.PRODUCT_UPDATED, Constants.PRODUCT_UPDATE_BY_DIRECT_UPDATE);
                }

                if(!from2WaySync)
                {
                    //sync for integrations
                    newObj = await _syncForIntegrations.On_ProductUpdate(newObj);

                    // check if the ProductEarningGroup is modified, if yes then consider to update it on Shopify discount sync!
                    var oldEarningGroupId = oldObj.EarningGroupId;
                    var newEarningGroupId = newObj.EarningGroupId;
                    if (oldEarningGroupId != newEarningGroupId)
                    {
                    // await _syncForIntegrations.On_ProductUpdateWhenGroupModified(newObj, oldEarningGroupId ?? 0);
                    }

                    // check if the SalePrice is modified, if yes then consider to update it on Shopify discount sync!
                    var oldSalePrice = oldObj.SalesPrice;
                    var newSalePrice = newObj.SalesPrice;
                    if (oldSalePrice != newSalePrice)
                    {
                        await _syncForIntegrations.On_ProductSalePriceUpdate(new List<int>() { newObj.Id });
                    }
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("update_shopify_description/{id}")]
        public async Task<ActionResult<Product>> UpdateShopifyComments(int id, [FromBody] Dictionary<string, object> parameters)
        {
            await canCreateEditProduct();
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.UpdatedAt = DateTime.Now;
                obj.UpdatedBy = _authServices.GetUserId();
                if (!string.IsNullOrEmpty(obj.ShopifyDescription))
                {
                    if (parameters.ContainsKey(nameof(obj.ShopifyDescription)))
                    {
                        parameters[nameof(obj.ShopifyDescription)] = obj.ShopifyDescription + "<br />" + parameters[nameof(obj.ShopifyDescription)];
                    }
                    else
                    {
                        parameters[nameof(obj.ShopifyDescription)] = obj.ShopifyDescription;
                    }
                }

                var newObj = await _dBRepository.Update(obj, parameters);
                //sync for integrations
                newObj = await _syncForIntegrations.On_ProductUpdate(newObj);

                //
                await _productServices.AddProductHistory(newObj.Id, Constants.PRODUCT_UPDATED, Constants.PRODUCT_UPDATE_BY_DIRECT_UPDATE);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost("update_shopify_variants/{id}")]
        public async Task<ActionResult<bool>> AddOrUpdateShopifyVariants([FromServices] IShopifyProductServices productServices, 
            int id, [FromBody] Dictionary<int, string> variants)
        {
            await productServices.SyncShopifyProductVariants(id, variants);
            return true;
        }

        [HttpGet]
        [Route("get_shopify_variants/{id}")]
        public async Task<ActionResult<List<ShopifyVariantModel>>> GetShopifyVariants([FromServices] IShopifyProductServices productServices, int id)
        {
            return await productServices.GetShopifyProductVariants(id);
        }

        [HttpPost]
        [Route("mass_adjust_prices")]
        public async Task<ActionResult<bool>> MassAdjustPrices(
            [FromServices] IDBRepository<ProductSupplier> productSuppliersRepository,
            [FromServices] IDBRepository<Currency> currencyRepository,
            [FromServices] IDBRepository<GrossMargin> _grossMarginRepository,
            [FromServices] IDBRepository<ProductPriceHistory> productsPriceHistoryRepository,
            ProductPriceMassUpdate model)
        {
            var suppliers = await productSuppliersRepository.GetMultiple(x => x.SupplierId == model.SupplierId);
            if (suppliers != null && suppliers.Count() > 0)
            {
                bool canDoTheUpdateNow = false;
                if (model.Date.Date <= DateTime.Now.Date)
                { //Update prices
                    canDoTheUpdateNow = true;
                }

                var allCurrencies = await currencyRepository.GetAll();

                IEnumerable<int?> supplierProductIds = suppliers.Select(x => x.ProductId);
                if (supplierProductIds == null) supplierProductIds = new List<int?>();

                var allProducts = await _dBRepository.GetMultiple(x => x.Group_Id != null && model.ProductGroups.Contains(x.Group_Id ?? 0) && supplierProductIds.Contains(x.Id));

                List<int> listOfProductIds = new List<int>();

                var allGrossMargins = await _grossMarginRepository.GetAll();
                foreach (var supplier in suppliers)
                {
                    var product = allProducts.FirstOrDefault(x => x.Id == supplier.ProductId && x.Group_Id != null && model.ProductGroups.Contains(x.Group_Id ?? 0));
                    if (product != null)
                    {
                        var productOldObj = CommonHelper.Clone(product);
                        ProductPriceHistory productPriceHistory = new ProductPriceHistory();
                        productPriceHistory.ProductId = product.Id;
                        productPriceHistory.PriceValidFrom = model.Date.Date;
                        productPriceHistory.WayOfUpdate = Constants.PRODUCT_PRICE_IMPORT_BY_MASS_ADJUSTMENT;
                        productPriceHistory.SupplierId = supplier.SupplierId;

                        var currency = allCurrencies.Where(x => x.CurrencyId == supplier.CurrencyId).OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom.Date <= model.Date.Date);
                        decimal exchangeRate = 1;
                        if (currency != null)
                        {
                            exchangeRate = currency.ExchangeRate;
                        }

                        decimal supplierPrice = supplier.SupplierPrice ?? 0;
                        supplierPrice = supplierPrice + (supplierPrice * model.AdjustByVal / 100);
                        supplier.SupplierPrice = supplierPrice;
                        decimal discount = supplier.SupplierDiscount ?? 0;
                        supplier.Discounted = supplierPrice * (100 - discount) / 100;
                        decimal discounted = supplier.Discounted ?? 0;
                        decimal shipmentAddon = supplier.ShipmentAddon ?? 0;
                        decimal other = supplier.Other ?? 0;
                        var total = discounted * (other + 100) / 100 * (shipmentAddon + 100) / 100;
                        supplier.RealCost = total;
                        supplier.RealCostNOK = total * exchangeRate;

                        if (canDoTheUpdateNow)
                        {
                            await productSuppliersRepository.Update(supplier);
                        }

                        productPriceHistory.SupplierPrice = supplier.SupplierPrice;
                        productPriceHistory.Discounted = supplier.Discounted;
                        productPriceHistory.RealCost = supplier.RealCost;
                        productPriceHistory.RealCostNOK = supplier.RealCostNOK;

                        if (supplier.IsMain)//then need to update product cost and sale prices as well
                        {
                            product.CostPrice = supplier.RealCostNOK;
                            decimal? grossMargin = product.GrosMargin;
                            if (product.GrosMargin == null || product.GrosMargin == 0)
                            {
                                var grossMarginObj = allGrossMargins.FirstOrDefault(x => x.Group_Id == product.Group_Id
                                        && x.Supplier_Id == supplier.SupplierId);
                                if (grossMarginObj != null)
                                {
                                    product.GrosMargin = grossMarginObj.Gross_Margin;
                                    grossMargin = grossMarginObj.Gross_Margin;
                                }
                            }

                            var salesPrice = supplier.RealCostNOK;

                            if (product.GrosMargin != null)
                            {
                                product.SalesPrice = (supplier.RealCostNOK * (product.GrosMargin / 100)) + (supplier.RealCostNOK ?? 0);
                            }
                            else
                            {
                                product.SalesPrice = salesPrice;
                            }
                            //calculate the price inc.vat
                            decimal finalSalePrice = product.SalesPrice ?? 0;
                            decimal productVat = product.VATId ?? 0;
                            product.SalesPriceIncVat = Math.Round((finalSalePrice * (productVat + 100) / 100), 2, MidpointRounding.AwayFromZero);

                            product.PriceValidFrom = model.Date;

                            if (canDoTheUpdateNow)
                            {
                                bool isPriceChanged = checkIfSalePriceChanged(productOldObj, product);
                                if (isPriceChanged)
                                {
                                    listOfProductIds.Add(product.Id);
                                }
                                //Update prices
                                await _dBRepository.Update(product);


                            }

                            productPriceHistory.CostPrice = product.CostPrice;
                            productPriceHistory.GrosMargin = product.GrosMargin;
                            productPriceHistory.SalePrice = product.SalesPrice;
                            productPriceHistory.UpdatedBy = _authServices.GetUserId();
                        }
                        //add product price history
                        productPriceHistory.IsUpdated = canDoTheUpdateNow;
                        productPriceHistory.CreatedAt = DateTime.Now;
                        await productsPriceHistoryRepository.Add(productPriceHistory);
                    }
                }

                if (listOfProductIds.Any())
                {
                    await _syncForIntegrations.On_ProductUpdateAndSyncFixedPrice(listOfProductIds);
                }
            }
            return true;
        }

        private bool checkIfSalePriceChanged(Product oldObj, Product newObj)
        {
            var oldSalesPrice = oldObj.SalesPrice;
            var newSalesPrice = newObj.SalesPrice;
            return oldSalesPrice != newSalesPrice;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await canCreateEditProduct();

                bool canDelete = await canDeleteProduct(obj);

                await _syncForIntegrations.On_ProductDelete(obj);
                var result = await _dBRepository.Delete(obj, true);

                await dBProcedureRepository.DeleteProductFromPaginationView(obj.Id);

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var products = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (products != null && products.Count() > 0)
                {
                    foreach (var item in products)
                    {
                        await canCreateEditProduct();
                        await canDeleteProduct(item);
                    }

                    await _syncForIntegrations.On_ProductDelete(products.ToList());

                    await _productAttachmentRepository.GetMultiple(x => ids.ids.Contains(x.ProductId));

                    foreach (var item in products)
                    {
                        await _dBRepository.Delete(item, true);
                        await dBProcedureRepository.DeleteProductFromPaginationView(item.Id);
                    }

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
        [Route("search_for_products")]
        public async Task<IEnumerable<ProductSearchModel>> SearchForProduct([FromServices] IDBProcedureRepository dBProcedureRepository,
                                                                            int productId,
                                                                            int excludeProductId,
                                                                            string term,
                                                                            int limit, 
                                                                            int orderid,
                                                                            int offerid,
                                                                            bool excludeopenstructure = false,
                                                                            bool showfavorite = false,
                                                                            bool doNameOnlySearch = false)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", productId);
            parameters.Add("@excludeProductId", excludeProductId);
            if (productId > 0) term = term ?? string.Empty;
            parameters.Add("@term", term);
            if (limit <= 0) limit = 50;
            parameters.Add("@limit", limit);

            if (orderid > 0)
            {
                parameters.Add("@orderId", orderid);
            }
            else if (offerid > 0)
            {
                parameters.Add("@offerId", offerid);
            }
            else
            {
                parameters.Add("@orderId", string.Empty);
                parameters.Add("@offerId", string.Empty);
            }

            // Check if ProductShortName search is enabled
            bool includeShortName = false;
            var enableProductShortNameSearch = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.ENABLE_PRODUCT_SHORTNAME_SEARCH);
            if (enableProductShortNameSearch != null && !string.IsNullOrEmpty(enableProductShortNameSearch.Value) && enableProductShortNameSearch.Value == "true")
            {
                includeShortName = true;
            }

            parameters.Add("@includeShortName", includeShortName ? 1 : 0);

            bool doSimplifiedSearch = false;
            var systemConfigObj = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.ENABLE_SIMPLIFIED_PRODUCT_SEARCH);
            if (systemConfigObj != null && !string.IsNullOrEmpty(systemConfigObj.Value) && systemConfigObj.Value == "true")
            {
                doSimplifiedSearch = true;
            }

            if (doNameOnlySearch)
            {
                doSimplifiedSearch = true;
            }

            IEnumerable<ProductSearchModel> productSearchModels = new List<ProductSearchModel>();
            if (doSimplifiedSearch)
            {
                productSearchModels = await dBProcedureRepository.SearchForProductSimplified(parameters);
            }
            else
            {
                productSearchModels = await dBProcedureRepository.SearchForProduct(parameters);
            }

            if (excludeopenstructure)
            {
                productSearchModels = productSearchModels.Where(x => x.OpenStructure == null || !(bool)x.OpenStructure).ToList();
            }

            if (doNameOnlySearch)
            {
                //
            }
            else
            {
                productSearchModels = await setOrderEarningAndDiscountsForProducts(orderid, offerid, productSearchModels);
            }

            var productIds = productSearchModels.Select(x => x.Id).ToArray();
            if (showfavorite)
            {
                var currentUserId = _authServices.GetUserId();
                var favoriteProducts = await _productFavoriteRepository.GetMultiple(x => x.UserId == currentUserId);
                var favoriteProductIds = favoriteProducts.Any() ? favoriteProducts.Select(x => x.ProductId).ToArray() : null;
                if (favoriteProductIds != null && favoriteProductIds.Any())
                {
                    productSearchModels = productSearchModels.Where(x => favoriteProductIds.Contains(x.Id)).ToList();
                }
            } else
            {
                var currentUserId = _authServices.GetUserId();
                var favoriteProducts = await _productFavoriteRepository.GetMultiple(x => x.UserId == currentUserId && productIds.Contains(x.ProductId));
                var favoriteProductIds = favoriteProducts != null && favoriteProducts.Any()
                    ? favoriteProducts.Select(x => x.ProductId).ToArray()
                    : Array.Empty<int>();

                if (favoriteProductIds.Any())
                {
                    var favSet = new HashSet<int>(favoriteProductIds);
                    productSearchModels = productSearchModels.OrderByDescending(x => favSet.Contains(x.Id)).ToList();
                }
            }

            return productSearchModels;
        }


        [HttpPost]
        [Route("search_rawmaterials")]
        public ActionResult<List<ProductSimplifiedModel>> SearchRawmaterials([FromServices] IProductionProcedureRepository productionProcedure, string search_term, bool only_active = true)
        {
            var records = productionProcedure.SearchProducts(search_term, false, true, only_active); // changed 3rd param false to true to get raw materials- which is isproduct false
            return records;
        }

        [HttpPost]
        [Route("search_product_with_supplier")]
        public async Task<IEnumerable<ProductWithSupplierModel>> SearchProductWithSupplier(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ProductWithSupplierModelFilter filter)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", filter.SearchTerm);
            IEnumerable<ProductWithSupplierModel> productSearchModels = new List<ProductWithSupplierModel>();
            productSearchModels = await dBProcedureRepository.SearchProductWithSupplier(parameters);

            if (filter.Group_Ids != null && filter.Group_Ids.Count > 0)
            {
                productSearchModels = productSearchModels.Where(x => x.Group_Id != null && filter.Group_Ids.Contains((int)x.Group_Id));
            }

            return productSearchModels;
        }

        [HttpGet]
        [Route("search_for_products_by_supplier")]
        public async Task<IEnumerable<ProductSearchModel>> SearchForProductBySupplier(
           [FromServices] IDBProcedureRepository dBProcedureRepository,
           int supplierId,
           string term, int product_id, int orderid, int offerid, 
           bool excludeopenstructure = false, 
           bool showfavorite = false,
           bool doNameOnlySearch = false)
        {
            // Check if ProductShortName search is enabled
            bool includeShortName = false;
            var enableProductShortNameSearch = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.ENABLE_PRODUCT_SHORTNAME_SEARCH);
            if (enableProductShortNameSearch != null && !string.IsNullOrEmpty(enableProductShortNameSearch.Value) && enableProductShortNameSearch.Value == "true")
            {
                includeShortName = true;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@supplierId", supplierId);
            parameters.Add("@term", term ?? string.Empty);
            parameters.Add("@productId", product_id);
            parameters.Add("@includeShortName", includeShortName ? 1 : 0);

            if (orderid > 0)
            {
                parameters.Add("@orderId", orderid);
            }
            else if (offerid > 0)
            {
                parameters.Add("@offerId", offerid);
            }
            else
            {
                parameters.Add("@orderId", string.Empty);
                parameters.Add("@offerId", string.Empty);
            }
            
            IEnumerable<ProductSearchModel> productSearchModels = new List<ProductSearchModel>();
            productSearchModels = await dBProcedureRepository.SearchForProductBySupplier(parameters);
            if (excludeopenstructure)
            {
                productSearchModels = productSearchModels.Where(x => x.OpenStructure == null || !(bool)x.OpenStructure).ToList();
            }

            if (doNameOnlySearch)
            {

            } else
            {
                productSearchModels = await setOrderEarningAndDiscountsForProducts(orderid, offerid, productSearchModels);
            }

            if (showfavorite)
            {
                var currentUserId = _authServices.GetUserId();
                var favoriteProducts = await _productFavoriteRepository.GetMultiple(x => x.UserId == currentUserId);
                var favoriteProductIds = favoriteProducts.Any() ? favoriteProducts.Select(x => x.ProductId).ToArray() : null;
                if (favoriteProductIds != null && favoriteProductIds.Any())
                {
                    productSearchModels = productSearchModels.Where(x => favoriteProductIds.Contains(x.Id)).ToList();
                }
            }

            return productSearchModels;
        }

        [HttpGet]
        [Route("sync_from_shopbox_product/{id}")] // id is productId
        public async Task<ActionResult<Product>> SyncFromShopboxProduct(int id,
           [FromServices] IShopboxServices shopboxServices)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null && obj.Shopbox_Id != null && obj.Shopbox_Id != 0)
            {
                return await shopboxServices.SyncFromShopboxProduct(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("sync_to_shopbox_product/{id}")] // id is productId
        public async Task<ActionResult<Product>> SyncToShopboxProduct(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null && obj.SyncToShopbox == true && obj.Shopbox_Id == null && obj.IsActive == true)
            {
                return await _syncForIntegrations.On_ProductUpdate(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("sync_from_opencart_product/{id}")] // id is productId
        public async Task<ActionResult<Product>> SyncFromOpencartProduct(int id,
            [FromServices] IOpencartServices opencartServices)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null && obj.Opencart_Id != null && obj.Opencart_Id != 0)
            {
                return await opencartServices.SyncFromOpencartProduct(obj);
            }
            else
            {
                return NotFound();
            }
        }

        // UPON updating this file, reminder to update this getEarningAndDiscountValue() method under OrderOverviewController!
        private async Task<IEnumerable<ProductSearchModel>> setOrderEarningAndDiscountsForProducts(int orderid, int offerid, IEnumerable<ProductSearchModel> productSearchModels)
        {
            if (productSearchModels.Count() > 0)//&& productSearchModels.Any(x => x.EarningGroupId != null && x.EarningGroupId != 0) 25.9.2023 - this condition is not needed, since this makes the discount get set only when the earninggroup is available
            {
                if (orderid > 0)
                {
                    var orderEarningAndDiscounts = await _orderEarningAndDiscountRepository.GetMultiple(x => x.OrderId == orderid
                                                                                                                && x.ModuleType == Constants.PRODUCT);

                    if(orderEarningAndDiscounts != null &&  orderEarningAndDiscounts.Any())
                    {
                        var earningWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                        var discountWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                        && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);

                        orderEarningAndDiscounts = orderEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds));

                        if (orderEarningAndDiscounts.Any() || earningWithoutGroupSelected != null || discountWithoutGroupSelected != null)
                        {


                            foreach (var product in productSearchModels)
                            {
                                product.EarningPercentageValue = 0;
                                product.DiscountPercentageValue = 0;

                                if(product.SetNoDiscountAndEarning == null || !(bool)product.SetNoDiscountAndEarning)
                                {

                                    //set earning
                                    var orderEarnPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);
                                    bool isOrderEarningSet = false;
                                    try
                                    {
                                        var earningPercentageObj = orderEarnPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)product.EarningGroupId));
                                        if (earningPercentageObj != null)
                                        {
                                            product.EarningPercentageValue = earningPercentageObj.PercentageValue;
                                            isOrderEarningSet = true;
                                        }
                                    }
                                    catch
                                    {
                                        //
                                    }

                                    if (!isOrderEarningSet && earningWithoutGroupSelected != null)
                                    {
                                        product.EarningPercentageValue = earningWithoutGroupSelected.PercentageValue;
                                    }

                                    //set discount
                                    bool isOrderDiscountSet = false;
                                    var orderDiscountPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                                    try
                                    {
                                        var discountPercentageObj = orderDiscountPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)product.EarningGroupId));
                                        if (discountPercentageObj != null)
                                        {
                                            product.DiscountPercentageValue = discountPercentageObj.PercentageValue;
                                            isOrderDiscountSet = true;
                                        }
                                    }
                                    catch
                                    {
                                        //
                                    }
                                    if (!isOrderDiscountSet && discountWithoutGroupSelected != null)
                                    {
                                        product.DiscountPercentageValue = discountWithoutGroupSelected.PercentageValue;
                                    }
                                }
                            }
                        }
                    }
                }
                else if (offerid > 0)
                {
                    var offerEarningAndDiscounts = await _offerEarningAndDiscountRepository.GetMultiple(x => x.OfferId == offerid
                                                                                                                && x.ModuleType == Constants.PRODUCT);

                    if(offerEarningAndDiscounts != null && offerEarningAndDiscounts.Any())
                    {
                        var discountWithoutGroupSelected = offerEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                        var earningWithoutGroupSelected = offerEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                        && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);


                        offerEarningAndDiscounts = offerEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds));

                        if (offerEarningAndDiscounts.Any() || discountWithoutGroupSelected != null || earningWithoutGroupSelected != null)
                        {
                            foreach (var product in productSearchModels)
                            {
                                if (product.SetNoDiscountAndEarning == null || !(bool)product.SetNoDiscountAndEarning)
                                {
                                    //set earning
                                    product.EarningPercentageValue = 0;
                                    bool isOfferEarningSet = false;
                                    var offerEarnPercentages = offerEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);

                                    try
                                    {
                                        var earningPercentageObj = offerEarnPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)product.EarningGroupId));
                                        if (earningPercentageObj != null)
                                        {
                                            product.EarningPercentageValue = earningPercentageObj.PercentageValue;
                                            isOfferEarningSet = true;
                                        }
                                    }
                                    catch
                                    {
                                        //
                                    }
                                    if (!isOfferEarningSet && earningWithoutGroupSelected != null)
                                    {
                                        product.EarningPercentageValue = earningWithoutGroupSelected.PercentageValue;
                                    }

                                    //set discount
                                    product.DiscountPercentageValue = 0;
                                    bool isOfferDiscountSet = false;
                                    var offerDiscountPercentages = offerEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                                    try
                                    {
                                        var discountPercentageObj = offerDiscountPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)product.EarningGroupId));
                                        if (discountPercentageObj != null)
                                        {
                                            product.DiscountPercentageValue = discountPercentageObj.PercentageValue;
                                            isOfferDiscountSet = true;
                                        }
                                    }
                                    catch
                                    {
                                        //
                                    }
                                    if (!isOfferDiscountSet && discountWithoutGroupSelected != null)
                                    {
                                        product.DiscountPercentageValue = discountWithoutGroupSelected.PercentageValue;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return productSearchModels;
        }

        [HttpPost]
        [Route("export")]
        public async Task<ProductExportResultModel> ExportProducts(
            [FromBody] ProductExportRequestModel model,
            [FromServices] IProductServices productServices,
            bool? is_package, 
            int? group_id, 
            int? main_supplier)
        {
            var isPackage = model.IsPackage != null ? model.IsPackage : is_package;
            var groupId = model.GroupId != null ? model.GroupId : group_id;
            var mainSupplier = model.MainSupplier != null ? model.MainSupplier : main_supplier;

            return await productServices.ExportProductsAsXlsx(isPackage, groupId, mainSupplier, model.ProductIds);
        }

        //[HttpPost]
        //[Route("export_selected")]
        //public async Task<ProductExportResultModel> Export([FromServices] IProductServices productServices,
        //    [FromBody] List<int> ids)
        //{
        //    return await productServices.ExportProductsAsXlsx(ids);
        //}

        [HttpPost]
        [Route("export_suppliers")]
        public async Task<string> ExportSuppliers([FromServices] IProductServices productServices,
            int productId)
        {
            var filePath = await productServices.ExportProductSuppliersAsXlsx(productId);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("export_warehouse_locations")]
        public async Task<string> ExportWarehouseLocations(
            [FromServices] IProductServices productServices,
            [FromBody] ProductDefaultWarehouseLocationExportRequestModel model)
        {
            var filePath = await productServices.ExportProductWarehouseLocations(model);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("export_for_customer/{customer_id}")]
        public async Task<string> ExportForCustomer(
            [FromServices] IProductServices productServices,
            [FromBody] ProductCustomerExportFilterModel filter,
            int customer_id)
        {
            var filePath = await productServices.ExportForCustomer(customer_id, filter);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("export_selected_supplier_prices/{supplierId}")]
        public async Task<string> ExportSuppliersPrices([FromServices] IProductServices productServices,
            int supplierId)
        {
            var filePath = await productServices.ExportProductSupplierPricesAsXlsx(supplierId);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] IProductServices productServices,
                int type,
                bool replaceMainSupplierWithNewAndDeactivateExisting, 
                int supplierId)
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
                        if (type == 1)
                        {
                            await productServices.ImportProducts(fullPath, replaceMainSupplierWithNewAndDeactivateExisting); // Products import
                        }
                        else if (type == 2)
                        {
                            await productServices.ImportProductSuppliers(fullPath); // Suppliers import
                        }
                        else if (type == 3)
                        {
                            if (supplierId > 0) await productServices.ImportSuppliersPrices(fullPath, supplierId); // Suppliers price import
                        }
                        else if (type == 4)
                        {
                            await productServices.ImportDefaultWarehouseLocations(fullPath); // warhouse locations import
                        }
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("get_product_info/{barcode}")]
        public async Task<ProductWrapper> GetProductInformation([FromServices] IOrderServices orderServices,
            string barcode)
        {
            var result = orderServices.GetProductDetails(barcode);
            if (result == null) return new ProductWrapper();
            else return await result;
        }

        [HttpGet]
        [Route("get_product/{barcode}")]
        public async Task<ActionResult<Product>> GetProduct(string barcode)
        {
            if (!string.IsNullOrEmpty(barcode))
            {
                var getProduct = await _dBRepository.GetSingle(x => x.Barcode == barcode || x.Number == barcode);
                return getProduct;
            }
            else return null;
        }

        [HttpGet]
        [Route("get_earning_and_discount/{id}")]
        public async Task<ActionResult<ProductEarningAndDiscount>> GetEarningAndAiscount(int id,
            int orderid,
            int offerid,
            [FromServices] IMapper mapper)
        {
            ProductEarningAndDiscount productEarningAndDiscount = new ProductEarningAndDiscount();
            var productObj = await _dBRepository.GetById(id);
            if (productObj != null)
            {
                List<ProductSearchModel> productSearchModels = new List<ProductSearchModel>();
                var productSearchModel = mapper.Map<ProductSearchModel>(productObj);
                productSearchModels.Add(productSearchModel);
                var productSearchModels1 = await setOrderEarningAndDiscountsForProducts(orderid, offerid, productSearchModels.AsEnumerable());
                if (productSearchModels1 != null && productSearchModels1.Count() > 0)
                {
                    var productItem = productSearchModels1.ToList()[0];
                    productEarningAndDiscount.EarningPercentageValue = productItem.EarningPercentageValue;
                    productEarningAndDiscount.DiscountPercentageValue = productItem.DiscountPercentageValue;
                }
            }
            return productEarningAndDiscount;
        }

        private string printerSize51_26Content(bool withPrice, bool withLocation)
        {
            string cmd = @"^XA
                        ^CI28^CF0,25
                        ^FO30,30,2^TBN,450,85^LS12^BCN,40,N,N^FD{barcode}^FS
                        ^CF0,28
                        ^FO28,80^TBN,400,85^LS12^FD{number}^FS
                        ^CF0,25
                        ^FO30,115^TBN,380,85^LS12^FD{name}^FS
                        ^CF0,45 
                        ^FO0,160
                        ^FB390,1,0,R,0
                        " + (withPrice ? @"^FD{price}^FS" : string.Empty) + @"
                        " + (withLocation ? @"^CF0,25
                        ^FO30,175^TBN,380,85^LS12^FD{location}^FS" : string.Empty) + @"
                        ^XZ";
            return cmd;
        }

        private string printerSize57_32Content(bool withPrice, bool withLocation)
        {
            string cmd = @"^XA
                        ^CI28^CF0,25
                        ^FO30,30,2^TBN,450,85^LS12^BCN,55,N,N^FD{barcode}^FS
                        ^CF0,25
                        ^FO28,95^TBN,400,85^LS12^FD{number}^FS
                        ^CF0,25
                        ^FO30,125^TBN,400,85^LS12^FD{name}^FS
                        ^CF0,50 
                        ^FO20,205
                        ^FB430,1,0,R,0
                        " + (withPrice ? @"^FD{price}^FS" : string.Empty) + @"
                        " + (withLocation ? @"^CF0,25
                        ^FO30,223^TBN,400,85^LS12^FD{location}^FS" : string.Empty) + @"
                        ^XZ";
            return cmd;
        }

        private string printerSize106_32Content(bool withPrice, bool withLocation)
        {
            string cmd = @"^XA
                        ^CI28^CF0,25
                        ^FO30,30,2^TBN,450,85^LS12^BCN,55,N,N^FD{barcode}^FS
                        ^CF0,35
                        ^FO28,95^TBN,750,85^LS12^FD{number}^FS
                        ^CF0,30
                        ^FO30,140^TBN,750,85^LS12^FD{name}^FS
                        ^CF0,65 
                        ^FO400,180
                        ^FB430,1,0,R,0
                        " + (withPrice ? @"^FD{price}^FS" : string.Empty) + @"
                        " + (withLocation ? @"^CF0,25
                        ^FO30,210^TBN,750,85^LS12^FD{location}^FS" : string.Empty) + @"
                        ^XZ";
            return cmd;
        }

        [HttpPost]
        [Route("generate_label_pdf")]
        public async Task<ActionResult<InvoicePreviewModal>> GenerateLabelPdf(ProductPrintLabelModel model,
            [FromServices] IMapper mapper,
            [FromServices] IDBRepository<WarehouseOrderItem> orderItemRepository,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productDefaultWarehouseLocationRepository)
        {
            if (model != null && model.ids != null && model.ids.Count > 0)
            {
                List<ProductPrintWithMeta> productsToPrint = new List<ProductPrintWithMeta>();
                if (model.is_from_supplierorder)
                {
                    var orderItems = await orderItemRepository.GetMultiple(x => model.ids.Contains(x.Id));
                    if (orderItems.Any())
                    {
                        var productIds = orderItems.Select(x => x.ProductId).ToList();
                        var products = await _dBRepository.GetMultiple(x => productIds.Contains(x.Id));
                        foreach (var item in orderItems)
                        {
                            var productModel = products.FirstOrDefault(x => x.Id == item.ProductId);
                            if (productModel != null)
                            {
                                productsToPrint.Add(new ProductPrintWithMeta() { Id = productModel.Id, Number = productModel.Number, Name = item.ProductText, SalesPrice = productModel.SalesPrice });
                            }
                        }
                    }
                }
                else
                {
                    var products = await _dBRepository.GetMultiple(x => model.ids.Contains(x.Id));
                    productsToPrint = mapper.Map<List<ProductPrintWithMeta>>(products);
                }

                // Fetch default locations if needed
                Dictionary<int, string> productLocations = new Dictionary<int, string>();
                if (model.with_standard_location)
                {
                    var productIds = productsToPrint.Select(p => p.Id).ToList();
                    var productsWithLocations = await productDefaultWarehouseLocationRepository.GetMultiple(x => productIds.Contains(x.ProductId));
                    if(productsWithLocations != null && productsWithLocations.Any())
                    {
                        var locationIds = productsWithLocations.Select(x => x.LocationId);
                        var warehouseLocations = await warehouseLocationRepository.GetMultiple(x => locationIds.Contains(x.Id));
                        if(warehouseLocations != null && warehouseLocations.Any())
                        {
                            foreach (var product in productsWithLocations)
                            {
                                if(productLocations.ContainsKey(product.ProductId)) continue; // in case there are multiple default locations for a product, we take the first one that comes in the list  
                                var defaultLocation = warehouseLocations.FirstOrDefault(x => x.Id == product.LocationId);
                                if (defaultLocation != null)
                                {
                                    var locationText = defaultLocation.Name ?? "";
                                    productLocations[product.ProductId] = locationText.Trim();
                                }
                            }
                        }
                    }
                }

                string content = string.Empty;
                int descriptionSize = 50;
                int numberSize = 30;

                switch (model.size)
                {
                    case PrinterSize.Small:
                        content = printerSize51_26Content(model.with_price, model.with_standard_location);
                        descriptionSize = 50;
                        numberSize = 30;
                        break;
                    case PrinterSize.Medium:
                        content = printerSize57_32Content(model.with_price, model.with_standard_location);
                        descriptionSize = 85;
                        numberSize = 32;
                        break;
                    case PrinterSize.Large:
                        content = printerSize106_32Content(model.with_price, model.with_standard_location);
                        descriptionSize = 90;
                        numberSize = 35;
                        break;
                    default:
                        break;
                }
                
                productsToPrint = productsToPrint.OrderBy(x => x.Number).ToList(); // to make sure the order of the products in the pdf is the same as the order of the ids sent from frontend

                StringBuilder pdfText = new StringBuilder();
                foreach (var item in productsToPrint)
                {
                    string currentRecord = content;
                    
                    var name = item.Name;
                    int lengthOfString = name.Length;
                    name = lengthOfString > descriptionSize ? name.Substring(0, descriptionSize) : name;

                    var numberValue = item.Number;
                    int lengthOfNumber = numberValue.Length;
                    numberValue = lengthOfNumber > numberSize ? numberValue.Substring(0, numberSize) : numberValue;

                    string salePrice = CommonHelper.FormatNumberToNorwegianFormat(item.SalesPrice ?? 0);
                    
                    string standardLocation = string.Empty;
                    if (model.with_standard_location && productLocations.ContainsKey(item.Id))
                    {
                        standardLocation = productLocations[item.Id];
                        // Truncate if too long
                        if (standardLocation.Length > descriptionSize)
                        {
                            standardLocation = standardLocation.Substring(0, descriptionSize);
                        }
                    }

                    currentRecord = currentRecord.Replace("{name}", name);
                    currentRecord = currentRecord.Replace("{barcode}", item.Number);
                    currentRecord = currentRecord.Replace("{number}", numberValue);
                    currentRecord = currentRecord.Replace("{price}", salePrice);
                    currentRecord = currentRecord.Replace("{location}", standardLocation);
                    pdfText.AppendLine(currentRecord);
                }

                // Create file directly in preview folder
                var domain = _authServices.GetDomain();
                var labelPreviewFolderPath = $"{_configuration["FilesStorageLocation"]}ProductLabelsPreview/{domain}/";

                // Delete 2 days old files
                CommonHelper.DeleteTempFiles(labelPreviewFolderPath, DateTime.Now.AddDays(-2), null, domain);

                if (!Directory.Exists(labelPreviewFolderPath))
                {
                    Directory.CreateDirectory(labelPreviewFolderPath);
                }

                string fileName = "image_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
                var filePath = Path.Combine(labelPreviewFolderPath, fileName);

                byte[] zpl = Encoding.UTF8.GetBytes(pdfText.ToString());

                // adjust print density (8dpmm), label width (4 inches), label height (6 inches), and label index (0) as necessary
                string width = model.width.ToString();
                if (width.Contains(","))
                {
                    width = width.Replace(",", ".");
                }
                string height = model.height.ToString();
                if (height.Contains(","))
                {
                    height = height.Replace(",", ".");
                }
                var url = $"http://api.labelary.com/v1/printers/8dpmm/labels/{width}x{height}/";
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.Accept = "application/pdf"; // omit this line to get PNG images back
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = zpl.Length;

                var requestStream = request.GetRequestStream();
                requestStream.Write(zpl, 0, zpl.Length);
                requestStream.Close();

                try
                {
                    var response = (HttpWebResponse)request.GetResponse();
                    var responseStream = response.GetResponseStream();
                    var fileStream = System.IO.File.Create(filePath);
                    responseStream.CopyTo(fileStream);
                    responseStream.Close();
                    fileStream.Close();
                }
                catch (Exception e)
                {
                    throw e;
                }

                InvoicePreviewModal previewModal = new InvoicePreviewModal();
                previewModal.Domain = domain;
                previewModal.FileName = Path.GetFileName(filePath);

                return previewModal;
            }
            else
            {
                throw new Exception("No ids found!");
            }
        }

        [HttpDelete]
        [Route("delete_label_preview/{filename}")]
        public ActionResult<bool> DeleteLabelPreview(string filename)
        {
            var labelPreviewFilePath = $"{_configuration["FilesStorageLocation"]}ProductLabelsPreview/{_authServices.GetDomain()}/";
            if (!Directory.Exists(labelPreviewFilePath)) return true;
            labelPreviewFilePath = labelPreviewFilePath + filename;
            if (System.IO.File.Exists(labelPreviewFilePath))
            {
                System.IO.File.Delete(labelPreviewFilePath);
            }
            return true;
        }

        // <summary>
        /// To get supplier article number of list of products
        /// </summary>
        /// <param name="product_ids">List of product ids</param>
        /// <param name="supplier_id">supplier id</param>
        [HttpPost]
        [Route("get_products_supplier_info")]
        public async Task<List<ProductWithSupplierModel>> GetProductsSupplierInfo(
            List<int> product_ids, int supplier_id) // , params 
        {
            List<ProductWithSupplierModel> productWithSuppliers = new List<ProductWithSupplierModel>();
            if (supplier_id > 0 && product_ids != null && product_ids.Count > 0)
            {
                foreach (var productId in product_ids)
                {
                    var productSupplier = await _productSupplierRepository.GetSingle(x => x.ProductId != null && x.ProductId == productId && x.SupplierId == supplier_id);
                    if (productSupplier != null)
                    {
                        ProductWithSupplierModel productWithSupplier = new ProductWithSupplierModel();
                        productWithSupplier.Id = productId;
                        productWithSupplier.SupplierArticleNumber = productSupplier.ArticleNumber;
                        productWithSuppliers.Add(productWithSupplier);
                    }
                }
            }
            return productWithSuppliers;
        }

        [HttpPost]
        [Route("read_workflow_and_productionorders")]
        public async Task<ActionResult<List<WorkflowAndProductionOrdersInfo>>> ReadWorkflowAndProductionOrders(
                                        [FromServices] IDBRepository<ProductionOrderItem> productionOrderItemRepo,
                                        [FromServices] IDBRepository<ProductionOrderItemHistory> productionOrderItemHistoryRepo,
                                        [FromServices] IDBRepository<ProductionOrder> productionOrderRepo,
                                        [FromServices] IDBRepository<ProductWorkFlow> productionWorkflowRepo,
                                        [FromServices] IDBRepository<Order> orderRepo,
                                        [FromServices] IDBRepository<ProductUnit> productUntiRepo,
                                        [FromServices] IDBRepository<ProductionProduct> productionProductRepo,
                                        [FromBody] ProductWithProdcutionOrders_FilterModel model)
        {
            var results = new List<WorkflowAndProductionOrdersInfo>();
            var allProductionProducts = await productionProductRepo.GetAllWithProjection<DTO_ProductionProductSimplifiedModel>(); // x => productIds.Contains(x.Product_Id) 

            if (model != null && model.Workflow_Ids != null && model.Workflow_Ids.Any())
            {
                allProductionProducts = allProductionProducts.Where(x => model.Workflow_Ids.Contains(x.Workflow_Id ?? 0));
            }

            if (allProductionProducts != null && allProductionProducts.Any())
            {
                var productionProductOrderIds = allProductionProducts.Select(x => x.Order_Id).Distinct().ToList();
                
                var allProductionOrders = await productionOrderRepo.GetMultipleWithProjection<DTO_ProductionOrderSimplifiedModelWithResponsibleAndParticipant>(x => productionProductOrderIds.Contains(x.Id));
                var allProductionOrderItems = await productionOrderItemRepo.GetAllWithProjection<DTO_ProductionOrderItemSimplifiedModelAndStatus>();

                IEnumerable<DTO_OrderSimplifiedModelWithName> saleOrders = null;
                if (allProductionOrders != null && allProductionOrders.Any())
                {
                    var saleOrderIds = allProductionOrders.Select(x => x.SaleOrderId ?? 0).Where(x => x > 0).ToList();
                    if (saleOrderIds != null && saleOrderIds.Any())
                    {
                        saleOrders = await orderRepo.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithName>(x => saleOrderIds.Contains(x.Id));
                    }
                }

                // var allUnits = await productUntiRepo.GetAll();
                var allWorkflows = await productionWorkflowRepo.GetAll();

                var productIds = allProductionProducts.Select(x => x.Product_Id).Distinct().ToList();
                var allProducts = await _dBRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithNameNumberAndWorkflow>(x => productIds.Contains(x.Id));
                
                foreach (var worklow in allWorkflows)
                {
                    var result = new WorkflowAndProductionOrdersInfo()
                    {
                        Workflow_Id = worklow.Id,
                        WorkFlow_Name = worklow.Name,
                        ProductionOrders = new List<ProductionOrderWithSaleOrder>()
                    };

                    var sameWorkflowProductionProducts = allProductionProducts.Where(x => x.Workflow_Id == worklow.Id);
                    if (sameWorkflowProductionProducts != null && sameWorkflowProductionProducts.Any())
                    {
                        //
                        var sameWolkflowProductionOrderIds = sameWorkflowProductionProducts.Select(x => x.Order_Id).Distinct().ToList();
                        var sameWolkflowProductionOrders = allProductionOrders.Where(x => sameWolkflowProductionOrderIds.Contains(x.Id)).ToList();
                        //
                        var sameWolkflowProductionProductIds = sameWorkflowProductionProducts.Select(x => x.Id).Distinct().ToList();
                        var sameWolkflowProductionOrderItems = allProductionOrderItems.Where(x => sameWolkflowProductionProductIds.Contains(x.ProductionItemId ?? 0)).ToList();

                        foreach (var productionOrder in sameWolkflowProductionOrders)
                        {
                            var productionOrderForResult = new ProductionOrderWithSaleOrder() 
                            {
                                Id = productionOrder.Id,
                                Number = productionOrder.Number,
                                SaleOrderId = productionOrder.SaleOrderId,
                                ResponsibleId = productionOrder.ResponsibleId,
                                Participants = productionOrder.Participants
                            };
                            if (productionOrder.SaleOrderId != null && productionOrder.SaleOrderId > 0)
                            {
                                var saleOrder = saleOrders.FirstOrDefault(x => x.Id == productionOrder.SaleOrderId);
                                if (saleOrder != null)
                                {
                                    //
                                    productionOrderForResult.SaleOrder_Number = saleOrder.Number;
                                    productionOrderForResult.SaleOrder_Name = saleOrder.Name;
                                    productionOrderForResult.SaleOrderId = saleOrder.Id;
                                }
                            }

                            var productionProducts = sameWorkflowProductionProducts.Where(x => x.Order_Id == productionOrder.Id);
                            var productionOrderItems = sameWolkflowProductionOrderItems.Where(x => x.Order_Id == productionOrder.Id);

                            productionOrderForResult.Total_Products = productionProducts.Count();
                            productionOrderForResult.Total_Completed_Products = 0;

                            foreach (var prodctionProdcut in productionProducts) 
                            {
                                var orderItems = productionOrderItems.Where(x => x.ProductionItemId == prodctionProdcut.Id);
                                
                                var startedProducts = new List<ProductionItemSimplifiedWithWorkFlowId>();
                                var notStartedProducts = new List<ProductionItemSimplifiedWithWorkFlowId>();

                                if (orderItems != null && orderItems.Any())
                                {
                                    productionOrderForResult.Total_Completed_Products += orderItems.Where(x => x.Production_State == Constants.PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_COMPLETED).Count();
                                }
                            }

                            result.ProductionOrders.Add(productionOrderForResult);
                        }
                    }

                    results.Add(result);
                }
            }
            return results;
        }

        /*[HttpPost]
        [Route("get_products_with_production_orders")]
        public async Task<ActionResult<List<ProductWithProdcutionOrders>>> GetProductsWithProductionOrders(
                                        [FromServices] IDBRepository<ProductionOrderItem> productionOrderItemRepo,
                                        [FromServices] IDBRepository<ProductionOrderItemHistory> productionOrderItemHistoryRepo,
                                        [FromServices] IDBRepository<ProductionOrder> productionOrderRepo,
                                        [FromServices] IDBRepository<ProductWorkFlow> productionWorkflowRepo,
                                        [FromServices] IDBRepository<Order> orderRepo,
                                        [FromServices] IDBRepository<ProductUnit> productUntiRepo,
                                        [FromServices] IDBRepository<ProductionProduct> productionProductRepo,
                                        [FromBody] ProductWithProdcutionOrders_FilterModel model)
        {
            var result = new List<ProductWithProdcutionOrders>();

            var productsHavingWorkflows = await _dBRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithNameNumberAndWorkflow>(x => x.Workflow_Id != null && x.Workflow_Id > 0);


            if (model != null)
            {
                if (model.Workflow_Ids != null && model.Workflow_Ids.Any())
                {
                    productsHavingWorkflows = productsHavingWorkflows.Where(x => model.Workflow_Ids.Contains(x.Workflow_Id ?? 0));
                }
            }

            if (productsHavingWorkflows != null && productsHavingWorkflows.Any())
            {
                var allUnits = await productUntiRepo.GetAll();

                var productWorkflowIds = productsHavingWorkflows.Select(x => x.Workflow_Id ?? 0).ToList();
                var productWorkflows = await productionWorkflowRepo.GetMultiple(x => productWorkflowIds.Contains(x.Id));

                var productIds = productsHavingWorkflows.Select(x => x.Id).ToList();

                var allProductionProducts = await productionProductRepo.GetMultipleWithProjection<DTO_ProductionProductSimplifiedModel>(x => productIds.Contains(x.Product_Id));
                var productionOrderItems = await productionOrderItemRepo.GetMultipleWithProjection<DTO_ProductionOrderItemSimplifiedModelAndStatus>(x => productIds.Contains(x.Product_Id));
                var productOrderItemHistories = await productionOrderItemHistoryRepo.GetMultipleWithProjection<DTO_ProductionOrderItemHistorySimplifiedModelWithUserIdAndDate>(x => productIds.Contains(x.Product_Id));


                var productionOrders = new List<DTO_ProductionOrderSimplifiedModelWithResponsibleAndParticipant>();
                var productionProducts = new List<DTO_ProductionProductSimplifiedModel>();
                var saleOrders = new List<DTO_OrderSimplifiedModelWithNameAndResponsibleAndParticipantState>();

                if (allProductionProducts != null && allProductionProducts.Any())
                {
                    productionProducts = allProductionProducts.ToList();

                    var productionOrderIds = allProductionProducts.Select(x => x.Order_Id).Distinct().ToList();
                    var productionOrdersEnum = await productionOrderRepo.GetMultipleWithProjection<DTO_ProductionOrderSimplifiedModelWithResponsibleAndParticipant>(x => productionOrderIds.Contains(x.Id));

                    if (productionOrdersEnum != null && productionOrdersEnum.Any())
                    {
                        productionOrders = productionOrdersEnum.ToList();

                        var saleOrderIds = productionOrders.Select(x => x.SaleOrderId ?? 0).Where(x => x > 0).ToList();
                        if (saleOrderIds != null && saleOrderIds.Any())
                        {
                            var saleOrdersEnum = await orderRepo.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithNameAndResponsibleAndParticipantState>(x => saleOrderIds.Contains(x.Id));
                            if (saleOrdersEnum != null && saleOrdersEnum.Any())
                            {
                                saleOrders = saleOrdersEnum.ToList();
                            }
                        }

                    }

                }

                foreach (var product in productsHavingWorkflows)
                {
                    var productViewModel = JsonConvert.DeserializeObject<ProductWithProdcutionOrders>(JsonConvert.SerializeObject(product));

                    //
                    var workFlowObj = productWorkflows.FirstOrDefault(x => x.Id == product.Workflow_Id);
                    productViewModel.WorkFlow_Name = workFlowObj?.Name;

                    //
                    var unitObj = allUnits.FirstOrDefault(x => x.Id == product.UnitId);
                    productViewModel.Unit_Name = unitObj?.Name;

                    productViewModel.ProductionOrders = new List<ProductionOrderWithSaleOrder>();

                    var sameProductProductionProducts = productionProducts.Where(x => x.Product_Id == product.Id);

                    if (sameProductProductionProducts != null && sameProductProductionProducts.Any())
                    {
                        var sameProductionOrderIds = sameProductProductionProducts.Select(x => x.Order_Id).ToList();

                        if (sameProductionOrderIds != null && sameProductionOrderIds.Any())
                        {
                            var sameProductionOrders = productionOrders.Where(x => sameProductionOrderIds.Contains(x.Id)).ToList();

                            if (sameProductionOrders != null && sameProductionOrders.Any())
                            {
                                foreach (var productionOrder in sameProductionOrders)
                                {
                                    var productionOrderWithSaleOrderInfo = JsonConvert.DeserializeObject<ProductionOrderWithSaleOrder>(JsonConvert.SerializeObject(productionOrder));


                                    var prodctionProdcuts = productionProducts.Where(x => x.Order_Id == productionOrder.Id);

                                    productionOrderWithSaleOrderInfo.Started_Products = new List<ProductionItemSimplifiedWithWorkFlowId>();
                                    productionOrderWithSaleOrderInfo.Not_Started_Products = new List<ProductionItemSimplifiedWithWorkFlowId>();

                                    foreach (var prodctionProdcut in prodctionProdcuts)
                                    {
                                        // started products
                                        var prodctionProdcutViewModel = new ProductionItemSimplifiedWithWorkFlowId()
                                        {
                                            Id = prodctionProdcut.Id,
                                            Quantity = prodctionProdcut.Quantity,
                                            Product_Id = prodctionProdcut.Product_Id,
                                            Items = new List<DTO_ProductionOrderItemSimplifiedModelAndStatus>()
                                        };

                                        var actualProductObj = productsHavingWorkflows.First(x => x.Id == prodctionProdcut.Product_Id);
                                        if (actualProductObj != null)
                                        {
                                            prodctionProdcutViewModel.Workflow_Id = actualProductObj.Workflow_Id;
                                        }

                                        var orderItems = productionOrderItems.Where(x => x.ProductionItemId == prodctionProdcut.Id);

                                        if (orderItems != null && orderItems.Any())
                                        {
                                            foreach (var orderItem in orderItems)
                                            {
                                                var startedRowItem = new DTO_ProductionOrderItemSimplifiedModelAndStatus
                                                {
                                                    // Status = orderItem.Status,
                                                    // In_Production = orderItem.In_Production,
                                                    // Produced = orderItem.Produced,
                                                    Id = orderItem.Id,
                                                    Production_State = orderItem.Production_State
                                                    // Date_On = orderItem.Date_On,
                                                    // User_Id = orderItem.User_Id
                                                };

                                                // last history for an row
                                                //var productOrderItemRecentHistory = productOrderItemHistories.Where(x => x.ProductionOrderItem_Id == orderItem.Id).OrderByDescending(x => x.Id).FirstOrDefault();

                                                //if (productOrderItemRecentHistory != null)
                                                //{
                                                //    startedRowItem.Last_Updated_On = productOrderItemRecentHistory.Created_On;
                                                //    startedRowItem.Last_Updated_By = productOrderItemRecentHistory.User_Id;
                                                //}

                                                prodctionProdcutViewModel.Items.Add(startedRowItem);
                                            }

                                            productionOrderWithSaleOrderInfo.Started_Products.Add(prodctionProdcutViewModel);
                                        }
                                        else
                                        {
                                            productionOrderWithSaleOrderInfo.Not_Started_Products.Add(prodctionProdcutViewModel);
                                        }
                                    }

                                    if (productionOrder.SaleOrderId != null && productionOrder.SaleOrderId > 0)
                                    {
                                        var saleOrderObj = saleOrders.FirstOrDefault(x => x.Id == productionOrder.SaleOrderId);
                                        if (saleOrderObj != null)
                                        {
                                            productionOrderWithSaleOrderInfo.SaleOrder_Number = saleOrderObj.Number;
                                            productionOrderWithSaleOrderInfo.SaleOrder_Name = saleOrderObj.Name;
                                            // productionOrderWithSaleOrderInfo.SaleOrder_Participant = saleOrderObj.Participant_Status;
                                            // productionOrderWithSaleOrderInfo.SaleOrder_Responsible = saleOrderObj.Responsible_Status;
                                        }
                                    }

                                    productViewModel.ProductionOrders.Add(productionOrderWithSaleOrderInfo);
                                }
                            }

                        }
                    }

                    result.Add(productViewModel);
                }
            }
            return result;
        }*/

        [HttpGet]
        [Route("get_workflow_states/{id}")]
        public async Task<ActionResult<List<string>>> GetWFStatesAsync(
            [FromServices] IDBRepository<ProductWorkFlow> _workFlowRepo,
            int id)
        {
            List<string> states = new List<string>();
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null && obj.Workflow_Id != null)
            {
                var wfObj = await _workFlowRepo.GetSingle(x => x.Id == obj.Workflow_Id);
                if (wfObj != null && !string.IsNullOrEmpty(wfObj.States))
                {
                    states = JsonConvert.DeserializeObject<List<string>>(wfObj.States);
                }
            }
            return states;
        }

        [HttpGet]
        [Route("check_if_alternativenumbers_enabled")]
        public async Task<ActionResult<bool>> IsAlternativeNumbersEnabled(
            [FromServices] IDBRepository<FieldCustomization> _fieldCustomizationRepo,
            int id)
        {
            var fieldCustomization = await _fieldCustomizationRepo.GetSingle(x => x.Module == Constants.PRODUCT && x.FieldName == Constants.FIELD_NAME_ALTERNATIVE_NUMBERS && x.IsVisible == true);
            return fieldCustomization != null;
        }

        private async Task<bool> canDeleteProduct(Product obj)
        {
            var stocks = await _stocksRepository.GetMultiple(x => x.ProductId == obj.Id);
            if (stocks != null && stocks.Count() > 0 && stocks.Any(x => x.OnStock > 0))
            {
                throw new Exception("Product is in stock!");
            }

            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Product_Id != null && x.Product_Id == obj.Id);
            if (orderOverviews != null && orderOverviews.Count() > 0)
            {
                throw new Exception("Product is in use!");
            }

            var warehouseItems = await _warehouseOrderItemsRepository.GetMultiple(x => x.ProductId == obj.Id);
            if (orderOverviews != null && orderOverviews.Count() > 0)
            {
                throw new Exception("Product is in use!");
            }

            return true;
        }

        private async Task<bool> canCreateEditProduct()
        {
            //13.11.2024 - dont this since the windows service syncing is failing
            //var _enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            //if(_enabledIntegrations != null && _enabledIntegrations.Contains(Integrations.VISMA_LAKKS))
            //{
            //    throw new Exception("Product create/edit is not allowed!");
            //}
            return true;
        }

    }
}