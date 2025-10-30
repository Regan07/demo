using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductSimplifiedModel : DTO_IdEntity
    {
        public virtual string Number { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithVismaBusinessId : DTO_ProductSimplifiedModel
    {
        public virtual string VismaBusiness_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithName : DTO_ProductSimplifiedModel
    {
        public virtual string Name { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithNameAndIsActive : DTO_ProductSimplifiedModelWithName
    {
        public virtual bool? IsActive { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithNameAndGroupId : DTO_ProductSimplifiedModelWithName
    {
        public virtual int? Group_Id { get; set; }
        public virtual bool? StockItem { get; set; }
        public virtual int? UnitId { get; set; }
    }
    public class DTO_ProductSimplifiedModelWithNameAndGroupAndPcKasseId : DTO_ProductSimplifiedModelWithNameAndGroupId
    {
        public virtual int? PcKasse_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithType : DTO_ProductSimplifiedModel
    {
        public virtual string Type { get; set; }
        public virtual bool? StockItem { get; set; }
    }
    public class DTO_ProductSimplifiedModelWithAvailable : DTO_ProductSimplifiedModel
    {
        public virtual string Type { get; set; }
        public virtual decimal? Available { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithTypeId : DTO_ProductSimplifiedModel
    {
        public virtual int? TypeId { get; set; }
        public virtual string Type { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithNameAndOpencartId : DTO_ProductSimplifiedModelWithName
    {
        public virtual int? Opencart_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithShopboxAndOpencartId : DTO_ProductSimplifiedModel
    {
        public virtual int? Shopbox_Id { get; set; }
        public virtual int? Opencart_Id { get; set; }
        public virtual bool? SyncToShopbox { get; set; }
        public virtual bool? SyncToOpencart { get; set; }   
    }

    public class DTO_ProductSimplifiedModelWithMinStock : DTO_ProductSimplifiedModelWithName
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? MinStock { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithMinStockAndBatchRequired : DTO_ProductSimplifiedModelWithMinStock
    {
        public virtual bool BatchRequired { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithUnitIdAndGroupId : DTO_ProductSimplifiedModelWithWorkflowId
    {
        public virtual int? UnitId { get;set; }
        public virtual int? Group_Id { get; set; }
        public virtual string Barcode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? CostPrice { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithWorkflowId : DTO_ProductSimplifiedModelWithMinStockAndBatchRequired
    {
        public virtual int? Workflow_Id { get; set; }
    }
    public class DTO_ProductSimplifiedModelWithWorkflowAndIsPackage : DTO_ProductSimplifiedModelWithWorkflowId
    {
        public virtual int? UnitId { get; set; }
        public virtual bool IsPackage { get; set; }
        public virtual string Barcode { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithBarcode : DTO_ProductSimplifiedModelWithMinStockAndBatchRequired
    {
        public virtual string Barcode { get; set; }
    }

    public class DTO_ProductSimplifiedModeForOrderPWA : DTO_ProductSimplifiedModelWithBarcode
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? SalesPrice { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? CostPrice { get; set; }
        public virtual int? Workflow_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Available { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithPriceAndVat : DTO_ProductSimplifiedModelWithName
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? SalesPrice { get; set; }
        public virtual int? VATId { get; set; }
        public virtual bool BatchRequired { get; set; }
        public virtual bool IsPackage { get; set; }

        public virtual bool? StockItem { get; set; }
        public virtual int? Workflow_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithPriceAndGroup : DTO_ProductSimplifiedModelWithPriceAndVat
    {
        public virtual int? Group_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelForNestedPackage : DTO_ProductSimplifiedModelWithPriceAndGroup
    {
        public virtual int? EarningGroupId { get; set; }
        public virtual bool? Equipment { get; set; }
        public virtual bool? SetNoDiscountAndEarning { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithSalePriceAndVatAndInsuranceRate : DTO_ProductSimplifiedModelWithPriceAndVat
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? InsuranceRate { get; set; }
    }

    public class  DTO_ProductSimplifiedModelWithPriceAndSupplierId : DTO_ProductSimplifiedModelWithSalePriceAndVatAndInsuranceRate
    {
        public virtual int? Supplier_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithIsPackage : DTO_ProductSimplifiedModelWithName
    {
        public virtual bool IsPackage { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithWINPrefix : DTO_ProductSimplifiedModelWithIsPackage
    {
        public virtual string WIN_Prefix { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithWorkflow : DTO_ProductSimplifiedModelWithShopboxAndOpencartId
    {
        public virtual int? Workflow_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithNameNumberAndWorkflow : DTO_IdEntity
    {
        public virtual string Name { get; set; }
        public virtual string Number { get; set; }
        public virtual int? Workflow_Id { get; set; }
        public virtual int? UnitId { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithUnit : DTO_ProductSimplifiedModelWithName
    {
        public virtual int? UnitId { get; set; }
        public virtual bool? StockItem { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithUnitAndTripletex : DTO_ProductSimplifiedModelWithUnit
    {
        public virtual string Tripletex_Id { get; set; }
        public virtual string Tripletex_Url { get; set; }
    }

    public class DTO_ProductSimplifiedManageReturnAndTakeOut : DTO_ProductSimplifiedModelWithWorkflow
    {
        public virtual bool BatchRequired { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Weight { get; set; }
        public virtual bool? StockItem { get; set; }
    }

    public class DTO_ProductSimplifiedFikenId : DTO_ProductSimplifiedModel
    {
        public virtual string Fiken_Id { get; set; }
    }
    public class DTO_ProductSimplifiedWithTwentyFour7Id : DTO_ProductSimplifiedModel
    {
        public virtual long? TwentyFour7Id { get; set; }
    }

    public class DTO_ProductSimplifiedWithUniMicro_Id : DTO_ProductSimplifiedModelWithName
    {
        public virtual int UniMicro_Id { get; set; }
    }

    public class DTO_ProductSimplifiedWithShopify_Id : DTO_ProductSimplifiedModelWithName
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? SalesPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? SalesPriceIncVat { get; set; }
        public virtual int? EarningGroupId { get; set; }
        public virtual long? ShopifyId { get; set; }
        public virtual long? ShopifyVarientId { get; set; }
        public virtual int? VATId { get; set; }
    }
}
