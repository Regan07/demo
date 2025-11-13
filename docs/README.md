# Digitool ERP - Backend API

## Overview

Digitool is a comprehensive multi-tenant ERP solution designed for modern business operations. The backend is built with .NET Core and SQL Server, providing robust APIs for the Vue.js 2 frontend application.

## 🏗️ System Architecture

### Technology Stack
- **Backend**: .NET Core Web API
- **Database**: Microsoft SQL Server
- **ORM**: Hybrid approach using Dapper + Entity Framework Core
- **Authentication**: JWT Bearer Token
- **Caching**: Redis (in-memory caching)
- **Frontend**: Vue.js 2 (separate repository)
- **Integrations**: Norwegian accounting systems (Tripletex, PowerOffice, Fiken, Visma, etc.)

### Multi-Tenant Architecture
The system supports multiple tenants with:
- **Admin Database**: Centralized tenant management and configuration
- **Tenant Databases**: Isolated data per tenant
- **Domain-based routing**: Automatic tenant resolution from request context
- **Per-tenant integrations**: Each tenant can configure their preferred Norwegian accounting system

### Accounting System Integration Strategy
**Key Design Decision**: Digitool does not include built-in accounting functionality. Instead, we integrate with external Norwegian accounting systems to handle post-invoice accounting processes.

**Integration Approach**:
- **Multi-system support**: Tripletex, PowerOffice, Fiken, UniMicro, Visma Business, Visma eAccounting, Visma Lakks
- **Tenant-specific configuration**: Each tenant chooses their preferred accounting system
- **Dependency chain synchronization**: Customer → Contacts → CustomerAddress → Products → Invoice + InvoiceItems
- **Centralized orchestration**: All integrations managed through `SyncForIntegrations` service

## 📁 Project Structure

```
Avalia.Urdal.sln
├── Avalia.Urdal.API/          # 🎯 API Layer
│   ├── Controllers/           # API Controllers (JWT authenticated)
│   ├── Services/              # Business logic services
│   ├── Filters/               # Custom filters and middleware
│   ├── Configurations/        # API configurations
│   └── ...
├── Avalia.Urdal.DAL/          # 🗄️ Data Access Layer
│   ├── DBRepository.cs        # Tenant-specific data access
│   ├── AdminDBRepository.cs   # Admin database access
│   ├── Models/                # Entity models
│   └── Interfaces/            # Repository interfaces
├── Avalia.Urdal.BLL/          # 💼 Business Logic Layer
│   ├── Models/                # POCO classes, wrappers
│   ├── Services/              # Business logic services
│   └── Interfaces/            # Service contracts
├── Avalia.Urdal.DTO/          # 📦 Data Transfer Objects
│   ├── Request/               # API request models
│   ├── Response/              # API response models
│   └── Projections/           # Database projection DTOs
├── Avalia.Urdal.Cache/        # ⚡ Caching Layer
│   └── Redis implementation   # Settings and configuration caching
└── Avalia.Urdal.Test/         # 🧪 Unit Tests
    └── Test implementations
```

## 🔑 Core Patterns

### 1. Central Integration Orchestration

#### SyncForIntegrations Service
All external system integrations are orchestrated through a central service that manages:
- **Tenant-aware integration selection**: Each tenant can have different accounting systems enabled
- **Dependency chain validation**: Ensures prerequisites are met before syncing invoices
- **Error handling and logging**: Consistent error management across all integrations
- **Multi-system coordination**: Syncs to multiple accounting systems simultaneously

```csharp
public class SyncForIntegrations : ISyncForIntegrations
{
    // Norwegian Accounting System Services
    private readonly ITripletexServices _tripletexServices;
    private readonly IPowerOfficeServices _powerOfficeServices;
    private readonly IFikenServices _fikenServices;
    private readonly IVismaEAccountingServices _vismaEAccountingServices;
    
    // Integration lifecycle events
    public async Task<Customer> On_CustomerCreate(Customer customer)
    {
        var enabledIntegrations = await GetEnabledIntegrations();
        
        // Sync to all enabled accounting systems for this tenant
        foreach (var integration in enabledIntegrations)
        {
            await SyncCustomerToAccountingSystem(customer, integration);
        }
        
        return customer;
    }
    
    // Similar patterns for Product, Contact, Invoice entities
}
```

### 2. Repository Pattern (Data Access)

