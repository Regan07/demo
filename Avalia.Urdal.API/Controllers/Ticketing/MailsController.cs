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
using AutoMapper;
using HtmlAgilityPack;
using System.Globalization;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Mail> _mailsManipulations;
        private readonly IDBRepository<MailAttachment> _mailAttachmentsManipulations;
        private readonly IDBRepository<Ticket> _ticketsManipulations;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IDBRepository<MailConfiguration> _mailConfigurationManipulations;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITicketMailServices _mailServices;
        private readonly IAuthServices _authServices;
        private readonly ITicketMailGraphServices _mailGraphServices;

        private readonly IMapper _mapper;


        public MailsController(IDBRepository<Mail> mailsManipulations,
            IDBRepository<MailAttachment> mailAttachmentsManipulations,
            IConfiguration configuration,
            IDBRepository<Ticket> ticketsManipulations,
            ISmtpMailboxServices smtpMailboxServices,
            IDBRepository<MailConfiguration> mailConfigurationManipulations,
            IDBRepository<User> usersRepository,
            IWebHostEnvironment hostingEnvironment,
            ITicketMailServices mailServices,
            IAuthServices authServices,
            ITicketMailGraphServices mailGraphServices,
            IMapper mapper)
        {
            _mailsManipulations = mailsManipulations;
            _mailAttachmentsManipulations = mailAttachmentsManipulations;
            _configuration = configuration;
            _ticketsManipulations = ticketsManipulations;
            _smtpMailboxServices = smtpMailboxServices;
            _mailConfigurationManipulations = mailConfigurationManipulations;
            _usersRepository = usersRepository;
            _hostingEnvironment = hostingEnvironment;
            _mailServices = mailServices;
            _authServices = authServices;
            _mailGraphServices = mailGraphServices;
            _mapper = mapper;
        }




        // New services creataed using the GRAPH_API

        [HttpPost]
        [Route("get_all")]
        public async Task<ActionResult<List<OutlookMessageModel>>> GraphGetMails(OutlookTicketPayload _outlookTicketModel, [FromServices] ILoggerManager logger)
        {
            var ticket = await _ticketsManipulations.GetSingle(x => x.OutlookConversationId == _outlookTicketModel.conversationId);
            var Graphresponse = await _mailGraphServices.GetMailConversation(_outlookTicketModel, logger);
            var mailConfigurationObj = await _mailGraphServices.GetMailbox(_outlookTicketModel.mailBoxId ?? 0);
            List<OutlookMessageModel> outlookMessages = new List<OutlookMessageModel>();
            foreach (var message in Graphresponse)
            {
                var replaceBodyModel = new ReplaceBodyContent();
                OutlookMessageModel outlookMessageModel = new OutlookMessageModel();
                List<OutLookRecipients> toRecipientsList = new List<OutLookRecipients>();
                List<OutLookRecipients> ccRecipientsList = new List<OutLookRecipients>();
                List<OutLookRecipients> bccRecipientsList = new List<OutLookRecipients>();
                List<AttachmentModelForTicket> attachmentsModel = new List<AttachmentModelForTicket>();
                OutLookRecipients senderInfo = new OutLookRecipients();
                OutLookRecipients fromInfo = new OutLookRecipients();
                outlookMessageModel.subject = message.Subject;
                outlookMessageModel.body = message.Body?.Content;
                if (message.Body != null)
                {
                    HtmlDocument doc = new HtmlDocument();
                    doc.LoadHtml(outlookMessageModel.body);

                    // Select all image nodes
                    HtmlNodeCollection imageNodes = doc.DocumentNode.SelectNodes("//img");

                    if (imageNodes != null)
                    {
                        // Remove all image nodes
                        foreach (HtmlNode imageNode in imageNodes)
                        {
                            imageNode.Remove();
                        }
                    }
                    outlookMessageModel.body = doc.DocumentNode.OuterHtml;

                }
                // Get the updated HTML content without images

                outlookMessageModel.bodyPreview = message.BodyPreview;
                outlookMessageModel.ConverstaionId = message.ConversationId;
                outlookMessageModel.firstreferencemailid = message.ParentFolderId;
                outlookMessageModel.messageId = message.InternetMessageId;
                outlookMessageModel.mailid = message.Id;
                outlookMessageModel.hasAttachments = (bool)message.HasAttachments;
                outlookMessageModel.webLink = message.WebLink;

                var dateTimeOffset = message.ReceivedDateTime.ToString();
                DateTimeOffset originalDateTimeOffset = DateTimeOffset.ParseExact(dateTimeOffset, "M/d/yyyy h:mm:ss tt zzz", CultureInfo.InvariantCulture);
                outlookMessageModel.recivedDateTime = originalDateTimeOffset.DateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");

                if (message.Sender != null)
                {
                    senderInfo.emailAddress = new EmailAddresss
                    {
                        address = message.Sender.EmailAddress.Address,
                        name = message.Sender.EmailAddress.Name
                    };
                }

                if (message.From != null)
                {
                    fromInfo.emailAddress = new EmailAddresss
                    {
                        address = message.From.EmailAddress.Address,
                        name = message.From.EmailAddress.Name
                    };
                }

                if (message.ToRecipients.Count() > 0)
                {
                    foreach (var recipient in message.ToRecipients)
                    {
                        toRecipientsList.Add(new OutLookRecipients
                        {
                            emailAddress = new EmailAddresss
                            {
                                address = recipient.EmailAddress.Address,
                                name = recipient.EmailAddress.Name

                            }
                        });
                    }
                }

                if (message.CcRecipients.Count() > 0)
                {
                    foreach (var recipient in message.CcRecipients)
                    {
                        ccRecipientsList.Add(new OutLookRecipients
                        {
                            emailAddress = new EmailAddresss
                            {
                                address = recipient.EmailAddress.Address,
                                name = recipient.EmailAddress.Name
                            }
                        });
                    }
                }
                if (message.BccRecipients.Count() > 0)
                {
                    foreach (var recipient in message.BccRecipients)
                    {
                        bccRecipientsList.Add(new OutLookRecipients
                        {
                            emailAddress = new EmailAddresss
                            {
                                address = recipient.EmailAddress.Address,
                                name = recipient.EmailAddress.Name
                            }
                        });
                    }
                }

                outlookMessageModel.toRecipents = toRecipientsList;
                outlookMessageModel.ccRecipents = ccRecipientsList;
                outlookMessageModel.bccRecipents = bccRecipientsList;
                outlookMessageModel.from = fromInfo;
                outlookMessageModel.sender = senderInfo;
                outlookMessageModel.mailboxName = mailConfigurationObj.UserName;
                outlookMessages.Add(outlookMessageModel);
            }

            //update ticket unread
            if (ticket != null)
            {
                ticket.HasUnread = false;
                await _ticketsManipulations.Update(ticket);
                if (ticket.FromSupportForm == true)
                {
                    // later apply the below logic
                    // outlookMessages.OrderBy(x => x.recivedDateTime).ToList().RemoveAt(0);
                    // for now
                    outlookMessages.RemoveAt(outlookMessages.Count - 1);
                    // update the specific object
                    if (ticket != null && ticket.FromSupportForm == true && outlookMessages.Count() > 0)
                    {
                        var findFirstMail = outlookMessages[outlookMessages.Count - 1];
                        OutLookRecipients customFromAddressForSupport = new OutLookRecipients();
                        customFromAddressForSupport.emailAddress = new EmailAddresss();
                        customFromAddressForSupport.emailAddress.name = ticket.FromEmail;
                        customFromAddressForSupport.emailAddress.address = ticket.FromEmail.ToString();
                        findFirstMail.from = customFromAddressForSupport;
                    }


                }
            }

            return outlookMessages;
        }


        // Getattachment by id 

        [HttpPost]
        [Route("get_attachments_by_id")]

        public async Task<ActionResult<AttachmentInformations>> GetAttachmentsById(AttachmentRequestModel attachmentRequestModel)
        {
            var message = await _mailGraphServices.GetMessageById(attachmentRequestModel);
            var replacedModel = new ReplaceBodyContent();
            if (message != null && !string.IsNullOrEmpty(attachmentRequestModel.MessageId) && !string.IsNullOrEmpty(attachmentRequestModel.MessageId) && !string.IsNullOrEmpty(message.Body?.Content))
            {
                replacedModel.MessageId = attachmentRequestModel.MessageId;
                replacedModel.MailBoxId = attachmentRequestModel.MailBoxId;
                replacedModel.BodyContent = message.Body?.Content;
            }
            AttachmentInformations attachmentInfo = await _mailGraphServices.SaveGraphImagesInWebRoot(replacedModel);
            return attachmentInfo;
        }

        // Download the attachment

        [HttpPost]
        [Route("download_attachments/{mailboxId}/{messageId}/{attachmentFileId}")]

        public async Task<ActionResult<DownloadAtachment>> DownloadAttachmentsFromMail(int mailboxId, string messageId, string attachmentFileId)
        {
            var attachmentInfo = new DownloadAtachment();
            var fileInfo = await _mailGraphServices.DownloadAttachments(mailboxId, messageId, attachmentFileId);
            attachmentInfo.filename = Path.GetFileName(fileInfo?.filename);
            attachmentInfo.attachmentFile = fileInfo?.attachmentFile;
            return fileInfo;
        }


        // ReplyMail service is ceated based on the GraphApi 

        [HttpPost, DisableRequestSizeLimit]
        [Route("replymail_through_graphApi")]

        public async Task ReplyMailThroughGraphApi([FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] ISharePointGraphServices sharePointServices)
        {
            ReplyMail replyModel = new ReplyMail();
            var context = _authServices.GetContext();
            if (Request.Form.ContainsKey("model"))
            {
                replyModel = JsonConvert.DeserializeObject<ReplyMail>(Request.Form["model"]);
            }
            //prepare sharepoint properties
            //     Dictionary<string, object> properties = PrepareReplyMailProperties(replyModel, Request);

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

            var sharepointFiles = Request.Form.Keys != null && Request.Form.Keys.Count > 0 ? Request.Form.Keys.ToList() : new List<string>();
            // Download files from sharepoint and save it on local to be added on attachment
            string storagePathSP = sharePointServices.GetAttachmentsTempLocation();
            if (sharepointFiles != null && sharepointFiles.Count > 0)
            {
                Tenant tenantObj = await adminRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
                if (tenantObj != null && tenantObj.NotUsingSharePoint != true)
                {
                    foreach (var sharepointFile in sharepointFiles)
                    {
                        try
                        {

                            var sharepointFileLocalPath = await sharePointServices.DownloadFile(sharepointFile, storagePathSP);
                            uploadedFiles.Add(sharepointFileLocalPath);
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }

            var mailboxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == replyModel.MailboxId);
            if (mailboxObj == null)
            {
                throw new Exception("No mailbox found!");

            }
            replyModel.From = mailboxObj.UserName;
            replyModel.Body = await SaveImagesToWebRoot(replyModel.Comment);
            string signature = string.Empty;
            //{
            //    var userObj = await _usersRepository.GetSingle(x => x.Id == context.Id);
            //    if (userObj != null)
            //    {
            //        signature = userObj.Signature;
            //    }
            //}
            var mailRequestModel = new ReplyMail();
            mailRequestModel.Comment = $"{replyModel.Body}\n{signature}";
            mailRequestModel.ToRecipients = replyModel.ToRecipients;
            mailRequestModel.ccRecipients = replyModel.ccRecipients;
            mailRequestModel.BccRecipients = replyModel.BccRecipients;
            mailRequestModel.MessageId = replyModel.MessageId;
            mailRequestModel.MailboxId = replyModel.MailboxId;

            await _mailGraphServices.ReplyOutlookMail(mailRequestModel, uploadedFiles);

            //update ticket reply
            var ticket = await _ticketsManipulations.GetSingle(x => x.MailId.Equals(replyModel.MessageId));
            if (ticket != null)
            {
                ticket.LastMailFromCustomer = false;
                await _ticketsManipulations.Update(ticket);
            }
        }





        // ForwardMail service is ceated based on the GraphApi 


        [HttpPost, DisableRequestSizeLimit]
        [Route("forwardmail_through_graphApi")]

        public async Task ForwardMailThroughGraphApi([FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] ISharePointGraphServices sharePointServices)
        {
            ReplyMail replyModel = new ReplyMail();
            var context = _authServices.GetContext();
            if (Request.Form.ContainsKey("model"))
            {
                replyModel = JsonConvert.DeserializeObject<ReplyMail>(Request.Form["model"]);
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

            var sharepointFiles = Request.Form.Keys != null && Request.Form.Keys.Count > 0 ? Request.Form.Keys.ToList() : new List<string>();
            // Download files from sharepoint and save it on local to be added on attachment
            string storagePathSP = sharePointServices.GetAttachmentsTempLocation();
            if (sharepointFiles != null && sharepointFiles.Count > 0)
            {
                Tenant tenantObj = await adminRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
                if (tenantObj != null && tenantObj.NotUsingSharePoint != true)
                {
                    foreach (var sharepointFile in sharepointFiles)
                    {
                        try
                        {
                            var sharepointFileLocalPath = await sharePointServices.DownloadFile(sharepointFile, storagePathSP);
                            uploadedFiles.Add(sharepointFileLocalPath);
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            var mailboxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == replyModel.MailboxId);
            if (mailboxObj == null)
            {
                throw new Exception("No mailbox found!");

            }
            replyModel.From = mailboxObj.UserName;
            replyModel.Body = await SaveImagesToWebRoot(replyModel.Comment);
            string signature = string.Empty;
            //{
            //    var userObj = await _usersRepository.GetSingle(x => x.Id == context.Id);
            //    if (userObj != null)
            //    {
            //        signature = userObj.Signature;
            //    }
            //}

            var mailRequestModel = new ReplyMail();
            mailRequestModel.Comment = $"{replyModel.Body}\n{signature}";
            mailRequestModel.ToRecipients = replyModel.ToRecipients;
            mailRequestModel.ccRecipients = replyModel.ccRecipients;
            mailRequestModel.BccRecipients = replyModel.BccRecipients;
            mailRequestModel.MessageId = replyModel.MessageId;
            mailRequestModel.MailboxId = replyModel.MailboxId;

            await _mailGraphServices.ForwardOutlookMail(mailRequestModel, uploadedFiles);
        }

        // Old Methods 

        [HttpPost]
        [Route("old_get_all")]
        public async Task<ActionResult<List<MailModel>>> GetMails(SingleId mail)
        {
            if (mail != null)
            {
                //update ticket unread
                var ticket = await _ticketsManipulations.GetSingle(x => x.MailId.Equals(mail.id));
                if (ticket != null)
                {
                    ticket.HasUnread = false;
                    await _ticketsManipulations.Update(ticket);
                }

                var result = await _mailServices.GetMailWithReferencesMail(mail.id);
                return result.ToList();
            }
            else
            {
                return null;
            }

        }

        [HttpPost]
        public async Task<ActionResult<Mail>> Get(SingleId mail)
        {
            var mailObj = await _mailsManipulations.GetSingle(x => x.MailId == mail.id);
            if (mailObj != null)
            {
                return mailObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("merge_mail")]
        public async Task<ActionResult<Ticket>> MergeMail(MergeMailModel mergeMailModel)
        {
            if (mergeMailModel.ChildTicketIds != null && mergeMailModel.ChildTicketIds.Count > 0)
            {
                var parentTicket = await _ticketsManipulations.GetSingle(x => x.Id == mergeMailModel.ParentTicketId);
                if (parentTicket != null)
                {
                    var childTickets = await _ticketsManipulations.GetMultiple(x => mergeMailModel.ChildTicketIds.Contains(x.Id));
                    if (childTickets.Count() > 0)
                    {
                        var childMailIds = childTickets.Select(x => x.MailId).ToList();
                        await _mailServices.MergeTicket(parentTicket.MailId, childMailIds);
                        await _ticketsManipulations.DeleteMultiple(x => mergeMailModel.ChildTicketIds.Contains(x.Id));
                    }
                }
                return parentTicket;
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPost("send")]
        public async Task<ActionResult<bool>> Send([FromServices] IDBRepository<NotificationMail> notificationMailManipulations, ComposeMail composeMail)
        {
            var smtpmailbox = await _smtpMailboxServices.GetSmtpConfiguration();


            if (composeMail != null && composeMail.Ticket_Id != null)
            {
                foreach (var item in composeMail.Ticket_Id)
                {
                    var ticketObj = await _ticketsManipulations.GetSingle(x => x.Id == item);
                    if (ticketObj != null)
                    {
                        var mailBoxId = await _mailConfigurationManipulations.GetSingle(x => x.Id == ticketObj.MailboxId);
                        if (mailBoxId != null)
                        {
                            composeMail.From = mailBoxId.UserName;
                            composeMail.Body = await SaveImagesToWebRoot(composeMail.Body);
                            var mailMessage = MailKitHelper.ConstructSend(composeMail, await getUserSignature(), null);
                            //var sentMail = MailKitHelper.Send(_smtpMailbox, mailMessage, _microsoftSMTPConfig, _googleSMTPConfiguration);

                            ////add notification mail to db
                            //NotificationMail notificationMail = new NotificationMail();
                            //notificationMail.MailId = mailMessage.MessageId;
                            //notificationMail.DateTime = DateTime.Now;
                            //await notificationMailManipulations.Add(notificationMail);

                            return true;
                        }
                        else
                        {
                            throw new Exception("No mailbox found!");
                        }

                    }
                    else
                    {
                        throw new Exception("Ticket was not found!");
                    }
                }
            }
            return false;
        }

        [HttpPost("reply")]
        public async Task<ActionResult<Mail>> Reply(ReplyMail replyMail)
        {
            return null;
            //var smtpmailbox = await _smtpMailboxServices.GetSmtpMailbox();
            //SmtpMailbox _smtpmailbox = smtpmailbox;


            //var mail = await _mailsManipulations.GetSingle(x => x.MailId == replyMail.MailId);
            //var mailBoxObj = await _mailConfigurationManipulations.GetSingle(x => x.Id == mail.MailboxId);
            //if (mailBoxObj != null)
            //{
            //    replyMail.From = mailBoxObj.UserName;
            //}
            //replyMail.Body = await SaveImagesToWebRoot(replyMail.Body);
            //var attachments = await _mailServices.GetMailAttachmentsWithPhysicalPath(replyMail.Attachments);
            //var mailMessage = await MailKitHelper.ConstructReply(mail, replyMail, await getUserSignature(), attachments.ToList());
            //var sentMail = await MailKitHelper.Send(_smtpmailbox, mailMessage, _microsoftSMTPConfig, _googleSMTPConfiguration);
            //var mailObj = MailKitHelper.ConstructMail(sentMail, mail.MailboxId);
            //var newMailObj = await _mailsManipulations.Add(mailObj);

            ////set mailattachment with mailid
            //if (attachments != null)
            //{
            //    Dictionary<string, object> valueToUpdate = new Dictionary<string, object>();
            //    valueToUpdate.Add(nameof(MailAttachment.MailId).ToLower(), mail.MailId);
            //    foreach (var item in attachments)
            //    {
            //        await _mailAttachmentsManipulations.Update(x => x._id == item._id, valueToUpdate);
            //    }
            //}

            ////check if the parent mail is a merged mail, if yes then add the new mail to merged mail
            ////first condition the parent mail should not be in ticket table
            //var ticketObj = await _ticketsManipulations.GetSingle(x => x.MailId.Equals(replyMail.MailId));
            //if (ticketObj != null)
            //{
            //    foreach (var item in replyMail.Ticket_Id)
            //    {
            //        ticketObj = await _ticketsManipulations.GetSingle(x => x.Id == item);
            //        if (ticketObj != null)
            //        {
            //            var mergedMail = await _mailServices.GetMergedMail(ticketObj.MailId);
            //            if (mergedMail != null)
            //            {
            //                //second condition the mail should exist in merged mail table
            //                await _mailServices.MergeTicket(ticketObj.MailId, new List<string>() { newMailObj.MailId });
            //            }
            //        }
            //    }
            //}

            ////update ticket record
            //foreach (var item in replyMail.Ticket_Id)
            //{
            //    ticketObj = await _ticketsManipulations.GetSingle(x => x.Id == item);
            //    if (ticketObj != null)
            //    {
            //        ticketObj.LastMailFromCustomer = false;
            //        await _ticketsManipulations.Update(ticketObj);
            //    }
            //}

            //return newMailObj;
        }


        [HttpPost]
        [Route("update_task/{task_id}")]
        public async Task<ActionResult<Mail>> UpdateTask(int task_id, ComposeMail mail)
        {
            var task = await _ticketsManipulations.GetSingle(x => x.Id == task_id);
            if (task == null)
            {
                return NotFound();
            }

            var mailObj = await _mailsManipulations.GetSingle(x => x.MailId == task.MailId);
            if (mailObj == null)
            {
                return NotFound();
            }

            mailObj.Subject = mail.Subject;
            mailObj.Body = mail.Body;
            return await _mailsManipulations.Update(mailObj);
        }


        [HttpPost("forward")]
        public async Task<ActionResult<Mail>> Forward(ForwardMail forwardMail)
        {
            //var mail = await _mailsManipulations.GetSingle(x => x.MailId == forwardMail.MailId);
            //if (mail != null)
            //{
            //    var mailConfigure = await _mailConfigurationManipulations.GetSingle(x => x.Id == mail.MailboxId);

            //    if (mailConfigure == null)
            //    {
            //        throw new Exception("No mailbox found!");
            //    }
            //    forwardMail.From = mailConfigure.UserName;
            //    var attachments = await _mailServices.GetMailAttachmentsWithPhysicalPath(mail.MailId);
            //    string signature = string.Empty;
            //    var getUserSignatures = await getUserSignature();
            //    var mailMessage = MailKitHelper.ConstructForward(mail, forwardMail, getUserSignatures, attachments.ToList());
            //    await MailKitHelper.Send(_smtpMailbox, mailMessage, _microsoftSMTPConfig, _googleSMTPConfiguration);
            //}
            //return mail;
            return null;
        }


        #region Private_Methods

        private async Task<string> getUserSignature()
        {
            string signature = null;
            //var userObj = await _usersRepository.GetSingle(x => x.Id == _authServices.GetUserId());
            //if (userObj != null)
            //{
            //    signature = userObj.Signature;
            //}
            return signature;
        }

        private async Task<string> SaveImagesToWebRoot(string content)
        {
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
                string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                var imageFolderPath = Path.Combine(tempDir, imageFolder);
                if (!System.IO.Directory.Exists(imageFolderPath))
                {
                    Directory.CreateDirectory(imageFolderPath);
                }
                var imageName = Guid.NewGuid().ToString() + extension;
                var imagePath = Path.Combine(imageFolderPath, imageName);
                await System.IO.File.WriteAllBytesAsync(imagePath, Convert.FromBase64String(base64));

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


        #endregion Private_Methods
    }
}
