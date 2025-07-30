# System Architecture - Digitool ERP

## 🏗️ High-Level Architecture

### System Overview
Digitool follows a **multi-layered, multi-tenant architecture** with clear separation of concerns and robust scalability patterns.

```
┌─────────────────────────────────────────────────────────────┐
│                     Vue.js 2 Frontend                      │
│                   (Separate Repository)                    │
└─────────────────────┬───────────────────────────────────────┘
                      │ HTTP/REST APIs
┌─────────────────────▼───────────────────────────────────────┐
│                  .NET Core Web API                         │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │ Controllers │ │ Middlewares │ │   Authentication    │   │
│  │             │ │             │ │    (JWT Bearer)     │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
└─────────────────────┬───────────────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────────────┐
│                 Business Logic Layer                       │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │   Services  │ │  AutoMapper │ │     Validation      │   │
│  │   (BLL/API) │ │             │ │                     │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
└─────────────────────┬───────────────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────────────┐
│                Data Access Layer (DAL)                     │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │  Repository │ │   Dapper    │ │  Entity Framework   │   │
│  │   Pattern   │ │             │ │       Core          │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
└─────────────────────┬───────────────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────────────┐
│                    Data Layer                              │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────┐   │
│  │  Admin DB   │ │ Tenant DB 1 │ │ Tenant DB N...      │   │
│  │ (SQL Server)│ │(SQL Server) │ │   (SQL Server)      │   │
│  └─────────────┘ └─────────────┘ └─────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
```

## 🔄 Multi-Tenant Architecture

### Tenant Resolution Strategy
```csharp
public class TenantResolutionFlow
{
    // Single Application Domain: app.digitool.no (shared by all tenants)
    
    // 1. User Authentication & Tenant Access
    // User logs in → SystemUser table lookup in Admin DB
    // SystemUser.Tenants field contains stringified array of accessible domains
    // Example: SystemUser.Tenants = "[\"company1.com\", \"company2.com\"]"
    
    // 2. Tenant Domain-to-Database Mapping
    // Admin.Tenant table maps: Domain → DBName
    // Example: Domain="company1.com" → DBName="Company1_DB"
    
    // 3. JWT Claims Generation & Tenant Switching
    // Initial login or tenant switch → JWT contains:
    // { 
    //   "user_id": "123", 
    //   "domain": "company1.com",           // Current tenant domain
    //   "dbname": "Company1_DB",            // Current tenant database
    //   "accessible_tenants": "[...]"       // All accessible tenant domains
    // }
    
    // 4. AuthServices Methods (Runtime Resolution)
    // GetUserId() → extracts user ID from JWT claims
    // GetDomain() → extracts current tenant domain from JWT
    // GetDbName() → extracts current tenant database name from JWT
    // GetConnectionString() → resolves full connection string for tenant DB
    
    // 5. Tenant Switching (Same Session)
    // User can switch tenants without re-login
    // New JWT issued with updated domain/dbname claims
    // AuthServices automatically resolves new tenant context
}
```

### Database Architecture
```
Admin Database (Central)
├── SystemUser                # Global user registry with tenant access
│   ├── Id, Username, Email   # User identity & authentication
│   ├── PasswordHash         # Secure authentication
│   └── Tenants              # Stringified array of accessible domains
├── Tenant                   # Domain-to-Database mapping table
│   ├── Domain               # Tenant domain (e.g., "company1.com")
│   └── DBName               # Corresponding database name (e.g., "Company1_DB")
├── TenantSettings          # Per-tenant configurations  
├── AdminUsers              # Platform administrators
├── SubscriptionPlans       # Billing & feature sets
└── GlobalSettings          # System-wide configurations

Tenant Database (Per Customer - mapped via Admin.Tenant table)
├── Users                   # Tenant-specific user details (synced from SystemUser)
├── Customers              # Business entities
├── Orders                 # Order management
├── Products               # Product catalog
├── Invoices               # Billing & invoicing
└── [Domain-specific tables] # ERP modules

Multi-Tenant User & Database Flow:
1. User exists in Admin.SystemUser with Tenants = "[\"domain1.com\", \"domain2.com\"]"
2. Admin.Tenant maps "domain1.com" → "Domain1_DB" and "domain2.com" → "Domain2_DB"
3. User record synchronized to Domain1_DB.Users and Domain2_DB.Users
4. JWT contains current tenant context (domain + dbname) + accessible tenant list
5. User can switch tenants in same session → new JWT with updated context
6. AuthServices resolves database connection from JWT.dbname claim
```

