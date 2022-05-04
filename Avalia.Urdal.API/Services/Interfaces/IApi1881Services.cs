using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.AdminModels;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IApi1881Services
    {
        List<Api1881Contact> GetContacts(string phoneNumber, string ipAddress);
    }
}
