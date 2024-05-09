using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IReturnProductionServices
    {
        Task<bool> UseProductionProduct(ProductionProductUsage productionProduct, int transactionId);

        Task<ReturnProductionWrapper> ManageReturnAndTakeOutProductAsync(List<ReturnProductionItem> orderItems, ReturnProduction returnProduction,
            ReturnProductionWrapper productionWrapper, int transactionId, int type);
    }
}
