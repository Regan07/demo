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
    public interface ICalendarMeetingTypeServices
    {
        Task<CalendarMeetingType> GetById(int id);
        Task<IEnumerable<CalendarMeetingType>> GetAll();
        Task<IEnumerable<CalendarMeetingType>> GetActive(MultipleIntIds ids);
        Task<CalendarMeetingType> Add(CalendarMeetingType obj);
        Task<CalendarMeetingType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<CalendarMeetingType> Update(CalendarMeetingType obj);
        Task<CalendarMeetingType> Update(CalendarMeetingType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(CalendarMeetingType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
