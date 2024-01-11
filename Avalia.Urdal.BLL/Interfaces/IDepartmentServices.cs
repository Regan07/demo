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
    public interface IDepartmentServices
    {
        Task<Department> GetById(int id);
        Task<IEnumerable<Department>> GetAll();
        Task<IEnumerable<Department>> GetActive(MultipleIntIds ids);
        Task<Department> Add(Department obj);
        Task<Department> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<Department> Update(Department obj);
        Task<Department> Update(Department obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(Department obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