## 🎯 Dependency Injection Container

### Service Registration Pattern
```csharp
// Program.cs / Startup.cs
public void ConfigureServices(IServiceCollection services)
{
    // Infrastructure Services
    services.AddScoped<IConnectionStringProvider, ConnectionStringProvider>();
    services.AddScoped<IAuthServices, AuthServices>();
    
    // Repository Layer
    services.AddScoped(typeof(IDBRepository<>), typeof(DBRepository<>));
    services.AddScoped(typeof(IAdminDBRepository<>), typeof(AdminDBRepository<>));
    
    // Business Logic Services
    services.AddScoped<ICustomerServices, CustomerServices>();
    services.AddScoped<IOrderServices, OrderServices>();
    // ... other domain services
    
    // Caching
    services.AddSingleton<ICacheServices, RedisServices>();
    
    // External Integrations
    services.AddScoped<ITripletexServices, TripletexServices>();
    services.AddScoped<IDuettServices, DuettServices>();
}
```

## 🗄️ Data Access Patterns

### Repository Implementation Architecture
```csharp
public interface IDBRepository<T> where T : class
{
    // Generic CRUD operations with tenant isolation
    Task<T> GetById(int id);
    Task<IEnumerable<T>> GetMultiple(Expression<Func<T, bool>> predicate);
    Task<T> Insert(T entity);
    Task<bool> Update(T entity);
    Task<bool> Delete(int id);
    
    // Raw SQL execution with Dapper
    Task<IEnumerable<T>> Query(string sql, object parameters = null);
    Task<T> QuerySingle(string sql, object parameters = null);
}

public class DBRepository<T> : IDBRepository<T> where T : class
{
    private readonly IConnectionStringProvider _connectionProvider;
    private readonly IAuthServices _authServices;
    
    // Connection string automatically resolved by tenant context
    private string ConnectionString => 
        _connectionProvider.GetTenantConnectionString(_authServices.GetTenantId());
}
```

### Hybrid ORM Strategy
```csharp
// Use Case 1: Complex queries with Dapper
public async Task<OrderSummaryDto> GetOrderSummary(int orderId)
{
    const string sql = @"
        SELECT o.*, c.Name as CustomerName, 
               SUM(ol.Quantity * ol.Price) as TotalAmount
        FROM Orders o
        INNER JOIN Customers c ON o.CustomerId = c.Id
        INNER JOIN OrderLines ol ON o.Id = ol.OrderId
        WHERE o.Id = @OrderId
        GROUP BY o.Id, o.OrderNumber, c.Name";
        
    return await _repository.QuerySingle<OrderSummaryDto>(sql, new { OrderId = orderId });
}

// Use Case 2: Entity relationships with EF Core
public async Task<Order> GetOrderWithLines(int orderId)
{
    return await _context.Orders
        .Include(o => o.Customer)
        .Include(o => o.OrderLines)
            .ThenInclude(ol => ol.Product)
        .FirstOrDefaultAsync(o => o.Id == orderId);
}
```

## 🔐 Authentication & Authorization Flow

