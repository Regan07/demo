using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class OpenApiEquipmentWrapper
    {
    }

    public class OpenApiEquipmentRequestModel
    {
        public string Barcode { get; set; }
        public string Secret { get; set; }
        public string Domain { get; set; }
    }

    public class OpenApiEquipmentResponseModel : EquipmentDetailViewModel
    {
        public string Domain_Logo { get; set; }
        public DateTime? Next_Visit { get; set; }
        public DateTime? Last_Visit { get; set; }
        public bool? Equipment_As_Machine { get; set; }

        public bool? NotUsingSharePoint { get; set; }
    }

    public class RentalEquipmentModelView : OpenApiEquipmentRequestModel
    {
        public List<RentalEquipmentAndProducts> RentalAndProducts { get; set; }
    }
}
