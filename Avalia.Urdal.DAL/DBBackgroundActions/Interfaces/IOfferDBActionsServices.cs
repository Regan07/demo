using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IOfferDBActionsServices
    {

        // Insert-only changelog for outbox/self-rescheduling processing
        Task InsertOfferPaginationChangelog(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);

        // Process pending changelogs by calling the stored procedure
        Task ProcessOfferPaginationChangelogs(string connectionStringId, string dbName);

        // Get count of pending (unprocessed) changelogs for OfferPagination
        Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName);

        // Temporary file logger used during debugging/validation
        //void Log(string message);
    }
}
