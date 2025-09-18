# 🔄 Background Jobs with Hangfire

## Overview

The Digitool ERP system uses Hangfire for background job processing, handling everything from integration synchronization to scheduled notifications. This provides reliable, scalable background processing with built-in retry mechanisms and monitoring.

## Hangfire Architecture

### Job Categories

The background jobs are organized into logical categories within the `HangfireJobs` folder:

```
HangfireJobs/
├── RecurringJobs/           # Scheduled recurring tasks
├── NotificationHangfireServices.cs  # Email/SMS notifications
├── TripletexServices.cs     # Tripletex integration jobs
├── CordelServices.cs        # Cordel integration jobs
├── EquipmentServices.cs     # Equipment-related jobs
└── CustomerServices.cs      # Customer management jobs
```

### Core Job Types

1. **Recurring Jobs**: Scheduled tasks that run at fixed intervals
2. **Fire-and-Forget Jobs**: One-time jobs triggered by events
3. **Delayed Jobs**: Jobs scheduled to run at specific times
4. **Continuous Jobs**: Long-running background processes

## Job Implementation Patterns

### 1. Notification Jobs

```csharp
[AutomaticRetry(Attempts = 3, DelaysInSeconds = new int[] { 60, 120, 300 })]
public async Task SendNotificationEmail(int notificationId)
{
    try
    {
        var notification = await _repository.GetNotification(notificationId);
        if (notification == null) return;

        var emailContent = await _emailService.BuildEmailContent(notification);
        await _emailService.SendEmail(emailContent);
        
        // Update notification status
        notification.SentAt = DateTime.UtcNow;
        notification.Status = "Sent";
        await _repository.UpdateNotification(notification);
    }
    catch (Exception ex)
    {
        // Log error - Hangfire will automatically retry
        _logger.LogError(ex, "Failed to send notification {NotificationId}", notificationId);
        throw; // Re-throw to trigger retry
    }
}
```

### 2. Integration Sync Jobs

```csharp
[AutomaticRetry(Attempts = 5, DelaysInSeconds = new int[] { 30, 60, 120, 300, 600 })]
public async Task SyncCustomerToTripletex(int customerId)
{
    var customer = await _customerRepository.GetById(customerId);
    if (customer?.Tripletex_Id != null) return; // Already synced

    try
    {
        var tripletexCustomer = await _tripletexService.CreateCustomer(customer);
        
        // Update customer with external ID
        customer.Tripletex_Id = tripletexCustomer.Id.ToString();
        customer.IntegrationErrorMessage = null;
        await _customerRepository.Update(customer);
        
        _logger.LogInformation("Customer {CustomerId} synced to Tripletex as {TripletexId}", 
            customerId, tripletexCustomer.Id);
    }
    catch (Exception ex)
    {
        // Store error for user visibility
        customer.IntegrationErrorMessage = ex.Message;
        await _customerRepository.Update(customer);
        
        _logger.LogError(ex, "Failed to sync customer {CustomerId} to Tripletex", customerId);
        throw; // Trigger retry
    }
}
```

### 3. Recurring Maintenance Jobs

```csharp
public class RecurringJobServices
{
    [DisableConcurrentExecution(timeoutInSeconds: 300)]
    public async Task RefreshIntegrationTokens()
    {
        var tenants = await _adminRepository.GetAllTenants();
        
        foreach (var tenant in tenants)
        {
            await _tenantSwitcher.SwitchToTenant(tenant.Id);
            
            // Check and refresh tokens that expire within 24 hours
            var integrations = await _integrationRepository.GetExpiringTokens(24);
            
            foreach (var integration in integrations)
            {
                try
                {
                    var newToken = await _integrationService.RefreshToken(integration);
                    await _integrationRepository.UpdateToken(integration.Id, newToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to refresh token for {Integration} in tenant {TenantId}", 
                        integration.Type, tenant.Id);
                }
            }
        }
    }
}
```

## Job Scheduling

### Recurring Job Configuration

