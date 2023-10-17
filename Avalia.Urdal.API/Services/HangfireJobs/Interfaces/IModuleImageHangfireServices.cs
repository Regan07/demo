using Avalia.Urdal.API.Models.Production;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IModuleImageHangfireServices
    {
        Task ProcessModuleImages(string dbName, string domain, string imagePath, int moduleId, int moduleImageId, bool readProps = true);
    }
}
