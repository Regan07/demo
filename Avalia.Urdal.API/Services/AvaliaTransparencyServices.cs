using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.API.Models; // Adjust the namespace as needed
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Avalia.Urdal.DAL.Models;
using Microsoft.SqlServer.Management.Smo;

namespace Avalia.Urdal.API.Services
{

    public class AvaliaTransparencyServices : IAvaliaTransparencyServices
    {
        private readonly IDBRepository<AvaliaTransparencyConfiguration> _avaliaTransparencyConfigRepository;
        private readonly IDBRepository<CustomerIntegrationReference> _supplierIntegrationReferenceRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly ILoggerManager _logger;

        private AvaliaTransparencyConfiguration _config;
        private string _baseUrl;
        private string _authKey;
        private int _tenantId;

        public AvaliaTransparencyServices(
            IDBRepository<AvaliaTransparencyConfiguration> avaliaTransparencyConfigRepository,
            IDBRepository<CustomerIntegrationReference> supplierIntegrationReferenceRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            ILoggerManager logger
            )
        {
            _avaliaTransparencyConfigRepository = avaliaTransparencyConfigRepository;
            _supplierIntegrationReferenceRepository = supplierIntegrationReferenceRepository;
            _customerRepository = customerRepository;
            _contactRepository = contactRepository;
            _logger = logger;
        }

        public AvaliaTransparencyServices(
            Tenant tenant,
            IConfiguration configuration,
            ILoggerManager loggerManager,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider)
        {
            _avaliaTransparencyConfigRepository = new DBRepository<AvaliaTransparencyConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _supplierIntegrationReferenceRepository = new DBRepository<CustomerIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _logger = loggerManager;
        }

        private async Task EnsureConfigLoaded()
        {
            if (_config == null)
            {
                _config = await _avaliaTransparencyConfigRepository.GetSingle(x => x.Id != 0);
                if (_config == null)
                    throw new Exception("AvaliaTransparency configuration not found.");
                _baseUrl = _config.BaseUrl.TrimEnd('/');
                _authKey = _config.AuthKey;
                _tenantId = _config.TenantId;
                if (string.IsNullOrWhiteSpace(_baseUrl) || string.IsNullOrWhiteSpace(_authKey) || _tenantId == 0)
                    throw new Exception("AvaliaTransparency configuration is incomplete.");
            }
        }

        private async Task<AvaliaTransparencySupplier> MapCustomerToAvaliaTransparencySupplier(Customer customer)
        {
            var contactObj = await _contactRepository.GetSingle(x => x.Customer_Id == customer.Id);
            string contactPersonName = string.Empty;
            if (contactObj != null)
            {
                contactPersonName = $"{contactObj.FirstName} {contactObj.LastName}";
            }
            return new AvaliaTransparencySupplier
            {
                tenant_id = _tenantId,
                name = customer.Name,
                registration_number = customer.OrganizationNumber,
                address = customer.Address,
                country = customer.Country,
                contact_person = contactPersonName,
                email = customer.Email,
                phone = customer.Phone,
                supplier_id = 0, // Always 0 on create
                industry = customer.Industry,
                external_id = customer.Id
            };
        }

        public async Task CreateOrUpdateSupplier(Customer customer)
        {
            await EnsureConfigLoaded();

            if (customer.IsSupplier == null || customer.IsSupplier == false)
                return;

            var reference = await _supplierIntegrationReferenceRepository.GetSingle(x => x.CustomerId == customer.Id);
            var supplierId = reference?.AvaliaTransparencyId;

            if (supplierId == null || supplierId == 0)
            {
                var response = await CreateSupplierInAvaliaTransparency(customer);
                var result = JsonConvert.DeserializeObject<AvaliaTransparencySupplierResponse>(response);
                if(result == null || string.IsNullOrEmpty(result.success) || result.data == null)
                {
                    throw new Exception("Failed to create supplier in Avalia Transparency.");
                }
                var newSupplierId = result.data?.supplier_id ?? 0;

                if (newSupplierId > 0)
                {
                    var supplierIntegrationReference = new CustomerIntegrationReference
                    {
                        CustomerId = customer.Id,
                        AvaliaTransparencyId = newSupplierId,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    await _supplierIntegrationReferenceRepository.Add(supplierIntegrationReference);
                }
            }
            else
            {
                await UpdateSupplierInAvaliaTransparency(supplierId.Value, customer);
            }
        }

        public async Task<string> CreateSupplierInAvaliaTransparency(Customer customer)
        {
            await EnsureConfigLoaded();
            var supplier = await MapCustomerToAvaliaTransparencySupplier(customer);
            return await MakeAvaliaTransparencyRequestAsync("POST", "?table=suppliers&action=insert", supplier);
        }

        public async Task<string> UpdateSupplierInAvaliaTransparency(int supplierId, Customer customer)
        {
            await EnsureConfigLoaded();
            var supplier = await MapCustomerToAvaliaTransparencySupplier(customer);
            supplier.supplier_id = supplierId;
            return await MakeAvaliaTransparencyRequestAsync("PUT", $"?table=suppliers&action=update", supplier);
        }

        public async Task<AvaliaTransparencySupplier> GetSupplierById(int supplierId)
        {
            await EnsureConfigLoaded();
            var response = await MakeAvaliaTransparencyRequestAsync("GET", $"/suppliers/{supplierId}");
            return JsonConvert.DeserializeObject<AvaliaTransparencySupplier>(response);
        }

        public virtual async Task<string> MakeAvaliaTransparencyRequestAsync(string method, string urlPath, object formData = null)
        {
            await EnsureConfigLoaded();
            try
            {
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", _authKey);

                HttpResponseMessage response;
                var uri = new Uri($"{_baseUrl}{urlPath}");
                ByteArrayContent content = null;

                if (formData != null)
                {
                    var jsonData = JsonConvert.SerializeObject(formData);
                    content = new ByteArrayContent(Encoding.UTF8.GetBytes(jsonData));
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                    //log the url and jsonData
                    _logger.LogInfo($"AvaliaTransparency Request URL: {uri}, Payload = {jsonData}");
                }
                switch (method.ToUpper())
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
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
                    throw new Exception($"AvaliaTransparency API error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("AvaliaTransparency error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }

    // AvaliaTransparency Supplier Model
    public class AvaliaTransparencySupplier
    {
        public int tenant_id { get; set; }
        public string name { get; set; }
        public string registration_number { get; set; }
        public string address { get; set; }
        public string country { get; set; }
        public string contact_person { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public int supplier_id { get; set; }
        public string industry { get; set; }
        public int external_id { get; set; }
    }

    // Response model for supplier creation
    public class AvaliaTransparencySupplierResponse
    {
        public string success { get; set; }
        public AvaliaTransparencySupplier data { get; set; }
    }

}