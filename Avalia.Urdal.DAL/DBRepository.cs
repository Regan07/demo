using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Avalia.Urdal.Lib;
using Dapper.FastCrud;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class DBRepository<T> : IDBRepository<T> where T : class
    {
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly ITenantDbContextService _tenantDbContextService;
        private readonly string _connString;

        private readonly string currentUsername;
        private readonly string dbNameFromToken;


        public DBRepository(IConfiguration configuration,
            ITenantProvider tenantProvider,
            ITenantDbContextService tenantDbContextService)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            string dbName = _tenantProvider.GetDBName();

            dbNameFromToken = dbName;
            currentUsername = _tenantProvider.GetUserName();

            _connString = string.Format(connString, dbName);
            _tenantDbContextService = tenantDbContextService;
        }

        public DBRepository(
            IConfiguration configuration,
            string dbName)
        {
            _configuration = configuration;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            _connString = string.Format(connString, dbName);
            _tenantDbContextService = new TenantDbContextService(configuration, dbName);

            currentUsername = "from 2nd constructor";
            dbNameFromToken = dbName;
        }

        //private DbContext CreateDbContext()
        //{
        //    var optionsBuilder = new DbContextOptionsBuilder<EFDBContext>();
        //    optionsBuilder.UseSqlServer(_connString);

        //    var dbContext = new EFDBContext(_connString);
        //    dbContext.ChangeTracker.LazyLoadingEnabled = false;

        //    dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        //    dbContext.ChangeTracker.AutoDetectChangesEnabled = false;

        //    return dbContext;
        //}

        //public DBRepository()
        //{
        //    string connString = "Server=DESKTOP-B9TCMDF\\SQLEXPRESS;initial catalog=Urdal;integrated security=true;MultipleActiveResultSets=True;";
        //    _connString = string.Format(connString);
        //}

        public async Task<T> Add(T obj)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                await _con.InsertAsync(obj);
                return obj;
            }
        }

        public async Task<List<T>> AddMultiple(List<T> objs)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                List<T> result = new List<T>();
                foreach (var obj in objs)
                {
                    await _con.InsertAsync(obj);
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
            try
            {
                Log.Info($"GetTotalCount() : {currentUsername} DbNameFromToken: {dbNameFromToken}, DBNameFromContext: {dbContext.Database.GetDbConnection().Database}");
            }
            catch(Exception ex)
            {
                Log.Info($"GetTotalCount() : {ex.ToString()}");
            }
            
            return await dbContext.Set<T>().Where(condition).CountAsync();
        }

        public async Task<bool> Delete(T obj)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                await _con.DeleteAsync(obj);
                return true;
            }
        }

        public async Task<bool> DeleteMultiple(Func<T, bool> condition)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                var records = await _con.FindAsync<T>();
                records = records.Where(condition);
                foreach (var item in records)
                {
                    await _con.DeleteAsync(item);
                }
                return true;
            }
        }

        //public async Task<T> GetSingle(Func<T, bool> condition)
        //{
        //    using (var _con = new SqlConnection(_connString))
        //    {
        //        _con.Open();
        //        var results = await _con.FindAsync<T>();
        //        return results.FirstOrDefault(condition);
        //    }
        //}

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
            try
            {
                Log.Info($"GetSingle() : {currentUsername}  DbNameFromToken: {dbNameFromToken}, DBNameFromContext: {dbContext.Database.GetDbConnection().Database}");
            }
            catch (Exception ex)
            {
                Log.Info($"GetSingle() : {ex.ToString()}");
            }
            return await dbContext.Set<T>().FirstOrDefaultAsync(condition);
        }

        public async Task<IEnumerable<T>> GetMultiple(Expression<Func<T, bool>> condition)
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();

            try
            {
                Log.Info($"GetMultiple() : {currentUsername}  DbNameFromToken: {dbNameFromToken}, DBNameFromContext: {dbContext.Database.GetDbConnection().Database}");
            }
            catch (Exception ex)
            {
                Log.Info($"GetMultiple() : {ex.ToString()}");
            }

            return await dbContext.Set<T>().Where(condition).ToListAsync();
        }

        public async Task<IEnumerable<TResult>> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition)
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();

            try
            {
                Log.Info($"GetMultipleWithProjection() : {currentUsername}  DbNameFromToken: {dbNameFromToken}, DBNameFromContext: {dbContext.Database.GetDbConnection().Database}");
            }
            catch (Exception ex)
            {
                Log.Info($"GetMultipleWithProjection() : {ex.ToString()}");
            }

            var parameter = Expression.Parameter(typeof(T), "t");
            var properties = typeof(TResult).GetProperties();

            var propertyBindings = properties
                .Select(property => Expression.Bind(property, Expression.Property(parameter, property.Name)));

            var selector = Expression.Lambda<Func<T, TResult>>(
                Expression.MemberInit(Expression.New(typeof(TResult)), propertyBindings), parameter);
            return await dbContext.Set<T>().Where(condition).Select(selector).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                return await _con.FindAsync<T>();
            }
        }

        public async Task<IEnumerable<TResult>> GetAllWithProjection<TResult>()
        {
            using var dbContext = _tenantDbContextService.GetTenantDbContext();

            try
            {
                Log.Info($"GetAllWithProjection() : {currentUsername}  DbNameFromToken: {dbNameFromToken}, DBNameFromContext: {dbContext.Database.GetDbConnection().Database}");
            }
            catch (Exception ex)
            {
                Log.Info($"GetAllWithProjection() : {ex.ToString()}");
            }

            var parameter = Expression.Parameter(typeof(T), "t");
            var properties = typeof(TResult).GetProperties();

            var propertyBindings = properties
                .Select(property => Expression.Bind(property, Expression.Property(parameter, property.Name)));

            var selector = Expression.Lambda<Func<T, TResult>>(
                Expression.MemberInit(Expression.New(typeof(TResult)), propertyBindings), parameter);
            return await dbContext.Set<T>().Select(selector).ToListAsync();
        }

        public async Task<T> Update(T obj)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                await _con.UpdateAsync(obj);
                return obj;
            }
        }

        public async Task<T> Update(T obj, Dictionary<string, object> parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                if (parameters != null && parameters.Count > 0)
                {
                    Type type = obj.GetType();
                    var variables = GetVariables(type);
                    foreach (var item in parameters)
                    {
                        var variableObj = variables.FirstOrDefault(x => x.LowerCaseName.Equals(item.Key));
                        if (variableObj != null)
                        {
                            string variableName = variableObj.OriginalName;
                            PropertyInfo propertyInfo = type.GetProperty(variableName);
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
                                        var value = Convert.ChangeType(item.Value, targetType, CultureInfo.InvariantCulture);
                                        propertyInfo.SetValue(obj, value, null);
                                    }
                                }
                            }
                        }
                    }
                }

                await _con.UpdateAsync(obj);
                return obj;
            }
        }

        public async Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                List<T> result = new List<T>();
                foreach (var obj in objs)
                {
                    Type type = obj.GetType();
                    var variables = GetVariables(type);
                    foreach (var item in parameters)
                    {
                        var variableObj = variables.FirstOrDefault(x => x.LowerCaseName.Equals(item.Key));
                        if (variableObj != null)
                        {
                            string variableName = variableObj.OriginalName;
                            PropertyInfo propertyInfo = type.GetProperty(variableName);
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
                                        var value = Convert.ChangeType(item.Value, targetType, CultureInfo.InvariantCulture);
                                        propertyInfo.SetValue(obj, value, null);
                                    }
                                }

                            }
                        }
                    }
                    var updatedObj = await _con.UpdateAsync(obj);
                    if (updatedObj)
                    {
                        result.Add(obj);
                    }
                }
                return result;
            }
        }

        private static Variable[] GetVariables(Type type)
        {
            var propertyValues = type.GetProperties();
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
