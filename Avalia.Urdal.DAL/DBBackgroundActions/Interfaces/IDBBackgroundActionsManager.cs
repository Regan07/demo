using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IDBBackgroundActionsManager
    {
        Task ProcessAction<T>(string dbName, string connectionStringId, T obj, char dbOperationType);
        void DoDBAuditLogs<T>(string dbName, string connectionStringId, int userId, T oldObject, T newObject);
    }
}
