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
    public interface IInternalEquipmentFabricateServices
    {
        Task<InternalEquipmentFabricate> GetById(int id);
        Task<IEnumerable<InternalEquipmentFabricate>> GetAll();
        Task<IEnumerable<InternalEquipmentFabricate>> GetActive(MultipleIntIds ids);
        Task<InternalEquipmentFabricate> Add(InternalEquipmentFabricate obj);
        Task<InternalEquipmentFabricate> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<InternalEquipmentFabricate> Update(InternalEquipmentFabricate obj);
        Task<InternalEquipmentFabricate> Update(InternalEquipmentFabricate obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(InternalEquipmentFabricate obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
