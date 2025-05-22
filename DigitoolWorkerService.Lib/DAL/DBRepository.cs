using Dapper.FastCrud;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace DigitoolService.Lib.DAL
{
    public class DBRepository<T> : IDBRepository<T> where T : class
    {
        private readonly IDbConnection _con;
        private readonly EFDBContext _dbContext;

        private readonly IConfiguration _configuration;

        public DBRepository(
            IConfiguration configuration,
            Tenant tenant)
        {
            _configuration = configuration;
            string dbName = tenant.DBName;

            string connString = _configuration[tenant.ConnectionString];
            if(string.IsNullOrEmpty(connString))
            {
                throw new Exception("No connection string found!");
            }
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
            _dbContext = new EFDBContext(connString);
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

        public T GetSingle(Expression<Func<T, bool>> condition)
        {
            return _dbContext.Set<T>().FirstOrDefault(condition);
        }

        public T GetById(int id)
        {
            return _con.Find<T>(statement => statement.Where($"Id={id}")).FirstOrDefault();
        }

        public T GetLast(Func<T, bool> condition)
        {
            var result = _con.Find<T>().Where(condition);
            return result != null && result.Any() ? result.ToList().Last() : default(T);
        }

        public List<T> GetMultiple(Expression<Func<T, bool>> condition)
        {
            return _dbContext.Set<T>().Where(condition).ToList();
        }

        public List<T> GetAll()
        {
            return _con.Find<T>().ToList();
        }

        public IEnumerable<TResult> GetAllWithProjection<TResult>()
        {
            var parameter = Expression.Parameter(typeof(T), "t");
            var properties = typeof(TResult).GetProperties();

            var propertyBindings = properties
                .Select(property => Expression.Bind(property, Expression.Property(parameter, property.Name)));

            var selector = Expression.Lambda<Func<T, TResult>>(
                Expression.MemberInit(Expression.New(typeof(TResult)), propertyBindings), parameter);
            return _dbContext.Set<T>().Select(selector).ToList();
        }

        public List<TResult> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition)
        {
            var parameter = Expression.Parameter(typeof(T), "t");
            var properties = typeof(TResult).GetProperties();

            var propertyBindings = properties
                .Select(property => Expression.Bind(property, Expression.Property(parameter, property.Name)));

            var selector = Expression.Lambda<Func<T, TResult>>(
                Expression.MemberInit(Expression.New(typeof(TResult)), propertyBindings), parameter);
            return _dbContext.Set<T>().Where(condition).Select(selector).ToList();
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
