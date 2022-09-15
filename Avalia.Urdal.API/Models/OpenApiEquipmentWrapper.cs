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
        public int EquipmentId { get; set; }
        public string Secret { get; set; }
        public string Tenant { get; set; }
    }

    public class OpenApiEquipmentResponseModel : EquipmentDetailViewModel
    {
        public string LogoPath { get; set; }
    }

}
