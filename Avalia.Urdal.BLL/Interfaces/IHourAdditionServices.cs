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
    public interface IHourAdditionServices
    {
        Task<HourAddition> GetById(int id);
        Task<IEnumerable<HourAddition>> GetAll();
        Task<IEnumerable<HourAddition>> GetActive(MultipleIntIds ids);
        Task<HourAddition> Add(HourAddition obj);
        Task<HourAddition> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<HourAddition> Update(HourAddition obj);
        Task<HourAddition> Update(HourAddition obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(HourAddition obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
