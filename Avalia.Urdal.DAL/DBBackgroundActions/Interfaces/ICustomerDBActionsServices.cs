using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface ICustomerDBActionsServices
    {
        Task CustomerPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);
        
        /// <summary>
        /// Self-rescheduling outbox pattern methods for CustomerPagination view updates
        /// </summary>
        Task InsertCustomerPaginationChangelog(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);
        Task ProcessCustomerPaginationChangelogs(string connectionStringId, string dbName);
        Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName);
    }
}
