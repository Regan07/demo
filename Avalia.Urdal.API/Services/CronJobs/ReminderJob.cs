//using Avalia.Urdal.API.Services.CronJobs.Services;
//using Quartz;
//using System.Threading.Tasks;

//namespace Avalia.Urdal.API.Services.CronJobs
//{
//    //[DisallowConcurrentExecution]
//    public class ReminderJob : IJob
//    {
//        private readonly IManageNotificationsService _manageNotificationsService;
//        public ReminderJob(IManageNotificationsService manageNotificationsService)
//        {
//            _manageNotificationsService = manageNotificationsService;
//        }
//        public Task Execute(IJobExecutionContext context)
//        {
//           _manageNotificationsService.SetNotificationsInQueue();

//            Task.Factory.StartNew(() => {
//                _manageNotificationsService.SendNotifications();
//            });
//            return Task.CompletedTask;
//           // throw new System.NotImplementedException();
//        }
        
//    }
//}
