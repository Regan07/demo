using Avalia.Urdal.API.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISmtpMailboxServices
    {
        ISmtpConfiguration GetSmtpConfiguration();
    }
}
