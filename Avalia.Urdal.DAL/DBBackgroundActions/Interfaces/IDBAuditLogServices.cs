using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IDBAuditLogServices
    {
        Task InsertDBAuditLogs<T>(string dbName, string connectionStringId, int userId, int recordId, T oldObj, T newObj);
    }
}
