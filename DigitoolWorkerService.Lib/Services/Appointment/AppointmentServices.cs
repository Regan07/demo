//using DigitoolService.Lib.DAL;
//using DigitoolService.Lib.DAL.AdminModels;
//using DigitoolService.Lib.DAL.Models;
//using DigitoolService.Lib.DTO;
//using DigitoolService.Lib.Helper;
//using DigitoolService.Lib.Model;
//using DigitoolService.Lib.Model.DefaultContent;
//using DigitoolService.Lib.Services;
//using DigitoolService.Lib.Services.DefaultContent;
//using DigitoolService.Lib.Services.SmsSender;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DigitoolService.Lib
//{
//    public class AppointmentServices
//    {
//        public void AppointmentReminder(Tenant tenant)
//        {
//            try
//            {
//                DBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(tenant.DBName);
//                DBRepository<User> userRepository = new DBRepository<User>(tenant.DBName);
//                var allAppointments = appointmentRepository.GetMultiple(x => x.StartDate != null && !string.IsNullOrEmpty(x.Reminder) && !string.IsNullOrEmpty(x.NotificationType) && !x.IsReminderSent);
//                var allUsers = userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
//                foreach (var appointment in allAppointments)
//                {
//                    var typesToSendNotification = JsonConvert.DeserializeObject<List<string>>(appointment.NotificationType);
//                    if (typesToSendNotification != null && typesToSendNotification.Count > 0)
//                    {
//                        bool sendReminder = false;
//                        string appointStartsAt = string.IsNullOrEmpty(appointment.StartAt) ? "00:00" : appointment.StartAt;
//                        string appointmentDate = appointment.StartDate.Value.Date.ToString("dd-MM-yyyy");
//                        DateTime currentDate = (DateTime)CommonHelper.ParseStringToDate($"{DateTime.Now.ToString("dd-MM-yyyy HH:mm")}");
//                        var dateTime = DateTime.ParseExact(appointmentDate + " " + appointStartsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);

//                        DateTime subtractedHourDate;
//                        DateTime? reminderDateTime = null;
//                        if (appointment.Reminder == Constants.APPOINTMENT_REMINDER_ONEHOUR)
//                        {
//                            subtractedHourDate = dateTime.AddHours(-1);
//                            reminderDateTime = (DateTime)CommonHelper.ParseStringToDate($"{subtractedHourDate.ToString("dd-MM-yyyy HH:mm")}");
//                        }
//                        else if (appointment.Reminder == Constants.APPOINTMENT_REMINDER_THIRTYMINS)
//                        {
//                            subtractedHourDate = dateTime.AddMinutes(-30);
//                            reminderDateTime = (DateTime)CommonHelper.ParseStringToDate($"{subtractedHourDate.ToString("dd-MM-yyyy HH:mm")}");
//                        }

//                        sendReminder = (reminderDateTime != null && currentDate >= reminderDateTime);
//                        if (sendReminder)
//                        {
//                            if (typesToSendNotification.Contains(Constants.APPOINTMENT_NOTIFY_IN_MAIL))
//                            {
//                                EmailForAppointment(tenant, appointment, Constants.APPOINTMENT_REMINDER, allUsers);
//                                Log.Error($"Appoinment: Email notification SENT");
//                            }

//                            if (typesToSendNotification.Contains(Constants.APPOINTMENT_NOTIFY_IN_SMS))
//                            {
//                                SmsForAppointment(tenant, appointment, Constants.APPOINTMENT_REMINDER, allUsers);
//                                Log.Error($"Appoinment: SMS notification SENT");
//                            }
                            
//                            appointment.IsReminderSent = true;
//                            appointmentRepository.Update(appointment);
//                        }
//                    }
//                }
//            } catch (Exception ex)
//            {
//                Log.Error($"AppointmentReminder() - {ex.ToString()}");
//            }
//        }

//        public bool EmailForAppointment(Tenant tenant, Appointment appointment, string action, IEnumerable<DTO_UserSimplifiedModel> allUsers)
//        {
//            List<string> attendees = new List<string>();
//            if (!string.IsNullOrEmpty(appointment.Email))
//            {
//                attendees.Add(appointment.Email);
//            }
//            if (!string.IsNullOrEmpty(appointment.Responsible))
//            {
//                var responsibleUserIds = new List<int>();
//                responsibleUserIds = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
//                if (responsibleUserIds != null && responsibleUserIds.Count > 0)
//                {
//                    var responsibleUsers = allUsers.Where(x => responsibleUserIds.Contains(x.Id) && !string.IsNullOrEmpty(x.Email));
//                    foreach (var responsibleUser in responsibleUsers)
//                    {
//                        attendees.Add(responsibleUser.Email);
//                    }
//                }
//            }

//            if (attendees.Count > 0)
//            {
//                SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(tenant.DBName);
//                var _smtpConfiguration = smtpMailboxServices.GetSmtpConfiguration();

//                DefaultContentServices defaultContent = new DefaultContentServices(tenant);

//                MailContentGetModel mailContentGetModel = new MailContentGetModel();
//                mailContentGetModel.RecordId = appointment.Id;
//                mailContentGetModel.Action = action;
//                mailContentGetModel.Module = 19;
//                var subject = defaultContent.GetMailSubjectContent(mailContentGetModel);
//                var body = defaultContent.GetBodyContent(mailContentGetModel);

//                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, attendees, null, null, subject, body, null);
//            }

//            return true;
//        }

//        public bool SmsForAppointment(Tenant tenant, Appointment appointment, string action, IEnumerable<DTO_UserSimplifiedModel> allUsers)
//        {
//            List<string> attendees = new List<string>();
//            if (!string.IsNullOrEmpty(appointment.MobileNumber))
//            {
//                attendees.Add(appointment.MobileNumber);
//            }
//            if (!string.IsNullOrEmpty(appointment.Responsible))
//            {
//                var responsibleUsers = new List<int>();
//                responsibleUsers = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
//                if (responsibleUsers != null && responsibleUsers.Count > 0)
//                {
//                    var participants = allUsers.Where(x => responsibleUsers.Contains(x.Id) && !string.IsNullOrEmpty(x.Mobile));
//                    foreach (var participant in participants)
//                    {
//                        attendees.Add(participant.Mobile);
//                    }
//                }
//            }

//            if (attendees.Count > 0)
//            {
//                SmsServices smsServices = new SmsServices(tenant);
//                DefaultContentServices defaultContent = new DefaultContentServices(tenant);
//                var smsList = new List<SmsSendModel>();
//                string content = defaultContent.GetSmsBodyContent(new MailContentGetModel() { Action = action, Module = 19, RecordId = appointment.Id });
                
//                foreach (var mobile in attendees)
//                {
//                    var smsModel = new SmsSendModel();
//                    smsModel.To = mobile;
//                    smsModel.SmsContent = content;
//                    smsList.Add(smsModel);
//                }

//                smsServices.SendMessage(smsList);
//            }

//            return true;
//        }
//    }
//}
