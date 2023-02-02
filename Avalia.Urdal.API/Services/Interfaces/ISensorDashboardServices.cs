using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISensorDashboardServices
    {
        Task<SensorTemperatureAndBatterChartResultPerDay> GetSensorTemparatureAndBatteryChartPerDay(SensorDashboardFilter filter);
        Task<LineChart> GetSensorTemparatureAndBatteryChartPerDayAndPerEquipment(SensorDashboardFilter filter);
    }
}
