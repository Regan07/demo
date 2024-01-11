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
    public interface IEquipmentFabricateServices
    {
        Task<EquipmentFabricate> GetById(int id);
        Task<IEnumerable<EquipmentFabricate>> GetAll();
        Task<IEnumerable<EquipmentFabricate>> GetActive(MultipleIntIds ids);
        Task<EquipmentFabricate> Add(EquipmentFabricate obj);
        Task<EquipmentFabricate> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EquipmentFabricate> Update(EquipmentFabricate obj);
        Task<EquipmentFabricate> Update(EquipmentFabricate obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EquipmentFabricate obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
