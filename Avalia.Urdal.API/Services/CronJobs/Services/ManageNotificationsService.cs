using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.API.Services.CronJobs.Services
{
    public class ManageNotificationsService : IManageNotificationsService
    {
        //private readonly IErrorTrackerService _errorTrackerService;
        //private readonly IDBProcedureRepository _dBProcedureRepository;
        //private readonly ISendNotificationsService _sendNotificationsService;
        //public ManageNotificationsService(IDBProcedureRepository dBProcedureRepository
        //    , IErrorTrackerService errorTrackerService
        //    , ISendNotificationsService sendNotificationsService)
        //{
        //    _errorTrackerService = errorTrackerService;
        //    _dBProcedureRepository = dBProcedureRepository;
        //    _sendNotificationsService = sendNotificationsService;
        //}
        public void SendNotifications()
        {
            //try
            //{
            //    foreach (var item in _dBProcedureRepository.GetNotificationsFromQueue())
            //    {
            //        _sendNotificationsService.SetEmailNotification(item);
                  
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _errorTrackerService.LogError(ex, this.GetType().Name + " at SendNotifications ", ErrorPriority.Severe);
            //    throw;
            //}
        }

        public void SetNotificationsInQueue()
        {
            //try
            //{
            //    _dBProcedureRepository.SetNotificationsInQueue();
            //}
            //catch (Exception ex)
            //{
            //    _errorTrackerService.LogError(ex, this.GetType().Name + " at SetNotificationsInQueue ", ErrorPriority.Severe);
            //    throw;
            //}
        }
    }
}
