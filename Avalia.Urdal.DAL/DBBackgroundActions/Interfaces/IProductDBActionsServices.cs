using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IProductDBActionsServices
    {

        // Insert-only changelog for outbox/self-rescheduling processing
        Task InsertProductPaginationChangelog(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);

        // Process pending changelogs by calling the stored procedure
        Task ProcessProductPaginationChangelogs(string connectionStringId, string dbName);

        // Get count of pending (unprocessed) changelogs for ProductPagination
        Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName);

        // Temporary file logger used during debugging/validation
        //void Log(string message);
    }
}
