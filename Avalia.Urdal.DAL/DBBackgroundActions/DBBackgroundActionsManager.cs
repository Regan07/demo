using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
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
            DoProductPaginationView(dbName, connectionStringId, obj, dbOperationType);

            //equipment pagination handling
            DoEquipmentPaginationView(dbName, connectionStringId, obj, dbOperationType);
        }

        public void DoDBAuditLogs<T>(string dbName, string connectionStringId, int userId, T oldObject, T newObject)
        {
            if (oldObject != null && newObject != null)
            {
                int recordId = GetIntPropertyValue(oldObject, "Id");
                if (recordId > 0)
                {
                    IDBAuditLogServices dBAuditLogServices = new DBAuditLogServices(_configuration, _connectionStringProvider);
                    Hangfire.BackgroundJob.Enqueue(() => dBAuditLogServices.InsertDBAuditLogs<T>(dbName, connectionStringId, userId, recordId, oldObject, newObject));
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
                                Hangfire.BackgroundJob.Enqueue(() => stockDBActionsServices.AddStockTransaction(dbName, connectionStringId, productId, dateVal));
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
                            {
                                string keyName = $"UpdateEquipmentNextServiceDate_OnOrderUpdate_{orderId}";
                                keyName = constructKeyName(dbName, keyName);
                                var keyExists = await cache.KeyExistsAsync(keyName);
                                if (!keyExists)
                                {
                                    Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentNextServiceDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));//update next visit
                                    await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                }
                            }

                            {
                                string keyName = $"UpdateEquipmentLastVisitDate_OnOrderUpdate_{orderId}";
                                keyName = constructKeyName(dbName, keyName);
                                var keyExists = await cache.KeyExistsAsync(keyName);
                                if (!keyExists)
                                {
                                    Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentLastVisitDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));//update next visit
                                    await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                }
                            }

                            {
                                Hangfire.BackgroundJob.Enqueue(() => orderDBActionsServices.UpdateProjectStatusWhenOrderStatusIsUpdated(dbName, connectionStringId, orderId));//update project status!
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
                //case nameof(DAL.Models.OrderOverview)://Order table
                //    {
                //        // sync orderlines to visma lakks
                //        int orderId = GetIntPropertyValue(obj, nameof(DAL.Models.OrderOverview.Order_Id));
                //        IDatabase cache = _redisConnectionManager.GetDatabase();
                //        {
                //            string keyName = $"VismaLakks_Sync_OrderLines_{orderId}";
                //            keyName = constructKeyName(dbName, keyName);
                //            var keyExists = await cache.KeyExistsAsync(keyName);
                            
                //            if (keyExists)
                //            {
                //                // Get the existing job ID
                //                RedisValue existingJobIdValue = await cache.StringGetAsync(keyName);
                //                // Convert RedisValue to string
                //                string existingJobId = existingJobIdValue.ToString();
                //                // create new job
                //                Hangfire.BackgroundJob.Delete(existingJobId);
                //            }
                            
                //            var jobId = Hangfire.BackgroundJob.Schedule(() => vismaLakksSyncDBActionServices.SyncOrderLines(dbName, connectionStringId, orderId), TimeSpan.FromMinutes(2));//update next visit
                //            await cache.StringSetAsync(keyName, jobId, TimeSpan.FromMinutes(2));
                //        }
                //    }
                //    break;
                case nameof(OrderEquipment):
                    {
                        int equipmentId = GetIntPropertyValue(obj, nameof(DAL.Models.OrderEquipment.Equipment_Id));
                        if (equipmentId != 0)
                        {

                            int orderId = GetIntPropertyValue(obj, nameof(DAL.Models.OrderEquipment.Order_Id));
                            if (orderId > 0)
                            {
                                IDatabase cache = _redisConnectionManager.GetDatabase();
                                {
                                    string keyName = $"UpdateEquipmentNextServiceDate_OnOrderUpdate_{orderId}";
                                    keyName = constructKeyName(dbName, keyName);
                                    var keyExists = await cache.KeyExistsAsync(keyName);
                                    if (!keyExists)
                                    {
                                        Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentNextServiceDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));//update next visit
                                        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                    }
                                }

                                {
                                    string keyName = $"UpdateEquipmentLastVisitDate_OnOrderUpdate_{orderId}";
                                    keyName = constructKeyName(dbName, keyName);
                                    var keyExists = await cache.KeyExistsAsync(keyName);
                                    if (!keyExists)
                                    {
                                        Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentLastVisitDate_OnOrderUpdate(dbName, connectionStringId, orderId), TimeSpan.FromSeconds(7));//update next visit
                                        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                    }
                                }
                            }
                            //IDatabase cache = _redisConnectionManager.GetDatabase();
                            //{
                            //    string keyName = $"UpdateEquipmentNextServiceDate_OnOrderEquipmentUpdate_{equipmentId}";
                            //    keyName = constructKeyName(dbName, keyName);
                            //    var keyExists = await cache.KeyExistsAsync(keyName);
                            //    if (!keyExists)
                            //    {
                            //        Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentNextServiceDate_OnOrderEquipmentUpdate(dbName, connectionStringId, equipmentId), TimeSpan.FromSeconds(7));//update next visit
                            //        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                            //    }
                            //}

                            //{
                            //    string keyName = $"UpdateEquipmentLastServiceDate_OnOrderEquipmentUpdate_{equipmentId}";
                            //    keyName = constructKeyName(dbName, keyName);
                            //    var keyExists = await cache.KeyExistsAsync(keyName);
                            //    if (!keyExists)
                            //    {
                            //        Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentLastServiceDate_OnOrderEquipmentUpdate(dbName, connectionStringId, equipmentId), TimeSpan.FromSeconds(7));//update next visit
                            //        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                            //    }
                            //}
                        }

                    }
                    break;
                case nameof(DAL.Models.Inspection)://Inspection table
                    {
                        int equipmentId = GetIntPropertyValue(obj, nameof(DAL.Models.Inspection.EquipmentId));
                        if (equipmentId != 0)
                        {

                            IDatabase cache = _redisConnectionManager.GetDatabase();
                            //{
                            //    string keyName = $"UpdateEquipmentNextServiceDate_OnOrderUpdate_{equipmentId}";
                            //    keyName = constructKeyName(dbName, keyName);
                            //    var keyExists = await cache.KeyExistsAsync(keyName);
                            //    if (!keyExists)
                            //    {
                            //        Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentNextServiceDate_OnOrderUpdate(dbName, equipmentId), TimeSpan.FromSeconds(7));//update next visit
                            //        await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                            //    }
                            //}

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

        private void DoProductPaginationView<T>(string dbName, string connectionStringId, T obj, char dbOperationType)
        {
            ProductDBActionsServices productDBActionsServices = new ProductDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(Product):
                case nameof(ProductSupplier):
                case nameof(Customer):
                case nameof(SalesAccount):
                case nameof(CostAccount):
                case nameof(ProductGroup):
                    {
                        int record = GetIntPropertyValue(obj, nameof(DAL.Models.Product.Id));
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
                            Hangfire.BackgroundJob.Enqueue(() => equipmentDBActionsServices.EquipmentPaginate_InsertChangeLogAndTriggerUpdateProcedure(record, typeof(T).Name, dbOperationType, connectionStringId, dbName));
                        }
                    }
                    break;
                default:
                    break;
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
    }
}
