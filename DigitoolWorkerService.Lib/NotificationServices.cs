using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using Newtonsoft.Json;
using DigitoolService.Lib.Services;
using DigitoolService.Lib.DTO;
using DigitoolService.Lib.Services.SmsSender;
using DigitoolWorkerService.Lib.Interface;
using Microsoft.Extensions.Configuration;

namespace DigitoolService.Lib
{
    public class NotificationServices : INotificationServices
    {
        private readonly IConfiguration _configuration;
        public NotificationServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendSmsToOrderCustomer(Tenant tenant, DateTime currentTime)
        {
            try
            {
                DBRepository<ClickSendConfiguration> clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(_configuration, tenant);
                bool hasClickSendConfig = false;
                var clickSendConfiguration = clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
                if (clickSendConfiguration != null && !string.IsNullOrEmpty(clickSendConfiguration.UserName) && !string.IsNullOrEmpty(clickSendConfiguration.Password))
                {
                    hasClickSendConfig = true;
                }
                DBRepository<SmsSetting> smsSettingRepo = new DBRepository<SmsSetting>(_configuration, tenant);
                var allSmsSettings = smsSettingRepo.GetMultiple(x => x.IsActive == true);
                if (allSmsSettings.Count > 0)
                {

                    DBRepository<AutomatedSmsEntry> automatedSmsEntryRepository = new DBRepository<AutomatedSmsEntry>(_configuration, tenant);
                    DBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, tenant);

                    var orderTyesFromSmsSettings = allSmsSettings.Select(x => x.OrderType ?? 0).ToList();
                    var allOrders = orderRepo.GetMultiple(x => x.Type_Id != null && orderTyesFromSmsSettings.Contains(x.Type_Id ?? 0)
                                                                    && x.StartDate != null && x.StartDate.Value >= DateTime.Now
                                                                    && x.Created_On != null && x.Created_On.Value < new DateTime(2025, 05, 06)
                                                                    && x.Updated_On != null && x.Updated_On.Value < new DateTime(2025, 05, 06)
                                                                //added this condition to filter those orders created before this date, since we have now moved this process under hangfire
                                                                );
                    
                    var newAutomatedSmsEntries = new List<AutomatedSmsEntry>();

                    currentTime = (DateTime)CommonHelper.ParseStringToDate($"{currentTime.ToString("yyyy-MM-ddTHH:mm")}:00");
                    if (allOrders.Any())
                    {
                        var smsToSend = new List<SmsSendModel>();
                        var mails = new List<SendMail>();

                        DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, tenant);
                        DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
                        DBRepository<SmsSentTrack> smsSentTrackRepository = new DBRepository<SmsSentTrack>(_configuration, tenant);
                        
                        SmsServices smsServices = new SmsServices(_configuration, tenant);
                        SharePointFolderServices sharePointFolderServices = new SharePointFolderServices(_configuration, tenant);

                        Log.Info($"In {tenant.Name} tenant, {allOrders.Count} orders found to send to notification");
                        foreach (var order in allOrders)
                        {
                            foreach (var setting in allSmsSettings)
                            {
                                var settingOrderStatusIds = new List<int>();
                                if (!string.IsNullOrEmpty(setting.OrderStatusIds))
                                {
                                    try
                                    {
                                        settingOrderStatusIds = JsonConvert.DeserializeObject<List<int>>(setting.OrderStatusIds);
                                    } catch
                                    {
                                        settingOrderStatusIds = new List<int>();
                                    }
                                }

                                if ((settingOrderStatusIds.Count == 0 || (order.Status != null && order.Status > 0 && settingOrderStatusIds.Contains(order.Status ?? 0)))
                                        && order.Type_Id == setting.OrderType)
                                {
                                    if (string.IsNullOrEmpty(order.StartAt)) order.StartAt = "00:00";
                                    var orderDateWithTime = (DateTime)CommonHelper.ParseStringToDate($"{order.StartDate.Value.ToString("yyyy-MM-dd")}T{order.StartAt}:00");

                                    var orderNotifyTime = getNotifyTimeFromValidOrderToNotfy(setting, currentTime, orderDateWithTime);

                                    Log.Info($"order notification : order id - {order.Id}, current time - {currentTime}, lastNotificationSentAt - {setting.LastNotificationSendAt}, orderTime - {orderDateWithTime}, orderNotifyTIme =- {orderNotifyTime}");

                                    if (orderNotifyTime != null)
                                    {
                                        var isAutomatedSmsEntryExists = automatedSmsEntryRepository.GetSingle(x => x.OrderId != null && x.OrderId == order.Id && x.NotifiedTime != null && x.NotifiedTime == orderNotifyTime
                                                && x.SmsSettingId != null && x.SmsSettingId == setting.Id);
                                        if (isAutomatedSmsEntryExists == null)
                                        {
                                            var phone = string.Empty;
                                            var email = string.Empty;
                                            
                                            if (!string.IsNullOrEmpty(order.CustomerPhone))
                                            {
                                                var dialCode = string.IsNullOrEmpty(order.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : order.CustomerPhone_Dialcode;
                                                phone = $"{dialCode}{order.CustomerPhone}";
                                            }

                                            if (!string.IsNullOrEmpty(order.CustomerEmail))
                                            {
                                                email = order.CustomerEmail;
                                            }

                                            // if phone or email not exist on order, then get from the order respective customer
                                            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email))
                                            {
                                                var orderCustomer = customerRepo.GetById(order.CustomerId);
                                                if (string.IsNullOrEmpty(phone))
                                                {
                                                    if (orderCustomer != null && !string.IsNullOrEmpty(orderCustomer.Phone))
                                                    {
                                                        var dialCode = string.IsNullOrEmpty(orderCustomer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : orderCustomer.Phone_Dialcode;
                                                        phone = $"{dialCode}{orderCustomer.Phone}";
                                                    }
                                                }

                                                if (string.IsNullOrEmpty(email))
                                                {
                                                    email = order.CustomerEmail;
                                                }
                                            }

                                            if (!string.IsNullOrEmpty(phone) || !string.IsNullOrEmpty(email))
                                            {
                                                string body = setting.SmsContent;
                                                string subject = setting.MailSubject;
                                                if (string.IsNullOrEmpty(body)) body = string.Empty;
                                                if (string.IsNullOrEmpty(subject)) subject = string.Empty;

                                                var moduleFieldValues = sharePointFolderServices.GetSharepointModuleFieldValues(1, order.Id, new Dictionary<string, string>());
                                                foreach (var item in moduleFieldValues)
                                                {
                                                    body = body.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                    subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                }

                                                if (string.IsNullOrEmpty(setting.NotifyBy)) setting.NotifyBy = Constants.SMS_SETTING_NOTIFY_BY_SMS;

                                                bool addNewAutomatedEntry = false;

                                                if (hasClickSendConfig && !string.IsNullOrEmpty(phone) && 
                                                    (setting.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS || setting.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL))
                                                {
                                                    SmsSendModel smsSendModel = new SmsSendModel()
                                                    {
                                                        To = phone,
                                                        SmsContent = body,
                                                        ModuleId = (int)ModuleIdConstants.ORDER,
                                                        RecordId = order.Id
                                                    };
                                                    smsToSend.Add(smsSendModel);

                                                    addNewAutomatedEntry = true;
                                                }

                                                if (!string.IsNullOrEmpty(email) && (setting.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_EMAIL || setting.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL))
                                                {
                                                    var composeMail = new SendMail();
                                                    composeMail.Body = body;
                                                    composeMail.To = email;
                                                    composeMail.Subject = subject;
                                                    mails.Add(composeMail);

                                                    addNewAutomatedEntry = true;
                                                }

                                                if (addNewAutomatedEntry)
                                                {
                                                    newAutomatedSmsEntries.Add(new AutomatedSmsEntry() { OrderId = order.Id, NotifiedTime = orderNotifyTime, SmsSettingId = setting.Id });
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                        }

                        if (smsToSend.Any())
                        {
                            smsServices.SendMessage(smsToSend);
                        }

                        // send emails
                        if (mails.Any())
                        {
                            SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_configuration);
                            var smtpConfig = smtpMailboxServices.GetSmtpConfiguration(tenant);

                            foreach (var mail in mails)
                            {
                                MailSender.SendMailAsync(smtpConfig, smtpConfig.From, new List<string>() { mail.To }, null, null, mail.Subject, mail.Body, new List<AttachmentModel>());
                            }
                        }
                    }

                    foreach (var setting in allSmsSettings)
                    {
                        if (string.IsNullOrEmpty(setting.NotifyBy)) setting.NotifyBy = Constants.SMS_SETTING_NOTIFY_BY_SMS;
                        setting.LastNotificationSendAt = currentTime;
                        smsSettingRepo.Update(setting);
                    }

                    if (newAutomatedSmsEntries.Any())
                    {
                        automatedSmsEntryRepository.AddMultiple(newAutomatedSmsEntries);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("SendNotification() : " + ex.ToString());
            }
        }

        public void SendNextVisitRemider(Tenant tenant, DateTime currentTime)
        {
            //try
            //{
            //    DBRepository<ClickSendConfiguration> clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(tenant.DBName);
            //    var clickSendConfiguration = clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
            //    if (clickSendConfiguration != null && !string.IsNullOrEmpty(clickSendConfiguration.UserName) && !string.IsNullOrEmpty(clickSendConfiguration.Password))
            //    {
            //        DBRepository<Equipment> equipmentRepo = new DBRepository<Equipment>(tenant.DBName);
            //        var allEquipments = equipmentRepo.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithServiceInterval>();
            //        Log.Info($"NextVisit Remider Sms Sending for the tenant :" + tenant.Name);
            //        if (allEquipments.Any())
            //        {
            //            DBRepository<Order> orderRepo = new DBRepository<Order>(tenant.DBName);
            //            DBRepository<OrderEquipment> orderEquipmentRepository = new DBRepository<OrderEquipment>(tenant.DBName);
            //            DBRepository<OrderType> orderTypeRepository = new DBRepository<OrderType>(tenant.DBName);
            //            DBRepository<SmsSentTrack> smsSentTrackRepository = new DBRepository<SmsSentTrack>(tenant.DBName);
            //            DBRepository<AutomatedSmsEntry> automatedSmsEntryRepository = new DBRepository<AutomatedSmsEntry>(tenant.DBName);
            //            SmsServices smsServices = new SmsServices(tenant.DBName);

            //            var allOrders = orderRepo.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithCustomerInfo>(x => x.StartDate != null && x.Type_Id != null);
            //            var allOrdersTypes = orderTypeRepository.GetMultiple(x => x.IsServiceType == true);

            //            var serviceOrderTypeIds = allOrdersTypes.Select(x => x.Id).ToList();

            //            var allOrderEquipments = orderEquipmentRepository.GetAll();
            //            var allAutomatedSmsEntries = automatedSmsEntryRepository.GetAll();
                        
            //            var smsToSend = new List<SmsSendModel>();
            //            var newAutomatedSmsEntries = new List<AutomatedSmsEntry>();

            //            foreach (var equipment in allEquipments)
            //            {
            //                var validOrdersForLastVisit = new List<DTO_OrderSimplifiedModelWithCustomerInfo>();
            //                var validOrdersForNextVisit = new List<DTO_OrderSimplifiedModelWithCustomerInfo>();
            //                string phoneNumber = string.Empty;
            //                DateTime? Last_Visit = null;
            //                DateTime? Next_Visit = null;

            //                var currentOrderEquipments = allOrderEquipments.Where(x => x.Equipment_Id == equipment.Id).ToList();
            //                if (currentOrderEquipments != null && currentOrderEquipments.Count > 0)
            //                {
            //                    var currentEquipmentOrderIds = currentOrderEquipments.Select(x => x.Order_Id).ToList();
            //                    var currentEquipmentOrders = allOrders.FindAll(x => currentEquipmentOrderIds.Contains(x.Id));
            //                    foreach (var order in currentEquipmentOrders)
            //                    {
            //                        if (serviceOrderTypeIds.Contains(order.Type_Id ?? 0))
            //                        {
            //                            if (order.Status == 3 || order.Status == 4 || order.Status == 5)
            //                            {
            //                                validOrdersForLastVisit.Add(order);
            //                            }

            //                            if (order.Status != 3 && order.Status != 4 && order.Status != 5)
            //                            {
            //                                validOrdersForNextVisit.Add(order);
            //                            }
            //                        }
            //                    }
            //                }

            //                if (validOrdersForLastVisit.Count > 0)
            //                {
            //                    var lastVisitOrderObj = validOrdersForLastVisit.OrderByDescending(x => x.StartDate).FirstOrDefault();
            //                    if (lastVisitOrderObj != null && !string.IsNullOrEmpty(lastVisitOrderObj.CustomerPhone))
            //                    {
            //                        Last_Visit = lastVisitOrderObj.StartDate;
            //                        var dialCode = string.IsNullOrEmpty(lastVisitOrderObj.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : lastVisitOrderObj.CustomerPhone_Dialcode;
            //                        phoneNumber = $"{dialCode}{lastVisitOrderObj.CustomerPhone}";
            //                    }

            //                }

            //                if (validOrdersForNextVisit.Count > 0)
            //                {
            //                    var nextVisitOrderObj = validOrdersForNextVisit.OrderBy(x => x.StartDate).FirstOrDefault();
            //                    if (nextVisitOrderObj != null && !string.IsNullOrEmpty(nextVisitOrderObj.CustomerPhone))
            //                    {
            //                        Next_Visit = nextVisitOrderObj.StartDate;
            //                        var dialCode = string.IsNullOrEmpty(nextVisitOrderObj.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : nextVisitOrderObj.CustomerPhone_Dialcode;
            //                        phoneNumber = $"{dialCode}{nextVisitOrderObj.CustomerPhone}";
            //                    }
            //                }

            //                Last_Visit = Last_Visit == null ? equipment.LastService : Last_Visit;

            //                if (Next_Visit == null && Last_Visit != null)
            //                {
            //                    Next_Visit = Last_Visit.Value.AddMonths(equipment.ServiceInterval ?? 0);
            //                }

            //                if (!string.IsNullOrEmpty(phoneNumber) && Next_Visit != null)
            //                {
            //                    DateTime notifiyTime = Next_Visit.Value.Date;

            //                    if (notifiyTime <= currentTime.Date.AddDays(7) && notifiyTime >= currentTime.Date)
            //                    {
            //                        var isAutomatedSmsEntryExists = allAutomatedSmsEntries.FirstOrDefault(x => x.EquipmentId != null && x.EquipmentId == equipment.Id
            //                                                                                                && x.NotifiedTime != null && x.NotifiedTime == notifiyTime);
            //                        if (isAutomatedSmsEntryExists == null)
            //                        {
            //                            SmsSendModel smsSendModel = new SmsSendModel() {
            //                                To = phoneNumber,
            //                                SmsContent = $"Hei, neste service er satt opp til {notifiyTime.ToString("dd.MM.yyyy")}. Ønsker du at vi skal booke deg inn?",
            //                                ModuleId = (int)ModuleIdConstants.EQUIPMENT,
            //                                RecordId = equipment.Id
            //                            };

            //                            smsToSend.Add(smsSendModel);

            //                            newAutomatedSmsEntries.Add(new AutomatedSmsEntry() { EquipmentId = equipment.Id, NotifiedTime = notifiyTime });
            //                        }

            //                    }
            //                }
            //            }

            //            if (smsToSend.Any())
            //            {
            //                smsServices.SendMessage(smsToSend);
            //            }

            //            if (newAutomatedSmsEntries.Any())
            //            {
            //                automatedSmsEntryRepository.AddMultiple(newAutomatedSmsEntries);
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Log.Error("SendNextVisitRemider() - " + ex.ToString());
            //}
        }

        public void SendBudgetExceededAlert(Tenant tenant, DateTime currentTime)
        {
            try
            {
                DBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, tenant);
                var systemConfig = systemConfigRepo.GetSingle(x => x.Id > 0);
                if (systemConfig == null) systemConfig = new SystemConfiguration();
                if (systemConfig.BudgetExceed_Notification_SentAt == null) systemConfig.BudgetExceed_Notification_SentAt = DateTime.Now.Date.AddDays(-1); // setting a yesterday date
                if (systemConfig.BudgetExceed_Notification_SentAt < currentTime.Date)
                {
                    Log.Info("Budget Exceed Alert Service Started for the tenant: " + tenant.Name);

                    DBRepository<Project> projectRepo = new DBRepository<Project>(_configuration, tenant);
                    DBRepository<Order> orderRepo = new DBRepository<Order>(    _configuration, tenant);
                    DBRepository<Hour> hoursRepo = new DBRepository<Hour>(_configuration, tenant);
                    DBRepository<User> usersRepo = new DBRepository<User>(_configuration, tenant);
                    DBRepository<OrderOverview> orderOverviewRepo = new DBRepository<OrderOverview>(_configuration, tenant);

                    var allProjects = projectRepo.GetMultiple(x => x.ProjectLead_Id != null && x.ProjectLead_Id > 0 && (x.NotifyWhenHoursReach || x.NotifyWhenSumReach));
                    var allOrders = orderRepo.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithEstimationProps>(x => x.ProjectLead_Id != null && x.ProjectLead_Id > 0 && (x.NotifyWhenHoursReach || x.NotifyWhenSumReach));
                    var allHours = hoursRepo.GetAllWithProjection<HourSimplifiedModel>();
                    var allOrderOverViews = orderOverviewRepo.GetAllWithProjection<DTO_OrderOverviewSimplifiedModelWithExcludedProps>();
                    var allUsers = usersRepo.GetAllWithProjection<DTO_UserSimplifiedModel>();
                    
                    SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_configuration);
                    var smtpConfig = smtpMailboxServices.GetSmtpConfiguration(tenant);

                    if (allOrders.Count > 0)
                    {
                        var budgetExceededOrders = new List<DTO_OrderSimplifiedModelWithEstimationProps>();
                        foreach (var order in allOrders)
                        {
                            decimal orderHoursSum = 0;
                            decimal orderSaleSum = 0;

                            bool budgetExceeded = false;
                            if (order.NotifyWhenHoursReach && order.HoursNotifyPercentage != null && order.HoursNotifyPercentage > 0 && order.HoursEstimation != null && order.HoursEstimation > 0)
                            {
                                var orderHours = allHours.Where(x => x.Order_Id == order.Id);
                                if (orderHours.Count() > 0)
                                {
                                    orderHoursSum = orderHours.Sum(x => (decimal)(x.To_Invoice ?? 0));
                                }

                                if (isReachedEstimationNotifyPercentage(orderHoursSum, (decimal)(order.HoursEstimation ?? 0), order.HoursNotifyPercentage ?? 0))
                                {
                                    budgetExceeded = true;
                                }
                            }

                            if (order.NotifyWhenSumReach && order.SumNotifyPercentage != null && order.SumNotifyPercentage > 0 && order.SumEstimation != null && order.SumEstimation > 0)
                            {
                                var orderOverviews = allOrderOverViews.Where(x => x.Order_Id == order.Id && x.Is_Excluded != true && x.Is_Excluded_From_Invoice != true);
                                if (orderOverviews.Count() > 0)
                                {
                                    orderSaleSum = orderOverviews.Sum(x => x.Sum_Ex_Vat ?? 0);
                                }

                                if (isReachedEstimationNotifyPercentage(orderSaleSum, (decimal)(order.SumEstimation ?? 0), order.SumNotifyPercentage ?? 0))
                                {
                                    budgetExceeded = true;
                                }
                            }

                            if (budgetExceeded)
                            {
                                budgetExceededOrders.Add(order);
                            }
                        }
                        if (budgetExceededOrders.Count > 0)
                        {
                            var groupyByProjectLeaders = budgetExceededOrders.GroupBy(x => x.ProjectLead_Id);
                            foreach (var leaderId in groupyByProjectLeaders)
                            {
                                var projectLeaderObj = allUsers.FirstOrDefault(x => x.Id == leaderId.Key);
                                if (projectLeaderObj != null && !string.IsNullOrEmpty(projectLeaderObj.Email))
                                {
                                    var projectLeadExceededOrders = leaderId.ToList();
                                    if (projectLeadExceededOrders.Count > 0)
                                    {
                                        string body = constructBudgetAlertMailSubejct(projectLeadExceededOrders, projectLeaderObj, null, false);
                                        string subject = $"Ordre: Estimat overskredet";
                                        MailSender.SendMailAsync(smtpConfig, smtpConfig.From, new List<string>() { projectLeaderObj.Email }, null, null, subject, body, new List<AttachmentModel>());
                                    }
                                }
                            }
                        }
                    }

                    if (allProjects.Count > 0)
                    {
                        var budgetExceededProjects = new List<Project>();
                        foreach (var project in allProjects)
                        {
                            var projectOrders = allOrders.FindAll(x => x.Project_Id == project.Id);
                            if (projectOrders.Count > 0)
                            {
                                bool budgetExceeded = false;
                                decimal projectHoursSum = 0;
                                decimal projectSaleSum = 0;
                                foreach (var order in projectOrders)
                                {
                                    var orderHours = allHours.Where(x => x.Order_Id == order.Id);
                                    if (orderHours.Count() > 0)
                                    {
                                        projectHoursSum += orderHours.Sum(x => (decimal)(x.To_Invoice ?? 0));
                                    }
                                    
                                    var orderOverviews = allOrderOverViews.Where(x => x.Order_Id == order.Id && x.Is_Excluded != true && x.Is_Excluded_From_Invoice != true);
                                    if (orderOverviews.Count() > 0)
                                    {
                                        projectSaleSum += orderOverviews.Sum(x => x.Sum_Ex_Vat ?? 0);
                                    }
                                }

                                if (project.NotifyWhenHoursReach && project.HoursEstimation != null && project.HoursEstimation > 0 && project.HoursNotifyPercentage != null && project.HoursNotifyPercentage > 0
                                    && isReachedEstimationNotifyPercentage(projectHoursSum, (decimal)(project.HoursEstimation ?? 0), project.HoursNotifyPercentage ?? 0))
                                {
                                    budgetExceeded = true;
                                }

                                if (project.NotifyWhenSumReach && project.SumEstimation != null && project.SumEstimation > 0 && project.SumNotifyPercentage != null && project.SumNotifyPercentage > 0
                                    && isReachedEstimationNotifyPercentage(projectSaleSum, (decimal)(project.SumEstimation ?? 0), project.SumNotifyPercentage ?? 0))
                                {
                                    budgetExceeded = true;
                                }

                                if (budgetExceeded)
                                {
                                    budgetExceededProjects.Add(project);
                                }
                            }
                            if (budgetExceededProjects.Count > 0)
                            {
                                var groupyByProjectLeaders = budgetExceededProjects.GroupBy(x => x.ProjectLead_Id);
                                foreach (var leaderId in groupyByProjectLeaders)
                                {
                                    var projectLeaderObj = allUsers.FirstOrDefault(x => x.Id == leaderId.Key);
                                    if (projectLeaderObj != null && !string.IsNullOrEmpty(projectLeaderObj.Email))
                                    {
                                        var projectLeadExceededOrders = leaderId.ToList();
                                        if (projectLeadExceededOrders.Count > 0)
                                        {
                                            string body = constructBudgetAlertMailSubejct(null, projectLeaderObj, budgetExceededProjects, true);
                                            string subject = $"Prosjekt: Estimat overskredet";
                                            MailSender.SendMailAsync(smtpConfig, smtpConfig.From, new List<string>() { projectLeaderObj.Email }, null, null, subject, body, new List<AttachmentModel>());
                                        }
                                    }
                                }
                            }
                        }
                    }

                    systemConfig.BudgetExceed_Notification_SentAt = currentTime.Date;
                    systemConfig = systemConfigRepo.Update(systemConfig);
                }
            }
            catch (Exception ex)
            {
                Log.Error("SendBudgetExceededAlert() - " + ex.ToString());
            }
        }

        private bool isReachedEstimationNotifyPercentage (decimal sum, decimal estimationValue, decimal notifyPercentage)
        {
            var result = false;
            try
            {
                decimal loggedHourPercentage = (sum / estimationValue) * 100;
                if (loggedHourPercentage > 0 && loggedHourPercentage >= notifyPercentage)
                {
                    result = true;
                }
            }
            catch
            {
                result = false;
            }

            return result;
        }

        private string constructBudgetAlertMailSubejct(List<DTO_OrderSimplifiedModelWithEstimationProps> orders, DTO_UserSimplifiedModel user, List<Project> projects, bool isProjectList = false)
        {
            string title = isProjectList ? "prosjekt(r)" : "ordre(r)";
            string content = @"<!DOCTYPE html>
                        <html>
                            <head>
                                <style>
                                    td, th {
                                      border: 1px solid #dddddd;
                                      padding: 8px;
                                    }
                                    table {
                                      width: 100%;
                                    }
                                </style>
                            </head>
                        <body>
                            <p>"
                                + $"Hei {user.Name},"
                            + "</p>" +
                            @"<p> &emsp;&emsp;&emsp;&emsp; Ditt følgende " +
                                $"{title}"
                            + @" har overskredet estimeringen som er satt. Vennligst sjekk</p>
                            <table>
                                <tr>
                                    <th width='25%'> Nummer </th>
                                    <th> Navn </th>
                                </tr>";

            string webUrl = _configuration["WebUrl"];
            if (orders != null && orders.Count > 0)
            {
                foreach (var order in orders)
                {
                    string orderUrl = $"{webUrl}orders/{order.Id}/detail";
                    content += $"<tr><td><a href='{orderUrl}'> {order.Number} </a></td><td>{order.Name}</td></tr>";
                }
            }

            if (isProjectList && projects != null && projects.Count > 0)
            {
                foreach (var project in projects)
                {
                    string projectUrl = $"{webUrl}projects/{project.Id}/detail";
                    content += $"<tr><td><a href='{projectUrl}'> {project.Number} </a></td><td>{project.Name}</td></tr>";
                }
            }

            content += @"</table>
                        </body>
                        </html>";

            return content;
        }
        

        private DateTime? getNotifyTimeFromValidOrderToNotfy(SmsSetting setting, DateTime currentTime, DateTime orderDateTime)
        {
            DateTime? orderNotifyTime = null;
            if (setting.LastNotificationSendAt == null) setting.LastNotificationSendAt = currentTime.Date; // setting a current date

            if (setting.ByHourOrTime == Constants.SMS_SETTING_NOTIFY_ON_TIME)
            {
                if (orderDateTime.Date == currentTime.Date)
                {
                    DateTime notifyTime = (DateTime)CommonHelper.ParseStringToDate($"{currentTime.ToString("yyyy-MM-dd")}T{setting.TimeValue}:00");

                    if (notifyTime >= setting.LastNotificationSendAt && notifyTime <= currentTime)
                    {
                        orderNotifyTime = notifyTime;
                    }
                }

            }
            else if (setting.ByHourOrTime == Constants.SMS_SETTING_NOTIFY_ON_HOUR)
            {
                DateTime notifyTime = orderDateTime.AddHours(setting.HourValue == null ? 0 : (double)setting.HourValue * -1);
                if (notifyTime >= setting.LastNotificationSendAt && notifyTime <= currentTime)
                {
                    orderNotifyTime = notifyTime;
                }
            }

            return orderNotifyTime;
        }
    }
}