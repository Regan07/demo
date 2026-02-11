using Avalia.Urdal.DAL.Models;
using System;
using System.Net.Mail;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class CustomQueryWrapper
    {
    }

    public class CustomQuery_CustomerWithAddress 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Custom_Number { get; set; }
        public string CustomerAddress_Address1 { get; set; }
    }

    public class CustomQuery_ExpenseWithPlacholders : Expense
    {
        public string ExpensePaymentType_Name { get; set; }
        public string Project_Name { get; set; }
        public string Project_Number { get; set; }
        public string Order_Name { get; set; }
        public string Order_Number { get; set; }
    }

    public class CustomQuery_EquipmentWithPlacholders : Equipment
    {
        public string FabricateName { get; set; }
        public string ModelName { get; set; }
    }

    public class CustomQuery_InspectionWithPlacholders : Inspection
    {
        public string InspectedbyName { get; set; }
        public string CustomerName { get; set; }
        public string EquipmentNumber { get; set; }
        public string EquipmentName { get; set; }
        public string EquipmentSerialNumber { get; set; }
        public string EquipmentLocation { get; set; }
        public string EquipmentBuildingShortName { get; set; }
        public string EquipmentBuildingAddress { get; set; }
        public string EquipmentCustomerName { get; set; }
        public string StatusText { get; set; }

        //
        public string ControlTypeName { get; set; }
        public string WorkTypeName { get; set; }
        public string WorkTypeValue { get; set; }
    }

    public class CustomQuery_OrderWithContactInfo
    {
        public int Id { get; set; }
        public int? Number { get; set; }
        public string Contact_LastName { get; set; }
        public string Contact_FirstName { get; set; }
    }

    public class CustomQuery_SpecificInspectionWithPlacholders
    {
        public string Inspection_ControlNumber { get; set; }
        public DateTime? Inspection_Date { get; set; }
        public string Inspection_Status { get; set; }
        public string Inspection_StatusText { get; set; }
        public DateTime? Inspection_NextVisitDate { get; set; }
        public string Inspection_InspectedbyName { get; set; }
        public string Inspection_ContactName { get; set; }
        public string Inspection_ControlTypeName { get; set; }
        public string Inspection_WorkTypeName { get; set; }
        public string Inspection_WorkTypeValue { get; set; }
    }
}
