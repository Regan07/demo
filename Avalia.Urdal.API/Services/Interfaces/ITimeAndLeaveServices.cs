using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITimeAndLeaveServices
    {
        Task NotifyOnLeaveApply(Hour hourObj);
    }
}
