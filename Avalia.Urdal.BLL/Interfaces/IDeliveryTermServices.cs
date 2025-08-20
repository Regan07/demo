using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IDeliveryTermServices
    {
        Task<DeliveryTerm> GetById(int id);
        Task<IEnumerable<DeliveryTerm>> GetAll();
        Task<IEnumerable<DeliveryTerm>> GetActive(MultipleIntIds ids);
        Task<DeliveryTerm> Add(DeliveryTerm obj);
        Task<DeliveryTerm> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<DeliveryTerm> Update(DeliveryTerm obj);
        Task<DeliveryTerm> Update(DeliveryTerm obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(DeliveryTerm obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
