using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CommonSettings
{
    public class CommonSettingService : ICommonSettingService
    {
        private readonly IDBRepository<CommonSetting> _commonSetting;
        public CommonSettingService(IDBRepository<CommonSetting> commonSetting)
        {
            _commonSetting = commonSetting;
        }

        public async Task<CommonSetting> Get()
        {
            var obj = await _commonSetting.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new CommonSetting();
            }
            if (string.IsNullOrEmpty(obj.Company_Day_Start_Time))
            {
                obj.Company_Day_Start_Time = "07:00";
            }
            if (string.IsNullOrEmpty(obj.Company_Day_End_Time))
            {
                obj.Company_Day_End_Time = "15:00";
            }
            if (obj.HasProjectModule == null)
            {
                obj.HasProjectModule = false;
            }
            return obj;
        }
    }
}
