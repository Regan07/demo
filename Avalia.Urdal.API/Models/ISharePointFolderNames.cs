using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface ISharePointFolderNames
    {
        string CustomerFolder { get; set; }
        string OrderFolder { get; set; }
        string EquipmentFolder { get; set; }
        string HseFolder { get; set; }
        //string FacilitiesFolder { get; set; }
    }
}
