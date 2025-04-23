using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class AirParserWrapper<T>
    {
        public string inbox_id { get; set; }
        public string doc_id { get; set; }
        //public string event { get;set; }
        public AirParserPayload<T> payload { get; set; }
    }

    public class AirParserPayload<T>
    {
        public string filename { get; set; }
        public T parsed { get; set; }
    }

    public class AirParserOrderCreationModel
    {
        public Customer Customer { get; set; }
        public Contact Contact { get; set; }
        public Order Order { get; set; }
        public List<OrderProduct> OrderProducts { get; set; }
    }
}
