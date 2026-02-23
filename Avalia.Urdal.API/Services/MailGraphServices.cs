using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Graph;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System;
using Spire.Email.Outlook;
using System.Linq;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using System.IO;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class MailGraphServices : IMailGraphServices
    {
        private readonly ILoggerManager _loggerManager;
        private readonly ISharePointTokenServices _sharePointTokenServices;
        private readonly string _domain;
        private readonly IConfiguration _configuration;
        public MailGraphServices(ISharePointTokenServices sharePointTokenServices, ILoggerManager loggerManager, IAuthServices authServices, IConfiguration configuration)
        {
            _sharePointTokenServices = sharePointTokenServices;
            _loggerManager = loggerManager;
            _domain = authServices.GetDomain();
            _configuration = configuration;
        }

        public MailGraphServices(Tenant tenantObj, IConfiguration configuration, ILoggerManager loggerManager,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IGraphAPIConfiguration graphAPIConfiguration,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository)
        {
            _domain = tenantObj.Domain;
            _sharePointTokenServices = new SharePointTokenServices(tenantObj, configuration, connectionStringProvider, backgroundActionsManager, graphAPIConfiguration, sharePointCredentialsRepository);
            _loggerManager = loggerManager;
            _configuration = configuration;
        }

        private async Task<GraphServiceClient> initialize(string username)
        {
            var userTokenObj = await _sharePointTokenServices.MakeSureUserTokens(username);
            if (userTokenObj != null)
            {
                var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                {
                    requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", userTokenObj.AccessToken);
                    return Task.FromResult(0);
                });
                return new GraphServiceClient(authProvider);
            }

            throw new Exception("Could not initialize Graph Api!");
        }

        
        public async Task<System.Collections.Generic.List<Message>> GetMailConversation(string mailboxUserName, string conversationId)
        {
            var _graphClient = await initialize(mailboxUserName);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }

            var mailConversations = await _graphClient.Me.Messages.Request()
            .Filter($"conversationId eq '{conversationId}' and isDraft ne true")
            .Select("subject," + "receivedDateTime," + "body," + "bodyPreview," + "conversationId," + "parentFolderId," + "sender," + "from," + "ccRecipients," + "sentDateTime," + "toRecipients," + "attachments," + "internetMessageId," + "bccRecipients," + "hasAttachments," + "webLink" + ",isDraft")
            .Top(100)
            .GetAsync();
            var logConversation = JsonConvert.SerializeObject(mailConversations);
            var result = mailConversations.ToList();
            result = result.OrderByDescending(x => x.ReceivedDateTime).ToList();
            return result;
        }
        
        public async Task<Message> GetMessageById(string mailboxUserName, string messageId)
        {
            //List<FileAttachment> attachments = new List<FileAttachment>();
            var _graphClient = await initialize(mailboxUserName);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }
            var message = await _graphClient.Me.Messages[$"{messageId}"].Request().GetAsync();
            return message;
        }

        
        public async Task<BLL.Models.Ticketing.AttachmentInformations> SaveGraphImagesInWebRoot(string mailboxUserName, BLL.Models.Ticketing.ReplaceBodyContent model)
        {
            List<BLL.Models.Ticketing.AttachmentModelForTicket> attachmentsModel = new List<BLL.Models.Ticketing.AttachmentModelForTicket>();
            BLL.Models.Ticketing.AttachmentInformations attchmentDetails = new BLL.Models.Ticketing.AttachmentInformations();
            attchmentDetails.Attachments = new List<BLL.Models.Ticketing.AttachmentModelForTicket>();
            string domain = _domain;
            if (model != null)
            {
                var graphApiAttachments = await AddAttachmentsInfo(mailboxUserName, model.MessageId);
                if (graphApiAttachments != null && graphApiAttachments.Count > 0)
                {
                    foreach (var attachmentItem in graphApiAttachments)
                    {
                        attachmentsModel.Add(new BLL.Models.Ticketing.AttachmentModelForTicket
                        {
                            Size = (int)attachmentItem.Size,
                            Id = attachmentItem.Id,
                            IsInline = (bool)attachmentItem.IsInline,
                            ContentType = attachmentItem.ContentType,
                            Name = attachmentItem.Name,
                            Extension = $".{attachmentItem.Name.Split('.').LastOrDefault()}",
                        });
                    }
                }
                if (attachmentsModel != null && attachmentsModel.Count() > 0 && model.BodyContent != null)
                {
                    foreach (var attachment in attachmentsModel)
                    {
                        if (attachment.IsInline == true)
                        {
                            var fileInfo = await DownloadAttachments(mailboxUserName, model.MessageId, attachment.Id, true);

                            var imagePath = $"{_configuration["WebAPIUrl"]}MailInlineImages/{domain}/{fileInfo.filename}";

                            var replacedValue = Regex.Replace(model.BodyContent, $"(cid:{fileInfo.ContentId})", imagePath);
                            model.BodyContent = model.BodyContent != null ? replacedValue : "";
                        }
                        else
                        {
                            attchmentDetails.Attachments.Add(attachment);
                        }
                    }
                }
                attchmentDetails.Body = model.BodyContent;

            }
            return attchmentDetails;
        }

        
        public async Task<IMessageAttachmentsCollectionPage> AddAttachmentsInfo(string mailboxUserName, string messageId)
        {

            //List<FileAttachment> attachments = new List<FileAttachment>();
            var _graphClient = await initialize(mailboxUserName);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }
            var attachments = await _graphClient.Me.Messages[$"{messageId}"].Attachments.Request().GetAsync();
            return attachments;
        }

        public async Task<BLL.Models.Ticketing.DownloadAtachment> DownloadAttachments(string mailboxUserName, string messageId, string fileId, bool forInlineImage = false)
        {
            var attachmentInfo = new BLL.Models.Ticketing.DownloadAtachment();
            try
            {
                string folderName = "MailInlineImages";

                var _graphClient = await initialize(mailboxUserName);

                if (_graphClient == null)
                {
                    throw new Exception("Graph client returns null");
                }

                // Retrieve the attachment
                var attachment = await _graphClient.Me.Messages[messageId].Attachments[fileId].Request().GetAsync();

                if (attachment is FileAttachment fileAttachment)
                {
                    // Get the content bytes
                    byte[] contentBytes = fileAttachment.ContentBytes;

                    // Determine the file name
                    string fileName = fileAttachment.Name;
                    if (forInlineImage)
                    {
                        var timeStampForFile = DateTimeOffset.Now.ToString("yyyyMMddHHmmssffff");
                        fileName = Guid.NewGuid().ToString() + timeStampForFile + Path.GetExtension(fileAttachment.Name);
                    }

                    // Generate a unique file path

                    string contentId = fileAttachment.ContentId;
                    string domain = _domain;
                    string filePath = $"{_configuration["FilesStorageLocation"]}{folderName}/{domain}";

                    if (!System.IO.Directory.Exists(filePath))
                    {
                        System.IO.Directory.CreateDirectory(filePath);
                    }

                    string extension = Path.GetExtension(fileName);
                    string addExtention = string.Empty;

                    if (!string.IsNullOrEmpty(extension))
                    {
                        filePath = filePath + "\\" + fileName;
                    }
                    else
                    {
                        string[] parts = attachment.ContentType.Split('/');
                        if (parts.Length > 1)
                        {
                            string fileType = parts[1];
                            fileName = $"{fileName}.{fileType}";
                            filePath = filePath + "\\" + fileName;

                        }
                    }
                    if (!forInlineImage)
                    {
                        //if this is not for inlineimage then store it in temp for download
                        filePath = Path.Combine(CommonHelper.GetTempFolderPath(_domain), fileName);
                    }

                    // Write content bytes to file
                    //  await System.IO.File.WriteAllBytesAsync(filePath, contentBytes);

                    using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true))
                    {
                        await stream.WriteAsync(contentBytes, 0, contentBytes.Length);
                    }

                    attachmentInfo.filename = fileName; // it will be a GUID for unique
                    attachmentInfo.FileOriginalName = fileAttachment.Name; // the Original name is stored here
                    attachmentInfo.ContentId = contentId;
                    attachmentInfo.attachmentFile = fileAttachment;
                    attachmentInfo.Foldername = folderName;
                    attachmentInfo.Domain = domain;
                    return attachmentInfo;
                }
                else
                {
                    throw new Exception("Attachment is not a file attachment");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while downloading attachments. Original message: " + ex.Message, ex);
            }

        }

        public async Task<Microsoft.Graph.Message> SendOutlookMail(string mailboxUserName, string FromEmailAddress, string FromEmailName, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {

            var _graphClient = await initialize(mailboxUserName);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }

            MessageAttachmentsCollectionPage graphAttachmentCollection = FileAttachmentHandling(attachments);
            var requestBody = new UserSendMailRequestBody
            {
                Message = new Message
                {
                    Subject = subject,
                    Body = new ItemBody
                    {
                        ContentType = BodyType.Html,
                        // Assuming requestBody.Message contains the HTML content
                        Content = body,
                    },
                    ToRecipients = constructRecipients(To),
                    CcRecipients = constructRecipients(Cc),
                    BccRecipients = constructRecipients(Bcc),
                    Attachments = graphAttachmentCollection
                },
                SaveToSentItems = true,
            };
            if (FromEmailAddress != null && !string.IsNullOrEmpty(FromEmailAddress))
            {
                requestBody.Message.From = ConstructFromAddress(FromEmailAddress, FromEmailName);
            }
            var result = await _graphClient.Me.Messages.Request().Header("Prefer", "IdType=\"ImmutableId\"").AddAsync(requestBody.Message, new CancellationToken()).ConfigureAwait(false);
            await _graphClient.Me.Messages[result.Id].Send().Request().PostAsync();
            var message = await _graphClient.Me.MailFolders.SentItems.Messages[result.Id].Request().GetAsync();

            return message;
        }

        
        // Reply mail 
        public async Task ReplyOutlookMail(string mailboxUserName, string mailId, string FromEmailAddress, string FromEmailName, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            var requestBodyModel = new MessageReplyRequestBody();

            var _graphClient = await initialize(mailboxUserName);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }
            MessageAttachmentsCollectionPage graphAttachmentCollection = FileAttachmentHandling(attachments);

            var requestBody = new MessageReplyRequestBody
            {
                Message = new Message
                {
                    ToRecipients = constructRecipients(To),
                    CcRecipients = constructRecipients(Cc),
                    BccRecipients = constructRecipients(Bcc),
                    Attachments = graphAttachmentCollection
                },

                Comment = body
            };

            requestBodyModel = requestBody;

            await _graphClient.Me.Messages[mailId].Reply(requestBodyModel.Message, requestBodyModel.Comment).Request().PostAsync();
        }


        private MessageAttachmentsCollectionPage FileAttachmentHandling(List<AttachmentModel> attachments)
        {
            MessageAttachmentsCollectionPage graphAttachmentCollection = new MessageAttachmentsCollectionPage();

            if (attachments != null && attachments.Count() > 0)
            {
                foreach (var file in attachments)
                {
                    if (!string.IsNullOrEmpty(file.PhysicalPath))
                    {
                        //string extension = Path.GetExtension(file.FilePath);
                        var contentType = MimeTypeMap.GetMimeType(file.PhysicalPath);
                        var fileName = file.OriginalFileName ?? Path.GetFileName(file.PhysicalPath);

                        graphAttachmentCollection.Add(new FileAttachment
                        {
                            ODataType = "#microsoft.graph.fileAttachment",
                            ContentBytes = System.IO.File.ReadAllBytes(file.PhysicalPath),
                            ContentType = contentType,
                            Name = fileName,
                        });
                    }
                }
            }
            return graphAttachmentCollection;
        }

        private List<Recipient> constructRecipients(List<string> recipientsMails)
        {
            List<Recipient> recipients = new List<Recipient>();

            if (recipientsMails != null && recipientsMails.Count > 0)
            {
                foreach (var recepient in recipientsMails)
                {
                    if(!string.IsNullOrEmpty(recepient) && recepient.ToLower() != "null")
                    {
                        var email = recepient.Trim();
                        string name = string.Empty;
                        var parsedVal = CommonHelper.ParseEmailAddress(email);
                        email = parsedVal.Email;
                        if (string.IsNullOrEmpty(name))
                        {
                            name = parsedVal.Name;
                        }
                        recipients.Add(new Recipient
                        {
                            EmailAddress = new Microsoft.Graph.EmailAddress
                            {
                                Address = email,
                                Name = name
                            }
                        });

                    }
                }
            }
            return recipients;
        }

        private Recipient ConstructFromAddress(string email, string name)
        {
            var parsedVal = CommonHelper.ParseEmailAddress(email);
            email = parsedVal.Email;
            if(string.IsNullOrEmpty(name))
            {
                name = parsedVal.Name;
            }
            return new Recipient
            {
                EmailAddress = new Microsoft.Graph.EmailAddress
                {
                    Address = email,
                    Name = name
                }
            };
        }

        
    }
}
