using System;

namespace Avalia.Urdal.DAL.Models
{
    public class WRepOrderTotals
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int? UserId { get; set; }
        public string? EmployeeName { get; set; }
        public int? Number { get; set; }
        public string? OrderName { get; set; }
        public string? CustomerName { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? OrderStatus { get; set; }
        public string? OrderStatusLabel { get; set; }
        public bool? FixedPriceOrder { get; set; }
        public decimal? BudgetOrFixedPrice { get; set; }
        public decimal? BudgetFixedCost { get; set; }
        public decimal? ToInvoice { get; set; }
        public decimal? CalculatedCost { get; set; }
        public decimal? Invoiced { get; set; }
        public decimal? CreditedAmount { get; set; }
        public decimal? Akonto { get; set; }
        public decimal? Addon { get; set; }
        public decimal? AddonCost { get; set; }
        public decimal? Excluded { get; set; }
        public decimal? TotalInvoiced { get; set; }
        public int? CurrencyId { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? DB { get; set; }
        public decimal? DG { get; set; }
        public decimal? InvoicedPst { get; set; }
        public decimal? LoggedHours { get; set; }
        public decimal? HoursToInvoice { get; set; }
        public int? Dep_Id { get; set; }
        public string? DepartmentName { get; set; }
        public int? PODep_Id { get; set; }
        public string? PODepartmentName { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
