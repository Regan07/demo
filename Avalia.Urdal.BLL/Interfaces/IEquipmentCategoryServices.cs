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
    public interface IEquipmentCategoryServices
    {
        Task<EquipmentCategory> GetById(int id);
        Task<IEnumerable<EquipmentCategory>> GetAll();
        Task<IEnumerable<EquipmentCategory>> GetActive(MultipleIntIds ids);
        Task<EquipmentCategory> Add(EquipmentCategory obj);
        Task<EquipmentCategory> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EquipmentCategory> Update(EquipmentCategory obj);
        Task<EquipmentCategory> Update(EquipmentCategory obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EquipmentCategory obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
