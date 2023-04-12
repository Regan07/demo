using Avalia.Urdal.API.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaSignServices
    {
        Task<string> DocumentCreate(VismaSignDocument document);
        Task DocumentAddFile(string documentUri, string filePath, string filename = null);
        Task<string> DocumentAddInvitations(string documentUri, List<VismaSignInvite> invites);
        Task<VismaSignDocumentViewModel> DocumentGet(string documentUri);
        Task<string> DocumentSearch(string query);
    }
}