```csharp
// In Startup.cs or Program.cs
public void ConfigureHangfireJobs()
{
    // Token refresh every 4 hours
    RecurringJob.AddOrUpdate<RecurringJobServices>(
        "refresh-integration-tokens",
        x => x.RefreshIntegrationTokens(),
        "0 */4 * * *"); // Cron expression

    // Equipment status sync every hour
    RecurringJob.AddOrUpdate<EquipmentServices>(
        "sync-equipment-status",
        x => x.SyncEquipmentStatus(),
        "0 * * * *");

    // Daily order processing at 2 AM
    RecurringJob.AddOrUpdate<OrderServices>(
        "process-pending-orders",
        x => x.ProcessPendingOrders(),
        "0 2 * * *");
}
```

### Event-Triggered Jobs

```csharp
// In OrderController.cs
[HttpPost]
public async Task<IActionResult> CreateOrder([FromBody] Order order)
{
    var savedOrder = await _orderRepository.Insert(order);
    
    // Trigger background sync to accounting systems
    BackgroundJob.Enqueue<SyncForIntegrations>(
        x => x.On_OrderCreate(savedOrder.Id));
    
    // Schedule reminder email for 24 hours
    BackgroundJob.Schedule<NotificationHangfireServices>(
        x => x.SendOrderReminderEmail(savedOrder.Id),
        TimeSpan.FromHours(24));
    
    return Ok(savedOrder);
}
```

## Multi-Tenant Job Processing

### Tenant Context in Jobs

```csharp
[AutomaticRetry(Attempts = 3)]
public async Task ProcessTenantSpecificJob(int tenantId, int entityId)
{
    // Switch to tenant context
    await _tenantSwitcher.SwitchToTenant(tenantId);
    
    try
    {
        // Perform tenant-specific operations
        var entity = await _repository.GetById(entityId);
        await ProcessEntity(entity);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Job failed for tenant {TenantId}, entity {EntityId}", 
            tenantId, entityId);
        throw;
    }
}
```

### Multi-Tenant Recurring Jobs

```csharp
[DisableConcurrentExecution(timeoutInSeconds: 600)]
public async Task ProcessAllTenantsJob()
{
    var tenants = await _adminRepository.GetActiveTenants();
    
    var tasks = tenants.Select(async tenant =>
    {
        try
        {
            await _tenantSwitcher.SwitchToTenant(tenant.Id);
            await ProcessTenantData();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed processing tenant {TenantId}", tenant.Id);
        }
    });
    
    await Task.WhenAll(tasks);
}
```

## Job Attributes and Configuration

### AutomaticRetry Attribute

```csharp
// Basic retry with default settings
[AutomaticRetry]
public async Task SimpleJob() { }

// Custom retry configuration
[AutomaticRetry(Attempts = 5, DelaysInSeconds = new int[] { 10, 30, 60, 180, 300 })]
public async Task ComplexIntegrationJob() { }

// No retry for certain operations
[AutomaticRetry(Attempts = 0)]
public async Task OneTimeOnlyJob() { }
```

### Concurrency Control

```csharp
// Prevent concurrent execution of the same job
[DisableConcurrentExecution(timeoutInSeconds: 300)]
public async Task ExclusiveJob() { }

// Allow multiple instances but limit concurrency
[DisableConcurrentExecution(timeoutInSeconds: 60)]
public async Task LimitedConcurrencyJob() { }
```

### Job Filters

```csharp
// Custom job filter for logging
public class JobLoggingFilter : JobFilterAttribute, IServerFilter
{
    public void OnPerforming(PerformingContext filterContext)
    {
        var logger = filterContext.BackgroundJob.Job.Args.OfType<ILogger>().FirstOrDefault();
        logger?.LogInformation("Starting job {JobName}", filterContext.BackgroundJob.Job.Method.Name);
    }

    public void OnPerformed(PerformedContext filterContext)
    {
        var logger = filterContext.BackgroundJob.Job.Args.OfType<ILogger>().FirstOrDefault();
        if (filterContext.Exception == null)
        {
            logger?.LogInformation("Job {JobName} completed successfully", 
                filterContext.BackgroundJob.Job.Method.Name);
        }
        else
        {
            logger?.LogError(filterContext.Exception, "Job {JobName} failed", 
                filterContext.BackgroundJob.Job.Method.Name);
        }
    }
}
```

## Common Job Patterns

### 1. Integration Synchronization

