using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Humanizer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using RtfPipe.Tokens;
using Spire.Doc.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class DailyNotificationRecurringHangfireServices : IDailyNotificationRecurringHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public DailyNotificationRecurringHangfireServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendInspecitonSummary()
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

                if (allTenants.Any())
                {
                    foreach (var tenant in allTenants)
                    {
                        DBRepository<SystemConfiguration_V2> systemConfigRepo = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var sendEquipmentInspectionSummaryConfig = await systemConfigRepo.GetSingle(x => x.KeyName == "Send_Equipment_Inspection_Summary_On_Every_Month");
                        if (sendEquipmentInspectionSummaryConfig != null && sendEquipmentInspectionSummaryConfig.Value == "true")
                        {
                            DBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepo = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            var currentDate = DateTime.Now;
                            var thisMonthStartDate = new DateTime(currentDate.Year, currentDate.Month, 1).Date;
                            var thisMonthEndDate = new DateTime(currentDate.Year, currentDate.Month, DateTime.DaysInMonth(currentDate.Year, currentDate.Month)).AddDays(1).AddMinutes(-1);

                            var nextMonthSameDate = DateTime.Now.AddMonths(1);
                            var nextMonthStartDate = new DateTime(nextMonthSameDate.Year, nextMonthSameDate.Month, 1).Date;
                            var nextMonthEndDate = new DateTime(nextMonthSameDate.Year, nextMonthSameDate.Month, DateTime.DaysInMonth(nextMonthSameDate.Year, nextMonthSameDate.Month)).Date.AddDays(1).AddMinutes(-1);


                            var nextMonthEquipmentInspectionDetails = await equipmentInspectionDetailRepo.GetMultiple(x => x.CalculatedNextVisitDate != null
                                                                                                            && x.CalculatedNextVisitDate.Value.Date >= nextMonthStartDate
                                                                                                            && x.CalculatedNextVisitDate.Value.Date <= nextMonthEndDate
                                                                                                            &&  (x.SummaryMailSentAt == null || 
                                                                                                                    (x.SummaryMailSentAt != null && !(x.SummaryMailSentAt.Value.Date >= thisMonthStartDate.Date && x.SummaryMailSentAt.Value.Date <= thisMonthEndDate.Date)))
                                                                                                            );

                            if (nextMonthEquipmentInspectionDetails != null && nextMonthEquipmentInspectionDetails.Any())
                            {
                                DBRepository<InspectionControlType> inspectionControlTypesRepo = new DBRepository<InspectionControlType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                var allControlTypes = await inspectionControlTypesRepo.GetAll();


                                var allEquipmentIds = nextMonthEquipmentInspectionDetails.Select(x => x.EquipmentId).Distinct().ToList();
                                DBRepository<Equipment> equipmentRepo = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                                var allEquipments = await equipmentRepo.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerIdWithAreaId>(x => x.EquipmentAreaId != null && x.EquipmentAreaId > 0 
                                                                                                                                                                                            && x.IsActive == true
                                                                                                                                                                                            && (x.DeactivateNotification == null || x.DeactivateNotification == false)
                                                                                                                                                                                            && allEquipmentIds.Contains(x.Id));
                                if (allEquipments != null && allEquipments.Any())
                                {

                                    DBRepository<EquipmentFabricate> equipmentFabricateRepo = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository<EquipmentModel> equipmentModelRepo = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository<EquipmentArea> equipmentAreaRepo = new DBRepository<EquipmentArea>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository <Customer> customerRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository <User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository <DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                                    var allFabricates = await equipmentFabricateRepo.GetAll();
                                    var allModels = await equipmentModelRepo.GetAll();
                                    var allAreas = await equipmentAreaRepo.GetAll();
                                    var allUsers = await userRepo.GetAll();
                                    var allTranslations = await translationRepo.GetAll();

                                    //
                                    var customerIds = allEquipments.Select(x => x.Customer_Id).Distinct().ToList();  
                                    var customers = await customerRepo.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => customerIds.Contains(x.Id));
                                    
                                    var groupedByControlType = nextMonthEquipmentInspectionDetails.GroupBy(x => x.ControlTypeId);
                                    foreach (var groupedItem in groupedByControlType)
                                    {
                                        var controlType = allControlTypes.FirstOrDefault(x => x.Id == groupedItem.Key);
                                        if (controlType != null)
                                        {
                                            var sameControlTypeInspectionDetails = groupedItem.ToList();

                                            var equipmentIds = sameControlTypeInspectionDetails.Select(x => x.EquipmentId);

                                            var equimpments = allEquipments.Where(x => equipmentIds.Contains(x.Id));

                                            var equipmentsGroupedByArea = equimpments.GroupBy(x => x.EquipmentAreaId);

                                            foreach (var equipmentGroupedByArea in equipmentsGroupedByArea)
                                            {
                                                var equipmentArea = allAreas.FirstOrDefault(x => x.Id ==  equipmentGroupedByArea.Key);

                                                if (equipmentArea != null && !string.IsNullOrEmpty(equipmentArea.Responsible))
                                                {
                                                    var sameAreaEquipments = equipmentGroupedByArea.ToList();
                                                    if (sameAreaEquipments != null && sameAreaEquipments.Any())
                                                    {
                                                        var sameAreaEquipmentIds = sameAreaEquipments.Select(x => x.Id);

                                                        var sameAreaSameControlTypeInspectionDetails = sameControlTypeInspectionDetails.Where(x => sameAreaEquipmentIds.Contains(x.EquipmentId));
                                                        if (sameAreaSameControlTypeInspectionDetails != null && sameAreaSameControlTypeInspectionDetails.Any())
                                                        {
                                                            var mailsent = sendSummaryMail(controlType, sameAreaSameControlTypeInspectionDetails, sameAreaEquipments, customers, allModels, allFabricates, equipmentArea, allUsers, allTranslations, nextMonthStartDate, nextMonthEndDate);

                                                            if (mailsent)
                                                            {
                                                                foreach (var inspectionDetail in sameAreaSameControlTypeInspectionDetails)
                                                                {
                                                                    inspectionDetail.SummaryMailSentAt = currentDate;
                                                                    await equipmentInspectionDetailRepo.Update(inspectionDetail);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"InspectionRecurringHangfireServices: SendInspecitonSummary() -> Error: {ex.Message}, {ex.ToString()}");
            }
            
        }

        // 
        [AutomaticRetry(Attempts = 0)]
        public async Task SendInspecitonDueDateNotificationToCustomer()
        {
            try
            {
                var todaysDate = DateTime.Now.Date;

                IAdminDBRepository <Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetMultiple(x => x.IsActive == true);

                if (allTenants.Any())
                {
                    foreach (var tenant in allTenants)
                    {
                        IDBRepository<NotificationTemplate> notificationTemplateRepo = new DBRepository<NotificationTemplate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var templateObj = await notificationTemplateRepo.GetSingle(x => x.TypeCode == Enum_NotificationCode.Equipment_Due_Date_Notification_For_Customer.ToString());

                        if (templateObj != null && templateObj.IsActive == true)
                        {
                            var notifyDaysBefore = templateObj.NotifyBefore != null && templateObj.NotifyBefore > 0 ? (int)templateObj.NotifyBefore : 30;
                            var notificationDate = todaysDate.AddDays(notifyDaysBefore);
                            
                            DBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepo = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var dueDateNotificationInspectionDetails = await equipmentInspectionDetailRepo.GetMultiple(x => x.CalculatedNextVisitDate != null && x.CalculatedNextVisitDate.Value.Date == notificationDate);

                            if (dueDateNotificationInspectionDetails != null && dueDateNotificationInspectionDetails.Any())
                            {
                                var equipmentIds = dueDateNotificationInspectionDetails.Select(x => x.EquipmentId).Distinct().ToList();

                                var allEquipmentIds = dueDateNotificationInspectionDetails.Select(x => x.EquipmentId).Distinct().ToList();
                                DBRepository<Equipment> equipmentRepo = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                var allEquipments = await equipmentRepo.GetMultiple(x => x.IsActive == true && (x.DeactivateNotification == null || x.DeactivateNotification == false) && equipmentIds.Contains(x.Id));
                                if (allEquipments != null && allEquipments.Any())
                                {
                                    var dueDate = notificationDate;

                                    DBRepository<Contact> contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                                    IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                                    ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenant);
                                    DBRepository<ClickSendConfiguration> clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    var clickSendConfiguration = await clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
                                    bool hasClickSendConfig = clickSendConfiguration != null && !string.IsNullOrEmpty(clickSendConfiguration.UserName) && !string.IsNullOrEmpty(clickSendConfiguration.Password);

                                    var lang = "en";
                                    var allUsers = await userRepo.GetAll();
                                    var allTranslations = await translationRepo.GetAll();
                                    var allContacts = await contactRepository.GetAll();
                                    //
                                    var customerIds = allEquipments.Select(x => x.Customer_Id).Distinct().ToList();
                                    var customers = await customerRepo.GetMultiple(x => customerIds.Contains(x.Id));

                                    // Group notification by email and mobilenumber
                                    var equipmentsByEmail = new Dictionary<string, List<Equipment>>();
                                    var equipmentsBySMS = new Dictionary<string, List<Equipment>>();
                                    foreach (var equipment in allEquipments)
                                    {
                                        var customerObj = customers.FirstOrDefault(x => x.Id == equipment.Customer_Id);
                                        if (customerObj != null)
                                        {
                                            var customerContacts = allContacts.Where(x => x.Customer_Id == customerObj.Id);
                                            // Group by email
                                            var customerEmail = string.Empty;
                                            if (!string.IsNullOrEmpty(customerObj.Email))
                                            {
                                                customerEmail = customerObj.Email;
                                            }
                                            // Use contact detail, instead of customer contact details
                                            if (equipment.NotifyEmailContactId != null && equipment.NotifyEmailContactId > 0)
                                            {
                                                var contact = customerContacts.FirstOrDefault(x => x.Id == (equipment.NotifyEmailContactId ?? 0));
                                                if (contact != null && !string.IsNullOrEmpty(contact.Email))
                                                {
                                                    customerEmail = contact.Email;
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(customerEmail))
                                            {
                                                if (!equipmentsByEmail.ContainsKey(customerEmail))
                                                {
                                                    equipmentsByEmail[customerEmail] = new List<Equipment>();
                                                }
                                                equipmentsByEmail[customerEmail].Add(equipment);
                                            }
                                            
                                            // Group by SMS
                                            var dialCode = string.Empty;
                                            var phoneWithDialCode = string.Empty;
                                            if (!string.IsNullOrEmpty(customerObj.Phone))
                                            {
                                                dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                                phoneWithDialCode = $"{dialCode}{customerObj.Phone}";
                                            }
                                            // Use contact detail, instead of customer contact details
                                            if (equipment.NotifySMSContactId != null &&  equipment.NotifySMSContactId > 0)
                                            {
                                                var contact = customerContacts.FirstOrDefault(x => x.Id == (equipment.NotifySMSContactId));
                                                if (contact != null && !string.IsNullOrEmpty(contact.MobilePhone))
                                                {
                                                    dialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode;
                                                    phoneWithDialCode = $"{dialCode}{contact.MobilePhone}";
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(phoneWithDialCode))
                                            {
                                                if (!equipmentsBySMS.ContainsKey(phoneWithDialCode))
                                                {
                                                    equipmentsBySMS[phoneWithDialCode] = new List<Equipment>();
                                                }
                                                equipmentsBySMS[phoneWithDialCode].Add(equipment);
                                            }

                                            // Notify to contacts as well
                                            var customerContactsToReceiveNotification = allContacts.Where(x => x.ReceiveAutomaticNotificationScheduledForEquipment == true);
                                            if (customerContactsToReceiveNotification != null && customerContactsToReceiveNotification.Any())
                                            {
                                                foreach(var contact in customerContactsToReceiveNotification)
                                                {
                                                    // Group by email
                                                    var contactEmail = string.Empty;
                                                    if (!string.IsNullOrEmpty(contact.Email))
                                                    {
                                                        contactEmail = contact.Email;
                                                    }
                                                    if (!string.IsNullOrEmpty(contactEmail))
                                                    {
                                                        if (!equipmentsByEmail.ContainsKey(contactEmail))
                                                        {
                                                            equipmentsByEmail[contactEmail] = new List<Equipment>();
                                                        }
                                                        if (equipmentsByEmail[contactEmail].Any(x => x.Id == equipment.Id))
                                                        {
                                                            equipmentsByEmail[contactEmail].Add(equipment);
                                                        }
                                                    }
                                                    // Group by contact
                                                    if (!string.IsNullOrEmpty(contact.MobilePhone))
                                                    {
                                                        dialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode;
                                                        phoneWithDialCode = $"{dialCode}{contact.MobilePhone}";
                                                    }
                                                    if (!string.IsNullOrEmpty(phoneWithDialCode))
                                                    {
                                                        if (!equipmentsBySMS.ContainsKey(phoneWithDialCode))
                                                        {
                                                            equipmentsBySMS[phoneWithDialCode] = new List<Equipment>();
                                                        }
                                                        if (equipmentsBySMS[phoneWithDialCode].Any(x => x.Id == equipment.Id))
                                                        {
                                                            equipmentsBySMS[phoneWithDialCode].Add(equipment);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    // Send email notifications
                                    if (equipmentsByEmail.Count > 0)
                                    {
                                        foreach (var (email, equipmentList) in equipmentsByEmail)
                                        {
                                            var emailSubject = templateObj.Subject ?? string.Empty;
                                            var emailContent = templateObj.EmailTemplate ?? string.Empty;
                                            var userId = 0;

                                            var customFields = new Dictionary<string, string>();
                                            var equipmentListHtml = "";

                                            // Get equipment fields
                                            if (equipmentList.Count > 0)
                                            {
                                                var transSerialNumber = TranslationHelper.GetTextByTranslationKey("message.equipment.serialNumber", lang, allTranslations);
                                                var transNumber = TranslationHelper.GetTextByTranslationKey("message.equipment.number", lang, allTranslations);
                                                var transFabricate = TranslationHelper.GetTextByTranslationKey("message.equipment.producer", lang, allTranslations);
                                                var transModel = TranslationHelper.GetTextByTranslationKey("message.equipment.model", lang, allTranslations);

                                                equipmentListHtml += "<table style='border-collapse: collapse; width: 100%;'>";
                                                equipmentListHtml += "<tr>";
                                                equipmentListHtml += "<td style='border: 1px solid #ddd; padding: 8px; font-weight: bold; width: 30%;'>" + transSerialNumber + "</td>";
                                                equipmentListHtml += "<td style='border: 1px solid #ddd; padding: 8px; font-weight: bold; width: 20%;'>" + transNumber + "</td>";
                                                equipmentListHtml += "<td style='border: 1px solid #ddd; padding: 8px; font-weight: bold; width: 50%;'>" + transFabricate + " " + transModel + "</td>";
                                                equipmentListHtml += "</tr>";
                                                foreach (var equipment in equipmentList)
                                                {
                                                    IModuleServices moduleServices = new ModuleServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                                                    var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.EQUIPMENT, equipment.Id, userId, new Dictionary<string, string>());
                                                    if (moduleFieldValues != null && moduleFieldValues.Any())
                                                    {
                                                        moduleFieldValues["Next_Visit"] = dueDate.ToString("dd.MM.yyyy");
                                                        foreach (var item in moduleFieldValues)
                                                        {
                                                            emailContent = emailContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                            emailSubject = emailSubject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                        }

                                                        equipmentListHtml += "<tr>";
                                                        equipmentListHtml += "<td style='border: 1px solid #ddd; padding: 8px;'>" + moduleFieldValues["Serial_Number"] + "</td>";
                                                        equipmentListHtml += "<td style='border: 1px solid #ddd; padding: 8px;'>" + moduleFieldValues["Number"] + "</td>";
                                                        equipmentListHtml += "<td style='border: 1px solid #ddd; padding: 8px;'>" + moduleFieldValues["fabricate_name"] + " " + moduleFieldValues["model_name"] + "</td>";
                                                        equipmentListHtml += "</tr>";
                                                    }
                                                }
                                                equipmentListHtml += "</table>";
                                            }

                                            customFields.Add("equipment_list", equipmentListHtml);
                                            customFields.Add("qty_due", equipmentList.Count.ToString());

                                            foreach (var item in customFields)
                                            {
                                                emailContent = emailContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                emailSubject = emailSubject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                            }

                                            // Send email
                                            if (!string.IsNullOrEmpty(emailContent))
                                            {
                                                var toAddress = new List<string>() { email };
                                                var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                                                var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, smtpConfiguration.From, toAddress, null, null, emailSubject, emailContent, new List<AttachmentModel>());

                                                // Log the mail sent history
                                                foreach (var equipment in equipmentList)
                                                {
                                                    if (equipment.Customer_Id > 0)
                                                    {
                                                        await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.CUSTOMER, (int)equipment.Customer_Id, smtpConfiguration.From, toAddress, null, null, emailSubject, emailContent, mailId, 0);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    // Send sms notifications
                                    if (equipmentsBySMS.Count > 0)
                                    {
                                        foreach (var (phoneNumber, equipmentList) in equipmentsBySMS)
                                        {
                                            var smsSubject = templateObj.Subject ?? string.Empty;
                                            var smsContent = templateObj.SMSTemplate ?? string.Empty;
                                            var userId = 0;

                                            var customFields = new Dictionary<string, string>();

                                            // Get equipment fields
                                            foreach (var equipment in equipmentList)
                                            {
                                                IModuleServices moduleServices = new ModuleServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                                                var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.EQUIPMENT, equipment.Id, userId, new Dictionary<string, string>());
                                                if (moduleFieldValues != null && moduleFieldValues.Any())
                                                {
                                                    moduleFieldValues["Next_Visit"] = dueDate.ToString("dd.MM.yyyy");
                                                    foreach (var item in moduleFieldValues)
                                                    {
                                                        smsContent = smsContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                        smsSubject = smsSubject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                    }
                                                }
                                            }
                                            customFields.Add("qty_due", equipmentList.Count.ToString());

                                            foreach (var item in customFields)
                                            {
                                                smsContent = smsContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                smsSubject = smsSubject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                            }

                                            // Send SMS
                                            if (hasClickSendConfig && !string.IsNullOrEmpty(smsContent))
                                            {
                                                SmsSendModel smsSendModel = new SmsSendModel()
                                                {
                                                    PhoneNumbers = new List<string>() { phoneNumber },
                                                    SmsContent = smsContent,
                                                    ModuleId = (int)ModuleIdConstants.CUSTOMER,
                                                    RecordId = 0
                                                };

                                                await _smsServices.SendMessage(new List<SmsSendModel>() { smsSendModel });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"InspectionRecurringHangfireServices: SendInspecitonDueDateNotificationToCustomer() -> Error: {ex.Message}, {ex.ToString()}");
            }

        }

        // 
        [AutomaticRetry(Attempts = 0)]
        public async Task SendDailyNotificationReminder()
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var allTenants = await adminDBRepository.GetMultiple(x => x.IsActive == true);

            if (allTenants.Any())
            {
                string webUrl = _configuration["WebUrl"];
                var todaysDate = DateTime.Now.Date;
                
                foreach (var tenant in allTenants)
                {
                    IDBRepository<NotificationTemplate> notificationTemplateRepo = new DBRepository<NotificationTemplate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var allTemplates = await notificationTemplateRepo.GetAll();
                    foreach (var templateObj in allTemplates)
                    {
                        if (templateObj != null && templateObj.IsActive == true)
                        {
                            if (templateObj.TypeCode == Enum_NotificationCode.Due_Task_Reminder.ToString())
                            {
                                await sendTaskDueDateReminder(tenant, templateObj);
                            }

                            if (templateObj.TypeCode == Enum_NotificationCode.Expertise_Expires_Reminder.ToString())
                            {
                                await sendExpertiseExpiresReminder(tenant, templateObj);
                            }

                            bool bankGuaranteeEnabled = false; // It was disabled from the beginning
                            if (templateObj.TypeCode == Enum_NotificationCode.Bank_Guarantee.ToString() && bankGuaranteeEnabled)
                            {
                                await sendBankGuaranteeReminder(tenant, templateObj);
                            }
                        }

                    }
                }
            }
        }


        private async Task sendTaskDueDateReminder(Tenant tenant, NotificationTemplate templateObj)
        {
            string webUrl = _configuration["WebUrl"];
            var todaysDate = DateTime.Now.Date;
            IDBRepository<ToDoStatusType> toDoStatusRepo = new DBRepository<ToDoStatusType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ToDo> toDoRepo = new DBRepository<ToDo>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);



            var allOpenToDoStatus = await toDoStatusRepo.GetMultiple(x => x.IsIncludeDueNotification == true && x.IsOpen == true);
            var openStatusIds = allOpenToDoStatus.Select(x => x.Id).ToList();

            var todayDueDateTodos = await toDoRepo.GetMultiple(x => x.DueDate != null && x.DueDate.Value.Date == todaysDate.Date
                                                                        && x.TaskStatusId != null && x.TaskStatusId > 0 && openStatusIds.Contains(x.TaskStatusId ?? 0));
            if (todayDueDateTodos != null && todayDueDateTodos.Any())
            {
                IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<TaskAssignee> taskAssingee = new DBRepository<TaskAssignee>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                // SMS sending logic
                ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenant);

                DBRepository<ClickSendConfiguration> clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                DBRepository<DefaultMailContent> defaultMailContentRepository = new DBRepository<DefaultMailContent>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var clickSendConfiguration = await clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
                bool hasClickSendConfig = clickSendConfiguration != null && !string.IsNullOrEmpty(clickSendConfiguration.UserName) && !string.IsNullOrEmpty(clickSendConfiguration.Password);

                string lang = "en";

                var todoIds = todayDueDateTodos.Select(x => x.Id).ToList();
                var allUsers = await userRepo.GetAll();
                var allToDoAssingees = await taskAssingee.GetMultiple(x => todoIds.Contains(x.TaskId));
                var allTranslations = await translationRepo.GetAll();

                var standardFooterObj = await defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
                var standardFooter = "";
                if (standardFooterObj != null)
                {
                    standardFooter = standardFooterObj.Content;
                }

                IModuleServices moduleServices = new ModuleServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.FOOTER, 0, -1, new Dictionary<string, string>());


                if (allToDoAssingees != null && allToDoAssingees.Any())
                {
                    var groupedByUserId = allToDoAssingees.GroupBy(x => x.UserId).ToList();
                    foreach (var group in groupedByUserId)
                    {
                        var userId = group.Key;
                        var userObj = allUsers.FirstOrDefault(x => x.Id == userId);
                        if (userObj != null)
                        {
                            var userName = userObj.Name ?? string.Empty;
                            var taskIds = group.ToList().Select(x => x.TaskId);
                            var assigneeTasks = todayDueDateTodos.Where(x => taskIds.Contains(x.Id));
                            if (assigneeTasks != null && assigneeTasks.Any())
                            {

                                // email sending logic
                                if (!string.IsNullOrEmpty(templateObj.EmailTemplate) && !string.IsNullOrEmpty(userObj.Email))
                                {
                                    var todosListContent = constructDueDateTodoListContent(lang, assigneeTasks, allTranslations);
                                    var to = new List<string>() { userObj.Email };

                                    var subject = (templateObj.Subject ?? string.Empty)
                                                            .Replace("{EmployeeName}", userName)
                                                            .Replace("{DueDate}", todaysDate.ToString("dd.MM.yyyy"));

                                    var mailContent = templateObj.EmailTemplate
                                                            .Replace("{EmployeeName}", userName)
                                                            .Replace("{DueDate}", todaysDate.ToString("dd.MM.yyyy"))
                                                            .Replace("{Task_List}", todosListContent)
                                                            .Replace("{standard_footer}", standardFooter);

                                    foreach (var item in moduleFieldValues)
                                    {
                                        subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                        mailContent = mailContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                    }

                                    string body = fitMailContentAsHtml(mailContent);

                                    var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, smtpConfiguration.From, to, null, null, subject, body, null);
                                }
                            }
                        }
                    }
                }
            }
        }

        private string fitMailContentAsHtml(string mailTemplateContent)
        {
            string body = @"<!DOCTYPE html>
                            <html>
                                <head>
                                    <style>
                                        body {
                                            font-family: Arial, sans-serif;
                                            color: #333;
                                        }
                                        table {
                                            width: 100%;
                                            border-collapse: collapse;
                                            border: 1px solid #333;
                                        }
                                        th {
                                            border: 1px solid #333;
                                            padding: 10px;
                                            font-weight: bold;
                                            background-color: #f5f5f5;
                                            text-align: left;
                                        }
                                        td {
                                            border: 1px solid #333;
                                            padding: 10px;
                                        }
                                    </style>
                                </head>
                            <body>" 
                                + mailTemplateContent + 
                            @"</body>
                        </html>";

            return body;
        }

        private async Task sendExpertiseExpiresReminder(Tenant tenant, NotificationTemplate templateObj)
        {
            string webUrl = _configuration["WebUrl"];
            var todaysDate = DateTime.Now.Date;
            string lang = "en";

            ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            IDBRepository<Expertise> expertiseRepo = new DBRepository<Expertise>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var expertiseToNotify = await expertiseRepo.GetMultiple(x => x.Notification != null && x.Notification.Value.Date == todaysDate);

            if (expertiseToNotify != null && expertiseToNotify.Any())
            {
                IDBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                DBRepository<DefaultMailContent> defaultMailContentRepository = new DBRepository<DefaultMailContent>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                IModuleServices moduleServices = new ModuleServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.FOOTER, 0, -1, new Dictionary<string, string>());


                var allTranslations = await translationRepo.GetAll();
                var allUsers = await userRepo.GetAll();
                var expertiseAndItsNotifyUsers = new Dictionary<int, List<int>>();

                var standardFooterObj = await defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
                var standardFooter = "";
                if (standardFooterObj != null)
                {
                    standardFooter = standardFooterObj.Content;
                }

                foreach (var expertiseObj in expertiseToNotify)
                {
                    var notifyUsers = new List<int>();
                    if (expertiseObj.UserId > 0)
                    {
                        notifyUsers.Add(expertiseObj.UserId);
                    }

                    if (!string.IsNullOrEmpty(expertiseObj.NotifyTo))
                    {
                        var notifyTo = new List<int>();
                        try
                        {
                            notifyTo = JsonConvert.DeserializeObject<List<int>>(expertiseObj.NotifyTo);
                                
                        }
                        catch
                        {
                            notifyTo = new List<int>();
                        }

                        if (notifyTo != null && notifyTo.Any())
                        {
                            notifyUsers.AddRange(notifyTo);
                        }
                    }

                    if (notifyUsers.Any())
                    {
                        expertiseAndItsNotifyUsers.Add(expertiseObj.Id, notifyUsers);
                    }
                }


                foreach (var user in allUsers)
                {
                    var usersExpertiseIdsToBeNotified = expertiseAndItsNotifyUsers.Where(x => x.Value.Contains(user.Id)).Select(x => x.Key);

                    if (usersExpertiseIdsToBeNotified != null && usersExpertiseIdsToBeNotified.Any())
                    {
                        var usersExpertiseNotificationList = expertiseToNotify.Where(x => usersExpertiseIdsToBeNotified.Contains(x.Id));

                        if (usersExpertiseNotificationList != null && usersExpertiseNotificationList.Any())
                        {
                            if (!string.IsNullOrEmpty(templateObj.EmailTemplate) && !string.IsNullOrEmpty(user.Email))
                            {
                                string userName = user.Name ?? string.Empty;
                                var to = new List<string>() { user.Email };
                                
                                var subject = (templateObj.Subject ?? string.Empty)
                                                    .Replace("{EmployeeName}", userName);

                                var expertistListContent = constructExpertiseListContent(lang, usersExpertiseNotificationList, allTranslations, allUsers);

                                var mailContent = templateObj.EmailTemplate
                                                    .Replace("{EmployeeName}", userName)
                                                    .Replace("{Expertise_List}", expertistListContent)
                                                    .Replace("{standard_footer}", standardFooter);


                                foreach (var item in moduleFieldValues)
                                {
                                    subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                    mailContent = mailContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                }

                                string body = fitMailContentAsHtml(mailContent);

                                var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, smtpConfiguration.From, to, null, null, subject, body, null);
                            }
                        }
                    }
                }
            }

        }

        private async Task sendBankGuaranteeReminder(Tenant tenant, NotificationTemplate templateObj)
        {
            IDBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            // 10 Days before should be notified
            var bankGuranteeRemindForDate = DateTime.Now.Date.AddDays(10);
            var bankGuranteeReminderOrders = await orderRepo.GetMultiple(x => x.Bank_Guarantee_Date != null && x.Bank_Guarantee_Date.Value.Date == bankGuranteeRemindForDate);
            if (bankGuranteeReminderOrders != null && bankGuranteeReminderOrders.Any())
            {
                IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                
                var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                var allUsers = await userRepo.GetAll();

                foreach (var orderObj in bankGuranteeReminderOrders)
                {
                    var participantIds = new List<int>();
                    
                    if (orderObj.ProjectLead_Id != null && orderObj.ProjectLead_Id > 0)
                    {
                        participantIds.Add(orderObj.ProjectLead_Id ?? 0);
                    }

                    if (orderObj.Responsible_Id != null && orderObj.Responsible_Id > 0)
                    {
                        participantIds.Add(orderObj.Responsible_Id ?? 0);
                    }


                    if (!string.IsNullOrEmpty(orderObj.Participant))
                    {
                        var orderParticipants = new List<int>();
                        try
                        {
                            orderParticipants = JsonConvert.DeserializeObject<List<int>>(orderObj.Participant);
                        }
                        catch
                        {
                            orderParticipants = new List<int>();
                        }

                        if (orderParticipants.Any())
                        {
                            participantIds.AddRange(orderParticipants);
                        }
                    }

                    if (participantIds != null && participantIds.Any())
                    {
                        var participantUsers = allUsers.Where(x => participantIds.Contains(x.Id) && x.BankGuaranteeNotify == true);
                        List<string> to = new List<string>();

                        if (participantUsers != null && participantUsers.Any())
                        {
                            var participantMails = participantUsers.Select(x => x.Email).Where(x => !string.IsNullOrEmpty(x));
                            to.AddRange(participantMails);
                        }


                        if (to.Any())
                        {
                            
                            string orderNumber = orderObj.Number != null ? orderObj.Number.ToString() : string.Empty;

                            string subject = (templateObj.Subject ?? string.Empty)
                                                    .Replace("{ProjectCode}", orderNumber);

                            string _emailBody = templateObj.EmailTemplate.
                                                    Replace("{ProjectCode}", orderNumber);

                            var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, _smtpConfiguration.From, to, null, null, subject, _emailBody, null);
                        }
                    }

                }
            }
        }


        private string constructDueDateTodoListContent (string lang, IEnumerable<ToDo> assigneeTasks, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            string webUrl = _configuration["WebUrl"];
            // prepare task list content for email and sms
            var todosListContent = @"<table>
                                    <thead>
                                        <tr>"
                                            + $"<th width='25%'> {TranslationHelper.GetTextByTranslationKey("message.task.name", lang, allTranslations)} </th>"
                                            + $"<th width='25%'> {TranslationHelper.GetTextByTranslationKey("message.task.moduletype", lang, allTranslations)} </th>"
                                            + $"<th width='50%'> {TranslationHelper.GetTextByTranslationKey("message.task.comments", lang, allTranslations)}</th>"
                                        + @"</tr>
                                        </thead>
                                    <tbody>";

            foreach (var todo in assigneeTasks)
            {
                var moduleNames = new List<string>();
                if (todo.ProjectId != null && todo.ProjectId > 0)
                {
                    moduleNames.Add(TranslationHelper.GetTextByTranslationKey("message.task.forOrder", lang, allTranslations));
                }

                if (todo.CustomerId != null && todo.CustomerId > 0)
                {
                    moduleNames.Add(TranslationHelper.GetTextByTranslationKey("message.task.forCustomer", lang, allTranslations));
                }

                if (todo.EquipmentId != null && todo.EquipmentId > 0)
                {
                    moduleNames.Add(TranslationHelper.GetTextByTranslationKey("message.task.forEquipment", lang, allTranslations));
                }

                if (todo.InternalEquipment_Id != null && todo.InternalEquipment_Id > 0)
                {
                    moduleNames.Add(TranslationHelper.GetTextByTranslationKey("message.task.forInternalEquipment", lang, allTranslations));
                }

                if (!moduleNames.Any())
                {
                    moduleNames.Add(TranslationHelper.GetTextByTranslationKey("message.task.forEmployee", lang, allTranslations));
                }

                var taskTitle = todo.Title ?? "N/A";
                var taskComments = todo.Comments ?? string.Empty;

                string taskUrl = $"{webUrl}tasks/actions/{todo.Id}";
                string taskLink = $"<a href='{taskUrl}'>{taskTitle}</a>";

                var moduleName = string.Join(", ", moduleNames);

                // Add to HTML table for email
                todosListContent += @"<tr>"
                                        + $"<td width='25%'> {taskLink} </td>"
                                        + $"<td width='25%'> {moduleName} </td>"
                                        + $"<td width='50%'> {taskComments}</td>"
                                    + @"</tr>";

            }

            todosListContent += @"</tbody>
                                </table>";

            return todosListContent;
        }



        private string constructExpertiseListContent(string lang, IEnumerable<Expertise> expertises, IEnumerable<DAL.Models.Translation> allTranslations, IEnumerable<User> allUsers)
        {
            string webUrl = _configuration["WebUrl"];
            // prepare task list content for email and sms
            var todosListContent = @"<table>
                                        <thead>
                                            <tr>"
                                            + $"<th width='25%'> {TranslationHelper.GetTextByTranslationKey("message.documents.title", lang, allTranslations)} </th>"
                                            + $"<th width='25%'> {TranslationHelper.GetTextByTranslationKey("message.employee.certificateNumber", lang, allTranslations)} </th>"
                                            + $"<th width='50%'> {TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, allTranslations)}</th>"
                                            + $"<th width='50%'> {TranslationHelper.GetTextByTranslationKey("message.hse.expires", lang, allTranslations)}</th>"
                                        + @"</tr>
                                        </thead>
                                        <tbody>";

            // SMS task list (simple text format)
            var smsTaskList = new List<string>();

            expertises = expertises.OrderBy(x => x.UserId);

            foreach (var expertise in expertises)
            {
                var expertiseTitle = expertise.Title ?? "N/A";
                var certificateNumber = expertise.CertificateNumber ?? string.Empty;
                var expiredDate = expertise.Expires != null ? expertise.Expires.Value.ToString("dd.MM.yyyy") : string.Empty;
                var employeeObj = allUsers.FirstOrDefault(x => x.Id == expertise.UserId);
                string employeeName = employeeObj?.Name ?? string.Empty;

                string expertiseUrl = $"{webUrl}expertise/actions/{expertise.Id}";
                string expertiseLink = $"<a href='{expertiseUrl}'>{expertiseTitle}</a>";

                // Add to HTML table for email
                todosListContent += @"<tr>"
                                        + $"<td width='25%'> {expertiseLink} </td>"
                                        + $"<td width='25%'> {certificateNumber} </td>"
                                        + $"<td width='25%'> {employeeName} </td>"
                                        + $"<td width='25%'> {expiredDate}</td>"
                                    + @"</tr>";

            }

            todosListContent += @"</tbody>
                                                    </table>";

            return todosListContent;
        }


        private bool sendSummaryMail(InspectionControlType controlType,
                                    IEnumerable<EquipmentInspectionDetail> inspectionDetails, 
                                    IEnumerable<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerId> equipments, 
                                    IEnumerable<DTO_CustomerSimplifiedModel> customers, 
                                    IEnumerable<EquipmentModel> allModels,
                                    IEnumerable<EquipmentFabricate> allFabricates,
                                    EquipmentArea equipmentArea,
                                    IEnumerable<User> allUsers,
                                    IEnumerable<DAL.Models.Translation> allTranslations,
                                    DateTime nextMonthStartDate,
                                    DateTime nextMonthEndDate)
        {

            var to = new List<string>();

            if (!string.IsNullOrEmpty(equipmentArea.Responsible))
            {
                var responsibleUserIds = new List<int>();
                try
                {
                    responsibleUserIds = JsonConvert.DeserializeObject<List<int>>(equipmentArea.Responsible);
                } 
                catch
                {
                    responsibleUserIds = new List<int>();
                }

                if (responsibleUserIds != null && responsibleUserIds.Any())
                {
                    var responsibleUsers = allUsers.Where(x => responsibleUserIds.Contains(x.Id));
                    if (responsibleUsers != null && responsibleUsers.Any())
                    {
                        to = responsibleUsers.Where(x => !string.IsNullOrEmpty(x.Email)).Select(x => x.Email).ToList();
                    }
                }
            }

            if (to != null && to.Any())
            {
                string lang = "en";

                string subject = $"Utstyr med frist innen {nextMonthEndDate.ToString("dd.MM.yyyy")}";


                string body = @"<!DOCTYPE html>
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
                                    + $"Hei,"
                                + "</p>" +
                                $"<p> Liste over utstyr med frist mellom {nextMonthStartDate.ToString("dd.MM.yyyy")} og {nextMonthEndDate.ToString("dd.MM.yyyy")}</p><br />" +
                                $"<p>{controlType.Name}</p>"
                                + @"
                                <table>
                                    <tr>"
                                        +$"<th width='25%'> {TranslationHelper.GetTextByTranslationKey("message.customer.customerName", lang, allTranslations)} </th>"
                                        +$"<th> {TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentFabricateModel", lang, allTranslations)} </th>"
                                        +$"<th> {TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentSerialNumber", lang, allTranslations)}</th>"
                                        +$"<th> {TranslationHelper.GetTextByTranslationKey("message.common.equipmentNumber", lang, allTranslations)} </th>"
                                        +$"<th> {TranslationHelper.GetTextByTranslationKey("message.inspection.inspectionDueDate", lang, allTranslations)} </th>"
                                        +$"<th> {TranslationHelper.GetTextByTranslationKey("message.inspection.lastControlDate", lang, allTranslations)} </th>"
                                    + "</tr>";

                string webUrl = _configuration["WebUrl"];

                if (inspectionDetails != null && inspectionDetails.Any())
                {
                    inspectionDetails = inspectionDetails.OrderBy(x => x.CalculatedNextVisitDate).ToList();

                    foreach (var inspectionDetail in inspectionDetails)
                    {
                        string equipmentUrl = $"{webUrl}equipments/{inspectionDetail.EquipmentId}/detail";

                        var equipmentObj = equipments.FirstOrDefault(x => x.Id == inspectionDetail.EquipmentId);

                        var customerName = string.Empty;
                        var equipmentFabricateModel = string.Empty;
                        var equipmentSerialNumber = string.Empty;
                        var equipmentNumber = string.Empty;
                        if (equipmentObj != null)
                        {
                            var customerObj = customers.FirstOrDefault(x => x.Id == (equipmentObj.Customer_Id ?? 0));
                            if (customerObj != null) customerName = customerObj.Name;

                            var modelObj = allModels.FirstOrDefault(x => x.Id == (equipmentObj.Model_Id ?? 0));
                            var fabricateObj = allFabricates.FirstOrDefault(x => x.Id == (equipmentObj.Fabricate_Id ?? 0));

                            var modelFabricateProp = new List<string>() { modelObj != null ? modelObj.Name : string.Empty, fabricateObj != null ? fabricateObj.Name : string.Empty }.Where(x => !string.IsNullOrEmpty(x));
                            equipmentFabricateModel = string.Join(" - ", modelFabricateProp);

                            equipmentSerialNumber = equipmentObj.Serial_Number?.ToString();
                            equipmentNumber = equipmentObj.Number?.ToString();
                        }

                        string dueDate = inspectionDetail.CalculatedNextVisitDate != null ? inspectionDetail.CalculatedNextVisitDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                        string lastVisit = inspectionDetail.CalculatedLastVisitDate != null ? inspectionDetail.CalculatedLastVisitDate.Value.ToString("dd.MM.yyyy") : string.Empty;


                        body += $"<tr>" +
                                        $"<td>{customerName}</td>" +
                                        $"<td>{equipmentFabricateModel}</td>" +
                                        $"<td><a href='{equipmentUrl}'> {equipmentSerialNumber} </a></td>" +
                                        $"<td><a href='{equipmentUrl}'> {equipmentNumber} </a></td>" +
                                        $"<td>{dueDate}</td>" +
                                        $"<td>{lastVisit}</td>" +
                                        $"</tr>";
                    }
                }

                body += @"</table>
                            </body>
                            </html>"
                ;



                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, null, null, subject, body, new List<AttachmentModel>());

                return true;

            }

            return false;
        }
    }
}