### JWT Authentication Pipeline
```
1. User Login Request (app.digitool.no)
   ├── Validate Credentials against Admin.SystemUser
   ├── Parse SystemUser.Tenants field (stringified array of accessible domains)
   ├── Lookup Admin.Tenant table for Domain → DBName mapping
   └── Generate JWT Token
       ├── Claims: { Constants.ID, Constants.USERNAME, Constants.DOMAIN, Constants.DBNAME, Constants.CONNECTIONSTRING }
       ├── Role Claims: { Constants.IS_ADMIN, Constants.IS_CUSTOMER_USER, Constants.IS_EXTERNAL_EMPLOYEE }
       └── Expiration: Configurable

2. API Request with Token
   ├── JWT Middleware Validation
   ├── AuthServices extracts tenant context from claims:
   │   ├── GetUserId() → Constants.ID claim ("user_id")
   │   ├── GetUserName() → Constants.USERNAME claim ("user_username")  
   │   ├── GetDomain() → Constants.DOMAIN claim ("domain")
   │   ├── GetDbName() → Constants.DBNAME claim ("dbname")
   │   └── GetConnectionString() → Constants.CONNECTIONSTRING claim ("connection_string")
   └── Execute Controller Action

3. Database Access
   ├── IDBRepository auto-resolves tenant DB using AuthServices.GetDbName()
   ├── IAdminDBRepository always uses Admin DB connection
   └── Return tenant-isolated data

4. Tenant Switching (Same Session)
   ├── User selects different tenant from accessible list
   ├── Validate domain exists in SystemUser.Tenants array
   ├── Lookup new Domain → DBName mapping from Admin.Tenant
   ├── Issue new JWT with updated Constants.DOMAIN and Constants.DBNAME claims
   └── AuthServices automatically resolves new tenant context

5. User Synchronization
   ├── SystemUser created/updated in Admin DB
   ├── Code logic automatically creates/updates corresponding User in tenant DBs
   └── Maintains consistency across Admin.SystemUser and TenantDB.Users
```

### Security Layers
```csharp
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[TenantFilter] // Custom filter for tenant validation
[Route("api/[controller]")]
public class SecureController : ControllerBase
{
    // All actions automatically tenant-isolated
    // All data operations use tenant-specific context
}
```

### AuthServices Implementation
```csharp
public class AuthServices : IAuthServices
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    // Core tenant resolution methods
    public int GetUserId()
    {
        var strVal = _httpContextAccessor.HttpContext.User.FindFirst(Constants.ID)?.Value; // "user_id"
        return !string.IsNullOrEmpty(strVal) ? Int32.Parse(strVal) : 0;
    }
    
    public string GetUserName()
    {
        return _httpContextAccessor.HttpContext.User.FindFirst(Constants.USERNAME)?.Value; // "user_username"
    }
    
    public string GetDomain()
    {
        return _httpContextAccessor.HttpContext.User.FindFirst(Constants.DOMAIN)?.Value; // "domain"
    }
    
    public string GetDbName()
    {
        return _httpContextAccessor.HttpContext.User.FindFirst(Constants.DBNAME)?.Value; // "dbname"
    }
    
    public string GetConnectionString()
    {
        return _httpContextAccessor.HttpContext.User.FindFirst(Constants.CONNECTIONSTRING)?.Value; // "connection_string"
    }
    
    // User role/permission methods
    public bool IsAdmin() => GetBooleanClaim(Constants.IS_ADMIN); // "is_admin"
    public bool IsCustomerUser() => GetBooleanClaim(Constants.IS_CUSTOMER_USER); // "is_customer_user"
    public bool IsExternalEmployee() => GetBooleanClaim(Constants.IS_EXTERNAL_EMPLOYEE); // "is_external_employee"
    public bool IsSharePointUser() => GetBooleanClaim(Constants.IS_SHAREPOINT_USER); // "is_sharepoint_user"
    
    private bool GetBooleanClaim(string claimType)
    {
        var value = _httpContextAccessor.HttpContext.User.FindFirst(claimType)?.Value;
        return !string.IsNullOrEmpty(value) && Convert.ToBoolean(value);
    }
    
    // Additional utility methods
    public string GetSystemLang()
    {
        var lang = "no"; // Default Norwegian
        if (_httpContextAccessor.HttpContext.Request.Headers?.ContainsKey(Constants.NETWORK_HEADER_LANGUAGE) == true)
        {
            lang = _httpContextAccessor.HttpContext.Request.Headers[Constants.NETWORK_HEADER_LANGUAGE];
        }
        return lang;
    }
}
```

