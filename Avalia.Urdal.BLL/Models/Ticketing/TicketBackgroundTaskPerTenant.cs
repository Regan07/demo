using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class TicketBackgroundTaskPerTenant
    {
        public string Domain { get; set; }
        public bool TaskStarted { get; set; }
    }
}