#### Admin Database Access
```csharp
// For tenant management and admin operations
IAdminDBRepository<T> adminRepo;
AdminDBRepository<T> implementation;

// Usage example
var tenants = await adminRepo.GetAll<Tenant>();
```

#### Tenant Database Access
```csharp
// For tenant-specific data operations
IDBRepository<T> tenantRepo;
DBRepository<T> implementation;

// Auto-resolves tenant context from JWT claims
var customers = await tenantRepo.GetMultiple(x => x.IsActive);
```

### 3. Controller Pattern

```csharp
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    // 1. Generic DB repository references
    private readonly IDBRepository<Customer> _customerRepository;
    
    // 2. Business logic services
    private readonly ICustomerServices _customerServices;
    
    // 3. Integration orchestration service
    private readonly ISyncForIntegrations _syncForIntegrations;
    
    // Constructor injection pattern
    public CustomerController(
        IDBRepository<Customer> customerRepository,
        ICustomerServices customerServices,
        ISyncForIntegrations syncForIntegrations)
    {
        _customerRepository = customerRepository;
        _customerServices = customerServices;
        _syncForIntegrations = syncForIntegrations;
    }
    
    [HttpPost]
    public async Task<Customer> Create([FromBody] Customer customer)
    {
        // 1. Save to database
        var savedCustomer = await _customerRepository.Insert(customer);
        
        // 2. Trigger integration sync to accounting systems
        await _syncForIntegrations.On_CustomerCreate(savedCustomer);
        
        return savedCustomer;
    }
}
```

### 4. Service Layer Pattern

```csharp
public class CustomerServices : ICustomerServices
{
    private readonly IDBRepository<Customer> _customerRepository;
    private readonly IAuthServices _authServices;
    
    public CustomerServices(
        IDBRepository<Customer> customerRepository,
        IAuthServices authServices)
    {
        _customerRepository = customerRepository;
        _authServices = authServices;
    }
    
    public async Task<Customer> GetCustomerWithValidation(int id)
    {
        // Business logic implementation
        var customer = await _customerRepository.GetById(id);
        
        // Tenant-aware validation
        if (customer.TenantId != _authServices.GetTenantId())
            throw new UnauthorizedAccessException();
            
        return customer;
    }
}
```

### 5. Integration Event Pattern

**Entity Lifecycle Events**: All entity creation/update operations trigger accounting system synchronization

```csharp
// Standard pattern for entity lifecycle events
public interface ISyncForIntegrations
{
    // Customer lifecycle (foundation for invoicing)
    Task<Customer> On_CustomerCreate(Customer customer);
    Task<Customer> On_CustomerUpdate(Customer customer);
    
    // Supporting entities (required for invoice sync)
    Task<Contact> On_ContactCreate(Contact contact);
    Task<CustomerAddress> On_CustomerAddressUpdate(Customer customer, CustomerAddress address);
    Task<Product> On_ProductCreate(Product product);
    Task<Product> On_ProductUpdate(Product product);
    
    // Invoice sync (depends on all above entities)
    Task<Invoice> On_InvoiceCreate(Invoice invoice);
    Task<Invoice> On_InvoiceUpdate(Invoice invoice);
    
    // Department and project support
    Task<Department> AddUpdateDepartmentForIntegration(Department department);
    Task<Project> On_ProjectCreate(Project project);
}

// Usage in controllers
[HttpPost]
public async Task<IActionResult> CreateInvoice([FromBody] Invoice invoice)
{
    try
    {
        // 1. Save invoice to database
        var savedInvoice = await _invoiceRepository.Insert(invoice);
        
        // 2. Trigger sync to enabled accounting systems
        // This validates dependencies (Customer, Products, etc.) and syncs accordingly
        await _syncForIntegrations.On_InvoiceCreate(savedInvoice);
        
        return Ok(savedInvoice);
    }
    catch (IntegrationException ex)
    {
        // Handle integration-specific errors
        return BadRequest($"Integration error: {ex.Message}");
    }
}
```
    {
        // Business logic implementation
        var customer = await _customerRepository.GetById(id);
        
        // Tenant-aware validation
        if (customer.TenantId != _authServices.GetTenantId())
            throw new UnauthorizedAccessException();
            
        return customer;
    }
}
```

## 🔐 Authentication & Multi-Tenancy

### JWT Authentication
- All controllers (except open endpoints) require JWT Bearer token
- Token contains tenant context and user information
- Automatic tenant resolution for database operations

### Tenant Isolation
```csharp
// DBRepository automatically handles tenant context
public class DBRepository<T> : IDBRepository<T>
{
    public DBRepository(
        IConnectionStringProvider connectionStringProvider,
        IAuthServices authServices)
    {
        // Resolves correct tenant database connection
        // Based on JWT claims or domain context
    }
}
```

## 🗄️ Database Architecture

### Admin Database
- **Purpose**: Tenant management, global configurations
- **Access**: `IAdminDBRepository<T>`
- **Contains**: Tenant definitions, admin users, global settings

### Tenant Databases
- **Purpose**: Business data per tenant
- **Access**: `IDBRepository<T>`
- **Contains**: Customers, Orders, Invoices, Products, etc.
- **Isolation**: Complete data separation per tenant

### ORM Approach
- **Dapper**: High-performance queries, stored procedures
- **Entity Framework Core**: Complex relationships, migrations
- **Hybrid**: Choose the right tool for each scenario

## ⚡ Caching Strategy

```csharp
// Redis-based caching for settings and configurations
Avalia.Urdal.Cache/
├── ICacheServices         # Caching interface
└── CacheServices         # Redis implementation

