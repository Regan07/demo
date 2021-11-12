using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services.Interface;
using AutoMapper;
using Shark.PdfConvert;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IDBRepository<Event> _dBRepository;
        private readonly IDBRepository<EventLocation> _eventLocationRepository;
        private readonly IDBRepository<EventCategory> _eventCategoryRepository;
        private readonly IDBRepository<EventNotificationSetting> _notificationSettingRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly IConfiguration _configuration;
        public EventsController(IDBRepository<Event> dBRepository,
            IDBRepository<EventNotificationSetting> notificationSettingRepository,
            IDBRepository<Order> orderRepository,
            IConfiguration configuration,
            IDBRepository<EventLocation> eventLocationRepository,
            IDBRepository<EventCategory> eventCategoryRepository,
            ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices)
        {
            _configuration = configuration;
            _eventLocationRepository = eventLocationRepository;
            _eventCategoryRepository = eventCategoryRepository;
            _orderRepository = orderRepository;
            _notificationSettingRepository = notificationSettingRepository;
            _dBRepository = dBRepository;
            _sharePointGraphServices = sharePointGraphServices;
            _sharePointFolderServices = sharePointFolderServices;
        }

        [HttpGet]
        public ActionResult<List<Event>> Get()
        {
            return _dBRepository.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Event> Get(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<Event> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost]
        [Route("get_chart_data")]
        public ActionResult<EventChartResult> GetChartData([FromServices] IEventServices deviationServices, EventChartFilter filter)
        {
            var dataPerCategory = deviationServices.GetDeviationChartResultPerCategories(filter);
            var dataPerLocation = deviationServices.GetDeviationChartResultPerLocations(filter);
            EventChartResult deviationChartResult = new EventChartResult();
            deviationChartResult.DeviationChartResultPerCategories = dataPerCategory;
            deviationChartResult.DeviationChartResultPerLocations = dataPerLocation;
            return deviationChartResult;
        }

        [HttpPost]
        [Route("get_chart_data_per_category")]
        public ActionResult<List<EventChartResultPerCategory>> GetChartDataPerCategory([FromServices] IEventServices deviationServices, EventChartFilter filter)
        {
            var dataPerCategory = deviationServices.GetDeviationChartResultPerCategories(filter);
            return dataPerCategory;
        }

        [HttpPost]
        [Route("get_chart_data_per_location")]
        public ActionResult<List<EventChartResultPerLocation>> GetChartDataPerLocation([FromServices] IEventServices deviationServices, EventChartFilter filter)
        {
            var dataPerLocation = deviationServices.GetDeviationChartResultPerLocations(filter);
            return dataPerLocation;
        }

        [HttpPost]
        [Route("generate_report")]
        public ActionResult<string> CreateReport([FromServices] IEventServices deviationServices, EventReportRequestModel requestModel)
        {
            if (requestModel.FileType == "pdf")
            {
               return Path.GetFileName(GeneratePdfReport(requestModel.PdfContent.Content));
            }
            if (requestModel.FileType == "excel")
            {
                var events = new List<Event>();
                if (requestModel.Ids.Count == 0) events = _dBRepository.GetAll();
                else events = _dBRepository.GetMultiple(x => requestModel.Ids.Contains(x.Id));
                var locations = _eventLocationRepository.GetAll();
                var categories = _eventCategoryRepository.GetAll();
                var tempPath = deviationServices.GenerateXlsx(events, categories, locations);
                return Path.GetFileName(tempPath);

            }
            if (requestModel.FileType == "pdf_with_attachment")
            {
                string firstFilePath = GeneratePdfReport(requestModel.PdfContent.Content);
                var eventObj = _dBRepository.GetSingle(x => x.Id == requestModel.Ids[0]);
                var outputPath = deviationServices.CreateReport(eventObj, firstFilePath);
                return Path.GetFileName(outputPath);
            }
            return null;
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
        [Route("filter")]
        public ActionResult<List<EventViewModel>> Filter([FromServices] IMapper mapper, 
                                        EventFilterWrapper filter)
        {
            var result = new List<EventViewModel>();
            var allEvents = _dBRepository.GetAll();
            if (filter != null)
            {
                if (filter.Status != null && filter.Status.Count > 0)
                {
                    allEvents = allEvents.Where(x => (x.Status != null && filter.Status.Contains((int)x.Status))).ToList();
                }
                if (filter.LocationIds != null && filter.LocationIds.Count > 0)
                {
                    allEvents = allEvents.Where(x => (x.LocationId != null && filter.LocationIds.Contains((int)x.LocationId))).ToList();
                }
                if (filter.CategoryIds != null && filter.CategoryIds.Count > 0)
                {
                    allEvents = allEvents.Where(x => (x.CategoryId != null && filter.CategoryIds.Contains((int)x.CategoryId))).ToList();
                }
                if (filter.Severity != null && filter.Severity.Count > 0)
                {
                    allEvents = allEvents.Where(x => (x.Severity != null && filter.Severity.Contains((int)x.Severity))).ToList();
                }
                if (filter.ResponsibleIds != null && filter.ResponsibleIds.Count > 0)
                {
                    allEvents = allEvents.Where(x => (filter.ResponsibleIds.Contains(x.Responsible))).ToList();
                }
                if (filter.Deadline != null && filter.Deadline.ToString() != "01-01-0001 00:00:00")
                {
                    allEvents = allEvents.Where(x => (x.Deadline == null && x.Deadline == filter.Deadline)).ToList();
                }

            }
            allEvents = allEvents.OrderBy(x => x.Sort_Order).ToList();
            if (allEvents.Count > 0)
            {
                var orders = _orderRepository.GetAll();
                var eventLocations = _eventLocationRepository.GetAll();
                var eventCategories = _eventCategoryRepository.GetAll();
                allEvents.ForEach(x =>
                {
                    EventViewModel eventView = mapper.Map<EventViewModel>(x);
                    eventView.Order_Number = orders.Find(y => y.Id == x.ProjectId)?.Number.ToString();
                    eventView.EventCategory_Name = eventCategories.Find(y => y.Id == x.CategoryId)?.Name;
                    eventView.Eventlocation_Name = eventLocations.Find(y => y.Id == x.LocationId)?.Name;
                    result.Add(eventView);
                });
            }
            return result;
        }

        /*[HttpPost]
        [Route("get_chart_data")]
        public ActionResult<EventChartResponse> GetChartResult(EventChartRequest obj)
        {
            var result = new EventChartResponse();
            result.Names = new List<string>();
            result.Result = new List<EventChartReportValue>();
            if (obj.From != null && obj.To != null)
            {
                var events = _dBRepository.GetMultiple(x => (x.Date != null && x.CategoryId != null && ((x.Date > obj.From && x.Date < obj.To) || (x.Date == obj.From && x.Date == obj.To))));
                if (obj.ChartType == 1)
                {
                    var categories = _orderCategoryRepository.GetAll();
                    var grouped_by_status = events.GroupBy(x => x.Status);
                    foreach (var group in grouped_by_status)
                    {
                        if (group.Key != 0 && group.Key != null)
                        {
                            var sameStatusEvents = group.ToList();
                            var reportValue = new EventChartReportValue();
                            reportValue.Label = categories.Find(x => x.Id == group.Key).Name;
                            reportValue.Data = new List<int>();
                            var groupeded_by_category = sameStatusEvents.GroupBy(x => x.CategoryId);
                            *//*foreach (var group in grouped_by_status)
                            { 

                            }*/
        /*grouppedActivityHourDetailModel.Date = sameActivityHours.Max(x => x.Date);
        grouppedActivityHourDetailModel.Hours = sameActivityHours.Sum(x => x.Hours ?? 0);
        grouppedActivityHourDetailModel.ToInvoice = sameActivityHours.Sum(x => x.ToInvoice ?? 0);
        grouppedActivityHourDetailModel.Task_Name = hourObj.Task_Name;
        grouppedActivityHourDetailModel.TaskId = hourObj.TaskId;*//*
        // hourRecord.Hours.Add(grouppedActivityHourDetailModel);

    }
*//*else
{
    hourRecord.Hours.AddRange(hour.ToList());
}*//*
}
}
if (obj.ChartType == 2)
{

}
}
return result;
}
*/
        [HttpPost]
        public ActionResult<Event> Post([FromServices] ISmtpConfiguration _smtpConfiguration,
                                        [FromServices] IDBRepository<User> userRepository,
                                        [FromServices] ISharePointFolderServices sharePointFolderServices, Event obj)
        {
            //sync to sharepoint
            obj = sharePointFolderServices.SyncEventsFolder(obj);
            obj.ModifiedAt = DateTime.Now;
            var newObj = _dBRepository.Add(obj);
            var notificationObj = _notificationSettingRepository.GetSingle(x => x.Id != 0);
            var noti = _notificationSettingRepository.GetAll();
            if (notificationObj != null)
            {
                if (notificationObj.SendReminderToResponsible && (newObj.Responsible != null || newObj.Responsible != 0))
                {
                    var userObj = userRepository.GetSingle(x => x.Id == newObj.Responsible);
                    if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                    {
                        var subject = "New Event Registered";
                        var body = $"Hi {userObj.Name}, you have been assigned for event";
                        
                        MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, body, null);
                    }
                }

                if (notificationObj.SendReminderToCopyToPersons && !string.IsNullOrEmpty(newObj.CopyTo))
                {
                    var to = JsonConvert.DeserializeObject<List<string>>(newObj.CopyTo);
                    if (to != null && to.Count > 0)
                    {
                        var users = userRepository.GetMultiple(x => to.Contains(x.Email));
                        if (users != null && users.Count > 0)
                        {
                            var subject = "New Event Registered";
                            var body = $"New Event is created";

                            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, to, null, null, subject, body, null);
                        }
                    }
                }
            }
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Event> Put(int id, [FromServices] IAuthServices authServices, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                
                string oldTitle = obj.Title;
                var newObj = _dBRepository.Update(obj, parameters);
                if (obj.ReminderDate != newObj.ReminderDate || obj.Date != newObj.Date)
                {
                    newObj.ModifiedAt = DateTime.Now;
                    newObj = _dBRepository.Update(newObj);
                }
                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = _sharePointFolderServices.SyncEventsFolder(newObj);
                    newObj = _dBRepository.Update(newObj);
                }
                else if (oldTitle != newObj.Title && !string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    var userId = authServices.GetUserId();
                    _sharePointGraphServices.RenameFolder(newObj.SharePoint_Id, newObj.Title);
                }


                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public ActionResult<bool> BulkUpdate([FromBody]List<Event> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        _dBRepository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
