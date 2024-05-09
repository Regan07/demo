using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderRentalEquipmentServices
    {
        Task<OrderRentalEquipment> SaveRentalWithRentalProducts(OrderRentalEquipment obj);
        Task ReCalculateOrderRentalEquipmentPrice(int rentalId);
        Task<bool> DeleteRentalProductAndReCalculateOrderRentalEquipmentPrice(OrderRentalEquipmentProduct orderRentalEquipmentProduct);
        Task DeleteApprovalAndOrderoverviews(OrderRentalEquipment rentalEquipment, bool shouldRecreateApproval);
        Task<List<OrderRentalApprovalList>> OverviewProductsListForRentalApprovalAsync(OrderRentalApprovalListFilterModel filterModel);
        Task<IEnumerable<OrderRentalEquipmentReportResult>> GetReport(OrderRentalEquipmentReportFilter filter);
    }
}
