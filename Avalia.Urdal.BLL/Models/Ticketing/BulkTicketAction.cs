using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class BulkTicketAction
    {
        public List<int> Ids { get; set; }
        public object Value { get; set; }
    }

    public class BulkTicketUpdate
    {
        public List<int> Ids { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
    }

    public class BulkTicketDelete : BulkTicketAction
    {
        public bool Delete_Mails { get; set; }
    }

    public class SpecificField
    {
        public int Id { get; set; }
        public int Tab_Order { get; set; }
    }
    public class BulkSaveTicketCustomFields
    {
        public List<TicketCustomField> Items { get; set; }
    }
}
