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
    public interface IEquipmentStatusListServices
    {
        Task<EquipmentStatusList> GetById(int id);
        Task<IEnumerable<EquipmentStatusList>> GetAll();
        Task<IEnumerable<EquipmentStatusList>> GetActive(MultipleIntIds ids);
        Task<EquipmentStatusList> Add(EquipmentStatusList obj);
        Task<EquipmentStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EquipmentStatusList> Update(EquipmentStatusList obj);
        Task<EquipmentStatusList> Update(EquipmentStatusList obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EquipmentStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
