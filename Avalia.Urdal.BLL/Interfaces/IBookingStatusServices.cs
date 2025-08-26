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
    public interface IBookingStatusServices
    {
        Task<BookingStatus> GetById(int id);
        Task<IEnumerable<BookingStatus>> GetAll();
        Task<IEnumerable<BookingStatus>> GetActive(MultipleIntIds ids);
        Task<BookingStatus> Add(BookingStatus obj);
        Task<BookingStatus> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<BookingStatus> Update(BookingStatus obj);
        Task<BookingStatus> Update(BookingStatus obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(BookingStatus obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
