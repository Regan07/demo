using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IPaymentMethodServices
    {
        Task<PaymentMethod> GetById(int id);
        Task<IEnumerable<PaymentMethod>> GetAll();
        Task<IEnumerable<PaymentMethod>> GetActive(MultipleIntIds ids);
        Task<PaymentMethod> Add(PaymentMethod obj);
        Task<PaymentMethod> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<PaymentMethod> Update(PaymentMethod obj);
        Task<PaymentMethod> Update(PaymentMethod obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(PaymentMethod obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
