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
    public interface IChecklistPeriodServices
    {
        Task<ChecklistPeriod> GetById(int id);
        Task<IEnumerable<ChecklistPeriod>> GetAll();
        Task<IEnumerable<ChecklistPeriod>> GetActive(MultipleIntIds ids);
        Task<ChecklistPeriod> Add(ChecklistPeriod obj);
        Task<ChecklistPeriod> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ChecklistPeriod> Update(ChecklistPeriod obj);
        Task<ChecklistPeriod> Update(ChecklistPeriod obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ChecklistPeriod obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
