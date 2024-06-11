using Avalia.Urdal.BLL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBookingMailContentServices
    {
        Task<string> GetBodyContent(BookingMailContentViewModel obj);
        Task<string> GetMailSubjectContent(BookingMailContentViewModel obj);
        Task<string> GetSmsBodyContent(BookingMailContentViewModel obj);
        Task<string> ReplacePlaceHoldersValues(string body, int module, int recordId, int customerId);
    }
}
