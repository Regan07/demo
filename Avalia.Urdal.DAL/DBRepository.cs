using Dapper.FastCrud;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class DBRepository<T> : IDBRepository<T> where T : class
    {
        private readonly IDbConnection _con;
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        public DBRepository(IConfiguration configuration,
            ITenantProvider tenantProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            string dbName = _tenantProvider.GetDBName();
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        public DBRepository(
            IConfiguration configuration,
            string dbName)
        {
            _configuration = configuration;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        public async Task<T> Add(T obj)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                await _con.InsertAsync(obj);
                return obj;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<T>> AddMultiple(List<T> objs)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                List<T> result = new List<T>();
                foreach (var obj in objs)
                {
                    await _con.InsertAsync(obj);
                    result.Add(obj);
                }
                return result;
            }
            finally 
            { 
                _con.Close(); 
            }
        }

        public async Task<bool> Delete(T obj)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                await _con.DeleteAsync(obj);
                return true;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<bool> DeleteMultiple(Func<T, bool> condition)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                var records = await _con.FindAsync<T>();
                records = records.Where(condition);
                foreach (var item in records)
                {
                    await _con.DeleteAsync(item);
                }
                return true;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<T> GetSingle(Func<T, bool> condition)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                var results = await _con.FindAsync<T>();
                return results.FirstOrDefault(condition);
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<T> GetSingle(string condition)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                var results = await _con.FindAsync<T>(statement => statement.Where($"{condition}"));
                return results.FirstOrDefault();
            }
            finally { _con.Close(); }
        }

        public async Task<T> GetById(int id)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                var results = await _con.FindAsync<T>(statement => statement.Where($"Id={id}"));
                return results.FirstOrDefault();
            }
            finally { _con.Close(); }
        }

        public async Task<IEnumerable<T>> GetMultiple(Func<T, bool> condition)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                var results = await _con.FindAsync<T>();
                return results.Where(condition);
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                return await _con.FindAsync<T>();
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<T> Update(T obj)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
                await _con.UpdateAsync(obj);
                return obj;
            }
            finally
            {
                _con.Close();
            }
        }

        public async Task<T> Update(T obj, Dictionary<string, object> parameters)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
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
            finally
            {
                _con.Close();
            }
        }

        public async Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters)
        {
            try
            {
                if (_con.State == ConnectionState.Closed)
                {
                    _con.Open();
                }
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
            finally
            {
                _con.Close();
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
