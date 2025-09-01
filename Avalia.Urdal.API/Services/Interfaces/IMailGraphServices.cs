using Avalia.Urdal.BLL.Models;
using Microsoft.Graph;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IMailGraphServices
    {
        Task<System.Collections.Generic.List<Message>> GetMailConversation(string mailboxUserName, string conversationId);
        Task<Microsoft.Graph.Message> SendOutlookMail(string mailboxUserName, string FromEmailAddress, string FromEmailName, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments);
        Task ReplyOutlookMail(string mailboxUserName, string mailId, string FromEmailAddress, string FromEmailName, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments);

        Task<Message> GetMessageById(string mailboxUserName, string messageId);
        Task<BLL.Models.Ticketing.AttachmentInformations> SaveGraphImagesInWebRoot(string mailboxUserName, BLL.Models.Ticketing.ReplaceBodyContent model);
        Task<IMessageAttachmentsCollectionPage> AddAttachmentsInfo(string mailboxUserName, string messageId);
        Task<BLL.Models.Ticketing.DownloadAtachment> DownloadAttachments(string mailboxUserName, string messageId, string fileId, bool forInlineImage = false);
        

    }
}
