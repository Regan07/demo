using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class PackingListWrapper
    {
    }

    public class PackingListSaveModel
    {
        public int OrderLineId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PackQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ReturnQty { get; set; }
        public string Comments { get; set; }
    }

    public class PackingListViewModel : PackingList
    {
        public string PackedByName { get; set; }
        public int ProductCount { get; set; }
    }

    public class PackingListItemModel : PackingListItem
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal NewPackedQty { get; set; }
    }

}
