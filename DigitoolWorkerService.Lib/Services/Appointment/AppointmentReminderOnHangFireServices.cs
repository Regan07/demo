//using DigitoolService.Lib.DAL;
//using DigitoolService.Lib.DAL.AdminModels;
//using DigitoolService.Lib.DAL.Models;
//using DigitoolService.Lib.HangfireJobs;
//using DigitoolService.Lib.Helper;
//using DigitoolService.Lib.Model;
//using DigitoolService.Lib.Model.DefaultContent;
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
//    public class AppointmentReminderOnHangFireServices
//    {
//        private AppointmentReminderJob _appointmentReminderHangfire;
//        public AppointmentReminderOnHangFireServices()
//        {
//            _appointmentReminderHangfire = new AppointmentReminderJob();
//        }
//        public void AppointmentReminder(Tenant tenant)
//        {
//            try
//            {
//                DBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(tenant.DBName);
//                DBRepository<User> userRepository = new DBRepository<User>(tenant.DBName);
//                var allAppointments = appointmentRepository.GetMultiple(x => x.StartDate != null && !string.IsNullOrEmpty(x.Reminder));
//                var allUsers = userRepository.GetAll();
//                foreach (var appointment in allAppointments)
//                {
//                    string reminder = appointment.Reminder;
//                    if (!string.IsNullOrEmpty(reminder))
//                    {
//                        bool sendReminder = false;
//                        string appointStartsAt = string.IsNullOrEmpty(appointment.StartAt) ? "00:00" : appointment.StartAt;
//                        string appointmentDate = appointment.StartDate.Value.Date.ToString("dd-MM-yyyy");
//                        DateTime currentDate = (DateTime)CommonHelper.ParseStringToDate($"{DateTime.Now.ToString("dd-MM-yyyy 00:00")}");
//                        var dateTime = DateTime.ParseExact(appointmentDate + " " + appointStartsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);

//                        DateTime subtractedHourDate;
//                        DateTime? reminderDateTime = null;
//                        DateTime appointmentDateObj = DateTime.ParseExact(appointmentDate, "dd-MM-yyyy 00:00", CultureInfo.InvariantCulture);
//                        if (reminder == Constants.APPOINTMENT_REMINDER_ONEHOUR)
//                        {
//                            subtractedHourDate = dateTime.AddHours(-1);
//                            reminderDateTime = (DateTime)CommonHelper.ParseStringToDate($"{subtractedHourDate.ToString("dd-MM-yyyy HH:mm")}");
//                        }
//                        else if (reminder == Constants.APPOINTMENT_REMINDER_THIRTYMINS)
//                        {
//                            subtractedHourDate = dateTime.AddMinutes(-30);
//                            reminderDateTime = (DateTime)CommonHelper.ParseStringToDate($"{subtractedHourDate.ToString("dd-MM-yyyy HH:mm")}");
//                        }

//                        if (currentDate == appointmentDateObj)
//                        {
//                            TimeSpan timeElapsed = currentDate - (DateTime)reminderDateTime;
//                            double totalHoursElapsed = timeElapsed.TotalHours;
//                            sendReminder = !appointment.IsReminderSent && totalHoursElapsed > 0;
//                            string notificationType = appointment.NotificationType;
//                            if (sendReminder && !string.IsNullOrEmpty(notificationType))
//                            {
//                                var typesToSendNotification = JsonConvert.DeserializeObject<List<string>>(notificationType);
//                                if (typesToSendNotification != null)
//                                {
//                                    foreach (var type in typesToSendNotification)
//                                    {
//                                        if (type == Constants.APPOINTMENT_NOTIFY_IN_MAIL)
//                                        {
//                                            Log.Info("Email reminder added to the queue at : " + DateTime.Now + " For the appoinment => " + appointment.Name + " Send reminder at : " + reminderDateTime);
//                                            EmailForAppointment(tenant, appointment, Constants.APPOINTMENT_REMINDER, allUsers, totalHoursElapsed);
//                                        }
//                                        if (type == Constants.APPOINTMENT_NOTIFY_IN_SMS)
//                                        {
//                                            Log.Info("SMS reminder added to the queue at : " + DateTime.Now + " For the appoinment => " + appointment.Name + " Send reminder at : " + reminderDateTime);
//                                            SmsForAppointment(tenant, appointment, Constants.APPOINTMENT_REMINDER, allUsers, totalHoursElapsed);
//                                        }
//                                    }
//                                    appointment.IsReminderSent = true;
//                                    appointmentRepository.Update(appointment);
//                                }
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Log.Error($"AppointmentReminder() method - {ex}");
//            }
//        }

