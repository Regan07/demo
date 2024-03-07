using Avalia.Urdal.BLL.Models;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IOutlookHangfireServices
    {
        Task HandleGraphOutlookWebhookCall(MSGraphWebhookNotification notification);
        Task SyncEventsBetweenTwoDates(string userName, string domain, DateTime startDateTime, DateTime endDateTime);
    }
}
