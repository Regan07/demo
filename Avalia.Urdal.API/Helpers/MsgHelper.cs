using Avalia.Urdal.API.Models;
using MsgReader.Outlook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static MsgReader.Outlook.Storage;

namespace Avalia.Urdal.API.Helpers
{
    public class MsgHelper
    {

        public static MsgFileInfo ConvertMsgToHtml(string msgFilePath)
        {
            try
            { 
                var message = new Message(msgFilePath);

                var result = new MsgFileInfo();
                result.Subject = message.Subject;
                result.SenderEmail = message.Sender.Email;
                result.SenderName = message.Sender.DisplayName;
                result.To = message.GetEmailRecipients(RecipientType.To, false, false).Split(",").ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
                result.Cc = message.GetEmailRecipients(RecipientType.Cc, false, false).Split(",").ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();
                result.Bcc = message.GetEmailRecipients(RecipientType.Bcc, false, false).Split(",").ToList().Where(x => !string.IsNullOrEmpty(x)).ToList();

                if (!string.IsNullOrWhiteSpace(message.BodyHtml))
                {
                    result.Body = message.BodyHtml;
                }
                else
                {
                    result.Body = message.BodyText; // Fallback to plain text body

                }

                return result;

            } catch
            {
            }

            return null;
        }


    }
}
