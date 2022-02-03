using Avalia.Urdal.DTO.UserAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.UserAccess
{
    public interface IUserAccessService
    {
        List<UserAccessList> GetListAsync(int UserRoleId);
        List<UserMenus> GetUserMenus(string language, bool menuForMobileWebApp);
    }
}
