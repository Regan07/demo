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
    public class OpencartServices : IOpencartServices
    {

        private readonly string restUrl = "index.php?route=rest/";

        private readonly string _dbName = null;
        private readonly IDBRepository<OpencartConfiguration> _opencartConfigManipulations;
        private readonly IDBRepository<ProductCategory> _productCategoriesManipulations;
        private readonly IDBRepository<ProductGroup> _productGroupManipulations;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<Stock> _stockRepository;
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        public OpencartServices(IDBRepository<ProductCategory> productCategoriesManipulations,
            IDBRepository<OpencartConfiguration> opencartConfigManipulations,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<ProductGroup> productGroupManipulations,
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            ISmtpMailboxServices smtpMailboxServices,
            IDBRepository<Product> productsRepository,
            IDBRepository<Stock> stockRepository,
            IAuthServices authServices)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpMailboxServices = smtpMailboxServices;
            _opencartConfigManipulations = opencartConfigManipulations;
            _productCategoriesManipulations = productCategoriesManipulations;
            _customerAddressRepository = customerAddressRepository;
            _productsRepository = productsRepository;
            _stockRepository = stockRepository;
            _productGroupManipulations = productGroupManipulations;
            _dbName = authServices.GetDbName();
        }

        public OpencartServices(IConfiguration configuration,
                                IConnectionStringProvider connectionStringProvider,
                                IDBBackgroundActionsManager backgroundActionsManager,
                                ISmtpConfiguration smtpConfiguration,
                                Tenant tenant)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpMailboxServices = new SmtpMailboxServices(smtpConfiguration, configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _opencartConfigManipulations = new DBRepository<OpencartConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productCategoriesManipulations = new DBRepository<ProductCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productsRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _stockRepository = new DBRepository<Stock>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productGroupManipulations = new DBRepository<ProductGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _dbName = tenant.DBName;
        }

        public async Task<List<OpencartCustomer>> GetCustomers()
        {
            var opencartConfig = await getOpencartConfiguration();

            var url = $"{restUrl}customer_admin/customers&filter_date_added_from={DateTime.Now.AddYears(-4).ToString("yyyy-MM-dd")}";

            ServiceCallHelper<OpencartApiResult<List<OpencartCustomer>>> serviceCall =
                new ServiceCallHelper<OpencartApiResult<List<OpencartCustomer>>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, false);
            if (serviceCall.Response != null)
            {
                if (serviceCall.Response.success == 1)
                {
                    var response = serviceCall.Response;
                    return response.data;
                }
                else
                {
                    throwError(serviceCall.Response);
                }

            }

            return null;
        }

        private void throwError<T>(OpencartApiResult<T> response)
        {
            if (response.error != null && response.error.Count > 0)
            {
                string errors = string.Empty;

                foreach (var item in response.error)
                {
                    errors = errors + item + "\n";
                }
                throw new Exception(errors);
            }
            else
            {
                throw new Exception("Something went wrong!");
            }
        }

        public async Task<int> CreateOrUpdateCustomer(Customer customer)
        {
            var opencartConfig = await getOpencartConfiguration();

            OpencartCreateCustomer model = new OpencartCreateCustomer();
            string comments = string.Empty;
            if (customer.Want_Newsoffer_Mail == null) customer.Want_Newsoffer_Mail = false;
            int newsletter = (bool)customer.Want_Newsoffer_Mail ? 1 : 0;
            model.approved = "1";
            model.status = "1";

            string name = customer.Name;
            string firstName = string.Empty;
            string lastName = string.Empty;
            int idx = name.LastIndexOf(' ');

            if (idx != -1)
            {
                firstName = name.Substring(0, idx);
                lastName = name.Substring(idx + 1);
            }
            else
            {
                firstName = name;
                lastName = " ";
            }

            if (string.IsNullOrEmpty(lastName) || lastName.Length < 1)
            {
                lastName = " ";
            }

            model.firstname = firstName;
            model.lastname = lastName;
            model.email = customer.Email;
            model.telephone = customer.Phone ?? "      ";
            model.customer_group_id = 1; // is default group

            model.address = new List<OpencartAddress>();
            var addresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (addresses != null && addresses.ToList().Count > 0)
            {
                foreach (var address in addresses)
                {
                    OpencartAddress opencartAddress = new OpencartAddress();
                    opencartAddress.firstname = firstName;
                    opencartAddress.lastname = lastName;
                    opencartAddress.company = string.Empty;
                    opencartAddress.city = address.City ?? "     ";
                    opencartAddress.postcode = address.PostCode ?? "     ";
                    opencartAddress.country_id = "160"; //for norway
                    opencartAddress.zone_id = "2440";//for oslo
                    opencartAddress.address_1 = address.Address1 ?? "     ";
                    opencartAddress.address_2 = address.Address2 ?? "     ";
                    if (address.IsDefault != null && (bool)address.IsDefault)
                    {
                        opencartAddress.@default = 1;
                    }
                    opencartAddress.custom_field = new Dictionary<string, string>();
                    opencartAddress.custom_field.Add("bb_ref", address.Id.ToString());
                    model.address.Add(opencartAddress);
                }
            }

            model.password = "1234";
            model.confirm = "1234";

            /*Wants offer/news mail => Newsletter */
            model.newsletter = newsletter;
            bool isPut = false;
            var url = $"{restUrl}customer_admin/customers";

            if (customer.Opencart_Id != null && customer.Opencart_Id != 0)
            {
                isPut = true;
                url = url + $"&id={customer.Opencart_Id}";
            }

            if (isPut)
            {
                ServiceCallHelper<OpencartApiResult<object>> serviceCallOfPut =
               new ServiceCallHelper<OpencartApiResult<object>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);

                if (serviceCallOfPut.Response != null)
                {
                    if (serviceCallOfPut.Response.success == 1)
                    {
                        return (int)customer.Opencart_Id;
                    }
                    else
                    {
                        throwError(serviceCallOfPut.Response);
                    }
                }
            }

            ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>> serviceCall =
               new ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);
            if (serviceCall.Response != null)
            {
                var response = serviceCall.Response;
                return response.data.id;
            }
            return 0;
        }

        public async Task DeleteCustomer(int opencartId)
        {
            var opencartConfig = await getOpencartConfiguration();
            //delete it
            var url = $"{restUrl}customer_admin/customers&id={opencartId}";
            ServiceCallHelper<ShopboxProduct> serviceCall =
                new ServiceCallHelper<ShopboxProduct>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, true);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
            }
        }

        public async Task<List<OpencartProduct>> GetProducts()
        {
            var opencartConfig = await getOpencartConfiguration();
            var url = $"{restUrl}product_admin/products";

            ServiceCallHelper<OpencartApiResult<List<OpencartProduct>>> serviceCall =
                new ServiceCallHelper<OpencartApiResult<List<OpencartProduct>>>(opencartConfig.BaseUrl, url, null, false);
            if (serviceCall.Response != null)
            {
                var response = serviceCall.Response;
                return response.data;
            }

            return new List<OpencartProduct>();
        }
        public async Task<OpencartProduct> GetOpencartProduct(int opencartId)
        {
            var opencartConfig = await getOpencartConfiguration();
            var url = $"{restUrl}product_admin/products&id={opencartId}";

            ServiceCallHelper<OpencartApiResult<OpencartProduct>> serviceCall =
                new ServiceCallHelper<OpencartApiResult<OpencartProduct>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, false);
            if (serviceCall.Response != null)
            {
                var response = serviceCall.Response;
                return response.data;
            }
            return null;
        }

        public async Task<OpencartProduct> CreateOrUpdateProduct(Product product) // List<ProductDiscount> discounts,
        {
            var opencartConfig = await getOpencartConfiguration();

            OpencartCreateProduct model = new OpencartCreateProduct();
            model.length = product.Length ?? 0;
            int productCategoryId = product.CategoryId ?? 0;

            model.minimum = 1;// product.Min_Qty ?? 0;
            string productName = product.Name;
            if (!string.IsNullOrEmpty(productName) && productName.Length > 64)
            {
                productName = product.Name.Substring(0, 64);
            }
            model.model= productName;
            model.price = product.SalesPrice ?? 0;

            model.product_category = new List<int>();
            if (productCategoryId != 0)
            {
                var categoryobj = await _productCategoriesManipulations.GetSingle(x => x.Id == productCategoryId);
                
                if (categoryobj != null && categoryobj.Opencart_Id != null)
                {
                    model.product_category.Add(categoryobj.Opencart_Id ?? 0);
                }
            }

            // Adding group as new category!
            int productGroupId = product.Group_Id ?? 0;
            if (productGroupId != 0)
            {
                var groupObj = await _productGroupManipulations.GetSingle(x => x.Id == productGroupId);
                if (groupObj != null)
                {
                    if (groupObj.OpencartId != null)
                    {
                        model.product_category.Add(groupObj.OpencartId ?? 0);
                    }
                    else
                    {
                        // not exists, add it as new!
                        var newGroupId = await CreateOrUpdateGroupAsCategory(groupObj);
                        if (newGroupId != 0)
                        {
                            model.product_category.Add(newGroupId);
                            // update in ProductGroup table!
                            groupObj.OpencartId = newGroupId;
                            await _productGroupManipulations.Update(groupObj);
                        }
                    }
                }
            }

            model.product_description = new List<OpencartProductDescription>();
            var numberOfLanguages = await GetNumberOfLanguages();
            for (int i = 0; i < numberOfLanguages.Count; i++)
            {
                var product_description = new OpencartProductDescription();
                product_description.description = $"{product.Number} - {product.Name}";
                product_description.meta_description = $"{product.Number} - {product.Name}";
                product_description.meta_keyword = product.Name;
                product_description.meta_title = !string.IsNullOrEmpty(product.ShortName) ? product.ShortName : product.Name;
                product_description.name = product.Name;
                product_description.language_id = numberOfLanguages[i].language_id;
                model.product_description.Add(product_description);
            }

            model.product_store = new List<int>() { 0 };

            model.subtract = 1;

            model.quantity = Convert.ToInt32(product.Available ?? 0);
            if (model.quantity != 0)
            {
                model.quantity = model.quantity - 1;
            }
            model.minimum = Convert.ToInt32(product.MinStock ?? 0);
            model.status = product.IsActive == true ? 1 : 0;

            model.weight = product.Weight ?? 0;
            model.width = product.Width ?? 0;
            model.length = product.Length ?? 0;
            model.sku = product.Number;
            if (product.VATId != null && product.VATId > 0) model.tax_class_id = 9; // here 9 is taxable goods id - if id changing in future get and set in config
            bool isPut = false;
            var url = $"{restUrl}product_admin/products";
            if (product.Opencart_Id != null && product.Opencart_Id != 0)
            {
                isPut = true;
                url = url + $"&id={product.Opencart_Id}";
                model.product_id = (int)product.Opencart_Id;
            }
            int OC_Id = 0;
            if (isPut)
            {
                ServiceCallHelper<Object> serviceCallOfPut =
               new ServiceCallHelper<Object>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);
                OC_Id = (int)product.Opencart_Id;
            }
            else
            {
                ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>> serviceCall =
              new ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);
                if (serviceCall.Response != null)
                {
                    var response = serviceCall.Response;
                    OC_Id = response.data.id;
                }
            }
            var opencartProduct = new OpencartProduct();
            opencartProduct.id = OC_Id;
            if (OC_Id != 0)
            {
                var ocProduct = await GetOpencartProduct(OC_Id);
                if (ocProduct != null) opencartProduct = ocProduct;
            }
            return opencartProduct;
        }

        public async Task CreateOrUpdateMultipleProducts(List<Product> products)
        {
            var opencartConfig = await getOpencartConfiguration();
            var allCategories = await _productCategoriesManipulations.GetAll();
            var numberOfLanguages = await GetNumberOfLanguages();
            var errorMsg = new List<string>();
            errorMsg.Add("While Opencart product syncing, Issue occured for following products :");

            foreach (var product in products)
            {
                var error = $"<br/ > <br/ > Product - Number:{product.Number} & Name: {product.Name} <br />";

                try
                {

                    OpencartCreateProduct model = new OpencartCreateProduct();
                    model.length = product.Length ?? 0;
                    int productCategoryId = product.CategoryId ?? 0;

                    model.minimum = 1;// product.Min_Qty ?? 0;
                    model.model = product.Name;
                    model.price = product.SalesPrice ?? 0;

                    model.product_category = new List<int>();
                    if (productCategoryId != 0)
                    {
                        var categoryobj = allCategories.FirstOrDefault(x => x.Id == productCategoryId);

                        if (categoryobj != null && categoryobj.Opencart_Id != null)
                        {
                            model.product_category.Add(categoryobj.Opencart_Id ?? 0);
                        }
                    }

                    // Adding group as new category!
                    int productGroupId = product.Group_Id ?? 0;
                    if (productGroupId != 0)
                    {
                        var groupObj = await _productGroupManipulations.GetSingle(x => x.Id == productGroupId);
                        if (groupObj != null)
                        {
                            if (groupObj.OpencartId != null)
                            {
                                model.product_category.Add(groupObj.OpencartId ?? 0);
                            }
                            else
                            {
                                // not exists, add it as new!
                                var newGroupId = await CreateOrUpdateGroupAsCategory(groupObj);
                                if (newGroupId != 0)
                                {
                                    model.product_category.Add(newGroupId);
                                    // update in ProductGroup table!
                                    groupObj.OpencartId = newGroupId;
                                    await _productGroupManipulations.Update(groupObj);
                                }
                            }
                        }
                    }

                    model.product_description = new List<OpencartProductDescription>();

                    for (int i = 0; i < numberOfLanguages.Count; i++)
                    {
                        var product_description = new OpencartProductDescription();
                        product_description.description = $"{product.Number} - {product.Name}";
                        product_description.meta_description = $"{product.Number} - {product.Name}";
                        product_description.meta_keyword = product.Name;
                        product_description.meta_title = !string.IsNullOrEmpty(product.ShortName) ? product.ShortName : product.Name;
                        product_description.name = product.Name;
                        product_description.language_id = numberOfLanguages[i].language_id;
                        model.product_description.Add(product_description);
                    }

                    model.product_store = new List<int>() { 0 };

                    model.subtract = 1;

                    model.quantity = Convert.ToInt32(product.Available ?? 0);
                    if (model.quantity != 0)
                    {
                        model.quantity = model.quantity - 1;
                    }
                    model.minimum = Convert.ToInt32(product.MinStock ?? 0);
                    model.status = product.IsActive == true ? 1 : 0;

                    model.weight = product.Weight ?? 0;
                    model.width = product.Width ?? 0;
                    model.length = product.Length ?? 0;
                    model.sku = product.Number;
                    if (product.VATId != null && product.VATId > 0) model.tax_class_id = 9; // here 9 is taxable goods id - if id changing in future get and set in config
                    bool isPut = false;
                    var url = $"{restUrl}product_admin/products";
                    if (product.Opencart_Id != null && product.Opencart_Id != 0)
                    {
                        isPut = true;
                        url = url + $"&id={product.Opencart_Id}";
                    }
                    int OC_Id = 0;
                    if (isPut)
                    {
                        ServiceCallHelper<Object> serviceCallOfPut =
                       new ServiceCallHelper<Object>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);
                        OC_Id = (int)product.Opencart_Id;
                    }
                    else
                    {
                        ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>> serviceCall =
                      new ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);
                        if (serviceCall.Response != null)
                        {
                            var response = serviceCall.Response;
                            OC_Id = response.data.id;
                        }
                    }
                    if (OC_Id != 0)
                    {
                        product.Opencart_Id = OC_Id;
                        await _productsRepository.Update(product);
                    }
                    Thread.Sleep(2000);//sleep for 2 secs
                }
                catch (Exception ex)
                {
                    errorMsg.Add($"{error} <br/> Message : {ex.Message} <br /> Detail : {ex.ToString()}");
                }

                if (errorMsg.Count > 1)
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                    var body = errorMsg.Aggregate((a, b) => a + " " + b);
                    var to = _configuration["Responsible_Persons"].Split(';').Select(mail => mail.Trim()).ToList();
                    MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, new List<string>(), new List<string>(), "Important - Error occured while import product", body, null);
                }
            }

        }

        public async Task DeleteProduct(int opencartId)
        {
            var opencartConfig = await getOpencartConfiguration();
            //delete it
            var url = $"{restUrl}product_admin/products&id={opencartId}";
            ServiceCallHelper<Object> serviceCall =
                new ServiceCallHelper<Object>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, true);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
            }
        }

        public async Task<Dictionary<string, List<OpencartCategory>>> GetCategories()
        {
            var opencartConfig = await getOpencartConfiguration();

            var url = $"{restUrl}category_admin/category";

            ServiceCallHelper<OpencartRootObject> serviceCall =
                new ServiceCallHelper<OpencartRootObject>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, false);
            if (serviceCall.Response != null)
            {
                var response = serviceCall.Response;
                return response.data;
            }

            return null;
        }

        public async Task<int> CreateOrUpdateGroupAsCategory(ProductGroup categoryGroup)
        {
            if (categoryGroup != null && (categoryGroup.OpencartId == null || categoryGroup.OpencartId == 0))
            {
                var allCategories = await GetCategories();
                if (allCategories != null && allCategories.Any())
                {
                    foreach (var kvp in allCategories)
                    {
                        if (kvp.Value != null)
                        {
                            var categories = kvp.Value.ToList();
                            if (categories.Any())
                            {
                                var opencartCategory = categories.Find(x => x.name == categoryGroup.Name);
                                if (opencartCategory != null)
                                {
                                    return opencartCategory.category_id;
                                }
                            }
                        }
                    }
                }
            }

            var opencartConfig = await getOpencartConfiguration();

            OpencartCreateCategory model = new OpencartCreateCategory();
            model.status = 1;
            model.sort_order = categoryGroup.Position ?? 0;
            model.column = 1;
            /*Set category layout*/
            model.category_layout = new List<int>();
            model.category_layout.Add(0);
            model.category_description = new List<OpencartCategory>();

            var numberOfLanguages = await GetNumberOfLanguages();
            for (int i = 0; i < numberOfLanguages.Count; i++)
            {
                var categoryObj = new OpencartCategory();
                categoryObj.meta_title = categoryGroup.Name;
                categoryObj.name = categoryGroup.Name;
                categoryObj.sort_order = categoryGroup.Position ?? 0;
                categoryObj.language_id = numberOfLanguages[i].language_id;
                model.category_description.Add(categoryObj);
            }
            /*done*/

            var url = $"{restUrl}category_admin/category";
            bool isPut = false;
            if (categoryGroup.OpencartId != null && categoryGroup.OpencartId != 0)
            {
                isPut = true;
                url = url + $"&id={categoryGroup.OpencartId}";
            }

            if (isPut)
            {
                ServiceCallHelper<Object> serviceCallOfPut =
               new ServiceCallHelper<Object>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);
                return (int)categoryGroup.OpencartId;
            }

            ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>> serviceCall =
               new ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model);
            if (serviceCall.Response != null)
            {
                var response = serviceCall.Response;
                return response.data.id;
            }
            return 0;
        }

        public async Task<int> CreateOrUpdateCategory(ProductCategory category)
        {
            if (category != null && (category.Opencart_Id == null || category.Opencart_Id == 0))
            {
                var allCategories = await GetCategories();
                if (allCategories != null && allCategories.Any())
                {
                    foreach (var kvp in allCategories)
                    {
                        if (kvp.Value != null)
                        {
                            var categories = kvp.Value.ToList();
                            if (categories.Any())
                            {
                                var opencartCategory = categories.Find(x => x.name == category.Name);
                                if (opencartCategory != null)
                                {
                                    return opencartCategory.category_id;
                                }
                            }
                        }
                    }
                }
            }

            var opencartConfig = await getOpencartConfiguration();

            OpencartCreateCategory model = new OpencartCreateCategory();
            model.status = 1;
            model.sort_order = category.Position ?? 0;
            model.column = 1;
            /*Set category layout*/
            model.category_layout = new List<int>();
            model.category_layout.Add(0);
            model.category_description = new List<OpencartCategory>();

            var numberOfLanguages = await GetNumberOfLanguages();
            for (int i = 0; i < numberOfLanguages.Count; i++)
            {
                var categoryObj = new OpencartCategory();
                categoryObj.meta_title = category.Name;
                categoryObj.name = category.Name;
                categoryObj.sort_order = category.Position ?? 0;
                categoryObj.language_id = numberOfLanguages[i].language_id;
                model.category_description.Add(categoryObj);
            }
            /*done*/

            var url = $"{restUrl}category_admin/category";
            bool isPut = false;
            if (category.Opencart_Id != null && category.Opencart_Id != 0)
            {
                isPut = true;
                url = url + $"&id={category.Opencart_Id}";
            }

            if (isPut)
            {
                ServiceCallHelper<Object> serviceCallOfPut =
               new ServiceCallHelper<Object>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model, isPut);
                return (int)category.Opencart_Id;
            }

            ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>> serviceCall =
               new ServiceCallHelper<OpencartApiResult<OpencartCreateObjectResponse>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, model);
            if (serviceCall.Response != null)
            {
                var response = serviceCall.Response;
                return response.data.id;
            }
            return 0;
        }

        public async Task DeleteCategory(int opencartId)
        {
            OpencartConfiguration opencartConfig = new OpencartConfiguration();
            opencartConfig = await getOpencartConfiguration();
            //delete it
            var url = $"{restUrl}category_admin/category&id={opencartId}";
            ServiceCallHelper<ShopboxProduct> serviceCall =
                new ServiceCallHelper<ShopboxProduct>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, true);
            if (serviceCall.Response != null)
            {
                var newObj = serviceCall.Response;
            }
        }

        public async Task AdjustStock(string dbName, int productId, int quantity)
        {
            var tenant = await getTenantByDbName(dbName);
            DBRepository<OpencartConfiguration> opencartConfigManipulations = new DBRepository<OpencartConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var opencartConfig = await opencartConfigManipulations.GetSingle(x => x.Id > 0);
            if (opencartConfig == null)
            {
                throw new Exception("No Opencart Configuration Found!");
            }
            ProductQuantity productQuantity = new ProductQuantity();
            productQuantity.product_id = productId;
            productQuantity.quantity = quantity - 1; // less by 1 qty
            List<ProductQuantity> productsQuantities = new List<ProductQuantity>();
            productsQuantities.Add(productQuantity);
            var url = $"{restUrl}product_admin/productquantity";
            ServiceCallHelper<Object> serviceCallOfPut =
               new ServiceCallHelper<Object>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, productsQuantities, true);
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task<bool> OnProduct_ImportOpencart(List<Product> products)
        {
            try
            {
                var syncOCProducts = products.Where(x => x.SyncToOpencart != null && (bool)x.SyncToOpencart).ToList();
                if (syncOCProducts != null && syncOCProducts.Count > 0)
                {
                    await CreateOrUpdateMultipleProducts(products);
                }
            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError("OnProduct_ImportOpencart()- " + ex.ToString());
            }
            return true;
        }

        public async Task OnStock_UpdateOpencart(DTO_ProductSimplifiedModelWithShopboxAndOpencartId product, int whsIdToSyncWithOcAndSb)
        {
            var stocks = await _stockRepository.GetMultiple(x => x.ProductId == product.Id && x.WarehouseId == whsIdToSyncWithOcAndSb);
            var totalStock = stocks.Sum(x => x.OnStock);
            if (product.SyncToOpencart != null && (bool)product.SyncToOpencart && product.Opencart_Id != null)
            {
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => AdjustStock(_dbName, (int)product.Opencart_Id, (int)totalStock)),
                        new Hangfire.States.EnqueuedState("low")
                );
            }
        }

        public async Task<Product> SyncFromOpencartProduct(Product product)
        {
            var oc_product = await GetOpencartProduct((int)product.Opencart_Id);
            if (oc_product != null)
            {
                var allCategories = await _productCategoriesManipulations.GetAll();
                var mappedModel = mapOpencartProductModelToDBEntity(oc_product, product, allCategories.ToList());
                if (product.SyncToOpencart != null && (bool)product.SyncToOpencart)
                {
                    var ocProduct = await CreateOrUpdateProduct(mappedModel);
                    if (ocProduct != null)
                    {
                        mappedModel.Opencart_Id = ocProduct.id;
                        if (ocProduct.date_modified != null) mappedModel.LastModifiedFromOC = (DateTime)ocProduct.date_modified;
                    }
                }
                mappedModel = await _productsRepository.Update(mappedModel);
                return mappedModel;
            }
            return null;
        }

        private Product mapOpencartProductModelToDBEntity(OpencartProduct model, Product entity, List<ProductCategory> allCategories)
        {
            if (model.date_modified != null) entity.LastModifiedFromOC = (DateTime)model.date_modified;
            entity.IsActive = model.status == 1;
            entity.Opencart_Id = model.id;
            entity.Name = model.model;
            entity.Weight = model.weight ?? entity.Weight;
            entity.Width = model.width ?? entity.Width;
            entity.Length = model.length ?? entity.Length;
            entity.Number = model.sku;
            entity.SalesPrice = model.price;

            List<ExtendedProperty> extendedProperties = new List<ExtendedProperty>();
            if (entity.ExtendedProperties != null)
            {
                extendedProperties = JsonConvert.DeserializeObject<List<ExtendedProperty>>(entity.ExtendedProperties);
            }


            entity.MinStock = model.minimum;
            entity.Available = model.quantity ?? 0;
            entity.Available = entity.Available + 1;//do +1 when syncing from products from OC since count on Oc will be always 1 less

            if (model.tax_class_id == 9)//9 = taxable goods
            {
                entity.VATId = 25;
            }
            if (model.product_description != null && model.product_description.Count > 0)
            {
                var description = model.product_description[0];
                entity.Name = description.name;
            }
            /* set categoryid */
            if (model.category != null && model.category.Count > 0 && model.category[0].Count > 0)
            {
                var categoryObj = model.category[0][0];
                if (categoryObj.category_id != 0)
                {
                    var obj = allCategories.FirstOrDefault(x => x.Opencart_Id == categoryObj.category_id);
                    if (obj != null)
                    {
                        var extProp = extendedProperties.FirstOrDefault(x => x.Name == "categoryid");
                        if (extProp != null)
                        {
                            extProp.Value = obj.Id;
                        }
                        else
                        {
                            extendedProperties.Add(new ExtendedProperty()
                            {
                                Name = "categoryid",
                                Type = "string",
                                Value = obj.Id
                            });
                        }

                    }
                }
            }
            entity.ExtendedProperties = JsonConvert.SerializeObject(extendedProperties);
            return entity;
        }

        private async Task<List<OpencartLanguage>> GetNumberOfLanguages()
        {
            var opencartConfig = await getOpencartConfiguration();
            List<OpencartLanguage> opencartLanguages = new List<OpencartLanguage>();
            var url = $"{restUrl}helpers/productclasses&type=languages";
            ServiceCallHelper<OpencartApiResultAsList<List<OpencartLanguage>>> serviceCall =
                new ServiceCallHelper<OpencartApiResultAsList<List<OpencartLanguage>>>(opencartConfig.BaseUrl, url, opencartConfig.ApiToken, false);
            if (serviceCall.Response != null)
            {
                var response = serviceCall.Response;
                if ((response.data != null) && response.data.Count > 0)
                {
                    //var ids = response.data[0]
                    return response.data[0];
                }
            }
            return opencartLanguages;
        }

        private async Task<OpencartConfiguration> getOpencartConfiguration()
        {
            var opencartConfig = await _opencartConfigManipulations.GetSingle(x => x.Id > 0);
            if (opencartConfig != null)
            {
                return opencartConfig;
            }
            else
            {
                throw new Exception("No Opencart Configuration Found!");
            }
        }
    }
}