//        public bool EmailForAppointment(Tenant tenant, Appointment appointment, string action, List<User> allUsers, double invokeIn)
//        {
//            DefaultContentServices defaultContent = new DefaultContentServices(tenant);
//            MailContentGetModel mailContentGetModel = new MailContentGetModel();
//            mailContentGetModel.RecordId = appointment.Id;
//            mailContentGetModel.Action = action;
//            mailContentGetModel.Module = 19;
//            var subject = defaultContent.GetMailSubjectContent(mailContentGetModel);
//            var body = defaultContent.GetBodyContent(mailContentGetModel);

//            List<string> attendees = new List<string>();
//            if (!string.IsNullOrEmpty(appointment.Email))
//            {
//                attendees.Add(appointment.Email);
//            }
//            if (!string.IsNullOrEmpty(appointment.Responsible))
//            {
//                var responsibleUsers = new List<int>();
//                responsibleUsers = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
//                if (responsibleUsers != null && responsibleUsers.Count > 0)
//                {
//                    var participants = allUsers.Where(x => responsibleUsers.Contains(x.Id) && !string.IsNullOrEmpty(x.Email));
//                    foreach (var participant in participants)
//                    {
//                        attendees.Add(participant.Email);
//                    }
//                }
//                // Add this to the queue!
//                Hangfire.BackgroundJob.Schedule(() => SendReminderFromHangFire(attendees, subject, body, appointment), TimeSpan.FromHours(invokeIn));
//            }
//            return true;
//        }

//        public bool SmsForAppointment(Tenant tenant, Appointment appointment, string action, List<User> allUsers, double invokeIn)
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

//            DefaultContentServices defaultContent = new DefaultContentServices(tenant);
//            var smsList = new List<SmsSendModel>();
//            string content = defaultContent.GetSmsBodyContent(new MailContentGetModel() { Action = action, Module = 19, RecordId = appointment.Id });
//            if (attendees.Count > 0)
//            {
//                foreach (var mobile in attendees)
//                {
//                    var smsModel = new SmsSendModel();
//                    smsModel.To = mobile;
//                    smsModel.SmsContent = content;
//                    smsList.Add(smsModel);
//                }
//                // Add this to the queue!
//                Hangfire.BackgroundJob.Schedule(() => SendSMSReminderFromHangFire(tenant, smsList, appointment), TimeSpan.FromHours(invokeIn));
//            }
//            return true;
//        }

//        public void SendReminderFromHangFire(List<string> attendees, string subject, string body, Appointment appointment)
//        {
//            var _smtpConfiguration = getSmtpConfiguration();
//            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, attendees, null, null, subject, body, null);
//            Log.Info("Email reminder sent for the appoinment => " + appointment.Name + " Sent at : " + DateTime.Now);
//        }

//        public void SendSMSReminderFromHangFire(Tenant tenant, List<SmsSendModel> smsList, Appointment appointment)
//        {
//            SmsServices smsServices = new SmsServices(tenant);
//            smsServices.SendMessage(smsList);
//            Log.Info("SMS reminder sent for the appoinment => " + appointment.Name + " Sent at : " + DateTime.Now);
//        }

//    }
//}
