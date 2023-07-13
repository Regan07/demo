//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DTO;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.ChangeTracking;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.Linq;
//using System.Linq.Expressions;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;
//using static Dapper.SqlMapper;

//namespace Avalia.Urdal.DAL
//{
//    public class EFDBRepository<T> : IEFDBRepository<T> where T : class
//    {

//        private readonly DbContext _dbContext;
//        //private readonly DbSet<T> _dbSet;

//        private readonly IConfiguration _configuration;
//        private readonly ITenantProvider _tenantProvider;
//        private readonly string _connString;

//        public EFDBRepository(IConfiguration configuration,
//            ITenantProvider tenantProvider)
//        {
//            _configuration = configuration;
//            _tenantProvider = tenantProvider;
//            string connString = _configuration.GetConnectionString("DatabaseConnString");
//            string dbName = _tenantProvider.GetDBName();
//            _connString = string.Format(connString, dbName);
//           // _dbSet = CreateDbContext().Set<T>();
//        }

//        // Override the OnConfiguring method to set the connection string
//        private DbContext CreateDbContext()
//        {
//            var optionsBuilder = new DbContextOptionsBuilder<EFDBContext>();
//            optionsBuilder.UseSqlServer(_connString);

//            var dbContext = new EFDBContext(_connString);
//            dbContext.ChangeTracker.LazyLoadingEnabled = false;

//            dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
//            dbContext.ChangeTracker.AutoDetectChangesEnabled = false;

//            return dbContext;
//        }

//        public async Task<T> Add(T obj)
//        {
//            using var dbContext = CreateDbContext();
//            await dbContext.Set<T>().AddAsync(obj);
//            await dbContext.SaveChangesAsync();
//            return obj;
//        }

//        public async Task<List<T>> AddMultiple(List<T> objs)
//        {
//            using var dbContext = CreateDbContext();
//            await dbContext.Set<T>().AddRangeAsync(objs);
//            await dbContext.SaveChangesAsync();
//            return objs;
//        }

//        public async Task<int> GetTotalCount()
//        {
//            using var dbContext = CreateDbContext();
//            return await dbContext.Set<T>().CountAsync();
//        }

//        public async Task<bool> Delete(T obj)
//        {
//            using var dbContext = CreateDbContext();
//            dbContext.Set<T>().Remove(obj);
//            _dbContext.SaveChanges();
//            return true;
//        }

//        public async Task<bool> DeleteMultiple(Expression<Func<T, bool>> condition)
//        {
//            using var dbContext = CreateDbContext();
//            var records = await dbContext.Set<T>().Where(condition).ToListAsync();

//            foreach (var item in records)
//            {
//                dbContext.Set<T>().Remove(item);
//            }
//            _dbContext.SaveChanges();
//            return true;
//        }

//        public async Task<T> GetSingle(Expression<Func<T, bool>> condition)
//        {
//            using var dbContext = CreateDbContext();
//            return await dbContext.Set<T>().SingleOrDefaultAsync(condition);
//        }

//        public async Task<T> GetById(int id)
//        {
//            using var dbContext = CreateDbContext();
//            return await dbContext.Set<T>().FindAsync(id);
//        }

//        public async Task<IEnumerable<T>> GetMultiple(Expression<Func<T, bool>> condition)
//        {
//            using var dbContext = CreateDbContext();
//            return await dbContext.Set<T>().Where(condition).ToListAsync();
//        }

//        public async Task<IEnumerable<T>> GetAll()
//        {
//            using var dbContext = CreateDbContext();
//            return await dbContext.Set<T>().ToListAsync();
//        }

//        //public async Task<T> Update(T obj)
//        //{
//        //    using var dbContext = CreateDbContext();
//        //}

//        //public async Task<T> Update(T obj, Dictionary<string, object> parameters)
//        //{
//        //    using (var _con = new SqlConnection(_connString))
//        //    {
//        //        _con.Open();
//        //        if (parameters != null && parameters.Count > 0)
//        //        {
//        //            Type type = obj.GetType();
//        //            var variables = GetVariables(type);
//        //            foreach (var item in parameters)
//        //            {
//        //                var variableObj = variables.FirstOrDefault(x => x.LowerCaseName.Equals(item.Key));
//        //                if (variableObj != null)
//        //                {
//        //                    string variableName = variableObj.OriginalName;
//        //                    PropertyInfo propertyInfo = type.GetProperty(variableName);
//        //                    if (propertyInfo != null)
//        //                    {
//        //                        Type propertyType = propertyInfo.PropertyType;
//        //                        if (IsNullableType(propertyType) && item.Value == null)
//        //                        {
//        //                            propertyInfo.SetValue(obj, item.Value, null);
//        //                        }
//        //                        else
//        //                        {
//        //                            if (item.Value != null)
//        //                            {
//        //                                var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
//        //                                var value = Convert.ChangeType(item.Value, targetType, CultureInfo.InvariantCulture);
//        //                                propertyInfo.SetValue(obj, value, null);
//        //                            }
//        //                        }
//        //                    }
//        //                }
//        //            }
//        //        }

//        //        await _con.UpdateAsync(obj);
//        //        return obj;
//        //    }
//        //}

//        //public async Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters)
//        //{
//        //    using (var _con = new SqlConnection(_connString))
//        //    {
//        //        _con.Open();
//        //        List<T> result = new List<T>();
//        //        foreach (var obj in objs)
//        //        {
//        //            Type type = obj.GetType();
//        //            var variables = GetVariables(type);
//        //            foreach (var item in parameters)
//        //            {
//        //                var variableObj = variables.FirstOrDefault(x => x.LowerCaseName.Equals(item.Key));
//        //                if (variableObj != null)
//        //                {
//        //                    string variableName = variableObj.OriginalName;
//        //                    PropertyInfo propertyInfo = type.GetProperty(variableName);
//        //                    if (propertyInfo != null)
//        //                    {
//        //                        Type propertyType = propertyInfo.PropertyType;
//        //                        if (IsNullableType(propertyType) && item.Value == null)
//        //                        {
//        //                            propertyInfo.SetValue(obj, item.Value, null);
//        //                        }
//        //                        else
//        //                        {
//        //                            if (item.Value != null)
//        //                            {
//        //                                var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
//        //                                var value = Convert.ChangeType(item.Value, targetType, CultureInfo.InvariantCulture);
//        //                                propertyInfo.SetValue(obj, value, null);
//        //                            }
//        //                        }

//        //                    }
//        //                }
//        //            }
//        //            var updatedObj = await _con.UpdateAsync(obj);
//        //            if (updatedObj)
//        //            {
//        //                result.Add(obj);
//        //            }
//        //        }
//        //        return result;
//        //    }
//        //}

//        private static Variable[] GetVariables(Type type)
//        {
//            var propertyValues = type.GetProperties();
//            var result = new Variable[propertyValues.Length];
//            for (int i = 0; i < propertyValues.Length; i++)
//            {
//                result[i] = new Variable();
//                result[i].OriginalName = propertyValues[i].Name;
//                result[i].LowerCaseName = propertyValues[i].Name.ToLower();
//            }
//            return result;
//        }

//        private static bool IsNullableType(Type type)
//        {
//            return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
//        }
//    }
//}
