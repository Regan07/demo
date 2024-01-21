using Avalia.Urdal.BLL.Models.Production;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IModuleImageHangfireServices
    {
        Task ProcessModuleImages(string dbName, string domain, int moduleId, int moduleImageId, bool readProps = true);
    }
}
