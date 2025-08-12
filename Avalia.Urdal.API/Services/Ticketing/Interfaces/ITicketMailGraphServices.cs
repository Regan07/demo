using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;
using System.Collections.Generic;
using System.Threading.Tasks;
using Message = Microsoft.Graph.Message;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ITicketMailGraphServices
    {
        Task<List<Message>> GetMailConversation(OutlookTicketPayload _outlookTicketPayload, ILoggerManager logger);
        Task<Message> SendOutlookMail(int mailboxId, MailRequestModel _mailModule, List<string> filePath);// List<MailAttachmentModel> attachments);
        Task ReplyOutlookMail(ReplyMail mailReplyModel, List<string> attachments);
        Task ForwardOutlookMail(ReplyMail forwardMailModel, List<string> attachments);
        Task<IMessageAttachmentsCollectionPage> AddAttachmentsInfo(int mailboxId, string messageId);
        Task<DownloadAtachment> DownloadAttachments(int mailboxId, string messageId, string fileId, bool forInlineImage = false);
        Task<MailConfiguration> GetMailbox(int mailBoxId);
        Task<AttachmentInformations> SaveGraphImagesInWebRoot(ReplaceBodyContent model);
        Task<Message> GetMessageById(AttachmentRequestModel payload);
    }
}
