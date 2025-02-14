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

namespace Avalia.Urdal.API.Services
{
    public class MailGraphServices : IMailGraphServices
    {

        private readonly ISharePointTokenServices _sharePointTokenServices;
        public MailGraphServices(ISharePointTokenServices sharePointTokenServices)
        {
            _sharePointTokenServices = sharePointTokenServices;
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
