using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Production;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Helpers;
using System.Reflection;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.API.Services.HangfireJobs;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;
using System.IO;
using Avalia.Urdal.DTO.Projections;
using OfficeOpenXml;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : Controller
    {
        private readonly IDBRepository<Appointment> _commonManipulations;
        private readonly IDBRepository<AppointmentOccurrence> _appointmentOccuranceRepo;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IAdminDBRepository<Tenant> _adminRepository;
        private readonly IOutlookServices _outlookServices;
        private readonly ICalendarServices _calendarServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;

        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IAuthServices _authServices;
        private readonly IAppointmentBackgroundServices _appointmentReminderServices;
        private readonly ILoggerManager _loggerManager;
        public AppointmentsController(IDBRepository<Appointment> commonManipulations,
                                       IDBRepository<AppointmentOccurrence> appointmentOccuranceRepo,
                                       IDBRepository<Order> ordersRepository,
                                       IDBRepository<DAL.Models.Translation> translationRepository,
                                       IDBRepository<Customer> customersRepository,
                                       IAdminDBRepository<Tenant> adminRepository,
                                       IOutlookServices outlookServices,
                                       ICalendarServices calendarServices,
                                       ISmtpMailboxServices smtpMailboxServices,
                                       IConfiguration configuration,
                                       IConnectionStringProvider connectionStringProvider,
                                       IDBBackgroundActionsManager backgroundActionsManager,
                                       IAuthServices authServices,
                                       IAppointmentBackgroundServices appointmentReminderServices,
                                       ILoggerManager loggerManager)
        {
            _commonManipulations = commonManipulations;
            _appointmentOccuranceRepo = appointmentOccuranceRepo;
            _customersRepository = customersRepository;
            _ordersRepository = ordersRepository;
            _outlookServices = outlookServices;
            _calendarServices = calendarServices;
            _smtpMailboxServices = smtpMailboxServices;
            _translationRepository = translationRepository;
            _adminRepository = adminRepository;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _authServices = authServices;
            _appointmentReminderServices = appointmentReminderServices;
            _loggerManager = loggerManager;
        }

        [HttpGet]
        public async Task<ActionResult<List<Appointment>>> Get()
        {
            var listOfWorkflowStates = await _commonManipulations.GetAll();
            return listOfWorkflowStates.OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentViewModel>> Get(int id, [FromServices] IMapper mapper)
        {
            var appointmentModel = new AppointmentViewModel();
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                appointmentModel = mapper.Map<AppointmentViewModel>(obj);
                if (appointmentModel != null && obj.OrderId != null)
                {
                    var orderObj = await _ordersRepository.GetById((int)obj.OrderId);
                    if (orderObj != null)
                    {
                        var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                        appointmentModel.OrderNumber = orderObj.Number;
                        appointmentModel.OrderName = orderObj.Name;
                        if (customerObj != null)
                        {
                            appointmentModel.OrderCustomerName = customerObj.Name;
                        }
                    }
                }
                return appointmentModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("get_appointment_view/{id}/{occurenceId}")]
        public async Task<ActionResult<AppointmentViewModel>> GetAppointmentView(
            [FromServices] IDBRepository<CalendarMeetingType> calenderMeetingTypeRepository,
            int id, int occurenceId, [FromServices] IMapper mapper)
        {
            var appointmentModel = new AppointmentViewModel();
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                appointmentModel = mapper.Map<AppointmentViewModel>(obj);
                if (appointmentModel != null && obj.OrderId != null)
                {
                    var orderObj = await _ordersRepository.GetById((int)obj.OrderId);
                    if (orderObj != null)
                    {
                        var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                        appointmentModel.OrderNumber = orderObj.Number;
                        appointmentModel.OrderName = orderObj.Name;
                        if (customerObj != null)
                        {
                            appointmentModel.OrderCustomerName = customerObj.Name;
                        }
                    }
                }
                if (appointmentModel.IsRecurrent && occurenceId > 0)
                {
                    var occurenceObj = await _appointmentOccuranceRepo.GetById(occurenceId);
                    if (occurenceObj != null)
                    {
                        // occurance details
                        appointmentModel.Name = occurenceObj.Name;
                        appointmentModel.Status = occurenceObj.Status ?? 0;
                        appointmentModel.Description = occurenceObj.Description;
                        appointmentModel.StartDate = occurenceObj.StartDate;
                        appointmentModel.EndDate = occurenceObj.StartDate;
                        appointmentModel.OccuranceId = occurenceObj.Id;
                        appointmentModel.MeetingLocation = occurenceObj.MeetingLocation;
                        appointmentModel.StartAt = occurenceObj.StartDate.Value.ToString("HH:mm");
                        appointmentModel.EndAt = occurenceObj.EndDate.Value.ToString("HH:mm");
                    }
                }

                if(appointmentModel.Type != null)
                {
                    var meetingTypeObj = await calenderMeetingTypeRepository.GetById((int)obj.Type);
                    if(meetingTypeObj != null)
                    {
                        appointmentModel.SyncToOutlook = meetingTypeObj.SyncToOutlook;
                    }
                }
                return appointmentModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Appointment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Appointment>> Post(Appointment obj,
            string domain
            )
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = _authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = _authServices.GetUserId();
            }
            var newObj = await _commonManipulations.Add(obj);
            newObj = await AddAppointmentSync(newObj, domain);
            return newObj;
        }

        private async Task<Appointment> AddAppointmentSync(Appointment newObj, string domain)
        {
            // bool haveOutlookEventSync = false;
            // if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;

            // Call Appointment created event!
            await _calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_CREATED);
            // Sync appointment to Outlook!
            await _outlookServices.SyncAppointmentAsOutlookEvent(newObj);

            if (domain == "avalia")
            {
                domain = "avalia_no";
            }

            if (!string.IsNullOrEmpty(domain))
            {
                var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);
                    
                if (tenantObj != null)
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                    IAppointmentBackgroundServices appointmentBackgroundServices = new AppointmentBackgroundServices(_configuration, _connectionStringProvider, _backgroundActionsManager,  _smtpConfiguration, _loggerManager);
                    var noticationView = await _calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_REMINDER);
                    if (noticationView != null)
                    {
                        string jobId = appointmentBackgroundServices.EnqueueBackgroundJob(noticationView, tenantObj);
                        newObj.HangfireJobId = jobId;
                        newObj = await _commonManipulations.Update(newObj);
                    }
                }
            }

            // await _outlookServices.CreateOrUpdateRecurrentEvents(newObj);
            return newObj;
        }

        private async Task<Appointment> UpdateAppointmentSync(Appointment mappedSavedModel, Appointment newObj, string domain)
        {
            HasAppointmentUpdate hasAppointmentUpdate = CheckDiscrepancy(mappedSavedModel, newObj);

            var userId = _authServices.GetUserId();
            var dbName = _authServices.GetDbName();

            if (hasAppointmentUpdate.HasDiscrepancy)
            {
                await _calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_UPDATED);
            }

            var updateDataModel = CommonHelper.Clone(newObj);
            updateDataModel.UpdatedOn = DateTime.Now;
            updateDataModel.UpdatedBy = userId;

            // If the appointment's time has been modified then remove the existing Job and create new!
            // if (hasAppointmentUpdate.IsTimeModified)
            {
                if (domain == "avalia")
                {
                    domain = "avalia_no";
                }

                if (domain != null)
                {
                    var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);

                    if (tenantObj != null)
                    {
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

                        IAppointmentBackgroundServices appointmentBackgroundServices = new AppointmentBackgroundServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfiguration, _loggerManager);

                        var noticationView = await _calendarServices.GetNotificationOfAppointmentContentAndSend(updateDataModel, Constants.APPOINTMENT_REMINDER);

                        if (noticationView != null)
                        {
                            string jobId = appointmentBackgroundServices.EnqueueBackgroundJob(noticationView, tenantObj);

                            updateDataModel.HangfireJobId = jobId;
                        }
                    }
                }
            }


            updateDataModel = await _commonManipulations.Update(updateDataModel);

            //Update synced appointment to Outlook!
            await _outlookServices.SyncAppointmentAsOutlookEvent(updateDataModel);

            return newObj;
        }

        private DynamicParameters constructPaginationParams(AppointmentPaginationRequest paginationRequest)
        {
            string searchTerm = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);

            string orderIds = string.Empty;
            if (paginationRequest.OrderIds != null && paginationRequest.OrderIds.Any())
            {
                orderIds = JsonConvert.SerializeObject(paginationRequest.OrderIds);
            }
            parameters.Add("@orderIds", orderIds);

            string appointmentForIds = string.Empty;
            if (paginationRequest.AppointmentForIds != null && paginationRequest.AppointmentForIds.Any())
            {
                appointmentForIds = JsonConvert.SerializeObject(paginationRequest.AppointmentForIds);
            }
            parameters.Add("@appointmentForIds", appointmentForIds);

            string type = string.Empty;
            if (paginationRequest.TypeIds != null && paginationRequest.TypeIds.Any())
            {
                type = JsonConvert.SerializeObject(paginationRequest.TypeIds);
            }
            parameters.Add("@typeIds", type);

            string status = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Any())
            {
                status = JsonConvert.SerializeObject(paginationRequest.StatusIds);
            }
            parameters.Add("@statusIds", status);

            string leads = string.Empty;
            if (paginationRequest.LeadIds != null && paginationRequest.LeadIds.Any())
            {
                leads = JsonConvert.SerializeObject(paginationRequest.LeadIds);
            }
            parameters.Add("@leadIds", leads);

            string customers = string.Empty;
            if (paginationRequest.CustomerIds != null && paginationRequest.CustomerIds.Any())
            {
                customers = JsonConvert.SerializeObject(paginationRequest.CustomerIds);
            }
            parameters.Add("@customerIds", customers);

            parameters.Add("@dateFrom", paginationRequest.DateFrom);
            parameters.Add("@dateTill", paginationRequest.DateTill);

            var userId = _authServices.GetUserId();
            parameters.Add("@user_id", userId);
            parameters.Add("@myAppointmentOnly", paginationRequest.MyAppointmentsOnly == true ? 1 : 0);


            if (length <= 0) length = Int32.MaxValue - 1;

            int offset = (start * length) - length;

            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            return parameters;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<AppointmentPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            AppointmentPaginationRequest paginationRequest)
        {
            var parameters = constructPaginationParams(paginationRequest);
            
            PaginationResponse<AppointmentPaginationModel> appointmentPaginationResult = new PaginationResponse<AppointmentPaginationModel>();
            appointmentPaginationResult.items = await dBProcedureRepository.P_PaginateAppointments(parameters);
            appointmentPaginationResult.total = appointmentPaginationResult.items != null && appointmentPaginationResult.items.Any() ? (int)appointmentPaginationResult.items.FirstOrDefault().Total : 0;

            return appointmentPaginationResult;
        }

        [HttpPut]
        [Route("set_as_completed/{id}/{appointmentId}")]
        public async Task<ActionResult<bool>> SetEventAsCompleted(int id, int appointmentId, bool setAllAsCompleted,
            [FromServices] IDBRepository<CalendarMeetingState> stateRepository)
        {
            var occuranceList = await _appointmentOccuranceRepo.GetMultiple(x => x.AppointmentId == appointmentId);
            var closedStatus = await stateRepository.GetSingle(x => x.IsClosed == true);
            var appointmentObj = await _commonManipulations.GetById(appointmentId);
            if (appointmentObj != null)
            {
                var parameters = new Dictionary<string, object>();
                if (closedStatus != null)
                {
                    parameters.Add("status", closedStatus.Id);
                }

                if (setAllAsCompleted)
                {
                    await _commonManipulations.Update(appointmentObj, parameters);
                    await _appointmentOccuranceRepo.UpdateMultiple(occuranceList.ToList(), parameters);
                } else
                {
                    if (id == appointmentId)
                    {
                        await _commonManipulations.Update(appointmentObj, parameters);
                    }
                    else
                    {
                        // just update this occurance alone!
                        var currentOccurance = occuranceList.FirstOrDefault(x => x.Id == id);
                        if (currentOccurance != null)
                        {
                            await _appointmentOccuranceRepo.Update(currentOccurance, parameters);
                        }
                    }
                }
            }

            return true;
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> ExportXlsx(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            AppointmentPaginationRequest paginationRequest)
        {
            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;

            var parameters = constructPaginationParams(paginationRequest);
            var items = await dBProcedureRepository.P_PaginateAppointments(parameters);
            
            var filePath = await ConstructXlsx(items);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("update_recurrent/{id}")]
        public async Task<ActionResult<Appointment>> UpdateRecurrent(
            [FromBody] OccuranceView occuranceView,
            int id, string type, string domain)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);

            if(occuranceView != null)
            {
                if(occuranceView.AppointmentOccurrence != null && occuranceView.AppointmentOccurrence.StartDate != null && occuranceView.AppointmentOccurrence.EndDate != null)
                {
                    occuranceView.AppointmentOccurrence.EndDate = CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(occuranceView.AppointmentOccurrence.StartDate.Value, "yyyy-MM-dd")}T{occuranceView.AppointmentOccurrence.EndDate.Value.ToString("HH:mm")}:00");
                }
                if(occuranceView.Appointment != null)
                {
                    occuranceView.Appointment.EndDate = CommonHelper.ParseStringToDate($"{CommonHelper.FormatDate(occuranceView.AppointmentOccurrence.StartDate.Value, "yyyy-MM-dd")}T{occuranceView.Appointment.EndDate.Value.ToString("HH:mm")}:00");
                }
            }

            Appointment appointment = occuranceView.Appointment;
            AppointmentOccurrence appointmentOccurrence = occuranceView.AppointmentOccurrence;

            var userId = _authServices.GetUserId();

            if (type == Constants.THIS_EVENT_ONLY)
            {
                occuranceView.AppointmentOccurrence.EndDate = occuranceView.AppointmentOccurrence.EndDate;
                await _outlookServices.UpdateASpecificEvent(occuranceView);
            }
            else if (type == Constants.ALL_EVENTS_IN_SERIES)
            {
                var appointmentId = appointment.Id;
                var appointmentObj = await _commonManipulations.GetSingle(x => x.Id == appointmentId);
                var appointmentCloneObj = CommonHelper.Clone(appointmentObj);
                if (appointmentObj != null)
                {
                    appointmentObj = appointment;
                    appointmentObj.Id = appointmentId;
                    // this all day, so take the start from the actual appointment!
                    appointmentObj.StartDate = appointmentCloneObj.StartDate;
                    var updatedModelObj = await _commonManipulations.Update(appointmentObj);

                    await UpdateAppointmentSync(appointmentObj, updatedModelObj, domain);
                }


                var occuranceList = await _appointmentOccuranceRepo.GetMultiple(x => x.AppointmentId == id);
                if (occuranceList != null)
                {
                    // Update all the occurance status value here!
                    var statusParameters = new Dictionary<string, object>
                    {
                        { "status", appointment.Status },
                        { "meetinglocation", appointment.MeetingLocation }
                    };
                    await _appointmentOccuranceRepo.UpdateMultiple(occuranceList.ToList(), statusParameters);
                }
            }
            else if (type == Constants.UPCOMING_EVENTS)
            {
                if (obj.StartDate.Value.Date == appointment.StartDate.Value.Date)
                {
                    // do the same logic in ALL_EVENTS_IN_SERIES
                    var appointmentId = appointment.Id;
                    var appointmentObj = await _commonManipulations.GetSingle(x => x.Id == appointmentId);
                    var appointmentCloneObj = CommonHelper.Clone(appointmentObj);
                    if (appointmentObj != null)
                    {
                        appointmentObj = appointment;
                        appointmentObj.Id = appointmentId;
                        // this all day, so take the start from the actual appointment!
                        appointmentObj.StartDate = appointmentCloneObj.StartDate;
                        var updatedModelObj = await _commonManipulations.Update(appointmentObj);

                        await UpdateAppointmentSync(appointmentObj, updatedModelObj, domain);
                    }

                } else
                {
                    var newAppointmentObj = CommonHelper.Clone(appointment);
                    newAppointmentObj.Id = 0;
                    newAppointmentObj.ICalUId = null;
                    newAppointmentObj.OutlookEventId = null;
                    if (newAppointmentObj != null)
                    {
                        newAppointmentObj.CreatedOn = DateTime.Now;
                        newAppointmentObj.CreatedBy = userId;
                        newAppointmentObj.UpdatedOn = DateTime.Now;
                        newAppointmentObj.UpdatedBy = userId;
                    }
                    var newObj = await _commonManipulations.Add(newAppointmentObj);
                    await AddAppointmentSync(newObj, domain);

                    // Update the following event!
                    DateTime date = (DateTime)appointment.StartDate;
                    DateTime reducedDate = date.AddDays(-1);
                    obj.RecurrentUntil = reducedDate;
                    if (obj.StartDate > obj.RecurrentUntil)
                    {
                        obj.RecurrentUntil = obj.StartDate;
                    }
                    var updatedModel = await _commonManipulations.Update(obj);

                    await UpdateAppointmentSync(obj, updatedModel, domain);
                }
            }
            return obj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Appointment>> Put([FromBody] Dictionary<string, object> parameters,
                                                        string domain, int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var mappedSavedModel = CommonHelper.Clone(obj);
                var newObj = await _commonManipulations.Update(obj, parameters);
                var updateDataModel = await UpdateAppointmentSync(mappedSavedModel, newObj, domain);

                return updateDataModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                await DeleteAppointment(obj);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                foreach (var id in ids.ids)
                {
                    var obj = await _commonManipulations.GetSingle(x => x.Id == id);

                    if (obj != null)
                    {
                        await DeleteAppointment(obj);
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task DeleteAppointment(Appointment obj)
        {
            if (obj != null)
            {
                if (obj.IsPrivate && obj.AppointmentFor != _authServices.GetUserId())
                {
                    // it is a private appointment!
                }
                else
                {
                    _appointmentReminderServices.DeleteHangfireJobId(obj.HangfireJobId);

                    await _commonManipulations.Delete(obj);

                    // Delete appointment from outlook calendar!
                    await Task.Run(() => _outlookServices.SyncAppointmentAsOutlookEvent(obj, true));
                }
            }
        }

        [HttpDelete]
        [Route("delete_occurrence/{id}")]
        public async Task<ActionResult<bool>> DeleteOccurrence(int id, string type, string domain)
        {
            var obj = await _appointmentOccuranceRepo.GetById(id);
            if (obj != null)
            {
                if(string.IsNullOrEmpty(type))
                {
                    throw new Exception("No delete type was specified!");
                }
                if(type == Constants.ALL_EVENTS_IN_SERIES)
                {
                    var appointmentObj = await _commonManipulations.GetById(obj.AppointmentId);
                    if(appointmentObj != null)
                    {
                        _appointmentReminderServices.DeleteHangfireJobId(appointmentObj.HangfireJobId);
                        
                        await _commonManipulations.Delete(appointmentObj);

                        // Delete appointment from outlook calendar!
                        await Task.Run(() => _outlookServices.SyncAppointmentAsOutlookEvent(appointmentObj, true));
                    }
                    else
                    {
                        throw new Exception("The master appointment was not found!");
                    }
                }
                else if(type == Constants.THIS_EVENT_ONLY)
                {
                    // Delete appointment from outlook calendar!
                    await _outlookServices.DeleteOccurrenceEvent(obj);
                    await _appointmentOccuranceRepo.Delete(obj);
                } 
                else if (type == Constants.UPCOMING_EVENTS)
                {
                    var appointmentObj = await _commonManipulations.GetSingle(x => x.Id == obj.AppointmentId);
                    if (appointmentObj != null && obj.StartDate != null)
                    {
                        var mappedSavedModel = CommonHelper.Clone(appointmentObj);
                        appointmentObj.RecurrentUntil = obj.StartDate.Value.Date.AddDays(-1);
                        var updateDataModel = await _commonManipulations.Update(appointmentObj);
                        updateDataModel = await UpdateAppointmentSync(mappedSavedModel, updateDataModel, domain);
                    }

                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        
        public static HasAppointmentUpdate CheckDiscrepancy<T>(T model1, T model2)
        {
            HasAppointmentUpdate hasAppointmentUpdate = new HasAppointmentUpdate();
            if (model1 == null || model2 == null)
            {
                return hasAppointmentUpdate;
            }

            Type type = typeof(T);
            PropertyInfo[] properties = Avalia.Urdal.DAL.Infrastructure.TypeMetadataCache.GetProperties(type);

            foreach (PropertyInfo property in properties)
            {
                Appointment toBeUpdated = (Appointment)(object)model2;
                if (toBeUpdated.IsReminderSent && property.Name == "StartDate" || property.Name == "StartAt")
                {
                    Appointment savedModel = (Appointment)(object)model1;

                    // check if the startdate/startat changed, if yes set IsReminderSent to false!
                    string savedDate = savedModel.StartDate != null ? savedModel.StartDate.Value.Date.ToString("dd-MM-yyyy") : string.Empty;
                    string toBeSavedDate = toBeUpdated.StartDate != null ? toBeUpdated.StartDate.Value.Date.ToString("dd-MM-yyyy") : string.Empty;

                    string savedTime = savedModel.StartAt;
                    string toBeSavedTime = toBeUpdated.StartAt;
                    if ((savedDate != toBeSavedDate) || (savedTime != toBeSavedTime))
                    {
                        hasAppointmentUpdate.IsTimeModified = true;
                    }
                }

                if (property.Name != "UpdatedOn" && property.Name != "UpdatedBy")
                {
                    object value1 = property.GetValue(model1);
                    object value2 = property.GetValue(model2);

                    if (!Equals(value1, value2))
                    {
                        hasAppointmentUpdate.HasDiscrepancy = true;
                        return hasAppointmentUpdate;
                    }
                }
            }
            return hasAppointmentUpdate;
        }

        private async Task<string> ConstructXlsx(IEnumerable<AppointmentPaginationModel> appointments)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            // var internalApprovalList = await _approvalHistoryRepository.GetAll();
            // var usersList = await _userDBRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Appointments_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Appointments");
                int row = 1;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.appointment.name", lang, translations); // "Serial Number";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.appointment.appointmentFor", lang, translations); // "Equipment Name";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations); // "Equipment Type";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations); // "Approved";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.startDate", lang, translations);  // "Approved by";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.endDate", lang, translations);  // "Approved by";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.from", lang, translations);  // "Approved by";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.till", lang, translations);  // "Approved by";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerName", lang, translations);  // "Approved by";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.leadName", lang, translations);  // "Approved by";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.order", lang, translations);  // "Approved by";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;


                if (appointments != null && appointments.Any())
                {
                    foreach (var appointment in appointments)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = appointment.Name ?? string.Empty;
                        worksheet.Cells[$"B{row}"].Value = appointment.AppointmentForName ?? string.Empty;

                        worksheet.Cells[$"C{row}"].Value = appointment.StatusName ?? string.Empty;
                        worksheet.Cells[$"D{row}"].Value = appointment.TypeName ?? string.Empty;

                        worksheet.Cells[$"E{row}"].Value = appointment.StartDate != null ? appointment.StartDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                        worksheet.Cells[$"F{row}"].Value = appointment.EndDate != null ? appointment.EndDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                        worksheet.Cells[$"G{row}"].Value = !string.IsNullOrEmpty(appointment.StartAt) ? appointment.StartAt : string.Empty;
                        worksheet.Cells[$"H{row}"].Value = !string.IsNullOrEmpty(appointment.EndAt) ? appointment.EndAt : string.Empty;

                        worksheet.Cells[$"I{row}"].Value = appointment.Customer_Name ?? string.Empty;
                        worksheet.Cells[$"J{row}"].Value = appointment.Lead_Name ?? string.Empty;

                        var orderTextProps = new List<string>() { appointment.Order_Number != null && appointment.Order_Number > 0 ? appointment.Order_Number.ToString() : string.Empty, appointment.Order_Name };
                        orderTextProps = orderTextProps.Where(x => !string.IsNullOrEmpty(x)).ToList();

                        var orderText = string.Empty;

                        worksheet.Cells[$"K{row}"].Value = string.Join(" - ", orderTextProps.ToArray());
                    }
                }

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
