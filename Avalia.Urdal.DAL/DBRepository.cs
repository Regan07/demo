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


        public T Add(T obj)
        {
            _con.Insert(obj);
            return obj;
        }

        public List<T> AddMultiple(List<T> objs)
        {
            List<T> result = new List<T>();
            foreach (var obj in objs)
            {
                _con.Insert(obj);
                result.Add(obj);
            }
            return result;
        }

        public bool Delete(T obj)
        {
            _con.Delete(obj);
            return true;
        }

        public bool DeleteMultiple(Func<T, bool> condition)
        {
            var records = _con.Find<T>().Where(condition).ToList();
            foreach (var item in records)
            {
                _con.Delete(item);
            }
            return true;
        }

        public T GetSingle(Func<T, bool> condition)
        {
            return _con.Find<T>().FirstOrDefault(condition);
        }

        public T GetSingle(string condition)
        {
            return _con.Find<T>(statement => statement.Where($"{condition}")).FirstOrDefault();
        }

        public T GetById(int id)
        {
            return _con.Find<T>(statement => statement.Where($"Id={id}")).FirstOrDefault();
        }

        public List<T> GetMultiple(Func<T, bool> condition)
        {
            return _con.Find<T>().Where(condition).ToList();
        }

        public List<T> GetAll()
        {
            return _con.Find<T>().ToList();
        }

        public T Update(T obj)
        {
            _con.Update(obj);
            return obj;
        }

        public T Update(T obj, Dictionary<string, object> parameters)
        {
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

            _con.Update(obj);
            return obj;
        }

        public List<T> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters)
        {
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
                var updatedObj = _con.Update(obj);
                if (updatedObj)
                {
                    result.Add(obj);
                }
            }
            return result;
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
