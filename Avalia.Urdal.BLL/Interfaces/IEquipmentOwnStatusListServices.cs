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
    public interface IEquipmentOwnStatusListServices
    {
        Task<EquipmentOwnStatusList> GetById(int id);
        Task<IEnumerable<EquipmentOwnStatusList>> GetAll();
        Task<IEnumerable<EquipmentOwnStatusList>> GetActive(MultipleIntIds ids);
        Task<EquipmentOwnStatusList> Add(EquipmentOwnStatusList obj);
        Task<EquipmentOwnStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EquipmentOwnStatusList> Update(EquipmentOwnStatusList obj);
        Task<EquipmentOwnStatusList> Update(EquipmentOwnStatusList obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EquipmentOwnStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
