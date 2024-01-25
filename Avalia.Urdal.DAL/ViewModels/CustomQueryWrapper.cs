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
}