## ⚡ Performance & Caching Architecture

### Redis Caching Strategy
```csharp
public class CacheKeyStrategy
{
    // Pattern: {tenant}:{entity}:{key}
    public static string UserSettings(string tenantId, int userId) 
        => $"{tenantId}:user_settings:{userId}";
        
    public static string SystemSettings(string tenantId) 
        => $"{tenantId}:system_settings";
        
    // Global cache (not tenant-specific)
    public static string CountryList() => "global:countries";
}

// Cache-aside pattern implementation
public async Task<List<CountryDto>> GetCountries()
{
    return await _cache.GetOrSetAsync("global:countries", async () =>
    {
        return await _repository.GetAll<Country>();
    }, TimeSpan.FromHours(24));
}
```

### Connection Pooling & Resource Management
```csharp
public class ConnectionStringProvider : IConnectionStringProvider
{
    // Tenant-specific connection strings with pooling
    private readonly Dictionary<string, string> _tenantConnections;
    
    public string GetTenantConnectionString(string tenantId)
    {
        // Connection pooling handled by SQL Server provider
        // Max pool size configured per tenant based on subscription
        return _tenantConnections[tenantId];
    }
}
```

## 🔄 Request/Response Flow

### Typical API Request Lifecycle
```
1. HTTP Request → API Gateway
2. JWT Validation → Tenant Resolution
3. Controller Action → Service Layer
4. Repository → Database Query
5. Data Mapping → DTO Response
6. HTTP Response → Frontend
```

### Error Handling Pipeline
```csharp
public class GlobalExceptionMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (TenantNotFoundException ex)
        {
            // 404 with tenant-specific error
        }
        catch (UnauthorizedAccessException ex)
        {
            // 401 with security context
        }
        catch (BusinessLogicException ex)
        {
            // 400 with validation details
        }
        // ... other exception types
    }
}
```

## 📊 Monitoring & Observability

### Logging Strategy
```csharp
// Structured logging with tenant context
_logger.LogInformation("Order created {OrderId} for tenant {TenantId}", 
    orderId, _authServices.GetTenantId());

// Performance monitoring
using (_logger.BeginScope("Processing order {OrderId}", orderId))
{
    var stopwatch = Stopwatch.StartNew();
    // ... business logic
    _logger.LogMetric("order_processing_time", stopwatch.ElapsedMilliseconds);
}
```

## 🔧 Configuration Management

### Multi-Environment Setup
```
appsettings.json                 # Base configuration
appsettings.Development.json     # Development overrides
appsettings.Digitool.json        # Production Digitool
appsettings.DigitoolStaging.json # Staging environment
appsettings.DigitoolTesting.json # Testing environment
appsettings.NovapDigital.json    # Partner environment
```

---

**Questions for clarification:**

1. **Database Scaling**: Do you use database sharding or separate SQL Server instances per tenant?

2. **API Gateway**: Is there a reverse proxy/API gateway layer (nginx, IIS, Azure API Management) in front of the .NET Core API?

3. **Background Processing**: Are there any background jobs, message queues, or worker services for async processing?

4. **File Storage**: How are documents/files handled? Azure Blob Storage, local file system, or database BLOBs?

5. **Deployment**: What's the deployment strategy? Containers, IIS, Azure App Service, on-premises?

Please provide details on any of these areas so I can enhance the architecture documentation accordingly.
