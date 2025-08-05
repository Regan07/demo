using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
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
        public DTO_EquipmentSimplifiedModelWithBarcodeAndMachine Equipment { get; set; }
        public DateTime? Last_Service_Date { get; set; }
        public int OrderId { get; set; }
        public string Order_Name { get; set; }
        public int? Order_Number { get; set; }

        // public string SharePoint_Id { get; set; }
        // public int? Responsible_Id { get; set; }
        // public string Participant { get; set; }
        // public int? ProjectLead_Id { get; set; }
        //public int? Status { get; set; }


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

    public class EquipmentSerialReportFilter
    {
        public List<int> Fabricates { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }

    public class EquipmentStatusReportFilter
    {
        public int OrderId { get; set; }
    }

    public class EquipmentStatusReportShareModel : EquipmentStatusReportFilter
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
    }

    public class EquipmentSerialNumberReportShareModel : EquipmentSerialReportFilter
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
    }

    public class EquipmentSerialReportResult
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }
        public string SerialNumber { get; set; }
        public int? Year { get; set; }
        public string Number { get; set; }
        public string Machine { get; set; }
        public string CustomerName { get; set; }
        public string FabricateName { get; set; }
        public DateTime? Install_Date { get; set; }
    }

    public class EquipmentStatusReportFinalResult
    {
        public IEnumerable<EquipmentStatusReportResult> Items { get; set; }
        public OrderDetailViewModel Order { get; set; }
    }

    public class EquipmentStatusReportResult
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public int? Year { get; set; }
        public int? FabricateId { get; set; }
        public string FabricateName { get; set; }
        public int? TypeId { get; set; }
        public string TypeName { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? ModelId { get; set; }
        public string ModelName { get; set; }
        public string Location { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
    }

    public class OrderRentalEquipmentReportFilter
    {
        public List<int> TypeIds { get; set; }
        public List<int> EquipmentIds { get; set; }
        public List<int> OrderIds { get; set; }
        public List<int> CustomerIds { get; set; }
        public DateTime RentFrom { get; set; }
        public DateTime RentTill { get; set; }
    }

    public class EquipmentWithLastInspectionReportFilter
    {
        public List<int> EquipmentAreaIds { get; set; }
        public List<int> CustomerIds { get; set; }
        public List<int> InspectorIds { get; set; }
        public DateTime? NextInspectionFromDate { get; set; }
        public DateTime? NextInspectionTillDate { get; set; }
    }
}
