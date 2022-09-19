using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISmtpMailboxServices
    {
        Task<ISmtpConfiguration> GetSmtpConfiguration();
    }
}
