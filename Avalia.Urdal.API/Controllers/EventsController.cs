using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
using System.Reflection;
using System.Drawing;
using Microsoft.AspNetCore.Hosting;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IConfiguration _configuration;
        private readonly IErrorTrackerService _errorTrackerService;
        private readonly IWebHostEnvironment _env;
        public EventsController(IDBRepository<Event> dBRepository,
            IDBRepository<EventNotificationSetting> notificationSettingRepository,
            IDBRepository<Order> orderRepository,
            IConfiguration configuration,
            IDBRepository<EventLocation> eventLocationRepository,
            IDBRepository<EventCategory> eventCategoryRepository,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices sharePointFolderServices,
            IOrderOverviewServices orderOverviewServices,
            IErrorTrackerService errorTrackerService,
            IWebHostEnvironment env)
        {
            _configuration = configuration;
            _eventLocationRepository = eventLocationRepository;
            _eventCategoryRepository = eventCategoryRepository;
            _orderRepository = orderRepository;
            _notificationSettingRepository = notificationSettingRepository;
            _dBRepository = dBRepository;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
            _orderOverviewServices = orderOverviewServices;
            _errorTrackerService = errorTrackerService;
            _env = env;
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
            return await getNextEventNumber(type);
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

                if(result.OfferId != null && result.OfferId != 0)
                {
                    var offerObj = await offersRepository.GetById((int)result.OfferId);
                    if(offerObj != null)
                    {
                        result.OfferNumber = offerObj.Number;
                        result.OfferName = offerObj.Name;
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
        public async Task<ActionResult<string>> CreateReport([FromServices] IEventServices deviationServices, EventReportRequestModel requestModel)
        {
            try
            {
                if (requestModel.FileType == "pdf")
                {
                    return Path.GetFileName(GeneratePdfReport(requestModel.PdfContent.Content));
                }
                if (requestModel.FileType == "excel")
                {
                    IEnumerable<Event> events = new List<Event>();
                    if (requestModel.Ids.Count == 0) events = await _dBRepository.GetAll();
                    else events = await _dBRepository.GetMultiple(x => requestModel.Ids.Contains(x.Id));
                    var locations = await _eventLocationRepository.GetAll();
                    var categories = await _eventCategoryRepository.GetAll();
                    var tempPath = deviationServices.GenerateXlsx(events, categories, locations);
                    return Path.GetFileName(tempPath);

                }
                if (requestModel.FileType == "pdf_with_attachment")
                {
                    string firstFilePath = GeneratePdfReport(requestModel.PdfContent.Content);
                    var eventObj = await _dBRepository.GetById(requestModel.Ids[0]);
                    var outputPath = await deviationServices.CreateReport(eventObj, firstFilePath);
                    return Path.GetFileName(outputPath);
                }
                return null;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " " + MethodBase.GetCurrentMethod().DeclaringType.Name +"|" + requestModel.FileType, ErrorPriority.Severe);
                throw;
            }
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] IEventServices deviationServices,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareEventReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string firstFilePath = GeneratePdfReport(shareReportModel.PdfContent.Content);
                var eventObj = await _dBRepository.GetById(shareReportModel.Ids[0]);
                var outputPath = await deviationServices.CreateReport(eventObj, firstFilePath);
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

            string body = shareReportModel.Body;
            string subject = $"{_configuration["SystemName"]} Event Rapport";
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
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
        [Route("filter")]
        public async Task<IEnumerable<EventViewModel>> Filter([FromServices] IMapper mapper, 
                                        EventFilterWrapper filter)
        {
            var result = new List<EventViewModel>();
            var allEvents = await _dBRepository.GetAll();
            if (filter != null)
            {
                if (filter.Status != null && filter.Status.Count > 0)
                {
                    allEvents = allEvents.Where(x => (x.Status != null && filter.Status.Contains((int)x.Status))).ToList();
                }
                if (filter.Type != 0)
                {
                    allEvents = allEvents.Where(x => x.Type==filter.Type).ToList();
                }
                if (filter.Projectid != 0)
                {
                    allEvents = allEvents.Where(x => x.ProjectId == filter.Projectid).ToList();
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
                    allEvents = allEvents.Where(x => (filter.ResponsibleIds.Contains(x.Responsible ?? 0))).ToList();
                }
                if(filter.BuildingId != 0)
                {
                    allEvents = allEvents.Where(x => x.BuildingId != null && x.BuildingId == filter.BuildingId).ToList();
                }
                /*if (filter.Deadline != null)
                {
                    allEvents = allEvents.Where(x => (x.Deadline != null && x.Deadline.Value.Date >= filter.Deadline.Value.Date  && x.Deadline.Value.Date <= filter.DeadlineTo.Value.Date  )).ToList();
                }
                if (filter.Deadline != null && filter.Deadline.ToString() != "01-01-0001 00:00:00" && filter.DeadlineTo == null )
                {
                    allEvents = allEvents.Where(x => (x.Date != null && x.Deadline.Value.Date == filter.Deadline.Value.Date)).ToList();
                }*/

            }
            allEvents = allEvents.OrderBy(x => x.Sort_Order);
            var allEventsList = allEvents.ToList();
            if (allEventsList.Count() > 0)
            {
                var orders = await _orderRepository.GetAll();
                var eventLocations = await _eventLocationRepository.GetAll();
                var eventCategories = await _eventCategoryRepository.GetAll();
                allEventsList.ForEach(x =>
                {
                    EventViewModel eventView = mapper.Map<EventViewModel>(x);
                    eventView.Order_Number = orders.FirstOrDefault(y => y.Id == x.ProjectId)?.Number.ToString();
                    eventView.EventCategory_Name = eventCategories.FirstOrDefault(y => y.Id == x.CategoryId)?.Name;
                    eventView.Eventlocation_Name = eventLocations.FirstOrDefault(y => y.Id == x.LocationId)?.Name;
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
                                        Event obj)
        {
            try
            {
                //set auto-incre number
                obj.AutoNumber = await getNextEventNumber((int)obj.Type);


                //relate building/facility address
                if (obj.ProjectId != null && obj.ProjectId != 0)
                {
                    var orderBuildingObj = await orderBuildingRepository.GetSingle(x => x.Order_Id == obj.ProjectId);
                    if(orderBuildingObj != null)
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

                var notificationObj = await _notificationSettingRepository.GetSingle(x => x.Id != 0);
                var noti = await _notificationSettingRepository.GetAll();
                if (notificationObj != null)
                {
                    if (notificationObj.SendReminderToResponsible != null && (bool)notificationObj.SendReminderToResponsible && (newObj.Responsible != null || newObj.Responsible != 0))
                    {
                        var userObj = await userRepository.GetById(newObj.Responsible ?? 0);
                        if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                        {
                            var subject = "New Event Registered";
                            var body = $"Hi {userObj.Name}, you have been assigned for event";

                            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, body, null);
                        }
                    }

                    if (notificationObj.SendReminderToCopyToPersons != null && (bool)notificationObj.SendReminderToCopyToPersons && !string.IsNullOrEmpty(newObj.CopyTo))
                    {
                        var to = JsonConvert.DeserializeObject<List<string>>(newObj.CopyTo);
                        if (to != null && to.Count > 0)
                        {
                            var users = await userRepository.GetMultiple(x => to.Contains(x.Email));
                            if (users != null && users.Count() > 0)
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
            catch (Exception ex)
            {
                _errorTrackerService.LogError("Request Body "+ Newtonsoft.Json.JsonConvert.SerializeObject(obj), this.GetType().Name + " at POST ", ErrorPriority.Severe);
                _errorTrackerService.LogError(ex, this.GetType().Name + " at POST ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Event>> Put(int id,
            
            [FromBody] Dictionary<string, object> parameters)
        {
            try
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
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at PUT ", ErrorPriority.Severe);
                throw;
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
     [HttpPost, DisableRequestSizeLimit]
    [Route("signature_base64")]
    //this function is not more in the use
    public async Task<ActionResult<string>> Signature(Base64Image request)
    {
        try
        {
            //bool _result = false;
                string filePath = string.Empty;
            var _event = await _dBRepository.GetById(request.id);
            if (_event != null)
            {
                    
                    Regex regex = new Regex(@"^[\w/\:.-]+;base64,");
                    request.stringBase64 = regex.Replace(request.stringBase64, string.Empty);
                    byte[] bytes = Convert.FromBase64String(request.stringBase64);
                    Image img;
                    using (MemoryStream ms = new MemoryStream(bytes))
                {

                        img = Image.FromStream(ms);
                        //scaleImage.RotateFlip(RotateFlipType.Rotate90FlipXY);
                        //var img = scaleImage.ScaleByHeight(scaleImage.Height);
                        //img.SaveAs(this._env.WebRootPath + ordImage.File_Path);
                        string fileNewName = _event.Id.ToString() + ".png";
                          filePath = this.GetPathAndFilename(_event.Id.ToString(), fileNewName);
                         img.Save(this._env.WebRootPath + filePath);
                        _event.customer_signature = _configuration["WebAPIUrl"] + filePath;
                        await _dBRepository.Update(_event);
                       // _result = true;
                }

            }

            return _configuration["WebAPIUrl"]+filePath;

        }
        catch (Exception)
        {
            //       return false;
            throw;
        }
    }
        private string GetPathAndFilename(string projectCode, string filename)
        {

            string _mainPath = this._env.WebRootPath + "/events/signature/" + projectCode;
            if (!Directory.Exists(_mainPath))
            {
                Directory.CreateDirectory(_mainPath);
            }
            return "/events/signature/" + projectCode + "/" + filename;
        }
        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody]List<Event> list)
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

        private async Task<long> getNextEventNumber(int type)
        {
            var allRecordsWithType = await _dBRepository.GetMultiple(x => x.Type != null && x.Type == type && x.AutoNumber != null);
            long nextNumber = 1;

            if (allRecordsWithType != null && allRecordsWithType.Count() > 0)
            {
                var lastNumber = allRecordsWithType.Max(x => x.AutoNumber ?? 0);
                nextNumber = lastNumber + 1;
            }

            return nextNumber;
        }
    }
}
