using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Production;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models.Production
{
    public class ReturnProductsWrapper
    {
        public List<ReturnProductExistingItem> ExistingProducts { get; set; }
        public List<ReturnProductExistingItem> TakeoutExistingProducts { get; set; }
        public List<Product> Products { get; set; }
    }

    public class ReturnProductExistingItem
    {
        public int Product_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Qty { get; set; }
        public decimal? OriginalQty { get; set; }
        public bool IsCopyWin { get; set; }
        public bool IsStockItem { get; set; }
        public List<ProductStockModel> ProductInStocks { get; set; }
    }
}
