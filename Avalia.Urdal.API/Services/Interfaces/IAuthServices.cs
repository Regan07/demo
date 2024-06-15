using Avalia.Urdal.BLL.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAuthServices
    {
        int GetUserId();
        string GetUserName();
        Context GetContext();
        string GetFromPwa();
        bool IsAdmin();
        bool IsSharePointUser();
        bool IsCustomerUser();
        bool IsSharePointUserFromAnotherDomain();
        bool IsExternalEmployee();
        string GetConnectionString();
        string GetDbName();
        string GetDomain();
        string GetSystemLang();
    }
}
