using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class TimeAndLeaveServices : ITimeAndLeaveServices
    {

        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Translation> _translationsRepository;
        private readonly IDBRepository<AbsenceType> _absencesRepository;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IMailServices _mailServices;
        private readonly IMailHistoryTrackingServices _mailHistorTrackingServices;

        public TimeAndLeaveServices(IDBRepository<User> usersRepository,
            IDBRepository<Translation> translationsRepository,
            IDBRepository<AbsenceType> absencesRepository,
            ISmtpMailboxServices smtpMailboxServices,
            IMailServices mailServices,
            IMailHistoryTrackingServices mailHistorTrackingServices)
        {
            _usersRepository = usersRepository;
            _translationsRepository = translationsRepository;
            _absencesRepository = absencesRepository;
            _smtpMailboxServices = smtpMailboxServices;
            _mailServices = mailServices;
            _mailHistorTrackingServices = mailHistorTrackingServices;
        }

        public async Task NotifyOnLeaveApply(Hour hourObj)
        {
            var userObj = await _usersRepository.GetById(hourObj.User_Id ?? 0);
            var hrEmails = await getHrResponsibleEmails(userObj);
            if (hrEmails != null && hrEmails.Count > 0)
            {
                string subject = "";

                var subjectTranslation = await _translationsRepository.GetSingle(x => x.SectionKey != null && x.Key != null && x.SectionKey == "timer" && x.Key == "leavenotificationsubject");
                if (subjectTranslation != null)
                {
                    subject = subjectTranslation.No_Value;
                }

                string body = string.Empty;

                var bodyTranslation = await _translationsRepository.GetSingle(x => x.SectionKey != null && x.Key != null && x.SectionKey == "timer" && x.Key == "leavenotificationbody");
                if (bodyTranslation != null)
                {
                    body = bodyTranslation.No_Value;
                }
                string userName = string.Empty;
                string startDate = string.Empty;
                string endDate = string.Empty;
                string type = string.Empty;
                if (userObj != null)
                {
                    userName = userObj.Name;
                }
                if (hourObj.Start_Date != null)
                {
                    startDate = hourObj.Start_Date.Value.ToString("dd.MM.yyyy");
                }
                if (hourObj.End_Date != null)
                {
                    endDate = hourObj.End_Date.Value.ToString("dd.MM.yyyy");
                }
                if (hourObj.AbsenceType_Id != null)
                {
                    var absenceTypeObj = await _absencesRepository.GetSingle(x => x.Id == hourObj.AbsenceType_Id);
                    if (absenceTypeObj != null)
                    {
                        type = absenceTypeObj.Name;
                    }
                }

                body = string.Format(body, userName, startDate, endDate, type, hourObj.Comments ?? string.Empty);
                var smtpConfig = await _smtpMailboxServices.GetSmtpConfiguration();
                var mailId = await _mailServices.SendMail(smtpConfig, smtpConfig.From, hrEmails, null, null, subject, body, null);

                //log the mail sent history
                await _mailHistorTrackingServices.LogTracking((int)ModuleIdConstants.HOUR, hourObj.Id, smtpConfig.From, hrEmails, null, null, subject, body, mailId, 0);
            }
        }

        private async Task<List<string>> getHrResponsibleEmails(User userObj)
        {
            List<string> hrEmails = new List<string>();
            if (userObj != null && !string.IsNullOrEmpty(userObj.HR_ResponsibleIds))
            {
                var userIds = JsonConvert.DeserializeObject<List<int>>(userObj.HR_ResponsibleIds);
                if (userIds != null && userIds.Count > 0)
                {
                    // HR responsible users must be active users
                    var users = await _usersRepository.GetMultipleWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>(x => userIds.Contains(x.Id) && x.Is_Active == true);
                    foreach (var hrUserObj in users)
                    {
                        if (!string.IsNullOrEmpty(hrUserObj.Email))
                        {
                            hrEmails.Add(hrUserObj.Email);
                        }
                    }
                }

            }
            return hrEmails;
        }
    }
}
