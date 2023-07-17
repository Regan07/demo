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
    }

    public class DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVat : DTO_OrderOverviewSimplifiedModel
    {
        public virtual decimal? Qty { get; set; }
        public virtual decimal? Sum_Ex_Vat { get; set; }
        public virtual decimal? Cost { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatAndCreatedOn : DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVat
    {
        public virtual DateTime? Created_On { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelForOrderReport : DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatAndCreatedOn
    {
        public virtual int? Invoice_Id { get; set; }
        public virtual int? Parent_Row { get; set; }
        public virtual int? Invoice_Item_Id { get; set; }
    }


}