// Typical usage for settings tables
var settings = await _cacheServices.GetOrSet(
    "system_settings", 
    () => _repository.GetSystemSettings(),
    TimeSpan.FromHours(1)
);
```

## 🚀 Development Workflow

### Prerequisites
- .NET Core SDK
- SQL Server
- Redis (for caching)
- Node.js (for frontend tooling)

### Initial Setup
1. Clone the repository
2. Configure connection strings in appsettings
3. Run database migrations using DbUp
4. Configure Redis connection
5. Set up integration keys (Tripletex, PowerOffice, etc.)

### Database Migrations (DbUp)
The project uses DbUp for database migrations with a structured approach:

**Migration File Naming Convention:**
- Current pattern: `B{yyyymmdd}_{time}_{descriptive_name}.sql`
- Example: `B20250714_1256_alter_user_tbl.sql`

**Migration Process:**
1. Create new migration files in `Avalia.Urdal.API/Migrations/` folder
2. Use descriptive names for database changes
3. Migration files are executed in alphabetical order
4. DbUp tracks executed migrations to prevent re-execution
5. **IMPORTANT**: After creating migrations, update entity models in `DBModelGeneratorConfig.cs`:
   - Add new columns to existing entity classes
   - Add new entity classes for new tables
   - Remove fields/classes for dropped tables/columns
   - Follow existing patterns (nullable types, JsonConverter attributes, etc.)

📚 **See [Database Migrations Guide](database-migrations.md) for detailed migration patterns and best practices.**

### Background Jobs (Hangfire)
The system uses Hangfire for background job processing with comprehensive job management:

**Job Categories:**
- **Recurring Jobs**: Token renewal, equipment updates, order sync
- **Notification Jobs**: Email/SMS with AutomaticRetry attributes  
- **Integration Jobs**: Tripletex, Cordel, PowerOffice sync

**Job Configuration Example:**
```csharp
[AutomaticRetry(Attempts = 3, DelaysInSeconds = new int[] { 60, 120, 300 })]
public async Task SendNotificationEmail(int notificationId)
{
    // Notification logic with automatic retry on failure
}
```

📚 **See [Background Jobs Guide](background-jobs.md) for comprehensive job patterns, multi-tenant considerations, and monitoring strategies.**

### Adding New Features with Integration Support

1. **Create Entity Model** in `Avalia.Urdal.DAL/Models/`
2. **Add Integration Fields** for each supported accounting system (e.g., `Tripletex_Id`, `PowerOffice_Id`)
3. **Create DTOs** in `Avalia.Urdal.DTO/`
4. **Implement Service** in `Avalia.Urdal.API/Services/` (or `BLL`)
5. **Add Integration Events** in `SyncForIntegrations.cs` for entity lifecycle
6. **Create Controller** in `Avalia.Urdal.API/Controllers/` with integration triggers
7. **Add Unit Tests** in `Avalia.Urdal.Test/` including integration scenarios

### Integration Development Pattern

When adding new entities that should sync to accounting systems:

```csharp
// 1. Add integration ID fields to entity model
public class MyNewEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    // Integration tracking fields
    public string Tripletex_Id { get; set; }
    public string PowerOffice_Id { get; set; }
    public string Fiken_Id { get; set; }
    public string VismaEAccounting_Id { get; set; }
    
    // Error tracking
    public string IntegrationErrorMessage { get; set; }
}

