using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ServiceContractPaginationModel : ServiceContract
    {
        public string CustomerName { get; set; }
        public string BuildingName { get; set; }
        public string TypeName { get; set; }
        public string Responsible { get; set; }
        public int? Total { get; set; }
        public virtual DateTime? LastOrderStartDate { get; set; }
        public virtual int? LastOrderResponsible { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? FixedPriceAgreementCurrentPriceTotal { get; set; }

    }
}
