using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class LeadNotePaginationModel : Note
    {
        public string Title { get; set; }
        public int Total { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }
        public string CustomerName { get; set; }
        public string LeadName { get; set; }
        public string OrderName { get; set; }
        public string EmployeeName { get; set; }
        public string AppointmentName { get; set; }
    }
}
