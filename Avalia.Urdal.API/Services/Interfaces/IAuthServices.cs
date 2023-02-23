using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        bool IsSharePointUserFromAnotherDomain();
        bool IsExternalEmployee();
        string GetDbName();
        string GetDomain();
    }
}
