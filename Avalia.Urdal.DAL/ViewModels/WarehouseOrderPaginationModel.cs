using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class WarehouseOrderPaginationModel : WarehouseOrder
    {
        public string Supplier_Name { get; set; }
        public string Supplier_Email { get; set; }
        public string Responsible_Name { get; set; }
        public string TypeName { get; set; }
        public string Supplier_Language { get; set; }
        public string Supplier_Address { get; set; }
        public string Supplier_Address2 { get; set; }
        public string Supplier_PostCode { get; set; }
        public string Supplier_City { get; set; }
        public string Supplier_Country { get; set; }
        public string Warehouse_Name { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Sharepoint_Id { get; set; }
        public string DeliverTo_Name { get; set; }
        public string Customer_Address { get; set; }
        public string Customer_Address2 { get; set; }
        public string Customer_City { get; set; }
        public string Customer_Country { get; set; }
        public string Customer_Postcode { get; set; }
        public string SupplierContactName { get; set; }
        public string FacilityAddress_ShortName { get; set; }
        public string FacilityAddress_Address { get; set; }
        public string FacilityAddress_Zip { get; set; }
        public string FacilityAddress_City { get; set; }

        public string FacilityBuildingAddress_Address { get; set; }
        public string FacilityBuildingAddress_Address2 { get; set; }
        public string FacilityBuildingAddress_City { get; set; }
        public string FacilityBuildingAddress_Country { get; set; }
        public string FacilityBuildingAddress_Postcode { get; set; }
        public int Total { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? WarehouseOrderTotalSum { get; set; }
        public string SegmentName { get; set; }
        public string Order_CustomerName { get; set; }
    }
}
