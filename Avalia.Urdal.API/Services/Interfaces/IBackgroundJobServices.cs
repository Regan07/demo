using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBackgroundJobServices
    {
        Task<BackgroundJob> AddNewJob(BackgroundJobDetailModel payload);
    }
}
