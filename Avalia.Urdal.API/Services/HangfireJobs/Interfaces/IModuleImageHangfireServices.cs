using Avalia.Urdal.BLL.Models.Production;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IModuleImageHangfireServices
    {
        string CompressImage(string imagePath, string tenantDomain, bool forceRenamingOfFile = false);
        Task ProcessModuleImages(string dbName, string domain, int moduleId, int moduleImageId, bool readProps = true);
    }
}
