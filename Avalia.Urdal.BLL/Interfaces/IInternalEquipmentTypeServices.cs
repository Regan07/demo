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
    public interface IInternalEquipmentTypeServices
    {
        Task<InternalEquipmentType> GetById(int id);
        Task<IEnumerable<InternalEquipmentType>> GetAll();
        Task<IEnumerable<InternalEquipmentType>> GetActive(MultipleIntIds ids);
        Task<InternalEquipmentType> Add(InternalEquipmentType obj);
        Task<InternalEquipmentType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<InternalEquipmentType> Update(InternalEquipmentType obj);
        Task<InternalEquipmentType> Update(InternalEquipmentType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(InternalEquipmentType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
