using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAzureBlobServices
    {
        Task<string> ReplaceBase64ImagesByBlobUrl(string htmlContent);
    }
}
