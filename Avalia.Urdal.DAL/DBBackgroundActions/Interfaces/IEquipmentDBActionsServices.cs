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
        Task EquipmentPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);
    }
}
