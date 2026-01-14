using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;
using MimeKit.Text;
using MimeKit.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Helpers
{
    public class MailKitHelper
    {
        public static TicketTestConnectionResult TestConnection(MailConfiguration mailConfigure)
        {
            TicketTestConnectionResult testConnectionResult = new TicketTestConnectionResult();
            try
            {
                using (var client = new ImapClient())
                {
                    // For demo-purposes, accept all SSL certificates (in case the server supports STARTTLS)
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                    client.Connect(mailConfigure.Host, mailConfigure.Port, mailConfigure.UseSsl);//for smtp 587

                    // Note: only needed if the SMTP server requires authentication
                    client.Authenticate(mailConfigure.UserName, mailConfigure.Password);

                    testConnectionResult.ConnectionSuccess = true;

                    client.Disconnect(true);
                }
            }
            catch (MailKit.Security.AuthenticationException authEx)
            {
                testConnectionResult.Message = authEx.Message;
            }
            catch (Exception ex)
            {
                testConnectionResult.Message = ex.Message;
            }
            return testConnectionResult;
        }

        public static MimeMessage Send(SmtpConfiguration smtpConfig, MimeMessage message)
        {
            MailSender.SendMailAsync(smtpConfig, "", null, null, null, null, null, null, message);
            return message;
        }

        public static MimeMessage ConstructSend(ComposeMail message, string signature, List<MailAttachmentModel> attachments, bool isTask = false)
        {
            var send = new MimeMessage();

            if (!string.IsNullOrEmpty(message.From))
            {
                send.From.Add(new MailboxAddress(message.From));
                send.ReplyTo.Add(new MailboxAddress(message.From));
            }
            else if (!isTask)
            {
                throw new Exception("No From address is specified!");
            }

            if (message.To != null && message.To.Count > 0)
            {
                foreach (var item in message.To)
                {
                    send.To.Add(new MailboxAddress(item));
                }
            }

            if (message.Cc != null && message.Cc.Count > 0)
            {
                foreach (var item in message.Cc)
                {
                    send.Cc.Add(new MailboxAddress(item));
                }
            }

            if (message.Bcc != null && message.Bcc.Count > 0)
            {
                foreach (var item in message.Bcc)
                {
                    send.Bcc.Add(new MailboxAddress(item));
                }
            }

            if (message.Subject == null)
            {
                message.Subject = string.Empty;
            }

            send.Subject = message.Subject;

            if (message.Body == null)
            {
                message.Body = string.Empty;
            }

            if (!string.IsNullOrEmpty(signature))
            {
                message.Body = $"{message.Body}<br/><br/>{signature}";
            }

            var body = new TextPart(TextFormat.Html)
            {
                Text = message.Body ?? string.Empty
            };
            // Ensure that the text is properly encoded as UTF-8
            body.ContentTransferEncoding = ContentEncoding.Base64;
            if (attachments != null && attachments.Count > 0)
            {
                var multipart = new Multipart("mixed");

                multipart.Add(body);
                foreach (var item in attachments)
                {
                    if (File.Exists(item.FilePath))
                    {
                        string mimeType = MimeTypeMap.GetMimeType(item.Extension);
                        var attachment = new MimePart(mimeType, item.Extension.Replace(".", string.Empty))
                        {
                            Content = new MimeContent(File.OpenRead(item.FilePath), ContentEncoding.Default),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                            ContentTransferEncoding = ContentEncoding.Base64,
                            FileName = item.OriginalFileName
                        };
                        multipart.Add(attachment);
                    }
                }
                // now set the multipart/mixed as the message body
                send.Body = multipart;
            }
            else
            {
                send.Body = body;
            }

            return send;
        }

        public static async Task<MimeMessage> ConstructReply(Mail mail, ReplyMail message, string signature, List<MailAttachmentModel> attachments)
        {
            var reply = new MimeMessage();
            if (!string.IsNullOrEmpty(message.From))
            {
                reply.From.Add(new MailboxAddress(message.From));
                reply.ReplyTo.Add(new MailboxAddress(message.From));
            }
            else
            {
                throw new Exception("No From address is specified!");
            }

            // reply to the sender of the message
            if (message.To != null && message.To.Count > 0)
            {
                foreach (var item in message.To)
                {
                    reply.To.Add(new MailboxAddress(item));
                }
            }

            if (message.Cc != null && message.Cc.Count > 0)
            {
                foreach (var item in message.Cc)
                {
                    reply.Cc.Add(new MailboxAddress(item));
                }
            }

            if (message.Bcc != null && message.Bcc.Count > 0)
            {
                foreach (var item in message.Bcc)
                {
                    reply.Bcc.Add(new MailboxAddress(item));
                }
            }
            if (mail.Subject == null)
            {
                mail.Subject = string.Empty;
            }
            // set the reply subject
            if (!mail.Subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase))
                reply.Subject = "Re:" + mail.Subject;
            else
                reply.Subject = mail.Subject;

            // construct the In-Reply-To and References headers
            if (!string.IsNullOrEmpty(mail.MailId))
            {
                reply.InReplyTo = mail.MailId;
                if (!string.IsNullOrEmpty(mail.MailReferences))
                {
                    var references = JsonConvert.DeserializeObject<List<string>>(mail.MailReferences);
                    foreach (var id in references)
                    {
                        reply.References.Add(id);
                    }
                }
                reply.References.Add(mail.MailId);
            }

            if (message.Body == null)
            {
                message.Body = string.Empty;
            }

            if (!string.IsNullOrEmpty(signature))
            {
                message.Body = $"{message.Body}<br/><br/>{signature}<br/>";
            }

            string bodyContent = string.Empty;

            // quote the original message text
            using (var quoted = new StringWriter())
            {
                using (var reader = new StringReader(message.Body))
                {
                    string line;

                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        await quoted.WriteLineAsync(line);
                    }
                }

                var sender = getFromofMail(mail);

                quoted.WriteLine("<hr/>");
                quoted.WriteLine("On {0}, {1} wrote:", mail.DateTime?.ToString("f"), sender);
                using (var reader = new StringReader(mail.Body))
                {
                    string line;

                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        // quoted.Write("> ");
                        await quoted.WriteLineAsync(line);
                    }
                }

                bodyContent = quoted.ToString();

            }

            /*var body = new TextPart(TextFormat.Html)
            {
                Text = bodyContent
            };*/

            var body = new TextPart(TextFormat.Html)
            {
                Text = bodyContent
            };

            // Ensure that the text is properly encoded as UTF-8
            body.ContentTransferEncoding = ContentEncoding.Base64;

            // Add the text part to the message body
            var multipartBody = new Multipart("mixed");
            multipartBody.Add(body);

            if (attachments != null && attachments.Count > 0)
            {
                var multipart = new Multipart("mixed");

                multipart.Add(body);
                foreach (var item in attachments)
                {
                    if (File.Exists(item.FilePath))
                    {
                        string mimeType = MimeTypeMap.GetMimeType(item.Extension);
                        var attachment = new MimePart(mimeType, item.Extension.Replace(".", string.Empty))
                        {
                            Content = new MimeContent(File.OpenRead(item.FilePath), ContentEncoding.Default),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                            ContentTransferEncoding = ContentEncoding.Base64,
                            FileName = item.OriginalFileName
                        };
                        multipart.Add(attachment);
                    }
                }
                // now set the multipart/mixed as the message body
                reply.Body = multipart;
            }
            else
            {
                reply.Body = multipartBody;
            }
            return reply;
        }

        public static MimeMessage ConstructForward(Mail mail, ForwardMail forwardMail,
            string signature, List<MailAttachmentModel> attachments)
        {

            if (string.IsNullOrEmpty(forwardMail.From))
            {
                throw new Exception("No From address is specified!");
            }

            // construct a new message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(forwardMail.From));
            message.ReplyTo.Add(new MailboxAddress(forwardMail.From));

            if (forwardMail.To != null && forwardMail.To.Count > 0)
            {
                foreach (var item in forwardMail.To)
                {
                    message.To.Add(new MailboxAddress(item));
                }
            }

            if (forwardMail.Cc != null && forwardMail.Cc.Count > 0)
            {
                foreach (var item in forwardMail.Cc)
                {
                    message.Cc.Add(new MailboxAddress(item));
                }
            }

            if (forwardMail.Bcc != null && forwardMail.Bcc.Count > 0)
            {
                foreach (var item in forwardMail.Bcc)
                {
                    message.Bcc.Add(new MailboxAddress(item));
                }
            }
            message.Subject = mail.Subject ?? string.Empty;

            if (!message.Subject.StartsWith("Fwd: ", StringComparison.OrdinalIgnoreCase))
            {
                message.Subject = "Fwd: " + message.Subject;
            }
            message.ResentMessageId = MimeUtils.GenerateMessageId();
            message.ResentDate = DateTimeOffset.Now;

            if (forwardMail.Body == null)
            {
                forwardMail.Body = string.Empty;
            }

            if (!string.IsNullOrEmpty(signature))
            {
                forwardMail.Body = $"{forwardMail.Body}<br/><br/>{signature}<br/><hr/>";
            }

            string bodyContent = string.Empty;
            // quote the original message text
            using (var quoted = new StringWriter())
            {
                using (var reader = new StringReader(forwardMail.Body))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        quoted.WriteLine(line);
                    }
                }

                quoted.WriteLine("---------- Forwarded message ---------<br/>");
                string senderName = string.Empty;
                string senderMail = string.Empty;
                if (!string.IsNullOrEmpty(mail.MailFrom))
                {
                    var mailAddresses = JsonConvert.DeserializeObject<List<MailAddress>>(mail.MailFrom);
                    if (mailAddresses != null && mailAddresses.Count > 0)
                    {
                        var mailAddress = mailAddresses[0];
                        if (!string.IsNullOrEmpty(mailAddress.Name))
                        {
                            senderName = mailAddress.Name;
                        }
                        if (!string.IsNullOrEmpty(mailAddress.Address))
                        {
                            senderMail = mailAddress.Address;
                        }
                    }
                }
                quoted.WriteLine($"From: {senderName}<span>&lt;<a href='mailto:{senderMail}'>{senderMail}</a>&gt;</span><br/>");
                quoted.WriteLine($"Date: {mail.DateTime?.ToString("f")}<br/>");
                quoted.WriteLine($"Subject: {mail.Subject}<br/><br/>");
                using (var reader = new StringReader(mail.Body))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        quoted.WriteLine(line);
                    }
                }

                bodyContent = quoted.ToString();
            }

            var body = new TextPart(TextFormat.Html)
            {
                Text = bodyContent
            };

            if (attachments != null && attachments.Count > 0)
            {
                var multipart = new Multipart("mixed");

                multipart.Add(body);
                foreach (var item in attachments)
                {
                    if (File.Exists(item.FilePath))
                    {
                        string mimeType = MimeTypeMap.GetMimeType(item.Extension);
                        var attachment = new MimePart(mimeType, item.Extension.Replace(".", string.Empty))
                        {
                            Content = new MimeContent(File.OpenRead(item.FilePath), ContentEncoding.Default),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                            ContentTransferEncoding = ContentEncoding.Base64,
                            FileName = item.OriginalFileName
                        };
                        multipart.Add(attachment);
                    }

                }
                // now set the multipart/mixed as the message body
                message.Body = multipart;
            }
            else
            {
                message.Body = body;
            }

            return message;
        }

        private static string getFromofMail(Mail mail)
        {
            string sender = string.Empty;
            if (!string.IsNullOrEmpty(mail.MailFrom))
            {
                var mailAddresses = JsonConvert.DeserializeObject<List<MailAddress>>(mail.MailFrom);
                if (mailAddresses != null && mailAddresses.Count > 0)
                {
                    var mailAddress = mailAddresses[0];
                    if (!string.IsNullOrEmpty(mailAddress.Name))
                    {
                        sender = mailAddress.Name;
                    }
                    else
                    {
                        sender = mailAddress.Address;
                    }
                }
            }
            return sender;
        }

        public static MimeMessage FetchMessageFromImapServer(string id, MailConfiguration mailConfigure)
        {
            try
            {
                using (var client = new ImapClient())
                {
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                    client.Connect(mailConfigure.Host, mailConfigure.Port, mailConfigure.UseSsl);
                    client.Authenticate(mailConfigure.UserName, mailConfigure.Password);
                    var inbox = client.Inbox;
                    inbox.Open(FolderAccess.ReadOnly);
                    var message = inbox.GetMessage(UniqueId.Parse(id.ToString()));

                    client.Disconnect(true);
                    return message;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static Mail ConstructMail(MimeMessage message, int mailboxId)
        {
            Mail mail = new Mail();
            mail.MailId = message.MessageId;
            mail.Subject = message.Subject;
            mail.MailFrom = JsonConvert.SerializeObject(ContructFromOrToAddress(message.From));
            mail.MailTo = JsonConvert.SerializeObject(ContructFromOrToAddress(message.To));
            mail.MailCc = JsonConvert.SerializeObject(ContructFromOrToAddress(message.Cc));
            mail.MailBcc = JsonConvert.SerializeObject(ContructFromOrToAddress(message.Bcc));

            mail.Body = message.HtmlBody;
            mail.DateTime = message.Date.DateTime;
            if (message.References != null && message.References.Count > 0)
            {
                mail.MailReferences = JsonConvert.SerializeObject(message.References);
                mail.FirstReferenceMailId = message.References[0];//first reference must be the first mail
            }
            else
            {
                mail.MailReferences = null;
                mail.FirstReferenceMailId = null;
            }
            mail.MailboxId = mailboxId;
            return mail;
        }

        public static void DeleteMail(MailConfiguration mailConfigure, List<string> messageIds)
        {
            try
            {
                using (var client = new ImapClient())
                {
                    // For demo-purposes, accept all SSL certificates (in case the server supports STARTTLS)
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                    client.Connect(mailConfigure.Host, mailConfigure.Port, mailConfigure.UseSsl);//for smtp 587

                    // Note: only needed if the SMTP server requires authentication
                    client.Authenticate(mailConfigure.UserName, mailConfigure.Password);

                    var inbox = client.Inbox;
                    inbox.Open(FolderAccess.ReadWrite);

                    var uids = new List<UniqueId>();
                    foreach (var item in messageIds)
                    {
                        var uid = inbox.Search(SearchQuery.HeaderContains("Message-Id", item));
                        if (uid != null && uid.Count > 0)
                        {
                            uids.AddRange(uid);
                        }
                    }
                    if (uids != null && uids.Count > 0)
                    {
                        inbox.AddFlags(uids, MessageFlags.Deleted, silent: true);
                    }

                    client.Disconnect(true);
                }
            }
            catch (Exception ex)
            {

            }

        }

        private static List<MailAddress> ContructFromOrToAddress(InternetAddressList internetAddresses)
        {
            List<MailAddress> mailAddresses = new List<MailAddress>();
            foreach (var item in internetAddresses)
            {
                var address = (MailboxAddress)item;
                MailAddress mailAddress = new MailAddress();
                mailAddress.Address = address.Address;
                mailAddress.Name = address.Name;
                mailAddresses.Add(mailAddress);
            }
            return mailAddresses;
        }

        public static string MakeSureFileName(string fileName)
        {
            foreach (char c in System.IO.Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c, '_');
            }
            return fileName;
        }


        private static Stream Base64ToImageStream(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            return ms;
        }
    }
}
