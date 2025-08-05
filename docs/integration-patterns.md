# Integration Patterns - Digitool ERP

## 🔌 External System Integrations

### Overview
Digitool integrates with multiple external systems to provide comprehensive ERP functionality. The primary focus is **Norwegian accounting system integrations** since Digitool does not have built-in accounting features. All integrations follow consistent patterns for authentication, error handling, and data synchronization orchestrated through a central `SyncForIntegrations` service.

## 🧾 Norwegian Accounting System Strategy

### Integration Purpose
**Primary Goal**: Since Digitool does not include accounting functionality, we integrate with external Norwegian accounting systems to handle post-invoice accounting processes.

**Key Principle**: Every tenant can configure their preferred accounting system integration based on their business needs.

### Supported Norwegian Accounting Systems
- **Tripletex** - Leading Norwegian cloud accounting platform
- **PowerOffice** - Popular SME accounting solution
- **Fiken** - Modern cloud-based accounting for small businesses  
- **UniMicro** - Comprehensive ERP with accounting modules
- **Visma Business** - Enterprise accounting and ERP platform
- **Visma eAccounting** - Cloud accounting for small/medium businesses
- **Visma Lakks** - Payroll and HR management system

### Data Synchronization Dependency Chain

**Critical Sequence**: To sync an Invoice to accounting systems, the following entities must be synchronized first:

```
1. Customer → 2. Contacts → 3. CustomerAddress → 4. Products → 5. Invoice + InvoiceItems
```

**Why This Order Matters**:
- **Customer**: Must exist in accounting system before any transactions
- **Contacts**: Customer contact persons for invoicing and communication  
- **CustomerAddress**: Billing and shipping addresses for invoice generation
- **Products**: Product catalog with pricing for invoice line items
- **Invoice**: Final document with InvoiceItems referencing synced products

## 🎯 Central Integration Orchestration

### SyncForIntegrations Service
**Single Point of Control**: All integration activities are orchestrated through `SyncForIntegrations.cs`

```csharp
public class SyncForIntegrations : ISyncForIntegrations
{
    // Norwegian Accounting System Services
    private readonly ITripletexServices _tripletexServices;
    private readonly IPowerOfficeServices _powerOfficeServices;
    private readonly IUniMicroServices _uniMicroServices;
    private readonly IFikenServices _fikenServices;
    private readonly IVismaServices _vismaServices;
    private readonly IVismaBusinessServices _vismaBusinessServices;
    private readonly IVismaEAccountingServices _vismaEAccountingServices;
    private readonly IVismaLakksServices _vismaLakksServices;
    
    // Integration Management
    private readonly IDBRepository<EnabledIntegration> _enabledIntegrationsRepository;
    
    // Entity Repositories (Sync Dependencies)
    private readonly IDBRepository<Customer> _customersRepository;
    private readonly IDBRepository<Contact> _contactsRepository;
    private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
    private readonly IDBRepository<Product> _productsRepository;
    private readonly IDBRepository<Invoice> _invoicesRepository;
    private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
    
    // Tenant-Aware Integration Check
    public async Task<List<string>> GetEnabledIntegrations()
    {
        var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
        return CustomerHelper.GetParsedEnabledIntegrations(integrationsObj);
    }
}
```

### Standard Integration Event Pattern

**Entity Lifecycle Events**: Every entity creation/update triggers integration sync

