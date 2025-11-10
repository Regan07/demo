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
    public interface IChemicalListRiskServices
    {
        Task<ChemicalListRisk> GetById(int id);
        Task<IEnumerable<ChemicalListRisk>> GetAll();
        Task<IEnumerable<ChemicalListRisk>> GetActive(MultipleIntIds ids);
        Task<ChemicalListRisk> Add(ChemicalListRisk obj);
        Task<ChemicalListRisk> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ChemicalListRisk> Update(ChemicalListRisk obj);
        Task<ChemicalListRisk> Update(ChemicalListRisk obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ChemicalListRisk obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
