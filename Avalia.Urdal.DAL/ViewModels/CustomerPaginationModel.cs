using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class CustomerPaginationModel : Customer
    {
        public string ResponsibleName { get; set; }
        public decimal? TotalSaleThisYear { get; set; }
        public decimal? TotalSaleLastYear { get; set; }
        public DateTime? NextVisitDate { get; set; }
        public int Total { get; set; }
    }
}
