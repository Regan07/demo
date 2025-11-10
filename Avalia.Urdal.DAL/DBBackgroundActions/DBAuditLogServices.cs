using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Core.GeoJson;
using Dapper;
using Hangfire;
using Hangfire.Storage.Monitoring;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Avalia.Urdal.DAL.Infrastructure;
using System.Text;
using System.Text.RegularExpressions;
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

        private List<string> getPropertiesTobePreventedFromAudit(string tableName)
        {
            List<string> propertiesTobePreventedFromAudit = new List<string>();
            switch (tableName)
            {
                case nameof(Customer):
                    {
                        propertiesTobePreventedFromAudit = new List<string> { 
                                            //customer fields
                                            nameof(Customer.UpdatedAt),
                                            nameof(Customer.SharePoint_Id),
                                            nameof(Customer.SharePoint_Link),
                                            nameof(Customer.CreatedAt)
                                        };
                    }
                    break;
                case nameof(Order):
                    {
                        propertiesTobePreventedFromAudit = new List<string> {
                                            nameof(Order.Created_By),
                                            nameof(Order.Created_On),
                                            nameof(Order.Updated_On),
                                            nameof(Order.PowerOfficeDepartmentCodeId),
                                            nameof(Order.PowerOfficeId),
                                            nameof(Order.RoundTrip_Km),
                                            nameof(Order.BalanceCost),
                                            nameof(Order.BalanceSale),
                                            nameof(Order.ExpectedEarning),
                                            nameof(Order.ExpectedCost),
                                        };
                    }
                    break;
            }

            return propertiesTobePreventedFromAudit;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task InsertDBAuditLogs<T>(string dbName, string connectionStringId, int userId, int recordId, T oldObj, T newObj)
        {
            if (oldObj != null && newObj != null)
            {
                List<DBAuditLog> changes = new List<DBAuditLog>();

                var properties = TypeMetadataCache.GetProperties(typeof(T));
                var tableName = typeof(T).Name;

                var propertiesTobePreventedFromAudit = getPropertiesTobePreventedFromAudit(tableName);

                foreach (var property in properties)
                {
                    if (propertiesTobePreventedFromAudit.Any(x => x == property.Name))
                        continue;
                    if (!property.CanRead || !property.CanWrite)
                        continue;

                    // Original values as strings (normalized for datetime / numeric)
                    var oldValueRaw = GetConsistentStringValue(property.GetValue(oldObj));
                    var newValueRaw = GetConsistentStringValue(property.GetValue(newObj));

                    // Sanitize (replace only base64/image segments, preserve other text) BEFORE comparison
                    const string placeholder = "Image here";
                    var (oldValue, _) = Sanitize(oldValueRaw, placeholder, _rawBase64Regex, _dataUriImageStrictRegex, _imgTagDataUriRegex, 128);
                    var (newValue, _) = Sanitize(newValueRaw, placeholder, _rawBase64Regex, _dataUriImageStrictRegex, _imgTagDataUriRegex, 128);

                    if (!Equals(oldValue, newValue))
                    {
                        string oldValueName = null, newValueName = null;
                        (oldValueName, newValueName) = ResolveDisplayNames(connectionStringId, dbName, tableName, property.Name, oldValue, newValue);

                        changes.Add(new DBAuditLog
                        {
                            TableName = tableName,
                            RecordId = recordId,
                            DateOn = DateTime.Now,
                            UserId = userId,
                            PropertyName = property.Name,
                            OldValue = oldValue,
                            NewValue = newValue,
                            OldValueName = oldValueName,
                            NewValueName = newValueName
                        });
                    }
                }

                if (changes.Any())
                {
                    string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
                    connString = string.Format(connString, dbName);

                    using (var _con = new SqlConnection(connString))
                    {
                        _con.Open();

                        foreach (var dbLog in changes)
                        {

                            string insertQuery = @"
                                INSERT INTO DBAuditLog (TableName, RecordId, DateOn, UserId, PropertyName, OldValue, NewValue, OldValueName, NewValueName)
                                VALUES (@TableName, @RecordId, @DateOn, @UserId, @PropertyName, @OldValue, @NewValue, @OldValueName, @NewValueName);";

                            await _con.ExecuteAsync(insertQuery, dbLog);
                        }
                    }
                }
            }
        }

        // Regexes & helpers for base64 / data URI sanitization
        private static readonly Regex _rawBase64Regex = new Regex("^[A-Za-z0-9+/=\r\n]+$", RegexOptions.Compiled);
        private static readonly Regex _dataUriImageStrictRegex = new Regex("data:image\\/[a-zA-Z0-9.+\\-]+;base64,[A-Za-z0-9+/=]+", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly Regex _imgTagDataUriRegex = new Regex("<img[^>]*?src=\\\"data:image\\/[a-zA-Z0-9.+\\-]+;base64,[A-Za-z0-9+/=]+\\\"[^>]*?>", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private (string newValue, bool changed) ReplaceRawIfBase64(string value, string ph, Regex rawRegex, int min)
        {
            if (string.IsNullOrEmpty(value) || value.Length < min) return (value, false);
            var trimmed = value.Trim(); if (trimmed.Length < min) return (value, false);
            if (trimmed.Length % 4 != 0 && !trimmed.EndsWith("=")) return (value, false);
            if (!rawRegex.IsMatch(trimmed)) return (value, false);
            int groups = 0; if (trimmed.Any(char.IsUpper)) groups++; if (trimmed.Any(char.IsLower)) groups++; if (trimmed.Any(char.IsDigit)) groups++;
            if (groups < 2) return (value, false);
            return (ph, true);
        }

        private (string newValue, bool changed) Sanitize(string value, string ph, Regex rawRegex, Regex dataUriRx, Regex imgTagRx, int min)
        {
            if (string.IsNullOrEmpty(value) || value.Length < min) return (value, false);
            bool anyChange = false;
            // Replace entire <img ... data:image/...> tags
            if (value.IndexOf("<img", StringComparison.OrdinalIgnoreCase) >= 0 && value.IndexOf("data:image/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                var replacedImg = imgTagRx.Replace(value, m => $"<p><i> ({ph})</i> </p>");
                if (!ReferenceEquals(replacedImg, value)) { value = replacedImg; anyChange = true; }
            }
            // Remaining standalone data URIs
            if (value.IndexOf("data:image/", StringComparison.OrdinalIgnoreCase) >= 0 && value.IndexOf(";base64,", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                var replaced = dataUriRx.Replace(value, ph, int.MaxValue);
                if (!ReferenceEquals(replaced, value)) { value = replaced; anyChange = true; }
            }
            // Raw blob fallback
            if (!anyChange)
            {
                var rawRes = ReplaceRawIfBase64(value, ph, rawRegex, min);
                if (rawRes.changed) { value = rawRes.newValue; anyChange = true; }
            }
            return (value, anyChange);
        }

        private (string OldValueName, string NewValueName) ResolveDisplayNames(string connectionStringId, string dbName, string tableName, string propertyName, string oldValue, string newValue)
        {
            string oldValueName = null, newValueName = null;

            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@PropertyName", propertyName);
                    parameters.Add("@Value", oldValue);
                    parameters.Add("@TableName", tableName);
                    oldValueName = _con.QueryAsync<string>($"P_GetModulePropertyValueForHistory", parameters, commandType: CommandType.StoredProcedure).Result.FirstOrDefault();
                    if (oldValueName == null) oldValueName = oldValue;
                }
                catch (Exception)
                {
                    oldValueName = oldValue;
                }
                //
                try
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@PropertyName", propertyName);
                    parameters.Add("@Value", newValue);
                    parameters.Add("@TableName", tableName);
                    newValueName = _con.QueryAsync<string>($"P_GetModulePropertyValueForHistory", parameters, commandType: CommandType.StoredProcedure).Result.FirstOrDefault();
                    if (newValueName == null) newValueName = newValue;
                }
                catch (Exception) 
                {
                    newValueName = newValue;
                }
            }

            return (oldValueName, newValueName);
        }

        private string getQueryForCustomer()
        {
            string query = @"SELECT 
                                CASE 
		                            WHEN @PropertyName = 'CurrencyId' THEN (Select Name From CurrencyList Where Id = @value)
		                            WHEN @PropertyName = 'Company_Id' THEN (Select Name From Customer Where Id = @value)
                                    WHEN @PropertyName = 'SaleTypeId' THEN (Select Name From CustomerSaleType Where Id = @value)
                                    WHEN @PropertyName = 'ResponsibleId' THEN (Select Name From [User] Where Id = @value)
                                    WHEN @PropertyName = 'SecondaryResponsibleId' THEN (Select Name From [User] Where Id = @value)
                                    WHEN @PropertyName = 'UpdatedBy' THEN (Select Name From [User] Where Id = @value)
                                    WHEN @PropertyName = 'Priority' THEN (Select Name From CustomerPriority Where Id = @value)
                                    WHEN @PropertyName = 'RentalInvoicePeriod' THEN (Select Name From PricePeriodForRental Where Value = @value)
                                    ELSE NULL 
                                END";

            return query;
        }

        private string getQueryForOrder()
        {
            string query = @"SELECT 
                                CASE 
		                            WHEN @PropertyName = 'CustomerId' THEN (Select Name From Customer Where Id = @value)
		                            WHEN @PropertyName = 'Contact_Id' THEN (Select FirstName From Contact Where Id = @value)
		                            WHEN @PropertyName = 'Type_Id' THEN (Select Name From OrderType Where Id = @value)
		                            WHEN @PropertyName = 'InvoiceTo' THEN (Select Name From Customer Where Id = @value)
		                            WHEN @PropertyName = 'ChecklistDefaultId' THEN (Select Name From ChecklistDefault Where Id = @value)
		                            WHEN @PropertyName = 'Project_Id' THEN (Select Name From Project Where Id = @value)
		                            WHEN @PropertyName = 'Standard_Id' THEN (Select Name From OrderStandard Where Id = @value)
		                            WHEN @PropertyName = 'DepartmentId' THEN (Select Name From Department Where Id = @value)
		                            WHEN @PropertyName = 'ProjectLead_Id' THEN (Select Name From [User] Where Id = @value)
                                    WHEN @PropertyName = 'Status' THEN (Select Name From OrderStatusList Where Status = @value)
                                    WHEN @PropertyName = 'Category_Id' THEN (Select Name From ProductCategory Where Id = @value)
                                    WHEN @PropertyName = 'FieldOfExpertiseId' THEN (Select Name From FieldOfExpertise Where Id = @value)
                                    WHEN @PropertyName = 'ShipmentId' THEN (Select Name From Shipment Where Id = @value)
                                    WHEN @PropertyName = 'Responsible_Id' THEN (Select Name From [User] Where Id = @value)
                                    WHEN @PropertyName = 'CompletedBy' THEN (Select Name From [User] Where Id = @value)
                                    WHEN @PropertyName = 'Participant' THEN (
                                                SELECT STRING_AGG(Name, ', ') 
                                                FROM [User] 
                                                WHERE Id IN (
                                                    SELECT VALUE 
                                                    FROM STRING_SPLIT(REPLACE(REPLACE(@value, '[', ''), ']', ''), ',')
                                                )
                                            )
                                    WHEN @PropertyName = 'Participant_Status' THEN (
                                                SELECT STRING_AGG(CONCAT(u.Name, '(', s.Name, ')'), ', ') 
                                                FROM OPENJSON(@value) 
                                                WITH (
                                                    userid INT '$.userid',
                                                    state INT '$.state'
                                                ) p
                                                JOIN [User] u ON p.userid = u.Id
                                                JOIN OrderStatusList s ON p.state = s.Status
                                            )
                                    WHEN @PropertyName = 'Responsible_Status' THEN (
                                                SELECT CONCAT(u.Name, '(', s.Name, ')') 
                                                FROM [User] u
                                                JOIN OrderStatusList s ON s.Status = CAST(JSON_VALUE(@value, '$.state') AS INT)
                                                WHERE u.Id = CAST(JSON_VALUE(@value, '$.userid') AS INT)
                                            )
                                    ELSE NULL 
                                END";

            return query;
        }

        private string GetConsistentStringValue(object value)
        {
            if (value == null)
            {
                return null;
            }

            // Handle DateTime and DateTime? with consistent formatting
            if (value is DateTime dateTime)
            {
                return dateTime.ToString("dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            }

            if (value is DateTime?)
            {
                var nullableDateTime = (DateTime?)value;
                if (nullableDateTime.HasValue)
                {
                    return nullableDateTime.Value.ToString("dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                }
                return null;
            }

            // Handle other numeric types with invariant culture to avoid locale-specific formatting
            if (value is decimal || value is double || value is float)
            {
                return value.ToString();
            }

            // For all other types, use default ToString()
            return value.ToString();
        }
    }
}