using Avalia.Urdal.BLL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBookingMailContentServices
    {
        Task<string> GetBodyContent(BookingMailContentViewModel obj, int templateId);
        Task<string> GetMailSubjectContent(BookingMailContentViewModel obj, int templateId);
        Task<string> GetSmsBodyContent(BookingMailContentViewModel obj, int templateId);
        Task<string> ReplacePlaceHoldersValues(string body, BookingMailContentViewModel obj);
    }
}
