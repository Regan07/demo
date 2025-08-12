using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ITicketMailServices
    {
        Task<List<MailModel>> GetMailWithReferencesMail(string id);
        Task<MailAttachment> GetAttachment(int id);

        Task<List<MailAttachmentModel>> GetAllAttachments(string mailId);

        Task<List<Mail>> GetAllMails(string mailId);
        Task MergeTicket(string parentMailId, List<string> childMailIds);

        Task<MergedMail> GetMergedMail(string mailId);

        Task<List<MailAttachmentModel>> GetMailAttachmentsWithPhysicalPath(List<int> attachmentIds);
        Task<ModuleImageProperties> UploadInlineTicketImageToBlob(string filePath);
    }
}
