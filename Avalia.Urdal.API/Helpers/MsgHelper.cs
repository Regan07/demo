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

                    var result = new MsgFileInfo
                    {
                        Attachments = new List<string>(),
                        Subject = message.Subject,
                        SenderEmail = message.Sender?.Email,
                        SenderName = message.Sender?.DisplayName,
                        To = message.GetEmailRecipients(RecipientType.To, false, false)
                                   .Split(",").Where(x => !string.IsNullOrEmpty(x)).ToList(),
                        Cc = message.GetEmailRecipients(RecipientType.Cc, false, false)
                                   .Split(",").Where(x => !string.IsNullOrEmpty(x)).ToList(),
                        Bcc = message.GetEmailRecipients(RecipientType.Bcc, false, false)
                                   .Split(",").Where(x => !string.IsNullOrEmpty(x)).ToList()
                    };

                    string bodyHtml = !string.IsNullOrWhiteSpace(message.BodyHtml)
                        ? message.BodyHtml
                        : message.BodyText;

                    // Handle attachments (including inline images)
                    if (message.Attachments != null && message.Attachments.Any())
                    {
                        foreach (var attachment in message.Attachments)
                        {
                            bool isLineAttachment = false;

                            if (attachment is Storage.Attachment msgAttachmentFile 
                                    && !string.IsNullOrEmpty(msgAttachmentFile.ContentId)
                                    && msgAttachmentFile.IsInline && msgAttachmentFile.Data != null)
                            {
                                // Only process inline images (not normal docs/pdfs)
                                var bytes = msgAttachmentFile.Data;
                                var base64 = Convert.ToBase64String(bytes);

                                // Guess MIME type from filename if not available
                                string mime = "application/octet-stream";
                                if (!string.IsNullOrEmpty(msgAttachmentFile.FileName))
                                {
                                    var ext = Path.GetExtension(msgAttachmentFile.FileName).ToLower();
                                    mime = ext switch
                                    {
                                        ".jpg" or ".jpeg" => "image/jpeg",
                                        ".png" => "image/png",
                                        ".gif" => "image/gif",
                                        ".bmp" => "image/bmp",
                                        ".tiff" or ".tif" => "image/tiff",
                                        ".webp" => "image/webp",
                                        ".svg" => "image/svg+xml",
                                        _ => "application/octet-stream"
                                    };
                                }

                                isLineAttachment = true;

                                // Replace cid reference in body HTML
                                bodyHtml = bodyHtml.Replace($"cid:{msgAttachmentFile.ContentId}", $"data:{mime};base64,{base64}");
                            }

                            if (!isLineAttachment)
                            {
                                var attachmentCloned = JsonConvert.DeserializeObject<MsgFileAttachments>(JsonConvert.SerializeObject(attachment));
                                result.Attachments.Add(attachmentCloned.FileName);
                            }
                        }
                    }

                    result.Body = bodyHtml;
                    return result;
                }
            }
            catch
            {
            }

            return null;
        }


    }
}
