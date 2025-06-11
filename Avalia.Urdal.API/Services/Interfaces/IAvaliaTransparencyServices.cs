using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAvaliaTransparencyServices
    {
        Task CreateOrUpdateSupplier(Customer customer);
        Task<string> CreateSupplierInAvaliaTransparency(Customer customer);
        Task<AvaliaTransparencySupplier> GetSupplierById(int supplierId);
        Task<string> MakeAvaliaTransparencyRequestAsync(string method, string urlPath, object formData = null);
        Task<string> UpdateSupplierInAvaliaTransparency(int supplierId, Customer customer);
    }
}
