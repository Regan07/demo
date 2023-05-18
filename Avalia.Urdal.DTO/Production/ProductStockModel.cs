namespace Avalia.Urdal.DTO.Production
{
    public class ProductStockModel
    {
        public int Id { get; set; }
        public int LocationId { get; set; }
        public decimal OnStock { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse_Name { get; set; }
        public string WarehouseLocation_Name { get; set; }
        public int WarehouseLocation_Id { get; set; }
        public string BatchNumber { get; set; }
    }
}
