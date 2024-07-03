using Avalia.Urdal.API.Services.
    HangfireJobs.Interfaces;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Linq;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web;
using TimeZoneConverter;
using System.Collections.Generic;
using Avalia.Urdal.API.Services;
using Microsoft.Graph;
using Avalia.Urdal.DTO.Projections;
using ProcessDrive.Libs.PDOData.Models;
using Hangfire;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class OutlookHangfireServices : IOutlookHangfireServices
    {
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IAdminDBRepository<SystemUser> _systemUsersRepository;
        private readonly IAdminDBRepository<DAL.AdminModels.OutlookEventReference> _adminOutlookEventReferenceRepository;
        private readonly IAdminProcedureRepository _adminProcedureRepository;
        private readonly IAdminDBRepository<SharePointCredential> _sharePointCredentialsRepository;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;
        private readonly ITenantOpenServices _tenantOpenServices;
        private readonly IGraphAPIConfiguration _graphApiConfiguration;

        public OutlookHangfireServices(
            IAdminDBRepository<Tenant> tenantsRepository,
            IAdminDBRepository<SystemUser> systemUsersRepository,
            IAdminDBRepository<DAL.AdminModels.OutlookEventReference> adminOutlookEventReferenceRepository,
            IAdminProcedureRepository adminProcedureRepository,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository,
            ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ISecondarySharePointGraphServices secondarySharePointGraphServices,
            ITenantOpenServices tenantOpenServices,
            IGraphAPIConfiguration graphApiConfiguration)
        {
            _tenantsRepository = tenantsRepository;
            _systemUsersRepository = systemUsersRepository;
            _adminOutlookEventReferenceRepository = adminOutlookEventReferenceRepository;
            _adminProcedureRepository = adminProcedureRepository;
            _sharePointCredentialsRepository = sharePointCredentialsRepository;
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
            _tenantOpenServices = tenantOpenServices;
            _graphApiConfiguration = graphApiConfiguration;
        }

        public async Task HandleGraphOutlookWebhookCall(MSGraphWebhookNotification notification)
        {
            _logger.LogInfo($"Outlook webhook is called! content: " + JsonConvert.SerializeObject(notification));

            try
            {
                var userName = CommonHelper.Base64Decode(notification.clientState);

                Tenant tenantObj = null;

                var outlookEventRefObjId = await _adminProcedureRepository.UpsertOutlookEventReference(notification.resourceData.id, 0);
                var outlookEventRefObj = await _adminOutlookEventReferenceRepository.GetById(outlookEventRefObjId);

                if (outlookEventRefObj != null && outlookEventRefObj.TenantId != 0)
                {
                    tenantObj = await _tenantsRepository.GetById(outlookEventRefObj.TenantId);
                }
                else
                {
                    // find the tenant by user name
                    var systemUserObj = await _systemUsersRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == userName.ToLower());
                    if (systemUserObj != null)
                    {
                        string ownDomain = systemUserObj.UserName.Split("@")[1];
                        List<string> availableDomains = new List<string>();

                        if (!string.IsNullOrEmpty(systemUserObj.Tenants))
                        {
                            availableDomains = JsonConvert.DeserializeObject<List<string>>(systemUserObj.Tenants);
                        }

                        var customerSubDomain = await _tenantOpenServices.GetCorrectSubDomainOfTenant(ownDomain, availableDomains);
                        tenantObj = await _tenantsRepository.GetSingle(x => x.CustomerSubDomain == customerSubDomain);
                    }
                }

                if (tenantObj != null)
                {
                    if (notification.changeType == "deleted")
                    {
                        await deleteEvent(userName, tenantObj, notification, outlookEventRefObj);
                    }
                    else
                    {
                        ISharePointTokenServices _sharePointTokenServices = new SharePointTokenServices(tenantObj, _configuration, _connectionStringProvider, _backgroundActionsManager, _graphApiConfiguration, _sharePointCredentialsRepository);
                        var sharePointCredential = await _sharePointTokenServices.MakeSureUserTokens(userName);
                        if (sharePointCredential != null)
                        {
                            string outlookEventId = notification.resourceData.id;
                            var outlookEvent = await _secondarySharePointGraphServices.GetEvent(sharePointCredential.AccessToken, outlookEventId);
                            //  && eventObj.Organizer != null && eventObj.Organizer.EmailAddress != null && !string.IsNullOrEmpty(eventObj.Organizer.EmailAddress.Address) && eventObj.Organizer.EmailAddress.Address.ToLower() == userName.ToLower()
                            if (outlookEvent != null)//if only the event's organizer is same as the owner of the webhook then sync it, this is to avoid duplications
                            {
                                await createOrUpdateEvent(userName, outlookEvent, sharePointCredential, tenantObj, outlookEventRefObj);
                            }
                        }
                    }
                }
                else
                {
                    _logger.LogError("NO TENANT FOUND FOR THIS EVENT!");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncEventsBetweenTwoDates(string userName, string domain, DateTime startDateTime, DateTime endDateTime)
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain.ToLower().Trim() == domain.ToLower().Trim());
            if (tenantObj != null)
            {
                ISharePointTokenServices _sharePointTokenServices = new SharePointTokenServices(tenantObj, _configuration, _connectionStringProvider, _backgroundActionsManager, _graphApiConfiguration, _sharePointCredentialsRepository);
                var sharePointCredential = await _sharePointTokenServices.MakeSureUserTokens(userName);
                if (sharePointCredential != null)
                {
                    var outlookEvents = await _secondarySharePointGraphServices.ReadEventsBetweenDates(sharePointCredential.AccessToken, startDateTime, endDateTime);

                    if (outlookEvents != null && outlookEvents.Any())
                    {
                        foreach (var outlookEvent in outlookEvents)
                        {
                            var outlookEventRefObjId = await _adminProcedureRepository.UpsertOutlookEventReference(outlookEvent.Id, 0);
                            var outlookEventRefObj = await _adminOutlookEventReferenceRepository.GetById(outlookEventRefObjId);

                            await createOrUpdateEvent(userName, outlookEvent, sharePointCredential, tenantObj, outlookEventRefObj);
                        }
                    }
                }
            }
        }

        private async Task deleteEvent(string userName, Tenant tenant, MSGraphWebhookNotification notification, DAL.AdminModels.OutlookEventReference adminOutlookRef)
        {
            string dbName = tenant.DBName;
            IDBRepository<DAL.Models.OutlookEventReference> outlookObjReferecenRepository = new DBRepository<DAL.Models.OutlookEventReference>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var refObj = await outlookObjReferecenRepository.GetSingle(x => x.OutlookEventId == notification.resourceData.id);

            if (refObj != null && refObj.ModuleId != 0 && refObj.RecordId != 0 && !string.IsNullOrEmpty(refObj.Organizer) && !string.IsNullOrEmpty(userName) && refObj.Organizer.ToLower() == userName.ToLower())
            {
                bool recordDeleted = false; 
                //if only the webhook is triggered for the same organizer of the event, then do the deletion

                if (refObj.ModuleId == (int)ModuleIdConstants.ORDER)
                {
                    IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var orderObj = await orderRepository.GetById(refObj.RecordId);
                    if (orderObj != null)
                    {
                        orderObj.IsDeletedOnOutlook = true;
                        await orderRepository.Update(orderObj);
                        // await orderRepository.Delete(orderObj);

                        recordDeleted = true;
                    }
                }
                else if (refObj.ModuleId == (int)ModuleIdConstants.ORDER_PLAN)
                {
                    //IDBRepository<OrderPlan> orderPlanRepository = new DBRepository<OrderPlan>(_configuration, _backgroundActionsManager, dbName);
                    //var orderPlanObj = await orderPlanRepository.GetById(refObj.RecordId);
                    //if (orderPlanObj != null)
                    //{
                    //    IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, dbName);
                    //    var orderObj = await orderRepository.GetById(refObj.RecordId);
                    //    if (orderObj != null)
                    //    {
                    //        //
                    //    }
                    //}

                    recordDeleted = true;
                }
                else if (refObj.ModuleId == (int)ModuleIdConstants.APPOINTMENT)
                {
                    IDBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var appointmentObj = await appointmentRepository.GetById(refObj.RecordId);
                    if (appointmentObj != null)
                    {
                        await appointmentRepository.Delete(appointmentObj);

                        IDBRepository<AppointmentOccurrence> _appointmentRecurrentRepository = new DBRepository<AppointmentOccurrence>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        //delete recurrence if any
                        var recurrences = await _appointmentRecurrentRepository.GetMultiple(x => x.AppointmentId == appointmentObj.Id);
                        if (recurrences != null && recurrences.Any())
                        {
                            foreach (var item in recurrences)
                            {
                                await _appointmentRecurrentRepository.Delete(item);
                            }
                        }

                        recordDeleted = true;
                    }
                }

                if (recordDeleted)
                {
                    // delete the refObj 
                    await outlookObjReferecenRepository.Delete(refObj); 

                    //Delete from admin outlook event reference table
                    if (adminOutlookRef != null)
                    {
                        await _adminOutlookEventReferenceRepository.Delete(adminOutlookRef);
                    }
                }
            }
        }

        private async Task createOrUpdateEvent(string userName, Microsoft.Graph.Event outlookEvent, SharePointCredential sharePointCredential, Tenant tenant, DAL.AdminModels.OutlookEventReference adminOutlookEventReference)
        {
            try
            {
                if (outlookEvent != null)//if only the event's organizer is same as the owner of the webhook the sync it, this is to avoid duplications
                {

                    string dbName = tenant.DBName;
                    _logger.LogInfo($"Outlook event Obj: {JsonConvert.SerializeObject(outlookEvent)}");

                    IDBRepository<DAL.Models.User> usersRepository = new DBRepository<DAL.Models.User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var users = await usersRepository.GetAllWithProjection<DTO_UserSimpliedModelWithUserNameAndOutlookEmail>();

                    var userObjOfCurrentWebhook = users.FirstOrDefault(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == userName.ToLower());
                    if (userObjOfCurrentWebhook != null && outlookEvent.Organizer != null && outlookEvent.Organizer.EmailAddress != null
                        && !string.IsNullOrEmpty(outlookEvent.Organizer.EmailAddress.Address) && userObjOfCurrentWebhook.UserName.ToLower() != outlookEvent.Organizer.EmailAddress.Address.ToLower())
                    {
                        string customerDomainFromEmail = outlookEvent.Organizer.EmailAddress.Address.Split("@")[1];
                        //if the user is found and is not the orgnizer of the event, then skip it
                        if (!string.IsNullOrEmpty(customerDomainFromEmail) && tenant.CustomerDomain.ToLower() == customerDomainFromEmail.ToLower())
                        {
                            return;
                        }
                    }

                    IDBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    IDBRepository<SystemConfiguration> systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);


                    IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                    IDBRepository<DAL.Models.OutlookEventReference> outlookObjReferecenRepository = new DBRepository<DAL.Models.OutlookEventReference>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    IDBRepository<AppointmentOccurrence> _appointmentRecurrentRepository = new DBRepository<AppointmentOccurrence>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    IDBRepository<CalendarMeetingType> _calendarMeetingTypeRepository = new DBRepository<CalendarMeetingType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    CalendarMeetingType defaultMeetingType = await _calendarMeetingTypeRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                    if (defaultMeetingType == null)
                    {
                        defaultMeetingType = await _calendarMeetingTypeRepository.GetSingle(x => x.Id != 0);
                    }


                    TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
                    if (systemConfig != null)
                    {
                        if (!string.IsNullOrEmpty(systemConfig.Timezone))
                        {
                            _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                        }
                    }

                    DateTime appointmentStartDate = DateTime.Today;
                    string appointmentStartAt = string.Empty;
                    string appointmentEndAt = string.Empty;

                    if (outlookEvent.Start != null)
                    {
                        DateTime? startDate = CommonHelper.ParseStringToDate(outlookEvent.Start.DateTime);
                        if (startDate != null)
                        {
                            var date = TimeZoneInfo.ConvertTimeFromUtc(startDate.Value, _headerTimeZone);
                            appointmentStartDate = date.Date;
                            appointmentStartAt = date.ToString("HH:mm");
                        }
                    }

                    if (outlookEvent.End != null)
                    {
                        DateTime? endDate = CommonHelper.ParseStringToDate(outlookEvent.End.DateTime);
                        if (endDate != null)
                        {
                            var date = TimeZoneInfo.ConvertTimeFromUtc(endDate.Value, _headerTimeZone);
                            appointmentEndAt = date.ToString("HH:mm");
                        }
                    }

                    var refObjId = await dBProcedureRepository.UpsertOutlookEventReference(outlookEvent.Id, outlookEvent.ICalUId, 0, 0, outlookEvent.Subject, userName, appointmentStartDate, appointmentStartAt, appointmentEndAt);
                    var refObj = await outlookObjReferecenRepository.GetById(refObjId);
                    bool isNew = false;
                    if (refObj.ModuleId == 0)
                    {
                        isNew = true;
                    }

                    if (!isNew)
                    {
                        if (refObj.ModuleId == (int)ModuleIdConstants.ORDER)
                        {
                            IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var orderObj = await orderRepository.GetById(refObj.RecordId);
                            if (orderObj != null)
                            {
                                orderObj = mapOrderFromEvent(orderObj, outlookEvent, systemConfig, users);
                                await orderRepository.Update(orderObj);

                                //clear all ResourcePlanning entries, so they will be created again!. Only if it is not occuring on specific days
                                if (orderObj.OccurOnSpecificDays == null || !(bool)orderObj.OccurOnSpecificDays)
                                {
                                    IDBRepository<ResourcePlanning> resourcePlanningRepository = new DBRepository<ResourcePlanning>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    await resourcePlanningRepository.DeleteMultiple(x => x.OrderId == orderObj.Id);
                                }
                            }
                        }
                        else if (refObj.ModuleId == (int)ModuleIdConstants.ORDER_PLAN)
                        {
                            IDBRepository<OrderPlan> orderPlanRepository = new DBRepository<OrderPlan>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<ResourcePlanning> resourcePlanningRepository = new DBRepository<ResourcePlanning>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var orderPlanObj = await orderPlanRepository.GetById(refObj.RecordId);
                            if (orderPlanObj != null)
                            {
                                orderPlanObj = mapOrderPlanFromEvent(orderPlanObj, outlookEvent, systemConfig);
                                await orderPlanRepository.Update(orderPlanObj);

                                var existingMatchingEvent = await resourcePlanningRepository.GetSingle(x => (x.OrderId == orderPlanObj.OrderId) && (x.EmployeeId == orderPlanObj.EmployeeId) && (x.DateOn.Date == orderPlanObj.DateOn.Date));
                                if (existingMatchingEvent != null)
                                {
                                    existingMatchingEvent.StartAt = orderPlanObj.StartAt;
                                    existingMatchingEvent.EndAt = orderPlanObj.EndAt;
                                    existingMatchingEvent.DateOn = orderPlanObj.DateOn;
                                    await resourcePlanningRepository.Update(existingMatchingEvent);
                                }
                            }

                        }
                        else if (refObj.ModuleId == (int)ModuleIdConstants.APPOINTMENT)
                        {
                            var appointmentObj = await appointmentRepository.GetById(refObj.RecordId);
                            if (appointmentObj != null)
                            {
                                appointmentObj = mapEventToAppointment(tenant, appointmentObj, outlookEvent, systemConfig, userName, users, defaultMeetingType);
                                appointmentObj.UpdatedOn = DateTime.Now;

                                if (refObj.ICalUId != outlookEvent.ICalUId)
                                {
                                    //update the icalUId once 
                                    refObj.ICalUId = outlookEvent.ICalUId;
                                    refObj.OutlookEventId = outlookEvent.Id;
                                    await outlookObjReferecenRepository.Update(refObj);

                                    //set the new icalUId in the appointment as well
                                    appointmentObj.ICalUId = outlookEvent.ICalUId;
                                    appointmentObj.OutlookEventId = outlookEvent.Id;
                                }

                                await appointmentRepository.Update(appointmentObj);

                                //sync all the recurrences
                                if (appointmentObj.IsRecurrent)
                                {
                                    await CreateOrUpdateRecurrentEvents(_appointmentRecurrentRepository, sharePointCredential.AccessToken, appointmentObj, outlookEvent, userName, systemConfig);
                                }
                            }
                        }
                    }
                    else
                    {
                        //it is a new appointment created directly on outlook add it as a new appointment
                        var newAppointmentId = await dBProcedureRepository.UpsertAppointment(outlookEvent.ICalUId, DateTime.Now, 0, DateTime.Now, 0, false, false);
                        Appointment appointment = await appointmentRepository.GetById(newAppointmentId);
                        appointment.CreatedOn = DateTime.Now;
                        appointment.UpdatedOn = DateTime.Now;
                        appointment = mapEventToAppointment(tenant, appointment, outlookEvent, systemConfig, userName, users, defaultMeetingType);
                        appointment = await appointmentRepository.Update(appointment);

                        //sync all the recurrences
                        if (appointment.IsRecurrent)
                        {
                            await CreateOrUpdateRecurrentEvents(_appointmentRecurrentRepository, sharePointCredential.AccessToken, appointment, outlookEvent, userName, systemConfig);
                        }

                        //Update outlook references
                        DAL.AdminModels.OutlookEventReference adminOutlookRef = new DAL.AdminModels.OutlookEventReference();
                        adminOutlookRef.Id = adminOutlookEventReference.Id;
                        adminOutlookRef.TenantId = tenant.Id;
                        adminOutlookRef.OutlookEventId = outlookEvent.Id;
                        await _adminOutlookEventReferenceRepository.Update(adminOutlookRef);

                        //update outlook reference in tenant
                        DAL.Models.OutlookEventReference outlookRef = new DAL.Models.OutlookEventReference();
                        outlookRef.Id = refObjId;
                        outlookRef.RecordId = appointment.Id;
                        outlookRef.ModuleId = (int)ModuleIdConstants.APPOINTMENT;
                        outlookRef.OutlookEventId = outlookEvent.Id;
                        outlookRef.Organizer = userName;
                        outlookRef.ICalUId = outlookEvent.ICalUId;
                        await outlookObjReferecenRepository.Update(outlookRef);
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError("createEvent() - " + ex.ToString());
            }

        }

        //whatever logic changes done here , need to be done in OutlookServices as well
        public async Task CreateOrUpdateRecurrentEvents(IDBRepository<AppointmentOccurrence> _appointmentRecurrentRepository,
            string accessToken, Appointment appointment, Microsoft.Graph.Event mainEvent, string username, SystemConfiguration systemConfig)

        {
            if (mainEvent.Recurrence != null)
            {
                var outlookOccurences = await _secondarySharePointGraphServices.ReadAllOccurrences(accessToken, mainEvent, username);

                TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
                if (systemConfig != null)
                {
                    if (!string.IsNullOrEmpty(systemConfig.Timezone))
                    {
                        _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                    }
                }

                // List<int> allExistingIds = new List<int>();
                List<int> newOccurenceIds = new List<int>();

                _logger.LogInfo("Main event id: " + mainEvent.Id);
                var oldOccurences = await _appointmentRecurrentRepository.GetMultiple(x => x.AppointmentId == appointment.Id);

                var newRecurrences = new List<AppointmentOccurrence>();
                foreach (var eventObj in outlookOccurences)
                {
                    _logger.LogInfo("Occurence event : " + JsonConvert.SerializeObject(eventObj));

                    DateTime? eventStartDateTime = null;
                    if (eventObj.Start != null)
                    {
                        eventStartDateTime = CommonHelper.ParseStringToDate(eventObj.Start.DateTime);
                        if (eventStartDateTime != null)
                        {
                            eventStartDateTime = TimeZoneInfo.ConvertTimeFromUtc(eventStartDateTime.Value, _headerTimeZone);
                        }
                    }
                    DateTime? eventEndDateTime = null;
                    if (eventObj.End != null)
                    {
                        eventEndDateTime = CommonHelper.ParseStringToDate(eventObj.End.DateTime);
                        if (eventEndDateTime != null)
                        {
                            eventEndDateTime = TimeZoneInfo.ConvertTimeFromUtc(eventEndDateTime.Value, _headerTimeZone);
                        }
                    }

                    // Outlook creates a new set of occurrence events based on the modifications made
                    var newOcurrance = new AppointmentOccurrence
                    {
                        Name = eventObj.Subject,
                        Description = eventObj.Body != null ? eventObj.Body.Content : string.Empty,
                        AppointmentId = appointment.Id,
                        OutlookEventId = eventObj.Id,
                        StartDate = eventStartDateTime.Value,
                        EndDate = eventEndDateTime.Value,
                        CreatedOn = DateTime.Now,
                        UpdatedOn = DateTime.Now,
                        CreatedBy = -1,
                        UpdatedBy = -1
                    };

                    if (eventObj.Location != null && !string.IsNullOrEmpty(eventObj.Location.DisplayName))
                    {
                        newOcurrance.MeetingLocation = eventObj.Location.DisplayName;
                    }

                    // exist in old occurence
                    var oldOccurence = oldOccurences.FirstOrDefault(x => x.StartDate.Value.Date == eventStartDateTime.Value.Date);
                    if (oldOccurence != null)
                    {
                        newOcurrance.Status = oldOccurence.Status;
                    }

                    newRecurrences.Add(newOcurrance);
                }

                await _appointmentRecurrentRepository.AddMultiple(newRecurrences);

                // delete old occurences
                if (oldOccurences != null && oldOccurences.Any())
                {
                    foreach (var oldOccurence in oldOccurences)
                    {
                        await _appointmentRecurrentRepository.Delete(oldOccurence);
                    }
                }


            }
            else
            {
                throw new Exception("Outlook event object is missing recurrence value!");
            }
        }

        //public async Task SyncOrderResourcePlannings(Order order, string dbName)
        //{
        //    if (order.StartDate != null)
        //    {
        //        IDBRepository<ResourcePlanning> _resourcePlanningRepository = new DBRepository<ResourcePlanning>(_configuration, _backgroundActionsManager, dbName);
        //        IDBRepository<DAL.Models.User> _usersRepository = new DBRepository<DAL.Models.User>(_configuration, _backgroundActionsManager, dbName);
        //        IDBRepository<OrderPlan> _orderPlanRepository = new DBRepository<OrderPlan>(_configuration, _backgroundActionsManager, dbName);

        //        var allResourcePlannings = await _resourcePlanningRepository.GetMultiple(x => x.OrderId == order.Id);
        //        var updatedResourcePlanningIds = new List<int>();

        //        var orderUserIds = await getInvolvedEmployeesIdsFromOrder(order, dbName);
        //        if (orderUserIds != null && orderUserIds.Any())
        //        {
        //            var startDate = order.StartDate;
        //            var endDate = order.EndDate;

        //            if (endDate == null)
        //            {
        //                endDate = startDate;
        //            }

        //            if (startDate.Value.Date <= endDate.Value.Date)
        //            {

        //                var users = await _usersRepository.GetMultiple(x => orderUserIds.Contains(x.Id));

        //                if (users != null && users.Any())
        //                {
        //                    if (order.OccurOnSpecificDays == true)
        //                    {
        //                        var allPlannedDates = await _orderPlanRepository.GetMultiple(x => x.OrderId == order.Id);
        //                        if (allPlannedDates != null && allPlannedDates.Any())
        //                        {
        //                            foreach (var item in allPlannedDates)
        //                            {
        //                                var userObj = users.FirstOrDefault(x => x.Id == item.EmployeeId);
        //                                if (userObj != null)
        //                                {
        //                                    var resourcePlanObj = allResourcePlannings.FirstOrDefault(x => x.EmployeeId == item.EmployeeId && x.DateOn.Date == item.DateOn.Date);
        //                                    if (resourcePlanObj != null)
        //                                    {
        //                                        resourcePlanObj.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
        //                                        resourcePlanObj.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

        //                                        resourcePlanObj = await _resourcePlanningRepository.Update(resourcePlanObj);

        //                                        updatedResourcePlanningIds.Add(resourcePlanObj.Id);

        //                                    }
        //                                    else
        //                                    {
        //                                        resourcePlanObj = new ResourcePlanning();
        //                                        resourcePlanObj.DateOn = item.DateOn.Date;

        //                                        resourcePlanObj.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
        //                                        resourcePlanObj.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

        //                                        resourcePlanObj.OrderId = order.Id;
        //                                        resourcePlanObj.EmployeeId = item.EmployeeId ?? 0;

        //                                        resourcePlanObj = await _resourcePlanningRepository.Add(resourcePlanObj);

        //                                        updatedResourcePlanningIds.Add(resourcePlanObj.Id);
        //                                    }
        //                                }
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        var allDates = CommonHelper.GetAllBetweenDates((DateTime)startDate, (DateTime)endDate);
        //                        if (allDates != null && allDates.Any())
        //                        {
        //                            foreach (var item in allDates)
        //                            {
        //                                foreach (var user in users)
        //                                {
        //                                    var resourcePlanObj = allResourcePlannings.FirstOrDefault(x => x.OrderId == order.Id && x.EmployeeId == user.Id && x.DateOn.Date == item.Date);
        //                                    if (resourcePlanObj != null)
        //                                    {
        //                                        resourcePlanObj.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
        //                                        resourcePlanObj.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

        //                                        resourcePlanObj = await _resourcePlanningRepository.Update(resourcePlanObj);

        //                                        updatedResourcePlanningIds.Add(resourcePlanObj.Id);
        //                                    }
        //                                    else
        //                                    {
        //                                        resourcePlanObj = new ResourcePlanning();
        //                                        resourcePlanObj.DateOn = item.Date.Date;

        //                                        resourcePlanObj.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
        //                                        resourcePlanObj.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

        //                                        resourcePlanObj.OrderId = order.Id;
        //                                        resourcePlanObj.EmployeeId = user.Id;

        //                                        resourcePlanObj = await _resourcePlanningRepository.Add(resourcePlanObj);

        //                                        updatedResourcePlanningIds.Add(resourcePlanObj.Id);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        if (updatedResourcePlanningIds != null && updatedResourcePlanningIds.Any())
        //        {
        //            // 
        //            var unUsedResourcePlanIds = new List<int>();
        //            foreach (var resourcePlan in allResourcePlannings)
        //            {
        //                if (!updatedResourcePlanningIds.Contains(resourcePlan.Id))
        //                {
        //                    unUsedResourcePlanIds.Add(resourcePlan.Id);
        //                }
        //            }
        //            if (unUsedResourcePlanIds != null && unUsedResourcePlanIds.Any())
        //            {
        //                await _resourcePlanningRepository.DeleteMultiple(x => unUsedResourcePlanIds.Contains(x.Id));
        //            }
        //        }
        //    }
        //}

        //private async Task<List<int>> getInvolvedEmployeesIdsFromOrder(Order order, string dbName)
        //{
        //    var orderUserIds = new List<int>();

        //    IDBRepository<SystemConfiguration> _systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, dbName);
        //    var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
        //    var includeProjectLeaderAlsoInMyOrders = (systemConfig != null && systemConfig.Include_ProjectLeader_Also_In_MyOrders == true);

        //    if (!string.IsNullOrEmpty(order.Responsible_Status))
        //    {
        //        var responsible = JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status);
        //        if (responsible != null && responsible.state == 2)  // #20233: 2 - ongoing state
        //        {

        //        }
        //        orderUserIds.Add(order.Responsible_Id ?? 0);
        //    }

        //    if (!string.IsNullOrEmpty(order.Participant_Status))
        //    {
        //        var participants = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
        //        if (participants != null && participants.Any())
        //        {
        //            var ongoingParticipants = participants.Where(x => x.state == 2).Select(x => x.userid); // #20233: 2 - ongoing state
        //            orderUserIds.AddRange(ongoingParticipants);
        //        }
        //    }

        //    if (includeProjectLeaderAlsoInMyOrders && (order.ProjectLead_Id != null && order.ProjectLead_Id > 0))
        //    {
        //        orderUserIds.Add(order.ProjectLead_Id ?? 0);
        //    }

        //    return orderUserIds;
        //}


        private Order mapOrderFromEvent(Order order, Microsoft.Graph.Event eventObj, SystemConfiguration systemConfig, IEnumerable<DTO_UserSimpliedModelWithUserNameAndOutlookEmail> users)
        {
            if (string.IsNullOrEmpty(order.Name))
            {
                order.Name = eventObj.Subject;
            }
            else
            {
                // handling added for sync order name
                if (!string.IsNullOrEmpty(eventObj.Subject) && order.Number != null && order.Number > 0)
                {
                    var orderNumberPrefix = $"{order.Number} - ";
                    if (eventObj.Subject.StartsWith(orderNumberPrefix))
                    {
                        order.Name = eventObj.Subject.Replace(orderNumberPrefix, "");
                    }
                }
            }

            if (eventObj.Body != null)
            {
                order.Description = eventObj.Body.Content ?? order.Description;
            }

            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
            if (systemConfig != null)
            {
                if (!string.IsNullOrEmpty(systemConfig.Timezone))
                {
                    _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                }
            }

            if (eventObj.Start != null)
            {
                DateTime? startDate = CommonHelper.ParseStringToDate(eventObj.Start.DateTime);
                if (startDate != null)
                {
                    var date = TimeZoneInfo.ConvertTimeFromUtc(startDate.Value, _headerTimeZone);
                    order.StartDate = date.Date;
                    order.StartAt = date.ToString("HH:mm");
                }
            }

            if (eventObj.End != null)
            {
                DateTime? endDate = CommonHelper.ParseStringToDate(eventObj.End.DateTime);
                if (endDate != null)
                {
                    var date = TimeZoneInfo.ConvertTimeFromUtc(endDate.Value, _headerTimeZone);
                    order.EndDate = date.Date;
                    order.EndAt = date.ToString("HH:mm");
                }
            }

            //8.3.2024 since we saw issue with participants getting removed in termo team, I am commenting out the following code

            //if (eventObj.Attendees != null && eventObj.Attendees.Count() > 0)
            //{
            //    List<int> participants = new List<int>();
            //    List<OrderStateModel> participantsStates = new List<OrderStateModel>();
            //    foreach (var attendee in eventObj.Attendees)
            //    {
            //        if (attendee.EmailAddress != null && !string.IsNullOrEmpty(attendee.EmailAddress.Address))
            //        {
            //            var email = attendee.EmailAddress.Address.ToLower();
            //            var userObj = users.FirstOrDefault(x => (!string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email)
            //                                                    || (!string.IsNullOrEmpty(x.OutlookEmailAddress) && x.OutlookEmailAddress.ToLower() == email)
            //                                                    );
            //            if (userObj != null)
            //            {
            //                participants.Add(userObj.Id);
            //                participantsStates.Add(new OrderStateModel() { userid = userObj.Id });
            //            }
            //        }
            //    }
            //    if (participants.Count() > 0)
            //    {
            //        order.Participant = JsonConvert.SerializeObject(participants);
            //        order.Participant_Status = JsonConvert.SerializeObject(participantsStates);
            //    }
            //}

            return order;
        }

        private OrderPlan mapOrderPlanFromEvent(OrderPlan orderPlan, Microsoft.Graph.Event eventObj, SystemConfiguration systemConfig)
        {
            if (eventObj.Body != null)
            {
                orderPlan.Comments = eventObj.BodyPreview ?? orderPlan.Comments;
            }

            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
            if (systemConfig != null)
            {
                if (!string.IsNullOrEmpty(systemConfig.Timezone))
                {
                    _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                }
            }

            if (eventObj.Start != null)
            {
                DateTime? startDate = CommonHelper.ParseStringToDate(eventObj.Start.DateTime);
                if (startDate != null)
                {
                    var date = TimeZoneInfo.ConvertTimeFromUtc(startDate.Value, _headerTimeZone);
                    orderPlan.DateOn = date.Date;
                    orderPlan.StartAt = date.ToString("HH:mm");
                }
            }

            if (eventObj.End != null)
            {
                DateTime? endDate = CommonHelper.ParseStringToDate(eventObj.End.DateTime);
                if (endDate != null)
                {
                    var date = TimeZoneInfo.ConvertTimeFromUtc(endDate.Value, _headerTimeZone);
                    // orderPlan.DateOn = date.Date;
                    orderPlan.EndAt = date.ToString("HH:mm");
                }
            }

            return orderPlan;
        }

        private Appointment mapEventToAppointment(Tenant tenant, Appointment appointment, Microsoft.Graph.Event eventObj, SystemConfiguration systemConfig, string currentUserName,
            IEnumerable<DTO_UserSimpliedModelWithUserNameAndOutlookEmail> users, CalendarMeetingType defaultMeetingType)
        {

            if ((appointment.Type == null || appointment.Type == 0) && defaultMeetingType != null)
            {
                appointment.Type = defaultMeetingType.Id;
            }

            appointment.Name = eventObj.Subject ?? appointment.Name;
            if (eventObj.Body != null)
            {
                appointment.Description = eventObj.Body.Content ?? appointment.Description;
            }

            appointment.IsAllDayEvent = eventObj.IsAllDay;

            if (eventObj.Location != null && !string.IsNullOrEmpty(eventObj.Location.DisplayName))
            {
                appointment.MeetingLocation = eventObj.Location.DisplayName;
            }

            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
            if (systemConfig != null)
            {
                if (!string.IsNullOrEmpty(systemConfig.Timezone))
                {
                    _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                }
            }

            if (eventObj.Start != null)
            {
                DateTime? startDate = CommonHelper.ParseStringToDate(eventObj.Start.DateTime);
                if (startDate != null)
                {
                    var date = TimeZoneInfo.ConvertTimeFromUtc(startDate.Value, _headerTimeZone);
                    appointment.StartDate = date.Date;
                    appointment.StartAt = date.ToString("HH:mm");
                }
            }

            if (eventObj.End != null)
            {
                DateTime? endDate = CommonHelper.ParseStringToDate(eventObj.End.DateTime);
                if (endDate != null)
                {
                    var date = TimeZoneInfo.ConvertTimeFromUtc(endDate.Value, _headerTimeZone);
                    appointment.EndDate = date.Date;
                    appointment.EndAt = date.ToString("HH:mm");
                }
            }

            if (appointment.IsAllDayEvent == true)
            {
                if (appointment.StartDate != null && appointment.EndDate != null && appointment.EndDate.Value.Date > appointment.StartDate.Value.Date)
                {
                    appointment.EndDate = appointment.EndDate.Value.AddDays(-1);
                }
            }

            if (eventObj != null && eventObj.Organizer != null && eventObj.Organizer.EmailAddress != null && !string.IsNullOrEmpty(eventObj.Organizer.EmailAddress.Address))
            {
                appointment.OrganizerEmailAddress = eventObj.Organizer.EmailAddress.Address.ToLower();
                var userObj = users.FirstOrDefault(x => (!string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == appointment.OrganizerEmailAddress)
                                                           || (!string.IsNullOrEmpty(x.OutlookEmailAddress) && x.OutlookEmailAddress.ToLower() == appointment.OrganizerEmailAddress)
                                                           );
                if (userObj != null)
                {
                    appointment.OrganizerEmailAddress = userObj.UserName.ToLower();
                    appointment.AppointmentFor = userObj.Id;
                }

                string customerDomainFromEmail = appointment.OrganizerEmailAddress.Split("@")[1];
                if (!string.IsNullOrEmpty(customerDomainFromEmail) && tenant.CustomerDomain.ToLower() != customerDomainFromEmail.ToLower())
                {
                    appointment.IsReadOnly = true;
                }
            }

            //set attendees
            if (eventObj.Attendees != null && eventObj.Attendees.Count() > 0)
            {
                List<int> attendees = new List<int>();
                List<string> externalAttendees = new List<string>();

                foreach (var attendee in eventObj.Attendees)
                {
                    if (attendee.EmailAddress != null && !string.IsNullOrEmpty(attendee.EmailAddress.Address))
                    {
                        var email = attendee.EmailAddress.Address.ToLower();
                        var currentUserObj = users.FirstOrDefault(x => (!string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email)
                                                                        || (!string.IsNullOrEmpty(x.OutlookEmailAddress) && x.OutlookEmailAddress.ToLower() == email)
                                                                        );
                        if (currentUserObj != null)
                        {
                            var canAddUserAsAttendee = true;
                            if (!string.IsNullOrEmpty(currentUserName) && currentUserName.ToLower() == email && eventObj.IsCancelled == true)
                            {
                                canAddUserAsAttendee = false;
                            }

                            if (canAddUserAsAttendee)
                            {
                                attendees.Add(currentUserObj.Id);
                            }
                        } else
                        {
                            if (!externalAttendees.Contains(email))
                            {
                                externalAttendees.Add(email);
                            }
                        }
                    }
                }
                if (attendees.Any())
                {
                    appointment.Responsible = JsonConvert.SerializeObject(attendees);
                }

                if (externalAttendees.Any())
                {
                    appointment.ExternalAttendees = JsonConvert.SerializeObject(externalAttendees);
                }
            }

            if (eventObj.Recurrence != null && eventObj.Recurrence.Pattern != null)
            {
                var outlookEventPattern = eventObj.Recurrence.Pattern;
                appointment.IsRecurrent = true;
                int interval = (int)outlookEventPattern.Interval;
                appointment.RecurrentInterval = interval;
                switch (outlookEventPattern.Type)
                {
                    case RecurrencePatternType.Daily:
                        appointment.RecurrentType = BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_DAY;
                        break;
                    case RecurrencePatternType.AbsoluteMonthly:
                        appointment.RecurrentType = BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_MONTH;
                        break;
                    case RecurrencePatternType.Weekly:
                        appointment.RecurrentType = BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_WEEK;
                        break;
                    default:
                        break;
                }
                if (outlookEventPattern.DaysOfWeek != null)
                {
                    var period = outlookEventPattern.DaysOfWeek.Select(MapToDayOfWeek);
                    if (period.Any())
                    {
                        appointment.RecurrentPeriod = JsonConvert.SerializeObject(period);
                    }
                }
                if (eventObj.Recurrence.Range != null)
                {
                    var outlookEventRange = eventObj.Recurrence.Range;
                    var date = outlookEventRange.EndDate;
                    appointment.RecurrentUntil = new DateTime(date.Year, date.Month, date.Day);
                }
            }
            if (eventObj.Sensitivity != null && eventObj.Sensitivity == Sensitivity.Private)
            {
                appointment.IsPrivate = true;
            }

            return appointment;
        }

        static int MapToDayOfWeek(Microsoft.Graph.DayOfWeek value)
        {
            return (int)value;
        }

    }
}