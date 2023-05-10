using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderRentalEquipmentServices
    {
        Task<OrderRentalEquipment> SaveRentalWithRentalProducts(OrderRentalEquipment obj);
        Task<bool> ReCalculateOrderRentalEquipmentPrice(int rentalId);
    }
}
