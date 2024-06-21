using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBookingOpenServices
    {
        Task<Order> GenerateOrder(IConfiguration configuration, IDBBackgroundActionsManager backgroundActionsManager, string dBName, Booking booking, CustomerBooking customerBooking);
        bool IsBookingOpen(Booking model);
        bool CanRespond(CustomerBooking model);
    }
}   
