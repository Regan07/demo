using System.Collections.Generic;
using Avalia.Urdal.DAL.Models;


namespace Avalia.Urdal.BLL.Models
{
    public class NotificationTemplateViewModel 
    {
        public List<string> Placeholders { get; set; }
        public NotificationTemplate NotificationTemplate { get; set; }
    }
}
