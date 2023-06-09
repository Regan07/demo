using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Net;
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

        public static int SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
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
                    return 1;
                }
            }
            catch (Exception ex)
            {
                ILoggerManager loggerManager = new LoggerManager();
                loggerManager.LogError(ex.ToString());
                return 0;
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

        private static int SendMailByApiKey(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments)
        {
            int mailItemId = 0;
            return mailItemId;
        }
    }
}
