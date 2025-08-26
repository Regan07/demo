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
    public interface IEquipmentDetailServices
    {
        Task<EquipmentDetail> GetById(int id);
        Task<IEnumerable<EquipmentDetail>> GetAll();
        Task<IEnumerable<EquipmentDetail>> GetActive(MultipleIntIds ids);
        Task<EquipmentDetail> Add(EquipmentDetail obj);
        Task<EquipmentDetail> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EquipmentDetail> Update(EquipmentDetail obj);
        Task<EquipmentDetail> Update(EquipmentDetail obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EquipmentDetail obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
