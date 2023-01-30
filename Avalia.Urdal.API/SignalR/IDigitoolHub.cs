using System.Threading.Tasks;

namespace Avalia.Urdal.API.SignalR
{
    public interface IDigitoolHub
    {
        Task SendTaskAssignedNotification(int to_user_id);
        Task ReceiveTaskAssignedNotification(string message);
    }
}
