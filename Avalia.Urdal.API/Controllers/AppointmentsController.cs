using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Models.Production;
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

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : Controller
    {
        private readonly IDBRepository<Appointment> _commonManipulations;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IOutlookServices _outlookServices;
        private readonly IBinServices _binServices;
       public AppointmentsController(IDBRepository<Appointment> commonManipulations, 
                                      IDBRepository<Order> ordersRepository,
                                      IDBRepository<Customer> customersRepository,
                                      IOutlookServices outlookServices,
                                      IBinServices binServices)
        {
            _commonManipulations = commonManipulations;
            _customersRepository = customersRepository;
            _ordersRepository = ordersRepository;
            _outlookServices = outlookServices;
            _binServices = binServices;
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

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Appointment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Appointment>> Post(Appointment obj, [FromServices] IAuthServices authServices,
            [FromServices] ICalendarServices calendarServices,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            string domain,
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IBackgroundJobClient backgroundJobClient,
            [FromServices] IConfiguration configuration)
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = authServices.GetUserId();
            }
            if (domain == "avalia")
            {
                domain = "avalia_no";
            }
            var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
            bool haveOutlookEventSync = false;
            if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
            var newObj = await _commonManipulations.Add(obj);
            // Call Appointment created event!
            await calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_CREATED, haveOutlookEventSync);
            // Sync appointment to Outlook!
            await _outlookServices.SyncAppointmentAsOutlookEvent(newObj);
            if (newObj.ReminderInMins != null && newObj.ReminderInMins > 0)
            {
                if (domain != null)
                {
                    if (tenantObj != null)
                    {
                        var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                        IAppointmentBackgroundServices appointmentBackgroundServices = new AppointmentBackgroundServices(backgroundJobClient,
                            configuration, _smtpConfiguration);
                        var noticationView = await calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_REMINDER, haveOutlookEventSync);
                        if (noticationView != null)
                        {
                            string jobId = appointmentBackgroundServices.EnqueueBackgroundJob(noticationView, authServices.GetDbName());
                            newObj.HangfireJobId = jobId;
                            newObj = await _commonManipulations.Update(newObj);
                        }
                    }
                    else
                    {
                        throw new Exception($"No such tenant ({domain}) found!");
                    }
                }
            }

            return newObj;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<AppointmentPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IAuthServices authServices,
            AppointmentPaginationRequest paginationRequest)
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
            if (paginationRequest.OrderIds != null && paginationRequest.OrderIds.Count > 0)
            {
                orderIds = JsonConvert.SerializeObject(paginationRequest.OrderIds);
            }
            parameters.Add("@orderIds", orderIds);

            string appointmentForIds = string.Empty;
            if (paginationRequest.AppointmentForIds != null && paginationRequest.AppointmentForIds.Count > 0)
            {
                appointmentForIds = JsonConvert.SerializeObject(paginationRequest.AppointmentForIds);
            }
            parameters.Add("@appointmentForIds", appointmentForIds);

            string type = string.Empty;
            if (paginationRequest.TypeIds != null && paginationRequest.TypeIds.Count > 0)
            {
                type = JsonConvert.SerializeObject(paginationRequest.TypeIds);
            }
            parameters.Add("@typeIds", type);

            string status = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Count > 0)
            {
                status = JsonConvert.SerializeObject(paginationRequest.StatusIds);
            }
            parameters.Add("@statusIds", status);

            string leads = string.Empty;
            if (paginationRequest.LeadIds != null && paginationRequest.LeadIds.Count > 0)
            {
                leads = JsonConvert.SerializeObject(paginationRequest.LeadIds);
            }
            parameters.Add("@leadIds", leads);

            string customers = string.Empty;
            if (paginationRequest.CustomerIds != null && paginationRequest.CustomerIds.Count > 0)
            {
                customers = JsonConvert.SerializeObject(paginationRequest.CustomerIds);
            }
            parameters.Add("@customerIds", customers);

            parameters.Add("@dateFrom", paginationRequest.DateFrom);
            parameters.Add("@dateTill", paginationRequest.DateTill);

            var userId = authServices.GetUserId();
            parameters.Add("@user_id", userId);
            parameters.Add("@myAppointmentOnly", paginationRequest.MyAppointmentsOnly == true ? 1 : 0);

            PaginationResponse<AppointmentPaginationModel> appointmentPaginationResult = new PaginationResponse<AppointmentPaginationModel>();

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);
            appointmentPaginationResult.items = await dBProcedureRepository.P_PaginateAppointments(parameters);
            appointmentPaginationResult.total = appointmentPaginationResult.items != null && appointmentPaginationResult.items.Count() > 0 ? (int)appointmentPaginationResult.items.FirstOrDefault().Total : 0;

            return appointmentPaginationResult;
        }

        [HttpPost]
        [Route("update_recurrent/{id}")]
        public async Task<ActionResult<Appointment>> UpdateRecurrent(Appointment appointment, int id, string type,
            string domain,
            [FromServices] IAuthServices authServices,
            [FromServices] ICalendarServices calendarServices,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IBackgroundJobClient backgroundJobClient,
            [FromServices] IAppointmentBackgroundServices appointmentReminderServices,
            [FromServices] IConfiguration configuration)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (type == Constants.THIS_EVENT_ONLY)
            {
                obj.StartDate = appointment.StartDate;
                obj.StartAt = appointment.StartAt;
                obj.EndAt = appointment.EndAt;
                obj.IsRecurrent = false;
                obj.RecurrentInterval = 0;
                obj.RecurrentUntil = null;
                obj.RecurrentPeriod = null;
                obj.RecurrentType = null;
                obj.SeriesId = id;
                obj.ICalUId = null;
                if (obj != null)
                {
                    obj.CreatedOn = DateTime.Now;
                    obj.CreatedBy = authServices.GetUserId();
                    obj.UpdatedOn = DateTime.Now;
                    obj.UpdatedBy = authServices.GetUserId();
                }
                if (domain == "avalia")
                {
                    domain = "avalia_no";
                }
                var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                bool haveOutlookEventSync = false;
                if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
                var newObj = await _commonManipulations.Add(obj);
                // Call Appointment created event!
                await calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_CREATED, haveOutlookEventSync);
                // Sync appointment to Outlook!
                await _outlookServices.SyncAppointmentAsOutlookEvent(newObj);
                if (newObj.ReminderInMins != null && newObj.ReminderInMins > 0)
                {
                    if (domain != null)
                    {
                        if (tenantObj != null)
                        {
                            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                            IAppointmentBackgroundServices appointmentBackgroundServices = new AppointmentBackgroundServices(backgroundJobClient,
                                configuration, _smtpConfiguration);
                            var noticationView = await calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_REMINDER, haveOutlookEventSync);
                            if (noticationView != null)
                            {
                                string jobId = appointmentBackgroundServices.EnqueueBackgroundJob(noticationView, authServices.GetDbName());
                                newObj.HangfireJobId = jobId;
                                newObj = await _commonManipulations.Update(newObj);
                            }
                        }
                        else
                        {
                            throw new Exception($"No such tenant ({domain}) found!");
                        }
                    }
                }
            } 
            else if (type == Constants.ALL_EVENTS_IN_SERIES)
            {
                var actualId = appointment.SeriesId ?? appointment.Id;
                var seriesEventObj = await _commonManipulations.GetMultiple(x => x.Id == obj.SeriesId || x.SeriesId == obj.Id);
                if (seriesEventObj != null)
                {
                    foreach (var deleteObj in seriesEventObj)
                    {
                        if (deleteObj.SeriesId != 0 && deleteObj.SeriesId != null)
                        {
                            await _commonManipulations.Delete(deleteObj);
                        }
                    }
                }
                var currentSeriesObj = await _commonManipulations.GetSingle(x => x.Id == actualId);
                if (currentSeriesObj != null)
                {
                    currentSeriesObj = appointment;
                    currentSeriesObj.Id = actualId;
                    var updatedModelObj = await _commonManipulations.Update(currentSeriesObj);

                    // Sync to outlook, have to clean up!
                    HasAppointmentUpdate hasAppointmentUpdate = CheckDiscrepancy(currentSeriesObj, updatedModelObj);
                    if (domain == "avalia")
                    {
                        domain = "avalia_no";
                    }
                    var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                    bool haveOutlookEventSync = false;
                    if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
                    if (hasAppointmentUpdate.HasDiscrepancy)
                    {
                        // Call Appointment updated Event!
                        await calendarServices.GetNotificationOfAppointmentContentAndSend(updatedModelObj, Constants.APPOINTMENT_UPDATED, haveOutlookEventSync);
                    }

                    var updateDataModel = CommonHelper.Clone(updatedModelObj);
                    updateDataModel.UpdatedOn = DateTime.Now;
                    updateDataModel.UpdatedBy = authServices.GetUserId();

                    // If reminder is removed from the model then delete the job!
                    if (updateDataModel.ReminderInMins == null || updateDataModel.ReminderInMins == 0)
                    {
                        if (!string.IsNullOrEmpty(updateDataModel.HangfireJobId))
                        {
                            appointmentReminderServices.DeleteHangfireJobId(updateDataModel.HangfireJobId);
                        }
                    }

                    // If the appointment's time has been modified then remove the existing Job and create new!
                    if (hasAppointmentUpdate.IsTimeModified)
                    {
                        updateDataModel.IsReminderSent = false;

                        // remove existing job and create new!
                        if (!string.IsNullOrEmpty(updateDataModel.HangfireJobId))
                        {
                            appointmentReminderServices.DeleteHangfireJobId(updateDataModel.HangfireJobId);
                        }

                        if (updateDataModel.ReminderInMins != null && updateDataModel.ReminderInMins > 0)
                        {
                            if (domain != null)
                            {
                                if (tenantObj != null)
                                {
                                    var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                                    IAppointmentBackgroundServices appointmentBackgroundServices = new AppointmentBackgroundServices(backgroundJobClient,
                                        configuration, _smtpConfiguration);
                                    var noticationView = await calendarServices.GetNotificationOfAppointmentContentAndSend(updateDataModel, Constants.APPOINTMENT_REMINDER, haveOutlookEventSync);
                                    if (noticationView != null)
                                    {
                                        string jobId = appointmentBackgroundServices.EnqueueBackgroundJob(noticationView, authServices.GetDbName());
                                        updateDataModel.HangfireJobId = jobId;
                                    }
                                }
                                else
                                {
                                    throw new Exception($"No such tenant ({domain}) found!");
                                }
                            }
                        }
                    }
                    updateDataModel = await _commonManipulations.Update(updateDataModel);

                    // Update synced appointment to Outlook!
                    await Task.Run(() => _outlookServices.SyncAppointmentAsOutlookEvent(updateDataModel));
                }
            } else
            {
                var actualId = appointment.SeriesId ?? appointment.Id;
                var newAppointmentObj = CommonHelper.Clone(appointment);
                newAppointmentObj.Id = 0;
                newAppointmentObj.ICalUId = null;
                if (newAppointmentObj != null)
                {
                    newAppointmentObj.CreatedOn = DateTime.Now;
                    newAppointmentObj.CreatedBy = authServices.GetUserId();
                    newAppointmentObj.UpdatedOn = DateTime.Now;
                    newAppointmentObj.UpdatedBy = authServices.GetUserId();
                }
                if (domain == "avalia")
                {
                    domain = "avalia_no";
                }
                var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                bool haveOutlookEventSync = false;
                if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
                var newObj = await _commonManipulations.Add(newAppointmentObj);
                // Call Appointment created event!
                await calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_CREATED, haveOutlookEventSync);
                // Sync appointment to Outlook!
                await _outlookServices.SyncAppointmentAsOutlookEvent(newObj);
                if (newObj.ReminderInMins != null && newObj.ReminderInMins > 0)
                {
                    if (domain != null)
                    {
                        if (tenantObj != null)
                        {
                            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                            IAppointmentBackgroundServices appointmentBackgroundServices = new AppointmentBackgroundServices(backgroundJobClient,
                                configuration, _smtpConfiguration);
                            var noticationView = await calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_REMINDER, haveOutlookEventSync);
                            if (noticationView != null)
                            {
                                string jobId = appointmentBackgroundServices.EnqueueBackgroundJob(noticationView, authServices.GetDbName());
                                newObj.HangfireJobId = jobId;
                                newObj = await _commonManipulations.Update(newObj);
                            }
                        }
                        else
                        {
                            throw new Exception($"No such tenant ({domain}) found!");
                        }
                    }
                }
                DateTime date = (DateTime)appointment.StartDate;
                DateTime reducedDate = date.AddDays(-1);
                obj.RecurrentUntil = reducedDate;
                await _commonManipulations.Update(obj);
            }
            return obj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Appointment>> Put([FromServices] IAuthServices authServices,
                                                        [FromServices] ICalendarServices calendarServices,
                                                        [FromServices] ISmtpMailboxServices smtpMailboxServices,
                                                        [FromServices] IAppointmentBackgroundServices appointmentReminderServices,
                                                        [FromServices] IAdminDBRepository<Tenant> adminRepository,
                                                        [FromServices] IBackgroundJobClient backgroundJobClient,
                                                        [FromServices] IConfiguration configuration,
                                                        [FromBody] Dictionary<string, object> parameters,
                                                        string domain, int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var mappedSavedModel = CommonHelper.Clone(obj);
                var newObj = await _commonManipulations.Update(obj, parameters);
                HasAppointmentUpdate hasAppointmentUpdate = CheckDiscrepancy(mappedSavedModel, newObj);
                if (domain == "avalia")
                {
                    domain = "avalia_no";
                }
                var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                bool haveOutlookEventSync = false;
                if (tenantObj != null && tenantObj.HaveOutlookEventSync == true) haveOutlookEventSync = true;
                if (hasAppointmentUpdate.HasDiscrepancy)
                {
                    // Call Appointment updated Event!
                    await calendarServices.GetNotificationOfAppointmentContentAndSend(newObj, Constants.APPOINTMENT_UPDATED, haveOutlookEventSync);
                }

                var updateDataModel = CommonHelper.Clone(newObj);
                updateDataModel.UpdatedOn = DateTime.Now;
                updateDataModel.UpdatedBy = authServices.GetUserId();

                // If reminder is removed from the model then delete the job!
                if (updateDataModel.ReminderInMins == null || updateDataModel.ReminderInMins == 0)
                {
                    if (!string.IsNullOrEmpty(updateDataModel.HangfireJobId))
                    {
                        appointmentReminderServices.DeleteHangfireJobId(updateDataModel.HangfireJobId);
                    }
                }

                // If the appointment's time has been modified then remove the existing Job and create new!
                if (hasAppointmentUpdate.IsTimeModified)
                {
                    updateDataModel.IsReminderSent = false;

                    // remove existing job and create new!
                    if (!string.IsNullOrEmpty(updateDataModel.HangfireJobId))
                    {
                        appointmentReminderServices.DeleteHangfireJobId(updateDataModel.HangfireJobId);
                    }

                    if (updateDataModel.ReminderInMins != null && updateDataModel.ReminderInMins > 0)
                    {
                        if (domain != null)
                        {
                            if (tenantObj != null)
                            {
                                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                                IAppointmentBackgroundServices appointmentBackgroundServices = new AppointmentBackgroundServices(backgroundJobClient,
                                    configuration, _smtpConfiguration);
                                var noticationView = await calendarServices.GetNotificationOfAppointmentContentAndSend(updateDataModel, Constants.APPOINTMENT_REMINDER, haveOutlookEventSync);
                                if (noticationView != null)
                                {
                                    string jobId = appointmentBackgroundServices.EnqueueBackgroundJob(noticationView, authServices.GetDbName());
                                    updateDataModel.HangfireJobId = jobId;
                                }
                            }
                            else
                            {
                                throw new Exception($"No such tenant ({domain}) found!");
                            }
                        }
                    }
                }
                updateDataModel = await _commonManipulations.Update(updateDataModel);

                // Update synced appointment to Outlook!
                await Task.Run(() => _outlookServices.SyncAppointmentAsOutlookEvent(updateDataModel));

                return updateDataModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id,
            [FromServices] IAppointmentBackgroundServices appointmentReminderServices,
            [FromServices] IAuthServices authServices
            )
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (obj.IsPrivate && obj.AppointmentFor != authServices.GetUserId())
                {
                    // it is a private appointment!
                } 
                else
                {
                    if (!string.IsNullOrEmpty(obj.HangfireJobId))
                    {
                        appointmentReminderServices.DeleteHangfireJobId(obj.HangfireJobId);
                    }
                
                    await _commonManipulations.Delete(obj);
                    await _binServices.AddToBin((int)ModuleIdConstants.APPOINTMENT, obj);

                    // Delete appointment from outlook calendar!
                    await Task.Run(() => _outlookServices.SyncAppointmentAsOutlookEvent(obj, true));

                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids,
            [FromServices] IAppointmentBackgroundServices appointmentReminderServices,
            [FromServices] IAuthServices authServices
            )
        {
            if (ids != null && ids.ids != null)
            {
                foreach (var id in ids.ids)
                {
                    var obj = await _commonManipulations.GetSingle(x => x.Id == id);

                    if (obj != null)
                    {
                        if (obj.IsPrivate && obj.AppointmentFor != authServices.GetUserId())
                        {
                            // it is a private appointment!
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(obj.HangfireJobId))
                            {
                                appointmentReminderServices.DeleteHangfireJobId(obj.HangfireJobId);
                            }

                            await _commonManipulations.Delete(obj);
                            await _binServices.AddToBin((int)ModuleIdConstants.APPOINTMENT, obj);

                            // Delete appointment from outlook calendar!
                            await Task.Run(() => _outlookServices.SyncAppointmentAsOutlookEvent(obj, true));
                        }
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_recurrent/{id}")]
        public async Task<ActionResult<bool>> DeleteRecurrent(int id, string type, string currentdate,
            [FromServices] IAppointmentBackgroundServices appointmentReminderServices,
            [FromServices] IAuthServices authServices
            )
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var seriesEventObj = new List<Appointment>();
                if (type == Constants.ALL_EVENTS_IN_SERIES)
                {
                    var actualId = obj.SeriesId ?? obj.Id;
                    seriesEventObj = (List<Appointment>)await _commonManipulations.GetMultiple(x => x.Id == obj.SeriesId || x.SeriesId == obj.Id || x.Id == obj.Id);
                } else if (type == Constants.UPCOMING_EVENTS)
                {
                    var actualId = obj.SeriesId ?? obj.Id;
                    DateTime dateTime = DateTime.Parse(currentdate);
                    DateTime date = (DateTime)dateTime;
                    DateTime reducedDate = date.AddDays(-1);
                    obj.RecurrentUntil = reducedDate;
                    await _commonManipulations.Update(obj);
                } else if (type == Constants.THIS_EVENT_ONLY)
                {
                    List<string> stringList = new List<string>();
                    if (obj.ExcludedDates != null)
                    {
                        stringList = JsonConvert.DeserializeObject<List<string>>(obj.ExcludedDates);
                    }
                    stringList.Add(currentdate);
                    string[] updatedStringArray = stringList.ToArray();
                    string updatedJsonString = JsonConvert.SerializeObject(updatedStringArray);
                    obj.ExcludedDates = updatedJsonString;
                    await _commonManipulations.Update(obj);
                }
                if (seriesEventObj != null)
                {
                    foreach (var deleteObj in seriesEventObj)
                    {
                        if (!string.IsNullOrEmpty(obj.HangfireJobId))
                        {
                            appointmentReminderServices.DeleteHangfireJobId(obj.HangfireJobId);
                        }
                        await _commonManipulations.Delete(deleteObj);
                        await _binServices.AddToBin((int)ModuleIdConstants.APPOINTMENT, deleteObj);
                        // Delete appointment from outlook calendar!
                        await Task.Run(() => _outlookServices.SyncAppointmentAsOutlookEvent(obj, true));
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
            PropertyInfo[] properties = type.GetProperties();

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
    }
}
