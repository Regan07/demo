using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Production;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.Production
{
    public class ReturnProductionWrapper
    {
        public ReturnProduction ReturnProduction { get; set; }
        public List<ReturnProductionItem> ReturnProductionItems { get; set; }
        public List<ReturnProductionItem> TakeProductionItems { get; set; }
    }

    public class ReturnProductionView
    {
        public ReturnProduction ReturnProduction { get; set; }
        public List<ReturnItemWithStocks> ReturnProductionItems { get; set; }
        public List<ReturnItemWithStocks> TakeProductionItems { get; set; }
    }

    public class ReturnItemWithStocks : ReturnProductionItem
    {
        public string Unit { get; set; }
        public List<ProductStockModel> ProductInStocks { get; set; }
    }
}
