using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class TabsCountResponseWrapper
    {
    }

    public class OrderTabsCountModel
    {
        public int InvoicesCount { get; set; }
        public int EquipmentsCount { get; set; }
        public int BuildingsCount { get; set; }
        public int OrderImagesCount { get; set; }
        public int RentalCount { get; set; }
        public int TasksCount { get; set; }
    }
}
