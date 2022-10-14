using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaServices
    {
        Task<Invoice> Export(Invoice invoice);
    }
}
