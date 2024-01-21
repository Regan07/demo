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
    public interface IChecklistDefaultServices
    {
        Task<ChecklistDefault> GetById(int id);
        Task<IEnumerable<ChecklistDefault>> GetAll();
        Task<IEnumerable<ChecklistDefault>> GetActive(MultipleIntIds ids);
        Task<ChecklistDefault> Add(ChecklistDefault obj);
        Task<ChecklistDefault> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ChecklistDefault> Update(ChecklistDefault obj);
        Task<ChecklistDefault> Update(ChecklistDefault obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ChecklistDefault obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
