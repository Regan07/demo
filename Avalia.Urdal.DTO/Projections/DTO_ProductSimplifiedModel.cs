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

    public class DTO_ProductSimplifiedModelWithName : DTO_ProductSimplifiedModel
    {
        public virtual string Name { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithNameAndGroupId : DTO_ProductSimplifiedModelWithName
    {
        public virtual int? Group_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithTypeId : DTO_ProductSimplifiedModel
    {
        public virtual int? TypeId { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithNameAndOpencartId : DTO_ProductSimplifiedModelWithName
    {
        public virtual int? Opencart_Id { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithMinStock : DTO_ProductSimplifiedModelWithName
    {
        public virtual decimal? MinStock { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithMinStockAndBatchRequired : DTO_ProductSimplifiedModelWithMinStock
    {
        public virtual bool BatchRequired { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithPriceAndVat : DTO_ProductSimplifiedModelWithName
    {
        public virtual decimal? CostPrice { get; set; }
        public virtual decimal? SalesPrice { get; set; }
        public virtual int? VATId { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithSalePriceAndVatAndInsuranceRate : DTO_ProductSimplifiedModelWithPriceAndVat
    {
        public virtual decimal? InsuranceRate { get; set; }
    }

    public class  DTO_ProductSimplifiedModelWithPriceAndSupplierId : DTO_ProductSimplifiedModelWithSalePriceAndVatAndInsuranceRate
    {
        public virtual int? Supplier_Id { get; set; }
    }

}
