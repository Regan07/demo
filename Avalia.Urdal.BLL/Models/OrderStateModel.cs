using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderStateModel
    {
        [JsonConverter(typeof(NonNullableIntConverter))]
        public int userid { get; set; }
        [JsonConverter(typeof(NonNullableIntConverter))]
        public int state { get; set; }
    }
    public class CopyOrderModel : CopySubModuleRecordsSelect
    {
        public List<int> order_ids { get; set; }
        public bool copy_as_sub_order { get; set; }
        public bool CopyOrderLines { get; set; }
        public bool? FromResourcePlanner { get; set; }
    }

    public class CopyOfferModel : CopySubModuleRecordsSelect
    {
        public List<int> Ids { get; set; }
    }

    public class CopySubModuleRecordsSelect
    {
        public bool copy_folder_and_documents { get; set; }
        public bool copy_products { get; set; }
        public bool copy_images { get; set; }
        public bool copy_equipments { get; set; }
        public bool copy_buildings { get; set; }
        public bool copy_checklists { get; set; }
        public bool set_cost_as_zero { get; set; }
        public bool copy_fixedpriceline { get; set; }
        public Order OrderObj { get; set; }
    }

    public class OrderIndexReference
    {
        public int order_index { get; set; }
    }

    public class ParticipantStatus
    {
        public int userid { get; set; }
        public int state { get; set; }
    }

}
