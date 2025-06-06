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

namespace Avalia.Urdal.API.Helpers
{
    public static class MailSender
    {
        public static string SendMailAsync(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            var hangfireJobId = Hangfire.BackgroundJob.Enqueue(() => SendMail(smtpConfig, From, To, Cc, Bcc, subject, body, attachments));

            return hangfireJobId;
        }

        public static bool SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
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
                    if (File.Exists(item.PhysicalPath))
                    {
                        AttachmentItem attachmentItem = new AttachmentItem();
                        attachmentItem.filename = item.OriginalFileName;
                        attachmentItem.mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(item.PhysicalPath));
                        // Read file contents into a byte array
                        byte[] fileBytes = await File.ReadAllBytesAsync(item.PhysicalPath);

                        // Convert byte array to Base64 string
                        attachmentItem.fileblob = Convert.ToBase64String(fileBytes);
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
    }
}
