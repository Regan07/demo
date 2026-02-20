using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using Newtonsoft.Json;
using RtfPipe.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class Mail365Controller : ControllerBase
    {
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<User> _userRepository;
        private readonly IMailServices _mailServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ITicketMailServices _ticketMailServices;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IAdminDBRepository<Tenant> _adminRepository;
        private readonly IMailGraphServices _mailGraphServices;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepository;
    private readonly IDBRepository<Customer> _customerRepository;

        public Mail365Controller(IAuthServices authServices, IMailServices mailServices, ISmtpMailboxServices smtpMailboxServices,
            IDBRepository<User> userRepository, ITicketMailServices ticketMailServices, ISharePointGraphServices sharePointGraphServices,
            IAdminDBRepository<Tenant> adminRepository, IMailGraphServices mailGraphServices, IDBRepository<MailSentHistory> mailSentHistoryRepository,
            IDBRepository<Customer> customerRepository)
        {
            _authServices = authServices;
            _mailServices = mailServices;
            _smtpMailboxServices = smtpMailboxServices;
            _userRepository = userRepository;
            _ticketMailServices = ticketMailServices;
            _sharePointGraphServices = sharePointGraphServices;
            _adminRepository = adminRepository;
            _mailGraphServices = mailGraphServices;
            _mailSentHistoryRepository = mailSentHistoryRepository;
            _customerRepository = customerRepository;
        }

        /// <summary>
        /// Get MailSentHistory records filtered by module ID and record ID with pagination
        /// </summary>
        /// <param name="moduleId">Module ID to filter by</param>
        /// <param name="recordId">Record ID to filter by</param>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Number of items per page (default: 25)</param>
        /// <param name="sortBy">Sort field (default: SentOn)</param>
        /// <param name="sortDesc">Sort descending (default: true)</param>
        /// <returns>Paginated list of MailSentHistory records</returns>
        [HttpGet("history")]
        public async Task<ActionResult<MailHistoryResponse>> GetMailHistory(
            [Required] int moduleId,
            [Required] int recordId,
            int page = 1,
            int pageSize = 25,
            string sortBy = "SentOn",
            bool sortDesc = true)
        {
            try
            {
                // Validate parameters
                if (moduleId <= 0 || recordId <= 0)
                {
                    return BadRequest(new MailHistoryResponse 
                    { 
                        Success = false, 
                        Message = "ModuleId and RecordId must be greater than 0" 
                    });
                }

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 25;

                // Build base predicate; enhance for CUSTOMER to also match recipient emails
                IEnumerable<MailSentHistory> allMailHistory;
                if (moduleId == (int)ModuleIdConstants.CUSTOMER)
                {
                    var customer = await _customerRepository.GetById(recordId);
                    var emailCandidates = new List<string>();
                    if (customer != null)
                    {
                        if (!string.IsNullOrWhiteSpace(customer.Email)) emailCandidates.Add(customer.Email.Trim());
                        if (!string.IsNullOrWhiteSpace(customer.Invoice_Email)) emailCandidates.Add(customer.Invoice_Email.Trim());
                    }

                    if (emailCandidates.Count == 0)
                    {
                        // Fallback to strict module/record filter
                        allMailHistory = await _mailSentHistoryRepository.GetMultiple(x => x.IsSentWith365 != null && (bool)x.IsSentWith365
                                        && ((x.ModuleId == moduleId && x.RecordId == recordId) || x.CustomerId == recordId));
                    }
                    else if (emailCandidates.Count == 1)
                    {
                        var e1 = emailCandidates[0];
                        var e1Quoted = "\"" + e1 + "\""; // match JSON array element: ["e1",...]
                        allMailHistory = await _mailSentHistoryRepository.GetMultiple(x => x.IsSentWith365 != null && (bool)x.IsSentWith365 &&
                            ((x.ModuleId == moduleId && x.RecordId == recordId) || x.CustomerId == recordId ||
                            (x.To != null && (x.To == e1 || x.To.Contains(e1Quoted)))
                            )
                        );
                    }
                    else
                    {
                        var e1 = emailCandidates[0];
                        var e2 = emailCandidates[1];
                        var e1Quoted = "\"" + e1 + "\"";
                        var e2Quoted = "\"" + e2 + "\"";
                        allMailHistory = await _mailSentHistoryRepository.GetMultiple(x => x.IsSentWith365 != null && (bool)x.IsSentWith365 &&
                           ( (x.ModuleId == moduleId && x.RecordId == recordId) || x.CustomerId == recordId ||
                            (x.To != null && (x.To == e1 || x.To.Contains(e1Quoted) || x.To == e2 || x.To.Contains(e2Quoted))))
                        );
                    }
                }
                else
                {
                    // Default behavior for non-customer modules
                    allMailHistory = await _mailSentHistoryRepository.GetMultiple(x => x.IsSentWith365 != null && (bool)x.IsSentWith365
                                                            && x.ModuleId == moduleId && x.RecordId == recordId);
                }

                // Apply sorting
                var sortedHistory = sortBy.ToLower() switch
                {
                    "subject" => sortDesc ? allMailHistory.OrderByDescending(x => x.Subject) : allMailHistory.OrderBy(x => x.Subject),
                    "sentby" => sortDesc ? allMailHistory.OrderByDescending(x => x.SentBy) : allMailHistory.OrderBy(x => x.SentBy),
                    "to" => sortDesc ? allMailHistory.OrderByDescending(x => x.To) : allMailHistory.OrderBy(x => x.To),
                    "fromaddress" => sortDesc ? allMailHistory.OrderByDescending(x => x.FromAddress) : allMailHistory.OrderBy(x => x.FromAddress),
                    "senton" => sortDesc ? allMailHistory.OrderByDescending(x => x.SentOn) : allMailHistory.OrderBy(x => x.SentOn),
                    _ => sortDesc ? allMailHistory.OrderByDescending(x => x.SentOn) : allMailHistory.OrderBy(x => x.SentOn)
                };

                // Apply pagination
                var totalRecords = sortedHistory.Count();
                var pagedData = sortedHistory
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(new MailHistoryResponse
                {
                    Success = true,
                    Message = "Mail history retrieved successfully",
                    Data = pagedData,
                    Total = totalRecords,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new MailHistoryResponse
                {
                    Success = false,
                    Message = $"Failed to retrieve mail history: {ex.Message}"
                });
            }
        }

        [HttpGet("get_mail/{outlook_conversation_id}")]
        public async Task<ActionResult<List<OutlookMessageModel>>> GetMailByConversationId(string outlook_conversation_id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(outlook_conversation_id))
                {
                    return BadRequest(new MailResponse { Success = false, Message = "Conversation ID is required" });
                }
                var currentUserId = _authServices.GetUserId();
                var user = await _userRepository.GetById(currentUserId);
                if (user == null)
                {
                    throw new Exception("Current user not found");
                }
                var Graphresponse = await _mailGraphServices.GetMailConversation(user.UserName, outlook_conversation_id);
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

                    if (message.ReceivedDateTime != null && message.ReceivedDateTime.HasValue)
                    {
                        outlookMessageModel.recivedDateTime = message.ReceivedDateTime.Value.DateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
                    }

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
                    outlookMessages.Add(outlookMessageModel);
                }
                return outlookMessages;
            }
            catch (Exception ex)
            {
                return BadRequest(new MailResponse { Success = false, Message = $"Failed to get mail: {ex.Message}" });
            }
        }

        
        [HttpPost]
        [Route("get_attachments_by_id/{messageId}")]

        public async Task<ActionResult<AttachmentInformations>> GetAttachmentsById(string messageId)
        {
            var currentUserId = _authServices.GetUserId();
            var user = await _userRepository.GetById(currentUserId);
            if (user == null)
            {
                throw new Exception("Current user not found");
            }
            string userName = user.UserName;
            var message = await _mailGraphServices.GetMessageById(userName, messageId);
            var replacedModel = new ReplaceBodyContent();
            if (message != null && !string.IsNullOrEmpty(messageId) && !string.IsNullOrEmpty(message.Body?.Content))
            {
                replacedModel.MessageId = messageId;
                replacedModel.BodyContent = message.Body?.Content;
            }
            AttachmentInformations attachmentInfo = await _mailGraphServices.SaveGraphImagesInWebRoot(userName, replacedModel);
            return attachmentInfo;
        }

        // Download the attachment

        [HttpPost]
        [Route("download_attachments/{messageId}/{attachmentFileId}")]

        public async Task<ActionResult<DownloadAtachment>> DownloadAttachmentsFromMail(string messageId, string attachmentFileId)
        {
            var currentUserId = _authServices.GetUserId();
            var user = await _userRepository.GetById(currentUserId);
            if (user == null)
            {
                throw new Exception("Current user not found");
            }
            string userName = user.UserName;

            var attachmentInfo = new DownloadAtachment();
            var fileInfo = await _mailGraphServices.DownloadAttachments(userName, messageId, attachmentFileId);
            attachmentInfo.filename = Path.GetFileName(fileInfo?.filename);
            attachmentInfo.attachmentFile = fileInfo?.attachmentFile;
            return fileInfo;
        }

        /// <summary>
        /// Send a new email with file attachments
        /// </summary>
        /// <returns>Success message or error</returns>
        [HttpPost("send"), DisableRequestSizeLimit]
        public async Task<ActionResult<MailResponse>> SendMail(
            [FromServices] IDefaultMailContentServices defaultMailContentServices)
        {
            try
            {
                SendMailRequest request = new SendMailRequest();
                
                // Parse form data
                if (Request.Form.ContainsKey("model"))
                {
                    request = JsonConvert.DeserializeObject<SendMailRequest>(Request.Form["model"]);
                }

                if (request.To == null || !request.To.Any() || string.IsNullOrEmpty(request.Subject) || string.IsNullOrEmpty(request.Body))
                {
                    return BadRequest(new MailResponse { Success = false, Message = "To, Subject, and Body are required fields" });
                }

                var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                var currentUserId = _authServices.GetUserId();
                var user = await _userRepository.GetById(currentUserId);
                if (user == null)
                {
                    throw new Exception("Current user not found");
                }

                // Handle file uploads and SharePoint files
                var attachmentFiles = await ProcessAttachments();
                
                // Convert file paths to AttachmentModel list
                var attachments = attachmentFiles.Select(filePath => new AttachmentModel
                {
                    PhysicalPath = filePath,
                    OriginalFileName = Path.GetFileName(filePath)
                }).ToList();

                request.Body = await SaveImagesToWebRoot(request.Body); // Save images to web if any

                string subject = request.Subject;
                string body = request.Body;
                int moduleId = request.ModuleId;
                int recordId = request.RecordId;

                if (moduleId > 0 && recordId > 0)
                {
                    body = await defaultMailContentServices.ReplacePlaceHoldersValues(body, moduleId, recordId);
                    subject = await defaultMailContentServices.ReplacePlaceHoldersValues(subject, moduleId, recordId);
                }

                var result = await _mailServices.SendMail(
                    smtpConfiguration,
                    user.UserName,
                    request.To,
                    request.Cc,
                    request.Bcc,
                    subject,
                    body,
                    attachments,
                    request.SendWithSmtpApi,
                    moduleId,
                    recordId,
                    request.SendWithSmtp,
                    request.SentBy
                );

                return Ok(new MailResponse
                {
                    Success = true,
                    Message = "Email sent successfully",
                    MailId = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new MailResponse
                {
                    Success = false,
                    Message = $"Failed to send email: {ex.Message}"
                });
            }
        }        
        
        /// <summary>
        /// Reply to an existing email with file attachments
        /// </summary>
        /// <returns>Success message or error</returns>
        [HttpPost("reply"), DisableRequestSizeLimit]
        public async Task<ActionResult<MailResponse>> ReplyToMail(
            [FromServices] IDefaultMailContentServices defaultMailContentServices)
        {
            try
            {
                ReplyMailRequest request = new ReplyMailRequest();
                
                // Parse form data
                if (Request.Form.ContainsKey("model"))
                {
                    request = JsonConvert.DeserializeObject<ReplyMailRequest>(Request.Form["model"]);
                }

                if (request.To == null || !request.To.Any() || 
                    string.IsNullOrEmpty(request.Subject) || string.IsNullOrEmpty(request.Body))
                {
                    return BadRequest(new MailResponse { Success = false, Message = "From, To, Subject, and Body are required fields" });
                }

                var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                var currentUserId = _authServices.GetUserId();
                var user = await _userRepository.GetById(currentUserId);
                if (user == null)
                {
                    throw new Exception("Current user not found");
                }

                string subject = request.Subject;
                string body = request.Body;
                int moduleId = request.ModuleId;
                int recordId = request.RecordId;

                if (moduleId > 0 && recordId > 0)
                {
                    body = await defaultMailContentServices.ReplacePlaceHoldersValues(body, moduleId, recordId);
                    subject = await defaultMailContentServices.ReplacePlaceHoldersValues(subject, moduleId, recordId);
                }


                // Handle file uploads and SharePoint files
                var attachmentFiles = await ProcessAttachments();
                
                // Convert file paths to AttachmentModel list
                var attachments = attachmentFiles.Select(filePath => new AttachmentModel
                {
                    PhysicalPath = filePath,
                    OriginalFileName = Path.GetFileName(filePath)
                }).ToList();
                
                // Construct reply body with original message
                var replyBody = await SaveImagesToWebRoot(body); // Save images to web if any
                // Construct reply subject if not already prefixed with "Re:"
                var replySubject = subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase) ? subject : $"Re: {subject}";

                await _mailGraphServices.ReplyOutlookMail(
                    user.UserName,
                    request.MailId,
                    user.UserName,
                    user.Name,
                    request.To,
                    request.Cc,
                    request.Bcc,
                    replySubject,
                    replyBody,
                    attachments
                );

                return Ok(new MailResponse
                {
                    Success = true,
                    Message = "Reply sent successfully",
                    MailId = request.MailId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new MailResponse
                {
                    Success = false,
                    Message = $"Failed to send reply: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Process uploaded files and SharePoint files for email attachments
        /// </summary>
        /// <returns>List of file paths for attachments</returns>
        private async Task<List<string>> ProcessAttachments()
        {
            List<string> uploadedFiles = new List<string>();
            
            // Handle uploaded files
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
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

            // Handle SharePoint files
            var sharepointFiles = Request.Form.Keys != null && Request.Form.Keys.Count > 0 
                ? Request.Form.Keys.Where(k => k.StartsWith("sharepoint_")).ToList() 
                : new List<string>();
                
            if (sharepointFiles != null && sharepointFiles.Count > 0)
            {
                Tenant tenantObj = await _adminRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
                if (tenantObj != null && tenantObj.NotUsingSharePoint != true)
                {
                    string storagePathSP = _sharePointGraphServices.GetAttachmentsTempLocation();
                    
                    foreach (var sharepointFile in sharepointFiles)
                    {
                        try
                        {
                            // Remove the "sharepoint_" prefix to get the actual file path
                            var actualFilePath = sharepointFile.Replace("sharepoint_", "");
                            var sharepointFileLocalPath = await _sharePointGraphServices.DownloadFile(actualFilePath, storagePathSP);
                            uploadedFiles.Add(sharepointFileLocalPath);
                        }
                        catch (Exception)
                        {
                            // Log error but continue with other files
                            // You might want to add proper logging here
                        }
                    }
                }
            }

            return uploadedFiles;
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

                var imageUploaded = await _ticketMailServices.UploadInlineTicketImageToBlob(imagePath);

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

    }

    #region Request/Response Models

    public class SendMailRequest
    {

        [Required]
        public List<string> To { get; set; } = new List<string>();

        public List<string> Cc { get; set; } = new List<string>();

        public List<string> Bcc { get; set; } = new List<string>();

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Body { get; set; }

        public List<AttachmentModel> Attachments { get; set; } = new List<AttachmentModel>();

        public bool SendWithSmtpApi { get; set; } = false;

        public bool SendWithSmtp { get; set; } = false;

        public int ModuleId { get; set; } = 0;

        public int RecordId { get; set; } = 0;

        public int SentBy { get; set; } = 0;
    }

    public class ReplyMailRequest
    {
        [Required]
        public string MailId { get; set; } // ID of the original email being replied to

        [Required]
        public List<string> To { get; set; } = new List<string>();

        public List<string> Cc { get; set; } = new List<string>();

        public List<string> Bcc { get; set; } = new List<string>();

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Body { get; set; }

        public string OriginalBody { get; set; } = string.Empty;

        public List<AttachmentModel> Attachments { get; set; } = new List<AttachmentModel>();

        public bool SendWithSmtpApi { get; set; } = false;

        public bool SendWithSmtp { get; set; } = false;

        public int ModuleId { get; set; } = 0;

        public int RecordId { get; set; } = 0;

        public int SentBy { get; set; } = 0;
    }

    public class MailResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public string MailId { get; set; }
    }

    public class MailHistoryResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public List<MailSentHistory> Data { get; set; } = new List<MailSentHistory>();

        public int Total { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }
    }

    #endregion
}