```csharp
public class IntegrationSyncJob
{
    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new int[] { 60, 300, 900 })]
    public async Task SyncEntityToAllSystems<T>(int entityId) where T : class
    {
        var entity = await _repository.GetById<T>(entityId);
        var enabledIntegrations = await _integrationRepository.GetEnabledIntegrations();
        
        var syncTasks = enabledIntegrations.Select(async integration =>
        {
            try
            {
                await _syncService.SyncToSystem(entity, integration);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to sync {EntityType} {EntityId} to {Integration}", 
                    typeof(T).Name, entityId, integration.Type);
                // Don't rethrow - allow other integrations to continue
            }
        });
        
        await Task.WhenAll(syncTasks);
    }
}
```

### 2. Notification Processing

```csharp
public class NotificationProcessor
{
    [AutomaticRetry(Attempts = 3)]
    public async Task ProcessNotificationQueue()
    {
        var pendingNotifications = await _notificationRepository.GetPendingNotifications(100);
        
        var processingTasks = pendingNotifications.Select(async notification =>
        {
            try
            {
                await ProcessSingleNotification(notification);
            }
            catch (Exception ex)
            {
                notification.ErrorMessage = ex.Message;
                notification.Status = "Failed";
                await _notificationRepository.Update(notification);
            }
        });
        
        await Task.WhenAll(processingTasks);
    }
}
```

### 3. Data Cleanup Jobs

```csharp
public class MaintenanceJobs
{
    [DisableConcurrentExecution(timeoutInSeconds: 1800)]
    public async Task CleanupOldData()
    {
        // Clean up old audit logs (older than 1 year)
        var cutoffDate = DateTime.UtcNow.AddYears(-1);
        await _auditRepository.DeleteOldEntries(cutoffDate);
        
        // Clean up temporary files
        await _fileService.CleanupTempFiles(TimeSpan.FromDays(7));
        
        // Archive old invoices
        await _invoiceService.ArchiveOldInvoices(TimeSpan.FromYears(2));
    }
}
```

## Job Monitoring and Management

### Hangfire Dashboard

Access the Hangfire dashboard at `/hangfire` to monitor:
- **Jobs**: View all jobs, their status, and execution history
- **Recurring Jobs**: Manage scheduled jobs and trigger manual execution
- **Retries**: Review failed jobs and retry attempts
- **Servers**: Monitor Hangfire server instances
- **Statistics**: View job execution statistics and performance metrics

### Custom Job Monitoring

```csharp
public class JobMonitoringService
{
    public async Task<JobStatistics> GetJobStatistics()
    {
        using var connection = JobStorage.Current.GetConnection();
        
        return new JobStatistics
        {
            EnqueuedCount = connection.GetEnqueuedCount("default"),
            FailedCount = connection.GetFailedCount(),
            ProcessingCount = connection.GetProcessingCount(),
            SucceededCount = connection.GetSucceededCount(),
            RecurringJobCount = connection.GetRecurringJobs().Count
        };
    }
    
    public async Task<List<FailedJob>> GetRecentFailedJobs(int count = 50)
    {
        using var connection = JobStorage.Current.GetConnection();
        var failedJobs = connection.GetFailedJobs(0, count);
        
        return failedJobs.Select(job => new FailedJob
        {
            Id = job.Key,
            Type = job.Value.Job.Type.Name,
            Method = job.Value.Job.Method.Name,
            Exception = job.Value.Exception,
            FailedAt = job.Value.FailedAt
        }).ToList();
    }
}
```

## Error Handling and Resilience

### Retry Strategies

```csharp
// Exponential backoff for external API calls
[AutomaticRetry(Attempts = 5, DelaysInSeconds = new int[] { 2, 4, 8, 16, 32 })]
public async Task CallExternalAPI() { }

// Fixed intervals for database operations
[AutomaticRetry(Attempts = 3, DelaysInSeconds = new int[] { 30, 30, 30 })]
public async Task DatabaseOperation() { }

// Quick retries for transient issues
[AutomaticRetry(Attempts = 10, DelaysInSeconds = new int[] { 1, 1, 2, 2, 5, 5, 10, 10, 15, 15 })]
public async Task TransientOperation() { }
```

### Circuit Breaker Pattern

