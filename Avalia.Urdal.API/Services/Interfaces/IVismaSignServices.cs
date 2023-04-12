using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaSignServices
    {
        Task<string> DocumentCreate(string body);
        Task DocumentAddFile(string documentUri, byte[] fileContent, string filename = null);
        Task<string> DocumentAddInvitations(string documentUri, string body);
        Task<string> DocumentSearch(string query);
        Task<string> DocumentGet(string documentUri);
    }
}
