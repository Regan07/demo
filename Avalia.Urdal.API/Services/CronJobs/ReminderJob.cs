using Quartz;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs
{
    public class ReminderJob : IJob
    {
        public ReminderJob()
        {
        }
        public Task Execute(IJobExecutionContext context)
        {
            return Task.CompletedTask;
           // throw new System.NotImplementedException();
        }
    }
}
