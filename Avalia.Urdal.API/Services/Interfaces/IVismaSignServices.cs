using Avalia.Urdal.BLL.Models;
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
        Task<VismaSignDocumentViewModel> DocumentGet(string documentId);

        Task<string> DownloadDocument(string documentId, string tenantDomain);
    }
}
