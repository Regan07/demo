using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.ReminderDAL;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs.Services
{
    public class ManageNotificationsService : IManageNotificationsService
    {
        private readonly IReminderProcedureRepository _dBProcedureRepository;
        private readonly ISendNotificationsService _sendNotificationsService;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        public ManageNotificationsService(
            ISmtpConfiguration smtpConfiguration,
            IConfiguration configuration, string dbName)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _dBProcedureRepository = new ReminderProcedureRepository(_configuration, dbName);
            _sendNotificationsService = new SendNotificationsService(_configuration, _smtpConfiguration, dbName);
        }
        public async Task SendNotifications()
        {
            var _data = await _dBProcedureRepository.GetNotificationsFromQueue();

            string _ids = string.Empty;
            foreach (var item in _data)
            {
                _ids += item.Id.ToString() + ",";
            }
            if (_ids.Length > 0)
            {
                await _dBProcedureRepository.UpdateNotificationsStatus_InBulk(_ids);
            }

            foreach (var item in _data)
            {
                await _sendNotificationsService.SetEmailNotification(item);

            }
        }

        public async Task SetNotificationsInQueue()
        {
            await _dBProcedureRepository.SetNotificationsInQueue();
        }
    }
}
