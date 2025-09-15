using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Dapper.FastCrud;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Infrastructure;

namespace Avalia.Urdal.DAL
{
    public class AdminDBRepository<T> : IAdminDBRepository<T> where T : class
    {

        private readonly string _connString;
        private readonly IConfiguration _configuration;
        public AdminDBRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connString = _configuration.GetConnectionString("AdminConnString");
        }

        public AdminDBRepository(string connString)
        {
            _connString = connString;
        }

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

        public async Task<T> GetSingle(Func<T, bool> condition)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                var results = await _con.FindAsync<T>();
                return results.FirstOrDefault(condition);
            }
        }

        public async Task<T> GetSingle(string condition)
        {
            using (var _con = new SqlConnection(_connString))
            {

                _con.Open();
                var results = await _con.FindAsync<T>(statement => statement.Where($"{condition}"));
                return results.FirstOrDefault();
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

        public async Task<IEnumerable<T>> GetMultiple(Func<T, bool> condition)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                var results = await _con.FindAsync<T>();
                return results.Where(condition);
            }
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                return await _con.FindAsync<T>();
            }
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
