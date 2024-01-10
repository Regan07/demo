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
    public interface IEquipmentModelServices
    {
        Task<EquipmentModel> GetById(int id);
        Task<IEnumerable<EquipmentModel>> GetAll();
        Task<IEnumerable<EquipmentModel>> GetActive(MultipleIntIds ids);
        Task<EquipmentModel> Add(EquipmentModel obj);
        Task<EquipmentModel> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EquipmentModel> Update(EquipmentModel obj);
        Task<EquipmentModel> Update(EquipmentModel obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EquipmentModel obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
