using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IPaymentMethodBankDetailServices
    {
        Task<PaymentMethodBankDetail> GetById(int id);
        Task<IEnumerable<PaymentMethodBankDetail>> GetAll();
        Task<IEnumerable<PaymentMethodBankDetail>> GetActive(MultipleIntIds ids);
        Task<PaymentMethodBankDetail> Add(PaymentMethodBankDetail obj);
        Task<PaymentMethodBankDetail> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<PaymentMethodBankDetail> Update(PaymentMethodBankDetail obj);
        Task<PaymentMethodBankDetail> Update(PaymentMethodBankDetail obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(PaymentMethodBankDetail obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
