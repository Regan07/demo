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
        public DateTime? Estimated_Date { get; set; }
        public DateTime? Confirmed_Date { get; set; }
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
        public DateTime? DeliveryDate { get; set; }
        public int Total { get; set; }
        public string SalesReference { get; set; }
        public string Sharepoint_Id { get; set; }
        public int DeliverTo { get; set; }
        public string DeliverTo_Name { get; set; }
        public int DeliveryAddress { get; set; }
        public string Customer_Address { get; set; }
        public string Customer_Address2 { get; set; }
        public string Customer_City { get; set; }
        public string Customer_Country { get; set; }
        public string Customer_Postcode { get; set; }
        public string SupplierContactName { get; set; }
        public int FacilityAddress { get; set; }
        public string FacilityAddress_ShortName { get; set; }
        public string FacilityAddress_Address { get; set; }
        public string FacilityAddress_Zip { get; set; }
        public string FacilityAddress_City { get; set; }

        public int? FacilityBuildingAddress { get; set; }
        public string FacilityBuildingAddress_Address { get; set; }
        public string FacilityBuildingAddress_Address2 { get; set; }
        public string FacilityBuildingAddress_City { get; set; }
        public string FacilityBuildingAddress_Country { get; set; }
        public string FacilityBuildingAddress_Postcode { get; set; }
    }
}
