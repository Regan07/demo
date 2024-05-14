using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Web;

namespace Avalia.Urdal.API.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthServices(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetUserName()
        {
            var name = _httpContextAccessor.HttpContext.User.FindFirst(Constants.USERNAME)?.Value;
            return name;
        }

        public string GetFromPwa()
        {
            var value = _httpContextAccessor.HttpContext.User.FindFirst(Constants.FROM_PWA)?.Value;
            return value;
        }
        public bool IsAdmin()
        {
            var value = _httpContextAccessor.HttpContext.User.FindFirst(Constants.IS_ADMIN)?.Value;
            if (!string.IsNullOrEmpty(value))
            {
                return Convert.ToBoolean(value);
            }
            return false;
        }

        public bool IsSharePointUser()
        {
            var value = _httpContextAccessor.HttpContext.User.FindFirst(Constants.IS_SHAREPOINT_USER)?.Value;
            if (!string.IsNullOrEmpty(value))
            {
                return Convert.ToBoolean(value);
            }
            return false;
        }

        public bool IsSharePointUserFromAnotherDomain()
        {
            var value = _httpContextAccessor.HttpContext.User.FindFirst(Constants.IS_SHAREPOINT_USER_FROM_ANOTHER_DOMAIN)?.Value;
            if (!string.IsNullOrEmpty(value))
            {
                return Convert.ToBoolean(value);
            }
            return false;
        }

        public bool IsExternalEmployee()
        {
            var value = _httpContextAccessor.HttpContext.User.FindFirst(Constants.IS_EXTERNAL_EMPLOYEE)?.Value;
            if (!string.IsNullOrEmpty(value))
            {
                return Convert.ToBoolean(value);
            }
            return false;
        }

        public bool IsCustomerUser()
        {
            var value = _httpContextAccessor.HttpContext.User.FindFirst(Constants.IS_CUSTOMER_USER)?.Value;
            if (!string.IsNullOrEmpty(value))
            {
                return Convert.ToBoolean(value);
            }
            return false;
        }

        public int GetUserId()
        {
            int userId = 0;
            var strVal = _httpContextAccessor.HttpContext.User.FindFirst(Constants.ID)?.Value;
            if (!string.IsNullOrEmpty(strVal))
            {
                userId = Int32.Parse(strVal);
            }
            return userId;
        }

        public string GetConnectionString()
        {
            var dbName = _httpContextAccessor.HttpContext.User.FindFirst(Constants.CONNECTIONSTRING)?.Value;
            return dbName;
        }

        public string GetDbName()
        {
            var dbName = _httpContextAccessor.HttpContext.User.FindFirst(Constants.DBNAME)?.Value;
            return dbName;
        }

        public string GetDomain()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(Constants.DOMAIN)?.Value;
        }

        public Context GetContext()
        {
            Context context = new Context();
            context.Id = GetUserId();
            context.UserName = GetUserName();
            //context.Permissions = GetPermissions();
            return context;
        }

        public string GetSystemLang()
        {
            var lang = "no";
            if (_httpContextAccessor.HttpContext.Request.Headers != null && _httpContextAccessor.HttpContext.Request.Headers.ContainsKey(Constants.NETWORK_HEADER_LANGUAGE))
            {
                lang = _httpContextAccessor.HttpContext.Request.Headers[Constants.NETWORK_HEADER_LANGUAGE];
            }
            return lang;
        }
        
    }
}
