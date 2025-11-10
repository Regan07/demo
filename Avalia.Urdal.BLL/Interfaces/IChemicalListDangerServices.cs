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
    public interface IChemicalListDangerServices
    {
        Task<ChemicalListDanger> GetById(int id);
        Task<IEnumerable<ChemicalListDanger>> GetAll();
        Task<IEnumerable<ChemicalListDanger>> GetActive(MultipleIntIds ids);
        Task<ChemicalListDanger> Add(ChemicalListDanger obj);
        Task<ChemicalListDanger> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ChemicalListDanger> Update(ChemicalListDanger obj);
        Task<ChemicalListDanger> Update(ChemicalListDanger obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ChemicalListDanger obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
