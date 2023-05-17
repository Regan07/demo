using System;

namespace Avalia.Urdal.API.Models
{
    public class SensorsWrapper
    {
    }

    public class SensorCallbackPostModel
    {
        public string sensor_id { get; set; }
        public string sensor_name { get; set; }
        public DateTime timestamp { get; set; }
        public object data { get; set; }
    }

    public class SensorReadingData
    {
        public decimal battery { get; set; }
        public decimal temperature { get; set; }
    }
}
