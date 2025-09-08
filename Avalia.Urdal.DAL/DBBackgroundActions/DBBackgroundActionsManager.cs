using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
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
            DoProductStockHistoryHandling(dbName, connectionStringId, obj, dbOperationType);

            //equipment pagination handling
            DoEquipmentPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //equipment pagination handling
            DoProductPaginationView(dbName, connectionStringId, obj, dbOperationType);
            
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
            if (oldObject != null && newObject != null)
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
                            new Hangfire.BackgroundJobClient().Create(
                                Hangfire.Common.Job.FromExpression(() => orderDBActionsServices.OrderPaginate_InsertChangeLogAndTriggerUpdateProcedure(record, typeof(T).Name, dbOperationType, connectionStringId, dbName)),
                                new Hangfire.States.EnqueuedState("critical")
                            );
                        }
                    }
                    break;
                default:
                    break;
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
