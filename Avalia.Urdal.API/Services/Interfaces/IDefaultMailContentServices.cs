using Avalia.Urdal.BLL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDefaultMailContentServices
    {
        Task<string> GetBodyContent(MailContentGetModel obj);
        Task<string> GetMailSubjectContent(MailContentGetModel obj);
        Task<string> GetSmsBodyContent(MailContentGetModel obj);
    }
}
