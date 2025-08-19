using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IExpensePaymentTypeServices
    {
        Task<ExpensePaymentType> GetById(int id);
        Task<IEnumerable<ExpensePaymentType>> GetAll();
        Task<IEnumerable<ExpensePaymentType>> GetActive(MultipleIntIds ids);
        Task<ExpensePaymentType> Add(ExpensePaymentType obj);
        Task<ExpensePaymentType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ExpensePaymentType> Update(ExpensePaymentType obj);
        Task<ExpensePaymentType> Update(ExpensePaymentType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ExpensePaymentType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
