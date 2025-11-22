using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.IdentityModel.Protocols.WsTrust;

namespace Avalia.Urdal.API.Services
{
    public class CalendarServices : ICalendarServices
    {
        private readonly ISmsServices _smsServices;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;
        private readonly IAdminDBRepository<SharePointCredential> _adminSharepointCredsRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<LeadContact> _leadContactRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IAuthServices _authServices;
        private readonly IMailServices _mailServices;

        public CalendarServices(ISmsServices smsServices,
            IDefaultMailContentServices defaultMailContentServices,
            ISmtpMailboxServices smtpMailboxServices,
            IAuthServices authServices,
            IAdminDBRepository<Tenant> tenantRepository,
            IAdminDBRepository<SharePointCredential> adminSharepointCredsRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<LeadContact> leadContactRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<Lead> leadRepository,
            IMailServices mailServices)
        {
            _smsServices = smsServices;
            _authServices = authServices;
            _defaultMailContentServices = defaultMailContentServices;
            _smtpMailboxServices = smtpMailboxServices;
            _tenantRepository = tenantRepository;
            _adminSharepointCredsRepository = adminSharepointCredsRepository;
            _userRepository = userRepository;
            _customerRepository = customerRepository;
            _leadRepository = leadRepository;
            _contactRepository = contactRepository;
            _leadContactRepository = leadContactRepository;
            _mailServices = mailServices;
        }

        public async Task<AppointmentNotificationView> GetNotificationOfAppointmentContentAndSend(Appointment appointment, string action)
        {
            if (!string.IsNullOrEmpty(appointment.NotificationType))
            {
                var typesToSendNotification = JsonConvert.DeserializeObject<List<string>>(appointment.NotificationType);
                if (typesToSendNotification != null && typesToSendNotification.Any())
                {
                    AppointmentNotificationView notificationView = new AppointmentNotificationView
                    {
                        Appointment = appointment
                    };

                    if (typesToSendNotification.Contains(Constants.APPOINTMENT_NOTIFY_IN_MAIL))
                    {
                        bool notificationWillSendByOutlook = false;

                        // stop the notification sending for valid sharepoint users event
                        var appointmentForUser = await _userRepository.GetById(appointment.AppointmentFor ?? 0);
                        if (appointmentForUser != null && !string.IsNullOrEmpty(appointmentForUser.UserName))
                        {
                            var sharepointCrdsExists = await _adminSharepointCredsRepository.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower().Trim() == appointmentForUser.UserName.ToLower().Trim());
                            if (sharepointCrdsExists != null)
                            {
                                var dbName = _authServices.GetDbName();
                                var tenantObj = await _tenantRepository.GetSingle(x => x.DBName == dbName);
                                if (tenantObj != null && tenantObj.HaveOutlookEventSync == true && (appointmentForUser.DoNotSyncOutlook == false || appointmentForUser.DoNotSyncOutlook == null))
                                {
                                    notificationWillSendByOutlook = true;
                                }
                            }
                        }
                        

                        if (!notificationWillSendByOutlook)
                        {
                            var emailModelObj = await EmailForAppointment(appointment, appointmentForUser, action);
                            notificationView.Attendees = emailModelObj.Attendees;
                            notificationView.Subject = emailModelObj.Subject;
                            notificationView.Body = emailModelObj.Body;
                            if (action == Constants.APPOINTMENT_CREATED || action == Constants.APPOINTMENT_UPDATED)
                            {
                                await SendMail(notificationView);
                            }
                        }
                    }
                    
                    if (typesToSendNotification.Contains(Constants.APPOINTMENT_NOTIFY_IN_SMS))
                    {
                        var smsView = await SmsForAppointment(appointment, action);
                        notificationView.SmsSendModels = smsView.SmsSendModels;

                        if (action == Constants.APPOINTMENT_CREATED || action == Constants.APPOINTMENT_UPDATED)
                        {
                            await SendSms(notificationView);
                        }
                    }
                        
                    return notificationView;
                }
            }

            return null;
        }

