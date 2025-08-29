using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Linq;
using System.Web;
using Microsoft.Graph;
using AttachmentItem = Avalia.Urdal.BLL.Models.AttachmentItem;
using Attachment = System.Net.Mail.Attachment;
using MimeKit;
using System.Text;
using System.Buffers;

namespace Avalia.Urdal.API.Helpers
{
    public static class MailSender
    {
        public static string SendMailAsync(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments, MimeMessage mimeMessage = null)
        {
            var hangfireJobId = new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => SendMail(smtpConfig, From, To, Cc, Bcc, subject, body, attachments, mimeMessage)),
                new Hangfire.States.EnqueuedState("critical")
            );

            return hangfireJobId;
        }

        public static bool SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments, MimeMessage mimeMessage = null)
        {
            try
            {
                ILoggerManager loggerManager = new LoggerManager();
                var fromAddress = new MailAddress(From);
                //org.Contact
                string Username = smtpConfig.UserName;
                string MailPassword = smtpConfig.Password;

                body = addMissingAltAttributesToImages(body);

                var smtp = new SmtpClient
                {
                    Host = smtpConfig.Server,
                    Port = smtpConfig.Port,
                    EnableSsl = smtpConfig.UseSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = smtpConfig.UseDefaultCredentials,
                    Credentials = new NetworkCredential(Username, MailPassword)
                };
                using (var message = new MailMessage()
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                })
                {
                    loggerManager.LogInfo($"SendMail: FromMailAddress: {From}, Body: {body}");

                    if (attachments != null && attachments.Count > 0)
                    {
                        foreach (var item in attachments)
                        {
                            Attachment attachment = new Attachment(item.PhysicalPath);
                            attachment.Name = item.OriginalFileName;
                            message.Attachments.Add(attachment);
                        }
                    }
                    message.From = fromAddress;
                    if (To != null)
                    {
                        foreach (var item in To)
                        {
                            if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                                message.To.Add(new MailAddress(item));
                        }
                    }

                    if (Cc != null)
                    {
                        foreach (var item in Cc)
                        {
                            if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                                message.CC.Add(new MailAddress(item));
                        }
                    }

                    if (Bcc != null)
                    {
                        foreach (var item in Bcc)
                        {
                            if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                                message.Bcc.Add(new MailAddress(item));
                        }
                    }
                    smtp.Send(message);
                }
                return true;
            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError(ex.ToString());
                return false;
            }
        }

        public static async Task OutlookMail(MailMessage mailMessage, SmtpConfiguration smtpConfig)
        {
            var authProvider = new DelegateAuthenticationProvider(
                            (requestMessage) =>
                            {
                                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", string.Empty); //  smtpConfig.AccessToken : by subash
                                return Task.FromResult(0);
                            });

            var graphClient = new GraphServiceClient(authProvider);
            try
            {
                MessageAttachmentsCollectionPage attachments = new MessageAttachmentsCollectionPage();
                foreach (var item in mailMessage.Attachments)
                {

                    using (var stream = new MemoryStream())
                    {
                        byte[] bytes;
                        item.ContentStream.CopyTo(stream);
                        bytes = stream.ToArray();

                        attachments.Add(new FileAttachment
                        {
                            //ODataType = "#Microsoft.OutlookServices.FileAttachment", //ODataType = "#Microsoft.OutlookServices.FileAttachment",
                            ContentBytes = bytes,
                            ContentType = item.ContentType.ToString(),
                            //ContentId = x.ContentId,
                            Name = item.Name
                        });
                    }
                }

                var message = new Message
                {
                    Subject = mailMessage.Subject,
                    Body = new ItemBody
                    {
                        ContentType = BodyType.Html,
                        Content = mailMessage.Body
                    },
                    ToRecipients = mailMessage.To.Select(x => new Recipient
                    {
                        EmailAddress = new EmailAddress
                        {
                            Address = x.Address
                        }
                    }).ToList(),
                    CcRecipients = mailMessage.CC.Select(x => new Recipient
                    {
                        EmailAddress = new EmailAddress
                        {
                            Address = x.Address
                        }
                    }).ToList(),
                    BccRecipients = mailMessage.Bcc.Select(x => new Recipient
                    {
                        EmailAddress = new EmailAddress
                        {
                            Address = x.Address
                        }
                    }).ToList(),
                    From = new Recipient
                    {
                        EmailAddress = new EmailAddress
                        {
                            Address = smtpConfig.UserName
                        }
                    },
                    Attachments = attachments
                };
                await graphClient.Me.SendMail(message, false).Request().PostAsync();
            }
            catch (Exception err)
            {
                throw new Exception("MailConstruction Failed:" + err.ToString());
            }
        }

        public static async Task<string> SendMailByApiKey(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {

            ILoggerManager loggerManager = new LoggerManager();

            // Construct payload
            NewMail newMail = new NewMail();
            newMail.api_key = smtpConfig.Smtp2GoApiKey;
            newMail.sender = From;

            if(string.IsNullOrEmpty(subject))
            {
                subject = "(No subject)";
            }

            newMail.subject = subject;

            if(string.IsNullOrEmpty(body) || string.IsNullOrWhiteSpace(body))
            {
                body = "<p></p>";
                body = CommonHelper.CreateValidHtmlStructure(body);
            }

            body = addMissingAltAttributesToImages(body);

            newMail.html_body = body;

            if(!string.IsNullOrEmpty(body))
            {
                try
                {
                    HtmlDocument htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(body);
                    var root = htmlDoc.DocumentNode;
                    string textContent = string.Empty;
                    if (htmlDoc.DocumentNode == null || !htmlDoc.DocumentNode.HasChildNodes)
                    {
                        textContent = string.Empty;
                    }
                    textContent = ProcessNode(root).Trim();
                    newMail.text_body = textContent;
                }
                catch  { }
            }

            if (To != null)
            {
                newMail.to = new List<string>();
                foreach (var item in To)
                {
                    if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                        newMail.to.Add(item);
                }
            }

            if (Cc != null)
            {
                newMail.cc = new List<string>();
                foreach (var item in Cc)
                {
                    if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                        newMail.cc.Add(item);
                }
            }

            if (Bcc != null)
            {
                newMail.bcc = new List<string>();
                foreach (var item in Bcc)
                {
                    if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                        newMail.bcc.Add(item);
                }
            }

            if (attachments != null && attachments.Count > 0)
            {
                newMail.attachments = new List<AttachmentItem>();
                foreach (var item in attachments)
                {
                    if (System.IO.File.Exists(item.PhysicalPath))
                    {
                        AttachmentItem attachmentItem = new AttachmentItem();
                        attachmentItem.filename = item.OriginalFileName;
                        attachmentItem.mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(item.PhysicalPath));
                        // Stream file and build Base64 without loading entire file into a single byte[]
                        attachmentItem.fileblob = await StreamFileAsBase64Async(item.PhysicalPath, CancellationToken.None);
                        newMail.attachments.Add(attachmentItem);
                    }
                }
            }

            string baseUrl = smtpConfig.Smtp2GoApiBaseUrl;
            string mailSendUrl = "email/send";
            string mailItemId = string.Empty;
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, mailSendUrl);
                var stringData = System.Text.Json.JsonSerializer.Serialize(newMail);
                request.Content = new StringContent(stringData, System.Text.Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage response = await client.SendAsync(request);

                string result = await response.Content.ReadAsStringAsync();
                var mailResponseObj = JsonConvert.DeserializeObject<MailResponse>(result);
                if (mailResponseObj != null && mailResponseObj.data != null)
                {
                    if (response.IsSuccessStatusCode)
                    {
                        mailItemId = mailResponseObj.data.email_id;
                    }
                    else
                    {
                        loggerManager.LogError($"Issue with mail sending: \nError code: {mailResponseObj.data.error_code}, Error: {mailResponseObj.data.error}");
                        throw new Exception($"Issue with mail sending: \nError code: {mailResponseObj.data.error_code}, Error: {mailResponseObj.data.error}");
                    }
                }
            }
            return mailItemId;
        }

        public static ResultBase SendMailWithReults(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            try
            {
                var fromAddress = new MailAddress(From);
                //org.Contact
                string Username = smtpConfig.UserName;
                string MailPassword = smtpConfig.Password;

                body = addMissingAltAttributesToImages(body);

                var smtp = new SmtpClient
                {
                    Host = smtpConfig.Server,
                    Port = smtpConfig.Port,
                    EnableSsl = smtpConfig.UseSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = smtpConfig.UseDefaultCredentials,
                    Credentials = new NetworkCredential(Username, MailPassword)
                };
                using (var message = new MailMessage()
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                })
                {
                    if (attachments != null && attachments.Count > 0)
                    {
                        foreach (var item in attachments)
                        {
                            Attachment attachment = new Attachment(item.PhysicalPath);
                            attachment.Name = item.OriginalFileName;
                            message.Attachments.Add(attachment);
                        }
                    }
                    message.From = fromAddress;
                    if (To != null)
                    {
                        foreach (var item in To)
                        {
                            if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                                message.To.Add(new MailAddress(item));
                        }
                    }

                    if (Cc != null)
                    {
                        foreach (var item in Cc)
                        {
                            if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                                message.CC.Add(new MailAddress(item));
                        }
                    }

                    if (Bcc != null)
                    {
                        foreach (var item in Bcc)
                        {
                            if (!string.IsNullOrEmpty(item) && item.ToLower() != "null")
                                message.Bcc.Add(new MailAddress(item));
                        }
                    }
                    smtp.Send(message);
                }
                return new ResultBase { status = true, errorMessage = "email has been sent successfully" };
            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError(ex.ToString());
                return new ResultBase { status = false, errorMessage = ex.Message };
            }
        }

        private static string ProcessNode(HtmlNode node)
        {
            if (node == null) return string.Empty;

            // If the node is a Document, process its children
            if (node.NodeType == HtmlNodeType.Document)
            {
                return ProcessChildren(node);
            }

            switch (node.NodeType)
            {
                case HtmlNodeType.Text:
                    var text = HttpUtility.HtmlDecode(node.InnerText);
                    return string.IsNullOrWhiteSpace(text) ? string.Empty : text.Trim();

                case HtmlNodeType.Element:
                    if (node.Name == "br") return "\n";
                    if (node.Name == "p") return ProcessChildren(node) + "\n\n";
                    return ProcessChildren(node);

                default:
                    return string.Empty;
            }
        }

        private static async Task<string> StreamFileAsBase64Async(string path, CancellationToken cancellationToken)
        {
            // Incremental Base64 encoding without loading whole file. Avoids large transient byte[] allocations.
            const int bufferSize = 64 * 1024; // 64KB
            var sb = new StringBuilder();
            byte[] rented = ArrayPool<byte>.Shared.Rent(bufferSize);
            int carryLen = 0; // leftover bytes count (1 or 2)
            // Use 3-byte carry buffer to safely merge with next read and encode full 3-byte blocks
            byte[] carry = new byte[3];
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize, FileOptions.Asynchronous | FileOptions.SequentialScan))
                {
                    while (true)
                    {
                        int read = await fs.ReadAsync(rented, 0, rented.Length, cancellationToken).ConfigureAwait(false);
                        if (read == 0) break;

                        int offset = 0;
                        if (carryLen > 0)
                        {
                            int needed = 3 - carryLen;
                            int toCopy = Math.Min(needed, read);
                            Buffer.BlockCopy(rented, 0, carry, carryLen, toCopy);
                            carryLen += toCopy;
                            offset += toCopy;
                            if (carryLen == 3)
                            {
                                sb.Append(Convert.ToBase64String(carry, 0, 3));
                                carryLen = 0;
                            }
                        }

                        int remaining = read - offset;
                        int aligned = remaining - (remaining % 3);
                        if (aligned > 0)
                        {
                            sb.Append(Convert.ToBase64String(rented, offset, aligned));
                            offset += aligned;
                            remaining = read - offset;
                        }
                        if (remaining > 0)
                        {
                            for (int i = 0; i < remaining; i++)
                                carry[i] = rented[offset + i];
                            carryLen = remaining;
                        }
                    }
                }
                if (carryLen > 0)
                {
                    sb.Append(Convert.ToBase64String(carry, 0, carryLen));
                }
            }
            finally
            {
                // Explicitly clear to reduce potential data retention in pooled buffer
                Array.Clear(rented, 0, rented.Length);
                ArrayPool<byte>.Shared.Return(rented, clearArray: false);
            }
            return sb.ToString();
        }

        private static string ProcessChildren(HtmlNode node)
        {
            if (!node.HasChildNodes) return string.Empty;

            return string.Join("", node.ChildNodes.Select(ProcessNode));
        }

        private static string addMissingAltAttributesToImages(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var imgNodes = doc.DocumentNode.SelectNodes("//img");
            if (imgNodes != null)
            {
                foreach (var img in imgNodes)
                {
                    if (!img.Attributes.Contains("alt"))
                    {
                        img.Attributes.Add("alt", "logoimage");
                    }
                }
            }

            return doc.DocumentNode.OuterHtml;
        }

        private static MailMessage ConvertMimeMessageToMailMessage(MimeMessage mimeMessage, SmtpConfiguration smtpConfig)
        {
            using (var memory = new MemoryStream(Encoding.UTF8.GetBytes(mimeMessage.ToString())))
            {
                var parser = new MimeParser(memory, MimeFormat.Default);
                var message = parser.ParseMessage();

                var mailMessage = new MailMessage();

                if (CommonHelper.IsValidEmail(smtpConfig.UserName))
                {
                    mailMessage.From = new System.Net.Mail.MailAddress(smtpConfig.UserName);
                }
                else
                {
                    mailMessage.From = new System.Net.Mail.MailAddress(smtpConfig.From);
                }
                if (message.To != null)
                {
                    foreach (var item in message.To)
                    {
                        if (!string.IsNullOrEmpty(item.ToString()))
                            mailMessage.To.Add(item.ToString());
                    }
                }

                if (message.Cc != null)
                {
                    foreach (var item in message.Cc)
                    {
                        if (!string.IsNullOrEmpty(item.ToString()))
                            mailMessage.CC.Add(item.ToString());
                    }
                }

                if (message.Bcc != null)
                {
                    foreach (var item in message.Bcc)
                    {
                        if (!string.IsNullOrEmpty(item.ToString()))
                            mailMessage.Bcc.Add(message.Bcc.ToString());
                    }
                }

                mailMessage.Subject = message.Subject;
                if (message.TextBody != null)
                {
                    mailMessage.Body = message.TextBody;
                }
                else
                {
                    mailMessage.Body = message.HtmlBody;
                }
                mailMessage.IsBodyHtml = true;

                foreach (MimeEntity attachment in message.Attachments)
                {
                    if (attachment is MimePart part)
                    {
                        // Create a MemoryStream to hold the attachment data
                        var stream = new MemoryStream();
                        // Write the attachment data to the MemoryStream
                        part.Content.DecodeTo(stream);
                        stream.Position = 0;

                        // Create an Attachment object and add it to the MailMessage.Attachments collection
                        mailMessage.Attachments.Add(new System.Net.Mail.Attachment(stream, part.FileName, part.ContentType.MimeType));
                    }
                }

                return mailMessage;
            }
        }
        private static MimeMessage ConstructMimeMessage(
            string From,
            List<string> To,
            List<string> Cc,
            List<string> Bcc,
            string subject,
            string body,
            List<AttachmentModel> attachments)
        {

            var gmailMessage = new MimeMessage();
            gmailMessage.Subject = subject;
            gmailMessage.Body = new TextPart("html")
            {
                Text = body
            };
            gmailMessage.From.Add(new MailboxAddress("", From));

            if (To != null)
            {
                foreach (var item in To)
                {
                    if (!string.IsNullOrEmpty(item))
                        gmailMessage.To.Add(new MailboxAddress("", item));
                }
            }

            if (Cc != null)
            {
                foreach (var item in Cc)
                {
                    if (!string.IsNullOrEmpty(item))
                        gmailMessage.Cc.Add(new MailboxAddress("", item));
                }
            }

            if (Bcc != null)
            {
                foreach (var item in Bcc)
                {
                    if (!string.IsNullOrEmpty(item))
                        gmailMessage.Bcc.Add(new MailboxAddress("", item));
                }
            }

            if (attachments != null && attachments.Count > 0)
            {
                var multipart = new Multipart("mixed");

                multipart.Add(gmailMessage.Body);
                foreach (var item in attachments)
                {
                    if (System.IO.File.Exists(item.PhysicalPath))
                    {
                        var fileExtention = item.PhysicalPath.Split(".");
                        string mimeType = MimeTypeMap.GetMimeType(fileExtention[fileExtention.Length - 1]);
                        var attachment = new MimePart(mimeType, fileExtention[fileExtention.Length - 1].Replace(".", string.Empty))
                        {
                            Content = new MimeKit.MimeContent(System.IO.File.OpenRead(item.PhysicalPath), ContentEncoding.Default),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                            ContentTransferEncoding = ContentEncoding.Base64,
                            FileName = item.OriginalFileName
                        };
                        multipart.Add(attachment);
                    }
                }
                // now set the multipart/mixed as the message body
                gmailMessage.Body = multipart;
            }
            else
            {
                gmailMessage.Body = gmailMessage.Body;
            }
            return gmailMessage;
        }

        private static MailMessage ConstructMailMessage(
            string From,
            List<string> To,
            List<string> Cc,
            List<string> Bcc,
            string subject,
            string body,
            List<AttachmentModel> attachments)
        {
            var fromAddress = new MailAddress(From);

            string subjectResponse = "\n";

            if (subject.Equals(subjectResponse))
            {
                subject = "This subject from DIGITOOL for triggers";
            }
            var message = new MailMessage()
            {
                Subject = subject,
                Body = body,
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.Default,
                IsBodyHtml = true,
            };

            if (attachments != null && attachments.Count > 0)
            {
                foreach (var item in attachments)
                {
                    System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(item.PhysicalPath);
                    attachment.Name = item.OriginalFileName;
                    message.Attachments.Add(attachment);
                }
            }
            message.From = fromAddress;
            if (To != null)
            {
                foreach (var item in To)
                {
                    if (!string.IsNullOrEmpty(item))
                        message.To.Add(new System.Net.Mail.MailAddress(item));
                }
            }

            if (Cc != null)
            {
                foreach (var item in Cc)
                {
                    if (!string.IsNullOrEmpty(item))
                        message.CC.Add(new System.Net.Mail.MailAddress(item));
                }
            }

            if (Bcc != null)
            {
                foreach (var item in Bcc)
                {
                    if (!string.IsNullOrEmpty(item))
                        message.Bcc.Add(new System.Net.Mail.MailAddress(item));
                }
            }
            return message;
        }
    }
}
