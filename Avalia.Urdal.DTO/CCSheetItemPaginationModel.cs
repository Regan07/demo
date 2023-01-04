using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class CCSheetItemPaginationModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string BatchNumber { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public bool ProductHasBatch { get; set; }
        public string ProductUnit { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public float OnStock { get; set; }
        public float? Counted { get; set; }
        public float? SalesPrice { get; set; }
        public string SupplierArticleNumber { get; set; }
        public string AlternativeProductNumber_1 { get; set; }
        public string AlternativeProductNumber_2 { get; set; }
        public int Total { get; set; }

    }
}