        private async Task<AppointmentNotificationView> EmailForAppointment(Appointment appointment, User appointmentForUser, string action)
        {
            AppointmentNotificationView notificationView = new AppointmentNotificationView();
            
            var lang = _authServices.GetSystemLang();
            var mailContent = await _defaultMailContentServices.GetMailContentWithTranslation(
                action,
                lang,
                (int)ModuleIdConstants.APPOINTMENT,
                appointment.Id,
                0);

            var subject = mailContent?.PlaceHoldersReplacedSubject ?? string.Empty;
            var body = mailContent?.PlaceHoldersReplacedContent ?? string.Empty;

            List<string> attendees = new List<string>();

            if (appointmentForUser != null && !string.IsNullOrEmpty(appointmentForUser.Email))
            {
                attendees.Add(appointmentForUser.Email);
            }

            // check if customer/lead added as attendees and add them on the list!
            if (appointment.AddAsAttendee)
            {
                if (appointment.CustomerId != null && appointment.CustomerId > 0)
                {
                    var customerObj = await _customerRepository.GetById((int)appointment.CustomerId);
                    if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                    {
                        attendees.Add(customerObj.Email);
                    }
                }
                else if (appointment.LeadId != null && appointment.LeadId > 0)
                {
                    var leadObj = await _leadRepository.GetById((int)appointment.LeadId);
                    if (leadObj != null && !string.IsNullOrEmpty(leadObj.Email))
                    {
                        attendees.Add(leadObj.Email);
                    }
                }
            }

            if (appointment.AddContactAsAttendee == true)
            {
                try
                {

                    var contactIds = JsonConvert.DeserializeObject<List<int>>(appointment.ContactIds);
                    if (contactIds != null && contactIds.Any())
                    {
                        if (appointment.CustomerId != null && appointment.CustomerId > 0)
                        {
                            var contacts = await _contactRepository.GetMultiple(x => contactIds.Contains(x.Id));
                            if (contacts != null && contacts.Any())
                            {
                                foreach (var contact in contacts)
                                {
                                    if (!string.IsNullOrEmpty(contact.Email))
                                    {
                                        attendees.Add(contact.Email);
                                    }
                                }
                            }
                        }
                        else if (appointment.LeadId != null && appointment.LeadId > 0)
                        {
                            var contacts = await _leadContactRepository.GetMultiple(x => contactIds.Contains(x.Id));
                            if (contacts != null && contacts.Any())
                            {
                                foreach (var contact in contacts)
                                {
                                    if (!string.IsNullOrEmpty(contact.Email))
                                    {
                                        attendees.Add(contact.Email);
                                    }
                                }
                            }
                        }
                    }

                } catch
                {

                }
            }

            if (!string.IsNullOrEmpty(appointment.Responsible))
            {
                try
                {
                    var responsibleUsers = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
                    if (responsibleUsers != null && responsibleUsers.Any())
                    {
                        var participants = await _userRepository.GetMultipleWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>(x => responsibleUsers.Contains(x.Id) && !string.IsNullOrEmpty(x.Email));
                        foreach (var participant in participants)
                        {
                            attendees.Add(participant.Email);
                        }
                    }
                }
                catch
                {

                }
            }

            attendees = attendees.Distinct().ToList();

            notificationView.Attendees = attendees;
            notificationView.Subject = subject;
            notificationView.Body = body;
            return notificationView;
        }

