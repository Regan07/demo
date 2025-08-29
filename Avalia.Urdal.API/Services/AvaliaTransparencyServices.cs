using System;
using System.Net;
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
using AutoMapper;
using Avalia.Urdal.BLL.Models;

namespace Avalia.Urdal.API.Services
{

    public class AvaliaTransparencyServices : IAvaliaTransparencyServices
    {
        private readonly IDBRepository<AvaliaTransparencyConfiguration> _avaliaTransparencyConfigRepository;
        private readonly IDBRepository<CustomerIntegrationReference> _supplierIntegrationReferenceRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly ILoggerManager _logger;
        private readonly IMapper _mapper;
        private readonly IHttpClientFactory _httpClientFactory;

        // Shared fallback client when IHttpClientFactory is not supplied (tests, legacy paths)
        private static readonly HttpClient s_sharedHttpClient = new HttpClient(new SocketsHttpHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            MaxConnectionsPerServer = 50
        })
        {
            Timeout = TimeSpan.FromSeconds(100)
        };

        private AvaliaTransparencyConfiguration _config;
        private string _baseUrl;
        private string _authKey;
        private int _tenantId;

        public AvaliaTransparencyServices(
            IDBRepository<AvaliaTransparencyConfiguration> avaliaTransparencyConfigRepository,
            IDBRepository<CustomerIntegrationReference> supplierIntegrationReferenceRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            ILoggerManager logger,
            IMapper mapper,
            IHttpClientFactory httpClientFactory = null
            )
        {
            _avaliaTransparencyConfigRepository = avaliaTransparencyConfigRepository;
            _supplierIntegrationReferenceRepository = supplierIntegrationReferenceRepository;
            _customerRepository = customerRepository;
            _contactRepository = contactRepository;
            _logger = logger;
            _mapper = mapper;
            _httpClientFactory = httpClientFactory;
        }

        public AvaliaTransparencyServices(
            Tenant tenant,
            IConfiguration configuration,
            ILoggerManager loggerManager,
            IMapper mapper,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IHttpClientFactory httpClientFactory = null)
        {
            _avaliaTransparencyConfigRepository = new DBRepository<AvaliaTransparencyConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _supplierIntegrationReferenceRepository = new DBRepository<CustomerIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _logger = loggerManager;
            _mapper = mapper;
            _httpClientFactory = httpClientFactory;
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
                if(result == null || !result.success || result.data == null)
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
            var modelForUpdate = _mapper.Map<AvaliaTransparencySupplierForUpdate>(supplier);
            modelForUpdate.editid1 = supplierId; // This is required for updates
            return await MakeAvaliaTransparencyRequestAsync("POST", $"?table=suppliers&action=update", modelForUpdate);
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
                // Prefer factory-created client for handler pooling; fallback to shared static client
                var client = _httpClientFactory?.CreateClient("AvaliaTransparency") ?? s_sharedHttpClient;

                var uri = new Uri($"{_baseUrl}{urlPath}");

                using var request = new HttpRequestMessage(new HttpMethod(method.ToUpperInvariant()), uri);
                // Headers
                request.Headers.TryAddWithoutValidation("X-Auth-Token", _authKey);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (formData != null)
                {
                    var jsonData = JsonConvert.SerializeObject(formData, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });

                    // Avoid large string logs
                    const int maxPreview = 4096;
                    var preview = jsonData.Length > maxPreview ? jsonData.Substring(0, maxPreview) + "…" : jsonData;
                    _logger.LogInfo($"AvaliaTransparency Request URL: {uri}, Payload (truncated) = {preview}");

                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    request.Content = content;
                }

                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);

                var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    return responseBody;
                }
                throw new HttpRequestException($"AvaliaTransparency API error: {(int)response.StatusCode} {response.ReasonPhrase} - {responseBody}");
            }
            catch (Exception ex)
            {
                throw new Exception("AvaliaTransparency error", ex);
            }
        }
    }
}