```csharp
public class SyncForIntegrations : ISyncForIntegrations
{
    // Step 1: Customer Sync (Foundation)
    public async Task<Customer> On_CustomerCreate(Customer customer)
    {
        var _enabledIntegrations = await GetEnabledIntegrations();
        
        if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
        {
            var tripletexCustomer = await _tripletexServices.CreateCustomer(customer);
            customer.Tripletex_Id = tripletexCustomer.Id.ToString();
        }
        
        if (_enabledIntegrations.Contains(Integrations.FIKEN))
        {
            var fikenCustomer = await _fikenServices.CreateCustomer(customer);
            customer.Fiken_Id = fikenCustomer.Id.ToString();
        }
        
        if (_enabledIntegrations.Contains(Integrations.POWEROFFICE))
        {
            var poCustomer = await _powerOfficeServices.CreateCustomer(customer);
            customer.PowerOffice_Id = poCustomer.Id.ToString();
        }
        
        // ... Continue for all enabled accounting systems
        return customer;
    }
    
    // Step 2: Contact Sync (Dependent on Customer)
    public async Task<Contact> On_ContactCreate(Contact contact)
    {
        var _enabledIntegrations = await GetEnabledIntegrations();
        
        // Ensure parent customer exists in accounting systems first
        var customer = await _customersRepository.GetById(contact.CustomerId);
        
        foreach (var integration in _enabledIntegrations)
        {
            switch (integration)
            {
                case Integrations.TRIPLETEX:
                    if (!string.IsNullOrEmpty(customer.Tripletex_Id))
                        await _tripletexServices.CreateContact(contact, customer.Tripletex_Id);
                    break;
                case Integrations.FIKEN:
                    if (!string.IsNullOrEmpty(customer.Fiken_Id))
                        await _fikenServices.CreateContact(contact, customer.Fiken_Id);
                    break;
                // ... Other accounting systems
            }
        }
        
        return contact;
    }
    
    // Step 3: Product Sync (Independent)
    public async Task<Product> On_ProductCreate(Product product)
    {
        var _enabledIntegrations = await GetEnabledIntegrations();
        
        foreach (var integration in _enabledIntegrations)
        {
            try
            {
                switch (integration)
                {
                    case Integrations.TRIPLETEX:
                        var tripletexProduct = await _tripletexServices.CreateProduct(product);
                        product.Tripletex_Id = tripletexProduct.Id.ToString();
                        break;
                    case Integrations.POWEROFFICE:
                        var poProduct = await _powerOfficeServices.CreateProduct(product);
                        product.PowerOffice_Id = poProduct.Id.ToString();
                        break;
                    // ... Continue for all systems
                }
            }
            catch (Exception ex)
            {
                // Log but continue with other integrations
                _logger.LogError(ex, "Failed to sync product {ProductId} to {Integration}", 
                    product.Id, integration);
            }
        }
        
        return product;
    }
    
    // Final Step: Invoice Sync (Depends on all previous)
    public async Task<Invoice> On_InvoiceCreate(Invoice invoice)
    {
        var _enabledIntegrations = await GetEnabledIntegrations();
        
        // Verify all dependencies exist in accounting systems
        var customer = await _customersRepository.GetById(invoice.CustomerId);
        var invoiceItems = await _invoiceItemsRepository.GetMultiple(x => x.InvoiceId == invoice.Id);
        
        foreach (var integration in _enabledIntegrations)
        {
            try
            {
                switch (integration)
                {
                    case Integrations.TRIPLETEX:
                        if (!string.IsNullOrEmpty(customer.Tripletex_Id))
                        {
                            // Verify all products exist
                            var allProductsSynced = invoiceItems.All(item => 
                                !string.IsNullOrEmpty(item.Product?.Tripletex_Id));
                                
                            if (allProductsSynced)
                            {
                                await _tripletexServices.CreateInvoice(invoice);
                            }
                        }
                        break;
                    // ... Other accounting systems
                }
            }
            catch (Exception ex)
            {
                invoice.IntegrationErrorMessage = ex.Message;
                _logger.LogError(ex, "Failed to sync invoice {InvoiceId} to {Integration}", 
                    invoice.Id, integration);
            }
        }
        
        return invoice;
    }
}
```

## 📊 Norwegian Accounting System Implementations

### Tripletex Integration
**Market Position**: Leading Norwegian cloud accounting platform  
**API Type**: REST API with OAuth 2.0 authentication

