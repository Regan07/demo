using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Hangfire;
using Hangfire.States;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class DBBackgroundActionsManager : IDBBackgroundActionsManager
    {
        private readonly IRedisConnectionManager _redisConnectionManager;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DBBackgroundActionsManager(
            IRedisConnectionManager redisConnectionManager,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IHttpContextAccessor httpContextAccessor = null) // Optional - null when called from background jobs
        {
            _redisConnectionManager = redisConnectionManager;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task ProcessAction<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            //equipment dates update
            await DoEquipmentDatesUpdate(dbName, connectionStringId, obj);

            //product pagination handling
            await DoProductPaginationView(dbName, connectionStringId, obj, dbOperationType);

            DoProductStockHistoryHandling(dbName, connectionStringId, obj, dbOperationType);

            //equipment pagination handling
            await DoEquipmentPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //equipment pagination handling
            DoProductPaginationView(dbName, connectionStringId, obj, dbOperationType);
            
            //customer pagination handling
            await DoCustomerPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //order pagination handling
            await DoOrderPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //offer pagination handling
            await DoOfferPaginationView(dbName, connectionStringId, obj, dbOperationType);

            // report table update
            await DoWrepOrderTotalsUpdate(dbName, connectionStringId, obj, dbOperationType);

            // turnover summary handling
            await DoTurnoverSummaryUpdate(dbName, connectionStringId, obj, dbOperationType);

            // webhook triggering
            await DoWebhookTrigger(dbName, connectionStringId, obj, dbOperationType);
        }

        public void DoDBAuditLogs<T>(string dbName, string connectionStringId, int userId, T oldObject, T newObject)
        {
            if (oldObject != null && newObject != null)
            {
                int recordId = GetIntPropertyValue(oldObject, "Id");
                if (recordId > 0)
                {
                    IDBAuditLogServices dBAuditLogServices = new DBAuditLogServices(_configuration, _connectionStringProvider);
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => dBAuditLogServices.InsertDBAuditLogs<T>(dbName, connectionStringId, userId, recordId, oldObject, newObject)),
                        new Hangfire.States.EnqueuedState("low")
                    );
                }
            }
        }

        private void DoProductStockHistoryHandling<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            if (dbOperationType == DBOperationTypeEnum.INSERT)
            {
                IStockTransactionDBActionsServices stockDBActionsServices = new StockTransactionDBActionsServices(_configuration, _connectionStringProvider);

                switch (typeof(T).Name)
                {
                    case nameof(ProductStockHistory):
                        {
                            int historyId = GetIntPropertyValue(obj, nameof(ProductStockHistory.Id));
                            int productId = GetIntPropertyValue(obj, nameof(ProductStockHistory.ProductId));
                            DateTime dateVal = GetDateTimePropertyValue(obj, nameof(ProductStockHistory.Date));
                            if (historyId != 0 && productId != 0)
                            {
                                new Hangfire.BackgroundJobClient().Create(
                                    Hangfire.Common.Job.FromExpression(() => stockDBActionsServices.AddStockTransaction(dbName, connectionStringId, productId, dateVal)),
                                    new Hangfire.States.EnqueuedState("critical")
                                );
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        private async Task DoEquipmentDatesUpdate<T>(string dbName, string connectionStringId, T obj)
        {
            IEquipmentDBActionsServices equipmentDBActionsServices = new EquipmentDBActionsServices(_configuration, _connectionStringProvider);
            // IVismaLakksSyncDBActionServices vismaLakksSyncDBActionServices = new VismaLakksSyncDBActionServices(_configuration, _connectionStringProvider);
            IOrderDBActionsServices orderDBActionsServices = new OrderDBActionsServices(_configuration, _connectionStringProvider);
            IStockTransactionDBActionsServices stockDBActionsServices = new StockTransactionDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(DAL.Models.Order)://Order table
                    {
                        int orderId = GetIntPropertyValue(obj, nameof(DAL.Models.Order.Id));
                        if (orderId != 0)
                        {

                            IDatabase cache = _redisConnectionManager.GetDatabase();
                            //{
                            //    string keyName = $"UpdateEquipmentNextServiceDate_OnOrderUpdate_{orderId}";
                            //    keyName = constructKeyName(dbName, keyName);
                            //    var keyExists = await cache.KeyExistsAsync(keyName);
                            //    if (!keyExists)
                            //    {
                            //        Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentNextServiceDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));
                            //        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                            //    }
                            //}
                            {
                                string keyName = $"UpdateEquipmentLastVisitDate_OnOrderUpdate_{orderId}";
                                keyName = constructKeyName(dbName, keyName);
                                var keyExists = await cache.KeyExistsAsync(keyName);
                                if (!keyExists)
                                {
                                    Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentLastVisitDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));
                                    await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                }
                            }

                            {
                                //update project status!
                                new Hangfire.BackgroundJobClient().Create(
                                    Hangfire.Common.Job.FromExpression(() => orderDBActionsServices.UpdateProjectStatusWhenOrderStatusIsUpdated(dbName, connectionStringId, orderId)),
                                    new Hangfire.States.EnqueuedState("critical")
                                );
                            }

                            //int orderStatus = GetIntPropertyValue(obj, nameof(DAL.Models.Order.Status));
                            //if (orderStatus == 5) // invoiced
                            //{
                            //    // update invoiced
                            //    new Hangfire.BackgroundJobClient().Create(
                            //        Hangfire.Common.Job.FromExpression(() => orderDBActionsServices.UpdateUnInvoicedRowsCountWhenOrderOverviewModified(dbName, connectionStringId, orderId)),
                            //        new Hangfire.States.EnqueuedState("critical")
                            //    );
                            //}
                        }
                    }
                    break;
                case nameof(OrderEquipment):
                    {
                        int orderId = GetIntPropertyValue(obj, nameof(OrderEquipment.Order_Id));
                        if (orderId > 0)
                        {
                            IDatabase cache = _redisConnectionManager.GetDatabase();
                            //{
                            //    string keyName = $"UpdateEquipmentNextServiceDate_OnOrderUpdate_{orderId}";
                            //    keyName = constructKeyName(dbName, keyName);
                            //    var keyExists = await cache.KeyExistsAsync(keyName);
                            //    if (!keyExists)
                            //    {
                            //        Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentNextServiceDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));
                            //        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                            //    }
                            //}
                            {
                                string keyName = $"UpdateEquipmentLastVisitDate_OnOrderUpdate_{orderId}";
                                keyName = constructKeyName(dbName, keyName);
                                var keyExists = await cache.KeyExistsAsync(keyName);
                                if (!keyExists)
                                {
                                    Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentLastVisitDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));
                                    await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                }
                            }
                        }

                    }
                    break;
                case nameof(ProductStockHistory):
                    {
                        int historyId = GetIntPropertyValue(obj, nameof(ProductStockHistory.Id));
                        int productId = GetIntPropertyValue(obj, nameof(ProductStockHistory.ProductId));
                        DateTime dateVal = GetDateTimePropertyValue(obj, nameof(ProductStockHistory.Date));
                        if (historyId != 0 && productId != 0)
                        {
                            Hangfire.BackgroundJob.Enqueue(() => stockDBActionsServices.AddStockTransaction(dbName, connectionStringId, productId, dateVal));
                        }
                    }
                    break;
                case nameof(DAL.Models.Inspection)://Inspection table
                    {
                        int equipmentId = GetIntPropertyValue(obj, nameof(DAL.Models.Inspection.EquipmentId));
                        if (equipmentId != 0)
                        {

                            IDatabase cache = _redisConnectionManager.GetDatabase();
                            {
                                string keyName = $"UpdateEquipmentLastVisitDate_OnInspectionUpdate_{equipmentId}";
                                keyName = constructKeyName(dbName, keyName);
                                var keyExists = await cache.KeyExistsAsync(keyName);
                                if (!keyExists)
                                {
                                    Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentLastVisitDate_OnInspectionUpdate(dbName, connectionStringId, equipmentId), TimeSpan.FromSeconds(7));//update next visit
                                    await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                }
                            }
                        }
                    }
                    break;
                default: 
                    break;
            }
        }


        private async Task DoEquipmentPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            EquipmentDBActionsServices equipmentDBActionsServices = new EquipmentDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(Equipment):
                    {
                        int equipmentId = GetIntPropertyValue(obj, nameof(Equipment.Id));
                        if (equipmentId != 0)
                        {
                            // HYBRID APPROACH: "Sync Now + Async Backup"
                            bool shouldExecuteSync = false;
                            
                            var httpContext = _httpContextAccessor?.HttpContext;
                            if (httpContext != null)
                            {
                                string executionKey = constructKeyName(dbName, $"EquipmentPagination_SyncExecuted_{equipmentId}");
                                
                                if (!httpContext.Items.ContainsKey(executionKey))
                                {
                                    shouldExecuteSync = true;
                                    httpContext.Items[executionKey] = true;
                                }
                            }
                            else
                            {
                                IDatabase cache = _redisConnectionManager.GetDatabase();
                                string redisKey = constructKeyName(dbName, $"EquipmentPagination_SyncExecuted_{equipmentId}");
                                
                                bool lockAcquired = await cache.StringSetAsync(
                                    redisKey,
                                    DateTime.UtcNow.Ticks.ToString(),
                                    TimeSpan.FromSeconds(2),
                                    When.NotExists
                                );
                                
                                if (lockAcquired)
                                {
                                    shouldExecuteSync = true;
                                }
                            }
                            
                            // STEP 1: Insert Changelog (ALWAYS)
                            await equipmentDBActionsServices.InsertEquipmentPaginationChangelog(equipmentId, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            
                            // STEP 2: Sync Execution (FIRST update only)
                            if (shouldExecuteSync)
                            {
                                try
                                {
                                    await equipmentDBActionsServices.ProcessEquipmentPaginationChangelogs(connectionStringId, dbName);
                                }
                                catch (Exception ex)
                                {
                                    // Console.WriteLine($"Sync pagination update failed for equipment {equipmentId}: {ex.Message}");
                                }
                            }
                            
                            // STEP 3: Schedule Hangfire Backup Job
                            await EnsureEquipmentPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                case nameof(EquipmentDetail):
                case nameof(EquipmentModel):
                case nameof(EquipmentOwnStatusList):
                case nameof(EquipmentType):
                case nameof(EquipmentFabricate):
                case nameof(Customer):
                case nameof(CustomerPriority):
                case nameof(CustomerEquipment):
                case nameof(EquipmentCategory):
                case nameof(Building):
                case nameof(OfferEquipment):
                case nameof(User):
                case nameof(SmsSentTrack):
                case nameof(MailSentHistory):
                case nameof(EquipmentRefrigerantDetail):
                case nameof(EquipmentArea):
                    {
                        int record = GetIntPropertyValue(obj, "Id");
                        if (record != 0)
                        {
                            // New self-rescheduling approach: Insert changelog and schedule processor
                            await equipmentDBActionsServices.InsertEquipmentPaginationChangelog(record, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            await EnsureEquipmentPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private async Task DoProductPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            ProductDBActionsServices productDBActionsServices = new ProductDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(Product):
                    {
                        int productId = GetIntPropertyValue(obj, nameof(Product.Id));
                        if (productId != 0)
                        {
                            // HYBRID APPROACH: "Sync Now + Async Backup"
                            bool shouldExecuteSync = false;
                            
                            var httpContext = _httpContextAccessor?.HttpContext;
                            if (httpContext != null)
                            {
                                string executionKey = constructKeyName(dbName, $"ProductPagination_SyncExecuted_{productId}");
                                
                                if (!httpContext.Items.ContainsKey(executionKey))
                                {
                                    shouldExecuteSync = true;
                                    httpContext.Items[executionKey] = true;
                                }
                            }
                            else
                            {
                                IDatabase cache = _redisConnectionManager.GetDatabase();
                                string redisKey = constructKeyName(dbName, $"ProductPagination_SyncExecuted_{productId}");
                                
                                bool lockAcquired = await cache.StringSetAsync(
                                    redisKey,
                                    DateTime.UtcNow.Ticks.ToString(),
                                    TimeSpan.FromSeconds(2),
                                    When.NotExists
                                );
                                
                                if (lockAcquired)
                                {
                                    shouldExecuteSync = true;
                                }
                            }
                            
                            // STEP 1: Insert Changelog (ALWAYS)
                            await productDBActionsServices.InsertProductPaginationChangelog(productId, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            
                            // STEP 2: Sync Execution (FIRST update only)
                            if (shouldExecuteSync)
                            {
                                try
                                {
                                    await productDBActionsServices.ProcessProductPaginationChangelogs(connectionStringId, dbName);
                                }
                                catch (Exception ex)
                                {
                                    // Console.WriteLine($"Sync pagination update failed for product {productId}: {ex.Message}");
                                }
                            }
                            
                            // STEP 3: Schedule Hangfire Backup Job
                            await EnsureProductPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                case nameof(ProductGroup):
                case nameof(ProductCategory):
                case nameof(ProductUnit):
                case nameof(ProductSupplier):
                case nameof(Customer):
                case nameof(SalesAccount):
                case nameof(CostAccount):
                case nameof(ProductFavorite):
                case nameof(UnitMatrix):
                    {
                        int record = GetIntPropertyValue(obj, "Id");
                        if (record != 0)
                        {
                            // New self-rescheduling approach: Insert changelog and schedule processor
                            await productDBActionsServices.InsertProductPaginationChangelog(record, typeof(T).Name, dbOperationType, connectionStringId, dbName);

                            // #27758: update product pagination view when a supplier is deleted
                            if (typeof(T).Name == nameof(ProductSupplier) && dbOperationType == DBOperationTypeEnum.DELETE)
                            {
                                int productId = GetIntPropertyValue(obj, "ProductId");
                                await productDBActionsServices.InsertProductPaginationChangelog(productId, nameof(Product), DBOperationTypeEnum.UPDATE, connectionStringId, dbName);
                            }

                            await EnsureProductPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private async Task DoCustomerPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            CustomerDBActionsServices customerDBActionsServices = new CustomerDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(Customer):
                    {
                        int customerId = GetIntPropertyValue(obj, nameof(Customer.Id));
                        if (customerId != 0)
                        {
                            // HYBRID APPROACH: "Sync Now + Async Backup"
                            // 1. First update: Execute sync immediately (fast user feedback)
                            // 2. All updates: Insert changelog + schedule Hangfire backup (catches all subsequent updates)
                            
                            bool shouldExecuteSync = false;
                            
                            // Check if this is the FIRST update in this request/context
                            var httpContext = _httpContextAccessor?.HttpContext;
                            if (httpContext != null)
                            {
                                // HTTP Request: Use HttpContext.Items for deduplication
                                string executionKey = constructKeyName(dbName, $"CustomerPagination_SyncExecuted_{customerId}");
                                
                                if (!httpContext.Items.ContainsKey(executionKey))
                                {
                                    // First update - execute sync
                                    shouldExecuteSync = true;
                                    httpContext.Items[executionKey] = true;
                                }
                            }
                            else
                            {
                                // Background Job: Use Redis for deduplication
                                IDatabase cache = _redisConnectionManager.GetDatabase();
                                string redisKey = constructKeyName(dbName, $"CustomerPagination_SyncExecuted_{customerId}");
                                
                                // Try to acquire lock with 2 second TTL
                                bool lockAcquired = await cache.StringSetAsync(
                                    redisKey,
                                    DateTime.UtcNow.Ticks.ToString(),
                                    TimeSpan.FromSeconds(2),
                                    When.NotExists
                                );
                                
                                if (lockAcquired)
                                {
                                    // First update - execute sync
                                    shouldExecuteSync = true;
                                }
                            }
                            
                            // STEP 1: Insert Changelog (ALWAYS - for ALL updates)
                            // This must happen FIRST so sync execution can process it
                            await customerDBActionsServices.InsertCustomerPaginationChangelog(customerId, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            
                            // STEP 2: Sync Execution (FIRST update only - immediate user feedback)
                            if (shouldExecuteSync)
                            {
                                try
                                {
                                    // Execute stored procedure synchronously - processes ALL pending changelogs including the one we just inserted
                                    // This gives immediate user feedback (200-500ms)
                                    await customerDBActionsServices.ProcessCustomerPaginationChangelogs(connectionStringId, dbName);
                                }
                                catch (Exception ex)
                                {
                                    // Log error but don't fail - Hangfire backup will handle it
                                    // TODO: Add proper logging
                                    // Console.WriteLine($"Sync pagination update failed for customer {customerId}: {ex.Message}");
                                }
                            }
                            
                            // STEP 3: Schedule Hangfire Backup Job (safety net)
                            // This catches any updates missed by sync execution (updates #2, #3, etc.)
                            // Runs after 2-second delay to batch multiple updates
                            await EnsureCustomerPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                case nameof(User):
                case nameof(CustomerPriority):
                case nameof(Appointment):
                case nameof(Note):
                case nameof(Invoice):
                case nameof(Booking):
                case nameof(CustomerBooking):
                case nameof(SmsSentTrack):
                case nameof(MailSentHistory):
                    {
                        int record = GetIntPropertyValue(obj, "Id");
                        if (record != 0)
                        {
                            // New self-rescheduling approach: Insert changelog and schedule processor
                            await customerDBActionsServices.InsertCustomerPaginationChangelog(record, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            await EnsureCustomerPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private async Task DoOrderPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            OrderDBActionsServices orderDBActionsServices = new OrderDBActionsServices(_configuration, _connectionStringProvider);

            int orderId = 0;
            switch (typeof(T).Name)
            {
                case nameof(DAL.Models.Order):
                    {
                        orderId = GetIntPropertyValue(obj, nameof(DAL.Models.Order.Id));
                    }
                    break;
                case nameof(Customer):
                case nameof(Contact):
                case nameof(User):
                case nameof(OrderType):
                case nameof(Department):
                case nameof(OrderStatusList):
                case nameof(CustomerAddress):
                case nameof(OrderStandard):
                case nameof(Project):
                case nameof(Equipment):
                case nameof(EquipmentFabricate):
                case nameof(EquipmentModel):
                case nameof(OrderEquipment):
                case nameof(CustomerBooking):
                case nameof(Booking):
                case nameof(OrderHistory):
                case nameof(SmsSentTrack):
                case nameof(MailSentHistory):
                case nameof(ToDo):
                case nameof(OrderOverview):
                case nameof(Building):
                case nameof(OrderBuilding):
                case nameof(TripletexSupplierInvoice):
                case nameof(SystemConfiguration):
                case nameof(OrderOverviewIntegrationReference):
                case nameof(DeliveryTerm):
                    {
                        int record = GetIntPropertyValue(obj, "Id");
                        if (record != 0)
                        {
                            if ((typeof(T).Name) == nameof(TripletexSupplierInvoice)) 
                            {
                                // To update the orderObj also
                                orderId = GetIntPropertyValue(obj, nameof(TripletexSupplierInvoice.OrderId));
                            }

                            // New self-rescheduling approach: Insert changelog and schedule processor
                            await orderDBActionsServices.InsertOrderPaginationChangelog(record, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            await EnsureOrderPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                default:
                    break;
            }


            if (orderId != 0)
            {
                // HYBRID APPROACH: "Sync Now + Async Backup"
                // 1. First update: Execute sync immediately (fast user feedback)
                // 2. All updates: Insert changelog + schedule Hangfire backup (catches all subsequent updates)

                bool shouldExecuteSync = false;

                // Check if this is the FIRST update in this request/context
                var httpContext = _httpContextAccessor?.HttpContext;
                if (httpContext != null)
                {
                    // HTTP Request: Use HttpContext.Items for deduplication
                    string executionKey = constructKeyName(dbName, $"OrderPagination_SyncExecuted_{orderId}");

                    if (!httpContext.Items.ContainsKey(executionKey))
                    {
                        // First update - execute sync
                        shouldExecuteSync = true;
                        httpContext.Items[executionKey] = true;
                    }
                }
                else
                {
                    // Background Job: Use Redis for deduplication
                    IDatabase cache = _redisConnectionManager.GetDatabase();
                    string redisKey = constructKeyName(dbName, $"OrderPagination_SyncExecuted_{orderId}");

                    // Try to acquire lock with 2 second TTL
                    bool lockAcquired = await cache.StringSetAsync(
                        redisKey,
                        DateTime.UtcNow.Ticks.ToString(),
                        TimeSpan.FromSeconds(2),
                        When.NotExists
                    );

                    if (lockAcquired)
                    {
                        // First update - execute sync
                        shouldExecuteSync = true;
                    }
                }

                // STEP 1: Insert Changelog (ALWAYS - for ALL updates)
                // This must happen FIRST so sync execution can process it
                await orderDBActionsServices.InsertOrderPaginationChangelog(orderId, typeof(T).Name, dbOperationType, connectionStringId, dbName);

                // STEP 2: Sync Execution (FIRST update only - immediate user feedback)
                if (shouldExecuteSync)
                {
                    try
                    {
                        // Execute stored procedure synchronously - processes ALL pending changelogs including the one we just inserted
                        // This gives immediate user feedback (200-500ms)
                        await orderDBActionsServices.ProcessOrderPaginationChangelogs(connectionStringId, dbName);
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't fail - Hangfire backup will handle it
                        // TODO: Add proper logging
                        // Console.WriteLine($"Sync pagination update failed for order {orderId}: {ex.Message}");
                    }
                }

                // STEP 3: Schedule Hangfire Backup Job (safety net)
                // This catches any updates missed by sync execution (updates #2, #3, etc.)
                // Runs after 2-second delay to batch multiple updates
                await EnsureOrderPaginationProcessorScheduled(dbName, connectionStringId);
            }
        }

        /// <summary>
        /// Ensures a background processor is scheduled for OrderPagination changelog processing.
        /// Uses Redis lock to ensure only ONE job is scheduled per tenant at a time.
        /// Self-rescheduling pattern: job chains to next job if more work exists.
        /// </summary>
        public async Task EnsureOrderPaginationProcessorScheduled(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = $"OrderPagination_Processing";
            processingKey = constructKeyName(dbName, processingKey);
            
            // Try to acquire lock (atomic operation - only ONE caller succeeds)
            bool lockAcquired = await cache.StringSetAsync(
                processingKey, 
                "1", 
                TimeSpan.FromSeconds(12), // 2s delay + 10s processing buffer
                When.NotExists
            );
            
            if (!lockAcquired)
            {
                // Job already scheduled/running for this tenant
                return;
            }
            
            // We acquired the lock - enqueue ONE job to the dedicated "pagination" queue
            var client = new BackgroundJobClient();
            client.Create(() => ProcessOrderPaginationChangelogsOnce(dbName, connectionStringId), new EnqueuedState("pagination"));
        }

        /// <summary>
        /// Processes all pending OrderPagination changelogs for a tenant.
        /// Waits 2 seconds to allow batching, then processes all unprocessed changelogs.
        /// Self-reschedules if more changelogs arrive during processing.
        /// </summary>
        [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        public async Task ProcessOrderPaginationChangelogsOnce(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = constructKeyName(dbName, "OrderPagination_Processing");
            
            try
            {
                // Wait 2 seconds to allow more changelogs to accumulate for better batching
                await Task.Delay(2000);
                
                var services = new OrderDBActionsServices(_configuration, _connectionStringProvider);
                await services.ProcessOrderPaginationChangelogs(connectionStringId, dbName);
            }
            finally
            {
                // Always delete lock, even on error
                await cache.KeyDeleteAsync(processingKey);
                
                // Check if more work arrived while processing or during the grace period
                var services = new OrderDBActionsServices(_configuration, _connectionStringProvider);
                long remaining = await services.GetPendingChangeLogCount(connectionStringId, dbName);
                
                if (remaining > 0)
                {
                    await services.ProcessOrderPaginationChangelogs(connectionStringId, dbName);

                    // More work exists - schedule another job (lock is already deleted, so this will succeed)
                    await EnsureOrderPaginationProcessorScheduled(dbName, connectionStringId);
                }
            }
        }

        /// <summary>
        /// Ensures a background processor is scheduled for CustomerPagination changelog processing.
        /// Uses Redis lock to ensure only ONE job is scheduled per tenant at a time.
        /// Self-rescheduling pattern: job chains to next job if more work exists.
        /// </summary>
        public async Task EnsureCustomerPaginationProcessorScheduled(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = $"CustomerPagination_Processing";
            processingKey = constructKeyName(dbName, processingKey);
            
            // Try to acquire lock (atomic operation - only ONE caller succeeds)
            bool lockAcquired = await cache.StringSetAsync(
                processingKey, 
                "1", 
                TimeSpan.FromSeconds(12), // 2s delay + 10s processing buffer
                When.NotExists
            );
            
            if (!lockAcquired)
            {
                // Job already scheduled/running for this tenant
                return;
            }
            
            // We acquired the lock - enqueue ONE job to the dedicated "pagination" queue
            var client = new BackgroundJobClient();
            client.Create(() => ProcessCustomerPaginationChangelogsOnce(dbName, connectionStringId), new EnqueuedState("pagination"));
        }

        /// <summary>
        /// Processes all pending CustomerPagination changelogs for a tenant.
        /// Waits 2 seconds to allow batching, then processes all unprocessed changelogs.
        /// Self-reschedules if more changelogs arrive during processing.
        /// </summary>
        [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        public async Task ProcessCustomerPaginationChangelogsOnce(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = constructKeyName(dbName, "CustomerPagination_Processing");
            
            try
            {
                // Wait 2 seconds to allow more changelogs to accumulate for better batching
                await Task.Delay(2000);
                
                var services = new CustomerDBActionsServices(_configuration, _connectionStringProvider);
                await services.ProcessCustomerPaginationChangelogs(connectionStringId, dbName);
            }
            finally
            {
                // Always delete lock, even on error
                await cache.KeyDeleteAsync(processingKey);

                // Check if more work arrived while processing or during the grace period
                var services = new CustomerDBActionsServices(_configuration, _connectionStringProvider);
                long remaining = await services.GetPendingChangeLogCount(connectionStringId, dbName);
                
                if (remaining > 0)
                {
                    // More work exists - schedule another job (lock is already deleted, so this will succeed)
                    await EnsureCustomerPaginationProcessorScheduled(dbName, connectionStringId);
                }
            }
        }

        private async Task DoWrepOrderTotalsUpdate<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            if (dbOperationType == DBOperationTypeEnum.INSERT || dbOperationType == DBOperationTypeEnum.UPDATE)
            {
                IOrderDBActionsServices orderDBActionsServices = new OrderDBActionsServices(_configuration, _connectionStringProvider);
                var typeName = typeof(T).Name;
                if (typeName == nameof(DAL.Models.Order) || typeName == nameof(DAL.Models.OrderOverview))
                {
                    int orderId = 0;
                    if (typeName == nameof(DAL.Models.Order))
                    {
                    orderId = GetIntPropertyValue(obj, nameof(DAL.Models.Order.Id));
                    }
                    else if (typeName == nameof(DAL.Models.OrderOverview))
                    {
                    orderId = GetIntPropertyValue(obj, nameof(DAL.Models.OrderOverview.Order_Id));
                    }

                    if (orderId != 0)
                    {
                        IDatabase cache = _redisConnectionManager.GetDatabase();
                        string keyName = $"DoWrepOrderTotalsUpdate_{orderId}";
                        keyName = constructKeyName(dbName, keyName);
                        var keyExists = await cache.KeyExistsAsync(keyName);
                        if (!keyExists)
                        {
                            new Hangfire.BackgroundJobClient().Create(
                                Hangfire.Common.Job.FromExpression(() => orderDBActionsServices.UpdateWRepOrderTotals(dbName, connectionStringId, orderId)),
                                new Hangfire.States.EnqueuedState("critical")
                            );
                            await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(12));
                        }
                    }
                }
            }
        }
        
        private int GetIntPropertyValue<T>(T obj, string propertyName)
        {
            var propertyInfo = typeof(T).GetProperty(propertyName);
            if (propertyInfo != null)
            {
                var value = propertyInfo.GetValue(obj);
                if (value != null && value is int intValue)
                {
                    // Handle the int value
                    return intValue;
                }
            }
            return 0;
        }

        private string constructKeyName(string dbName, string keyName)
        {
            keyName = $"{getKeyPrefix(dbName)}:{keyName}";
            return keyName;
        }

        private string getKeyPrefix(string dbName)
        {
            // Use a unique key for each tenant to isolate data
            string envName = _configuration["Redis:EnvName"];
            if (string.IsNullOrEmpty(envName))
            {
                throw new Exception("Env name is empty for caching!");
            }
            return $"{envName}:{dbName}";
        }

        private DateTime GetDateTimePropertyValue<T>(T obj, string propertyName)
        {
            var propertyInfo = typeof(T).GetProperty(propertyName);
            if (propertyInfo != null)
            {
                var value = propertyInfo.GetValue(obj);

                if (value != null)
                {
                    if (value is DateTime dateTimeValue)
                    {
                        return dateTimeValue;
                    }
                }
            }

            return DateTime.MinValue;
        }

        private async Task DoTurnoverSummaryUpdate<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            // Handle Invoice and InvoiceItem changes to maintain InvoiceTurnoverSummary table
            switch (typeof(T).Name)
            {
                case nameof(Invoice):
                    {
                        int invoiceId = GetIntPropertyValue(obj, nameof(Invoice.Id));
                        if (invoiceId > 0)
                        {
                            // For direct Invoice changes (like status updates), always process immediately
                            // This ensures credit notes changing from draft->completed are captured
                            HandleInvoiceTurnoverSummary(dbName, connectionStringId, invoiceId, dbOperationType);
                        }
                    }
                    break;
                case nameof(InvoiceItem):
                    {
                        int invoiceId = GetIntPropertyValue(obj, nameof(InvoiceItem.Invoice_Id));
                        if (invoiceId > 0)
                        {
                            // For InvoiceItem changes, use caching to prevent redundant jobs
                            // Multiple items on same invoice within 3 seconds = only one update
                            await HandleInvoiceTurnoverSummaryWithCache(dbName, connectionStringId, invoiceId, DBOperationTypeEnum.UPDATE);
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void HandleInvoiceTurnoverSummary(string dbName, string connectionStringId, int invoiceId, char dbOperationType)
        {
            // Direct processing without caching - used for Invoice status changes
            ITurnoverSummaryDBActionsServices turnoverSummaryService = new TurnoverSummaryDBActionsServices(_connectionStringProvider);
            
            new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => turnoverSummaryService.CreateOrUpdateTurnoverSummary(dbName, connectionStringId, invoiceId)),
                new Hangfire.States.EnqueuedState("critical")
            );
        }

        private async Task HandleInvoiceTurnoverSummaryWithCache(string dbName, string connectionStringId, int invoiceId, char dbOperationType)
        {
            // Use Redis caching to prevent duplicate background jobs for InvoiceItem changes
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string keyName = $"HandleInvoiceTurnoverSummary_InvoiceItem_{invoiceId}";
            keyName = constructKeyName(dbName, keyName);
            var keyExists = await cache.KeyExistsAsync(keyName);
            
            if (!keyExists)
            {
                ITurnoverSummaryDBActionsServices turnoverSummaryService = new TurnoverSummaryDBActionsServices(_connectionStringProvider);
                
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => turnoverSummaryService.CreateOrUpdateTurnoverSummary(dbName, connectionStringId, invoiceId)),
                    new Hangfire.States.EnqueuedState("critical")
                );
                
                // Set cache key with 3 second expiration to prevent duplicate InvoiceItem jobs
                await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(3));
            }
        }

        private async Task DoOfferPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            OfferDBActionsServices offerDBActionsServices = new OfferDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(DAL.Models.Offer):
                    {
                        int offerId = GetIntPropertyValue(obj, nameof(DAL.Models.Offer.Id));
                        if (offerId != 0)
                        {
                            // HYBRID APPROACH: "Sync Now + Async Backup"
                            bool shouldExecuteSync = false;
                            
                            var httpContext = _httpContextAccessor?.HttpContext;
                            if (httpContext != null)
                            {
                                string executionKey = constructKeyName(dbName, $"OfferPagination_SyncExecuted_{offerId}");
                                
                                if (!httpContext.Items.ContainsKey(executionKey))
                                {
                                    shouldExecuteSync = true;
                                    httpContext.Items[executionKey] = true;
                                }
                            }
                            else
                            {
                                IDatabase cache = _redisConnectionManager.GetDatabase();
                                string redisKey = constructKeyName(dbName, $"OfferPagination_SyncExecuted_{offerId}");
                                
                                bool lockAcquired = await cache.StringSetAsync(
                                    redisKey,
                                    DateTime.UtcNow.Ticks.ToString(),
                                    TimeSpan.FromSeconds(2),
                                    When.NotExists
                                );
                                
                                if (lockAcquired)
                                {
                                    shouldExecuteSync = true;
                                }
                            }
                            
                            // STEP 1: Insert Changelog (ALWAYS)
                            await offerDBActionsServices.InsertOfferPaginationChangelog(offerId, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            
                            // STEP 2: Sync Execution (FIRST update only)
                            if (shouldExecuteSync)
                            {
                                try
                                {
                                    await offerDBActionsServices.ProcessOfferPaginationChangelogs(connectionStringId, dbName);
                                }
                                catch (Exception ex)
                                {
                                    // Console.WriteLine($"Sync pagination update failed for offer {offerId}: {ex.Message}");
                                }
                            }
                            
                            // STEP 3: Schedule Hangfire Backup Job
                            await EnsureOfferPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                case nameof(Customer):
                case nameof(User):
                case nameof(Lead):
                case nameof(OfferType):
                case nameof(OfferStatusList):
                case nameof(DAL.Models.Order):
                case nameof(Equipment):
                case nameof(EquipmentFabricate):
                case nameof(EquipmentModel):
                case nameof(OfferEquipment):
                case nameof(OfferOrderOverview):
                case nameof(Building):
                case nameof(OfferBuilding):
                case nameof(DeliveryTerm):
                    {
                        int record = GetIntPropertyValue(obj, "Id");
                        if (record != 0)
                        {
                            // New self-rescheduling approach: Insert changelog and schedule processor
                            await offerDBActionsServices.InsertOfferPaginationChangelog(record, typeof(T).Name, dbOperationType, connectionStringId, dbName);
                            await EnsureOfferPaginationProcessorScheduled(dbName, connectionStringId);
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Ensures a background processor is scheduled for OfferPagination changelog processing.
        /// Uses Redis lock to ensure only ONE job is scheduled per tenant at a time.
        /// Self-rescheduling pattern: job chains to next job if more work exists.
        /// </summary>
        public async Task EnsureOfferPaginationProcessorScheduled(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = $"OfferPagination_Processing";
            processingKey = constructKeyName(dbName, processingKey);
            
            // Try to acquire lock (atomic operation - only ONE caller succeeds)
            bool lockAcquired = await cache.StringSetAsync(
                processingKey, 
                "1", 
                TimeSpan.FromSeconds(12), // 2s delay + 10s processing buffer
                When.NotExists
            );
            
            if (!lockAcquired)
            {
                // Job already scheduled/running for this tenant
                return;
            }
            
            // We acquired the lock - enqueue ONE job to the dedicated "pagination" queue
            var client = new BackgroundJobClient();
            client.Create(() => ProcessOfferPaginationChangelogsOnce(dbName, connectionStringId), new EnqueuedState("pagination"));
        }

        /// <summary>
        /// Processes all pending OfferPagination changelogs for a tenant.
        /// Waits 2 seconds to allow batching, then processes all unprocessed changelogs.
        /// Self-reschedules if more changelogs arrive during processing.
        /// </summary>
        [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        public async Task ProcessOfferPaginationChangelogsOnce(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = constructKeyName(dbName, "OfferPagination_Processing");
            
            try
            {
                // Wait 2 seconds to allow more changelogs to accumulate for better batching
                await Task.Delay(2000);
                
                var services = new OfferDBActionsServices(_configuration, _connectionStringProvider);
                await services.ProcessOfferPaginationChangelogs(connectionStringId, dbName);
            }
            finally
            {
                // Always delete lock, even on error
                await cache.KeyDeleteAsync(processingKey);
                
                // Check if more work arrived while processing
                var services = new OfferDBActionsServices(_configuration, _connectionStringProvider);
                long remaining = await services.GetPendingChangeLogCount(connectionStringId, dbName);
                
                if (remaining > 0)
                {
                    // More work exists - schedule another job (lock is already deleted, so this will succeed)
                    await EnsureOfferPaginationProcessorScheduled(dbName, connectionStringId);
                }
            }
        }

        /// <summary>
        /// Ensures a background processor is scheduled for ProductPagination changelog processing.
        /// Uses Redis lock to ensure only ONE job is scheduled per tenant at a time.
        /// Self-rescheduling pattern: job chains to next job if more work exists.
        /// </summary>
        public async Task EnsureProductPaginationProcessorScheduled(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = $"ProductPagination_Processing";
            processingKey = constructKeyName(dbName, processingKey);
            
            // Try to acquire lock (atomic operation - only ONE caller succeeds)
            bool lockAcquired = await cache.StringSetAsync(
                processingKey, 
                "1", 
                TimeSpan.FromSeconds(12), // 2s delay + 10s processing buffer
                When.NotExists
            );
            
            if (!lockAcquired)
            {
                // Job already scheduled/running for this tenant
                return;
            }
            
            // We acquired the lock - enqueue ONE job to the dedicated "pagination" queue
            var client = new BackgroundJobClient();
            client.Create(() => ProcessProductPaginationChangelogsOnce(dbName, connectionStringId), new EnqueuedState("pagination"));
        }

        /// <summary>
        /// Processes all pending ProductPagination changelogs for a tenant.
        /// Waits 2 seconds to allow batching, then processes all unprocessed changelogs.
        /// Self-reschedules if more changelogs arrive during processing.
        /// </summary>
        [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        public async Task ProcessProductPaginationChangelogsOnce(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = constructKeyName(dbName, "ProductPagination_Processing");
            
            try
            {
                // Wait 2 seconds to allow more changelogs to accumulate for better batching
                await Task.Delay(2000);
                
                var services = new ProductDBActionsServices(_configuration, _connectionStringProvider);
                await services.ProcessProductPaginationChangelogs(connectionStringId, dbName);
            }
            finally
            {
                // Always delete lock, even on error
                await cache.KeyDeleteAsync(processingKey);
                
                // Check if more work arrived while processing
                var services = new ProductDBActionsServices(_configuration, _connectionStringProvider);
                long remaining = await services.GetPendingChangeLogCount(connectionStringId, dbName);
                
                if (remaining > 0)
                {
                    // More work exists - schedule another job (lock is already deleted, so this will succeed)
                    await EnsureProductPaginationProcessorScheduled(dbName, connectionStringId);
                }
            }
        }

        /// <summary>
        /// Ensures a background processor is scheduled for EquipmentPagination changelog processing.
        /// Uses Redis lock to ensure only ONE job is scheduled per tenant at a time.
        /// Self-rescheduling pattern: job chains to next job if more work exists.
        /// </summary>
        public async Task EnsureEquipmentPaginationProcessorScheduled(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = $"EquipmentPagination_Processing";
            processingKey = constructKeyName(dbName, processingKey);
            
            // Try to acquire lock (atomic operation - only ONE caller succeeds)
            bool lockAcquired = await cache.StringSetAsync(
                processingKey, 
                "1", 
                TimeSpan.FromSeconds(12), // 2s delay + 10s processing buffer
                When.NotExists
            );
            
            if (!lockAcquired)
            {
                // Job already scheduled/running for this tenant
                return;
            }
            
            // We acquired the lock - enqueue ONE job to the dedicated "pagination" queue
            var client = new BackgroundJobClient();
            client.Create(() => ProcessEquipmentPaginationChangelogsOnce(dbName, connectionStringId), new EnqueuedState("pagination"));
        }

        /// <summary>
        /// Processes all pending EquipmentPagination changelogs for a tenant.
        /// Waits 2 seconds to allow batching, then processes all unprocessed changelogs.
        /// Self-reschedules if more changelogs arrive during processing.
        /// </summary>
        [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        public async Task ProcessEquipmentPaginationChangelogsOnce(string dbName, string connectionStringId)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            string processingKey = constructKeyName(dbName, "EquipmentPagination_Processing");
            
            try
            {
                // Wait 2 seconds to allow more changelogs to accumulate for better batching
                await Task.Delay(2000);
                
                var services = new EquipmentDBActionsServices(_configuration, _connectionStringProvider);
                await services.ProcessEquipmentPaginationChangelogs(connectionStringId, dbName);
            }
            finally
            {
                // Always delete lock, even on error
                await cache.KeyDeleteAsync(processingKey);
                
                // Check if more work arrived while processing
                var services = new EquipmentDBActionsServices(_configuration, _connectionStringProvider);
                long remaining = await services.GetPendingChangeLogCount(connectionStringId, dbName);
                
                if (remaining > 0)
                {
                    // More work exists - schedule another job (lock is already deleted, so this will succeed)
                    await EnsureEquipmentPaginationProcessorScheduled(dbName, connectionStringId);
                }
            }
        }

        /// <summary>
        /// Triggers webhooks for supported modules when data changes occur.
        /// Uses Redis lock with delayed execution to prevent duplicate webhooks from rapid successive updates.
        /// </summary>
        private async Task DoWebhookTrigger<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            try
            {
                var typeName = typeof(T).Name;
                string moduleName = null;
                string eventType = null;
                int entityId = 0;

                // Map operation type to event name
                switch (dbOperationType)
                {
                    case DBOperationTypeEnum.INSERT:
                        eventType = "Create";
                        break;
                    case DBOperationTypeEnum.UPDATE:
                        eventType = "Update";
                        break;
                    case DBOperationTypeEnum.DELETE:
                        eventType = "Delete";
                        break;
                    default:
                        return; // Unknown operation type
                }

                // Map entity type to module name and extract entityId
                switch (typeName)
                {
                    case nameof(Customer):
                        moduleName = "Customer";
                        entityId = GetIntPropertyValue(obj, nameof(Customer.Id));
                        break;
                    
                    case nameof(Contact):
                        moduleName = "Contact";
                        entityId = GetIntPropertyValue(obj, nameof(Contact.Id));
                        break;
                    
                    case nameof(DAL.Models.Order):
                        moduleName = "Order";
                        entityId = GetIntPropertyValue(obj, nameof(DAL.Models.Order.Id));
                        break;
                    
                    case nameof(Offer):
                        moduleName = "Offer";
                        entityId = GetIntPropertyValue(obj, nameof(Offer.Id));
                        break;
                    
                    case nameof(Equipment):
                        moduleName = "Equipment";
                        entityId = GetIntPropertyValue(obj, nameof(Equipment.Id));
                        break;
                    
                    case nameof(ServiceContract):
                        moduleName = "ServiceContract";
                        entityId = GetIntPropertyValue(obj, nameof(ServiceContract.Id));
                        break;
                    
                    case nameof(ToDo):
                        moduleName = "Task";
                        entityId = GetIntPropertyValue(obj, nameof(ToDo.Id));
                        break;
                    
                    case nameof(Event):
                        moduleName = "Incident";
                        entityId = GetIntPropertyValue(obj, nameof(Event.Id));
                        break;
                    
                    case nameof(Product):
                        moduleName = "Product";
                        entityId = GetIntPropertyValue(obj, nameof(Product.Id));
                        break;
                    
                    case nameof(TripletexSupplierInvoice):
                        moduleName = "TripletexSupplierInvoice";
                        entityId = GetIntPropertyValue(obj, nameof(TripletexSupplierInvoice.Id));
                        break;
                    case nameof(User):
                        moduleName = "User";
                        entityId = GetIntPropertyValue(obj, nameof(User.Id));
                        break;

                    default:
                        return; // Not a supported module for webhooks
                }

                if (entityId > 0 && !string.IsNullOrEmpty(moduleName) && !string.IsNullOrEmpty(eventType))
                {
                    // Use Redis lock to prevent duplicate webhook triggers for rapid successive updates
                    // This ensures only ONE webhook is sent for multiple updates within the delay window
                    IDatabase cache = _redisConnectionManager.GetDatabase();
                    string keyName = $"WebhookTrigger_{moduleName}_{eventType}_{entityId}";
                    keyName = constructKeyName(dbName, keyName);
                    var keyExists = await cache.KeyExistsAsync(keyName);
                    
                    if (!keyExists)
                    {
                        // Schedule webhook trigger with 5-second delay to allow rapid updates to settle
                        // The webhook service will fetch fresh entity data when it executes
                        Hangfire.BackgroundJob.Schedule<IWebhookTriggerServices>(
                            x => x.TriggerWebhooksForEntity(dbName, connectionStringId, moduleName, eventType, entityId, typeName),
                            TimeSpan.FromSeconds(7));
                        
                        // Set Redis lock with same TTL as delay to prevent duplicate schedules
                        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't throw - webhooks should not break the main flow
                // The error will be logged by the webhook service itself
            }
        }
    }
}
