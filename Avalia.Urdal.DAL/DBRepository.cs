using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.Lib;
using Dapper.FastCrud;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Infrastructure;

namespace Avalia.Urdal.DAL
{
    public class DBRepository<T> : IDBRepository<T> where T : class
    {
        // Static cross-entity projection selector cache: prevents rebuilding identical expression trees and exploding EF query cache.
        private static class ProjectionSelectorCache
        {
            private static readonly ConcurrentDictionary<(Type Entity, Type Dto), LambdaExpression> _cache = new();

            public static Expression<Func<TEntity, TDest>> GetSelector<TEntity, TDest>()
            {
                var key = (typeof(TEntity), typeof(TDest));
                if (_cache.TryGetValue(key, out var existing))
                    return (Expression<Func<TEntity, TDest>>)existing;

                var param = Expression.Parameter(typeof(TEntity), "e");
                var bindings = TypeMetadataCache.GetProperties(typeof(TDest))
                    .Select(p => Expression.Bind(p, Expression.Property(param, p.Name)));
                var body = Expression.MemberInit(Expression.New(typeof(TDest)), bindings);
                var lambda = Expression.Lambda<Func<TEntity, TDest>>(body, param);
                _cache[key] = lambda;
                return lambda;
            }
        }
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly ITenantDbContextService _tenantDbContextService;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly string _connectionStringId;
        private readonly string _connString;
        private readonly string _dbName;
        private readonly int _userId = -1;

        private readonly List<string> _tablesToDoDBAuditLog = new List<string> { nameof(Order), nameof(Customer), nameof(Offer), nameof(ServiceContract) };

        public DBRepository(IConfiguration configuration,
            ITenantProvider tenantProvider,
            ITenantDbContextService tenantDbContextService,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;

            var connectionStringId = _tenantProvider.GetConnectionStringId();
            _connectionStringId = connectionStringId;

            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);

            string dbName = _tenantProvider.GetDBName();
            _dbName = dbName;

            _connString = string.Format(connString, dbName);
            _tenantDbContextService = tenantDbContextService;

            _userId = _tenantProvider.GetUserId();
        }

        public DBRepository(
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            Tenant tenant, int userId = -1)
        {
            _userId = userId; // try to pass user id here

            _configuration = configuration;
            string dbName = tenant.DBName;
            _dbName = dbName;

            string connectionStringId = tenant.ConnectionString;
            _connectionStringId = connectionStringId;
            string connString = connectionStringProvider.GetConnectionString(connectionStringId);

            _connString = string.Format(connString, dbName);
            _tenantDbContextService = new TenantDbContextService(configuration, connectionStringProvider, tenant);

            _backgroundActionsManager = backgroundActionsManager;
        }