```csharp
public interface ITripletexServices
{
    // Customer lifecycle
    Task<TripletexCustomerDto> CreateCustomer(Customer customer);
    Task<TripletexCustomerDto> UpdateCustomer(Customer customer);
    
    // Contact management
    Task<TripletexContactDto> CreateContact(Contact contact, string customerId);
    Task<TripletexContactDto> UpdateContact(Contact contact);
    
    // Product catalog
    Task<TripletexProductDto> CreateProduct(Product product);
    Task<TripletexProductDto> UpdateProduct(Product product);
    
    // Invoice processing
    Task<TripletexInvoiceDto> CreateInvoice(Invoice invoice);
    Task<InvoiceStatus> GetInvoiceStatus(string tripletexInvoiceId);
    
    // Department integration
    Task<TripletexDepartmentDto> AddOrUpdateDepartment(Department department);
}
```

### PowerOffice Integration  
**Market Position**: Popular SME accounting solution in Norway
**API Type**: REST API with API key authentication

```csharp
public interface IPowerOfficeServices
{
    // Customer management
    Task<PowerOfficeCustomerDto> CreateCustomer(Customer customer);
    Task<PowerOfficeCustomerDto> UpdateCustomer(Customer customer);
    
    // Product synchronization
    Task<PowerOfficeProductDto> CreateProduct(Product product);
    Task<PowerOfficeProductDto> UpdateProduct(Product product);
    
    // Invoice handling
    Task<PowerOfficeInvoiceDto> CreateInvoice(Invoice invoice);
    Task SyncInvoicesFromPowerOffice();
    
    // Directional sync control
    Task<bool> IsOnlyPowerOfficeToDigitoolSyncEnabled();
}
```

### Fiken Integration
**Market Position**: Modern cloud accounting for Norwegian small businesses  
**API Type**: REST API with OAuth 2.0

```csharp
public interface IFikenServices
{
    // Customer lifecycle
    Task<FikenCustomerDto> CreateCustomer(Customer customer);
    Task<FikenCustomerDto> UpdateCustomer(Customer customer);
    
    // Product catalog
    Task<FikenProductDto> CreateProduct(Product product);
    Task<FikenProductDto> UpdateProduct(Product product);
    
    // Invoice management
    Task<FikenInvoiceDto> CreateInvoice(Invoice invoice);
    Task<List<FikenInvoiceDto>> GetInvoicesForPeriod(DateTime from, DateTime to);
}
```

### Visma eAccounting Integration
**Market Position**: Cloud accounting solution for Norwegian SMEs
**API Type**: REST API with OAuth 2.0

```csharp
public interface IVismaEAccountingServices
{
    // Core entity synchronization
    Task<VismaCustomerDto> CreateCustomer(Customer customer);
    Task<VismaProductDto> CreateProduct(Product product);
    Task<VismaInvoiceDto> CreateInvoice(Invoice invoice);
    
    // Advanced features
    Task<VismaProjectDto> CreateProject(Project project);
    Task SyncCustomersFromVisma();
}
```
```

## 🔄 Integration Patterns

### 1. HTTP Client Factory Pattern
```csharp
// Startup.cs configuration
services.AddHttpClient("Tripletex", client =>
{
    client.BaseAddress = new Uri("https://tripletex.no/v2/");
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "Digitool-ERP/1.0");
});

services.AddHttpClient("Duett", client =>
{
    client.BaseAddress = new Uri("https://api.duett.com/");
    client.Timeout = TimeSpan.FromSeconds(60);
});

// Service implementation
public class ExternalApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    
    public ExternalApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    
    private HttpClient GetClient(string name) => _httpClientFactory.CreateClient(name);
}
```

### 2. Authentication Provider Pattern
```csharp
public interface IExternalAuthProvider
{
    Task<string> GetAccessToken();
    Task RefreshToken();
    Task<bool> IsTokenValid();
}

public class TripletexAuthProvider : IExternalAuthProvider
{
    private readonly ICacheServices _cache;
    private readonly ISecretManager _secretManager;
    
