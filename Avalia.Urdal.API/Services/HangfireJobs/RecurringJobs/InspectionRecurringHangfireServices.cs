using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Enum;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class InspectionRecurringHangfireServices : IInspectionRecurringHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public InspectionRecurringHangfireServices(IConfiguration configuration,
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

        [AutomaticRetry(Attempts = 0)]

        public async Task SendInspecitonDueDateNotificationToCustomer()
        {
            try
            {
                var todaysDate = DateTime.Now.Date;

                IAdminDBRepository <Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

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

                                    DBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    DBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                                    var allUsers = await userRepo.GetAll();
                                    var allTranslations = await translationRepo.GetAll();

                                    //
                                    var customerIds = allEquipments.Select(x => x.Customer_Id).Distinct().ToList();
                                    var customers = await customerRepo.GetMultiple(x => customerIds.Contains(x.Id));


                                    foreach (var equipment in allEquipments)
                                    {
                                        var subject = templateObj.Subject ?? string.Empty;
                                        var emailContent = templateObj.EmailTemplate ?? string.Empty;

                                        var smsContent = templateObj.SMSTemplate ?? string.Empty;


                                        var userId = 0;
                                        IModuleServices moduleServices = new ModuleServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                                        var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.EQUIPMENT, equipment.Id, userId, new Dictionary<string, string>());

                                        //
                                        if (moduleFieldValues != null && moduleFieldValues.Any())
                                        {
                                            moduleFieldValues["Next_Visit"] = dueDate.ToString("dd.MM.yyyy");

                                            foreach (var item in moduleFieldValues)
                                            {
                                                emailContent = emailContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                                subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);

                                                smsContent = smsContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                            }
                                        }


                                        var customerObj = customers.FirstOrDefault(x => x.Id == equipment.Customer_Id);



                                        if (customerObj != null)
                                        {
                                            var phone = string.Empty;
                                            var email = string.Empty;
                                            if (!string.IsNullOrEmpty(customerObj.Phone))
                                            {
                                                var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                                phone = $"{dialCode}{customerObj.Phone}";
                                            }

                                            if (!string.IsNullOrEmpty(customerObj.Email))
                                            {
                                                email = customerObj.Email;
                                            }

                                            ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenant);
                                            ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                            DBRepository<ClickSendConfiguration> clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                                            var clickSendConfiguration = await clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
                                            bool hasClickSendConfig = clickSendConfiguration != null && !string.IsNullOrEmpty(clickSendConfiguration.UserName) && !string.IsNullOrEmpty(clickSendConfiguration.Password);


                                            // sms send logic
                                            if (hasClickSendConfig && !string.IsNullOrEmpty(smsContent))
                                            {
                                                SmsSendModel smsSendModel = new SmsSendModel()
                                                {
                                                    PhoneNumbers = new List<string>() { phone },
                                                    SmsContent = smsContent,
                                                    ModuleId = (int)ModuleIdConstants.EQUIPMENT,
                                                    RecordId = equipment.Id
                                                };

                                                await _smsServices.SendMessage(new List<SmsSendModel>() { smsSendModel });
                                            }

                                            // email sending
                                            if (!string.IsNullOrEmpty(emailContent))
                                            {
                                                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                                                var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { email }, null, null, subject, emailContent, new List<AttachmentModel>());

                                                IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

                                                //log the mail sent history
                                                await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.EQUIPMENT, equipment.Id, _smtpConfiguration.From, new List<string>() { email }, null, null, subject, emailContent, mailId, 0);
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
