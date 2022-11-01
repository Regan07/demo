using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderPaginationModel : Order
    {
        public string CustomerName { get; set; }
        public string ProjectLead_Name { get; set; }
        public string ResponsibleName { get; set; }
        public string Type { get; set; }
        public string Standard { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public string Participant_Name { get; set; }
        public string Buildings { get; set; }
        public bool IsActive { get; set; }

        public int Is_My_Order_Or_UnAssigned { get; set; }//1-myorder, 2-unassigned,
        public int? Total { get; set; }
        public int? NewSupplierInvoicesCount { get; set; }
    }

    public class OrderPaginationModelWithCompleted : OrderPaginationModel
    {
        public bool? IsCompleted { get; set; }
    }
}
