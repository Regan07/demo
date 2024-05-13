using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDeviationBackgroundJob
    {
        string constructMailContent(Event newObj, EventType eventType, EventLocation eventLocation, User reportedByObj);
        Task SendReminderFromHangFireAsync(string dbName, int deviationId);
    }
}
