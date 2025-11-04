using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IEquipmentDBActionsServices
    {
        //Task UpdateEquipmentNextServiceDate_OnOrderUpdate(string dbName, string connectionStringId, int orderId);
        Task UpdateEquipmentLastVisitDate_OnOrderUpdate(string dbName, string connectionStringId, int orderId);
        // Task UpdateEquipmentNextServiceDate_OnOrderEquipmentUpdate(string dbName, string connectionStringId, int equipmentId);
        // Task UpdateEquipmentLastServiceDate_OnOrderEquipmentUpdate(string dbName, string connectionStringId, int equipmentId);
        Task UpdateEquipmentLastVisitDate_OnInspectionUpdate(string dbName, string connectionStringId, int equipmentId);

        // Insert-only changelog for outbox/self-rescheduling processing
        Task InsertEquipmentPaginationChangelog(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);

        // Process pending changelogs by calling the stored procedure
        Task ProcessEquipmentPaginationChangelogs(string connectionStringId, string dbName);

        // Get count of pending (unprocessed) changelogs for EquipmentPagination
        Task<long> GetPendingChangeLogCount(string connectionStringId, string dbName);

        // Temporary file logger used during debugging/validation
       // void Log(string message);
    }
}
