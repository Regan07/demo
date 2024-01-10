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
    public interface IInternalEquipmentCategoryServices
    {
        Task<InternalEquipmentCategory> GetById(int id);
        Task<IEnumerable<InternalEquipmentCategory>> GetAll();
        Task<IEnumerable<InternalEquipmentCategory>> GetActive(MultipleIntIds ids);
        Task<InternalEquipmentCategory> Add(InternalEquipmentCategory obj);
        Task<InternalEquipmentCategory> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<InternalEquipmentCategory> Update(InternalEquipmentCategory obj);
        Task<InternalEquipmentCategory> Update(InternalEquipmentCategory obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(InternalEquipmentCategory obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
