using System.Collections.Generic;

namespace Avalia.Urdal.DTO
{


    public class ProductWithSupplierModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Barcode { get; set; }
        public string SupplierArticleNumber { get; set; }
        public string SupplierArticleName { get; set; }
        public string AlternativeProductNumber_1 { get; set; }
        public string AlternativeProductNumber_2 { get; set; }
        public bool IsMain { get; set; }
        public int? Group_Id { get; set; }
        public bool ProductWorkflow_Is_Generate_Win { get; set; }
        public bool BatchRequired { get; set; }
    }

    public class ProductWithSupplierModelFilter
    {
        public string SearchTerm { get; set; }
        public List<int> Group_Ids { get; set; }
    }
}
