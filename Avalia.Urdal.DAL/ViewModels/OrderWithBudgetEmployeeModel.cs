using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderWithBudgetEmployeeModel : Order
    {
        public List<OrderEmployeeBudget> Budget_Employees { get; set; }
    }
}
