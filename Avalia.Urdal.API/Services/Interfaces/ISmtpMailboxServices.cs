using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISmtpMailboxServices
    {
        Task<SmtpConfiguration> GetSmtpConfiguration();
    }
}
