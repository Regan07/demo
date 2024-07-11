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
            IEquipmentDBActionsServices equipmentDBActionsServices = new EquipmentDBActionsServices(_configuration, _connectionStringProvider);
            switch (typeof(T).Name)
            {
                case nameof(DAL.Models.Order)://Order table
                    {
                        int orderId = GetIntPropertyValue(obj, nameof(DAL.Models.Order.Id));
                        if(orderId != 0)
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
                    }
                    break;
                case nameof(OrderEquipment):
                    {
                        int equipmentId = GetIntPropertyValue(obj, nameof(DAL.Models.OrderEquipment.Equipment_Id));
                        if (equipmentId != 0)
                        {

                            IDatabase cache = _redisConnectionManager.GetDatabase();
                            {
                                string keyName = $"UpdateEquipmentNextServiceDate_OnOrderEquipmentUpdate_{equipmentId}";
                                keyName = constructKeyName(dbName, keyName);
                                var keyExists = await cache.KeyExistsAsync(keyName);
                                if (!keyExists)
                                {
                                    Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentNextServiceDate_OnOrderEquipmentUpdate(dbName, connectionStringId, equipmentId), TimeSpan.FromSeconds(7));//update next visit
                                    await cache.StringSetAsync(keyName, true, TimeSpan.FromSeconds(7));
                                }
                            }

                            {
                                string keyName = $"UpdateEquipmentLastServiceDate_OnOrderEquipmentUpdate_{equipmentId}";
                                keyName = constructKeyName(dbName, keyName);
                                var keyExists = await cache.KeyExistsAsync(keyName);
                                if (!keyExists)
                                {
                                    Hangfire.BackgroundJob.Schedule(() => equipmentDBActionsServices.UpdateEquipmentLastServiceDate_OnOrderEquipmentUpdate(dbName, connectionStringId, equipmentId), TimeSpan.FromSeconds(7));//update next visit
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
                case nameof(Product):
                    {
                        int productId = GetIntPropertyValue(obj, nameof(DAL.Models.Product.Id));
                        if(productId != 0)
                        {
                            await InsertChangeLog<T>(productId, dbOperationType, connectionStringId, dbName);
                        }
                    }
                    break;
                case nameof(Customer):
                    {
                        int productId = GetIntPropertyValue(obj, nameof(DAL.Models.Customer.Id));
                        if (productId != 0)
                        {
                            await InsertChangeLog<T>(productId, dbOperationType, connectionStringId, dbName);
                        }
                    }
                    break;
                case nameof(ProductSupplier):
                    {
                        int productId = GetIntPropertyValue(obj, nameof(DAL.Models.ProductSupplier.Id));
                        if (productId != 0)
                        {
                            await InsertChangeLog<T>(productId, dbOperationType, connectionStringId, dbName);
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

        private async Task InsertChangeLog<T>(int recordId, char dbOperationType, string connectionStringId, string dbName)
        {
            ChangeLog changeLog = new ChangeLog();
            changeLog.PrimaryKeyValue = recordId;
            changeLog.TableName = typeof(T).Name;
            changeLog.OperationType = dbOperationType;
            changeLog.ChangeTimestamp = DateTime.Now;
            changeLog.Processed = false;
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                string insertQuery = @"
                INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed)
                VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed);";

                await _con.ExecuteAsync(insertQuery, changeLog);
            }
        }

    }
}
