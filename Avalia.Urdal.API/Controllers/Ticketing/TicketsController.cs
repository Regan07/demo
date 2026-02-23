using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Filters;
using System.Linq;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.AdminModels;
using Newtonsoft.Json;
using Avalia.Urdal.API.Helpers;
using System.Net.Http.Headers;
using System.IO;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using Avalia.Urdal.API.Services.Ticketing;
using Avalia.Urdal.BLL.Models;
using Dapper;
using static MailKit.Net.Imap.ImapMailboxFilter;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        public readonly IDBRepository<Ticket> _ticketsManipulations;
        // public readonly IDBRepository<UserActivity> _activitiesManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Mail> _mailsManipulations;
        private readonly IDBRepository<MailConfiguration> _mailConfigurationManipulations;
        private readonly IDBRepository<TicketStatus> _ticketStatusListManipulations;
        private readonly IDBRepository<TicketPriority> _ticketPriorityListManipulations;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationManipulations;
        private readonly IDBRepository<User> _userRepository;
        // public readonly IDBRepository<UserGroup> _groupsRepository;
        private readonly IDBRepository<TicketCategory> _categoriesRepository;
        private readonly IDBRepository<TicketHistory> _ticketHistoryRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;
        private readonly ITicketMailServices _mailServices;
        // private readonly IMicrosoftSMTPConfig _microsoftSMTPConfig;
        // private readonly IDBRepository<AppNotification> _notificationRepository;
        // private readonly IHubContext<CrmHub, ICrmHub> _crmHub;
        private readonly ITicketMailGraphServices _mailGraphServices;
        //For track the history for the tickets
        private readonly ITicketHistoryService _ticketHistoryService;
        private readonly ITicketService _ticketService;
        private readonly ICacheServices<IsNewTicket> _cacheServices;
        // private readonly IDynamicAdminRepository<SignalRModel> _signalrRepository;




        public TicketsController(IDBRepository<Ticket> ticketsManipulations,
            // IDBRepository<UserActivity> activitiesManipulations,
            IAuthServices authServices,
            IDBRepository<Mail> mailsManipulations,
            IDBRepository<MailConfiguration> mailConfigurationManipulations,
            IDBRepository<TicketStatus> ticketStatusListManipulations,
            IDBRepository<SystemConfiguration> systemConfigurationManipulations,
            IDBRepository<User> userRepository,
            // IDBRepository<UserGroup> groupsRepository,
            IDBRepository<TicketCategory> categoriesRepository,
            IDBRepository<Customer> customerRepository,
            ISmtpMailboxServices smtpMailboxServices,
            IWebHostEnvironment hostingEnvironment,
            IConfiguration configuration,
            // IMicrosoftSMTPConfig microsoftSMTPConfig,
            // IDBRepository<AppNotification> notificationRepository,
            // IHubContext<CrmHub, ICrmHub> crmHub,
            ITicketMailGraphServices mailGraphServices,
            ITicketHistoryService ticketHistoryService,
            IDBRepository<TicketHistory> ticketHistoryRepository,
            ICacheServices<IsNewTicket> cacheServices,
            // IDynamicAdminRepository<SignalRModel> signalrRepository,
            IDBRepository<TicketPriority> ticketPriorityListManipulations,
            ITicketService ticketService,
            ITicketMailServices mailServices)
        {
            _ticketsManipulations = ticketsManipulations;
            // _activitiesManipulations = activitiesManipulations;
            _authServices = authServices;
            _mailsManipulations = mailsManipulations;
            _mailConfigurationManipulations = mailConfigurationManipulations;
            _ticketStatusListManipulations = ticketStatusListManipulations;
            _systemConfigurationManipulations = systemConfigurationManipulations;
            _userRepository = userRepository;
            _customerRepository = customerRepository;
            // _groupsRepository = groupsRepository;
            _categoriesRepository = categoriesRepository;
            _smtpMailboxServices = smtpMailboxServices;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            // _microsoftSMTPConfig = microsoftSMTPConfig;
            // _notificationRepository = notificationRepository;
            // _crmHub = crmHub;
            _mailGraphServices = mailGraphServices;
            _ticketHistoryService = ticketHistoryService;
            _ticketHistoryRepository = ticketHistoryRepository;
            _cacheServices = cacheServices;
            // _signalrRepository = signalrRepository;
            _ticketPriorityListManipulations = ticketPriorityListManipulations;
            _ticketService = ticketService;
            _mailServices = mailServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<Ticket>>> Get()
        {
            var result = await _ticketsManipulations.GetAll();
            return result.ToList();
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Ticket> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpPost]
        [Route("update_task/{ticket_id}")]
        public async Task<ActionResult<Ticket>> UpdateTicketTask(int ticket_id, ComposeMail mail)
        {
            var ticketObject = await _ticketsManipulations.GetSingle(x => x.Id == ticket_id);
            if (ticketObject == null)
            {
                return NotFound();
            }

            ticketObject.Subject = mail.Subject;
            ticketObject.MailBody = mail.Body;
            return await _ticketsManipulations.Update(ticketObject);
        }


        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<TicketModelForPagination>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IConfiguration configuration,
            TicketPaginationRequest paginationRequest)
        {

            PaginationResponse<TicketModelForPagination> paginationResult = new PaginationResponse<TicketModelForPagination>();
            var parameters = constructPaginationParams(paginationRequest);
            paginationResult.items = await dBProcedureRepository.PaginateTickets(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? (int)paginationResult.items.FirstOrDefault().TotalTicketsCount : 0;

            await _cacheServices.DeleteKey();

            return paginationResult;
        }

        private DynamicParameters constructPaginationParams(TicketPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            var statusIds = string.Empty;
            if (paginationRequest.status != null && paginationRequest.status.Any())
            {
                statusIds = JsonConvert.SerializeObject(paginationRequest.status);
            }
            parameters.Add("@status", statusIds);

            parameters.Add("@sortBy", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);
            parameters.Add("@mailboxId", paginationRequest.mailbox ?? 0);
            parameters.Add("@assignedTo", paginationRequest.assignedto ?? 0);
            parameters.Add("@priority", paginationRequest.priority ?? 0);
            parameters.Add("@categoryId", paginationRequest.category ?? 0);
            parameters.Add("@unread", paginationRequest.unread == true ? 1 : 0);
            parameters.Add("@type", paginationRequest.type);
            var customerIds = string.Empty;
            if (paginationRequest.customerids != null && paginationRequest.customerids.Count > 0)
            {
                customerIds = JsonConvert.SerializeObject(paginationRequest.customerids);
            }
            parameters.Add("@customerIds", customerIds);

            return parameters;
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ticket>> Get(int id)
        {
            var ticket = await _ticketsManipulations.GetSingle(x => x.Id == id);
            if (ticket != null)
            {
                return ticket;
            }
            else
            {
                return NotFound();
            }
        }

        // POST api/values
        [HttpPost]
        public async Task<ActionResult<Ticket>> Post(Ticket ticket)
        {
            ticket.ModifiedBy = _authServices.GetUserId();
            return await _ticketsManipulations.Add(ticket);
        }


        // Service for save graph mail images in the web root

        [HttpPost]
        [Route("get_modified_mail_body")]
        public async Task<string> ReplaceCidValues(ReplaceBodyContent model)
        {
            // Download the inline images and logos from the email and store them in the webroot.
            AttachmentInformations attachmentInfo = await _mailGraphServices.SaveGraphImagesInWebRoot(model);
            return attachmentInfo.Body;
        }

        // Create the ticket and send mail using graphapi 

        [HttpPost, DisableRequestSizeLimit]
        [Route("create_ticket_through_graphApi")]
        public async Task<ActionResult<Ticket>> CreateTicketThroughGraphApi([FromServices] IDBRepository<MailAttachment> mailAttachmentsRepository,
            [FromServices] IAdminDBRepository<Tenant> _adminRepository,
            [FromServices] ISharePointGraphServices _sharePointServices,
            [FromServices] ITicketMailServices mailServices)
        {
            CreateTicket createTicket = new CreateTicket();
            var ticketInstance = new Ticket();
            var context = _authServices.GetContext();
            if (Request.Form.ContainsKey("model"))
            {
                createTicket = JsonConvert.DeserializeObject<CreateTicket>(Request.Form["model"]);
            }
            List<string> uploadedFiles = new List<string>();
            var files = Request.Form.Files;

            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    if (!System.IO.Directory.Exists(storagePath))
                    {
                        System.IO.Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        uploadedFiles.Add(fullPath);
                    }
                }
            }

            if (createTicket.Is_Task != null && (bool)createTicket.Is_Task)
            {
                var payloadForReplace = new ReplaceBodyContent();
                Ticket ticketNew = new Ticket();
                ticketNew.Number = await GetTicketNumber();
                ticketNew.MailBoxEmail = createTicket.MailBoxEmail;
                ticketNew.OutlookConversationId = createTicket.OutlookConversationId;
                ticketNew.UniqueOutlookConversationId = Guid.NewGuid().ToString();
                ticketNew.Status = createTicket.Status;
                ticketNew.AssignedTo = createTicket.AssignedTo;
                ticketNew.AssignedTo_Group = createTicket.AssignedTo_Group;
                ticketNew.Priority = createTicket.Priority ?? 0;
                ticketNew.Category_Id = createTicket.Category_Id;
                ticketNew.Tags = createTicket.Tags;
                ticketNew.Customer_Id = createTicket.Customer_Id;
                ticketNew.HasUnread = false;
                ticketNew.MailboxId = createTicket.MailboxId;
                ticketNew.Is_Task = createTicket.Is_Task;
                // ticketNew.ModuleRelations = createTicket.ModuleRelations;
                ticketNew.ModifiedBy = context.Id;
                ticketNew.LastMailFromCustomer = true;
                ticketNew.CreatedBy = context.Id;
                ticketNew.Created_At = DateTime.Now;
                ticketNew.Modified_At = DateTime.Now;
                ticketNew.StatusLastChangedAt = DateTime.Now;
                ticketNew.StatusLastChangedNotifiedAt = null;
                ticketNew.Subject = createTicket.Subject;
                ticketNew.FromEmail = createTicket.From;
                ticketNew.MailBody = createTicket.Body;
                ticketNew.HasAttachments = createTicket.Attachments?.Count > 0 ? true : false;
                // ticketNew.CustomFieldsData = createTicket.CustomFields;

                // handling for the graph api images 

                var ticketValue = await _ticketsManipulations.Add(ticketNew);
                if (ticketValue != null)
                {
                    await _ticketHistoryService.SaveTimelinesForTickets(null, ticketValue);
                }

                // Delete the parent ticketrecord

                if (createTicket.ParentTicketId != 0)
                {
                    if (createTicket.DeleteParentTicket)
                    {
                        var ticketObj = await _ticketsManipulations.GetSingle(x => x.Id == createTicket.ParentTicketId);
                        //can delete the parent task if the ticket is created from the task
                        if (ticketObj != null)
                        {
                            await _ticketsManipulations.Delete(ticketObj);
                        }
                    }
                }

                if (createTicket.Attachments != null && createTicket.Attachments.Count > 0)
                {
                    var ticketAttachments = await mailServices.GetMailAttachmentsWithPhysicalPath(createTicket.Attachments);

                    var attachmentRecords = await mailAttachmentsRepository.GetMultiple(x => createTicket.Attachments.Contains(x.Id));
                    Dictionary<string, object> valueToUpdate = new Dictionary<string, object>();
                    valueToUpdate.Add(nameof(MailAttachment.MailId).ToLower(), ticketValue.Id);
                    foreach (var item in ticketAttachments)
                    {
                        var obj = attachmentRecords.FirstOrDefault(x => x.Id == item.Id);
                        if (obj != null)
                        {
                            await mailAttachmentsRepository.Update(obj, valueToUpdate);
                        }
                    }
                }
                return ticketValue;
            }

            else
            {
                // Check for sharepoint files selected, if yes then download and include them in attachments
                var sharepointFiles = Request.Form.Keys != null && Request.Form.Keys.Count > 0 ? Request.Form.Keys.ToList() : new List<string>();
                // Download files from sharepoint and save it on local to be added on attachment
                string storagePathSP = _sharePointServices.GetAttachmentsTempLocation();
                if (sharepointFiles != null && sharepointFiles.Count > 0)
                {
                    Tenant tenantObj = await _adminRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
                    if (tenantObj != null && tenantObj.NotUsingSharePoint != true)
                    {
                        foreach (var sharepointFile in sharepointFiles)
                        {
                            try
                            {

                                var sharepointFileLocalPath = await _sharePointServices.DownloadFile(sharepointFile, storagePathSP);
                                uploadedFiles.Add(sharepointFileLocalPath);
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                }

                var mailboxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == createTicket.MailboxId);
                if (mailboxObj == null)
                {
                    throw new Exception("No mailbox found!");
                }
                createTicket.From = mailboxObj.UserName;
                createTicket.Body = await SaveImagesToWebRoot(createTicket.Body);
                //string signature = string.Empty;
                //{
                //    var userObj = await _userRepository.GetSingle(x => x.Id == context.Id);
                //    if (userObj != null)
                //    {
                //        signature = userObj.Signature;
                //    }
                //}

                var mailRequestModel = new MailRequestModel();
                mailRequestModel.subject = createTicket.Subject;
                mailRequestModel.content = $"{createTicket.Body}";
                mailRequestModel.ToRecipients = createTicket.ToRecipients;
                mailRequestModel.ccRecipients = createTicket.ccRecipients;
                mailRequestModel.bccRecipients = createTicket.BccRecipients;

                Microsoft.Graph.Message sentMail = await _mailGraphServices.SendOutlookMail(mailboxObj.Id, mailRequestModel, uploadedFiles);

                Ticket ticket = new Ticket();
                ticket.Number = await GetTicketNumber();
                ticket.MailId = sentMail.Id;
                ticket.Status = createTicket.Status;
                ticket.AssignedTo = createTicket.AssignedTo;
                ticket.MailBoxEmail = mailboxObj.UserName;
                ticket.AssignedTo_Group = createTicket.AssignedTo_Group;
                ticket.Priority = createTicket.Priority ?? 0;
                ticket.Category_Id = createTicket.Category_Id;
                ticket.Tags = createTicket.Tags;
                ticket.Customer_Id = createTicket.Customer_Id;
                ticket.HasUnread = false;
                ticket.MailboxId = createTicket.MailboxId;
                ticket.Is_Task = createTicket.Is_Task;
                // ticket.ModuleRelations = createTicket.ModuleRelations;
                ticket.LastRepliedOn = sentMail.ReceivedDateTime.Value.DateTime;
                ticket.ModifiedBy = context.Id;
                ticket.LastMailFromCustomer = true;
                ticket.CreatedBy = context.Id;
                ticket.Created_At = DateTime.Now;
                ticket.Modified_At = DateTime.Now;
                ticket.StatusLastChangedAt = DateTime.Now;
                ticket.StatusLastChangedNotifiedAt = null;
                ticket.OutlookConversationId = sentMail.ConversationId;
                ticket.Subject = sentMail.Subject;
                ticket.FromEmail = mailboxObj.UserName;
                ticket.ToEmail = sentMail.ToRecipients.FirstOrDefault().EmailAddress.Address;
                ticket.HasAttachments = (bool)sentMail.HasAttachments;
                // ticket.CustomFieldsData = createTicket.CustomFields;

                var newTicket = await _ticketsManipulations.Add(ticket);
                ticketInstance = newTicket;

                if (ticketInstance != null)
                {
                    // Save history for new ticket 
                    await _ticketHistoryService.SaveTimelinesForTickets(null, ticketInstance);

                    //AppNotification appNotification = new AppNotification();
                    //appNotification.IsRead = false;
                    //appNotification.RecordId = ticketInstance._id;
                    //appNotification.Message = sentMail.Body.Content;
                    //appNotification.TypeOfNotification = "ticket"; // Exactly we know that the ticket notification will be taking place here;
                    //appNotification.Title = sentMail.Subject;
                    //appNotification.UserIds = new List<string>();

                    //var userToList = sentMail.ToRecipients;
                    //foreach (var userTo in userToList)
                    //{
                    //    var userObj = await _userRepository.GetSingle(x => x.Email.Equals(userTo.EmailAddress.Address));
                    //    if (userObj != null)
                    //    {
                    //        appNotification.UserIds.Add(userObj._id);
                    //    }
                    //}

                    //var userCcList = sentMail.CcRecipients;

                    //foreach (var userCc in userCcList)
                    //{
                    //    var userObj = await _userRepository.GetSingle(x => x.Email.Equals(userCc.EmailAddress.Address));
                    //    if (userObj != null)
                    //    {
                    //        appNotification.UserIds.Add(userObj._id);
                    //    }
                    //}

                    //var userBccList = sentMail.BccRecipients;
                    //foreach (var userBcc in userBccList)
                    //{
                    //    var userObj = await _userRepository.GetSingle(x => x.Email.Equals(userBcc.EmailAddress.Address));
                    //    if (userObj != null)
                    //    {
                    //        appNotification.UserIds.Add(userObj._id);
                    //    }
                    //}
                    //await _notificationRepository.Add(appNotification);

                    //// Update Front-end
                    //await _crmHub.Clients.All.LoadNotification(appNotification);

                    await notifyTicketAssignedToChanged(0, ticketInstance, createTicket.Subject);

                    var domain = _authServices.GetDomain();

                    string notifyBody = string.Empty;
                    int ticketId = 0;
                    int mailboxId = 0;
                    string conversationId = string.Empty;
                    string URL = string.Empty;
                    if (ticketInstance != null)
                    {
                        mailboxId = ticketInstance.MailboxId ?? 0;
                        conversationId = ticketInstance.OutlookConversationId;
                        ticketId = ticketInstance.Id;
                        URL = $"{_configuration["WebUrl"]}tickets/actions/{ticketInstance.Id}?mailboxid={ticketInstance.MailboxId}&conversationid={ticketInstance.OutlookConversationId}";
                    }
                    // Retrieve SignalR objects where the Domain collection contains the specified domain
                    // var signalRList = _signalrRepository.GetMultiple(x => x.Domain.Contains(domain)).Result;

                    int userId = _authServices.GetUserId();
                    //var singleUser = signalRList.FirstOrDefault(x => x.UserId == userId);
                    //signalRList.Remove(singleUser);

                    //// Extract userIds from the retrieved SignalR objects
                    //List<string> userIdList = signalRList.Select(signalR => signalR.ConnectionId).ToList();
                    //string notifyContext = string.Empty;
                    //if (!string.IsNullOrEmpty(mailboxObj.Name) && !string.IsNullOrEmpty(ticketInstance.Subject))
                    //{
                    //    notifyBody = $"{mailboxObj.Name}: {ticketInstance.Subject}";
                    //}
                    //await _crmHub.Clients.Clients(userIdList).SendMailNotification(notifyBody, ticketId, mailboxId, conversationId); //Group(tenantObj.Domain)

                    // Delete the parent taskrecord

                    if (createTicket.ParentTaskId != 0)
                    {
                        if (createTicket.DeleteParentTask)
                        {
                            //can delete the parent task if the ticket is created from the task
                            var taskObj = await _ticketsManipulations.GetSingle(x => x.Id == createTicket.ParentTaskId);
                            if (taskObj != null)
                            {
                                await _ticketsManipulations.Delete(taskObj);
                            }
                        }
                    }
                }

                // delete sharepoint download temp files and the folder
                CommonHelper.DeleteDirectoryFiles(storagePathSP);
                Directory.Delete(storagePathSP, true);
            }
            return ticketInstance;
        }

        [HttpGet("is_new_ticket_available")]
        public async Task<ActionResult<bool>> NewTicketFound()
        {
            var isNewTicketFlag = await _cacheServices.GetSingleAsync();
            if (isNewTicketFlag != null && isNewTicketFlag.isNewTicket == true)
            {
                return Ok(true);
            }
            else
            {
                return false;
            }
        }

        // Old service for  create ticket :

        [HttpPost]
        [Route("create")]
        public async Task<ActionResult<Ticket>> CreateTicket(
            [FromServices] IDBRepository<MailAttachment> mailAttachmentsRepository,
            [FromServices] ITicketMailServices mailServices,
            CreateTicket createTicket)
        {

            var smtpMailbox = await _smtpMailboxServices.GetSmtpConfiguration();
            var context = _authServices.GetContext();
            createTicket.From = context.UserName;

            var ticketAttachments = await mailServices.GetMailAttachmentsWithPhysicalPath(createTicket.Attachments);

            MimeKit.MimeMessage sentMail = new MimeKit.MimeMessage();
            if (createTicket.Is_Task != null && (bool)createTicket.Is_Task)
            {
                var mailMessage = MailKitHelper.ConstructSend(createTicket, string.Empty, null, true);
                //dont send mail, but just create the task alone
                var messageId = Constants.NO_MESSAGE_ID_PREFIX + new Random().Next();
                mailMessage.MessageId = messageId;
                sentMail = mailMessage;
            }
            else
            {
                var mailboxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == createTicket.MailboxId);
                if (mailboxObj != null)
                {
                    createTicket.From = mailboxObj.UserName;
                    createTicket.Body = await SaveImagesToWebRoot(createTicket.Body);
                    string signature = string.Empty;
                    //var userObj = await _userRepository.GetSingle(x => x.Id == context.Id);
                    //if (userObj != null)
                    //{
                    //    signature = userObj.Signature;
                    //}
                    var mailMessage = MailKitHelper.ConstructSend(createTicket, signature, ticketAttachments.ToList());
                    sentMail = MailKitHelper.Send(smtpMailbox, mailMessage);
                }
                else
                {
                    throw new Exception("No mailbox found!");
                }
            }

            Ticket ticket = new Ticket();
            ticket.Number = await GetTicketNumber();
            ticket.MailId = sentMail.MessageId;
            ticket.Status = createTicket.Status;
            ticket.AssignedTo = createTicket.AssignedTo;
            ticket.AssignedTo_Group = createTicket.AssignedTo_Group;
            ticket.Priority = createTicket.Priority ?? 0;
            ticket.Category_Id = createTicket.Category_Id;
            ticket.Tags = createTicket.Tags;
            ticket.Customer_Id = createTicket.Customer_Id;
            ticket.HasUnread = false;
            ticket.MailboxId = createTicket.MailboxId;
            ticket.Is_Task = createTicket.Is_Task;
            // ticket.ModuleRelations = createTicket.ModuleRelations;

            ticket.ModifiedBy = context.Id;
            ticket.CreatedBy = context.Id;
            ticket.Created_At = DateTime.Now;
            ticket.Modified_At = DateTime.Now;
            ticket.StatusLastChangedAt = DateTime.Now;
            ticket.StatusLastChangedNotifiedAt = null;

            var newTicket = await _ticketsManipulations.Add(ticket);
            if (newTicket != null)
            {
                //AppNotification appNotification = new AppNotification();
                //appNotification.IsRead = false;
                //appNotification.RecordId = newTicket._id;
                //appNotification.Message = sentMail.HtmlBody;
                //appNotification.TypeOfNotification = "ticket"; // Exactly we know that the ticket notification will be taking place here;
                //appNotification.Title = sentMail.Subject;
                //appNotification.UserIds = new List<string>();

                //string[] userToList = sentMail.To.ToString().Split(",");
                //foreach (var userTo in userToList)
                //{
                //    var userObj = await _userRepository.GetSingle(x => x.Email.Equals(userTo));
                //    if (userObj != null)
                //    {
                //        appNotification.UserIds.Add(userObj._id);
                //    }
                //}

                //string[] userCcList = sentMail.Cc.ToString().Split(",");

                //foreach (var userCc in userCcList)
                //{
                //    var userObj = await _userRepository.GetSingle(x => x.Email.Equals(userCc));
                //    if (userObj != null)
                //    {
                //        appNotification.UserIds.Add(userObj._id);
                //    }
                //}

                //string[] userBccList = sentMail.Bcc.ToString().Split(",");
                //foreach (var userBcc in userBccList)
                //{
                //    var userObj = await _userRepository.GetSingle(x => x.Email.Equals(userBcc));
                //    if (userObj != null)
                //    {
                //        appNotification.UserIds.Add(userObj._id);
                //    }
                //}
                //await _notificationRepository.Add(appNotification);

                //// Update Front-end
                //await _crmHub.Clients.All.LoadNotification(appNotification);

                Mail mail = MailKitHelper.ConstructMail(sentMail, createTicket.MailboxId ?? 0);
                await _mailsManipulations.Add(mail);
                //set mailattachment with mailid
                Dictionary<string, object> valueToUpdate = new Dictionary<string, object>();
                valueToUpdate.Add(nameof(MailAttachment.MailId).ToLower(), mail.MailId);
                foreach (var item in ticketAttachments)
                {
                    var obj = await mailAttachmentsRepository.GetSingle(x => x.Id == item.Id);
                    if (obj != null)
                    {
                        await mailAttachmentsRepository.Update(obj, valueToUpdate);
                    }
                }
            }

            await notifyTicketAssignedToChanged(0, newTicket, createTicket.Subject);

            return newTicket;
        }




        // Added missed update_from_inline service 

        [HttpPost]
        [Route("update_from_inline/{id}")]
        public async Task<ActionResult<Ticket>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var ticket = await _ticketsManipulations.GetSingle(x => x.Id == id);

            var ticketClone = CommonHelper.Clone(ticket);

            if (ticket != null)
            {
                int oldTicketStatus = ticket.Status ?? 0;
                int oldTicketAssignedTo = ticket.AssignedTo ?? 0;
                if (oldTicketAssignedTo == 0)
                {
                    oldTicketAssignedTo = ticket.AssignedTo_Group ?? 0;
                }
                int oldCategory = ticket.Category_Id ?? 0;

                var context = _authServices.GetContext();
                if (parameters.ContainsKey(nameof(Ticket.ModifiedBy).ToLower()))
                {
                    parameters[nameof(Ticket.ModifiedBy).ToLower()] = context.Id;
                }
                else
                {
                    parameters.Add(nameof(Ticket.ModifiedBy).ToLower(), context.Id);
                }

                if (parameters.ContainsKey(nameof(Ticket.Modified_At).ToLower()))
                {
                    parameters[nameof(Ticket.Modified_At).ToLower()] = DateTime.Now;
                }
                else
                {
                    parameters.Add(nameof(Ticket.Modified_At).ToLower(), DateTime.Now);
                }
                var newTicket = await _ticketsManipulations.Update(ticket, parameters);

                string mailSubject = string.Empty;
                if (newTicket != null)
                {
                    mailSubject = newTicket.Subject;
                }

                if (oldTicketStatus != newTicket.Status)
                {
                    newTicket.StatusLastChangedAt = DateTime.Now;
                    newTicket.StatusLastChangedNotifiedAt = null;
                    await _ticketsManipulations.Update(newTicket);

                    if (newTicket != null && !string.IsNullOrEmpty(newTicket.FromEmail))
                    {
                        string[] addresses = newTicket.FromEmail.Split(';'); // Split by ';' or any other delimiter you expect
                        List<string> fromList = new List<string>(addresses);

                        await sendAutoReplyByStatus(newTicket, fromList, mailSubject, oldTicketStatus);
                    }

                    await notifyTicketStatusChanged(oldTicketStatus, newTicket, mailSubject);
                }

                await notifyTicketAssignedToChanged(oldTicketAssignedTo, newTicket, mailSubject);

                // Update history for new ticket 
                await _ticketHistoryService.SaveTimelinesForTickets(ticketClone, newTicket);

                return newTicket;
            }
            else
            {
                return NotFound();
            }
        }



        [HttpPut("{id}")]
        public async Task<ActionResult<Ticket>> Put(int id, Ticket obj)
        {
            var ticket = await _ticketsManipulations.GetSingle(x => x.Id == id);
            var URL = string.Empty;
            var domain = _authServices.GetDomain();
            if (ticket != null)
            {
                obj.Id = ticket.Id;

                int oldTicketStatus = ticket.Status ?? 0;
                int oldTicketAssignedTo = ticket.AssignedTo ?? 0;
                if (oldTicketAssignedTo == 0)
                {
                    oldTicketAssignedTo = ticket.AssignedTo_Group ?? 0;
                }
                int oldCategory = ticket.Category_Id ?? 0;

                var context = _authServices.GetContext();
                obj.ModifiedBy = context.Id;
                obj.Modified_At = DateTime.Now;

                var newTicket = await _ticketsManipulations.Update(obj);

                //var mailObj = await _mailsManipulations.GetSingle(x => x.MailId == newTicket.MailId);
                string mailSubject = string.Empty;
                if (newTicket != null)
                {
                    mailSubject = newTicket.Subject;
                }

                if (oldTicketStatus != newTicket.Status)
                {
                    newTicket.StatusLastChangedAt = DateTime.Now;
                    newTicket.StatusLastChangedNotifiedAt = null;
                    await _ticketsManipulations.Update(newTicket);

                    if (newTicket != null && !string.IsNullOrEmpty(newTicket.FromEmail))
                    {
                        string[] addresses = newTicket.FromEmail.Split(';'); // Split by ';' or any other delimiter you expect
                        List<string> fromList = new List<string>(addresses);

                        await sendAutoReplyByStatus(newTicket, fromList, mailSubject, oldTicketStatus);
                    }

                    await notifyTicketStatusChanged(oldTicketStatus, newTicket, mailSubject);
                }

                await notifyTicketAssignedToChanged(oldTicketAssignedTo, newTicket, mailSubject);

                await _ticketHistoryService.SaveTimelinesForTickets(ticket, newTicket);

                return newTicket;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("update_by_property/{id}")]
        public async Task<ActionResult<Ticket>> UpdatebyProperty(string id, Dictionary<string, object> parameters)
        {
            //var existingObj = await _ticketsManipulations.GetSingle(x => x.Id == id);
            //if (parameters != null)
            //{
            //    bool hasChangesToUpdate = false;
            //    if (parameters.TryGetValue("account_id", out object accountId))
            //    {
            //        existingObj.Account_Id = accountId.ToString();
            //        hasChangesToUpdate = true;
            //    }
            //    if (parameters.TryGetValue("modulerelations", out object moduleRelations))
            //    {
            //        existingObj.ModuleRelations = JsonConvert.DeserializeObject<List<ModuleRelation>>(moduleRelations.ToString());
            //        foreach (var moduleRelation in existingObj.ModuleRelations)
            //        {
            //            if (existingObj.CustomFieldsData.ContainsKey(moduleRelation.Module.ToLower()))
            //            {
            //                existingObj.CustomFieldsData[moduleRelation.Module] = moduleRelation.Id;
            //            }
            //        }
            //        hasChangesToUpdate = true;
            //    }
            //    if (hasChangesToUpdate)
            //    {
            //        return await _ticketsManipulations.Update(x => x._id == existingObj._id, existingObj);
            //    }
            //    else return null;
            //}
            //else
            //{
            //    return NotFound();
            //}
            return null;
        }

        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id, bool delete_mails)
        {
            var obj = await _ticketsManipulations.GetSingle(x => x.Id == id);
            if (delete_mails)
            {
                var mailBox = await _mailConfigurationManipulations.GetSingle(x => x.Id == obj.MailboxId);
                if (mailBox != null)
                {
                    MailKitHelper.DeleteMail(mailBox, new List<string> { obj.MailId });
                }
            }
            var deleteHistory = await _ticketHistoryRepository.GetSingle(x => x.TicketId == id);
            await _ticketHistoryRepository.Delete(deleteHistory);
            return await _ticketsManipulations.Delete(obj);
        }

        [HttpPut]
        [Route("bulk_update")]
        public async Task<ActionResult<List<Ticket>>> BulkStatusUpdate(BulkTicketUpdate bulkTicketUpdate)
        {
            var userId = _authServices.GetUserId();
            var updatedTickets = new List<Ticket>();

            // Ensure Ids are integers and fetch all tickets once
            var ticketIds = bulkTicketUpdate.Ids.Select(id => Convert.ToInt32(id)).ToList();
            var tickets = await _ticketsManipulations.GetMultiple(x => ticketIds.Contains(x.Id));

            // Process each ticket
            foreach (var ticket in tickets)
            {
                // Clone original ticket for history tracking
                var originalTicket = CommonHelper.Clone(ticket);

                // Apply updates for allowed properties only
                foreach (var param in bulkTicketUpdate.Parameters)
                {
                    var propertyName = param.Key.ToLower();
                    
                    if (propertyName == nameof(Ticket.AssignedTo).ToLower())
                    {
                        ticket.AssignedTo = param.Value != null ? TryParseInt(param.Value) : (int?)null;
                    }
                    else if (propertyName == nameof(Ticket.Status).ToLower())
                    {
                        ticket.Status = param.Value != null ? TryParseInt(param.Value) : (int?)null;
                    }
                    else if (propertyName == nameof(Ticket.Priority).ToLower())
                    {
                        ticket.Priority = param.Value != null ? TryParseInt(param.Value) : (int?)null;
                    }
                    else if (propertyName == nameof(Ticket.Customer_Id).ToLower())
                    {
                        ticket.Customer_Id = param.Value != null ? TryParseInt(param.Value) : (int?)null;
                    }
                    else if (propertyName == nameof(Ticket.Category_Id).ToLower())
                    {
                        ticket.Category_Id = param.Value != null ? TryParseInt(param.Value) : (int?)null;
                    }
                }

                // Set audit fields
                ticket.ModifiedBy = userId;
                ticket.Modified_At = DateTime.Now;

                // Update ticket
                var updatedTicket = await _ticketsManipulations.Update(ticket);
                updatedTickets.Add(updatedTicket);

                // Save timeline for this ticket
                await _ticketHistoryService.SaveTimelinesForTickets(originalTicket, updatedTicket);
            }

            return updatedTickets;
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<bool> BulkDelete(BulkTicketDelete bulkTicketAction)
        {
            var objs = await _ticketsManipulations.GetMultiple(x => bulkTicketAction.Ids.Contains(x.Id));
            if (bulkTicketAction.Delete_Mails)
            {
                if (objs != null && objs.Count() > 0)
                {
                    var groupedByMailbox = objs.GroupBy(x => x.MailboxId).ToList();
                    foreach (var item in groupedByMailbox)
                    {
                        var mailBox = await _mailConfigurationManipulations.GetSingle(x => x.Id == item.Key);
                        var ids = item.Select(x => x.MailId).ToList();
                        if (mailBox != null && ids != null && ids.Count > 0)
                        {
                            MailKitHelper.DeleteMail(mailBox, ids);
                        }
                    }
                }
            }
            await _ticketHistoryRepository.DeleteMultiple(x => bulkTicketAction.Ids.Contains(x.TicketId));
            return await _ticketsManipulations.DeleteMultiple(x => bulkTicketAction.Ids.Contains(x.Id));
        }

        [HttpGet]
        [Route("get_ticket_timeline")]
        public async Task<ActionResult<TicketHistoryResponce>> GetTicketHistory(int ticketId)
        {
            TicketHistoryResponce tickethistoryResponce = new TicketHistoryResponce();
            tickethistoryResponce.Histories = new List<TicketHistoryResponseObject>();

            var ticketHistory = await _ticketHistoryRepository.GetSingle(x => x.TicketId == ticketId);
            var ticketObj = await _ticketsManipulations.GetSingle(x => x.Id == ticketId);

            if (ticketHistory != null)
            {
                var statusList = await _ticketStatusListManipulations.GetAll();
                var categoryList = await _categoriesRepository.GetAll();
                var priorityList = await _ticketPriorityListManipulations.GetAll();
                var customerList = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                var userList = await _userRepository.GetAll();
                // var userGroupList = await _groupsRepository.GetAll();

                tickethistoryResponce.TicketId = ticketHistory.TicketId;
                var histories = JsonConvert.DeserializeObject<List<TicketHistoryInfo>>(ticketHistory.Histories);
                foreach (var ticket in histories)
                {
                    if (ticket != null)
                    {
                        if (!string.IsNullOrEmpty(ticket.Content))
                        {
                            TicketHistoryResponseObject historyResponseObject = new TicketHistoryResponseObject();
                            historyResponseObject.Date = ticket.Date;
                            historyResponseObject.Content = ticket.Content;
                            // set user name
                            historyResponseObject.UserName = await SetUserName(ticket.UserId);
                            tickethistoryResponce.Histories.Add(historyResponseObject);
                        }

                        if (ticket.OldCustomerId != 0 || ticket.CustomerId != 0)
                        {
                            TicketHistoryResponseObject historyResponseObject = new TicketHistoryResponseObject();
                            historyResponseObject.Date = ticket.Date;
                            historyResponseObject.OldCustomerName = customerList.FirstOrDefault(x => x.Id == ticket.OldCustomerId)?.Name;
                            historyResponseObject.NewCustomerName = customerList.FirstOrDefault(x => x.Id == ticket.CustomerId)?.Name;
                            historyResponseObject.UserName = await SetUserName(ticket.UserId);
                            tickethistoryResponce.Histories.Add(historyResponseObject);
                        }

                        if (ticket.OldPriorityId != 0|| ticket.PriorityId != 0)
                        {
                            TicketHistoryResponseObject historyResponseObject = new TicketHistoryResponseObject();
                            historyResponseObject.Date = ticket.Date;
                            historyResponseObject.OldPriorityName = priorityList.FirstOrDefault(x => x.Id == ticket.OldPriorityId)?.Name;
                            historyResponseObject.OldPriorityColor = priorityList.FirstOrDefault(x => x.Id == ticket.OldPriorityId)?.Color;
                            historyResponseObject.NewPriorityName = priorityList.FirstOrDefault(x => x.Id == ticket.PriorityId)?.Name;
                            historyResponseObject.NewPriorityColor = priorityList.FirstOrDefault(x => x.Id == ticket.PriorityId)?.Color;
                            historyResponseObject.UserName = await SetUserName(ticket.UserId);
                            tickethistoryResponce.Histories.Add(historyResponseObject);
                        }

                        if (ticket.OldPriorityId != 0 || ticket.StatusId != 0)
                        {
                            TicketHistoryResponseObject historyResponseObject = new TicketHistoryResponseObject();
                            historyResponseObject.Date = ticket.Date;
                            historyResponseObject.OldStatusname = statusList.FirstOrDefault(x => x.Id == ticket.OldStatusId)?.Name;
                            historyResponseObject.OldStatusColor = statusList.FirstOrDefault(x => x.Id == ticket.OldStatusId)?.Color;
                            historyResponseObject.NewStatusName = statusList.FirstOrDefault(x => x.Id == ticket.StatusId)?.Name;
                            historyResponseObject.NewStatusColor = statusList.FirstOrDefault(x => x.Id == ticket.StatusId)?.Color;
                            historyResponseObject.UserName = await SetUserName(ticket.UserId);
                            tickethistoryResponce.Histories.Add(historyResponseObject);
                        }

                        if (ticket.OldCategory != 0 || ticket.Category != 0)
                        {
                            TicketHistoryResponseObject historyResponseObject = new TicketHistoryResponseObject();
                            historyResponseObject.Date = ticket.Date;
                            historyResponseObject.OldCategoryName = categoryList.FirstOrDefault(x => x.Id == ticket.OldCategory)?.Name;
                            historyResponseObject.NewCategoryName = categoryList.FirstOrDefault(x => x.Id == ticket.Category)?.Name;
                            historyResponseObject.UserName = await SetUserName(ticket.UserId);
                            tickethistoryResponce.Histories.Add(historyResponseObject);
                        }

                        if (ticket.AssignedTo != 0 || ticket.OldAssignedTo != 0 || ticket.OldAssignedToGroup != 0 || ticket.AssignedToGroup != 0)
                        {
                            TicketHistoryResponseObject historyResponseObject = new TicketHistoryResponseObject();
                            historyResponseObject.Date = ticket.Date;
                            var oldAssignedToObj = userList.FirstOrDefault(x => x.Id == ticket.OldAssignedTo);
                            if (oldAssignedToObj != null)
                            {
                                historyResponseObject.OldAssignedTo = oldAssignedToObj.Name;
                            }
                            var newAssignedToObj = userList.FirstOrDefault(x => x.Id == ticket.AssignedTo);
                            if (newAssignedToObj != null)
                            {
                                historyResponseObject.NewAssignedTo = newAssignedToObj.Name;
                            }
                            //historyResponseObject.OldAssignedToGroup = userGroupList.FirstOrDefault(x => x._id == ticket.OldAssignedToGroup)?.Name;
                            //historyResponseObject.NewAssignedToGroup = userGroupList.FirstOrDefault(x => x._id == ticket.AssignedToGroup)?.Name;
                            historyResponseObject.UserName = await SetUserName(ticket.UserId);
                            tickethistoryResponce.Histories.Add(historyResponseObject);
                        }
                    }


                }
            }
            return tickethistoryResponce;
        }

        [HttpPut]
        [Route("update_ticket_timeline")]
        public async Task<ActionResult<TicketHistory>> UpdateTicketHistory(int ticketId, TicketHistory ticketHistory)
        {
            var ticketHistoryObj = await _ticketHistoryRepository.GetSingle(x => x.TicketId == ticketId);
            if (ticketHistoryObj != null)
            {
                return await _ticketHistoryRepository.Update(ticketHistoryObj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("remove_ticket_timeline")]
        public async Task<ActionResult<bool>> RemoveTicketHistory(int ticketId)
        {
            var ticketHistoryObj = await _ticketHistoryRepository.GetSingle(x => x.TicketId == ticketId);
            if (ticketHistoryObj != null)
            {

                return await _ticketHistoryRepository.Delete(ticketHistoryObj);
            }
            else
            {
                return NotFound();
            }
        }



        #region PrivateMethods

        private int? TryParseInt(object value)
        {
            if (value == null)
                return null;

            // Handle if it's already an int
            if (value is int intValue)
                return intValue;

            // Try to parse string
            if (int.TryParse(value.ToString(), out int result))
                return result;

            // Return null if parsing fails
            return null;
        }

        private async Task<string> SetUserName(int userid)
        {
            var userList = await _userRepository.GetAll();
            if (userid == 0)
            {
                return "Outlook";
            }
            else
            {
                var userObject = userList.FirstOrDefault(x => x.Id == userid);
                if (userObject == null)
                {
                    return "Outlook";
                }
                return userObject.Name;
            }
        }




        private async Task<string> SaveImagesToWebRoot(string content)
        {
            if (content == null)
            {
                content = string.Empty;
            }
            var imgCount = 0;
            foreach (Match m in Regex.Matches(content, "<img(?<value>.*?)>"))
            {
                imgCount++;
                var imgContent = m.Groups["value"].Value;
                string type = Regex.Match(imgContent, ":(?<type>.*?);base64,").Groups["type"].Value;
                string extension = GetDefaultExtension(type);
                string base64 = Regex.Match(imgContent, "base64,(?<base64>.*?)\"").Groups["base64"].Value;
                if (String.IsNullOrEmpty(type) || String.IsNullOrEmpty(extension))
                {
                    //ignore replacement when match normal <img> tag
                    continue;
                }
                //get image folder
                string domain = _authServices.GetDomain();
                var imageFolder = $"Ticket_Images/{domain}";
                string targetPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                var imageFolderPath = Path.Combine(targetPath, imageFolder);
                if (!Directory.Exists(imageFolderPath))
                {
                    Directory.CreateDirectory(imageFolderPath);
                }
                var imageName = Guid.NewGuid().ToString() + extension;
                var imagePath = Path.Combine(imageFolderPath, imageName);
                System.IO.File.WriteAllBytes(imagePath, Convert.FromBase64String(base64));

                var imageUploaded = await _mailServices.UploadInlineTicketImageToBlob(imagePath);

                string imageUrl = imageUploaded.BlobUrl;
                var replacement = " src=\"" + imageUrl + "\"";
                content = content.Replace(imgContent, replacement);
            }

            return content;
        }

        private string GetDefaultExtension(string mimeType)
        {
            string defaultExt;
            RegistryKey key;
            object value;
            key = Registry.ClassesRoot.OpenSubKey(@"MIME\Database\Content Type\" + mimeType, false);
            value = key != null ? key.GetValue("Extension", null) : string.Empty;
            defaultExt = value != null ? value.ToString() : string.Empty;
            return defaultExt;
        }

        private async Task sendAutoReplyByStatus(Ticket ticket, List<string> toAddresses, string mailSubject, int oldTicketStatus)
        {
            if ((ticket.Is_Task == null || !(bool)ticket.Is_Task) && ticket.Status != null)//send auto-reply only 
            {
                var mailboxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == ticket.MailboxId);
                if (mailboxObj != null && !mailboxObj.DontSendAutoReply)
                {
                    var statusObj = await _ticketStatusListManipulations.GetSingle(x => x.Id == ticket.Status);
                    if (statusObj.Send_Auto_Reply)
                    {
                        _ticketService.TicketStatusChangeAutoReply(ticket, oldTicketStatus, toAddresses, mailSubject);
                    }
                }
            }
        }

        private async Task<int> GetTicketNumber()
        {
            var entryVal = await _ticketsManipulations.GetAll();
            var entry = entryVal.OrderByDescending(x => x.Number).FirstOrDefault();

            int number = 100099;//default starting number
            if (entry != null && entry.Number != null)
            {
                number = (Int32)entry.Number;
            }
            int nextNumber = number + 1;
            nextNumber = await MakeSureNumber(nextNumber);
            return nextNumber;
        }

        private async Task<int> MakeSureNumber(int number)
        {
            var obj = await _ticketsManipulations.GetSingle(x => x.Number == number);
            if (obj != null)
            {
                number = number + 1;
                await MakeSureNumber(number);
            }
            return number;
        }

        private async Task<TicketsNotifyTo> getAssignedUserDetails(Ticket ticket)
        {
            TicketsNotifyTo notifyTo = new TicketsNotifyTo();
            notifyTo.Emails = new List<string>();
            notifyTo.UserIds = new List<int>();
            if (ticket.AssignedTo != 0)
            {
                var userObj = await _userRepository.GetSingle(x => x.Id == ticket.AssignedTo);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email) && userObj.SendMailNotification != null && userObj.SendMailNotification == true)
                {
                    notifyTo.Emails.Add(userObj.Email);
                    notifyTo.UserIds.Add(userObj.Id);
                }
            }
            //else if (ticket.AssignedTo_Group != 0)
            //{
            //    var group = await _groupsRepository.GetSingle(x => x._id == ticket.AssignedTo_Group);
            //    if (group != null)
            //    {
            //        var users = await _userRepository.GetMultiple(x => x.Groups != null && x.Groups.Contains(group._id));
            //        if (users != null)
            //        {
            //            foreach (var userObj in users)
            //            {
            //                if (!string.IsNullOrEmpty(userObj.Email) && userObj.SendMailNotification != null && (bool)userObj.SendMailNotification)
            //                {
            //                    notifyTo.Emails.Add(userObj.Email);
            //                    notifyTo.UserIds.Add(userObj._id);
            //                }
            //            }
            //        }
            //    }
            //}
            return notifyTo;
        }

        private async Task notifyTicketStatusChanged(int oldTicketStatus, Ticket ticket, string mailSubject)
        {
            var mailboxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == ticket.MailboxId);
            if (mailboxObj != null && !mailboxObj.DontSendNotification)
            {
                var newTicketStatus = ticket.Status;
                var currentUserId = _authServices.GetUserId();
                if (oldTicketStatus != newTicketStatus
                    && (ticket.AssignedTo != 0 || ticket.AssignedTo_Group != 0)
                    && ticket.AssignedTo != currentUserId)
                {
                    var toAddress = await getAssignedUserDetails(ticket);
                    if (toAddress != null && toAddress.Emails != null && toAddress.Emails.Count > 0)
                    {
                        _ticketService.NotifyOnTicketStatusChange(ticket, oldTicketStatus, toAddress, mailSubject);
                    }
                }
            }
        }

        private async Task notifyTicketAssignedToChanged(int oldAssignedTo, Ticket ticket, string mailSubject)
        {
            var mailboxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == ticket.MailboxId);
            if (mailboxObj != null && !mailboxObj.DontSendNotification)
            {
                var newAssignedTo = ticket.AssignedTo;
                if (newAssignedTo == 0)
                {
                    newAssignedTo = ticket.AssignedTo_Group;
                }
                var currentUserId = _authServices.GetUserId();
                if (oldAssignedTo != newAssignedTo
                    && newAssignedTo != currentUserId
                    && (ticket.AssignedTo != 0 || ticket.AssignedTo_Group != 0))
                {
                    var toAddress = await getAssignedUserDetails(ticket);
                    if (toAddress != null && toAddress.Emails.Count > 0)
                    {
                        _ticketService.NotifyOnTicketAssigneeChange(ticket, oldAssignedTo, toAddress, mailSubject);
                    }
                }
            }
        }

        #endregion
        private string replacePlaceHoldersForAutoReply(string content, string ticketNumber, string oldStatusName, string currentStatusName, string ticketSubject)
        {
            var extractedPalceHoldersForBody = CommonHelper.ExtractAllTextsWithTwoBraces(content);
            if (extractedPalceHoldersForBody != null && extractedPalceHoldersForBody.Count > 0)
            {
                foreach (var placeholder in extractedPalceHoldersForBody)
                {
                    string replaceValue = string.Empty;
                    string placeholdername = placeholder.Replace("{{", string.Empty);
                    placeholdername = placeholdername.Replace("}}", string.Empty);
                    placeholdername = placeholdername.Trim();
                    switch (placeholdername)
                    {
                        case "ticketno":
                            replaceValue = ticketNumber;
                            break;
                        case "oldstatus":
                            replaceValue = oldStatusName;
                            break;
                        case "currentstatus":
                            replaceValue = currentStatusName;
                            break;
                        case "subject":
                            replaceValue = ticketSubject;
                            break;
                    }
                    content = content.Replace(placeholder, replaceValue);
                }
            }
            return content;
        }
    }
}
