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
    public interface IChemicalListCategoryServices
    {
        Task<ChemicalListCategory> GetById(int id);
        Task<IEnumerable<ChemicalListCategory>> GetAll();
        Task<IEnumerable<ChemicalListCategory>> GetActive(MultipleIntIds ids);
        Task<ChemicalListCategory> Add(ChemicalListCategory obj);
        Task<ChemicalListCategory> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ChemicalListCategory> Update(ChemicalListCategory obj);
        Task<ChemicalListCategory> Update(ChemicalListCategory obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ChemicalListCategory obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
