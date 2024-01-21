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
    public interface IAbsenceTypeServices
    {
        Task<AbsenceType> GetById(int id);
        Task<IEnumerable<AbsenceType>> GetAll();
        Task<IEnumerable<AbsenceType>> GetActive(MultipleIntIds ids);
        Task<AbsenceType> Add(AbsenceType obj);
        Task<AbsenceType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<AbsenceType> Update(AbsenceType obj);
        Task<AbsenceType> Update(AbsenceType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(AbsenceType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
