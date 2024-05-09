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
    public interface IOfferTypeServices
    {
        Task<OfferType> GetById(int id);
        Task<IEnumerable<OfferType>> GetAll();
        Task<IEnumerable<OfferType>> GetActive(MultipleIntIds ids);
        Task<OfferType> Add(OfferType obj);
        Task<OfferType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<OfferType> Update(OfferType obj);
        Task<OfferType> Update(OfferType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(OfferType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
