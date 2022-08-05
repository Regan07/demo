using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class WarehouseOrderPaginationModel
    {
        public int Id { get; set; }

        public string Number { get; set; }

        public string Type { get; set; }

        public DateTime OrderDate { get; set; }

        public string Supplier_Name { get; set; }
        public string Supplier_Email { get; set; }
        public string Supplier_Language { get; set; }
        public string Supplier_Address { get; set; }
        public string Supplier_Address2 { get; set; }
        public string Supplier_PostCode { get; set; }
        public string Supplier_City { get; set; }
        public string Supplier_Country { get; set; }

        public int WarehouseId { get; set; }
        public int DestinationWarehouseId { get; set; }
        public string Warehouse_Name { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public string Comments { get; set; }

        public string Responsible { get; set; }

        public DateTime? EstimatedDate { get; set; }

        public DateTime? DeliveryDate { get; set; }
        public int Total { get; set; }
    }
}
