using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface ITurnoverSummaryDBActionsServices
    {
        Task CreateOrUpdateTurnoverSummary(string dbName, string connectionStringId, int invoiceId);
    }
}