    public async Task<string> GetAccessToken()
    {
        // Check cache first
        var cachedToken = await _cache.GetAsync<string>("tripletex_token");
        if (!string.IsNullOrEmpty(cachedToken) && await IsTokenValid())
        {
            return cachedToken;
        }
        
        // Get new token
        var token = await RequestNewToken();
        
        // Cache with expiration
        await _cache.SetAsync("tripletex_token", token, TimeSpan.FromMinutes(50));
        
        return token;
    }
    
    private async Task<string> RequestNewToken()
    {
        var credentials = await _secretManager.GetTripletexCredentials();
        
        var tokenRequest = new Dictionary<string, string>
        {
            {"grant_type", "client_credentials"},
            {"client_id", credentials.ClientId},
            {"client_secret", credentials.ClientSecret},
            {"scope", "accounting:read accounting:write"}
        };
        
        // ... OAuth flow implementation
    }
}
```

### 3. Resilience Pattern (Polly)
```csharp
public class ResilientIntegrationService
{
    private readonly IAsyncPolicy _retryPolicy;
    private readonly IAsyncPolicy _circuitBreakerPolicy;
    private readonly IAsyncPolicy _timeoutPolicy;
    
    public ResilientIntegrationService()
    {
        _retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning("Retry {RetryCount} after {Delay}ms", retryCount, timespan.TotalMilliseconds);
                });
        
        _circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromMinutes(1));
        
        _timeoutPolicy = Policy.TimeoutAsync(TimeSpan.FromSeconds(30));
    }
    
    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
    {
        var policyWrap = Policy.WrapAsync(_retryPolicy, _circuitBreakerPolicy, _timeoutPolicy);
        return await policyWrap.ExecuteAsync(operation);
    }
}
```

## 📨 Webhook Handling

### Incoming Webhook Pattern
```csharp
[ApiController]
[Route("api/webhooks")]
public class WebhookController : ControllerBase
{
    private readonly IWebhookProcessor _webhookProcessor;
    
    [HttpPost("tripletex")]
    public async Task<IActionResult> TripletexWebhook([FromBody] TripletexWebhookDto webhook)
    {
        // Verify webhook signature
        if (!await VerifyTripletexSignature(webhook))
        {
            return Unauthorized();
        }
        
        // Process asynchronously
        _ = Task.Run(async () =>
        {
            try
            {
                await _webhookProcessor.ProcessTripletexWebhook(webhook);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process Tripletex webhook {WebhookId}", webhook.Id);
            }
        });
        
        // Return immediately
        return Ok();
    }
    
    [HttpPost("duett")]
    public async Task<IActionResult> DuettWebhook([FromBody] DuettWebhookDto webhook)
    {
        // Similar pattern for Duett webhooks
        return Ok();
    }
}

public interface IWebhookProcessor
{
    Task ProcessTripletexWebhook(TripletexWebhookDto webhook);
    Task ProcessDuettWebhook(DuettWebhookDto webhook);
}
```

### Webhook Security
```csharp
public class WebhookSecurityService
{
    public async Task<bool> VerifyTripletexSignature(TripletexWebhookDto webhook)
    {
        var secretKey = await _secretManager.GetTripletexWebhookSecret();
        var expectedSignature = ComputeHmacSha256(webhook.RawPayload, secretKey);
        
        return webhook.Signature.Equals(expectedSignature, StringComparison.OrdinalIgnoreCase);
    }
    
    private string ComputeHmacSha256(string payload, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLower();
    }
}
```

## 🔄 Data Synchronization Patterns

### Two-Way Sync Pattern
```csharp
public class CustomerSyncService
{
    public async Task SyncCustomers()
    {
        // Get last sync timestamp
        var lastSync = await GetLastSyncTimestamp("customer_sync");
        
        // Sync from Digitool to external systems
        await SyncDigitoolCustomersToExternal(lastSync);
        
        // Sync from external systems to Digitool
        await SyncExternalCustomersToDigitool(lastSync);
        
        // Update sync timestamp
        await UpdateSyncTimestamp("customer_sync", DateTime.UtcNow);
    }
    
