using Avalia.Urdal.API.Models.CoBuilder;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CoBuilder
{
    public interface ICoBuilderService
    {
        Task<bool> SyncDocumentFromCoBuilder(string productNo, string parentId);
        Task<CoBuilderProductDocResponse> GetProductDocuments(string productId);
        Task<CoBuilderLoginResponse> GetToken();
    }
}
