using Avalia.Urdal.API.Services;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class SensorDashboardWrapper
    {
    }

    public class SensorDashboardFilter
    {
        public DateTime Date { get; set; }
        public DateTime EndDate { get; set; }
        public int EquipmentId { get; set; }
    }

    public class SensorTemperatureAndBatterChartResultPerDay
    {
        public LineChart BatteryChart { get; set; }
        public LineChart TemperatureChart { get; set; }
    }
}
