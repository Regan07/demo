using Avalia.Urdal.DTO.UserAccess;

namespace Avalia.Urdal.API.Services.UserAccess
{
    public interface IUserAccessService
    {
        UserAccessResponse GetListAsync(string language, int UserRoleId);
        UserMenusResponse GetUserMenusForWeb(string language);
        UserMobileAppMenusResponse GetUserMenusFor_MobileWeb(string language);
    }
}
