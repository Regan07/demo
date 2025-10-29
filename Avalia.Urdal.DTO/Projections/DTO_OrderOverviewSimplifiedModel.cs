using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_OrderOverviewSimplifiedModel : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int Entry_Type { get; set; }
        public virtual int Entry_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Net_Price { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVat : DTO_OrderOverviewSimplifiedModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Sum_Ex_Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Cost { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatWithRentalId : DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVat
    {
        public virtual int? EquipmentRentalId { get; set; }
        public virtual int? EquipmentRentalProductId { get; set; }
        public virtual DateTime? Created_On { get; set; }
        public virtual bool? Is_Excluded { get; set; }
        public virtual bool? Is_Excluded_From_Invoice { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithModifiedOn : DTO_IdEntity
    {
        public virtual DateTime? Modified_On { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithUnit : DTO_IdEntity
    {
        public virtual string Number { get; set; }
        public virtual string Description { get; set; }
        public virtual int? Product_Id { get; set; }
        public virtual int? Unit_Id { get; set; }
        public virtual bool? IsPackage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelForStockListPage : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }
        public virtual int? Product_Id { get; set; }
        public virtual int? WarehouseId { get; set; }
        public virtual int? LocationId { get; set; }
        public virtual string BatchNumber { get; set; }
        public virtual int? SupplierOrderItemIdRef { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? PackedQty { get; set; }
    }

    //public class DTO_OrderOverviewSimplifiedModelWithNecessaryFields : DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVat
    //{
    //    public virtual string Number { get; set; }
    //    public virtual string Description { get; set; }
    //    public virtual int? Product_Id { get; set; }
    //    public virtual int? Unit_Id { get; set; }
    //    public virtual int? WarehouseId { get; set; }
    //    public virtual int? LocationId { get; set; }
    //    public virtual int? SupplierId { get; set; }
    //}

    public class DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatAndCreatedOn : DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVat
    {
        public virtual DateTime? Created_On { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelForOrderReport : DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatAndCreatedOn
    {
        public virtual int? Product_Id { get; set; }
        public virtual int? Invoice_Id { get; set; }
        public virtual bool? IsPackedAndStockAdjusted { get; set; }

        public virtual int? Parent_Row { get; set; }
        public virtual bool? IsPackage { get; set; }
        public virtual bool? Is_Parent_Row { get; set; }
        public virtual bool? IsFixedPriceRow { get; set; }
        public virtual int? PackageId { get; set; }

        public virtual bool? Is_Excluded { get; set; }
        public virtual bool? Is_Excluded_From_Invoice { get; set; }
        public virtual int? MainPackageId { get; set; }

        public virtual int? Invoice_Item_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? KickBack { get; set; }

    }


    public class DTO_OrderOverviewSimplifiedModelForRentalEquipment : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int? Invoice_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Sum_Ex_Vat { get; set; }
        public virtual decimal? Price { get; set; }
        public virtual int? EquipmentRentalId { get; set; }
        public virtual int? EquipmentRentalProductId { get; set; }

        public virtual bool? Is_Excluded { get; set; }
        public virtual bool? Is_Excluded_From_Invoice { get; set; }
        public virtual int? PackageId { get; set; }
        public virtual int? MainPackageId { get; set; }
        public virtual int? Product_Id { get; set; }
        public virtual string? BatchNumber { get; set; }
        public virtual int? WarehouseId { get; set; }
        public virtual int? LocationId { get; set; }
        public virtual int? Parent_Row { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithBackOrderModel : DTO_OrderOverviewSimplifiedModel
    {
        public virtual int? Product_Id { get; set; }
        public virtual int? SupplierId { get; set; }
        public virtual bool? IsSupplierOrderCreatedByBackOrder { get; set; }
        public virtual int? Invoice_Id { get; set; }
        public virtual bool? IsPackedAndStockAdjusted { get; set; }
        public virtual int? SupplierOrderItemIdRef { get; set; }
        public virtual DateTime? Created_On { get; set; }
        public virtual int? Unit_Id { get; set; }
        public virtual string Number { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelForLowStock : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int? Product_Id { get; set; }
        public virtual int? Invoice_Id { get; set; }
        public virtual bool? IsPackedAndStockAdjusted { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }
    }

    public class DTO_OrderOverviewForWarehouseProductUsage : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int? Product_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }
        public virtual int? Invoice_Id { get; set; }
        public virtual DateTime? Created_On { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Net_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Base_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? DB { get; set; }

        public virtual int? Unit_Id { get; set; }
    }

    public class DTO_OrderOverviewForProductUsage : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int? Product_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }
        public virtual int? Order_Index { get; set; }
        public virtual int? Invoice_Id { get; set; }
        public virtual DateTime? Created_On { get; set; }
        public virtual string Number { get; set; }
        public virtual string Description { get; set; }
        public virtual int? Created_By { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Net_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Base_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? DB { get; set; }
    }
}
