using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public interface ILakksVismaSyncOrderlinesConfig
    {
        int ExpesnseProductId { get; set; }
        List<LakksVismaSyncHourProductsMapping> HoursProductsMapping { get; set; }
    }

    public class LakksVismaSyncOrderlinesConfig : ILakksVismaSyncOrderlinesConfig
    {
        public int ExpesnseProductId { get; set; }
        public List<LakksVismaSyncHourProductsMapping> HoursProductsMapping { get; set; }
    }

    public class LakksVismaSyncHourProductsMapping
    {
        public int WorkTypeId { get; set; }
        public int ProductId { get; set; }
    }


}
