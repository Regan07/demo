using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class ProductSimplifiedModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public int? UnitId { get; set; }
        public string Unit_Name { get; set; }
        public string Operation_Type { get; set; }
        public bool IsPackage { get; set; }
        public int Workflow_Id { get; set; }
        public bool IsActive { get; set; }
        public bool BatchRequired { get; set; }
    }

    public class DefectProductModel
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductionItemId { get; set; }
        public int ProductId { get; set; }
        public string Defect_Comments { get; set; }
        public bool Is_Defect_Product { get; set; }
    }

    public class StockProductSimplifiedModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public int? Unit_Id { get; set; }
        public string Unit_En_Name { get; set; }
        public string Unit_No_Name { get; set; }
        public decimal OnStock { get; set; }
        public int LocationId { get; set; }
        public string Operation_Type { get; set; }
        public bool Is_Product { get; set; }
    }

    public class RawMaterialStockModel
    {
        public string Number { get; set; }
        public string Name { get; set; }
        public int? Unit_Id { get; set; }
        public string Unit_En_Name { get; set; }
        public string Unit_No_Name { get; set; }
        public decimal On_Stock { get; set; }
        public string Operation_Type { get; set; }
        public int? ProductPackageGroup_Id { get; set; }
    }

    public class ProductListPageModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public decimal? Sale_Price { get; set; }
        public decimal? Cost_Price { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Thickness { get; set; }
        public bool? Status { get; set; }
        public string Operation_Type { get; set; }
        public string Supplier_Name { get; set; }
    }
}
