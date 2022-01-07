using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs
{ 
    public interface IHostedServiceReminderSytem
    {
        Task DoWork(CancellationToken cancellationToken);
    }

    public class HostedServiceReminderSytem : IHostedServiceReminderSytem
    {

        public HostedServiceReminderSytem()
        {
            
        }

        public async Task DoWork(CancellationToken cancellationToken)
        {
            await Task.Delay(1000 * 10, cancellationToken);
        }
    }
}
