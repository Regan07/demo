using Avalia.Urdal.API.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaSignServices
    {
        Task<VismaSignDocumentViewModel> DocumentCreateWithAddInvitees(VismaSignDocument document, string filePath, List<VismaSignInvite> invites);
        Task<VismaSignOrganization> GetOrganization(VismaSignConfiguration model);
        Task<bool> RequestAccessToOrganization(VismaSignConfiguration model);
        Task<string> DocumentCreate(VismaSignDocument document);
        Task DocumentAddFile(string documentId, string filePath, string filename = null);
        Task<string> DocumentAddInvitations(string documentId, List<VismaSignInvite> invites);
        Task<VismaSignDocumentViewModel> DocumentGet(string documentId);
    }
}
