using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class OrderStateModel
    {
        public int userid { get; set; }
        public int state { get; set; }
    }
    public class CopyOrderModel
    {
        public List<int> order_ids { get; set; }
        public bool copy_as_sub_order { get; set; }
        public bool CopyOrderLines { get; set; }
    }
}
