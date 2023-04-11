using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ExpensePaginationModel : Expense
    {
        public int? Total { get; set; }
        public int? Order_Number { get; set; }
        public string ExpensePaymentType_Name { get; set; }
    }
}
