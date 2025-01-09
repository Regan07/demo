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
        public int AppointmentCustomerId { get; set; }
        public string AppointmentCustomerName { get; set; }
        public int AppointmentOrderId { get; set; }
        public string AppointmentOrderName { get; set; }
        public int AppointmentLeadId { get; set; }
        public string AppointmentLeadName { get; set; }
        public int AppointmentEmployeeId { get; set; }
        public string AppointmentEmployeeName { get; set; }
        public string EquipmentNumber { get; set; }
        public string EquipmentName { get; set; }
        public string TaskName { get; set; }


    }
}
