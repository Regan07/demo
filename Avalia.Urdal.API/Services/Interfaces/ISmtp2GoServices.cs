using Avalia.Urdal.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISmtp2GoServices
    {
        Task<List<Smtp2GoMailEmail>> GetEmailStatuses(string eMailId);
    }
}
