using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CommonSettings
{
    public interface ICommonSettingService
    {
        Task<CommonSetting> Get();
    }
}
