using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web;
using TimeZoneConverter;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class GraphWebhooksClientController : ControllerBase
    {
        private readonly IAdminDBRepository<Tenant> _tenantRepo;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly ISharePointTokenServices _sharePointTokenServices;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;
        public GraphWebhooksClientController(
            IAdminDBRepository<Tenant> tenantRepo,
            ILoggerManager logger,
            IConfiguration configuration,
            ISharePointTokenServices sharePointTokenServices,
            ISecondarySharePointGraphServices secondarySharePointGraphServices)
        {
            _tenantRepo = tenantRepo;
            _logger = logger;
            _configuration = configuration;
            _sharePointTokenServices = sharePointTokenServices;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
        }

        [HttpPost]
        [Route("event")]
        public async Task<ActionResult<string>> EventActions(
           [FromServices] IAdminDBRepository<Tenant> tenantRepository,
           string validationToken)
        {
            _logger.LogInfo("event action from webhook is called!");

            if (!string.IsNullOrEmpty(validationToken))
            {
                return HttpUtility.UrlDecode(validationToken);
            }
            else
            {
                try
                {
                    using (var inputStream = new System.IO.StreamReader(Request.Body))
                    {
                        var body = inputStream.ReadToEnd();
                        if (!string.IsNullOrEmpty(body))
                        {
                            MSGraphWebhookNotificationResponse notificationResponse = JsonConvert.DeserializeObject<MSGraphWebhookNotificationResponse>(body);
                            _logger.LogInfo($"Outlook webhook is called! content: " + JsonConvert.SerializeObject(notificationResponse));

                            var tenants = await tenantRepository.GetMultiple(x => x.IsActive == true); // && x.DoOutlookSync
                            foreach (var notification in notificationResponse.value)
                            {
                                try
                                {
                                    var tenantAndUserIdObj = JsonConvert.DeserializeObject<TenantIdAndUserName>(notification.clientState);
                                    if (tenantAndUserIdObj != null)
                                    {
                                        var tenant = await _tenantRepo.GetSingle(x => x.Id == tenantAndUserIdObj.TenantId);
                                        if (tenant != null)
                                        {
                                            if (notification.changeType == "deleted")
                                            {
                                                await deleteEvent(tenant, notification);
                                            }
                                            else
                                            {
                                                //create or update
                                                /*lock (_lockObject)
                                                {*/
                                                await createOrUpdateEvent(tenant, tenantAndUserIdObj.UserName, notification);
                                                //}
                                            }
                                        }
                                    }

                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError(ex.ToString());
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.ToString());
                }
            }
            //object obj,
            return StatusCode(202);
        }

        private async Task deleteEvent(Tenant tenant, MSGraphWebhookNotification notification)
        {
            string dbName = tenant.DBName;
            IDBRepository<DAL.Models.OutlookEventReference> outlookObjReferecenRepository = new DBRepository<DAL.Models.OutlookEventReference>(_configuration, dbName);
            var refObj = await outlookObjReferecenRepository.GetSingle(x => x.OutlookEventId == notification.resourceData.id);
            if (refObj != null)
            {
                if (refObj.ModuleId == (int)ModuleIdConstants.ORDER)
                {
                    IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, dbName);
                    var orderObj = await orderRepository.GetById(refObj.RecordId);
                    if (orderObj != null)
                    {
                        await orderRepository.Delete(orderObj);
                    }

                }
                else if (refObj.ModuleId == (int)ModuleIdConstants.APPOINTMENT)
                {
                    IDBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(_configuration, dbName);
                    var appointmentObj = await appointmentRepository.GetById(refObj.RecordId);
                    if (appointmentObj != null)
                    {
                        await appointmentRepository.Delete(appointmentObj);
                    }
                }
            }
        }

        private async Task createOrUpdateEvent(Tenant tenant, string userName, MSGraphWebhookNotification notification)
        {
            try
            {
                string dbName = tenant.DBName;
                IDBRepository<DAL.Models.OutlookEventReference> outlookObjReferecenRepository = new DBRepository<DAL.Models.OutlookEventReference>(_configuration, dbName);
                var refObj = await outlookObjReferecenRepository.GetSingle(x => x.OutlookEventId == notification.resourceData.id);
                if (refObj != null)
                {
                    var sharePointCredential = await _sharePointTokenServices.MakeSureUserTokens(userName);
                    if (sharePointCredential != null)
                    {
                        var eventObj = await _secondarySharePointGraphServices.GetEvent(sharePointCredential.AccessToken, notification.resourceData.id);
                        if (eventObj != null)
                        {
                            if (refObj.ModuleId == (int)ModuleIdConstants.ORDER)
                            {
                                IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, dbName);
                                var orderObj = await orderRepository.GetById(refObj.RecordId);
                                if (orderObj != null)
                                {
                                    mapFromEvent(orderObj, eventObj);
                                }

                            }
                            else if (refObj.ModuleId == (int)ModuleIdConstants.APPOINTMENT)
                            {
                                IDBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(_configuration, dbName);
                                var appointmentObj = await appointmentRepository.GetById(refObj.RecordId);
                                if (appointmentObj != null)
                                {
                                    //
                                }
                            }
                        }


                    }
                    
                }

            }
            catch (Exception ex)
            {
                _logger.LogError("createEvent() - " + ex.ToString());
            }

        }

        private Order mapFromEvent(Order order, Microsoft.Graph.Event eventObj)
        {
            /*var eventObj = await _secondarySharePointGraphServices.GetEvent(accessTokenObj.AccessToken, notification.resourceData.id);
            if (eventObj != null)
            {

                string currentUserEmail = currentUserObj != null ? currentUserObj.Email : string.Empty;
                if (eventObj.Organizer != null && eventObj.Organizer.EmailAddress != null
                    && !string.IsNullOrEmpty(eventObj.Organizer.EmailAddress.Address)
                    && eventObj.Organizer.EmailAddress.Address.ToLower() == currentUserEmail.ToLower())
                //if only the event organizer is the current user then sync it
                {
                    IDBRepository<Module> modulesRepository = new DBRepository<Module>(connString, dbName);
                    var moduleObj = await modulesRepository.GetSingle(x => x.Name == DefaultModules.EVENT);
                    if (moduleObj != null)
                    {
                        IDataRepository dataRepository = new DataRepository(connString, dbName);
                        IDBRepository<OutlookObjectReference> outlookObjReferecenRepository = new DBRepository<OutlookObjectReference>(connString, dbName);
                        //IDBRepository<SystemConfiguration> systemConfigurationRepository = new DBRepository<SystemConfiguration>(connString, dbName);
                        IDynamicAdminRepository<UserLicense> userLicenseRepository = new DynamicAdminRepository<UserLicense>(_configuration);
                        var allUsers = await usersRepository.GetAll();
                        string timeZone = "Pacific Standard Time";
                        // var systemConfig = systemConfigurationRepository.GetSingle(x => !string.IsNullOrEmpty(x._id));
                        var systemConfig = await userLicenseRepository.GetSingle(x => x.CustomerDomain == tenant.CustomerDomain);
                        if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.TimeZone))
                        {
                            timeZone = systemConfig.TimeZone;
                        }
                        var timeZoneInfo = TZConvert.GetTimeZoneInfo(timeZone);

                        var refObj = await outlookObjReferecenRepository.GetSingle(x => x.ModuleId == moduleObj._id && x.ICalUid == eventObj.ICalUId);
                        ModuleData moduleData = new ModuleData();
                        moduleData.Data = new Dictionary<string, object>();
                        moduleData.Permissions = moduleObj.Permissions;
                        if (refObj != null)
                        {
                            var moduleDataObj = await dataRepository.GetSingle(moduleObj.Name, x => x._id == refObj.ModuleObjId);
                            if (moduleDataObj != null)
                            {
                                moduleData = moduleDataObj;
                            }
                        }

                        if (eventObj.Organizer != null && eventObj.Organizer.EmailAddress != null && !string.IsNullOrEmpty(eventObj.Organizer.EmailAddress.Address))
                        {
                            var organizerUser = allUsers.FirstOrDefault(x => x.Email == eventObj.Organizer.EmailAddress.Address);
                            if (organizerUser != null)
                            {
                                moduleData.OutlookOrganizerId = organizerUser._id;
                            }
                        }

                        var data = new Dictionary<string, object>();
                        data.Add("outlook_id", eventObj.Id);
                        data.Add("type", "appointment");
                        data.Add("name", eventObj.Subject);
                        data.Add("description", eventObj.BodyPreview);
                        if (eventObj.Start != null)
                        {
                            DateTime? startDate = CommonHelper.ParseStringToDate(eventObj.Start.DateTime);
                            if (startDate != null)
                            {

                                var date = TimeZoneInfo.ConvertTimeFromUtc(startDate.Value, timeZoneInfo);
                                data.Add("start_date", date);
                                data.Add("start_time", date.ToString("HH:mm"));
                            }
                            // data.Add("start_date", CommonHelper.ParseStringToDate(eventObj.Start.DateTime.ToString()));
                            try
                            {
                                data.Add("start_time", Convert.ToDateTime(eventObj.Start.DateTime).ToString("HH:mm"));
                            }
                            catch (Exception)
                            {
                                data.Add("start_time", DateTime.Parse(eventObj.Start.DateTime).ToString("HH:mm"));
                            }
                        }

                        if (eventObj.End != null)
                        {
                            DateTime? endDate = CommonHelper.ParseStringToDate(eventObj.End.DateTime);
                            if (endDate != null)
                            {
                                var date = TimeZoneInfo.ConvertTimeFromUtc(endDate.Value, timeZoneInfo);
                                data.Add("end_date", date);
                                data.Add("end_at", date.ToString("HH:mm"));
                            }
                            // data.Add("end_date", CommonHelper.ParseStringToDate(eventObj.End.DateTime.ToString()));
                            try
                            {
                                data.Add("end_date", eventObj.End.DateTime);
                                //data.Add("end_at", Convert.ToDateTime(eventObj.End.DateTime).ToString("HH:mm"));
                            }
                            catch (Exception)
                            {
                                data.Add("end_at", DateTime.Parse(eventObj.End.DateTime).ToString("HH:mm"));
                            }
                        }
                        if (eventObj.Attendees != null)
                        {
                            string attendeesString = string.Empty;
                            foreach (var item in eventObj.Attendees)
                            {
                                if (item.EmailAddress != null)
                                {
                                    attendeesString = attendeesString + item.EmailAddress.Address + ";";
                                }
                            }
                            data.Add("attendees", attendeesString);
                        }
                        if (eventObj.ShowAs != null)
                        {
                            int showAsValue = 0;
                            switch (eventObj.ShowAs)
                            {

                                case FreeBusyStatus.Free:
                                    showAsValue = 1;
                                    break;
                                case FreeBusyStatus.WorkingElsewhere:
                                    showAsValue = 2;
                                    break;
                                case FreeBusyStatus.Tentative:
                                    showAsValue = 3;
                                    break;
                                case FreeBusyStatus.Busy:
                                    showAsValue = 4;
                                    break;
                                case FreeBusyStatus.Oof:
                                    showAsValue = 5;
                                    break;
                                default:
                                    showAsValue = 0;
                                    break;
                            }
                            data.Add("show_as", showAsValue.ToString()); // show as value needs to be string
                        }
                        if (eventObj.IsReminderOn != null && (bool)eventObj.IsReminderOn)
                        {

                        }

                        if (moduleData.Data == null)
                        {
                            moduleData.Data = new Dictionary<string, object>();
                        }
                        foreach (var item in data)
                        {
                            if (moduleData.Data.ContainsKey(item.Key))
                            {
                                moduleData.Data[item.Key] = item.Value;
                            }
                            else
                            {
                                moduleData.Data.Add(item.Key, item.Value);
                            }
                        }

                        List<string> attendeesIds = new List<string>();
                        if (eventObj.Attendees != null)
                        {

                            foreach (var item in eventObj.Attendees)
                            {
                                if (item.EmailAddress != null && !string.IsNullOrEmpty(item.EmailAddress.Address))
                                {
                                    var emailAddress = item.EmailAddress.Address;
                                    var userobj = allUsers.FirstOrDefault(x => x.Email == emailAddress);
                                    if (userobj != null)
                                    {
                                        attendeesIds.Add(userobj._id);

                                        if (string.IsNullOrEmpty(moduleData._id))//if it is a new obj
                                        {
                                            // set view permission to all attendees
                                            if (moduleData.Permissions == null)
                                            {
                                                moduleData.Permissions = new List<DTO.ModulePermission>();
                                            }
                                            moduleData.Permissions.Add(new DTO.ModulePermission { User_Id = userobj._id, Access_Level = BusinessFlow365.Models.Constants.Constants.PERMISSION_LEVEL_VIEW });
                                        }
                                    }
                                }
                            }
                        }

                        var existModule = await modulesRepository.GetSingle(x => x.Name == moduleObj.Name);
                        var existModuleData = await dataRepository.GetSingle(moduleObj.Name, x => x.Data["outlook_id"] == eventObj.Id);

                        //verify the fields values
                        IModuleDataServices moduleDataServices = new ModuleDataServices(connString, dbName);
                        var objWithRelations = await moduleDataServices.VerifyFieldValues(moduleObj.Name, existModule, moduleData);
                        moduleData = objWithRelations.ModuleData;
                        if (string.IsNullOrEmpty(moduleData._id))
                        {

                            if (existModuleData == null)
                            {
                                moduleData = await dataRepository.Add(moduleObj.Name, moduleData);
                            }
                            else
                            {
                                moduleData.Data["type"] = existModuleData.Data["type"];
                                moduleData = await dataRepository.Update(moduleObj.Name, x => x._id == existModuleData._id, moduleData);
                            }

                            //sync to sharepoint
                            await _sharePointFolderSyncingService.SyncToSharePoint(moduleObj, moduleData, tenant);

                            refObj = new OutlookObjectReference();
                            refObj.OutlookId = eventObj.Id;
                            refObj.ICalUid = eventObj.ICalUId;
                            refObj.ModuleObjId = moduleData._id;
                            refObj.ModuleId = moduleObj._id;

                            refObj.Attendees = attendeesIds;

                            if (eventObj.OnlineMeeting != null && !string.IsNullOrEmpty(eventObj.OnlineMeeting.JoinUrl))
                            {
                                refObj.MeetingUrl = eventObj.OnlineMeeting.JoinUrl;
                            }
                            else if (!string.IsNullOrEmpty(eventObj.OnlineMeetingUrl))
                            {
                                refObj.MeetingUrl = eventObj.OnlineMeetingUrl;
                            }

                            await outlookObjReferecenRepository.Add(refObj);
                        }
                        else //if (existModule.Do_Outlook_Sync)
                        {
                            if (existModuleData != null)
                            {
                                moduleData.Data["type"] = existModuleData.Data["type"];
                            }
                            moduleData = await dataRepository.Update(moduleObj.Name, x => x._id == moduleData._id, moduleData);

                            if (refObj != null)
                            {
                                refObj.Attendees = attendeesIds;

                                if (eventObj.OnlineMeeting != null && !string.IsNullOrEmpty(eventObj.OnlineMeeting.JoinUrl))
                                {
                                    refObj.MeetingUrl = eventObj.OnlineMeeting.JoinUrl;
                                }
                                else if (!string.IsNullOrEmpty(eventObj.OnlineMeetingUrl))
                                {
                                    refObj.MeetingUrl = eventObj.OnlineMeetingUrl;
                                }

                                await outlookObjReferecenRepository.Update(x => x._id == refObj._id, refObj);
                            }
                        }
                    }
                }
            }*/

            return order;
        }

    }
}