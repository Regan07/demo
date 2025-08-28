using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Avalia.Urdal.BLL.Models.ShopboxWrapper;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IShopboxServices
    {
        Task<List<ShopboxProduct>> GetProducts();
        Task<List<ShopboxCustomerViewModel>> GetCustomers();
        Task<List<ShopboxProductCategory>> GetCategories();
        Task<List<ShopboxBasketModel>> GetBaskets();
        Task<ShopboxCustomerViewModel> CreateOrUpdateCustomer(Customer company);
        Task<ShopboxProduct> CreateOrUpdateProduct(Product product);
        Task CreateOrUpdateMultipleProducts(List<Product> products);
        Task DeleteProduct(int shopboxId);
        Task DeleteCustomer(int shopboxId);
        Task DeleteCategory(int shopboxId);
        Task RestoreProduct(int shopboxId);
        Task<ShopboxProductCategory> CreateOrUpdateCategory(ProductCategory category);
        Task AddProductStock(string dbName, int productId, int quantity);
        Task<ShopboxProduct> GetShopboxProducts(int shopboxId);
        Task<bool> OnProduct_ImportShopBox(List<Product> products);
        Task OnStock_UpdateShopBox(DTO_ProductSimplifiedManageReturnAndTakeOut product, int whsIdToSyncWithOcAndSb);
        Task<Product> SyncFromShopboxProduct(Product product);
    }
}
