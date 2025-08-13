using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IOfferDBActionsServices
    {
        Task OfferPaginate_InsertChangeLogAndTriggerUpdateProcedure(int offerId, string tableName, char dbOperationType, string connectionStringId, string dbName);
        Task UpdateOfferPaginationView(string dbName, string connectionStringId, string updateType = "full");
    }
}