        public async Task<T> Add(T obj, bool dontTriggerDBBackgroundAction = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                await _con.InsertAsync(obj);

                if (!dontTriggerDBBackgroundAction)
                {
                    //perform db background action
                    await _backgroundActionsManager.ProcessAction(_dbName, _connectionStringId, obj, DBOperationTypeEnum.INSERT);
                }

                return obj;
            }
        }

        public async Task<List<T>> AddMultiple(List<T> objs, bool dontTriggerDBBackgroundAction = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                List<T> result = new List<T>();
                foreach (var obj in objs)
                {
                    await _con.InsertAsync(obj);

                    if (!dontTriggerDBBackgroundAction)
                    {
                        //perform db background action
                        await _backgroundActionsManager.ProcessAction(_dbName, _connectionStringId, obj, DBOperationTypeEnum.INSERT);
                    }

                    result.Add(obj);
                }
                return result;
            }
        }

        public async Task<int> GetTotalCount()
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                return await _con.CountAsync<T>();
            }
        }

        public async Task<int> GetTotalCount(Expression<Func<T, bool>> condition)
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();
            return await dbContext.Set<T>().Where(condition).CountAsync();
        }

        public async Task AddToBin(SqlConnection _con, List<T> objs)
        {
            foreach (var obj in objs)
            {
                Bin bin = new Bin();
                bin.ModuleId = -1;
                bin.TableName = typeof(T).Name.ToLower();
                bin.Data = JsonConvert.SerializeObject(obj);
                bin.DeletedOn = System.DateTime.Now;
                bin.DeletedBy = _userId;

                await _con.InsertAsync(bin);
            }
        }

        public async Task<bool> Delete(T obj, bool dontTriggerDBBackgroundAction = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();

                // add to bin before delete
                await AddToBin(_con, new List<T>() { obj });

                await _con.DeleteAsync(obj);

                if (!dontTriggerDBBackgroundAction)
                {
                    //perform db background action
                    await _backgroundActionsManager.ProcessAction(_dbName, _connectionStringId, obj, DBOperationTypeEnum.DELETE);
                }

                return true;
            }
        }

        public async Task<bool> DeleteMultiple(Func<T, bool> condition, bool dontTriggerDBBackgroundAction = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                var records = await _con.FindAsync<T>();
                records = records.Where(condition);

                // add to bin before delete
                await AddToBin(_con, records.ToList());

                foreach (var item in records)
                {
                    await _con.DeleteAsync(item);

                    if (!dontTriggerDBBackgroundAction)
                    {
                        //perform db background action
                        await _backgroundActionsManager.ProcessAction(_dbName, _connectionStringId, item, DBOperationTypeEnum.DELETE);
                    }
                }
                return true;
            }
        }

        public async Task<T> GetById(int id)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                var results = await _con.FindAsync<T>(statement => statement.Where($"Id={id}"));
                return results.FirstOrDefault();
            }
        }

        public async Task<T> GetSingle(Expression<Func<T, bool>> condition)
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();
            return await dbContext.Set<T>().FirstOrDefaultAsync(condition);
        }

        // Retrieves multiple entities matching the condition with no tracking to reduce change-tracker memory.
        public async Task<IEnumerable<T>> GetMultiple(Expression<Func<T, bool>> condition)
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();
            return await dbContext.Set<T>()
                                   .AsNoTracking()
                                   .Where(condition)
                                   .ToListAsync();
        }

        // public async Task<IEnumerable<TResult>> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition)
        // {
        //     using var dbContext = _tenantDbContextService.GetTenantDbContext();

        //     var parameter = Expression.Parameter(typeof(T), "t");
        //     var properties = typeof(TResult).GetProperties();

        //     var propertyBindings = properties
        //         .Select(property => Expression.Bind(property, Expression.Property(parameter, property.Name)));

        //     var selector = Expression.Lambda<Func<T, TResult>>(
        //         Expression.MemberInit(Expression.New(typeof(TResult)), propertyBindings), parameter);
        //     return await dbContext.Set<T>().Where(condition).Select(selector).ToListAsync();
        // }

        public async Task<IEnumerable<T>> GetAll()
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                return await _con.FindAsync<T>();
            }
        }

        // public async Task<IEnumerable<TResult>> GetAllWithProjection<TResult>()
        // {
        //     using var dbContext = _tenantDbContextService.GetTenantDbContext();

        //     var parameter = Expression.Parameter(typeof(T), "t");
        //     var properties = typeof(TResult).GetProperties();

        //     var propertyBindings = properties
        //         .Select(property => Expression.Bind(property, Expression.Property(parameter, property.Name)));

        //     var selector = Expression.Lambda<Func<T, TResult>>(
        //         Expression.MemberInit(Expression.New(typeof(TResult)), propertyBindings), parameter);
        //     return await dbContext.Set<T>().AsNoTracking().Select(selector).ToListAsync();
        // }

        // Async materialized projection (backwards compatible with existing awaited calls)
        public async Task<IEnumerable<TResult>> GetAllWithProjection<TResult>()
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();
            var selector = ProjectionSelectorCache.GetSelector<T, TResult>();
            return await dbContext.Set<T>().AsNoTracking().Select(selector).ToListAsync();
        }

        public async Task<IEnumerable<TResult>> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition)
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();
            var selector = ProjectionSelectorCache.GetSelector<T, TResult>();
            return await dbContext.Set<T>().AsNoTracking().Where(condition).Select(selector).ToListAsync();
        }

        // NOTE: DbContext is materialized and disposed inside these methods to prevent leaks.
        // Callers receive a fully evaluated List — not a live IQueryable.
        public IQueryable<TResult> QueryAllWithProjection<TResult>()
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();
            var selector = ProjectionSelectorCache.GetSelector<T, TResult>();
            return dbContext.Set<T>().AsNoTracking().Select(selector).ToList().AsQueryable();
        }

        public IQueryable<TResult> QueryMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition)
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();
            var selector = ProjectionSelectorCache.GetSelector<T, TResult>();
            return dbContext.Set<T>().AsNoTracking().Where(condition).Select(selector).ToList().AsQueryable();
        }

        // New: Streaming async enumeration for projection results
        // public IAsyncEnumerable<TResult> StreamAllWithProjection<TResult>()
        // {
        //     return QueryAllWithProjection<TResult>().AsAsyncEnumerable();
        // }

        // public IAsyncEnumerable<TResult> StreamWithProjection<TResult>(Expression<Func<T, bool>> condition)
        // {
        //     return QueryWithProjection<TResult>(condition).AsAsyncEnumerable();
        // }

        public async Task<T> Update(T obj, bool dontTriggerDBBackgroundAction = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();

                //get the exiting db obj for dbauditlog
                // ### MUST BE CALLED AFTER OPENING THE SQLCONNECTION 
                T oldObjForDBAuditLog = await getOldObjectForDBAuditLog(_con, obj);

                await _con.UpdateAsync(obj);

                if (!dontTriggerDBBackgroundAction)
                {
                    //perform db background action
                    await _backgroundActionsManager.ProcessAction(_dbName, _connectionStringId, obj, DBOperationTypeEnum.UPDATE);
                }

                //do db auditlog
                _backgroundActionsManager.DoDBAuditLogs(_dbName, _connectionStringId, _userId, oldObjForDBAuditLog, obj);
                return obj;
            }
        }

        public async Task<T> Update(T obj, Dictionary<string, object> parameters, bool dontTriggerDBBackgroundAction = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                //get the exiting db obj for dbauditlog
                //--MUST BE CALLED AFTER OPENING THE SQLCONNECTION 
                T oldObjForDBAuditLog = await getOldObjectForDBAuditLog(_con, obj);

                if (parameters != null && parameters.Count > 0)
                {
                    Type type = obj.GetType();
                    var variables = GetVariables(type);
                    foreach (var item in parameters)
                    {
                        if (!string.IsNullOrEmpty(item.Key))
                        {
                            var variableObj = variables.FirstOrDefault(x => x.LowerCaseName.Equals(item.Key.ToLower()));
                            if (variableObj != null)
                            {
                                string variableName = variableObj.OriginalName;
                                PropertyInfo propertyInfo = TypeMetadataCache.TryGetPropertyInsensitive(type, variableName, out var pInfo)
                                    ? pInfo
                                    : type.GetProperty(variableName);
                                if (propertyInfo != null)
                                {
                                    Type propertyType = propertyInfo.PropertyType;
                                    if (IsNullableType(propertyType) && item.Value == null)
                                    {
                                        propertyInfo.SetValue(obj, item.Value, null);
                                    }
                                    else
                                    {
                                        if (item.Value != null)
                                        {
                                            var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;

                                            //validate number values
                                            if (propertyType == typeof(decimal) || propertyType == typeof(decimal?)
                                                || propertyType == typeof(double) || propertyType == typeof(double?)
                                                || propertyType == typeof(float) || propertyType == typeof(float?))
                                            {
                                                //check if the value passed is in correct number format
                                                // Explicitly convert the value to a string using CultureInfo.InvariantCulture
                                                string stringValue = Convert.ToString(item.Value, CultureInfo.InvariantCulture);

                                                if (stringValue.Contains(",") || string.IsNullOrWhiteSpace(stringValue))
                                                {
                                                    throw new Exception($"Error parsing {targetType.Name} value of property '{variableName}'");
                                                }
                                            }
                                            var value = Convert.ChangeType(item.Value, targetType, CultureInfo.InvariantCulture);
                                            propertyInfo.SetValue(obj, value, null);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                await _con.UpdateAsync(obj);

                if (!dontTriggerDBBackgroundAction)
                {
                    //perform db background action
                    await _backgroundActionsManager.ProcessAction(_dbName, _connectionStringId, obj, DBOperationTypeEnum.UPDATE);
                }
                //do db auditlog
                _backgroundActionsManager.DoDBAuditLogs(_dbName, _connectionStringId, _userId, oldObjForDBAuditLog, obj);

                return obj;
            }
        }

        public async Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters, bool dontTriggerDBBackgroundAction = false)
        {


            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                List<T> result = new List<T>();
                foreach (var obj in objs)
                {
                    //get the exiting db obj for dbauditlog
                    //--MUST BE CALLED AFTER OPENING THE SQLCONNECTION 
                    T oldObjForDBAuditLog = await getOldObjectForDBAuditLog(_con, obj);

                    Type type = obj.GetType();
                    var variables = GetVariables(type);
                    foreach (var item in parameters)
                    {
                        if (!string.IsNullOrEmpty(item.Key))
                        {
                            var variableObj = variables.FirstOrDefault(x => x.LowerCaseName.Equals(item.Key.ToLower()));
                            if (variableObj != null)
                            {
                                string variableName = variableObj.OriginalName;
                                PropertyInfo propertyInfo = TypeMetadataCache.TryGetPropertyInsensitive(type, variableName, out var pInfo)
                                    ? pInfo
                                    : type.GetProperty(variableName);
                                if (propertyInfo != null)
                                {
                                    Type propertyType = propertyInfo.PropertyType;
                                    if (IsNullableType(propertyType) && item.Value == null)
                                    {
                                        propertyInfo.SetValue(obj, item.Value, null);
                                    }
                                    else
                                    {
                                        if (item.Value != null)
                                        {
                                            var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;

                                            //validate numbers
                                            if (propertyType == typeof(decimal) || propertyType == typeof(decimal?)
                                                || propertyType == typeof(double) || propertyType == typeof(double?)
                                                || propertyType == typeof(float) || propertyType == typeof(float?))
                                            {
                                                //check if the value passed is in correct number format
                                                // Explicitly convert the value to a string using CultureInfo.InvariantCulture
                                                string stringValue = Convert.ToString(item.Value, CultureInfo.InvariantCulture);

                                                if (stringValue.Contains(",") || string.IsNullOrWhiteSpace(stringValue))
                                                {
                                                    throw new Exception($"Error parsing {targetType.Name} value of property '{variableName}'");
                                                }
                                            }

                                            var value = Convert.ChangeType(item.Value, targetType, CultureInfo.InvariantCulture);
                                            propertyInfo.SetValue(obj, value, null);
                                        }
                                    }

                                }
                            }
                        }
                    }
                    var updatedObj = await _con.UpdateAsync(obj);

                    if (!dontTriggerDBBackgroundAction)
                    {
                        //perform db background action
                        await _backgroundActionsManager.ProcessAction(_dbName, _connectionStringId, updatedObj, DBOperationTypeEnum.UPDATE);
                    }

                    //do db auditlog
                    _backgroundActionsManager.DoDBAuditLogs(_dbName, _connectionStringId, _userId, oldObjForDBAuditLog, obj);

                    if (updatedObj)
                    {
                        result.Add(obj);
                    }
                }
                return result;
            }
        }

        private async Task<T> getOldObjectForDBAuditLog(SqlConnection _con, T obj)
        {
            try
            {
                var tableName = typeof(T).Name;
                if (_tablesToDoDBAuditLog.Contains(tableName))
                {
                    var propertyInfo = typeof(T).GetProperty("Id");
                    if (propertyInfo != null)
                    {
                        var value = propertyInfo.GetValue(obj);
                        if (value != null && value is int idValue)
                        {
                            // Handle the int value
                            var results = await _con.FindAsync<T>(statement => statement.Where($"Id={idValue}"));
                            return results.FirstOrDefault();
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
            return null;
        }

        private static Variable[] GetVariables(Type type)
        {
            var propertyValues = TypeMetadataCache.GetProperties(type);
            var result = new Variable[propertyValues.Length];
            for (int i = 0; i < propertyValues.Length; i++)
            {
                result[i] = new Variable();
                result[i].OriginalName = propertyValues[i].Name;
                result[i].LowerCaseName = propertyValues[i].Name.ToLower();
            }
            return result;
        }

        private static bool IsNullableType(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
        }
    }
}