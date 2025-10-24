using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IOrderDBActionsServices
    {
        Task UpdateProjectStatusWhenOrderStatusIsUpdated(string dbName, string connectionStringId, int orderId);

        // Task UpdateUnInvoicedRowsCountWhenOrderOverviewModified(string dbName, string connectionStringId, int orderId);

        Task UpdateWRepOrderTotals(string dbName, string connectionStringId, int orderId);

        Task OrderPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);

        Task OrderPaginate_BatchInsertAndUpdate(List<(int recordId, string tableName, char operationType)> changes, string connectionStringId, string dbName);

        // New self-rescheduling approach methods
        Task InsertOrderPaginationChangelog(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);

        Task ProcessOrderPaginationChangelogs(string connectionStringId, string dbName);

        Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName);
    }
}
