using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Core.GeoJson;
using Dapper;
using Hangfire;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class DBAuditLogServices : IDBAuditLogServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public DBAuditLogServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task InsertDBAuditLogs<T>(string dbName, string connectionStringId, int userId, int recordId, T oldObj, T newObj)
        {
            if (oldObj != null && newObj != null)
            {
                List<DBAuditLog> changes = new List<DBAuditLog>();

                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var property in properties)
                {
                    // Skip if the property is not readable or writable
                    if (!property.CanRead || !property.CanWrite)
                        continue;

                    var oldValue = property.GetValue(oldObj);
                    var newValue = property.GetValue(newObj);

                    if (!Equals(oldValue, newValue))
                    {
                        changes.Add(new DBAuditLog
                        {
                            TableName = typeof(T).Name,
                            RecordId = recordId,
                            DateOn = DateTime.Now,
                            UserId = userId,
                            PropertyName = property.Name,
                            OldValue = oldValue?.ToString(),
                            NewValue = newValue?.ToString()
                        });
                    }
                }

                if (changes != null && changes.Count > 0)
                {
                    string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
                    connString = string.Format(connString, dbName);
                    using (var _con = new SqlConnection(connString))
                    {
                        _con.Open();

                        foreach (var dbLog in changes)
                        {
                            //insert the ChangeLog
                            string insertQuery = @"
                                                INSERT INTO DBAuditLog (TableName, RecordId, DateOn, UserId, PropertyName, OldValue, NewValue)
                                                VALUES (@TableName, @RecordId, @DateOn, @UserId, @PropertyName, @OldValue, @NewValue);";

                            await _con.ExecuteAsync(insertQuery, dbLog);
                        }
                    }
                }
            }
        }
    }
}
