using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Production;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.Production
{
    public class ReturnProductsWrapper
    {
        public List<ReturnProductExistingItem> ExistingProducts { get; set; }
        //public List<ProductPackage> ReturnProducts { get; set; }

        public List<ReturnProductExistingItem> TakeoutExistingProducts { get; set; }
        public List<Product> Products { get; set; }
    }

    public class ReturnProductExistingItem
    {
        public int Product_Id { get; set; }
        public decimal? Qty { get; set; }
        public bool IsCopyWin { get; set; }
        public List<ProductStockModel> ProductInStocks { get; set; }
    }
}
