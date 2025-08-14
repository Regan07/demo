using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Avalia.Urdal.BLL.Models.OpencartWrapper;
using static Avalia.Urdal.BLL.Models.ShopboxWrapper;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.API.Services
{
    public class ShopboxServices : IShopboxServices
    {
        private readonly IDBRepository<ShopboxConfiguration> _shopboxConfigManipulations;
        private readonly IDBRepository<ProductCategory> _productCategoryManipulations;
        private readonly IDBRepository<ProductUnit> _productUnitManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly string _dbName = null;

        public ShopboxServices(IDBRepository<ShopboxConfiguration> shopboxConfigManipulations,
            IDBRepository<ProductCategory> productCategoryManipulations,
            IDBRepository<ProductUnit> productUnitManipulations,
            IDBRepository<Stock> stockManipulations,
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            ISmtpMailboxServices smtpMailboxServices,
            IDBRepository<Product> productsRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            AuthService authService)
        {
            _productUnitManipulations = productUnitManipulations;
            _stockManipulations = stockManipulations;
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpMailboxServices = smtpMailboxServices;
            _connectionStringProvider = connectionStringProvider;
            _productCategoryManipulations = productCategoryManipulations;
            _shopboxConfigManipulations = shopboxConfigManipulations;
            _productsRepository = productsRepository;
            _customerAddressRepository = customerAddressRepository;
            _dbName = authService.GetDbName();
        }

        public ShopboxServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ISmtpConfiguration smtpConfiguration,
            Tenant tenant)
        {
            _configuration = configuration;
            _dbName = tenant.DBName;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpMailboxServices = new SmtpMailboxServices(smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productUnitManipulations = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _stockManipulations = new DBRepository<Stock>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productCategoryManipulations = new DBRepository<ProductCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _shopboxConfigManipulations = new DBRepository<ShopboxConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productsRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public async Task<List<ShopboxProduct>> GetProducts()
        {
            var shopboxConfig = await getShopboxConfiguration();
            var result = new List<ShopboxProduct>();

            var url = $"products?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";

            ServiceCallHelper<ShopboxApiResult<ShopboxProduct>> serviceCall =
                new ServiceCallHelper<ShopboxApiResult<ShopboxProduct>>(shopboxConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                result = serviceCall.Response.data;
                return result;
            }

            return result;
        }
        public async Task<ShopboxProduct> GetShopboxProducts(int shopboxId)
        {
            var shopboxConfig = await getShopboxConfiguration();

            var url = $"products/{shopboxId}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";

            ServiceCallHelper<ShopboxProduct> serviceCall =
                new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                return serviceCall.Response;
            }
            return null;
        }

        public async Task<List<ShopboxCustomerViewModel>> GetCustomers()
        {
            var shopboxConfig = await getShopboxConfiguration();
            var url = $"customers?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            var result = new List<ShopboxCustomerViewModel>();
            ServiceCallHelper<ShopboxApiResult<ShopboxCustomerViewModel>> serviceCall =
                new ServiceCallHelper<ShopboxApiResult<ShopboxCustomerViewModel>>(shopboxConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                result = serviceCall.Response.data;
                return result;
            }

            return result;
        }

        private List<ShopboxProductTax> getTaxes(ShopboxConfiguration shopboxConfig)
        {
            var result = new List<ShopboxProductTax>();
            var url = $"taxes?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";

            ServiceCallHelper<ShopboxApiResult<ShopboxProductTax>> serviceCall =
                new ServiceCallHelper<ShopboxApiResult<ShopboxProductTax>>(shopboxConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                result = serviceCall.Response.data;
                return result;
            }

            return result;
        }

        public async Task<List<ShopboxProductCategory>> GetCategories()
        {
            var shopboxConfig = await getShopboxConfiguration();
            var result = new List<ShopboxProductCategory>();
            var url = $"tags?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";

            ServiceCallHelper<ShopboxApiResult<ShopboxProductCategory>> serviceCall =
                new ServiceCallHelper<ShopboxApiResult<ShopboxProductCategory>>(shopboxConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                result = serviceCall.Response.data;
                return result;
            }

            return result;
        }

        public async Task<List<ShopboxBasketModel>> GetBaskets()
        {
            var shopboxConfig = await getShopboxConfiguration();

            List<ShopboxBasketModel> shopboxBaskets = new List<ShopboxBasketModel>();
            var url = $"baskets?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";//8123538

            ServiceCallHelper<ShopboxApiResult<ShopboxBasketModel>> serviceCall =
                new ServiceCallHelper<ShopboxApiResult<ShopboxBasketModel>>(shopboxConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                var records = serviceCall.Response;
                var baskets = records.data;
                if (baskets != null)
                {
                    foreach (var item in baskets)
                    {
                        url = $"baskets/{item.uid}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";

                        ServiceCallHelper<ShopboxBasketModel> singleObjResponse =
                            new ServiceCallHelper<ShopboxBasketModel>(shopboxConfig.BaseUrl, url, null, false);
                        if (singleObjResponse.Response != null)
                        {
                            shopboxBaskets.Add(singleObjResponse.Response);
                        }
                    }
                }
            }

            return shopboxBaskets;
        }

        private List<ShopboxUnit> getUnits(ShopboxConfiguration shopboxConfig)
        {
            var result = new List<ShopboxUnit>();
            var url = $"products/units?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";

            ServiceCallHelper<ShopboxApiResult<ShopboxUnit>> serviceCall =
                new ServiceCallHelper<ShopboxApiResult<ShopboxUnit>>(shopboxConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                result = serviceCall.Response.data;
                return result;
            }

            return result;
        }

        public async Task<ShopboxCustomerViewModel> CreateOrUpdateCustomer(Customer company)
        {
            var shopboxConfig = await getShopboxConfiguration();
            ShopboxCustomerCreateUpdateModel customer = new ShopboxCustomerCreateUpdateModel();
            customer.address = new ShopboxAddress();

            //var address = await _customerAddressRepository.GetSingle(x => x.Customer_Id == company.Id && x.IsDefault != null && (bool)x.IsDefault);
            //if (address == null)
            //{
            //    address = await _customerAddressRepository.GetSingle(x => x.Customer_Id == company.Id);
            //}
            if (!string.IsNullOrEmpty(company.Address))
            {
                customer.address.street_name = company.Address;
                customer.address.city_name = company.City;
                customer.address.zip_code = company.PostCode;
            }

            customer.client = shopboxConfig.Client;
            customer.name = company.Name;
            customer.mail = company.Email;
            customer.phone = company.Phone;
            if (company.IsCustomer ?? false) // this is IsEnterprise on UI, if so then set to "Busniess" on Shopbox!
            {
                customer.account_type = 2;
                customer.type = 2;
                customer.vat_no = company.OrganizationNumber;
            }
            else
            {
                customer.account_type = 1;
                customer.type = 1;
            }
            customer.custom_number = company.Custom_Number.ToString();

            var url = $"customers?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            bool isPut = false;
            if (company.Shopbox_Id != null && company.Shopbox_Id != 0)
            {
                isPut = true;
                customer.uid = (int)company.Shopbox_Id;
                url = $"customers/{company.Shopbox_Id}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            }

            ServiceCallHelper<ShopboxCustomerViewModel> serviceCall =
                new ServiceCallHelper<ShopboxCustomerViewModel>(shopboxConfig.BaseUrl, url, null, customer, isPut);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
                return newObj;
            }
            return null;
        }

        public async Task DeleteCustomer(int shopboxId)
        {
            var shopboxConfig = await getShopboxConfiguration();
            //delete it
            var url = $"customers/{shopboxId}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            ServiceCallHelper<ShopboxProduct> serviceCall =
                new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, true);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
            }
        }

        public async Task<ShopboxProduct> CreateOrUpdateProduct(Product product)
        {
            var shopboxConfig = await getShopboxConfiguration();
            ShopboxProduct model = new ShopboxProduct();
            model.client = shopboxConfig.Client;
            decimal sellingPrice = product.SalesPriceIncVat ?? 0; // product.RetailPrice_Inc_Vat ?? 0
            decimal stockPrice = product.CostPrice ?? 0; // product.NetPrice ?? 0
            int productCategoryId = product.CategoryId ?? 0;

            model.code = product.Barcode ?? "";
            model.sku_code = product.Number;
            model.description = !string.IsNullOrEmpty(model.description) ? model.description : product.Name;

            model.color = "2ead44";//green

            model.name = !string.IsNullOrEmpty(product.ShortName) ? product.ShortName : product.Name;
            model.official_name = product.Name;
            model.kitchen_name = product.Name;
            model.quantity = 1;
            model.is_visible = 1;
            sellingPrice = sellingPrice * 100;
            model.selling_price = Convert.ToInt32(sellingPrice);
            stockPrice = stockPrice * 100;
            model.stock_price = Convert.ToInt32(stockPrice);
            model.weight = product.Weight ?? 0;

            if (productCategoryId != 0)
            {
                var categoryObj = await _productCategoryManipulations.GetSingle(x => x.Id == productCategoryId);
                if (categoryObj != null)
                {
                    if (categoryObj.Shopbox_Id != null)
                    {
                        model.tag = categoryObj.Shopbox_Id ?? 0;// product category
                    }
                    else
                    {
                        var resultObj = await CreateOrUpdateCategory(categoryObj);
                        if (resultObj != null)
                        {
                            categoryObj.Shopbox_Id = resultObj.uid;
                            await _productCategoryManipulations.Update(categoryObj);
                            model.tag = resultObj.uid;
                        }
                    }
                }
            }
            else
            {
                throw new Exception("Category is must for shopbox integration");
            }
            var stockObj = await _stockManipulations.GetSingle(x => x.Id == product.Id);
            if (stockObj != null)
            {
                model.quantity = stockObj.OnStock;
            }

            var taxes = getTaxes(shopboxConfig);
            if (taxes != null && taxes.Count > 0 && product.VATId != null)
            {
                var taxObj = taxes.FirstOrDefault(x => x.percentage == (float)product.VATId * 100);
                if (taxObj != null)
                {
                    model.tax = taxObj.uid;
                    model.tax_in_stay = taxObj.uid;
                }
            }

            var units = getUnits(shopboxConfig);
            if (units != null && units.Count > 0)
            {
                var unitObj = await _productUnitManipulations.GetSingle(x => x.Id == product.UnitId);
                if (unitObj != null)
                {
                    var sbUnitObj = units.FirstOrDefault(x => x.name.ToLower() == unitObj.Name.ToLower());
                    if (sbUnitObj != null)
                    {
                        model.unit = sbUnitObj.uid;
                    }
                }
            }

            if (product.IsActive != null && (bool)product.IsActive)
            {
                var url = $"products?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
                bool isPut = false;
                if (product.Shopbox_Id != null && product.Shopbox_Id != 0)
                {
                    isPut = true;
                    model.uid = (int)product.Shopbox_Id;
                    url = $"products/{product.Shopbox_Id}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
                }

                ServiceCallHelper<ShopboxProduct> serviceCall =
                    new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, model, isPut);
                if (serviceCall.Response != null)
                {
                    var newObj = serviceCall.Response;
                    return newObj;
                }
            }
            else if (product.Shopbox_Id != null)
            {
                //delete it
                var url = $"products/{product.Shopbox_Id}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
                ServiceCallHelper<ShopboxProduct> serviceCall =
                    new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, true);
                if (serviceCall.Response != null)
                {
                    var newObj = serviceCall.Response;

                    // if it is removed then, mark the reference null!
                    product.Shopbox_Id = null;
                    await _productsRepository.Update(product);

                    return newObj;
                }
            }

            return null;
        }

        public async Task CreateOrUpdateMultipleProducts(List<Product> products)
        {
            var shopboxConfig = await getShopboxConfiguration();
            var allUnits = await _productUnitManipulations.GetAll();
            var taxes = getTaxes(shopboxConfig);
            var units = getUnits(shopboxConfig);
            var allStocks = await _stockManipulations.GetAll();
            var allCategories = await _productCategoryManipulations.GetAll();
            var errorMsg = new List<string>();
            errorMsg.Add("While Shopbox product syncing, Issue occured for following products :");
            foreach (var product in products)
            {
                var error = $"<br/ >  <br/ > Product - Number:{product.Number} & Name: {product.Name} <br />";
                try
                {

                    ShopboxProduct model = new ShopboxProduct();
                    model.client = shopboxConfig.Client;
                    decimal sellingPrice = product.SalesPriceIncVat ?? 0; // product.RetailPrice_Inc_Vat ?? 0
                    decimal stockPrice = product.CostPrice ?? 0; // product.NetPrice ?? 0
                    int productCategoryId = product.CategoryId ?? 0;

                    model.code = product.Barcode ?? "";
                    model.sku_code = product.Number;
                    model.description = !string.IsNullOrEmpty(model.description) ? model.description : product.Name;

                    model.color = "2ead44";//green

                    model.name = !string.IsNullOrEmpty(product.ShortName) ? product.ShortName : product.Name;
                    model.official_name = product.Name;
                    model.kitchen_name = product.Name;
                    model.quantity = 1;
                    model.is_visible = 1;
                    sellingPrice = sellingPrice * 100;
                    model.selling_price = Convert.ToInt32(sellingPrice);
                    stockPrice = stockPrice * 100;
                    model.stock_price = Convert.ToInt32(stockPrice);
                    model.weight = product.Weight ?? 0;

                    if (productCategoryId != 0)
                    {
                        var categoryObj = allCategories.FirstOrDefault(x => x.Id == productCategoryId);
                        if (categoryObj != null)
                        {
                            if (categoryObj.Shopbox_Id != null)
                            {
                                model.tag = categoryObj.Shopbox_Id ?? 0;// product category
                            }
                            else
                            {
                                var resultObj = await CreateOrUpdateCategory(categoryObj);
                                if (resultObj != null)
                                {
                                    categoryObj.Shopbox_Id = resultObj.uid;
                                    await _productCategoryManipulations.Update(categoryObj);
                                    model.tag = resultObj.uid;
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("Category is must for shopbox integration");
                    }
                    var stockObj = allStocks.FirstOrDefault(x => x.Id == product.Id);
                    if (stockObj != null)
                    {
                        model.quantity = stockObj.OnStock;
                    }

                    if (taxes != null && taxes.Count > 0 && product.VATId != null)
                    {
                        var taxObj = taxes.FirstOrDefault(x => x.percentage == (float)product.VATId * 100);
                        if (taxObj != null)
                        {
                            model.tax = taxObj.uid;
                            model.tax_in_stay = taxObj.uid;
                        }
                    }


                    if (units != null && units.Count > 0)
                    {
                        var unitObj = allUnits.FirstOrDefault(x => x.Id == product.UnitId);
                        if (unitObj != null)
                        {
                            var sbUnitObj = units.FirstOrDefault(x => x.name.ToLower() == unitObj.Name.ToLower());
                            if (sbUnitObj != null)
                            {
                                model.unit = sbUnitObj.uid;
                            }
                        }
                    }

                    if (product.IsActive != null && (bool)product.IsActive)
                    {
                        var url = $"products?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
                        bool isPut = false;
                        if (product.Shopbox_Id != null && product.Shopbox_Id != 0)
                        {
                            isPut = true;
                            model.uid = (int)product.Shopbox_Id;
                            url = $"products/{product.Shopbox_Id}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
                        }

                        ServiceCallHelper<ShopboxProduct> serviceCall =
                            new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, model, isPut);
                        if (serviceCall.Response != null)
                        {
                            var newObj = serviceCall.Response;
                            if (newObj != null)
                            {
                                product.Shopbox_Id = newObj.uid;
                                product.LastModifiedFromSB = CommonHelper.UnixTimeStampToDateTime(newObj.tstamp);
                                await _productsRepository.Update(product);
                            }
                        }
                    }
                    else if (product.Shopbox_Id != null)
                    {
                        //delete it
                        var url = $"products/{product.Shopbox_Id}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
                        ServiceCallHelper<ShopboxProduct> serviceCall =
                            new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, true);
                        if (serviceCall.Response != null)
                        {
                            var newObj = serviceCall.Response;
                        }
                    }

                    Thread.Sleep(2000);//sleep for 2 secs

                }
                catch (Exception ex)
                {
                    errorMsg.Add($"{error} <br/> Message : {ex.Message} <br /> Detail : {ex.ToString()}");
                }

            }
            if (errorMsg.Count > 1)
            {
                var body = errorMsg.Aggregate((a, b) => a + " " + b);
                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                var to = _configuration["Responsible_Persons"].Split(';').Select(mail => mail.Trim()).ToList();
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, new List<string>(), new List<string>(), "Important - Issues occured while product import", body, null);
            }

        }

        public async Task DeleteProduct(int shopboxId)
        {
            var shopboxConfig = await getShopboxConfiguration();
            //delete it
            var url = $"products/{shopboxId}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            ServiceCallHelper<ShopboxProduct> serviceCall =
                new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, true);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
            }
        }

        public async Task RestoreProduct(int shopboxId)
        {
            var shopboxConfig = await getShopboxConfiguration();
            try
            {
                var url = $"archived/restore?client={shopboxConfig.Client}&entityTypeId=1&uid={shopboxId}&lang=en&accessToken={shopboxConfig.AccessToken}";
                ShopboxClient shopboxClient = new ShopboxClient();
                shopboxClient.client = shopboxConfig.Client;
                ServiceCallHelper<ShopboxProductCategory> serviceCall =
                    new ServiceCallHelper<ShopboxProductCategory>(shopboxConfig.BaseUrl, url, null, shopboxClient, true);

            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError(ex.ToString());
                throw null;
            }
        }

        public async Task<ShopboxProductCategory> CreateOrUpdateCategory(ProductCategory category)
        {
            var shopboxConfig = await getShopboxConfiguration();
            ShopboxProductCategory model = new ShopboxProductCategory();
            model.client = shopboxConfig.Client;
            model.name = category.Name;

            var url = $"tags?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            bool isPut = false;
            if (category.Shopbox_Id != null && category.Shopbox_Id != 0)
            {
                isPut = true;
                model.uid = (int)category.Shopbox_Id;
                url = $"tags/{category.Shopbox_Id}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            }

            ServiceCallHelper<ShopboxProductCategory> serviceCall =
                new ServiceCallHelper<ShopboxProductCategory>(shopboxConfig.BaseUrl, url, null, model, isPut);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
                return newObj;
            }
            return null;
        }

        public async Task DeleteCategory(int shopboxId)
        {
            var shopboxConfig = await getShopboxConfiguration();
            //delete it
            var url = $"tags/{shopboxId}?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
            ServiceCallHelper<ShopboxProduct> serviceCall =
                new ServiceCallHelper<ShopboxProduct>(shopboxConfig.BaseUrl, url, null, true);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
            }
        }

        public async Task AddProductStock(string dbName, int productId, int quantity)
        {
            var tenant = await getTenantByDbName(dbName);
            DBRepository<ShopboxConfiguration> shopboxConfigManipulations = new DBRepository<ShopboxConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var shopboxConfig = await shopboxConfigManipulations.GetSingle(x => x.Id > 0);
            if (shopboxConfig == null)
            {
                throw new Exception("No Shopbox Configuration Found!");
            }
            try
            {
                ShopboxProductStock stock = new ShopboxProductStock();
                stock.branch = shopboxConfig.Branch;
                stock.product = productId;
                //stock.product_variance = null;
                stock.quantity = quantity;
                stock.note = "Stock adjusted";
                var url = $"product-inventories?client={shopboxConfig.Client}&accessToken={shopboxConfig.AccessToken}";
                ServiceCallHelper<ShopboxProductStock> serviceCall =
                    new ServiceCallHelper<ShopboxProductStock>(shopboxConfig.BaseUrl, url, null, stock, false);
                if (serviceCall.Response != null)
                {
                    var newObj = serviceCall.Response;
                }
            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError(ex.ToString());
            }
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task<bool> OnProduct_ImportShopBox(List<Product> products)
        {
            try
            {
                var syncProducts = products.Where(x => x.SyncToShopbox != null && (bool)x.SyncToShopbox).ToList();
                if (syncProducts != null && syncProducts.Count > 0)
                {
                    await CreateOrUpdateMultipleProducts(products);
                }
            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError("OnProduct_ImportShopBox()- " + ex.ToString());
            }
            return true;
        }

        public async Task OnStock_UpdateShopBox(DTO_ProductSimplifiedModelWithShopboxAndOpencartId product, int whsIdToSyncWithOcAndSb)
        {
            var stocks = await _stockManipulations.GetMultiple(x => x.ProductId == product.Id && x.WarehouseId == whsIdToSyncWithOcAndSb);
            var totalStock = stocks.Sum(x => x.OnStock);
            if (product.SyncToShopbox != null && (bool)product.SyncToShopbox && product.Shopbox_Id != null)
            {
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => AddProductStock(_dbName, (int)product.Shopbox_Id, (int)totalStock)),
                        new Hangfire.States.EnqueuedState("low")
                );
            }
        }

        /*Sync Opencart and Shopbox Product*/
        public async Task<Product> SyncFromShopboxProduct(Product product)
        {
            var sb_product = await GetShopboxProducts((int)product.Shopbox_Id);
            if (sb_product != null)
            {
                var allCategories = await _productCategoryManipulations.GetAll();
                var allUnits = await _productUnitManipulations.GetAll();
                var mappedModel = await mapShopboxProductModelToDBEntity(sb_product, product, allCategories.ToList(), allUnits.ToList());
                if (product.SyncToShopbox != null && (bool)product.SyncToShopbox)
                {
                    var shopboxProduct = await CreateOrUpdateProduct(mappedModel);
                    if (shopboxProduct != null)
                    {
                        mappedModel.Shopbox_Id = shopboxProduct.uid;
                        if (shopboxProduct.tstamp != 0) mappedModel.LastModifiedFromSB = CommonHelper.UnixTimeStampToDateTime((double)shopboxProduct.tstamp);
                    }
                }
                mappedModel = await _productsRepository.Update(mappedModel);
                return mappedModel;
            }
            return null;
        }

        private async Task<Product> mapShopboxProductModelToDBEntity(ShopboxProduct model, Product entity,
            List<ProductCategory> productCategories, List<ProductUnit> productUnits)
        {
            if (model.tstamp != 0) entity.LastModifiedFromSB = CommonHelper.UnixTimeStampToDateTime(model.tstamp);
            entity.Name = model.official_name ?? model.name ?? string.Empty;
            entity.ShortName = model.name ?? model.official_name ?? string.Empty;
            entity.Shopbox_Id = model.uid;
            entity.Weight = model.weight;
            List<ExtendedProperty> extendedProperties = new List<ExtendedProperty>();
            if (entity.ExtendedProperties != null)
            {
                extendedProperties = JsonConvert.DeserializeObject<List<ExtendedProperty>>(entity.ExtendedProperties);
            }

            entity.Barcode = model.code;
            entity.Number = model.sku_code;
            entity.Color = model.color;

            if (model.tag != 0)
            {
                var productCategoryObj = productCategories.FirstOrDefault(x => x.Shopbox_Id == model.tag);
                if (productCategoryObj != null)
                {
                    var extProp = extendedProperties.FirstOrDefault(x => x.Name == "categoryid");
                    if (extProp != null)
                    {
                        extProp.Value = productCategoryObj.Id;
                    }
                    else
                    {
                        extendedProperties.Add(new ExtendedProperty()
                        { Name = "categoryid", Type = "", Value = productCategoryObj.Id });
                    }

                }
            }

            if (model.unit0 != null)
            {
                var unitObj = productUnits.FirstOrDefault(x => x.Name.ToLower() == model.unit0.name.ToLower());
                if (unitObj != null)
                {
                    entity.UnitId = unitObj.Id;
                }
                else
                {  //create the unit since it is not found
                    unitObj = new ProductUnit();
                    unitObj.IsActive = true;
                    unitObj.Name = model.unit0.name;
                    unitObj = await _productUnitManipulations.Add(unitObj);
                    productUnits.Add(unitObj);
                    entity.UnitId = unitObj.Id;
                }
            }

            if (model.tax0 != null && model.tax0.percentage > 0)
            {
                entity.VATId = (int)(model.tax0.percentage / 100);
            }

            if (model.selling_price > 0)
            {
                entity.SalesPriceIncVat = model.selling_price / 100;

                //calcualte the sale price
                var salePriceIncVat = entity.SalesPriceIncVat ?? 0;
                var vatValue = entity.VATId ?? 0;
                entity.SalesPrice = Math.Round(salePriceIncVat / (100 + vatValue) * 100, 2);
            }

            if (model.stock_price > 0)
            {
                entity.CostPrice = model.stock_price / 100;
            }
            entity.ExtendedProperties = JsonConvert.SerializeObject(extendedProperties);
            return entity;
        }

        private async Task<ShopboxConfiguration> getShopboxConfiguration()
        {
            var shopboxConfig = await _shopboxConfigManipulations.GetAll();
            if (shopboxConfig.ToList().Count > 0)
            {
                return shopboxConfig.FirstOrDefault();
            }
            else
            {
                throw new Exception("No Shopbox Configuration Found!");
            }
        }

    }
}
