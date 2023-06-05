using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderRentalEquipmentServices
    {
        Task<OrderRentalEquipment> SaveRentalWithRentalProducts(OrderRentalEquipment obj);
        Task<bool> ReCalculateOrderRentalEquipmentPrice(int rentalId);

        Task<List<OrderRentalApprovalList>> OverviewProductsListForRentalApprovalAsync();
    }
}
