using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class OrderPaginationModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Number { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string ProjectLead_Name { get; set; }
        public int? ProjectLead_Id { get; set; }
        public string ResponsibleName { get; set; }
        public int Responsible_Id { get; set; }
        public string SharePoint_Id { get; set; }
        public DateTime? StartDate { get; set; }
        public int? Type_Id { get; set; }
        public string Type { get; set; }
        public string Standard { get; set; }
        public int? Status { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public string Participant { get; set; }
        public string Participant_Name { get; set; }
        public string Heading { get; set; }
        public string Description { get; set; }
        public string Tasks_Performed { get; set; }
        public string Buildings { get; set; }
        public bool IsActive { get; set; }

        public int Is_My_Order_Or_UnAssigned { get; set; }//1-myorder, 2-unassigned,
        public int? Total { get; set; }
        public int? NewSupplierInvoicesCount { get; set; }
        public int? Project_Id { get; set; }
    }

    public class OrderPaginationModelWithCompleted : OrderPaginationModel
    {
        public bool? IsCompleted { get; set; }
    }
}