```csharp
public class ResilientJobService
{
    private readonly CircuitBreaker _circuitBreaker;
    
    [AutomaticRetry(Attempts = 3)]
    public async Task CallExternalService(int entityId)
    {
        if (_circuitBreaker.IsOpen)
        {
            _logger.LogWarning("Circuit breaker is open, skipping external service call");
            return;
        }
        
        try
        {
            await _externalService.ProcessEntity(entityId);
            _circuitBreaker.RecordSuccess();
        }
        catch (Exception ex)
        {
            _circuitBreaker.RecordFailure();
            throw;
        }
    }
}
```

### Dead Letter Queue

```csharp
[AutomaticRetry(Attempts = 0)] // No automatic retry
public async Task ProcessDeadLetterJob(string originalJobData, string errorDetails)
{
    // Log the failed job for manual investigation
    await _deadLetterRepository.InsertFailedJob(new FailedJobRecord
    {
        JobData = originalJobData,
        ErrorDetails = errorDetails,
        CreatedAt = DateTime.UtcNow
    });
    
    // Optionally notify administrators
    await _notificationService.NotifyAdmins($"Job failed permanently: {errorDetails}");
}
```

## Performance Considerations

### Job Batching

```csharp
[DisableConcurrentExecution(timeoutInSeconds: 300)]
public async Task ProcessInBatches<T>(List<int> entityIds) where T : class
{
    const int batchSize = 50;
    
    for (int i = 0; i < entityIds.Count; i += batchSize)
    {
        var batch = entityIds.Skip(i).Take(batchSize).ToList();
        var batchTasks = batch.Select(ProcessSingleEntity<T>);
        await Task.WhenAll(batchTasks);
        
        // Brief pause between batches to avoid overwhelming the system
        await Task.Delay(100);
    }
}
```

### Resource Management

```csharp
public class ResourceManagedJob
{
    [AutomaticRetry(Attempts = 3)]
    public async Task ProcessLargeDataset(int datasetId)
    {
        using var connectionSemaphore = await _connectionPool.AcquireAsync();
        using var memoryScope = _memoryManager.CreateScope();
        
        try
        {
            var data = await _dataService.LoadDataset(datasetId);
            await ProcessData(data);
        }
        finally
        {
            // Resources automatically released by using statements
            GC.Collect(); // Force cleanup after large operations
        }
    }
}
```

## Testing Background Jobs

### Unit Testing Jobs

```csharp
[Test]
public async Task SyncCustomerToTripletex_ShouldUpdateCustomerWithTripletexId()
{
    // Arrange
    var customer = new Customer { Id = 1, Name = "Test Customer" };
    var tripletexCustomer = new TripletexCustomer { Id = 123 };
    
    _customerRepository.Setup(x => x.GetById(1)).ReturnsAsync(customer);
    _tripletexService.Setup(x => x.CreateCustomer(customer)).ReturnsAsync(tripletexCustomer);
    
    // Act
    await _jobService.SyncCustomerToTripletex(1);
    
    // Assert
    _customerRepository.Verify(x => x.Update(It.Is<Customer>(c => 
        c.Tripletex_Id == "123" && c.IntegrationErrorMessage == null)), Times.Once);
}
```

### Integration Testing

```csharp
[Test]
public async Task JobExecution_ShouldCompleteSuccessfully()
{
    // Arrange
    BackgroundJob.Enqueue<TestJobService>(x => x.TestJob());
    
    // Act - Wait for job completion
    await WaitForJobCompletion(TimeSpan.FromSeconds(30));
    
    // Assert
    var jobStatistics = await _monitoringService.GetJobStatistics();
    Assert.That(jobStatistics.SucceededCount, Is.GreaterThan(0));
}
```

## Best Practices

### 1. Job Design
- Keep jobs idempotent (safe to run multiple times)
- Make jobs stateless where possible
- Use appropriate retry strategies for different operation types
- Include comprehensive logging

### 2. Error Handling
- Store integration errors in database for user visibility
- Use circuit breakers for external service calls
- Implement dead letter queues for permanently failed jobs
- Provide manual retry mechanisms for critical operations

### 3. Performance
- Batch operations when processing multiple entities
- Use connection pooling for database operations
- Implement proper resource cleanup
- Monitor job execution times and optimize slow jobs

### 4. Monitoring
- Set up alerts for job failures
- Monitor job queue depths
- Track success/failure rates
- Log job execution metrics

### 5. Multi-Tenancy
- Always include tenant context in job parameters
- Ensure proper tenant switching in job execution
- Isolate tenant data processing
- Handle tenant-specific configuration differences
