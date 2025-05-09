using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.Interfaces;
using System.Net;
using Microsoft.Graph.ExternalConnectors;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using System.Linq;
using System.Threading;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.API.Services
{
    public class HubspotServices : IHubspotServices
    {
        private readonly string _baseUrl;
        private readonly IDBRepository<HubspotConfiguration> _hubspotConfigurationRepository;
        private readonly IDBRepository<CustomerIntegrationReference> _customerIntegrationReferenceRepository;
        private readonly IDBRepository<ContactIntegrationReference> _contactIntegrationReferenceRepository;
        private readonly IDBRepository<ProductIntegrationReference> _productIntegrationReferenceRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<EnabledIntegration> _enabledIntegrationRepository;
        private readonly IDBRepository<AutoGenerateNumber> _autoGenerateNumberRepository;
        private readonly IOrderOverviewServices _orderOverviewServices;

        public HubspotServices(IConfiguration config,
            IDBRepository<HubspotConfiguration> hubspotConfigurationRepository,
            IDBRepository<CustomerIntegrationReference> customerIntegrationReferenceRepository,
            IDBRepository<ContactIntegrationReference> contactIntegrationReferenceRepository,
            IDBRepository<ProductIntegrationReference> productIntegrationReferenceRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<EnabledIntegration> enabledIntegrationRepository,
            IDBRepository<AutoGenerateNumber> autoGenerateNumberRepository)
        {
            _baseUrl = config["HubSpot:ApiUrl"].TrimEnd('/');
            _hubspotConfigurationRepository = hubspotConfigurationRepository;
            _customerIntegrationReferenceRepository = customerIntegrationReferenceRepository;
            _contactIntegrationReferenceRepository = contactIntegrationReferenceRepository;
            _productIntegrationReferenceRepository = productIntegrationReferenceRepository;
            _customerRepository = customerRepository;
            _contactRepository = contactRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderProductRepository = orderProductRepository;
            _orderTypeRepository = orderTypeRepository;
            _enabledIntegrationRepository = enabledIntegrationRepository;
            _autoGenerateNumberRepository = autoGenerateNumberRepository;
        }

        public HubspotServices(Tenant tenant,
                                IConfiguration configuration,
                                ILoggerManager loggerManager,
                                IDBBackgroundActionsManager backgroundActionsManager,
        IConnectionStringProvider connectionStringProvider)
        {
            _baseUrl = configuration["HubSpot:ApiUrl"].TrimEnd('/');
            _hubspotConfigurationRepository = new DBRepository<HubspotConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _customerIntegrationReferenceRepository = new DBRepository<CustomerIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _contactIntegrationReferenceRepository = new DBRepository<ContactIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productIntegrationReferenceRepository = new DBRepository<ProductIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _contactRepository = new DBRepository<Contact>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productRepository = new DBRepository<Product>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderRepository = new DBRepository<Order>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderProductRepository = new DBRepository<OrderProduct>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderTypeRepository = new DBRepository<OrderType>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _enabledIntegrationRepository = new DBRepository<EnabledIntegration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _autoGenerateNumberRepository = new DBRepository<AutoGenerateNumber>(configuration, backgroundActionsManager, connectionStringProvider, tenant);

            _orderOverviewServices = new OrderOverviewServices(configuration, connectionStringProvider, backgroundActionsManager, loggerManager, tenant);
        }

        #region Customer
        private Dictionary<string, object> MapCustomerToHubSpotProperties(Customer customer)
        {
            return new Dictionary<string, object>
        {
            { "name", customer.Name },
            { "email", customer.Email },
            { "phone", customer.Phone },
            { "website", customer.Website },
            //{ "industry", customer.Industry },
            { "city", customer.City },
            { "zip", customer.PostCode },
            { "country", customer.Country },
            { "description", customer.Description },
            { "numberofemployees", customer.NoOfEmployees },
           // { "vat_number", customer.Vat },
            { "organization_number", customer.OrganizationNumber },
            { "address", customer.Address }
        };
        }

        public async Task CreateOrUpdateCompany(Customer customer)
        {
            var reference = await _customerIntegrationReferenceRepository.GetSingle(x => x.CustomerId == customer.Id);
            var hubspotCompanyId = reference?.HubspotId;
            if (hubspotCompanyId == null)
            {
                var response = await CreateCompanyInHubSpot(customer);
                var result = JsonConvert.DeserializeObject<HubspotObjectWrapper<HubspotCompanyProperties>>(response);

                var hubspotId = result?.Id;
                if (hubspotId != null)
                {
                    //insert object into customerintegrationreference
                    var customerIntegrationReference = new CustomerIntegrationReference
                    {
                        CustomerId = customer.Id,
                        HubspotId = hubspotId,
                        CreatedAt = DateTime.Now
                    };
                    await _customerIntegrationReferenceRepository.Add(customerIntegrationReference);
                }
            }
            else
            {
                await UpdateCompanyInHubSpot(hubspotCompanyId, customer);
            }
        }

        public async Task<string> CreateCompanyInHubSpot(Customer customer)
        {
            var payload = new
            {
                properties = MapCustomerToHubSpotProperties(customer)
            };

            return await MakeHubSpotRequestAsync("POST", "/crm/v3/objects/companies", payload);
        }

        public async Task<string> UpdateCompanyInHubSpot(string hubspotCompanyId, Customer customer)
        {
            var payload = new
            {
                properties = MapCustomerToHubSpotProperties(customer)
            };

            return await MakeHubSpotRequestAsync("PATCH", $"/crm/v3/objects/companies/{hubspotCompanyId}", payload);
        }

        public Customer MapHubSpotCompanyToCustomer(HubspotCompanyProperties props)
        {
            return new Customer
            {
                Name = props.Name,
                Email = props.Email,
                Phone = props.Phone,
                Website = props.Website,
                City = props.City,
                PostCode = props.Zip,
                Country = props.Country,
                Description = props.Description,
                NoOfEmployees = props.NumberOfEmployees,
                OrganizationNumber = props.OrganizationNumber,
                Address = props.Address
            };
        }

        public async Task<HubspotObjectWrapper<HubspotCompanyProperties>> GetCompanyById(string hubspotId)
        {
            var url = $"/crm/v3/objects/companies/{hubspotId}?properties=name,email,phone,website,city,zip,country,description,numberofemployees,organization_number,address";
            var response = await MakeHubSpotRequestAsync("GET", url);
            return JsonConvert.DeserializeObject<HubspotObjectWrapper<HubspotCompanyProperties>>(response);
        }

        public async Task HandleCompanyCreated(string hubspotCompanyId, string tenantDomain)
        {
            var response = await GetCompanyById(hubspotCompanyId); // from your HubSpot API
            var customer = MapHubSpotCompanyToCustomer(response.Properties);

            // Save or update in Digitool
            var existing = await _customerIntegrationReferenceRepository.GetSingle(x => x.HubspotId == hubspotCompanyId);
            if (existing == null)
            {
                customer.CustomerType = "company";
                customer.IsCustomer = true;
                customer.IsPrivateCustomer = false;

                customer.CreatedAt = DateTime.Now;
                customer.CreatedBy = -1;
                customer.UpdatedAt = DateTime.Now;
                customer.UpdatedBy = -1;



                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();

                var integrationsObj = await _enabledIntegrationRepository.GetSingle(x => x.Id != 0);
                List<string> _enabledIntegrations = new List<string>();
                if (integrationsObj != null && !string.IsNullOrEmpty(integrationsObj.Integrations))
                {
                    _enabledIntegrations = JsonConvert.DeserializeObject<List<string>>(integrationsObj.Integrations);
                }

                if (_enabledIntegrations == null)
                {
                    _enabledIntegrations = new List<string>();
                }

                var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);
                customer.Custom_Number = CustomerHelper.GetNextCustomerNumber(tenantDomain, _enabledIntegrations, allCustomers, autoGenerateNumberObj);

                await _customerRepository.Add(customer);

                await _customerIntegrationReferenceRepository.Add(new CustomerIntegrationReference
                {
                    CustomerId = customer.Id,
                    HubspotId = hubspotCompanyId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
            }
        }

        public async Task HandleCompanyPropertyChanged(string hubspotCompanyId, string propertyName, string propertyValue)
        {
            var reference = await _customerIntegrationReferenceRepository.GetSingle(x => x.HubspotId == hubspotCompanyId);
            if (reference == null) return;

            var customer = await _customerRepository.GetById(reference.CustomerId);
            if (customer == null) return;

            switch (propertyName.ToLower())
            {
                case "name": customer.Name = propertyValue; break;
                case "email": customer.Email = propertyValue; break;
                case "phone": customer.Phone = propertyValue; break;
                case "website": customer.Website = propertyValue; break;
                case "city": customer.City = propertyValue; break;
                case "zip": customer.PostCode = propertyValue; break;
                case "country": customer.Country = propertyValue; break;
                case "description": customer.Description = propertyValue; break;
                case "organization_number": customer.OrganizationNumber = propertyValue; break;
                case "address": customer.Address = propertyValue; break;
                case "numberofemployees":
                    customer.NoOfEmployees = CommonHelper.ParseStringToInt(propertyValue);
                    break;
                    // add more as needed
            }

            customer.UpdatedAt = DateTime.Now;
            customer.UpdatedBy = -1;
            await _customerRepository.Update(customer);
        }

        #endregion

        #region Contact

        private Dictionary<string, object> MapContactToHubSpotProperties(Contact contact)
        {
            return new Dictionary<string, object>
            {
                { "firstname", contact.FirstName },
                { "lastname", contact.LastName },
                { "email", contact.Email },
                { "phone", contact.MobilePhone },
                { "jobtitle", contact.Title }
            };
        }

        public async Task CreateOrUpdateContact(Contact contact)
        {
            var reference = await _contactIntegrationReferenceRepository.GetSingle(x => x.ContactId == contact.Id);
            var hubspotContactId = reference?.HubspotId;

            if (hubspotContactId == null)
            {
                var response = await CreateContactInHubSpot(contact);
                var result = JsonConvert.DeserializeObject<HubspotObjectWrapper<HubspotContactProperties>>(response);
                var hubspotId = result?.Id;

                if (hubspotId != null)
                {
                    var contactIntegrationReference = new ContactIntegrationReference
                    {
                        ContactId = contact.Id,
                        HubspotId = hubspotId,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    await _contactIntegrationReferenceRepository.Add(contactIntegrationReference);

                    //relate contact to company
                    var customerRef = await _customerIntegrationReferenceRepository.GetSingle(x => x.CustomerId == contact.Customer_Id);
                    var companyId = customerRef?.HubspotId;

                    if (!string.IsNullOrEmpty(companyId))
                    {
                        await AssociateContactWithCompany(hubspotId, companyId);
                    }
                }
            }
            else
            {
                await UpdateContactInHubSpot(hubspotContactId, contact);
            }
        }

        public async Task<string> CreateContactInHubSpot(Contact contact)
        {
            var payload = new
            {
                properties = MapContactToHubSpotProperties(contact)
            };

            return await MakeHubSpotRequestAsync("POST", "/crm/v3/objects/contacts", payload);
        }

        public async Task<string> UpdateContactInHubSpot(string hubspotContactId, Contact contact)
        {
            var payload = new
            {
                properties = MapContactToHubSpotProperties(contact)
            };

            return await MakeHubSpotRequestAsync("PATCH", $"/crm/v3/objects/contacts/{hubspotContactId}", payload);
        }

        private async Task AssociateContactWithCompany(string contactId, string companyId)
        {
            var url = $"/crm/v3/objects/contacts/{contactId}/associations/companies/{companyId}/1";
            await MakeHubSpotRequestAsync("PUT", url);
        }

        public async Task<HubspotObjectWrapper<HubspotContactProperties>> GetContactById(string hubspotContactId)
        {
            var url = $"/crm/v3/objects/contacts/{hubspotContactId}?properties=firstname,lastname,email,phone,jobtitle&associations=companies";

            var response = await MakeHubSpotRequestAsync("GET", url);

            return JsonConvert.DeserializeObject<HubspotObjectWrapper<HubspotContactProperties>>(response);
        }

        public async Task HandleContactPropertyChanged(string hubspotContactId, string propertyName, string propertyValue)
        {
            var reference = await _contactIntegrationReferenceRepository.GetSingle(x => x.HubspotId == hubspotContactId);
            if (reference == null) return;

            var contact = await _contactRepository.GetSingle(x => x.Id == reference.ContactId);
            if (contact == null) return;

            switch (propertyName.ToLower())
            {
                case "firstname": contact.FirstName = propertyValue; break;
                case "lastname": contact.LastName = propertyValue; break;
                case "email": contact.Email = propertyValue; break;
                case "phone": contact.MobilePhone = propertyValue; break;
                case "jobtitle": contact.Title = propertyValue; break;
            }
            await _contactRepository.Update(contact);
        }

        public async Task HandleContactCreated(string hubspotContactId)
        {
            var response = await GetContactById(hubspotContactId); // fetch full contact from HubSpot
            var contact = MapHubspotContactToContact(response.Properties);

            var existing = await _contactIntegrationReferenceRepository.GetSingle(x => x.HubspotId == hubspotContactId);
            if (existing == null)
            {

                //Find associated customer from HubSpot company association
                var hubspotCompanyId = response.Associations?.Companies?.Results?.FirstOrDefault()?.Id;
                if (!string.IsNullOrEmpty(hubspotCompanyId))
                {
                    var customerRef = await _customerIntegrationReferenceRepository
                        .GetSingle(x => x.HubspotId == hubspotCompanyId);

                    if (customerRef != null)
                    {
                        contact.Customer_Id = customerRef.CustomerId;
                    }
                }

                await _contactRepository.Add(contact);

                await _contactIntegrationReferenceRepository.Add(new ContactIntegrationReference
                {
                    ContactId = contact.Id,
                    HubspotId = hubspotContactId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
            }
        }

        public Contact MapHubspotContactToContact(HubspotContactProperties props)
        {
            return new Contact
            {
                FirstName = props.FirstName,
                LastName = props.LastName,
                Email = props.Email,
                MobilePhone = props.MobilePhone,
                Title = props.Title
            };
        }



        #endregion

        #region Product

        private Dictionary<string, object> MapProductToHubSpotProperties(Product product)
        {
            return new Dictionary<string, object>
            {
                { "name", product.Name },
                { "description", product.Description },
                { "price", product.SalesPrice },
                { "hs_sku", product.Number },
               // { "hs_product_type", product.Type },
                { "hs_cost_of_goods_sold", product.CostPrice }
            };
        }

        public async Task CreateOrUpdateProduct(Product product)
        {
            var reference = await _productIntegrationReferenceRepository.GetSingle(x => x.ProductId == product.Id);
            var hubspotProductId = reference?.HubspotId;

            if (hubspotProductId == null)
            {
                var response = await CreateProductInHubSpot(product);
                var result = JsonConvert.DeserializeObject<HubspotObjectWrapper<HubspotProductProperties>>(response);
                var hubspotId = result?.Id;

                if (!string.IsNullOrEmpty(hubspotId))
                {
                    var newRef = new ProductIntegrationReference
                    {
                        ProductId = product.Id,
                        HubspotId = hubspotId,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    await _productIntegrationReferenceRepository.Add(newRef);
                }
            }
            else
            {
                await UpdateProductInHubSpot(hubspotProductId, product);
            }
        }

        public async Task<string> CreateProductInHubSpot(Product product)
        {
            var payload = new
            {
                properties = MapProductToHubSpotProperties(product)
            };

            return await MakeHubSpotRequestAsync("POST", "/crm/v3/objects/products", payload);
        }

        public async Task<string> UpdateProductInHubSpot(string hubspotProductId, Product product)
        {
            var payload = new
            {
                properties = MapProductToHubSpotProperties(product)
            };

            return await MakeHubSpotRequestAsync("PATCH", $"/crm/v3/objects/products/{hubspotProductId}", payload);
        }


        public async Task<HubspotObjectWrapper<HubspotProductProperties>> GetProductById(string hubspotProductId)
        {
            var url = $"/crm/v3/objects/products/{hubspotProductId}?properties=name,description,price,hs_sku,hs_cost_of_goods_sold";

            var response = await MakeHubSpotRequestAsync("GET", url);
            return JsonConvert.DeserializeObject<HubspotObjectWrapper<HubspotProductProperties>>(response);
        }


        public Product MapHubspotProductToProduct(HubspotProductProperties props)
        {
            return new Product
            {
                Name = props.Name,
                Description = props.Description,
                SalesPrice = props.SalesPrice,
                Number = props.Number,
                CostPrice = props.CostPrice
                // Type = props.Type
            };
        }

        public async Task HandleProductCreated(string hubspotProductId)
        {
            var response = await GetProductById(hubspotProductId);
            var product = MapHubspotProductToProduct(response.Properties);

            var existing = await _productIntegrationReferenceRepository.GetSingle(x => x.HubspotId == hubspotProductId);
            if (existing == null)
            {
                await _productRepository.Add(product);

                await _productIntegrationReferenceRepository.Add(new ProductIntegrationReference
                {
                    ProductId = product.Id,
                    HubspotId = hubspotProductId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
            }
        }

        public async Task HandleProductPropertyChanged(string hubspotProductId, string propertyName, string propertyValue)
        {
            var reference = await _productIntegrationReferenceRepository.GetSingle(x => x.HubspotId == hubspotProductId);
            if (reference == null) return;

            var product = await _productRepository.GetSingle(x => x.Id == reference.ProductId);
            if (product == null) return;

            switch (propertyName.ToLower())
            {
                case "name": product.Name = propertyValue; break;
                case "description": product.Description = propertyValue; break;
                case "price":
                    product.SalesPrice = decimal.TryParse(propertyValue, out var price) ? price : null;
                    break;
                case "hs_sku": product.Number = propertyValue; break;
                case "hs_cost_of_goods_sold":
                    product.CostPrice = decimal.TryParse(propertyValue, out var cost) ? cost : null;
                    break;
            }

            product.UpdatedAt = DateTime.Now;
            await _productRepository.Update(product);
        }



        #endregion

        #region Deals

        public async Task HandleDealStageChange(string hubspotDealId, string newStage, string tenantDomain)
        {
            if (!string.Equals(newStage, "closedwon", StringComparison.OrdinalIgnoreCase))
                return;

            var deal = await GetDealById(hubspotDealId);
            if (deal == null) return;

            var hubspotCustomerId = deal.Associations?.Companies?.Results?.FirstOrDefault()?.Id;
            Customer customerObj = null;
            if(hubspotCustomerId != null)
            {
                var customerRefObj = await _customerIntegrationReferenceRepository
                    .GetSingle(x => x.HubspotId == hubspotCustomerId);
                if (customerRefObj != null)
                {
                    customerObj = await _customerRepository.GetById(customerRefObj.CustomerId);
                }
            }

            int defaultOrderType = 0;

            var orderTypeObj = await _orderTypeRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if(orderTypeObj != null)
            {
                defaultOrderType = orderTypeObj.Id;
            }

            var order = new Order
            {
                Type_Id = defaultOrderType,
                Name = deal.Properties?.DealName,
                Description = deal.Properties?.Description,
                StartDate = deal.Properties?.CreateDate,
                EndDate = deal.Properties?.CloseDate,
                Status = 1, // Assuming 1 = Done
                Updated_On = DateTime.Now
            };

            if(customerObj != null)
            {
                order.CustomerId = customerObj.Id;
                order.CustomerEmail = customerObj.Email;
                order.CustomerPhone = customerObj.Phone;
            }

            var orders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            order.Number = OrderHelper.GetNextOrderNumber(orders, tenantDomain);

            await _orderRepository.Add(order);

            List<OrderProduct> orderProducts = new List<OrderProduct>();
            var lineItemIds = deal.Associations?.LineItems?.Results?.Select(x => x.Id);
            if(lineItemIds != null && lineItemIds.Count() > 0)
            {
                // Add order products
                var lineItems = await GetLineItemsByLineIds(lineItemIds);
                foreach (var item in lineItems)
                {
                   // var productRef = await _productIntegrationReferenceRepository
                   //     .GetSingle(x => x.HubspotId == item.Associations?.Product?.Results?.FirstOrDefault()?.Id);

                    var orderProduct = new OrderProduct
                    {
                        OrderId = order.Id,
                      //  ProductId = productRef?.ProductId,
                        Product_Text = item.Properties?.Name,
                        ProductNumber = item.Properties?.HsSku,
                        Qty = item.Properties?.Quantity ?? 1,
                        Price = item.Properties?.Price,
                        Cost = item.Properties?.Cost,
                        Vat = item.Properties?.Tax,
                        Discount = item.Properties?.Discount,
                        DateUsed = DateTime.Now
                    };

                    var sku = item.Properties?.HsSku;
                    if (!string.IsNullOrEmpty(sku))
                    {
                        var productRef = await _productRepository
                            .GetSingle(x => x.Number == sku); // or use .Code / .HsSku depending on your schema

                        if (productRef != null)
                        {
                            orderProduct.ProductId = productRef.Id;
                        }
                    }

                    orderProduct = await _orderProductRepository.Add(orderProduct);
                    orderProducts.Add(orderProduct);
                }
            
            }

            if(_orderOverviewServices != null)
            {
                if (orderProducts.Any())
                {
                    await _orderOverviewServices.AddOrUpdateFromProduct(orderProducts, null);
                }
            }
            
        }

        public async Task<HubspotObjectWrapper<HubspotDealProperties>> GetDealById(string hubspotDealId)
        {
            var url = $"/crm/v3/objects/deals/{hubspotDealId}"
                + "?properties=dealname,createdate,closedate,dealstage,description"
                + "&associations=companies,line_items";

            var response = await MakeHubSpotRequestAsync("GET", url);
            return JsonConvert.DeserializeObject<HubspotObjectWrapper<HubspotDealProperties>>(response);
        }

        public async Task<List<HubspotLineItemWrapper>> GetLineItemsByLineIds(IEnumerable<string> lineItemIds)
        {
            var lineItems = new List<HubspotLineItemWrapper>();

            foreach (var id in lineItemIds)
            {
                var url = $"/crm/v3/objects/line_items/{id}"
                    + "?properties=name,hs_sku,quantity,price,discount,hs_cost_of_goods_sold,tax"
                    + "&associations=products";

                var response = await MakeHubSpotRequestAsync("GET", url);
                var item = JsonConvert.DeserializeObject<HubspotLineItemWrapper>(response);
                if (item != null)
                    lineItems.Add(item);

                Thread.Sleep(1000); // To avoid hitting rate limits
            }

            return lineItems;
        }

        #endregion


        private async Task<string> PrepareAccessTokenAsync()
        {
            var config = await _hubspotConfigurationRepository.GetSingle(x => x.Id != 0);
            if (config == null || string.IsNullOrWhiteSpace(config.AccessToken))
            {
                throw new Exception("HubSpot AccessToken not configured.");
            }
            return config.AccessToken;
        }

        public async Task<string> MakeHubSpotRequestAsync(string method, string urlPath, object formData = null)
        {
            try
            {
                var accessToken = await PrepareAccessTokenAsync();

                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                HttpResponseMessage response;
                var uri = new Uri($"{_baseUrl}{urlPath}");

                StringContent content = null;
                if (formData != null)
                {
                    var jsonData = JsonConvert.SerializeObject(formData);
                    content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                }

                switch (method.ToUpper())
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PATCH":
                        response = await httpClient.PatchAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "DELETE":
                        response = await httpClient.DeleteAsync(uri);
                        break;
                    default:
                        throw new Exception("Unsupported HTTP method: " + method);
                }

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new Exception($"HubSpot API error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                }
            }
            catch (WebException ex)
            {
                throw new Exception("HubSpot error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}
