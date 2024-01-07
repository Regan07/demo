using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class LeaveList
    {
        public int Id { get; set; }
        public string State { get; set; }
        public DateTime Start_Date { get; set; }
        public DateTime End_Date { get; set; }
        public string FullName { get; set; }
        public string AbsenceType { get; set; }
        public int total_days { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Amount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Break_Hr { get; set; }

    }
}
