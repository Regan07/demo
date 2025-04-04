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

namespace Avalia.Urdal.API.Services
{
    public class HubspotServices : IHubspotServices
    {
        private readonly string _baseUrl;
        private readonly IDBRepository<HubspotConfiguration> _hubspotConfigurationRepository;
        private readonly IDBRepository<CustomerIntegrationReference> _customerIntegrationReferenceRepository;
        private readonly IDBRepository<ContactIntegrationReference> _contactIntegrationReferenceRepository;
        private readonly IDBRepository<ProductIntegrationReference> _productIntegrationReferenceRepository;
        public HubspotServices(IConfiguration config,
            IDBRepository<HubspotConfiguration> hubspotConfigurationRepository,
            IDBRepository<CustomerIntegrationReference> customerIntegrationReferenceRepository,
            IDBRepository<ContactIntegrationReference> contactIntegrationReferenceRepository,
            IDBRepository<ProductIntegrationReference> productIntegrationReferenceRepository)
        {
            _hubspotConfigurationRepository = hubspotConfigurationRepository;
            _customerIntegrationReferenceRepository = customerIntegrationReferenceRepository;
            _baseUrl = config["HubSpot:ApiUrl"].TrimEnd('/');
            _contactIntegrationReferenceRepository = contactIntegrationReferenceRepository;
            _productIntegrationReferenceRepository = productIntegrationReferenceRepository;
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
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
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
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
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

        #endregion

        #region 2_way_sync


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
