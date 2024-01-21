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
    public interface IRefrigerantServices
    {
        Task<Refrigerant> GetById(int id);
        Task<IEnumerable<Refrigerant>> GetAll();
        Task<IEnumerable<Refrigerant>> GetActive(MultipleIntIds ids);
        Task<Refrigerant> Add(Refrigerant obj);
        Task<Refrigerant> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<Refrigerant> Update(Refrigerant obj);
        Task<Refrigerant> Update(Refrigerant obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(Refrigerant obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
