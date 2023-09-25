using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Models
{
    public class MailContentGetModel
    {
        public int RecordId { get; set; }
        public int Module { get; set; }
        public string Action { get; set; }
    }

    public class DefaultMailContentViewModel : DefaultMailContent
    {
        public string PlaceHoldersReplacedContent { get; set; }
    }

}
