using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ShopifyVariantModelWithSourceData : ShopifyProductVariant
    {
        public long SourceProductShopifyId { get; set; }
        public decimal? VariantSalesPrice { get; set; }
        public long? VariantProductShopifyId { get; set; }
    }
}
