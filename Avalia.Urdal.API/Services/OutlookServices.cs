using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.ExternalConnectors;
using Microsoft.IdentityModel.Protocols.WsTrust;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using TimeZoneConverter;
using User = Avalia.Urdal.DAL.Models.User;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services
{
    public class OutlookServices : IOutlookServices
    {

        private readonly IAdminDBRepository<DAL.AdminModels.Tenant> _tenantRepository;
        private readonly IDBRepository<DAL.Models.OutlookEventReference> _outlookEventReferenceRepository;
        private readonly IAdminDBRepository<DAL.AdminModels.OutlookEventReference> _adminOutlookEventReferenceRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Appointment> _appointmentRepository;
        private readonly IDBRepository<SystemConfiguration> _systemconfigRepositroy;
        private readonly IDBRepository<SystemConfiguration_V2> _systemconfigV2Repositroy;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<OrderPlan> _orderPlanRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<TaskAssignee> _taskAssigneeRepository;
        private readonly IDBRepository<TaskType> _taskTypeRepository;
        private readonly IDBRepository<AppointmentOccurrence> _appointmentRecurrentRepository;
        private readonly IDBRepository<CalendarMeetingType> _calendarMeetingTypeRepository;
        private readonly ISharePointTokenServices _sharePointTokenServices;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _logger;
        public OutlookServices(
                                IAdminDBRepository<DAL.AdminModels.Tenant> tenantRepository,
                                IDBRepository<DAL.Models.OutlookEventReference> outlookEventReferenceRepository,
                                IAdminDBRepository<DAL.AdminModels.OutlookEventReference> adminOutlookEventReferenceRepository,
                                IDBRepository<User> userRepository,
                                IDBRepository<Appointment> appointmentRepository,
                                IDBRepository<OrderType> orderTypeRepository,
                                IDBRepository<SystemConfiguration> systemconfigRepositroy,
                                IDBRepository<SystemConfiguration_V2> systemconfigV2Repositroy,
                                IDBRepository<Customer> customerRepository,
                                IDBRepository<OrderPlan> orderPlanRepository,
                                IDBRepository<Lead> leadRepository,
                                IDBRepository<TaskAssignee> taskAssigneeRepository,
                                IDBRepository<TaskType> taskTypeRepository,
                                IDBRepository<AppointmentOccurrence> appointmentRecurrentRepository,
                                IDBRepository<CalendarMeetingType> calendarMeetingTypeRepository,
                                IAuthServices authServices,
                                ISharePointTokenServices sharePointTokenServices,
                                ILoggerManager logger)
        {
            _outlookEventReferenceRepository = outlookEventReferenceRepository;
            _adminOutlookEventReferenceRepository = adminOutlookEventReferenceRepository;
            _userRepository = userRepository;
            _tenantRepository = tenantRepository;
            _orderTypeRepository = orderTypeRepository;
            _orderPlanRepository = orderPlanRepository;
            _appointmentRepository = appointmentRepository;
            _systemconfigRepositroy = systemconfigRepositroy;
            _systemconfigV2Repositroy = systemconfigV2Repositroy;
            _authServices = authServices;
            _sharePointTokenServices = sharePointTokenServices;
            _customerRepository = customerRepository;
            _taskAssigneeRepository = taskAssigneeRepository;
            _taskTypeRepository = taskTypeRepository;
            _leadRepository = leadRepository;
            _calendarMeetingTypeRepository = calendarMeetingTypeRepository;
            _appointmentRecurrentRepository = appointmentRecurrentRepository;
            _logger = logger;
        }

        private async Task<GraphServiceClient> initialize(string username)
        {
            try
            {
                if (string.IsNullOrEmpty(username))
                {
                    _logger.LogError("initialize: Username is null or empty");
                    throw new ArgumentException("Username cannot be null or empty", nameof(username));
                }

                _logger.LogInfo($"initialize: Initializing Graph API client for user: {username}");

                var userTokenObj = await _sharePointTokenServices.MakeSureUserTokens(username);
                
                if (userTokenObj != null)
                {
                    if (string.IsNullOrEmpty(userTokenObj.AccessToken))
                    {
                        _logger.LogError($"initialize: Access token is null or empty for user: {username}");
                        throw new Exception($"Access token is null or empty for user: {username}");
                    }

                    var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                    {
                        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", userTokenObj.AccessToken);
                        return Task.FromResult(0);
                    });
                    
                    _logger.LogInfo($"initialize: Successfully initialized Graph API client for user: {username}");
                    return new GraphServiceClient(authProvider);
                }
                else
                {
                    _logger.LogError($"initialize: Failed to retrieve user tokens for user: {username}");
                    throw new Exception($"Could not retrieve user tokens for: {username}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"initialize: Error initializing Graph API for user {username}: {ex.Message}. StackTrace: {ex.StackTrace}");
                throw new Exception($"Could not initialize Graph API for user {username}: {ex.Message}", ex);
            }
        }


        public async Task SyncOrderAsOutlookEvent(Order order, bool isDelete = false)
        {
            if (order.IsDeletedOnOutlook == true)
            {
                return;
            }

            var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            bool haveOutlookEventSync = false;
            if (tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
            if (haveOutlookEventSync)
            {
                var systemConfig = await _systemconfigRepositroy.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    if (!string.IsNullOrEmpty(systemConfig.Timezone))
                    {
                        _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                    }
                }

                if (isDelete)
                {
                    await deleteModuleEventFromOutlook((int)ModuleIdConstants.ORDER, order.Id);
                }
                else
                {
                    if (order.Type_Id != null && order.Type_Id > 0)
                    {
                        var orderTypeObj = await _orderTypeRepository.GetById(order.Type_Id ?? 0);
                        if (orderTypeObj != null && orderTypeObj.SyncToOutlookCalendar == true)
                        {
                            if (order.Responsible_Id != null && order.Responsible_Id > 0)
                            {
                                var responsible = await _userRepository.GetById(order.Responsible_Id ?? 0);
                                if (responsible != null)
                                {
                                    var outlookEvent = await constructEventFromOrder(order, _headerTimeZone);

                                    await saveOrUpdateModuleEventOnOutlook(outlookEvent, responsible.UserName, (int)ModuleIdConstants.ORDER, order.Id, tenantObj.Id);
                                }
                            }
                            else
                            {
                                // delete the event
                                //var outlookEventRef = await _outlookEventReferenceRepository.GetSingle(x => x.ModuleId == (int)ModuleIdConstants.ORDER && x.RecordId == order.Id);
                                //if (outlookEventRef != null)
                                //{
                                //    await DeleteEventOnOutlook(outlookEventRef.OutlookEventId, outlookEventRef.Organizer);

                                //    var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                                //    if (adminOutlookEventRef != null)
                                //    {
                                //        await _adminOutlookEventReferenceRepository.Delete(adminOutlookEventRef);
                                //    }

                                //    await _outlookEventReferenceRepository.Delete(outlookEventRef);
                                //}
                            }

                            if (order.OccurOnSpecificDays == true)
                            {
                                var orderPlans = await _orderPlanRepository.GetMultiple(x => x.OrderId == order.Id);
                                if (orderPlans != null && orderPlans.Any())
                                {
                                    var employeeIds = orderPlans.Select(x => x.EmployeeId ?? 0).ToList();
                                    var employees = await _userRepository.GetMultiple(x => employeeIds.Contains(x.Id));

                                    foreach (var orderPlan in orderPlans)
                                    {
                                        if (orderPlan.EmployeeId != null && orderPlan.EmployeeId > 0)
                                        {
                                            var employeeObj = employees.FirstOrDefault(x => x.Id == (orderPlan.EmployeeId ?? 0));

                                            if (employeeObj != null)
                                            {
                                                var outlookEvent = await constructEventFromOrderPlan(order, orderPlan, _headerTimeZone);

                                                await saveOrUpdateModuleEventOnOutlook(outlookEvent, employeeObj.UserName, (int)ModuleIdConstants.ORDER_PLAN, orderPlan.Id, tenantObj.Id);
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

        public async Task SyncOrderPlanAsOutlookEvent(Order order, OrderPlan orderPlan, bool isDelete = false)
        {
            var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            bool haveOutlookEventSync = false;
            if (tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
            if (haveOutlookEventSync)
            {
                var systemConfig = await _systemconfigRepositroy.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    if (!string.IsNullOrEmpty(systemConfig.Timezone))
                    {
                        _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                    }
                }

                if (isDelete)
                {
                    await deleteModuleEventFromOutlook((int)ModuleIdConstants.ORDER_PLAN, orderPlan.Id);
                }
                else
                {
                    if (order.Type_Id != null && order.Type_Id > 0 && order.OccurOnSpecificDays == true)
                    {
                        var orderTypeObj = await _orderTypeRepository.GetById(order.Type_Id ?? 0);
                        if (orderTypeObj != null && orderTypeObj.SyncToOutlookCalendar == true)
                        {
                            if (orderPlan.EmployeeId != null && orderPlan.EmployeeId > 0)
                            {
                                var employeeObj = await _userRepository.GetSingle(x => x.Id == (orderPlan.EmployeeId ?? 0));

                                if (employeeObj != null)
                                {
                                    var outlookEvent = await constructEventFromOrderPlan(order, orderPlan, _headerTimeZone);

                                    await saveOrUpdateModuleEventOnOutlook(outlookEvent, employeeObj.UserName, (int)ModuleIdConstants.ORDER_PLAN, orderPlan.Id, tenantObj.Id);
                                }
                            }
                        }
                    }
                }
            }
        }

        public async Task DeleteTaskFromOutlook(int taskId)
        {
            await deleteModuleEventFromOutlook((int)ModuleIdConstants.TASK, taskId);
        }

        public async Task SyncTaskAsOutlookEvent(ToDo task, bool isDelete = false)
        {
            var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            bool haveOutlookEventSync = false;
            if (tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
            if (haveOutlookEventSync)
            {
                var systemConfig = await _systemconfigRepositroy.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    if (!string.IsNullOrEmpty(systemConfig.Timezone))
                    {
                        _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                    }
                }

                if (isDelete)
                {
                    await deleteModuleEventFromOutlook((int)ModuleIdConstants.TASK, task.Id);
                }
                else
                {
                    if (task.AddtoCalendar == true) // task.TypeId != null && task.TypeId > 0
                    {
                        // var taskTypeObj = await _taskTypeRepository.GetById(task.TypeId ?? 0);

                        // if (taskTypeObj != null && taskTypeObj.SyncToOutlookCalendar == true)
                        {
                            var employeeObj = await _userRepository.GetSingle(x => x.Id == (task.CreatedBy ?? 0));

                            if (employeeObj != null)
                            {
                                var assignees = await _taskAssigneeRepository.GetMultiple(x => x.TaskId == task.Id);

                                var outlookEvent = await constructEventFromTask(task, assignees, _headerTimeZone);

                                await saveOrUpdateModuleEventOnOutlook(outlookEvent, employeeObj.UserName, (int)ModuleIdConstants.TASK, task.Id, tenantObj.Id);
                            }
                        }

                    }
                }
            }
        }

        public async Task DeleteOrderPlanFromOutlook(int orderPlanId)
        {
            await deleteModuleEventFromOutlook((int)ModuleIdConstants.ORDER_PLAN, orderPlanId);
        }


        private async Task deleteModuleEventFromOutlook(int moduleId, int recordId)
        {
            var outlookEventRef = await _outlookEventReferenceRepository.GetSingle(x => x.ModuleId == moduleId && x.RecordId == recordId);
            if (outlookEventRef != null)
            {
                // delete the event
                await DeleteEventOnOutlook(outlookEventRef.OutlookEventId, outlookEventRef.Organizer);

                var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                if (adminOutlookEventRef != null)
                {
                    await _adminOutlookEventReferenceRepository.Delete(adminOutlookEventRef);
                }

                await _outlookEventReferenceRepository.Delete(outlookEventRef);
            }
        }

        private async Task saveOrUpdateModuleEventOnOutlook(Microsoft.Graph.Event outlookEvent, string userName, int moduleId, int recordId, int tenantId)
        {
            try
            {
                if (outlookEvent == null)
                {
                    _logger.LogError($"saveOrUpdateModuleEventOnOutlook: Outlook event is null for moduleId: {moduleId}, recordId: {recordId}");
                    return;
                }

                if (string.IsNullOrEmpty(userName))
                {
                    _logger.LogError($"saveOrUpdateModuleEventOnOutlook: Username is null or empty for moduleId: {moduleId}, recordId: {recordId}");
                    return;
                }

                _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Processing event '{outlookEvent.Subject}' for user: {userName}, moduleId: {moduleId}, recordId: {recordId}");

                var outlookEventRef = await _outlookEventReferenceRepository.GetSingle(x => x.ModuleId == moduleId && x.RecordId == recordId);
                
                if (outlookEventRef != null)
                {
                    _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Found existing event reference. Current organizer: {outlookEventRef.Organizer}, New organizer: {userName}");

                    // Check if organizer is the same (case-insensitive comparison)
                    if (outlookEventRef.Organizer != null && !string.IsNullOrEmpty(userName) && outlookEventRef.Organizer.Trim().Equals(userName.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Organizer unchanged, updating existing event ID: {outlookEventRef.OutlookEventId}");
                        
                        // Update the event with the same organizer
                        outlookEvent = await UpdateEventOnOutlook(outlookEvent, outlookEventRef.OutlookEventId, outlookEventRef.Organizer);

                        if (outlookEvent != null)
                        {
                            // Update admin table
                            var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                            if (adminOutlookEventRef != null)
                            {
                                adminOutlookEventRef.OutlookEventId = outlookEvent.Id;
                                await _adminOutlookEventReferenceRepository.Update(adminOutlookEventRef);
                            }

                            // Update local reference
                            outlookEventRef.Organizer = userName;
                            outlookEventRef.OutlookEventId = outlookEvent.Id;
                            outlookEventRef.ICalUId = outlookEvent.ICalUId;
                            await _outlookEventReferenceRepository.Update(outlookEventRef);
                            
                            _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Successfully updated event ID: {outlookEvent.Id}");
                        }
                        else
                        {
                            _logger.LogError($"saveOrUpdateModuleEventOnOutlook: Failed to update event for user: {userName}");
                        }
                    }
                    else
                    {
                        _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Organizer changed from '{outlookEventRef.Organizer}' to '{userName}'. Deleting old event and creating new one.");
                        
                        // Organizer has changed - delete old event and create new one
                        try
                        {
                            await DeleteEventOnOutlook(outlookEventRef.OutlookEventId, outlookEventRef.Organizer);
                            _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Successfully deleted old event ID: {outlookEventRef.OutlookEventId} from old organizer: {outlookEventRef.Organizer}");
                        }
                        catch (Exception deleteEx)
                        {
                            // Log but continue - the old organizer may no longer have access or the event may already be deleted
                            _logger.LogError($"saveOrUpdateModuleEventOnOutlook: Failed to delete old event ID: {outlookEventRef.OutlookEventId} from organizer: {outlookEventRef.Organizer}. Error: {deleteEx.Message}. Continuing with creation...");
                        }

                        // Create new event with new organizer
                        outlookEvent = await CreateEventOnOutlook(outlookEvent, userName);

                        if (outlookEvent != null)
                        {
                            _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Successfully created new event ID: {outlookEvent.Id} for new organizer: {userName}");

                            // Update admin table
                            var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                            if (adminOutlookEventRef != null)
                            {
                                adminOutlookEventRef.OutlookEventId = outlookEvent.Id;
                                await _adminOutlookEventReferenceRepository.Update(adminOutlookEventRef);
                            }

                            // Update local reference with new event details
                            outlookEventRef.Organizer = userName;
                            outlookEventRef.OutlookEventId = outlookEvent.Id;
                            outlookEventRef.ICalUId = outlookEvent.ICalUId;
                            await _outlookEventReferenceRepository.Update(outlookEventRef);
                        }
                        else
                        {
                            _logger.LogError($"saveOrUpdateModuleEventOnOutlook: Failed to create new event for user: {userName}");
                        }
                    }
                }
                else
                {
                    _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: No existing event reference found, creating new event for user: {userName}");
                    
                    // Create new event
                    outlookEvent = await CreateEventOnOutlook(outlookEvent, userName);

                    if (outlookEvent != null)
                    {
                        _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Successfully created event ID: {outlookEvent.Id} for user: {userName}");

                        // Create local event reference
                        outlookEventRef = new DAL.Models.OutlookEventReference();
                        outlookEventRef.Organizer = userName;
                        outlookEventRef.OutlookEventId = outlookEvent.Id;
                        outlookEventRef.ModuleId = moduleId;
                        outlookEventRef.RecordId = recordId;
                        outlookEventRef.ICalUId = outlookEvent.ICalUId;
                        await _outlookEventReferenceRepository.Add(outlookEventRef);

                        // Add outlook event reference to admin table
                        DAL.AdminModels.OutlookEventReference adminOutlookReference = new DAL.AdminModels.OutlookEventReference();
                        adminOutlookReference.TenantId = tenantId;
                        adminOutlookReference.OutlookEventId = outlookEvent.Id;
                        await _adminOutlookEventReferenceRepository.Add(adminOutlookReference);
                        
                        _logger.LogInfo($"saveOrUpdateModuleEventOnOutlook: Event references saved successfully");
                    }
                    else
                    {
                        _logger.LogError($"saveOrUpdateModuleEventOnOutlook: Failed to create event for user: {userName}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"saveOrUpdateModuleEventOnOutlook: Unexpected error processing event for user {userName}, moduleId: {moduleId}, recordId: {recordId}. Error: {ex.Message}. StackTrace: {ex.StackTrace}");
            }
        }

        private async Task<Microsoft.Graph.Event> constructEventFromOrder(Order order, TimeZoneInfo _headerTimeZone)
        {
            if (order.StartDate != null)
            {
                var outlookEvent = new Microsoft.Graph.Event();
                outlookEvent.Subject = $"{order.Number} - {order.Name}";

                outlookEvent.Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = order.Description ?? string.Empty
                };

                //set the default timing in the same way we set on the resource planner
                order.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
                order.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

                if (!string.IsNullOrEmpty(order.StartAt))
                {
                    order.StartDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(order.StartDate.Value, "yyyy-MM-dd")}T{order.StartAt}:00");
                }

                if (order.EndDate == null)
                {
                    order.EndDate = order.StartDate;
                }

                if (!string.IsNullOrEmpty(order.EndAt))
                {
                    order.EndDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(order.EndDate.Value, "yyyy-MM-dd")}T{order.EndAt}:00");
                }

                if ((DateTime)order.StartDate > (DateTime)order.EndDate)
                {
                    //if the start is higher than the end date , dont do anything.
                    return null;
                }

                // Create a CultureInfo object with the invariant culture
                CultureInfo provider = CultureInfo.InvariantCulture;
                outlookEvent.Start = new DateTimeTimeZone
                {
                    DateTime = CommonHelper.FormatDate(order.StartDate.Value),
                    TimeZone = _headerTimeZone.StandardName
                };

                outlookEvent.End = new DateTimeTimeZone
                {
                    DateTime = CommonHelper.FormatDate(order.EndDate.Value),
                    TimeZone = _headerTimeZone.StandardName
                };

                outlookEvent.Location = new Location
                {
                    DisplayName = string.Empty
                };

                // Set the organizer (responsible person)
                if (order.Responsible_Id != null && order.Responsible_Id > 0)
                {
                    var responsible = await _userRepository.GetSingle(x => x.Id == order.Responsible_Id.Value && !string.IsNullOrEmpty(x.UserName));
                    if (responsible != null)
                    {
                        outlookEvent.Organizer = new Recipient()
                        {
                            EmailAddress = new EmailAddress
                            {
                                Address = responsible.UserName
                            }
                        };
                    }
                }

                var attendees = new List<Attendee>();
                var attendeeuserIds = new List<int>();

                // Add participants from Participant_Status
                if (!string.IsNullOrEmpty(order.Participant_Status))
                {
                    try
                    {
                        var participants = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                        if (participants != null && participants.Any())
                        {
                            attendeeuserIds = participants.Select(x => x.userid).ToList();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"constructEventFromOrder: Error parsing Participant_Status for order {order.Id}: {ex.Message}");
                        attendeeuserIds = new List<int>();
                    }
                }

                // Add project lead if configured
                if (order.ProjectLead_Id != null && order.ProjectLead_Id > 0)
                {
                    var systemConfig = await _systemconfigV2Repositroy.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.INCLUDE_PROJECTLEADR_IN_ORDER_OUTLOOK_EVENT);
                    if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.Value))
                    {
                        var includeProjectLeadAlsoAnAttendee = CommonHelper.ParseStringToBoolean(systemConfig.Value);
                        if (includeProjectLeadAlsoAnAttendee && !attendeeuserIds.Contains(order.ProjectLead_Id.Value))
                        {
                            attendeeuserIds.Add(order.ProjectLead_Id.Value);
                        }
                    }
                }

                // Add responsible person as an attendee (if not already in the list)
                if (order.Responsible_Id != null && order.Responsible_Id > 0 && !attendeeuserIds.Contains(order.Responsible_Id.Value))
                {
                    attendeeuserIds.Add(order.Responsible_Id.Value);
                }

                // Retrieve user details and create attendees
                if (attendeeuserIds != null && attendeeuserIds.Any())
                {
                    var participants = await _userRepository.GetMultiple(x => attendeeuserIds.Contains(x.Id) && !string.IsNullOrEmpty(x.UserName));
                    foreach (var participant in participants)
                    {
                        attendees.Add(constructAttendee(participant.UserName));
                    }
                }
                outlookEvent.Attendees = attendees;

                return outlookEvent;
            }

            return null;
        }

        private async Task<Microsoft.Graph.Event> constructEventFromOrderPlan(Order order, OrderPlan orderPlan, TimeZoneInfo _headerTimeZone)
        {
            var userObj = await _userRepository.GetSingle(x => orderPlan.EmployeeId == x.Id && !string.IsNullOrEmpty(x.UserName));
            if (userObj != null)
            {
                var outlookEvent = new Microsoft.Graph.Event();
                outlookEvent.Subject = $"{order.Number} - {order.Name}";

                outlookEvent.Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = orderPlan.Comments ?? string.Empty
                };

                var startDate = orderPlan.DateOn;

                if (!string.IsNullOrEmpty(orderPlan.StartAt))
                {
                    startDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(startDate, "yyyy-MM-dd")}T{orderPlan.StartAt}:00");
                }

                var endDate = orderPlan.DateOn;

                if (!string.IsNullOrEmpty(orderPlan.EndAt))
                {
                    endDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(endDate, "yyyy-MM-dd")}T{orderPlan.EndAt}:00");
                }

                if (startDate > endDate)
                {
                    //if the start is higher than the end date , dont do anything.
                    return null;
                }

                // Create a CultureInfo object with the invariant culture
                CultureInfo provider = CultureInfo.InvariantCulture;
                outlookEvent.Start = new DateTimeTimeZone
                {
                    DateTime = CommonHelper.FormatDate(startDate),
                    TimeZone = _headerTimeZone.StandardName
                };

                outlookEvent.End = new DateTimeTimeZone
                {
                    DateTime = CommonHelper.FormatDate(endDate),
                    TimeZone = _headerTimeZone.StandardName
                };

                outlookEvent.Location = new Location
                {
                    DisplayName = string.Empty
                };

                var attendees = new List<Attendee>();

                attendees.Add(constructAttendee(userObj.UserName));

                outlookEvent.Attendees = attendees;

                // outlookEvent.ShowAs = FreeBusyStatus.Unknown;

                return outlookEvent;
            }

            return null;
        }

        private async Task<Microsoft.Graph.Event> constructEventFromTask(ToDo task, IEnumerable<TaskAssignee> assignees, TimeZoneInfo _headerTimeZone)
        {
            if (task.Date == null)
            {
                return null;
            }

            var outlookEvent = new Microsoft.Graph.Event();
            outlookEvent.Subject = task.Title;

            outlookEvent.Body = new ItemBody
            {
                ContentType = BodyType.Html,
                Content = task.Description ?? string.Empty
            };

            var startDate = (DateTime)task.Date;
            var startAt = string.IsNullOrEmpty(task.StartAt) ? "00:00" : task.StartAt;
            var endAt = string.IsNullOrEmpty(task.EndAt) ? "23:59" : task.EndAt;

            if (!string.IsNullOrEmpty(startAt))
            {
                startDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(startDate, "yyyy-MM-dd")}T{startAt}:00");
            }

            //if (task.DueDate == null)
            //{
            //    task.DueDate = startDate;
            //}
            var endDate = startDate;

            if (!string.IsNullOrEmpty(endAt))
            {
                endDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(endDate, "yyyy-MM-dd")}T{endAt}:00");
            }

            if (startDate > endDate)
            {
                //if the start is higher than the end date , dont do anything.
                return null;
            }

            // Create a CultureInfo object with the invariant culture
            CultureInfo provider = CultureInfo.InvariantCulture;
            outlookEvent.Start = new DateTimeTimeZone
            {
                DateTime = CommonHelper.FormatDate(startDate),
                TimeZone = _headerTimeZone.StandardName
            };

            outlookEvent.End = new DateTimeTimeZone
            {
                DateTime = CommonHelper.FormatDate(endDate),
                TimeZone = _headerTimeZone.StandardName
            };

            outlookEvent.Location = new Location
            {
                DisplayName = string.Empty
            };

            var attendees = new List<Attendee>();

            if (assignees != null && assignees.Any())
            {
                var assigneeIds = assignees.Select(x => x.UserId);

                var assigneeUsers = await _userRepository.GetMultiple(x => assigneeIds.Contains(x.Id) && !string.IsNullOrEmpty(x.UserName));
                if (assigneeUsers != null && assigneeUsers.Any())
                {
                    foreach (var assigneeUser in assigneeUsers)
                    {
                        attendees.Add(constructAttendee(assigneeUser.UserName));
                    }
                }
            }


            outlookEvent.Attendees = attendees;

            return outlookEvent;
        }

        public async Task DeleteOccurrenceEvent(AppointmentOccurrence appointmentOccurrence)
        {
            var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            bool haveOutlookEventSync = false;
            if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");
            if (haveOutlookEventSync)
            {
                var relatedAppointmentObj = await _appointmentRepository.GetById(appointmentOccurrence.AppointmentId);
                if (relatedAppointmentObj != null)
                {
                    var outlookEventRef = await _outlookEventReferenceRepository.GetSingle(x => x.ModuleId == (int)ModuleIdConstants.APPOINTMENT && x.RecordId == relatedAppointmentObj.Id);
                    if (outlookEventRef != null)
                    {
                        // delete the event
                        await DeleteEventOnOutlook(appointmentOccurrence.OutlookEventId, outlookEventRef.Organizer);
                    }
                }
                else
                {
                    throw new Exception("Related appointment is not found!");
                }
            }
        }

        #region Appointment
        public async Task UpdateASpecificEvent(OccuranceView occuranceModel)
        {
            var systemConfig = await _systemconfigRepositroy.GetSingle(x => x.Id != 0);
            TimeZoneInfo _headerTimeZone = getTimeZone(systemConfig);

            var outlookEventRef = await _outlookEventReferenceRepository.GetSingle(x => x.ModuleId == (int)ModuleIdConstants.APPOINTMENT && x.RecordId == occuranceModel.Appointment.Id);

            var occuranceObj = occuranceModel.AppointmentOccurrence;
            var appointmentObj = occuranceModel.Appointment;
            if (outlookEventRef != null)
            {
                var occuranceEvent = await GetEventOnOutlook(occuranceModel.AppointmentOccurrence.OutlookEventId, outlookEventRef.Organizer);
                if (occuranceEvent != null)
                {
                    occuranceEvent.Subject = occuranceObj.Name;
                    occuranceEvent.Body = new ItemBody
                    {
                        ContentType = BodyType.Html,
                        Content = occuranceObj.Description ?? string.Empty
                    };

                    occuranceEvent.Start = new DateTimeTimeZone
                    {
                        DateTime = CommonHelper.FormatDate(occuranceObj.StartDate.Value),
                        TimeZone = _headerTimeZone.StandardName
                    };

                    occuranceEvent.End = new DateTimeTimeZone
                    {
                        DateTime = CommonHelper.FormatDate(occuranceObj.EndDate.Value),
                        TimeZone = _headerTimeZone.StandardName
                    };

                    // Update the occurance values!
                    var eventOccuranceObj = await _appointmentRecurrentRepository.GetSingle(x => x.OutlookEventId == occuranceModel.AppointmentOccurrence.OutlookEventId);
                    if (eventOccuranceObj != null)
                    {
                        var parameters = new Dictionary<string, object>();
                        parameters.Add("startdate", CommonHelper.FormatDate(occuranceObj.StartDate.Value));
                        parameters.Add("enddate", CommonHelper.FormatDate(occuranceObj.EndDate.Value));
                        parameters.Add("name", occuranceObj.Name);
                        parameters.Add("description", occuranceObj.Description);
                        parameters.Add("status", appointmentObj.Status);
                        parameters.Add("meetinglocation", appointmentObj.MeetingLocation);

                        await _appointmentRecurrentRepository.Update(eventOccuranceObj, parameters);
                    }

                    // sync this event to outlook!
                    await UpdateEventOnOutlook(occuranceEvent, occuranceObj.OutlookEventId, outlookEventRef.Organizer);

                }
            }
            else
            {

            }
        }

        private TimeZoneInfo getTimeZone(SystemConfiguration systemConfig)
        {
            TimeZoneInfo _headerTimeZone = TZConvert.GetTimeZoneInfo("Europe/Oslo");

            if (systemConfig != null)
            {
                if (!string.IsNullOrEmpty(systemConfig.Timezone))
                {
                    _headerTimeZone = TZConvert.GetTimeZoneInfo(systemConfig.Timezone);
                }
            }
            return _headerTimeZone;
        }

        public async Task SyncAppointmentAsOutlookEvent(Appointment appointment, bool isDelete = false)
        {
            if (appointment.IsDeletedOnOutlook == true)
            {
                return;
            }

            var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            bool haveOutlookEventSync = false;
            if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
            if (haveOutlookEventSync)
            {
                bool syncToOutlook = false;
                var appointmentTypeObj = await _calendarMeetingTypeRepository.GetSingle(x => x.Id == (appointment.Type ?? 0));
                if (appointmentTypeObj != null)
                {
                    syncToOutlook = appointmentTypeObj.SyncToOutlook ?? false;
                }

                if (!syncToOutlook)
                {
                    //if the meeting type is not set with synctooutlook = true, then dont sync it
                    return;
                }

                var systemConfig = await _systemconfigRepositroy.GetSingle(x => x.Id != 0);
                TimeZoneInfo _headerTimeZone = getTimeZone(systemConfig);
                if (isDelete)
                {
                    var outlookEventRef = await _outlookEventReferenceRepository.GetSingle(x => x.ModuleId == (int)ModuleIdConstants.APPOINTMENT && x.RecordId == appointment.Id);
                    if (outlookEventRef != null)
                    {
                        // delete the event
                        await DeleteEventOnOutlook(outlookEventRef.OutlookEventId, outlookEventRef.Organizer);

                        //delete recurrence if any
                        var recurrences = await _appointmentRecurrentRepository.GetMultiple(x => x.AppointmentId == appointment.Id);
                        if (recurrences != null && recurrences.Any())
                        {
                            foreach (var item in recurrences)
                            {
                                await _appointmentRecurrentRepository.Delete(item);
                            }
                        }

                        var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                        if (adminOutlookEventRef != null)
                        {
                            await _adminOutlookEventReferenceRepository.Delete(adminOutlookEventRef);
                        }

                        await _outlookEventReferenceRepository.Delete(outlookEventRef);
                    }
                }
                else
                {
                    var outlookEvent = await constructEventFromAppointment(appointment, _headerTimeZone);
                    if (outlookEvent != null)
                    {
                        var outlookEventRef = await _outlookEventReferenceRepository.GetSingle(x => x.ModuleId == (int)ModuleIdConstants.APPOINTMENT && x.RecordId == appointment.Id);
                        if (outlookEventRef != null)
                        {
                            if (appointment.AppointmentFor != null && appointment.AppointmentFor > 0)
                            {
                                var responsible = await _userRepository.GetById(appointment.AppointmentFor ?? 0);
                                if (responsible != null)
                                {
                                    if (outlookEventRef.Organizer != null && responsible.UserName != null && outlookEventRef.Organizer.ToLower() == responsible.UserName.ToLower())
                                    {
                                        // update the event
                                        outlookEvent = await UpdateEventOnOutlook(outlookEvent, outlookEventRef.OutlookEventId, outlookEventRef.Organizer);

                                        //check if the appointment is recurrence and add the occurences
                                        if (appointment.IsRecurrent)
                                        {
                                            await CreateOrUpdateRecurrentEvents(appointment, outlookEvent, responsible.UserName, systemConfig);
                                        }

                                        if (outlookEvent != null)
                                        {
                                            // update it on admin table
                                            var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                                            if (adminOutlookEventRef != null)
                                            {
                                                adminOutlookEventRef.OutlookEventId = outlookEvent.Id;
                                                await _adminOutlookEventReferenceRepository.Update(adminOutlookEventRef);
                                            }

                                            outlookEventRef.Organizer = responsible.UserName;
                                            outlookEventRef.OutlookEventId = outlookEvent.Id;
                                            outlookEventRef.ICalUId = outlookEvent.ICalUId;
                                            outlookEventRef = await _outlookEventReferenceRepository.Update(outlookEventRef);
                                        }
                                    }
                                    else
                                    {
                                        // delete the event from old responsible 
                                        await DeleteEventOnOutlook(outlookEventRef.OutlookEventId, outlookEventRef.Organizer);

                                        // create a new event on new responsible
                                        outlookEvent = await CreateEventOnOutlook(outlookEvent, responsible.UserName);

                                        //check if the appointment is recurrence and add the occurences
                                        if (appointment.IsRecurrent)
                                        {
                                            await CreateOrUpdateRecurrentEvents(appointment, outlookEvent, responsible.UserName, systemConfig);
                                        }

                                        if (outlookEvent != null)
                                        {
                                            // update it on admin table
                                            var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                                            if (adminOutlookEventRef != null)
                                            {
                                                adminOutlookEventRef.OutlookEventId = outlookEvent.Id;
                                                await _adminOutlookEventReferenceRepository.Update(adminOutlookEventRef);
                                            }

                                            outlookEventRef.Organizer = responsible.UserName;
                                            outlookEventRef.OutlookEventId = outlookEvent.Id;
                                            outlookEventRef.ICalUId = outlookEvent.ICalUId;
                                            outlookEventRef = await _outlookEventReferenceRepository.Update(outlookEventRef);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                throw new Exception("No user is set to update appointment!");
                                // delete the event
                                //await DeleteEventOnOutlook(outlookEventRef.OutlookEventId, outlookEventRef.Organizer);

                                //var adminOutlookEventRef = await _adminOutlookEventReferenceRepository.GetSingle(x => x.OutlookEventId == outlookEventRef.OutlookEventId);
                                //if (adminOutlookEventRef != null)
                                //{
                                //    await _adminOutlookEventReferenceRepository.Delete(adminOutlookEventRef);
                                //}

                                //await _outlookEventReferenceRepository.Delete(outlookEventRef);
                            }
                        }
                        else
                        {

                            // create event
                            if (appointment.AppointmentFor > 0 || appointment.CreatedBy != 0)
                            {
                                var responsible = await _userRepository.GetById(appointment.AppointmentFor ?? appointment.CreatedBy);
                                if (responsible != null)
                                {
                                    // outlookEvent.TransactionId = order.Id;
                                    outlookEvent = await CreateEventOnOutlook(outlookEvent, responsible.UserName);

                                    if (outlookEvent != null)
                                    {
                                        //check if the appointment is recurrence and add the occurences
                                        if (appointment.IsRecurrent)
                                        {
                                            await CreateOrUpdateRecurrentEvents(appointment, outlookEvent, responsible.UserName, systemConfig);
                                        }

                                        var appointmentObj = await _appointmentRepository.GetById(appointment.Id);
                                        if (appointmentObj != null)
                                        {
                                            appointmentObj.OutlookEventId = outlookEvent.Id;
                                            appointmentObj.ICalUId = outlookEvent.ICalUId;
                                            await _appointmentRepository.Update(appointmentObj);
                                        }

                                        outlookEventRef = new DAL.Models.OutlookEventReference();
                                        outlookEventRef.Organizer = responsible.UserName;
                                        outlookEventRef.OutlookEventId = outlookEvent.Id;
                                        outlookEventRef.ModuleId = (int)ModuleIdConstants.APPOINTMENT;
                                        outlookEventRef.RecordId = appointment.Id;
                                        outlookEventRef.ICalUId = outlookEvent.ICalUId;
                                        await _outlookEventReferenceRepository.Add(outlookEventRef);

                                        //Add outlook event reference to admin table
                                        DAL.AdminModels.OutlookEventReference adminOutlookReference = new DAL.AdminModels.OutlookEventReference();
                                        adminOutlookReference.TenantId = tenantObj.Id;
                                        adminOutlookReference.OutlookEventId = outlookEvent.Id;

                                        await _adminOutlookEventReferenceRepository.Add(adminOutlookReference);
                                    }

                                }
                            }
                            else
                            {
                                throw new Exception("No user is set to create appointment!");
                            }

                        }
                    }

                }
            }
        }


        public async Task CreateOrUpdateRecurrentEvents(Appointment appointment)
        {
            var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            bool haveOutlookEventSync = false;
            if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
            if (haveOutlookEventSync)
            {
                return;//if the outlook sync is enabled, then this is not needed as the occurrences will be synced from Outlook
            }
            if (appointment.IsRecurrent)
            {
                var eventOccuranceForAppointment = await _appointmentRecurrentRepository.GetMultiple(x => x.AppointmentId == appointment.Id && x.StartDate != null);

                var startDate = appointment.StartDate.Value.Date;
                var endDate = appointment.RecurrentUntil.Value.Date;

                var listOfDaysForEvents = new List<DateTime>();

                switch (appointment.RecurrentType)
                {
                    case BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_DAY:
                        while (startDate <= endDate)
                        {
                            listOfDaysForEvents.Add(startDate);
                            startDate = startDate.AddDays(appointment.RecurrentInterval.Value);
                        }
                        break;
                    case BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_WEEK:
                        var daysOfWeekIndices = JsonConvert.DeserializeObject<List<int>>(appointment.RecurrentPeriod);
                        int interval = appointment.RecurrentInterval ?? 0;

                        while (startDate <= endDate)
                        {
                            for (int i = 0; i < 7; i++)
                            {
                                DateTime currentDay = startDate.AddDays(i);
                                if (currentDay <= endDate)
                                {
                                    if (daysOfWeekIndices.Contains((int)currentDay.DayOfWeek))
                                    {
                                        listOfDaysForEvents.Add(currentDay);
                                    }
                                }
                            }

                            // Move to the next week
                            startDate = startDate.AddDays(7 * interval);
                        }
                        break;
                    case BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_MONTH:
                        while (startDate <= endDate)
                        {
                            listOfDaysForEvents.Add(startDate);
                            startDate = startDate.AddMonths(appointment.RecurrentInterval.Value);

                            // Check if the new start date is after the end date
                            if (startDate > endDate)
                            {
                                break;
                            }
                        }
                        break;
                    default:
                        break;
                }

                if (listOfDaysForEvents != null && listOfDaysForEvents.Count > 0)
                {
                    List<AppointmentOccurrence> listOfRecurrances = new List<AppointmentOccurrence>();
                    // add events to recurrent table!
                    foreach (var recurrentEvent in listOfDaysForEvents)
                    {
                        DateTime? eventStart = null;
                        DateTime? eventEnd = null;

                        string recurrentUntil = string.Empty;
                        string inputString1 = CommonHelper.FormatDate(recurrentEvent, "yyyy-MM-dd");

                        if (DateTime.TryParseExact(appointment.StartAt, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTime1))
                        {
                            recurrentUntil = inputString1 + CommonHelper.FormatDate(parsedTime1, "HH:mm:ss");
                            if (DateTime.TryParseExact(recurrentUntil, "yyyy-MM-ddHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDateTime2))
                            {
                                eventStart = parsedDateTime2;
                            }
                        }

                        string recurrentUntil1 = string.Empty;
                        string inputString2 = CommonHelper.FormatDate(recurrentEvent, "yyyy-MM-dd");

                        if (DateTime.TryParseExact(appointment.EndAt, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTime2))
                        {
                            recurrentUntil1 = inputString2 + CommonHelper.FormatDate(parsedTime2, "HH:mm:ss");
                            if (DateTime.TryParseExact(recurrentUntil1, "yyyy-MM-ddHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDateTime2))
                            {
                                eventEnd = parsedDateTime2;
                            }
                        }

                        if (!eventOccuranceForAppointment.Any(x => x.StartDate.Value.Date == eventStart.Value.Date))
                        {
                            AppointmentOccurrence recurrance = new AppointmentOccurrence();
                            recurrance.AppointmentId = appointment.Id;
                            recurrance.StartDate = eventStart;
                            recurrance.EndDate = eventEnd;
                            recurrance.CreatedOn = DateTime.Now;
                            recurrance.UpdatedOn = DateTime.Now;
                            recurrance.CreatedBy = _authServices.GetUserId();
                            recurrance.UpdatedBy = _authServices.GetUserId();
                            listOfRecurrances.Add(recurrance);
                        }
                    }
                    await _appointmentRecurrentRepository.AddMultiple(listOfRecurrances);
                }
                // Remove events when it is changed on UI!

                if (eventOccuranceForAppointment != null)
                {
                    foreach (var occuranceItem in eventOccuranceForAppointment)
                    {
                        bool hasOccurance = listOfDaysForEvents.Exists(x => occuranceItem.StartDate.Value.Date == x.Date);
                        if (!hasOccurance) // if no occurance then just remove it!
                        {
                            await _appointmentRecurrentRepository.Delete(occuranceItem);
                        }
                    }
                }
            }
        }

        //whatever logic changes done here , need to be done in OutlookHangfireServices as well
        public async Task CreateOrUpdateRecurrentEvents(Appointment appointment, Microsoft.Graph.Event mainEvent, string username, SystemConfiguration systemConfig)
        {
            if (mainEvent.Recurrence != null)
            {
                var outlookOccurences = await ReadAllOccurrences(mainEvent, username);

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

                var userId = _authServices.GetUserId();
                var oldOccurences = await _appointmentRecurrentRepository.GetMultiple(x => x.AppointmentId == appointment.Id);

                var newRecurrences = new List<AppointmentOccurrence>();
                foreach (var eventObj in outlookOccurences)
                {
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
                        Status = appointment.Status,
                        MeetingLocation = appointment.MeetingLocation,
                        UpdatedOn = DateTime.Now,
                        CreatedBy = userId,
                        UpdatedBy = userId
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

                // delete old occurences
                if (oldOccurences != null && oldOccurences.Any())
                {
                    foreach (var oldOccurence in oldOccurences)
                    {
                        await _appointmentRecurrentRepository.Delete(oldOccurence);
                    }
                }

                await _appointmentRecurrentRepository.AddMultiple(newRecurrences);
            }
            else
            {
                throw new Exception("Outlook event object is missing recurrence value!");
            }
        }

        private async Task<Microsoft.Graph.Event> constructEventFromAppointment(Appointment appointment, TimeZoneInfo _headerTimeZone)
        {
            if (appointment.StartDate != null)
            {
                var outlookEvent = new Microsoft.Graph.Event();
                outlookEvent.Subject = appointment.Name;
                outlookEvent.Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = appointment.Description ?? string.Empty
                };

                if(appointment.IsRecurrent)
                {
                    appointment.EndDate = null;
                }

                if (appointment.EndDate == null)
                {
                    appointment.EndDate = appointment.StartDate.Value;
                }

                string dateFormat = "yyyy-MM-ddTHH:mm:ss";

                DateTime startDate = appointment.StartDate.Value;
                DateTime endDate = appointment.EndDate.Value;

                var startAt = appointment.IsAllDayEvent == true ? "00:00" : (string.IsNullOrEmpty(appointment.StartAt) ? "00:00" : appointment.StartAt);
                var endAt = appointment.IsAllDayEvent == true ? "00:00" : (string.IsNullOrEmpty(appointment.EndAt) ? "23:59" : appointment.EndAt);

                startDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(startDate, "yyyy-MM-dd")}T{startAt}:00", dateFormat);
                endDate = (DateTime)CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(endDate, "yyyy-MM-dd")}T{endAt}:00", dateFormat);
                
                if (startDate > endDate)
                {
                    //if the start is higher than the end date , dont do anything.
                    return null;
                }

                outlookEvent.Start = new DateTimeTimeZone
                {
                    DateTime = CommonHelper.FormatDate(startDate, dateFormat),
                    TimeZone = _headerTimeZone.StandardName
                };

                outlookEvent.End = new DateTimeTimeZone
                {
                    DateTime = CommonHelper.FormatDate(endDate, dateFormat),
                    TimeZone = _headerTimeZone.StandardName
                };


                outlookEvent.IsAllDay = appointment.IsAllDayEvent == true;

                if (outlookEvent.IsAllDay == true)
                {
                    //if the event is all day then set the timing to 00:00
                    outlookEvent.Start = new DateTimeTimeZone
                    {
                        DateTime = CommonHelper.FormatDate(startDate.Date, dateFormat),
                        TimeZone = _headerTimeZone.StandardName
                    };

                    outlookEvent.End = new DateTimeTimeZone
                    {
                        DateTime = CommonHelper.FormatDate(endDate.Date.AddDays(1).Date, dateFormat),
                        TimeZone = _headerTimeZone.StandardName
                    };
                }

                if (!string.IsNullOrEmpty(appointment.MeetingLocation))
                {
                    outlookEvent.Location = new Location() { DisplayName = appointment.MeetingLocation };
                }

                if (appointment.AppointmentFor != null && appointment.AppointmentFor > 0)
                {
                    var organizer = await _userRepository.GetSingle(x => x.Id == (int)appointment.AppointmentFor && !string.IsNullOrEmpty(x.UserName));
                    if (organizer != null)
                    {
                        outlookEvent.Organizer = new Recipient() { EmailAddress = new EmailAddress { Address = organizer.UserName } };
                    }
                }

                var attendees = new List<Attendee>();
                if (!string.IsNullOrEmpty(appointment.Responsible))
                {
                    var responsibleUsers = new List<int>();
                    try
                    {
                        responsibleUsers = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
                        if (responsibleUsers != null && responsibleUsers.Any())
                        {
                            var participants = await _userRepository.GetMultiple(x => responsibleUsers.Contains(x.Id) && !string.IsNullOrEmpty(x.UserName));
                            foreach (var participant in participants)
                            {
                                attendees.Add(constructAttendee(participant.UserName));
                            }
                        }
                    }
                    catch
                    {
                        responsibleUsers = new List<int>();
                    }
                }

                if (!string.IsNullOrEmpty(appointment.ExternalAttendees))
                {
                    try
                    {
                        var externalAttendees = JsonConvert.DeserializeObject<List<string>>(appointment.ExternalAttendees);
                        if (externalAttendees != null && externalAttendees.Any())
                        {
                            foreach (var externalAttendee in externalAttendees)
                            {
                                attendees.Add(constructAttendee(externalAttendee));
                            }
                        }
                    }
                    catch
                    {
                        //
                    }
                }

                //check if the customer or lead has to be added as attendee

                if (appointment.CustomerId != null && appointment.CustomerId > 0 && appointment.AddAsAttendee)
                {
                    var customerObj = await _customerRepository.GetById(appointment.CustomerId ?? 0);
                    if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                    {
                        attendees.Add(constructAttendee(customerObj.Email));
                    }
                }
                if (appointment.LeadId != null && appointment.LeadId > 0 && appointment.AddAsAttendee)
                {
                    var leadObj = await _leadRepository.GetById(appointment.LeadId ?? 0);
                    if (leadObj != null && !string.IsNullOrEmpty(leadObj.Email))
                    {
                        attendees.Add(constructAttendee(leadObj.Email));
                    }
                }


                outlookEvent.Attendees = attendees;
                // Set reminder!
                if (appointment.ReminderInMins != null && appointment.ReminderInMins > 0)
                {
                    outlookEvent.ReminderMinutesBeforeStart = appointment.ReminderInMins; // since all the options from web are set in mins!
                    outlookEvent.IsReminderOn = true;
                }
                if (appointment.IsRecurrent)
                {
                    if (!string.IsNullOrEmpty(appointment.RecurrentType))
                    {
                        PatternedRecurrence patternedRecurrence = new PatternedRecurrence();
                        var listOfDays = new List<Microsoft.Graph.DayOfWeek>();
                        int interval = 0;
                        if (appointment.RecurrentInterval != null && appointment.RecurrentInterval > 0)
                        {
                            int index = appointment.RecurrentInterval ?? 0;
                            index--;
                            interval = index;
                        }

                        if (!string.IsNullOrEmpty(appointment.RecurrentPeriod))
                        {
                            var daysOfWeek = JsonConvert.DeserializeObject<List<int>>(appointment.RecurrentPeriod);
                            listOfDays = daysOfWeek.Select(MapToDayOfWeek).ToList();

                        }
                        switch (appointment.RecurrentType)
                        {
                            case BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_DAY:
                                {
                                    patternedRecurrence.Pattern = new RecurrencePattern() { Type = RecurrencePatternType.Daily, Interval = appointment.RecurrentInterval };
                                    break;
                                }
                            case BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_WEEK:
                                {
                                    patternedRecurrence.Pattern = new RecurrencePattern() { Type = RecurrencePatternType.Weekly, Interval = appointment.RecurrentInterval, DaysOfWeek = listOfDays, Index = (WeekIndex)interval };
                                    break;
                                }
                            case BLL.Models.Constants.APPOINTMENT_RECURRENT_TYPE_MONTH:
                                {
                                    int dayOfMonth = startDate.Day;
                                    patternedRecurrence.Pattern = new RecurrencePattern() { Type = RecurrencePatternType.AbsoluteMonthly, Interval = appointment.RecurrentInterval, DayOfMonth = dayOfMonth, Index = (WeekIndex)interval };
                                    break;
                                }
                        }

                        var untilDate = appointment.RecurrentUntil.Value;
                        patternedRecurrence.Range = new RecurrenceRange() { Type = RecurrenceRangeType.EndDate, StartDate = new Date(startDate.Year, startDate.Month, startDate.Day), EndDate = new Date(untilDate.Year, untilDate.Month, untilDate.Day) };
                        outlookEvent.Recurrence = patternedRecurrence;
                    }
                }
                if (appointment.IsPrivate)
                {
                    outlookEvent.Sensitivity = Sensitivity.Private;
                }
                return outlookEvent;
            }
            return null;
        }

        private Attendee constructAttendee(string emailAddress)
        {
            var attendee = new Attendee
            {
                EmailAddress = new EmailAddress
                {
                    Address = emailAddress
                },
                Type = AttendeeType.Required
            };

            return attendee;
        }
        #endregion

        static Microsoft.Graph.DayOfWeek MapToDayOfWeek(int value)
        {
            return (Microsoft.Graph.DayOfWeek)value;
        }

        private async Task<Microsoft.Graph.Event> CreateEventOnOutlook(Microsoft.Graph.Event obj, string username)
        {
            try
            {
                // Validate inputs
                if (obj == null)
                {
                    _logger.LogError($"CreateEventOnOutlook: Event object is null for username: {username}");
                    return null;
                }

                if (string.IsNullOrEmpty(username))
                {
                    _logger.LogError("CreateEventOnOutlook: Username is null or empty");
                    return null;
                }

                _logger.LogInfo($"CreateEventOnOutlook: Creating event '{obj.Subject}' for user: {username}");

                var _graphClient = await initialize(username);

                if (_graphClient != null)
                {
                    // Create the request headers with Prefer header set to IdType=ImmutableId
                    var requestHeaders = new List<HeaderOption>
                    {
                        new HeaderOption("Prefer", "IdType=\"ImmutableId\"")
                    };

                    obj = await _graphClient.Me.Calendar.Events.Request(requestHeaders).AddAsync(obj);
                    
                    if (obj != null && !string.IsNullOrEmpty(obj.Id))
                    {
                        _logger.LogInfo($"CreateEventOnOutlook: Successfully created event with ID: {obj.Id} for user: {username}");
                    }
                    
                    return obj;
                }
                else
                {
                    _logger.LogError($"CreateEventOnOutlook: Graph client initialization returned null for username: {username}");
                }
            }
            catch (Microsoft.Graph.ServiceException graphEx)
            {
                _logger.LogError($"CreateEventOnOutlook: Microsoft Graph API error for user {username}. Status: {graphEx.StatusCode}, Error: {graphEx.Message}. StackTrace: {graphEx.StackTrace}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"CreateEventOnOutlook: Unexpected error creating event for user {username}: {ex.Message}. StackTrace: {ex.StackTrace}");
            }

            return null;
        }

        public async Task<List<Microsoft.Graph.Event>> ReadAllOccurrences(Microsoft.Graph.Event eventObj, string username)
        {
            List<Microsoft.Graph.Event> eventsList = new List<Microsoft.Graph.Event>();
            var _graphClient = await initialize(username);

            if (_graphClient != null)
            {
                var startDate = eventObj.Recurrence.Range.StartDate;
                var endDate = eventObj.Recurrence.Range.EndDate;
                var queryOptions = new List<QueryOption>()
                {
                     new QueryOption("startDateTime", CommonHelper.FormatDate(new DateTime(startDate.Year, startDate.Month, startDate.Day).AddDays(-1), "yyyy-MM-ddT00:00:00Z")),
                     new QueryOption("endDateTime", CommonHelper.FormatDate(new DateTime(endDate.Year, endDate.Month, endDate.Day).AddDays(1), "yyyy-MM-ddT23:59:59Z"))
                };

                var result = await _graphClient.Me.Events[eventObj.Id].Instances.Request(queryOptions).GetAsync();
                if (result.Count > 0)
                {
                    eventsList.AddRange(result.ToList());
                }
                if (result.NextPageRequest != null)
                {
                    bool isNextPageAvailable = true;
                    queryOptions = new List<QueryOption>();
                    foreach (var query in result.NextPageRequest.QueryOptions)
                    {
                        queryOptions.Add(new QueryOption(query.Name, query.Value));
                    }
                    while (isNextPageAvailable)
                    {
                        var nextPageItems = await _graphClient.Me.Events[eventObj.Id].Instances.Request(queryOptions).GetAsync();

                        if (nextPageItems.Count > 0)
                        {
                            eventsList.AddRange(nextPageItems.ToList());
                        }

                        if (nextPageItems == null || nextPageItems.NextPageRequest == null)
                        {
                            isNextPageAvailable = false;
                        }
                        else
                        {
                            queryOptions = new List<QueryOption>();
                            foreach (var query in nextPageItems.NextPageRequest.QueryOptions)
                            {
                                queryOptions.Add(new QueryOption(query.Name, query.Value));
                            }
                        }
                    }
                }
            }

            return eventsList;
        }

        private async Task<Microsoft.Graph.Event> GetEventOnOutlook(string eventId, string username)
        {
            try
            {
                if (string.IsNullOrEmpty(eventId))
                {
                    _logger.LogError($"GetEventOnOutlook: EventId is null or empty for username: {username}");
                    return null;
                }

                if (string.IsNullOrEmpty(username))
                {
                    _logger.LogError($"GetEventOnOutlook: Username is null or empty for eventId: {eventId}");
                    return null;
                }

                _logger.LogInfo($"GetEventOnOutlook: Retrieving event ID: {eventId} for user: {username}");

                var _graphClient = await initialize(username);

                if (_graphClient != null)
                {
                    // Create the request headers with Prefer header set to IdType=ImmutableId
                    var requestHeaders = new List<HeaderOption>
                    {
                        new HeaderOption("Prefer", "IdType=\"ImmutableId\"")
                    };

                    var obj = await _graphClient.Me.Calendar.Events[eventId].Request(requestHeaders).GetAsync();
                    
                    if (obj != null)
                    {
                        _logger.LogInfo($"GetEventOnOutlook: Successfully retrieved event '{obj.Subject}' (ID: {eventId}) for user: {username}");
                    }
                    
                    return obj;
                }
                else
                {
                    _logger.LogError($"GetEventOnOutlook: Graph client initialization returned null for username: {username}");
                }
            }
            catch (Microsoft.Graph.ServiceException graphEx)
            {
                _logger.LogError($"GetEventOnOutlook: Microsoft Graph API error for event {eventId}, user {username}. Status: {graphEx.StatusCode}, Error: {graphEx.Message}. StackTrace: {graphEx.StackTrace}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetEventOnOutlook: Unexpected error retrieving event {eventId} for user {username}: {ex.Message}. StackTrace: {ex.StackTrace}");
            }

            return null;
        }

        private async Task<Microsoft.Graph.Event> UpdateEventOnOutlook(Microsoft.Graph.Event obj, string eventId, string username)
        {
            try
            {
                if (obj == null)
                {
                    _logger.LogError($"UpdateEventOnOutlook: Event object is null for eventId: {eventId}, username: {username}");
                    return null;
                }

                if (string.IsNullOrEmpty(eventId))
                {
                    _logger.LogError($"UpdateEventOnOutlook: EventId is null or empty for username: {username}");
                    return null;
                }

                if (string.IsNullOrEmpty(username))
                {
                    _logger.LogError($"UpdateEventOnOutlook: Username is null or empty for eventId: {eventId}");
                    return null;
                }

                _logger.LogInfo($"UpdateEventOnOutlook: Updating event '{obj.Subject}' (ID: {eventId}) for user: {username}");

                var _graphClient = await initialize(username);

                if (_graphClient != null)
                {
                    // Create the request headers with Prefer header set to IdType=ImmutableId
                    var requestHeaders = new List<HeaderOption>
                    {
                        new HeaderOption("Prefer", "IdType=\"ImmutableId\"")
                    };

                    obj = await _graphClient.Me.Calendar.Events[eventId].Request(requestHeaders).UpdateAsync(obj);
                    
                    if (obj != null)
                    {
                        _logger.LogInfo($"UpdateEventOnOutlook: Successfully updated event ID: {obj.Id} for user: {username}");
                    }
                    
                    return obj;
                }
                else
                {
                    _logger.LogError($"UpdateEventOnOutlook: Graph client initialization returned null for username: {username}");
                }
            }
            catch (Microsoft.Graph.ServiceException graphEx)
            {
                _logger.LogError($"UpdateEventOnOutlook: Microsoft Graph API error for event {eventId}, user {username}. Status: {graphEx.StatusCode}, Error: {graphEx.Message}. StackTrace: {graphEx.StackTrace}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"UpdateEventOnOutlook: Unexpected error updating event {eventId} for user {username}: {ex.Message}. StackTrace: {ex.StackTrace}");
            }

            return null;
        }

        private async Task DeleteEventOnOutlook(string eventId, string username)
        {
            try
            {
                if (string.IsNullOrEmpty(eventId))
                {
                    _logger.LogError($"DeleteEventOnOutlook: EventId is null or empty for username: {username}");
                    return;
                }

                if (string.IsNullOrEmpty(username))
                {
                    _logger.LogError($"DeleteEventOnOutlook: Username is null or empty for eventId: {eventId}");
                    return;
                }

                _logger.LogInfo($"DeleteEventOnOutlook: Deleting event ID: {eventId} for user: {username}");

                var _graphClient = await initialize(username);

                if (_graphClient != null)
                {
                    // Create the request headers with Prefer header set to IdType=ImmutableId
                    var requestHeaders = new List<HeaderOption>
                    {
                        new HeaderOption("Prefer", "IdType=\"ImmutableId\"")
                    };

                    await _graphClient.Me.Calendar.Events[eventId].Request(requestHeaders).DeleteAsync();
                    
                    _logger.LogInfo($"DeleteEventOnOutlook: Successfully deleted event ID: {eventId} for user: {username}");
                }
                else
                {
                    _logger.LogError($"DeleteEventOnOutlook: Graph client initialization returned null for username: {username}");
                }
            }
            catch (Microsoft.Graph.ServiceException graphEx)
            {
                // If event is already deleted (404), log as warning instead of error
                if (graphEx.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarn($"DeleteEventOnOutlook: Event {eventId} not found for user {username}. It may have already been deleted.");
                }
                else
                {
                    _logger.LogError($"DeleteEventOnOutlook: Microsoft Graph API error for event {eventId}, user {username}. Status: {graphEx.StatusCode}, Error: {graphEx.Message}. StackTrace: {graphEx.StackTrace}");
                    throw; // Re-throw to allow caller to handle
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DeleteEventOnOutlook: Unexpected error deleting event {eventId} for user {username}: {ex.Message}. StackTrace: {ex.StackTrace}");
                throw; // Re-throw to allow caller to handle
            }
        }

        public async Task<List<Microsoft.Graph.Event>> ReadEventsOutlookCalendar(string username, DateTime startDateTime, DateTime endDateTime)
        {
            var _graphClient = await initialize(username);

            var events = new List<Microsoft.Graph.Event>();
            if (_graphClient != null)
            {

                var options = new List<QueryOption>
                {
                    new QueryOption("startDateTime", CommonHelper.FormatDate(startDateTime)),
                    new QueryOption("endDateTime", CommonHelper.FormatDate(endDateTime))
                };

                var items = await _graphClient.Me.Calendar.Events.Request(options).GetAsync();
                if (items != null)
                {

                    events.AddRange(items.CurrentPage.ToList());

                    if (items.NextPageRequest != null)
                    {
                        bool isNextPageAvailable = true;
                        var queryOptions = new List<QueryOption>
                        {
                            new QueryOption("startDateTime", CommonHelper.FormatDate(startDateTime)),
                            new QueryOption("endDateTime", CommonHelper.FormatDate(endDateTime))
                        };
                        foreach (var query in items.NextPageRequest.QueryOptions)
                        {
                            queryOptions.Add(new QueryOption(query.Name, query.Value));
                        }
                        while (isNextPageAvailable)
                        {
                            var nextPageItems = await _graphClient.Me.Calendar.Events.Request(queryOptions).GetAsync();


                            events.AddRange(nextPageItems.CurrentPage.ToList());

                            if (nextPageItems.NextPageRequest == null)
                            {
                                isNextPageAvailable = false;
                            }
                            else
                            {
                                queryOptions = new List<QueryOption>
                                {
                                    new QueryOption("startDateTime", CommonHelper.FormatDate(startDateTime)),
                                    new QueryOption("endDateTime", CommonHelper.FormatDate(endDateTime))
                                };
                                foreach (var query in items.NextPageRequest.QueryOptions)
                                {
                                    queryOptions.Add(new QueryOption(query.Name, query.Value));
                                }
                            }
                        }
                    }
                }
            }

            return events;

        }
    }
}