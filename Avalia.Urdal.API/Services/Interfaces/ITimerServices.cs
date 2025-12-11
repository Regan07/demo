using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITimerServices
    {
        Task<Timer> ToggleTimer(int moduleId, int recordId, int userId, bool stoppedBySystem, int? workTypeId = null);
        Task<Timer> HaveActiveTimer(int userId);
        Task<bool> LogHours(IDBRepository<TimeRange> timeRangeRepository, IDBRepository<Hour> hourRepository, Timer timer, bool stoppedBySystem, int? workTypeId = null);
    }
}   
