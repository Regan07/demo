using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class InventoryReportModel : StockSnapshot
    {
        public string WarehouseName { get; set; }
        public int? ProductGroupId { get; set; }
        public string LocationName { get; set; }
        public string ProductGroupName { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string CustomerName { get; set; }
        public decimal UpdatedQuantityValue { get; set; }
    }
}
