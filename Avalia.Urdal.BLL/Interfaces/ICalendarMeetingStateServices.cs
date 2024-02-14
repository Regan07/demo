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
    public interface ICalendarMeetingStateServices
    {
        Task<CalendarMeetingState> GetById(int id);
        Task<IEnumerable<CalendarMeetingState>> GetAll();
        Task<IEnumerable<CalendarMeetingState>> GetActive(MultipleIntIds ids);
        Task<CalendarMeetingState> Add(CalendarMeetingState obj);
        Task<CalendarMeetingState> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<CalendarMeetingState> Update(CalendarMeetingState obj);
        Task<CalendarMeetingState> Update(CalendarMeetingState obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(CalendarMeetingState obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
