using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IFIFOCostCalculationServices
    {
        FIFOStockValue CalculateWeightedAvgCost(List<WarehouseReceivedOrder> list, bool considerReserved, List<OrderOverviewSimplifiedModelForStockListPage> reservedList);
    }
}