// 2. Add sync methods to SyncForIntegrations.cs
public async Task<MyNewEntity> On_MyNewEntityCreate(MyNewEntity entity)
{
    var enabledIntegrations = await GetEnabledIntegrations();
    
    foreach (var integration in enabledIntegrations)
    {
        await SyncEntityToAccountingSystem(entity, integration);
    }
    
    return entity;
}

// 3. Add controller integration triggers
[HttpPost]
public async Task<IActionResult> Create([FromBody] MyNewEntity entity)
{
    var saved = await _repository.Insert(entity);
    await _syncForIntegrations.On_MyNewEntityCreate(saved);
    return Ok(saved);
}
```

### Business Logic Placement
- **Simple Operations**: Can be in controller methods
- **Complex Logic**: Should be in service classes
- **Integration Logic**: Centralized in `SyncForIntegrations` service
- **Future Goal**: Move all services from API to BLL layer

### Norwegian Accounting System Considerations
- **Dependency Validation**: Always ensure prerequisites (Customer, Products) exist before syncing invoices
- **Error Handling**: Store integration errors in `IntegrationErrorMessage` fields for user visibility
- **Tenant Configuration**: Respect each tenant's enabled integrations from `EnabledIntegration` table
- **Retry Logic**: Implement resilient patterns for external API calls
- **Testing**: Mock accounting system APIs for unit tests

## 🔧 Key Dependencies

```xml
<!-- Core Framework -->
<PackageReference Include="Microsoft.AspNetCore.App" />
<PackageReference Include="Microsoft.EntityFrameworkCore" />

<!-- Data Access -->
<PackageReference Include="Dapper.FastCrud" />
<PackageReference Include="System.Data.SqlClient" />

<!-- Authentication -->
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" />

<!-- Caching -->
<PackageReference Include="StackExchange.Redis" />

<!-- Utilities -->
<PackageReference Include="AutoMapper" />
<PackageReference Include="Newtonsoft.Json" />
```

## 🧪 Testing

- **Unit Tests**: Located in `Avalia.Urdal.Test/`
- **Coverage**: Repository patterns, service logic, controller endpoints
- **Mocking**: Entity Framework contexts, external dependencies

## 📚 Related Documentation

- [System Architecture](architecture.md) - Detailed technical architecture
- [Domain Models](domain-models.md) - Core business entities and relationships
- [Integration Patterns](integration-patterns.md) - External system integrations
- [Database Migrations](database-migrations.md) - DbUp migration workflow and best practices
- [Background Jobs](background-jobs.md) - Hangfire job patterns and multi-tenant processing
- [API Conventions](api-conventions.md) - Controller and endpoint standards
- [Database Schema](database-schema.md) - Table relationships and design

## 🤝 Development Standards

### Code Organization
- **Controllers**: Thin, focus on HTTP concerns and integration triggers
- **Services**: Rich business logic, testable
- **Repositories**: Data access only, no business logic
- **DTOs**: Clean separation between internal and external models
- **Integration Services**: Specialized services per accounting system

### Multi-Tenancy Guidelines
- Always use `IDBRepository<T>` for tenant data
- Use `IAdminDBRepository<T>` for admin operations only
- Leverage `IAuthServices` for tenant context
- Test tenant isolation in all features
- **Integration-specific**: Each tenant can have different accounting systems enabled

### Norwegian Accounting Integration Standards
- **Dependency Chain**: Always sync Customer → Contact → Address → Product → Invoice
- **Error Handling**: Use `IntegrationErrorMessage` fields for user-visible errors
- **Tenant Configuration**: Respect `EnabledIntegration` settings per tenant
- **ID Tracking**: Store external system IDs (e.g., `Tripletex_Id`) for reference
- **Validation**: Check prerequisites before attempting invoice synchronization
- **Resilience**: Implement retry logic and circuit breakers for external APIs

### Integration Testing Strategy
- **Mock External APIs**: Use mock services for accounting system integrations
- **Dependency Testing**: Verify sync order and prerequisite validation
- **Error Scenarios**: Test integration failure handling and recovery
- **Multi-tenant**: Ensure integration isolation between tenants

---

**Next Steps**: Review the architecture documentation for deeper technical details and integration patterns.
