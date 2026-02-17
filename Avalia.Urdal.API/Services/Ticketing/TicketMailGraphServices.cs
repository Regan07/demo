using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Newtonsoft.Json;
using ShopifySharp.GraphQL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Message = Microsoft.Graph.Message;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class TicketMailGraphServices : ITicketMailGraphServices
    {
        private readonly IDBRepository<MailConfiguration> _mailConfigurationRepository;
        private readonly IMicrosoftIMAPConfig _microsoftIMAPConfig;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailAccountServices _emailAccountServices;
        private readonly IAuthServices _authServices;
        public TicketMailGraphServices(IDBRepository<MailConfiguration> mailConfigurationRepository,
            IMicrosoftIMAPConfig microsoftIMAPConfig,
            IConfiguration configuration, IWebHostEnvironment webHostEnvironment,
            IEmailAccountServices emailAccountServices,
            IAuthServices authServices)
        {
            _mailConfigurationRepository = mailConfigurationRepository;
            _microsoftIMAPConfig = microsoftIMAPConfig;
            _configuration = configuration;
            _webHostEnvironment = webHostEnvironment;
            _emailAccountServices = emailAccountServices;
            _authServices = authServices;
        }


        private async Task<GraphServiceClient> getGraphClient(int mailBoxId)
        {
            var ticketConfigurationObj = await _mailConfigurationRepository.GetSingle(x => x.Id == mailBoxId);
            if (ticketConfigurationObj != null)
            {
                if (ticketConfigurationObj.AccessTokenExpiresAt < DateTime.Now)
                {
                    string clientId = _microsoftIMAPConfig.ClientId;
                    string secretKey = _microsoftIMAPConfig.SecretKey;
                    string callBackUrl = _microsoftIMAPConfig.CallbackUrl;
                    string scopes = _microsoftIMAPConfig.Scopes;
                    string url = _microsoftIMAPConfig.MSTokenCreationUrl;

                    var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, ticketConfigurationObj.RefreshToken, callBackUrl, scopes);
                    if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                    {
                        var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                        ticketConfigurationObj.AccessToken = authResult.AccessToken;
                        if (!string.IsNullOrEmpty(authResult.RefreshToken))
                        {
                            ticketConfigurationObj.RefreshToken = authResult.RefreshToken;
                        }
                        ticketConfigurationObj.AccessTokenExpiresAt = expiresIn;
                        ticketConfigurationObj.RefreshTokenValidFrom = DateTime.Now;
                        await _mailConfigurationRepository.Update(ticketConfigurationObj);
                    }
                }

                var client = new GraphServiceClient(new DelegateAuthenticationProvider((requestMessage) =>
                {
                    requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ticketConfigurationObj.AccessToken);
                    return Task.CompletedTask;
                }));
                return client;
            }
            else
            {
                throw new Exception("No mailbox configuration is found!");
            }
        }

        public async Task<System.Collections.Generic.List<Message>> GetMailConversation(OutlookTicketPayload _outlookTicketPayload, ILoggerManager logger)
        {
            var _graphClient = await getGraphClient(_outlookTicketPayload.mailBoxId ?? 0);

            if (_graphClient == null)
            {
                return null;
            }

            var mailConversations = await _graphClient.Me.Messages.Request()
            .Filter($"conversationId eq '{_outlookTicketPayload.conversationId}' and isDraft ne true")
            .Select("subject," + "receivedDateTime," + "body," + "bodyPreview," + "conversationId," + "parentFolderId," + "sender," + "from," + "ccRecipients," + "sentDateTime," + "toRecipients," + "attachments," + "internetMessageId," + "bccRecipients," + "hasAttachments," + "webLink" + ",isDraft")
            .Top(100)
            .GetAsync();
            var logConversation = JsonConvert.SerializeObject(mailConversations);
            logger.LogInfo($"\n\nMailConversations: {logConversation}\n\n");
            var result = mailConversations.ToList();
            result = result.OrderByDescending(x => x.ReceivedDateTime).ToList();
            return result;
        }



        // Send Mail 
        public async Task<Microsoft.Graph.Message> SendOutlookMail(int mailboxId, MailRequestModel _mailModel, List<string> filePaths)// List<MailAttachmentModel> mailAttachments)
        {

            var _graphClient = await getGraphClient(mailboxId);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }

            var recipientCollection = ConstructRecipients(_mailModel.ToRecipients, _mailModel.ccRecipients, _mailModel.bccRecipients);

            MessageAttachmentsCollectionPage graphAttachmentCollection = FileAttachmentHandling(filePaths);
            var requestBody = new UserSendMailRequestBody
            {
                Message = new Message
                {
                    Subject = _mailModel.subject,
                    Body = new ItemBody
                    {
                        ContentType = BodyType.Html,
                        // Assuming requestBody.Message contains the HTML content
                        Content = _mailModel.content,
                    },
                    ToRecipients = recipientCollection.ToRecipents,
                    CcRecipients = recipientCollection.CcRecipents,
                    BccRecipients = recipientCollection.BccRecipents,
                    Attachments = graphAttachmentCollection
                },
                SaveToSentItems = true,
            };
            if (_mailModel.From != null && _mailModel.From.emailAddress != null && !string.IsNullOrEmpty(_mailModel.From.emailAddress.address))
            {
                requestBody.Message.From = ConstructFromAddress(_mailModel.From);
            }
            var result = await _graphClient.Me.Messages.Request().Header("Prefer", "IdType=\"ImmutableId\"").AddAsync(requestBody.Message, new CancellationToken()).ConfigureAwait(false);
            await _emailAccountServices.ConstructAndSaveMailAddress(_mailModel);
            try
            {
                await _graphClient.Me.Messages[result.Id].Send().Request().PostAsync();
                var message = await _graphClient.Me.MailFolders.SentItems.Messages[result.Id].Request().GetAsync();

                return message;
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            return new Message();
        }



        // Reply mail 
        public async Task ReplyOutlookMail(ReplyMail mailReplyModel, List<string> filePaths)
        {
            var requestBodyModel = new MessageReplyRequestBody();

            var _graphClient = await getGraphClient(mailReplyModel.MailboxId);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }
            // var messageResponse = await _graphClient.Me.Messages[$"{mailReplyModel.messageId}"].Request().GetAsync();

            var recipientCollection = ConstructRecipients(mailReplyModel.ToRecipients, mailReplyModel.ccRecipients, mailReplyModel.BccRecipients);

            MessageAttachmentsCollectionPage graphAttachmentCollection = FileAttachmentHandling(filePaths);

            if (recipientCollection != null)
            {
                var requestBody = new MessageReplyRequestBody
                {
                    Message = new Message
                    {
                        ToRecipients = recipientCollection.ToRecipents,
                        CcRecipients = recipientCollection.CcRecipents,
                        BccRecipients = recipientCollection.BccRecipents,
                        Attachments = graphAttachmentCollection
                    },
                    Comment = mailReplyModel.Comment
                };

                requestBodyModel = requestBody;

            }



            await _graphClient.Me.Messages[$"{mailReplyModel.MessageId}"].Reply(requestBodyModel.Message, requestBodyModel.Comment).Request().PostAsync();
            await _emailAccountServices.ConstructAndSaveMailAddress(mailReplyModel);
        }

        // Forward mail
        public async Task ForwardOutlookMail(ReplyMail forwardMailModel, List<string> filePaths)
        {

            var requestBodyModel = new MessageCreateForwardRequestBody();

            var _graphClient = await getGraphClient(forwardMailModel.MailboxId);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }


            MessageAttachmentsCollectionPage graphAttachmentCollection = FileAttachmentHandling(filePaths);

            var recipientCollection = ConstructRecipients(forwardMailModel.ToRecipients, forwardMailModel.ccRecipients, forwardMailModel.BccRecipients);

            if (recipientCollection != null)
            {
                var requestBody = new MessageCreateForwardRequestBody
                {
                    Message = new Message
                    {
                        ToRecipients = recipientCollection.ToRecipents,
                        CcRecipients = recipientCollection.CcRecipents,
                        BccRecipients = recipientCollection.BccRecipents,
                        Attachments = graphAttachmentCollection
                    },
                    Comment = forwardMailModel.Comment,
                };

                requestBodyModel = requestBody;
            }

            await _graphClient.Me.Messages[$"{forwardMailModel.MessageId}"].Forward(requestBodyModel.ToRecipients, requestBodyModel.Message, requestBodyModel.Comment).Request().PostAsync();
            await _emailAccountServices.ConstructAndSaveMailAddress(forwardMailModel);
        }


        public async Task<IMessageAttachmentsCollectionPage> AddAttachmentsInfo(int mailboxId, string messageId)
        {

            //List<FileAttachment> attachments = new List<FileAttachment>();
            var _graphClient = await getGraphClient(mailboxId);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }
            var attachments = await _graphClient.Me.Messages[$"{messageId}"].Attachments.Request().GetAsync();
            return attachments;
        }

        // Old method 
        public async Task<DownloadAtachment> DownloadAttachments(int mailboxId, string messageId, string fileId, bool forInlineImage = false)
        {
            var attachmentInfo = new DownloadAtachment();
            try
            {
                string folderName = "MailInlineImages";

                var _graphClient = await getGraphClient(mailboxId);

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
                    string domain = _authServices.GetDomain();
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
                        filePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), fileName);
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



        public async Task<MailConfiguration> GetMailbox(int mailBoxId)
        {
            var ticketConfigurationObj = await _mailConfigurationRepository.GetSingle(x => x.Id == mailBoxId);
            if (ticketConfigurationObj != null)
            {
                return ticketConfigurationObj;
            }
            return ticketConfigurationObj;
        }


        // get graph-message by id
        public async Task<Message> GetMessageById(AttachmentRequestModel payload)
        {
            //List<FileAttachment> attachments = new List<FileAttachment>();
            var _graphClient = await getGraphClient(payload.MailBoxId);

            if (_graphClient == null)
            {
                throw new Exception("Graph client returns null");
            }
            var message = await _graphClient.Me.Messages[$"{payload.MessageId}"].Request().GetAsync();
            return message;
        }




        // Constructing all the  all  recipients from the mail response :
        private CombainedRecipients ConstructRecipients(List<OutLookRecipients> _toRecipients, List<OutLookRecipients> _ccRecipients, List<OutLookRecipients> _bccRecipients)
        {
            var recipeintList = new CombainedRecipients();
            List<Recipient> toRecipients = new List<Recipient>();
            List<Recipient> ccRecipients = new List<Recipient>();
            List<Recipient> bccRecipients = new List<Recipient>();


            if (_toRecipients != null && _toRecipients.Count() > 0)
            {
                foreach (var recepients in _toRecipients)
                {
                    toRecipients.Add(new Recipient
                    {
                        EmailAddress = new Microsoft.Graph.EmailAddress
                        {
                            Address = recepients.emailAddress.address,
                            Name = recepients.emailAddress.name
                        }
                    });

                }
            }
            if (_ccRecipients != null && _ccRecipients.Count() > 0)
            {
                foreach (var recepients in _ccRecipients)
                {
                    ccRecipients.Add(new Recipient
                    {
                        EmailAddress = new Microsoft.Graph.EmailAddress
                        {
                            Address = recepients.emailAddress.address,
                            Name = recepients.emailAddress.name
                        }
                    });

                }
            }
            if (_bccRecipients != null && _bccRecipients.Count() > 0)
            {
                foreach (var recepients in _bccRecipients)
                {
                    bccRecipients.Add(new Recipient
                    {
                        EmailAddress = new Microsoft.Graph.EmailAddress
                        {
                            Address = recepients.emailAddress.address,
                            Name = recepients.emailAddress.name
                        }
                    }); ;

                }
            }
            recipeintList.ToRecipents = toRecipients;
            recipeintList.BccRecipents = bccRecipients;
            recipeintList.CcRecipents = ccRecipients;
            return recipeintList;

        }

        private Recipient ConstructFromAddress(OutLookRecipients from)
        {
            return new Recipient
            {
                EmailAddress = new Microsoft.Graph.EmailAddress
                {
                    Address = from.emailAddress.address,
                    Name = from.emailAddress.name
                }
            };
        }

        public async Task<AttachmentInformations> SaveGraphImagesInWebRoot(ReplaceBodyContent model)
        {
            List<AttachmentModelForTicket> attachmentsModel = new List<AttachmentModelForTicket>();
            AttachmentInformations attchmentDetails = new AttachmentInformations();
            attchmentDetails.Attachments = new List<AttachmentModelForTicket>();
            string domain = _authServices.GetDomain();
            if (model != null)
            {
                var graphApiAttachments = await AddAttachmentsInfo(model.MailBoxId, model.MessageId);
                if (graphApiAttachments != null && graphApiAttachments.Count > 0)
                {
                    foreach (var attachmentItem in graphApiAttachments)
                    {
                        attachmentsModel.Add(new AttachmentModelForTicket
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
                            var fileInfo = await DownloadAttachments(model.MailBoxId, model.MessageId, attachment.Id, true);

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


        private MessageAttachmentsCollectionPage FileAttachmentHandling(List<string> filePaths)
        {
            MessageAttachmentsCollectionPage graphAttachmentCollection = new MessageAttachmentsCollectionPage();

            if (filePaths != null && filePaths.Count() > 0)
            {
                foreach (var file in filePaths)
                {
                    if (!string.IsNullOrEmpty(file))
                    {
                        //string extension = Path.GetExtension(file.FilePath);
                        var contentType = MimeTypeMap.GetMimeType(file);
                        var fileName = Path.GetFileName(file);

                        graphAttachmentCollection.Add(new FileAttachment
                        {
                            ODataType = "#microsoft.graph.fileAttachment",
                            ContentBytes = System.IO.File.ReadAllBytes($@"{file}"),
                            ContentType = contentType,
                            Name = fileName,
                        });
                    }
                }
            }
            return graphAttachmentCollection;
        }
    }
}
