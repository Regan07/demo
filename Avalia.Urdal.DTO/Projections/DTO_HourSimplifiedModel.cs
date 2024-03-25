using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_HourSimplifiedModel : DTO_IdEntity
    {

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Amount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? To_Invoice { get; set; }
    }

    public class DTO_HourSimplifiedModelWithBreakHr : DTO_HourSimplifiedModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Break_Hr { get; set; }
    }

    public class DTO_HourSimplifiedModelWithDates : DTO_HourSimplifiedModel
    {
        public virtual DateTime? Start_Date { get; set; }
        public virtual DateTime? End_Date { get; set; }
    }

    public class DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId : DTO_HourSimplifiedModelWithDates
    {
        public virtual int? Order_Id { get; set; }
        public virtual int? Work_Id { get; set; }
        public virtual int? User_Id { get; set; }
    }

    public class DTO_HourSimplifiedModelWithDatesAndOrderAndWorkIdAndUserId : DTO_HourSimplifiedModelWithDates
    {
        public virtual int? Order_Id { get; set; }
        public virtual int? Work_Id { get; set; }
        public virtual int? User_Id { get; set; }
    }
}
