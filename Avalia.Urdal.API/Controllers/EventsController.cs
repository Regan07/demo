using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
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
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IConfiguration _configuration;
        private readonly IDeviationServices _deviationServices;
        public EventsController(IDBRepository<Event> dBRepository,
            IDBRepository<EventStatusList> eventStatusListRepository,
            IDBRepository<EventType> eventTypeRepository,
            IDBRepository<EventNotificationSetting> notificationSettingRepository,
            IDBRepository<Order> orderRepository,
            IConfiguration configuration,
            IDBRepository<EventLocation> eventLocationRepository,
            IDBRepository<EventCategory> eventCategoryRepository,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices sharePointFolderServices,
            IOrderOverviewServices orderOverviewServices,
            IDeviationServices deviationServices)
        {
            _configuration = configuration;
            _eventStatusListRepository = eventStatusListRepository;
            _eventTypeRepository = eventTypeRepository;
            _eventLocationRepository = eventLocationRepository;
            _eventCategoryRepository = eventCategoryRepository;
            _orderRepository = orderRepository;
            _notificationSettingRepository = notificationSettingRepository;
            _dBRepository = dBRepository;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
            _orderOverviewServices = orderOverviewServices;
            _deviationServices = deviationServices;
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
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
            if (events != null && events.Count() > 0)
            {
                if (model.FileType == "pdf")
                {
                    return Path.GetFileName(GeneratePdfReport(model.PdfContent.Content));
                }
                if (model.FileType == "excel")
                {
                    var xlsxPath = await deviationServices.GenerateXlsx(events);
                    return Path.GetFileName(xlsxPath);

                }
                if (model.FileType == "pdf_with_attachment")
                {
                    string firstFilePath = GeneratePdfReport(model.PdfContent.Content);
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
            ShareEventReportModel model)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            var events = await filterEvents(model);
            if (events != null && events.Count() > 0)
            {
                if (model.FileSendType == 1)//pdf only
                {
                    string firstFilePath = GeneratePdfReport(model.PdfContent.Content);
                    var outputPath = await deviationServices.CreateReport(events.FirstOrDefault(), firstFilePath);
                    //
                    AttachmentModel attachment = new AttachmentModel();
                    attachment.OriginalFileName = Path.GetFileName(outputPath);
                    attachment.PhysicalPath = outputPath;
                    attachments.Add(attachment);
                }
                /*else if (shareReportModel.FileSendType == 2)//only xlsx
                {
                    var results = await _orderServices.GetReportResult(shareReportModel);
                    string xlsxFile = _orderServices.GenerateReportExcel("Rapport_Ordreoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results);
                    AttachmentModel attachment = new AttachmentModel();
                    attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                    attachment.PhysicalPath = xlsxFile;
                    attachments.Add(attachment);
                }
                else if (shareReportModel.FileSendType == 3)//both
                {
                    string pdfFile = GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape);
                    AttachmentModel attachment = new AttachmentModel();
                    attachment.OriginalFileName = Path.GetFileName(pdfFile);
                    attachment.PhysicalPath = pdfFile;
                    attachments.Add(attachment);
                    var results = await _orderServices.GetReportResult(shareReportModel);
                    string xlsxFile = _orderServices.GenerateReportExcel("Rapport_Ordreoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results);
                    AttachmentModel attachment2 = new AttachmentModel();
                    attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                    attachment2.PhysicalPath = xlsxFile;
                    attachments.Add(attachment2);
                }*/
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                string body = model.Body;
                string subject = $"{_configuration["SystemName"]} Event Rapport";
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, model.To, null, null, subject, body, attachments);
            }
            return true;
        }

        private string GeneratePdfReport(string content)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Event_Rapport" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            });

            return filePath;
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
                allEventsList.ForEach(x =>
                {
                    EventViewModel eventView = JsonConvert.DeserializeObject<EventViewModel>(JsonConvert.SerializeObject(x));
                    eventView.Order_Number = orders.FirstOrDefault(y => y.Id == x.ProjectId)?.Number;
                    eventView.Type_Name = x.Type != null && x.Type > 0 ? eventTypes.FirstOrDefault(y => y.Id == x.Type)?.Name : string.Empty;
                    eventView.Status_Name = x.Status != null && x.Status > 0 ? statusList.FirstOrDefault(y => y.Id == x.Status)?.Name : string.Empty;
                    eventView.Category_Name = x.CategoryId != null && x.CategoryId > 0 ? eventCategories.FirstOrDefault(y => y.Id == x.CategoryId)?.Name : string.Empty;
                    eventView.Location_Name = x.LocationId != null && x.LocationId > 0 ? eventLocations.FirstOrDefault(y => y.Id == x.LocationId)?.Name : string.Empty;
                    result.Add(eventView);
                });
            }
            return result;
        }



        [HttpPost]
        public async Task<ActionResult<Event>> Post([FromServices] ISmtpMailboxServices smtpMailboxServices,
                                        [FromServices] IDBRepository<User> userRepository,
                                        [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
                                        [FromServices] IModuleFolderServices sharePointFolderServices,
                                        [FromServices] IWebHostEnvironment hostingEnvironment,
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

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            //sync to sharepoint
            obj = await sharePointFolderServices.SyncEventsFolder(obj);
            obj.ModifiedAt = DateTime.Now;
            var newObj = await _dBRepository.Add(obj);


            //add deviation cost to orderoverview
            await _orderOverviewServices.AddOrUpdateFromDeviation(newObj);
            
            // Construct mail content
            var mailBodyFilePath = Path.Combine(hostingEnvironment.WebRootPath, "MailTemplates", "eventReportingMailTemplate.html");
            var bodyContent = System.IO.File.ReadAllText(mailBodyFilePath);
            bodyContent = bodyContent.Replace("{{Number}}", newObj.AutoNumber != null ? newObj.AutoNumber.ToString() : string.Empty);
            bodyContent = bodyContent.Replace("{{Title}}", newObj.Title);
            bodyContent = bodyContent.Replace("{{Date}}", newObj.Date != null ? newObj.Date.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty);
            bodyContent = bodyContent.Replace("{{Deadline}}", newObj.Deadline != null ? newObj.Deadline.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty);

            // Location
            var locationName = string.Empty;
            if (newObj.LocationId != null)
            {
                var eventLocation = await _eventLocationRepository.GetSingle(x => x.Id == newObj.LocationId);
                if (eventLocation != null) locationName = eventLocation.Name;
            }
            bodyContent = bodyContent.Replace("{{LocationName}}", locationName);

            // Type
            var typeName = string.Empty;
            if (newObj.Type != null)
            {
                var eventType = await _eventTypeRepository.GetSingle(x => x.Id == newObj.Type);
                if (eventType != null) typeName = eventType.Name;
            }
            bodyContent = bodyContent.Replace("{{TypeName}}", typeName);

            // Severity
            var severityName = string.Empty;
            if (newObj.Severity != null)
            {
                switch (newObj.Severity)
                {
                    case 1:
                        severityName = "Low";
                        break;
                    case 2:
                        severityName = "Medium";
                        break;
                    case 3:
                        severityName = "High";
                        break;
                }
            }
            bodyContent = bodyContent.Replace("{{SeverityName}}", severityName);

            // ReportedBy
            var reportedByName = string.Empty;
            if (newObj.ReportedById != null)
            {
                var reportedByObj = await userRepository.GetById(newObj.ReportedById ?? 0);
                if (reportedByObj != null) reportedByName = reportedByObj.Name;
            }
            bodyContent = bodyContent.Replace("{{ReportedByName}}", reportedByName);

            // Replace redirect link
            string webUrl = _configuration["WebUrl"];
            string eventReportEditUrl = $"{webUrl}event_report/actions/{newObj.Id}";
            bodyContent = bodyContent.Replace("{{redirect_link}}", eventReportEditUrl);

            var subject = $"New Event Registered: {newObj.AutoNumber} - {newObj.Title}";
            var notificationObj = await _notificationSettingRepository.GetSingle(x => x.Id != 0);
            if (notificationObj != null)
            {
                if (notificationObj.SendReminderToResponsible != null && (bool)notificationObj.SendReminderToResponsible && (newObj.Responsible != null || newObj.Responsible != 0))
                {
                    var userObj = await userRepository.GetById(newObj.Responsible ?? 0);
                    if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                    {
                        /*var subject = "New Event Registered";
                        var body = $"Hi {userObj.Name}, you have been assigned for event";*/

                        MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, bodyContent, null);
                    }
                }

                if (notificationObj.SendReminderToCopyToPersons != null && (bool)notificationObj.SendReminderToCopyToPersons && !string.IsNullOrEmpty(newObj.CopyTo))
                {
                    var to = JsonConvert.DeserializeObject<List<string>>(newObj.CopyTo);
                    if (to != null && to.Count > 0)
                    {
                        var users = await userRepository.GetMultipleWithProjection<DTO_UserSimplifiedModel>(x => to.Contains(x.Email));
                        if (users != null && users.Count() > 0)
                        {
                            /*var subject = "New Event Registered";
                            var body = $"New Event is created";*/

                            MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, null, null, subject, bodyContent, null);
                        }
                    }
                }
            }
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Event>> Put(int id,

            [FromBody] Dictionary<string, object> parameters)
        {

            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {

                string oldTitle = obj.Title;
                var newObj = await _dBRepository.Update(obj, parameters);
                if (obj.ReminderDate != newObj.ReminderDate || obj.Date != newObj.Date)
                {
                    newObj.ModifiedAt = DateTime.Now;
                    newObj = await _dBRepository.Update(newObj);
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