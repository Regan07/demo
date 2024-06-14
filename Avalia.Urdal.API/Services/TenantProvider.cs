using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Services
{
    public class TenantProvider : ITenantProvider
    {
        private readonly IAuthServices _authServices;
        public TenantProvider(IAuthServices authServices)
        {
            _authServices = authServices;
        }

        public string GetConnectionStringId()
        {
            return _authServices.GetConnectionString();
        }

        public string GetDBName()
        {
            return _authServices.GetDbName();
        }

        public string GetDomain()
        {
            return _authServices.GetDomain();
        }

        public int GetUserId()
        {
            return _authServices.GetUserId();
        }

    }
}
