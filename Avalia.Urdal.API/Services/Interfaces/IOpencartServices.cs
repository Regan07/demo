using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Avalia.Urdal.BLL.Models.OpencartWrapper;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOpencartServices
    {
        Task<List<OpencartCustomer>> GetCustomers();
        Task<List<OpencartProduct>> GetProducts();
        Task<Dictionary<string, List<OpencartCategory>>> GetCategories();

        Task<int> CreateOrUpdateCustomer(Customer customer);
        Task<OpencartProduct> CreateOrUpdateProduct(Product product);
        Task CreateOrUpdateMultipleProducts(List<Product> products);
        Task<int> CreateOrUpdateCategory(ProductCategory category);

        Task DeleteCustomer(int opencartId);
        Task DeleteProduct(int opencartId);
        Task DeleteCategory(int opencartId);
        Task AdjustStock(string dbName, int productId, int quantity);

        Task<OpencartProduct> GetOpencartProduct(int opencartId);
        Task<bool> OnProduct_ImportOpencart(List<Product> products);
        Task OnStock_UpdateOpencart(DTO_ProductSimplifiedManageReturnAndTakeOut product, int whsIdToSyncWithOcAndSb);
        Task<Product> SyncFromOpencartProduct(Product product);
        Task<int> CreateOrUpdateGroupAsCategory(ProductGroup categoryGroup);
    }
}
