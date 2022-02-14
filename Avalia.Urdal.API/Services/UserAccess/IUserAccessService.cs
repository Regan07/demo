using Avalia.Urdal.DTO.UserAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.UserAccess
{
    public interface IUserAccessService
    {
        UserAccessResponse GetListAsync(string language, int UserRoleId);
        UserMenusResponse GetUserMenusForWeb(string language);
        UserMobileAppMenusResponse GetUserMenusFor_MobileWeb(string language);
    }
}
