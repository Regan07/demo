using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProductPriceHistoryServices
    {
        Task<Product> HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Tenant tenant, Product oldObject, Product newObject, string wayOfUpdate, int userId);
        Task<bool> UpdatePackagePrices(Product product);
    }
}
