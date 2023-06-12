using Avalia.Urdal.API.Models;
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

namespace Avalia.Urdal.API.Helpers
{
    public static class MailSender
    {
        public static void SendMailAsync(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            Thread email = new Thread(delegate ()
            {
                SendMail(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
            });
            email.IsBackground = true;
            email.Start();
        }

        public static string SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            try
            {
                if (!string.IsNullOrEmpty(smtpConfig.ApiKey))
                {
                    return SendMailByApiKey(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                } else
                {
                    var fromAddress = new MailAddress(From);
                    //org.Contact
                    string Username = smtpConfig.UserName;
                    string MailPassword = smtpConfig.Password;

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
                                if (!string.IsNullOrEmpty(item))
                                    message.To.Add(new MailAddress(item));
                            }
                        }

                        if (Cc != null)
                        {
                            foreach (var item in Cc)
                            {
                                if (!string.IsNullOrEmpty(item))
                                    message.CC.Add(new MailAddress(item));
                            }
                        }

                        if (Bcc != null)
                        {
                            foreach (var item in Bcc)
                            {
                                if (!string.IsNullOrEmpty(item))
                                    message.Bcc.Add(new MailAddress(item));
                            }
                        }
                        smtp.Send(message);
                    }
                    return "1";
                }
            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError(ex.ToString());
                return "0";
            }
        }
        public static ResultBase SendMailWithReults(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            try
            {
                var fromAddress = new MailAddress(From);
                //org.Contact
                string Username = smtpConfig.UserName;
                string MailPassword = smtpConfig.Password;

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
                            if (!string.IsNullOrEmpty(item))
                                message.To.Add(new MailAddress(item));
                        }
                    }

                    if (Cc != null)
                    {
                        foreach (var item in Cc)
                        {
                            if (!string.IsNullOrEmpty(item))
                                message.CC.Add(new MailAddress(item));
                        }
                    }

                    if (Bcc != null)
                    {
                        foreach (var item in Bcc)
                        {
                            if (!string.IsNullOrEmpty(item))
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

        private static string SendMailByApiKey(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            // Construct payload
            NewMail newMail = new NewMail();
            newMail.api_key = smtpConfig.ApiKey;
            newMail.sender = "absvino009@gmail.com"; // From;
            newMail.subject = subject;
            newMail.html_body = body;

            if (To != null)
            {
                newMail.to = new List<string>();
                foreach (var item in To)
                {
                    if (!string.IsNullOrEmpty(item))
                        newMail.to.Add(item);
                }
            }

            if (Cc != null)
            {
                newMail.cc = new List<string>();
                foreach (var item in Cc)
                {
                    if (!string.IsNullOrEmpty(item))
                        newMail.cc.Add(item);
                }
            }

            if (Bcc != null)
            {
                newMail.bcc = new List<string>();
                foreach (var item in Bcc)
                {
                    if (!string.IsNullOrEmpty(item))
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
                        byte[] fileBytes = File.ReadAllBytes(item.PhysicalPath);

                        // Convert byte array to Base64 string
                        attachmentItem.fileblob = Convert.ToBase64String(fileBytes);
                        newMail.attachments.Add(attachmentItem);
                    }
                }
            }

            string baseUrl = "https://api.smtp2go.com/v3/";
            string mailSendUrl = "email/send";
            string mailItemId = "";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, mailSendUrl);
                var stringData = System.Text.Json.JsonSerializer.Serialize(newMail);
                request.Content = new StringContent(stringData, System.Text.Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage response = client.Send(request);

                string result = response.Content.ReadAsStringAsync().Result;
                var mailResponseObj = JsonConvert.DeserializeObject<MailResponse>(result);
                if (mailResponseObj != null && mailResponseObj.data != null)
                {
                    if (response.IsSuccessStatusCode)
                    {
                        mailItemId = mailResponseObj.data.email_id;
                    }
                    else
                    {
                        ILoggerManager loggerManager = new LoggerManager();
                        loggerManager.LogError($"Webhook create error: \nError code: {mailResponseObj.data.error_code}, Error: {mailResponseObj.data.error}");
                    }
                }
            }
            return mailItemId;
        }
    }
}
