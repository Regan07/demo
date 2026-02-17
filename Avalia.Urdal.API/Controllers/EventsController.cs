using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Hangfire;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.API.Interfaces;
using Spire.Doc;
using Spire.Doc.Interface;
using System.Linq.Expressions;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IDBRepository<Event> _dBRepository;
        private readonly IDBRepository<EventStatusList> _eventStatusListRepository;
        private readonly IDBRepository<EventType> _eventTypeRepository;
        private readonly IDBRepository<EventLocation> _eventLocationRepository;
        private readonly IDBRepository<EventCategory> _eventCategoryRepository;
        private readonly IDBRepository<EventNotificationSetting> _notificationSettingRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<User> _userRepository;

        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IDeviationServices _deviationServices;
        private readonly IDeviationBackgroundJob _deviationBackgroundServices;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IMailHistoryTrackingServices _mailHistoryTrackingServices;

        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ISmtpConfiguration _smtpConfig;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IAuthServices _authServices;

        public EventsController(IDBRepository<Event> dBRepository,
            IDBRepository<EventStatusList> eventStatusListRepository,
            IDBRepository<EventType> eventTypeRepository,
            IDBRepository<EventNotificationSetting> notificationSettingRepository,
            IDBRepository<Order> orderRepository,
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IDBRepository<EventLocation> eventLocationRepository,
            IDBRepository<User> userRepository,
            IDBRepository<EventCategory> eventCategoryRepository,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices sharePointFolderServices,
            IOrderOverviewServices orderOverviewServices,
            IBackgroundJobClient backgroundJobClient,
            IDeviationServices deviationServices,
            IWebHostEnvironment hostingEnvironment,
            IConnectionStringProvider connectionStringProvider,
            ISmtpMailboxServices smtpMailboxServices,
            IAuthServices authServices,
            IMailHistoryTrackingServices mailHistoryTrackingServices,
            IDeviationBackgroundJob deviationBackgroundServices,
            ISmtpConfiguration smtpConfig)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _eventStatusListRepository = eventStatusListRepository;
            _eventTypeRepository = eventTypeRepository;
            _eventLocationRepository = eventLocationRepository;
            _eventCategoryRepository = eventCategoryRepository;
            _orderRepository = orderRepository;
            _notificationSettingRepository = notificationSettingRepository;
            _userRepository = userRepository;
            _dBRepository = dBRepository;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
            _orderOverviewServices = orderOverviewServices;
            _deviationServices = deviationServices;
            _backgroundJobClient = backgroundJobClient;
            _hostingEnvironment = hostingEnvironment;
            _smtpMailboxServices = smtpMailboxServices;
            _connectionStringProvider = connectionStringProvider;
            _authServices = authServices;
            _mailHistoryTrackingServices = mailHistoryTrackingServices;
            _smtpConfig = smtpConfig;
            _deviationBackgroundServices = deviationBackgroundServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Event>> Get()
        {
            var results = await _dBRepository.GetAll();
            return results.ToList();
        }

        [HttpGet]
        [Route("get_next_number/{type}")]
        public async Task<ActionResult<long>> GetNextNumber(int type)
        {
            return await _deviationServices.GetNextEventNumber(type);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<EventViewModel>> Get(
            [FromServices] IDBRepository<Offer> offersRepository,
            [FromServices] IMapper mapper,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var result = mapper.Map<EventViewModel>(obj);

                if (result.OfferId != null && result.OfferId != 0)
                {
                    var offerObj = await offersRepository.GetById((int)result.OfferId);
                    if (offerObj != null)
                    {
                        result.OfferNumber = offerObj.Number;
                        result.OfferName = offerObj.Name;
                    }
                }
                if (result.ProjectId != null && result.ProjectId != 0)
                {
                    var orderObj = await _orderRepository.GetById((int)result.ProjectId);
                    if (orderObj != null)
                    {
                        result.Order_Number = orderObj.Number;
                        result.Order_Name = orderObj.Name;
                    }
                }

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Event> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_chart_data")]
        public async Task<ActionResult<EventChartResult>> GetChartData([FromServices] IEventServices deviationServices, EventChartFilter filter)
        {
            var dataPerCategory = await deviationServices.GetDeviationChartResultPerCategories(filter);
            var dataPerLocation = await deviationServices.GetDeviationChartResultPerLocations(filter);
            EventChartResult deviationChartResult = new EventChartResult();
            deviationChartResult.DeviationChartResultPerCategories = dataPerCategory;
            deviationChartResult.DeviationChartResultPerLocations = dataPerLocation;
            return deviationChartResult;
        }

        [HttpPost]
        [Route("get_chart_data_per_category")]
        public async Task<IEnumerable<EventChartResultPerCategory>> GetChartDataPerCategory([FromServices] IEventServices deviationServices, EventChartFilter filter)
        {
            var dataPerCategory = await deviationServices.GetDeviationChartResultPerCategories(filter);
            return dataPerCategory;
        }

        [HttpPost]
        [Route("get_chart_data_per_location")]
        public async Task<IEnumerable<EventChartResultPerLocation>> GetChartDataPerLocation([FromServices] IEventServices deviationServices, EventChartFilter filter)
        {
            var dataPerLocation = await deviationServices.GetDeviationChartResultPerLocations(filter);
            return dataPerLocation;
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<ActionResult<string>> CreateReport([FromServices] IEventServices deviationServices, EventsExportModel model)
        {
            var events = await filterEvents(model);

            var fileName = "Event_Rapport" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            var fileTitle = $"{_configuration["SystemName"]} Rapport"; 
            if (events != null && events.Count() > 0)
            {
                if (model.FileType == "pdf")
                {
                    string firstFilePath = CommonHelper.GeneratePdf(_configuration, model.PdfContent.Content, _authServices.GetDomain(), false, fileName, fileTitle);
                    return Path.GetFileName(firstFilePath);
                }
                if (model.FileType == "excel")
                {
                    var xlsxPath = await deviationServices.GenerateXlsx(events);
                    return Path.GetFileName(xlsxPath);

                }
                if (model.FileType == "pdf_with_attachment")
                {
                    string firstFilePath = CommonHelper.GeneratePdf(_configuration, model.PdfContent.Content, _authServices.GetDomain(), false, fileName, fileTitle);
                    var outputPath = await deviationServices.CreateReport(events.FirstOrDefault(), firstFilePath);
                    return Path.GetFileName(outputPath);
                }
            }

            return null;
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] IEventServices deviationServices,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailServices mailServices,
            ShareEventReportModel model)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            var events = await filterEvents(model);
            var fileName = "Event_Rapport" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            var fileTitle = $"{_configuration["SystemName"]} Rapport";
            if (events != null && events.Count() > 0)
            {
                if (model.FileSendType == 1)//pdf only
                {
                    string firstFilePath = CommonHelper.GeneratePdf(_configuration, model.PdfContent.Content, _authServices.GetDomain(), false, fileName, fileTitle);
                    var outputPath = await deviationServices.CreateReport(events.FirstOrDefault(), firstFilePath);
                    //
                    AttachmentModel attachment = new AttachmentModel();
                    attachment.OriginalFileName = Path.GetFileName(outputPath);
                    attachment.PhysicalPath = outputPath;
                    attachments.Add(attachment);
                }
                /*else if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)
                {
                    var results = await _orderServices.GetReportResult(shareReportModel);
                    string xlsxFile = _orderServices.GenerateReportExcel("Rapport_Ordreoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results);
                    AttachmentModel attachment = new AttachmentModel();
                    attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                    attachment.PhysicalPath = xlsxFile;
                    attachments.Add(attachment);
                }*/
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                string body = model.Body;
                string subject = $"{_configuration["SystemName"]} Event Rapport";
                await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, model.To, null, null, subject, body, attachments);
            }
            return true;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<EventPaginationModel>>> PaginateAndFilter(
         [FromServices] IDBProcedureRepository dBProcedureRepository,
         EventPaginationRequest paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;

            var parameters = constructPaginationParams(paginationRequest);

            PaginationResponse<EventPaginationModel> paginationResult = new PaginationResponse<EventPaginationModel>();

            paginationResult.items = await dBProcedureRepository.PaginateEvents(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.FirstOrDefault().Total : 0;

            var paginateItemsCount = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                paginationResult.HasNextPage = true;

                // to remove the last item from list
                var list = paginationResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                paginationResult.items = list.AsEnumerable();
            }

            return paginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            EventPaginationRequest paginationRequest)
        {
            var parameters = constructPaginationParams(paginationRequest);

            return await dBProcedureRepository.GetPaginateEventsCount(parameters);
        }

        private DynamicParameters constructPaginationParams(EventPaginationRequest paginationRequest)
        {
            string searchTerm = !string.IsNullOrEmpty(paginationRequest.search) ? paginationRequest.search : string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            parameters.Add("@type", paginationRequest.Type);
            parameters.Add("@projectid", paginationRequest.Projectid);

            var ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Count > 0)
            {
                ids = JsonConvert.SerializeObject(paginationRequest.Ids);
            }
            parameters.Add("@ids", ids);

            var status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Count > 0)
            {
                status = JsonConvert.SerializeObject(paginationRequest.Status);
            }
            parameters.Add("@statusIds", status);

            var locationIds = string.Empty;
            if (paginationRequest.LocationIds != null && paginationRequest.LocationIds.Count > 0)
            {
                locationIds = JsonConvert.SerializeObject(paginationRequest.LocationIds);
            }
            parameters.Add("@locationIds", locationIds);

            var categoryIds = string.Empty;
            if (paginationRequest.CategoryIds != null && paginationRequest.CategoryIds.Count > 0)
            {
                categoryIds = JsonConvert.SerializeObject(paginationRequest.CategoryIds);
            }
            parameters.Add("@categoryIds", categoryIds);

            var severityIds = string.Empty;
            if (paginationRequest.Severity != null && paginationRequest.Severity.Count > 0)
            {
                severityIds = JsonConvert.SerializeObject(paginationRequest.Severity);
            }
            parameters.Add("@severityIds", severityIds);

            var responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Count > 0)
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleIds", responsibleIds);

            parameters.Add("@buildingId", paginationRequest.BuildingId);
            parameters.Add("@customerId", paginationRequest.CustomerId);

            return parameters;
        }

        [HttpPost]
        [Route("filter")]
        public async Task<IEnumerable<EventViewModel>> Filter(EventFilterWrapper filter)
        {
            var result = await filterEvents(filter);
            return result;
        }

        private async Task<IEnumerable<EventViewModel>> filterEvents(EventFilterWrapper filter)
        {
            var result = new List<EventViewModel>();
            IEnumerable<Event> allEvents = null;

            if (filter.Ids != null && filter.Ids.Count > 0)
            {
                allEvents = await _dBRepository.GetMultiple(x => filter.Ids.Contains(x.Id));
            }
            else
            {
                allEvents = await _dBRepository.GetAll();
            }
            if (filter != null)
            {
                if (filter.Status != null && filter.Status.Count > 0)
                {
                    allEvents = allEvents.Where(x => (x.Status != null && filter.Status.Contains((int)x.Status))).ToList();
                }
                if (filter.Type != 0)
                {
                    allEvents = allEvents.Where(x => x.Type != null && x.Type > 0 && x.Type == filter.Type).ToList();
                }
                if (filter.Projectid != 0)
                {
                    allEvents = allEvents.Where(x => x.ProjectId != null && x.ProjectId > 0 && x.ProjectId == filter.Projectid).ToList();
                }
                if (filter.LocationIds != null && filter.LocationIds.Count > 0)
                {
                    allEvents = allEvents.Where(x => x.LocationId != null && x.LocationId > 0 && filter.LocationIds.Contains((int)x.LocationId)).ToList();
                }
                if (filter.CategoryIds != null && filter.CategoryIds.Count > 0)
                {
                    allEvents = allEvents.Where(x => x.CategoryId != null && filter.CategoryIds.Contains((int)x.CategoryId)).ToList();
                }
                if (filter.Severity != null && filter.Severity.Count > 0)
                {
                    allEvents = allEvents.Where(x => x.Severity != null && filter.Severity.Contains((int)x.Severity)).ToList();
                }
                if (filter.ResponsibleIds != null && filter.ResponsibleIds.Count > 0)
                {
                    allEvents = allEvents.Where(x => filter.ResponsibleIds.Contains(x.Responsible ?? 0)).ToList();
                }
                if (filter.BuildingId != 0)
                {
                    allEvents = allEvents.Where(x => x.BuildingId != null && x.BuildingId == filter.BuildingId).ToList();
                }
                if (filter.CustomerId != 0)
                {
                    allEvents = allEvents.Where(x => x.CustomerId != null && x.CustomerId == filter.CustomerId).ToList();
                }
            }
            allEvents = allEvents.OrderBy(x => x.Sort_Order);
            var allEventsList = allEvents.ToList();
            if (allEventsList.Any())
            {
                var orders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
                var eventLocations = await _eventLocationRepository.GetAll();
                var eventCategories = await _eventCategoryRepository.GetAll();
                var eventTypes = await _eventTypeRepository.GetAll();
                var statusList = await _eventStatusListRepository.GetAll();
                var userList = await _userRepository.GetAll();
                allEventsList.ForEach(x =>
                {
                    EventViewModel eventView = JsonConvert.DeserializeObject<EventViewModel>(JsonConvert.SerializeObject(x));
                    eventView.Order_Number = orders.FirstOrDefault(y => y.Id == x.ProjectId)?.Number;
                    eventView.Type_Name = x.Type != null && x.Type > 0 ? eventTypes.FirstOrDefault(y => y.Id == x.Type)?.Name : string.Empty;
                    eventView.Status_Name = x.Status != null && x.Status > 0 ? statusList.FirstOrDefault(y => y.Id == x.Status)?.Name : string.Empty;
                    eventView.Category_Name = x.CategoryId != null && x.CategoryId > 0 ? eventCategories.FirstOrDefault(y => y.Id == x.CategoryId)?.Name : string.Empty;
                    eventView.Location_Name = x.LocationId != null && x.LocationId > 0 ? eventLocations.FirstOrDefault(y => y.Id == x.LocationId)?.Name : string.Empty;
                    eventView.ResponsibleName = x.Responsible != null && x.Responsible > 0 ? userList.FirstOrDefault(y => y.Id == x.Responsible)?.Name : string.Empty;
                    result.Add(eventView);
                });
            }
            return result;
        }



        [HttpPost]
        public async Task<ActionResult<Event>> Post(
                                        [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
                                        [FromServices] IModuleFolderServices sharePointFolderServices,
                                        [FromServices] IMailServices mailServices,
                                        Event obj)
        {
            //set auto-incre number
            obj.AutoNumber = await _deviationServices.GetNextEventNumber((int)obj.Type);

            //relate building/facility address
            if (obj.ProjectId != null && obj.ProjectId != 0)
            {
                var orderBuildingObj = await orderBuildingRepository.GetSingle(x => x.Order_Id == obj.ProjectId);
                if (orderBuildingObj != null)
                {
                    obj.BuildingId = orderBuildingObj.Building_Id;
                }
            }

            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            //sync to sharepoint
            obj = await sharePointFolderServices.SyncEventsFolder(obj);
            obj.ModifiedAt = DateTime.Now;
            var newObj = await _dBRepository.Add(obj);


            //add deviation cost to orderoverview
            await _orderOverviewServices.AddOrUpdateFromDeviation(newObj);

            // Construct mail content
            string typeName = string.Empty;
            EventType eventTypeObj = null;
            if (obj.Type != null)
            {
                eventTypeObj = await _eventTypeRepository.GetSingle(x => x.Id == obj.Type);
            }

            EventLocation eventLocationObj = null;
            if (obj.LocationId != null)
            {
                eventLocationObj = await _eventLocationRepository.GetSingle(x => x.Id == obj.LocationId);
            }

            User reportedUser = null;
            if (obj.ReportedById != null)
            {
                reportedUser = await _userRepository.GetById(obj.ReportedById ?? 0);
            }
            string bodyContent = _deviationBackgroundServices.constructMailContent(newObj, eventTypeObj, eventLocationObj, reportedUser);

            var subject = $"New Event Registered: {newObj.AutoNumber} - {newObj.Title}";
            var notificationObj = await _notificationSettingRepository.GetSingle(x => x.Id != 0);
            if (notificationObj != null)
            {
                var userIds = new List<int>();
                if (notificationObj.SendReminderToResponsible == true && newObj.Responsible != null && newObj.Responsible != 0)
                {
                    userIds.Add(newObj.Responsible ?? 0);
                }

                if (notificationObj.SendReminderToCopyToPersons == true && !string.IsNullOrEmpty(newObj.CopyTo))
                {
                    try
                    {
                        var ccUsers = JsonConvert.DeserializeObject<List<int>>(newObj.CopyTo);
                        if (ccUsers != null && ccUsers.Any())
                        {
                            userIds.AddRange(ccUsers);
                        }
                    } catch { }
                }

                if (notificationObj.SendReminderToAuthor == true && newObj.ReportedById != null && newObj.ReportedById > 0)
                {
                    userIds.Add(newObj.ReportedById ?? 0);
                }

                if (userIds.Any())
                {
                    var users = await _userRepository.GetMultipleWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>(x => userIds.Contains(x.Id));
                    var to = users.Where(x  => !string.IsNullOrEmpty(x.Email)).Select(x => x.Email).ToList();

                    if (to != null && to.Any())
                    {
                        var mailId = await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, to, null, null, subject, bodyContent, null, true);
                        //log the mail sent history
                        await _mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.EVENT, obj.Id, _smtpConfiguration.From, to, null, null, subject, bodyContent, mailId, 0);
                    }
                }
            }

            // make sure we have a reminder setup!
            sendDeviationReminder(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Event>> Put(int id,

            [FromBody] Dictionary<string, object> parameters)
        {

            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var mappedSavedModel = CommonHelper.Clone(obj);
                string oldTitle = obj.Title;
                var newObj = await _dBRepository.Update(obj, parameters);
                if (obj.ReminderDate != newObj.ReminderDate || obj.Date != newObj.Date)
                {
                    newObj.ModifiedAt = DateTime.Now;
                    newObj = await _dBRepository.Update(newObj);
                }

                bool isReminderDateChanged = isReminderDateUpdated(mappedSavedModel, newObj);
                if (isReminderDateChanged)
                {
                    // remove the reminder and add again!
                    if (!string.IsNullOrEmpty(newObj.ReminderHangfireJobId))
                    {
                        _backgroundJobClient.Delete(newObj.ReminderHangfireJobId);
                    }

                    sendDeviationReminder(newObj);
                }

                newObj = await _sharePointFolderServices.SyncEventsFolder(newObj);
                if (oldTitle != newObj.Title)
                {
                    await _documentManagementServices.RenameFolder(newObj.SharePoint_Id, newObj.AzureSharePath, oldTitle, newObj.Title);
                }

                //add deviation cost to orderoverview
                await _orderOverviewServices.AddOrUpdateFromDeviation(newObj);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        private void sendDeviationReminder(Event newObj)
        {
            if (newObj.ReminderOn == true && newObj.ReminderDate != null)
            {
                bool sendNotification = newObj.ReminderDate.Value > newObj.Date.Value.AddDays(1);
                if (sendNotification)
                {
                    // Create a job for Reminder
                    DateTime? reminderDateTime = (DateTime)CommonHelper.ParseStringToDate($"{newObj.ReminderDate.Value.ToString("dd.MM.yyyy")}");
                    TimeSpan timeElapsed = (DateTime)reminderDateTime - DateTime.Now;
                    double totalHoursElapsed = timeElapsed.TotalHours;
                    if (totalHoursElapsed > 0)
                    {
                        IDeviationBackgroundJob _bakgroundDeviationServices = new DeviationBackgroundJob(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfig, _hostingEnvironment);
                        string jobId = _backgroundJobClient.Schedule(() => _bakgroundDeviationServices.SendReminderFromHangFireAsync(_authServices.GetDbName(), newObj.Id), TimeSpan.FromHours(totalHoursElapsed));
                        newObj.ReminderHangfireJobId = jobId;
                        _dBRepository.Update(newObj);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(newObj.ReminderHangfireJobId))
            {
                // remove the reminder and add again!
                _backgroundJobClient.Delete(newObj.ReminderHangfireJobId);
            }
        }

        private static bool isReminderDateUpdated<T>(T model1, T model2)
        {
            if (model1 == null || model2 == null)
            {
                return false;
            }

            Type type = typeof(T);
            PropertyInfo[] properties = Avalia.Urdal.DAL.Infrastructure.TypeMetadataCache.GetProperties(type);

            foreach (PropertyInfo property in properties)
            {
                if (property.Name == "ReminderDate" || property.Name == "Date")
                {
                    Event savedModel = (Event)(object)model1;
                    Event toBeUpdated = (Event)(object)model2;

                    // check if the ReminderDate changed, if yes set IsReminderSent to false!
                    if (savedModel.ReminderDate != null && toBeUpdated.ReminderDate != null)
                    {
                        string savedReminderDate = savedModel.ReminderDate.Value.Date.ToString("dd-MM-yyyy");
                        string toBeSavedReminderDate = toBeUpdated.ReminderDate.Value.Date.ToString("dd-MM-yyyy");

                        string savedDate = savedModel.Date.Value.Date.ToString("dd-MM-yyyy");
                        string toBeSavedDate = toBeUpdated.Date.Value.Date.ToString("dd-MM-yyyy");

                        if ((savedDate != toBeSavedDate) || (savedReminderDate != toBeSavedReminderDate))
                        {
                            return true;
                        }
                    }
                    else if ((savedModel == null || (savedModel != null && savedModel.ReminderDate == null)) && toBeUpdated.ReminderDate != null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);

                //delete orderoverview
                await _orderOverviewServices.AddOrUpdateFromDeviation(obj, isDelete: true);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<Event> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        await _dBRepository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var records = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var record in records)
                {
                    await _dBRepository.Delete(record);

                    //delete orderoverview
                    await _orderOverviewServices.AddOrUpdateFromDeviation(record, isDelete: true);
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}