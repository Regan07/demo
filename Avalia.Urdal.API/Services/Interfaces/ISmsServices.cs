using Avalia.Urdal.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISmsServices
    {
        Task<List<SmsViewModel>> GetMessages(string phonenumber);
        Task<SmsViewModel> SendMessage(SmsSendModel model);
    }
}