        private async Task SendMail(AppointmentNotificationView notificationView)
        {
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, notificationView.Attendees, null, null, notificationView.Subject, notificationView.Body, null, false, (int)ModuleIdConstants.APPOINTMENT, notificationView.Appointment.Id);
        }

        private async Task<AppointmentNotificationView> SmsForAppointment(Appointment appointment, string action)
        {
            List<string> attendees = new List<string>();

            if (appointment.AppointmentFor != null && appointment.AppointmentFor > 0)
            {
                var appointmentForUser = await _userRepository.GetById(appointment.AppointmentFor ?? 0);
                if (appointmentForUser != null && !string.IsNullOrEmpty(appointmentForUser.Mobile))
                {
                    var dialCode = string.IsNullOrEmpty(appointmentForUser.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : appointmentForUser.Phone_Dialcode;

                    attendees.Add($"{dialCode}{appointmentForUser.Mobile}");
                }
            }

            // check if customer/lead added as attendees and add them on the list!
            if (appointment.AddAsAttendee)
            {
                if (appointment.CustomerId != null && appointment.CustomerId > 0)
                {
                    var customerObj = await _customerRepository.GetById((int)appointment.CustomerId);
                    if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                    {
                        var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;

                        attendees.Add($"{dialCode}{customerObj.Phone}");
                    }
                }
                else if (appointment.LeadId != null && appointment.LeadId > 0)
                {
                    var leadObj = await _leadRepository.GetById((int)appointment.LeadId);
                    if (leadObj != null && !string.IsNullOrEmpty(leadObj.Phone))
                    {
                        var dialCode = string.IsNullOrEmpty(leadObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : leadObj.Phone_Dialcode;

                        attendees.Add($"{dialCode}{leadObj.Phone}");
                    }
                }
            }


            if (appointment.AddContactAsAttendee == true)
            {
                try
                {
                    var contactIds = JsonConvert.DeserializeObject<List<int>>(appointment.ContactIds);
                    if (contactIds != null && contactIds.Any())
                    {
                        if (appointment.CustomerId != null && appointment.CustomerId > 0)
                        {
                            var contacts = await _contactRepository.GetMultiple(x => contactIds.Contains(x.Id));
                            if (contacts != null && contacts.Any())
                            {
                                foreach (var contact in contacts)
                                {
                                    if (!string.IsNullOrEmpty(contact.MobilePhone))
                                    {
                                        var dialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode;

                                        attendees.Add($"{dialCode}{contact.MobilePhone}");
                                    }
                                }
                            }
                        }
                        else if (appointment.LeadId != null && appointment.LeadId > 0)
                        {
                            var contacts = await _leadContactRepository.GetMultiple(x => contactIds.Contains(x.Id));
                            if (contacts != null && contacts.Any())
                            {
                                foreach (var contact in contacts)
                                {
                                    if (!string.IsNullOrEmpty(contact.Email))
                                    {
                                        var dialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode;

                                        attendees.Add($"{dialCode}{contact.MobilePhone}");
                                    }
                                }
                            }
                        }
                    }

                }
                catch
                {

                }
            }

            if (!string.IsNullOrEmpty(appointment.Responsible))
            {
                try
                {
                    var responsibleUsers = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
                    if (responsibleUsers != null && responsibleUsers.Any())
                    {
                        var participants = await _userRepository.GetMultiple(x => responsibleUsers.Contains(x.Id) && !string.IsNullOrEmpty(x.Mobile));
                        foreach (var participant in participants)
                        {
                            var dialCode = string.IsNullOrEmpty(participant.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : participant.Phone_Dialcode;

                            attendees.Add($"{dialCode}{participant.Mobile}");
                        }
                    }
                }
                catch
                {
                }
            }

            var smsList = new List<SmsSendModel>();
            attendees = attendees.Distinct().ToList();

            if (attendees.Any())
            {
                string content = await _defaultMailContentServices.GetSmsBodyContent(new MailContentGetModel() { Action = action, Module = (int)ModuleIdConstants.APPOINTMENT, RecordId = appointment.Id });
                
                if (!string.IsNullOrEmpty(content))
                {
                    var smsModel = new SmsSendModel
                    {
                        PhoneNumbers = attendees,
                        RecordId = appointment.Id,
                        ModuleId = (int)ModuleIdConstants.APPOINTMENT,
                        SmsContent = content
                    };
                    smsList.Add(smsModel);
                }
            }
            AppointmentNotificationView notificationView = new AppointmentNotificationView();
            notificationView.SmsSendModels = smsList;
            return notificationView;
        }

        private async Task SendSms(AppointmentNotificationView notificationView)
        {
            await _smsServices.SendMessage(notificationView.SmsSendModels);
        }
    }
}
