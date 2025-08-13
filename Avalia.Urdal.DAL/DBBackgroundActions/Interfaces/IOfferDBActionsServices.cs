using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IOfferDBActionsServices
    {
        Task OfferPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName);
    }
}
