using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IApi1881Services
    {
        Task<List<Api1881Contact>> GetContacts(string phoneNumber, string ipAddress);
        Task<List<Api1881Contact>> SearchContactsByName(string name, string ipAddress);
        Task<Api1881Contact> GetContactById(string id, string ipAddress);
    }
}
