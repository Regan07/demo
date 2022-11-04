namespace Avalia.Urdal.API.Models
{
    public class PackingListWrapper
    {
    }

    public class PackingListSaveModel
    {
        public int OrderLineId { get; set; }
        public decimal Qty { get; set; }
        public decimal PackQty { get; set; }
        public string Comments { get; set; }
    }

}
