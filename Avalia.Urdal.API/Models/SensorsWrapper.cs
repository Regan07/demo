using System;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models
{
    public class SensorsWrapper
    {
    }

    //public class SensorCallbackPostModel
    //{
    //    public string sensor_id { get; set; }
    //    public string sensor_name { get; set; }
    //    public DateTime timestamp { get; set; }
    //    public object data { get; set; }
    //}

    //public class SensorReadingData
    //{
    //    public decimal battery { get; set; }
    //    public decimal temperature { get; set; }
    //}

    public class SensorCallbackPostModel
    {
        public string version { get; set; }
        public string provider { get; set; }

        public SensorObjectModel sensor { get; set; }

        public SensorReadingData data { get; set; }

        public DateTime timestamp { get; set; }
    }

    public class SensorObjectModel
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class SensorReadingData
    {
        public SensorReadingDataValueAndUnit battery { get; set; }
        public SensorReadingDataValueAndUnit temperature { get; set; }
    }

    public class SensorReadingDataValueAndUnit
    {
        public string unit { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal value { get; set; }
    }
}