    private async Task SyncDigitoolCustomersToExternal(DateTime lastSync)
    {
        var modifiedCustomers = await _customerRepository
            .GetMultiple(c => c.ModifiedDate > lastSync);
        
        foreach (var customer in modifiedCustomers)
        {
            try
            {
                if (customer.TripletexId.HasValue)
                {
                    await _tripletexServices.UpdateCustomer(customer);
                }
                else
                {
                    var tripletexCustomer = await _tripletexServices.CreateCustomer(customer);
                    customer.TripletexId = tripletexCustomer.Id;
                    await _customerRepository.Update(customer);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to sync customer {CustomerId} to Tripletex", customer.Id);
                // Continue with other customers
            }
        }
    }
}
```

### Conflict Resolution Strategy
```csharp
public class SyncConflictResolver
{
    public async Task<Customer> ResolveCustomerConflict(
        Customer digitoolCustomer, 
        TripletexCustomerDto tripletexCustomer)
    {
        // Strategy 1: Last-write-wins based on modification timestamp
        if (tripletexCustomer.ModifiedDate > digitoolCustomer.ModifiedDate)
        {
            return MapFromTripletex(tripletexCustomer);
        }
        
        // Strategy 2: Field-level merge for non-conflicting changes
        var merged = digitoolCustomer.Clone();
        
        if (tripletexCustomer.Email != digitoolCustomer.Email && 
            tripletexCustomer.ModifiedDate > digitoolCustomer.EmailModifiedDate)
        {
            merged.Email = tripletexCustomer.Email;
        }
        
        // Strategy 3: Manual resolution queue for critical conflicts
        if (HasCriticalConflicts(digitoolCustomer, tripletexCustomer))
        {
            await QueueForManualResolution(digitoolCustomer, tripletexCustomer);
            return digitoolCustomer; // Keep current until resolved
        }
        
        return merged;
    }
}
```

## 🎯 Integration Testing Patterns

### Mock External Services
```csharp
public class MockTripletexServices : ITripletexServices
{
    private readonly List<TripletexCustomerDto> _mockCustomers = new();
    
    public async Task<TripletexCustomerDto> CreateCustomer(Customer customer)
    {
        var tripletexCustomer = new TripletexCustomerDto
        {
            Id = Random.Next(1000, 9999),
            Name = customer.Name,
            Email = customer.Email,
            // ... map other fields
        };
        
        _mockCustomers.Add(tripletexCustomer);
        return tripletexCustomer;
    }
    
    // Implement other interface methods with mock behavior
}

// Test configuration
public class IntegrationTestStartup : Startup
{
    public override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);
        
        // Replace real services with mocks
        services.Replace(ServiceDescriptor.Scoped<ITripletexServices, MockTripletexServices>());
        services.Replace(ServiceDescriptor.Scoped<IDuettServices, MockDuettServices>());
    }
}
```

## 📊 Integration Monitoring

### Health Checks
```csharp
public class TripletexHealthCheck : IHealthCheck
{
    private readonly ITripletexServices _tripletexServices;
    
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Simple connectivity test
            await _tripletexServices.GetConnectionStatus();
            return HealthCheckResult.Healthy("Tripletex integration is responsive");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Tripletex integration failed", ex);
        }
    }
}

// Registration
services.AddHealthChecks()
    .AddCheck<TripletexHealthCheck>("tripletex")
    .AddCheck<DuettHealthCheck>("duett");
```

---

**Questions for clarification:**

1. **Message Queues**: Do you use any message queue systems (Azure Service Bus, RabbitMQ) for async integration processing?

2. **Integration Frequency**: How often do sync operations run? Real-time, scheduled batches, or triggered by events?

3. **Error Handling**: What happens when external systems are down? Do you have fallback mechanisms or queue systems?

4. **Data Mapping**: Are there complex business rules for mapping data between systems, or is it mostly direct field mapping?

5. **Integration Scope**: Which specific entities are synchronized between systems (customers, products, orders, invoices)?

6. **Authentication Details**: What specific auth methods do Tripletex and Duett use? OAuth 2.0, API keys, or other?

Please provide details so I can enhance the integration patterns documentation.
