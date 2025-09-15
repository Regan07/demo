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
    public interface IEquipmentAreaServices
    {
        Task<EquipmentArea> GetById(int id);
        Task<IEnumerable<EquipmentArea>> GetAll();
        Task<IEnumerable<EquipmentArea>> GetActive(MultipleIntIds ids);
        Task<EquipmentArea> Add(EquipmentArea obj);
        Task<EquipmentArea> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EquipmentArea> Update(EquipmentArea obj);
        Task<EquipmentArea> Update(EquipmentArea obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EquipmentArea obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
