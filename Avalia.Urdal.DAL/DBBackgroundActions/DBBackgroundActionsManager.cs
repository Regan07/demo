using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class DBBackgroundActionsManager : IDBBackgroundActionsManager
    {
        private readonly IRedisConnectionManager _redisConnectionManager;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;

        public DBBackgroundActionsManager(
            IRedisConnectionManager redisConnectionManager,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider) 
        {
            _redisConnectionManager = redisConnectionManager;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        public async Task ProcessAction<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            //equipment dates update
            await DoEquipmentDatesUpdate(dbName, connectionStringId, obj);

            //product pagination handling
            DoProductPaginationView(dbName, connectionStringId, obj, dbOperationType);

            DoProductStockHistoryHandling(dbName, connectionStringId, obj, dbOperationType);

            //equipment pagination handling
            DoEquipmentPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //customer pagination handling
            DoCustomerPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //order pagination handling
            DoOrderPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //offer pagination handling
            DoOfferPaginationView(dbName, connectionStringId, obj, dbOperationType);

            // report table update
            await DoWrepOrderTotalsUpdate(dbName, connectionStringId, obj, dbOperationType);

            // turnover summary handling
            await DoTurnoverSummaryUpdate(dbName, connectionStringId, obj, dbOperationType);
        }

        public void DoDBAuditLogs<T>(string dbName, string connectionStringId, int userId, T oldObject, T newObject)
        {
            if(oldObject != null && newObject != null)
            {
                int recordId = GetIntPropertyValue(oldObject, "Id");
                if (recordId > 0)
                {
                    IDBAuditLogServices dBAuditLogServices = new DBAuditLogServices(_configuration, _connectionStringProvider);
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => dBAuditLogServices.InsertDBAuditLogs<T>(dbName, connectionStringId, userId, recordId, oldObject, newObject)),
                        new Hangfire.States.EnqueuedState("critical")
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
                            DateTime dateVal = GetDateTimePropertyValue(obj, nameof(ProductStockHistory.ReceivedDate));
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


        private void DoEquipmentPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            EquipmentDBActionsServices equipmentDBActionsServices = new EquipmentDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(Equipment):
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
                        int record = GetIntPropertyValue(obj, nameof(DAL.Models.Equipment.Id));
                        if (record != 0)
                        {
                            new Hangfire.BackgroundJobClient().Create(
                                Hangfire.Common.Job.FromExpression(() => equipmentDBActionsServices.EquipmentPaginate_InsertChangeLogAndTriggerUpdateProcedure(record, typeof(T).Name, dbOperationType, connectionStringId, dbName)),
                                new Hangfire.States.EnqueuedState("critical")
                            );
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void DoProductPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            ProductDBActionsServices productDBActionsServices = new ProductDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(Product):
                case nameof(ProductGroup):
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
                            Hangfire.BackgroundJob.Enqueue(() => productDBActionsServices.ProductPaginate_InsertChangeLogAndTriggerUpdateProcedure(record, typeof(T).Name, dbOperationType, connectionStringId, dbName));
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void DoCustomerPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            CustomerDBActionsServices customerDBActionsServices = new CustomerDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(Customer):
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
                            new Hangfire.BackgroundJobClient().Create(
                                Hangfire.Common.Job.FromExpression(() => customerDBActionsServices.CustomerPaginate_InsertChangeLogAndTriggerUpdateProcedure(record, typeof(T).Name, dbOperationType, connectionStringId, dbName)),
                                new Hangfire.States.EnqueuedState("critical")
                            );
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void DoOrderPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            OrderDBActionsServices orderDBActionsServices = new OrderDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(DAL.Models.Order):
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
                    {
                        int record = GetIntPropertyValue(obj, "Id");
                        if (record != 0)
                        {
                            QueueOrderPaginationUpdateSafe(dbName, connectionStringId, record, typeof(T).Name, dbOperationType, orderDBActionsServices).Wait();
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private async Task QueueOrderPaginationUpdateSafe(
            string dbName,
            string connectionStringId,
            int recordId,
            string tableName,
            char dbOperationType,
            OrderDBActionsServices orderDBActionsServices)
        {
            bool useBatching = true; // Feature flag - can be toggled if issues arise
            
            try
            {
                IDatabase cache = _redisConnectionManager.GetDatabase();
                
                if (useBatching)
                {
                    // Try batch processing first
                    await TryQueueOrderPaginationBatch(cache, dbName, connectionStringId, recordId, tableName, dbOperationType);
                }
                else
                {
                    // Fallback to immediate processing if batching is disabled
                    throw new Exception("Batching disabled, use fallback");
                }
            }
            catch (Exception ex)
            {
                // CRITICAL: If batching fails for ANY reason (Redis down, timeout, etc.),
                // fall back to immediate processing to ensure data consistency
                
                // Log the error but don't let it stop processing
                Console.WriteLine($"Batching failed for OrderPagination (RecordId: {recordId}, Table: {tableName}): {ex.Message}. Falling back to immediate processing.");
                
                // Execute immediately as fallback - GUARANTEED to work
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => orderDBActionsServices.OrderPaginate_InsertChangeLogAndTriggerUpdateProcedure(recordId, tableName, dbOperationType, connectionStringId, dbName)),
                    new Hangfire.States.EnqueuedState("critical")
                );
            }
        }

        private async Task TryQueueOrderPaginationBatch(
            IDatabase cache,
            string dbName,
            string connectionStringId,
            int recordId,
            string tableName,
            char dbOperationType)
        {
            // Create unique key for this specific change
            string changeKey = $"OrderPaginate_Change_{recordId}_{tableName}_{dbOperationType}";
            changeKey = constructKeyName(dbName, changeKey);
            
            // Check if this exact change was already queued recently
            var alreadyQueued = await cache.KeyExistsAsync(changeKey);
            if (alreadyQueued)
            {
                return; // Skip duplicate - already in batch
            }
            
            // Mark this change as queued (short expiration allows retry if batch fails)
            await cache.StringSetAsync(changeKey, "queued", TimeSpan.FromSeconds(3));
            
            // Add to batch list
            string batchListKey = "OrderPaginate_PendingChanges";
            batchListKey = constructKeyName(dbName, batchListKey);
            
            string changeEntry = $"{recordId}|{tableName}|{dbOperationType}";
            await cache.ListRightPushAsync(batchListKey, changeEntry);
            
            // Keep the batch list alive for 60 seconds (ensures data won't be lost even if job is delayed)
            await cache.KeyExpireAsync(batchListKey, TimeSpan.FromSeconds(60));
            
            // Check if batch job is scheduled
            string batchLockKey = "OrderPaginate_BatchLock";
            batchLockKey = constructKeyName(dbName, batchLockKey);
            
            // Use Redis transaction to atomically check and set lock (prevents race conditions)
            var transaction = cache.CreateTransaction();
            transaction.AddCondition(Condition.KeyNotExists(batchLockKey));
            var lockSetTask = transaction.StringSetAsync(batchLockKey, "scheduled", TimeSpan.FromSeconds(5));
            
            bool lockAcquired = await transaction.ExecuteAsync();
            
            if (lockAcquired)
            {
                // We successfully acquired the lock - schedule the batch job
                var jobId = Hangfire.BackgroundJob.Schedule(
                    () => ProcessOrderPaginationBatchSafe(dbName, connectionStringId, batchListKey, batchLockKey),
                    TimeSpan.FromSeconds(1.5)
                );
                
                // Store job ID with metadata for tracking
                string jobIdKey = "OrderPaginate_CurrentJobId";
                jobIdKey = constructKeyName(dbName, jobIdKey);
                string jobMetadata = $"{jobId}|{DateTime.UtcNow.Ticks}";
                await cache.StringSetAsync(jobIdKey, jobMetadata, TimeSpan.FromSeconds(10));
                
                // Schedule a "watchdog" job to verify execution
                Hangfire.BackgroundJob.Schedule(
                    () => VerifyOrderPaginationBatchCompleted(dbName, connectionStringId, batchListKey, batchLockKey, jobId),
                    TimeSpan.FromSeconds(10) // Check 10 seconds later
                );
            }
            // If lock was NOT acquired, our change is already in the list and will be processed
        }

        public async Task ProcessOrderPaginationBatchSafe(string dbName, string connectionStringId, string batchListKey, string batchLockKey)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            
            List<(int recordId, string tableName, char operationType)> changesList = new List<(int, string, char)>();
            
            try
            {
                // Get all pending changes
                var changes = await cache.ListRangeAsync(batchListKey);
                
                if (changes.Length == 0)
                {
                    // Clean up and exit if no changes
                    await cache.KeyDeleteAsync(batchLockKey);
                    return;
                }
                
                // Parse changes with deduplication
                var processedChanges = new HashSet<string>();
                
                foreach (var change in changes)
                {
                    var parts = change.ToString().Split('|');
                    if (parts.Length == 3)
                    {
                        string changeSignature = $"{parts[0]}_{parts[1]}_{parts[2]}";
                        if (!processedChanges.Contains(changeSignature))
                        {
                            changesList.Add((
                                int.Parse(parts[0]),
                                parts[1],
                                parts[2][0]
                            ));
                            processedChanges.Add(changeSignature);
                        }
                    }
                }
                
                if (changesList.Any())
                {
                    // CRITICAL: Process the batch
                    OrderDBActionsServices orderDBActionsServices = new OrderDBActionsServices(_configuration, _connectionStringProvider);
                    await orderDBActionsServices.OrderPaginate_BatchInsertAndUpdate(changesList, connectionStringId, dbName);
                    
                    // SUCCESS: Clean up
                    await cache.KeyDeleteAsync(batchListKey);
                    await cache.KeyDeleteAsync(batchLockKey);
                    
                    string jobIdKey = "OrderPaginate_CurrentJobId";
                    jobIdKey = constructKeyName(dbName, jobIdKey);
                    await cache.KeyDeleteAsync(jobIdKey);
                }
            }
            catch (Exception ex)
            {
                // CRITICAL: If processing fails, DON'T delete the list
                // Just delete the lock so another batch can be scheduled
                await cache.KeyDeleteAsync(batchLockKey);
                
                // Log the error
                Console.WriteLine($"CRITICAL: Batch processing failed: {ex.Message}. List preserved for retry.");
                
                // Re-throw to ensure Hangfire marks job as failed and can retry
                throw;
            }
        }

        public async Task VerifyOrderPaginationBatchCompleted(string dbName, string connectionStringId, string batchListKey, string batchLockKey, string originalJobId)
        {
            try
            {
                IDatabase cache = _redisConnectionManager.GetDatabase();
                
                // Check if there are still pending changes
                var listExists = await cache.KeyExistsAsync(batchListKey);
                
                if (listExists)
                {
                    // List still exists - batch job may have failed!
                    var listLength = await cache.ListLengthAsync(batchListKey);

                    if (listLength > 0)
                    {
                        Console.WriteLine($"WARNING: Batch list still has {listLength} items after job {originalJobId} should have completed. Triggering emergency processing.");

                        // Emergency: Process immediately
                        var changes = await cache.ListRangeAsync(batchListKey);
                        var changesList = new List<(int recordId, string tableName, char operationType)>();

                        foreach (var change in changes)
                        {
                            var parts = change.ToString().Split('|');
                            if (parts.Length == 3)
                            {
                                changesList.Add((
                                    int.Parse(parts[0]),
                                    parts[1],
                                    parts[2][0]
                                ));
                            }
                        }

                        if (changesList.Any())
                        {
                            OrderDBActionsServices orderDBActionsServices = new OrderDBActionsServices(_configuration, _connectionStringProvider);
                            await orderDBActionsServices.OrderPaginate_BatchInsertAndUpdate(changesList, connectionStringId, dbName);

                            // Clean up
                            await cache.KeyDeleteAsync(batchListKey);
                            await cache.KeyDeleteAsync(batchLockKey);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"INFO: Batch list exists but is empty after job {originalJobId}.");Hangfire.Console.
                    }
                }
                // If list doesn't exist, everything was processed successfully
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: Watchdog verification failed: {ex.Message}");
                // Don't throw - watchdog is a safety net, not critical path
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

        private void DoOfferPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            OfferDBActionsServices offerDBActionsServices = new OfferDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(DAL.Models.Offer):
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
                    {
                        int record = GetIntPropertyValue(obj, "Id");
                        if (record != 0)
                        {
                            new Hangfire.BackgroundJobClient().Create(
                                Hangfire.Common.Job.FromExpression(() => offerDBActionsServices.OfferPaginate_InsertChangeLogAndTriggerUpdateProcedure(record, typeof(T).Name, dbOperationType, connectionStringId, dbName)),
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
}
