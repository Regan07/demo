using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class DashboardWidgetViewModel : DashboardWidget
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
    }
}
