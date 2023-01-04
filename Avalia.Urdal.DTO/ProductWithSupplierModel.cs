namespace Avalia.Urdal.DTO
{
    public class ProductWithSupplierModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string ArticleNumber { get; set; }
        public string ArticleName { get; set; }
        public string AlternativeProductNumber_1 { get; set; }
        public string AlternativeProductNumber_2 { get; set; }
        public bool IsMain { get; set; }
    }
}
