using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions.Interfaces
{
    public interface IStockTransactionDBActionsServices
    {
        Task AddStockTransaction(string dbName, string connectionStringId, int productId, int receivedOrderId)
    }
}
