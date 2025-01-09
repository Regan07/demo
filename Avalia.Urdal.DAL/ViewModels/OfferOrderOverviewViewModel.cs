using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OfferOrderOverviewViewModel : OfferOrderOverview
    {
        public string Invoiced { get; set; }
        public string CreatedByInitial { get; set; }
        public string ModifiedByInitial { get; set; }
        public string UnitName { get; set; }
        public string UnitTranslations { get; set; }
        public string CurrencyName { get; set; }
        public int? SaleAccountNumber { get; set; }
        public string ProjectLeadName { get; set; }
    }
}
