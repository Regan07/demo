using Avalia.Urdal.BLL.Models;
using MsgReader.Outlook;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Avalia.Urdal.API.Helpers
{
    public class MsgHelper
    {

        public static MsgFileInfo ConvertMsgToHtml(string msgFilePath)
        {
            try
            {
                var fileExtenstion = Path.GetExtension(msgFilePath);

                if (fileExtenstion == ".eml")
                {
                    var fileInfo = new FileInfo(msgFilePath);

                    var eml = MsgReader.Mime.Message.Load(fileInfo);

                    var result = new MsgFileInfo() { 
                        To = new List<string>(),
                        Cc = new List<string>(),
                        Bcc = new List<string>(),
                        Attachments = new List<string>()
                    };

                    if (eml.Headers != null)
                    {
                        if (eml.Headers.From != null)
                        {
                            result.SenderEmail = eml.Headers.From.Address;
                            result.SenderName = eml.Headers.From.DisplayName;
                        }

                        if (eml.Headers.To != null)
                        {
                            foreach (var recipient in eml.Headers.To)
                            {
                                result.To.Add(recipient.Address);
                            }
                        }

                        if (eml.Headers.Cc != null)
                        {
                            foreach (var recipient in eml.Headers.Cc)
                            {
                                result.Cc.Add(recipient.Address);
                            }
                        }

                        if (eml.Headers.Bcc != null)
                        {
                            foreach (var recipient in eml.Headers.Bcc)
                            {
                                result.Bcc.Add(recipient.Address);
                            }
                        }
                    }

                    var subject = eml.Headers.Subject;

                    if (eml.HtmlBody != null)
                    {
                        result.Body = Encoding.UTF8.GetString(eml.HtmlBody.Body);
                    }
                    else if (eml.TextBody != null)
                    {
                        result.Body = Encoding.UTF8.GetString(eml.TextBody.Body);
                    }

                    if (eml.Attachments != null && eml.Attachments.Any())
                    {
                        foreach(var attachment in eml.Attachments)
                        {
                            result.Attachments.Add(attachment.FileName);
                        }
                    }

                    return result;


                }
                else if (fileExtenstion == ".msg")
                {
                    var message = new Storage.Message(msgFilePath);

                    var result = new MsgFileInfo();
                    result.Attachments = new List<string>();
                    result.Subject = message.Subject;
                    result.SenderEmail = message.Sender.Email;
                    result.SenderName = message.Sender.DisplayName;
                    result.To = message.GetEmailRecipients(RecipientType.To, false, false).Split(",").ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
                    result.Cc = message.GetEmailRecipients(RecipientType.Cc, false, false).Split(",").ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
                    result.Bcc = message.GetEmailRecipients(RecipientType.Bcc, false, false).Split(",").ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();

                    if (message.Attachments != null && message.Attachments.Any())
                    {
                        var attachments = JsonConvert.DeserializeObject<List<MsgFileAttachments>>(JsonConvert.SerializeObject(message.Attachments));

                        foreach (var attachment in attachments)
                        {
                            result.Attachments.Add(attachment.FileName);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(message.BodyHtml))
                    {
                        result.Body = message.BodyHtml;
                    }
                    else
                    {
                        result.Body = message.BodyText; // Fallback to plain text body

                    }

                    return result;
                }
            } catch
            {
            }

            return null;
        }


    }
}
