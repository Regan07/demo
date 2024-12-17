using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IFIFOCostCalculationServices
    {
        FIFOStockValue CalculateWeightedAvgCost(List<WarehouseReceivedOrder> list, bool considerReserved, List<DTO_OrderOverviewSimplifiedModelForStockListPage> reservedList);
    }
}
