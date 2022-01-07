namespace Avalia.Urdal.DTO
{
    public class NotificationsQueueEmailModel
    {
        public int Id { get; set; }
        public int rel_id { get; set; }
        public string notification_type { get; set; }
    }
    public class BankGuaranteeEmailData
    {
        public int Number { get; set; }
        public string ToEmailAddress { get; set; }
    }
}
