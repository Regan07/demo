using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL.Models
{
    public class OfferHistoryModel : OfferHistory
    {
        public string TemplateName { get; set; }
        public string UpdatedByCustomerName { get; set; }
    }

}
