using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IVismaLakksSyncDBActionServices
    {
        Task<bool> SyncOrderLines(string dbName, string connectionStringId, int orderOverviewId);
    }
}
