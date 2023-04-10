using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class DeviationMeasurePaginationModel : DeviationMeasure
    {
        public string InChargeUser_Name { get; set; }
        public string Deviation_Title { get; set; }
        public int? Total { get; set; }
    }
}
