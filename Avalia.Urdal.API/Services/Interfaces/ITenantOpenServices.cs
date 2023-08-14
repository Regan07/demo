using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITenantOpenServices
    {
        Task<string> GetCorrectSubDomainOfTenant(string customerDomain, List<string> listOfDomains);
    }
}
