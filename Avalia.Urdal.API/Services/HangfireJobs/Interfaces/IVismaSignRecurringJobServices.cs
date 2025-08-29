using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IVismaSignRecurringJobServices
    {
        Task UploadAllSignedDocumentToDms();

        Task UploadSignedDocumentsToDMS(IEnumerable<VismaSignTrack> signTracks, Tenant tenant, string dbName = "");
    }
}