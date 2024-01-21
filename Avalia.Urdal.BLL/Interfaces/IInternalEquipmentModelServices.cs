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
    public interface IInternalEquipmentModelServices
    {
        Task<InternalEquipmentModel> GetById(int id);
        Task<IEnumerable<InternalEquipmentModel>> GetAll();
        Task<IEnumerable<InternalEquipmentModel>> GetActive(MultipleIntIds ids);
        Task<InternalEquipmentModel> Add(InternalEquipmentModel obj);
        Task<InternalEquipmentModel> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<InternalEquipmentModel> Update(InternalEquipmentModel obj);
        Task<InternalEquipmentModel> Update(InternalEquipmentModel obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(InternalEquipmentModel obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
