using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IOfferStatusListServices
    {
        Task<OfferStatusList> GetById(int id);
        Task<IEnumerable<OfferStatusList>> GetAll();
        Task<IEnumerable<OfferStatusList>> GetActive(MultipleIntIds ids);
        Task<OfferStatusList> Add(OfferStatusList obj);
        Task<OfferStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<OfferStatusList> Update(OfferStatusList obj);
        Task<OfferStatusList> Update(OfferStatusList obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(OfferStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
