using System;

namespace Avalia.Urdal.DTO
{
    public class NotificationsQueueEmailModel
    {
        public int Id { get; set; }
        public int rel_id { get; set; }
        public string notification_type { get; set; }
    }
    public class EmailDataBase
    {
        public string FullName { get; set; }
        public string ToEmailAddress { get; set; }
    }
    public class BankGuaranteeEmailData: EmailDataBase
    {
        public int Number { get; set; }
      
    }
    public class ToDoEmailData: EmailDataBase
    {
        public string TaskStatus { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
    }
    public class Expertise_EmailDataBase: EmailDataBase
    {
        public string Title { get; set; }
        public DateTime Expires { get; set; }
    }
}
