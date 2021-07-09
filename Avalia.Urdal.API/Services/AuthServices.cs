using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

        public List<int> GetPermissions()
        {
            List<int> permissions = new List<int>();
            try
            {
                var permissionsStr = _httpContextAccessor.HttpContext.User.FindFirst(Constants.PERMISSIONS)?.Value;
                if (!string.IsNullOrEmpty(permissionsStr))
                {
                    permissions = JsonConvert.DeserializeObject<List<int>>(permissionsStr);
                }
            }
            catch (Exception ex) { }
            return permissions;
        }

        public Context GetContext()
        {
            Context context = new Context();
            context.Id = GetUserId();
            context.UserName = GetUserName();
            //context.Permissions = GetPermissions();
            return context;
        }
    }
}
