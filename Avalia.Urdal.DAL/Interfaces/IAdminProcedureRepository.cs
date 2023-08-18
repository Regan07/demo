using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface IAdminProcedureRepository
    {
        Task<int> UpsertOutlookEventReference(string outlookEventId, int tenantId);
    }
}
