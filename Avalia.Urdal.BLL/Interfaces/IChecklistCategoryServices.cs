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
    public interface IChecklistCategoryServices
    {
        Task<ChecklistCategory> GetById(int id);
        Task<IEnumerable<ChecklistCategory>> GetAll();
        Task<IEnumerable<ChecklistCategory>> GetActive(MultipleIntIds ids);
        Task<ChecklistCategory> Add(ChecklistCategory obj);
        Task<ChecklistCategory> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ChecklistCategory> Update(ChecklistCategory obj);
        Task<ChecklistCategory> Update(ChecklistCategory obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ChecklistCategory obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
