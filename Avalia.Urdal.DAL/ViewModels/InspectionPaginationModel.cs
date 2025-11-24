using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class InspectionPaginationModel : Inspection
    {
        public string Equipment_Name { get; set; }
        public string InspectedBy_Name { get; set; }
        public string Customer_Name { get; set; }
        public string EquipmentFabricate_Name { get; set; }
        public string Equipment_Number { get; set; }
        public string Equipment_Serial_Number { get; set; }
        public string EquipmentModel_Name { get; set; }
        public string OrderName { get; set; }
        public int? OrderNumber { get; set; }
        public DateTime? OrderStartDate { get; set; }
        public int? Order_DepartmentId { get; set; }
        public string Order_DepartmentName { get; set; }
        public string TypeName { get; set; }
        public string WorkTypeName { get; set; }
        public int? Total { get; set; }
        //
        public DateTime? LastMailSentAt { get; set; }
        public int? LastMailSentBy { get; set; }
        public string LastMailSentByInitial { get; set; }
        public string LastMailSentStatus { get; set; }
        public string LastMailSentSmtp2GoMessage { get; set; }
    }

    public class InspectionSimplifiedPaginationModel 
    { 
        public int Id { get; set; }
        public virtual string ControlNumber { get; set; }
        public virtual string Status { get; set; }
        public string Equipment_Name { get; set; }
        public int? Equipment_Id { get; set; }
        public int? Total { get; set; }
    }

}
