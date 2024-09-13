using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class DrainFillWrapper
    {

    }

    public class DrainFillViewModel : DrainFill
    {
        public string UserInitial { get; set; }
        public string DrainProductNumber { get; set; }
        public string FillProductNumber { get; set; }
        public string ExpertiseCertNumber { get; set; }
        public List<ChecklistLeakageOrRepair> LeakageOrDisposals { get; set; }
    }

    public class EquipmentRefrigerantDetailViewModel : EquipmentRefrigerantDetail
    {
        public string EquipmentRefrigerantName { get; set; }
    }

    public class DrainFillReportResult
    {
        public Equipment Equipment { get; set; }
        public EquipmentType EquipmentType { get; set; }
        public EquipmentFabricate EquipmentFabricate { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
        public Building Building { get; set; }
        public Refrigerant Refrigerant { get; set; }
        public Customer Customer { get; set; }
        public List<EquipmentRefrigerantDetailViewModel> EquipmentRefrigerant { get; set; }
        public List<DrainFillViewModel> DrainFills { get; set; }
    }

    public class DrainAndFillStockWrapper
    {
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
        public bool IsTakeOut { get; set; }
    }

    public class DrainAndFillStockView
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
        public List<DrainAndFillStockWrapper> StockableProducts { get; set; }
    }
}
