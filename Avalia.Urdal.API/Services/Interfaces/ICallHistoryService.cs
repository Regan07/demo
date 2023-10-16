using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICallHistoryService
    {
        Task<bool> UpdateLeadStatusAfter(int leadid, int updatedstatus);
    }
}
