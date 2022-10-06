using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class EquipmentPaginationModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Agreement_Number { get; set; }
        public string Serial_Number { get; set; }
        public string Barcode { get; set; }
        public DateTime? Warrenty_Due { get; set; }
        public float? Refrigerant_Volume { get; set; }
        public DateTime? Install_Date { get; set; }
        public float? Hours_Per_Visit { get; set; }
        public string Building_Name { get; set; }
        public string Building_Zip { get; set; }
        public string Building_City { get; set; }
        public int? Building_Id { get; set; }
        public int? Customer_Id { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Phone { get; set; }
        public string Customer_Email { get; set; }
        public string Fabricate_Name { get; set; }
        public string Model_Name { get; set; }
        public string SharePoint_Id { get; set; }
        public string SharePoint_Link { get; set; }
        public int? Checklist_Id { get; set; }
        public DateTime? Last_Visit { get; set; }
        public DateTime? Next_Visit { get; set; }
        public string Machine { get; set; }
        public string Comment { get; set; }
        public string Refrigerant_Name { get; set; }
        public bool IsChecklistCreated { get; set; }
        public int Total { get; set; }
        public string Order_Project_Lead_Name { get; set; }
        public DateTime? FollowUp { get; set; }
    }
}
