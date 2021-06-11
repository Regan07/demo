using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class EquipmentReportWrapper
    {
    }

    public class EquipmentOverAllReportFilter
    {
        public int Customer_Id { get; set; }
        public int Building_Id { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public bool? Show_Not_Planned { get; set; }
    }

    public class EquipmentOverAllReportResult
    {
        public Equipment Equipment { get; set; }
        public DateTime? Last_Service_Date { get; set; }
        public int OrderId { get; set; }
        public string Order_Name { get; set; }

        public string SharePoint_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string Participant { get; set; }
        public int? ProjectLead_Id { get; set; }
        public int? Status { get; set; }


        public string Building_Name { get; set; }
        public string Customer_Name { get; set; }
        public string Technicians { get; set; }
    }

    public class EquipmentOverAllReportShareModel : EquipmentOverAllReportFilter
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
    }
}
