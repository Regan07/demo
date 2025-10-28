namespace Avalia.Urdal.BLL.Models
{
    public class TimerCheckRequest
    {
        public int ModuleId { get; set; }
        public int RecordId { get; set; }
        public int UserId { get; set; }
        public bool? StoppedBySystem { get; set; }
        public int? WorkTypeId { get; set; }
    }

    public class TimerWithDateTimeNow : DAL.Models.Timer
    {
        public DateTime? DateTimeNow { get; set; }
    }
}
