using Avalia.Urdal.API.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaSignServices
    {
        Task<List<VismaSignOrganization>> GetOrganizations(string businessId);
        Task<string> DocumentCreate(VismaSignDocument document);
        Task DocumentAddFile(string documentId, string filePath, string filename = null);
        Task<string> DocumentAddInvitations(string documentId, List<VismaSignInvite> invites);
        Task<VismaSignDocumentViewModel> DocumentGet(string documentId);
        Task<string> DocumentSearch(string query);
    }
}
