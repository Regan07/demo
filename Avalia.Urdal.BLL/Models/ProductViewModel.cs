using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ProductViewModel
    {
        public bool Is_Hour { get; set; }
        public bool Is_Product { get; set; }
        public bool Is_Akonto { get; set; }

        public int Id { get; set; }
        public int? Product_Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; }
        public DateTime? Date { get; set; }
        public string User { get; set; }
        public string Unit { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Amount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal To_Invoice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Cost { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Cost { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sale_Price { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Discount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DG { get; set; }
        public string Invoiced { get; set; }
        public int Invoice_Id { get; set; }
        public int? Order_Index { get; set; }
        public bool? Is_Excluded { get; set; }
    }

    public class ProductsOnBulkSave
    {
        public Product Product { get; set; }
        public ProductGroup ProductGroup { get; set; }
        public Customer Supplier { get; set; }
    }

    public class ProductWithWorkFlow : Product
    {
        public string ProductWorkflow_States { get; set; }
        public int? IsFavorite { get; set; }
    }

    public class ProductWithDefaultWarehouseAndLocationId : Product
    {
        public int DefaultWarehouseId { get; set; }
        public int DefaultLocationId { get; set; }
    }

    //public class ProductWithProdcutionOrders : DTO_ProductSimplifiedModelWithNameNumberAndWorkflow
    //{
    //    public string WorkFlow_Name { get; set; }
    //    public string Unit_Name { get; set; }
    //    public List<ProductionOrderWithSaleOrder> ProductionOrders { get; set; }
    //}

    public class WorkflowAndProductionOrdersInfo 
    {
        public int Workflow_Id { get; set; }
        public string WorkFlow_Name { get; set; }
        public List<ProductionOrderWithSaleOrder> ProductionOrders { get; set; }
    }


    public class ProductionOrderWithSaleOrder : DTO_ProductionOrderSimplifiedModelWithResponsibleAndParticipant
    {
        public string SaleOrder_Name { get; set; }
        public int? SaleOrder_Number { get; set; }
        //public List<ProductionItemSimplifiedWithWorkFlowId> Started_Products { get; set; }
        //public List<ProductionItemSimplifiedWithWorkFlowId> Not_Started_Products { get; set; }
        public int? Total_Products { get; set; }
        public int? Total_Completed_Products { get; set; }
    }

    public class ProductWithProdcutionOrders_FilterModel
    {
        public List<int> Workflow_Ids { get; set; }
    }

    public class ProductDefaultWarehouseLocationExport_FilterModel
    {
        public List<int> WarehouseIds { get; set; }
        public bool? ActiveOnly { get; set; }
        public bool? HavingNoWarehouseLocation_ProductsOnly { get; set; }
    }

    public class ProductDefaultWarehouseLocationReportViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public string WarehouseName { get; set; }
        public string LocationName { get; set; }
        public string UnitName { get; set; }
        public decimal? MinQty { get; set; }
        public decimal? OrderQty { get; set; }
        // public bool HavingDefaultWarehouseLocations { get; set; }
    }

    public class CurrencyWithRateSet : CurrencyList
    {
        public bool HasRate { get; set; }
        // public decimal? Rate { get; set; }
    }

    public class ShopifyVariantModel : ShopifyProductVariant
    {
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
    }
}
