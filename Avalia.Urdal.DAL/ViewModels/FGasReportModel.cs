using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class FGasReportModel : EquipmentRefrigerantDetail
    {
        public int Customer_Id { get; set; }
        public string CustomerName { get; set; }
        public string CustomerFullAddress { get; set; }
        public int? BuildingMainCustomerId { get; set; }
        public string BuildingMainCustomerName { get; set; }
        public string BuildingMainCustomerFullAddress { get; set; }
        public int Building_Id { get; set; }
        public string BuildingFullAddress { get; set; }
        public string EquipmentFullAddress { get; set; }
        public string Refrigerant_Name { get; set; }
        public string Equipment_Info { get; set; }
        public string Equipment_Machine { get; set; }
        public string Equipment_Serial_Number { get; set; }
    }

    public class FGasReportResultModel
    {
        public int Customer_Id { get; set; }
        public string Customer_Name { get; set; }
        public int Building_Id { get; set; }
        public string BuildingFullAddress { get; set; }
        public List<FGasReportModel> Results { get; set; }
    }
}
