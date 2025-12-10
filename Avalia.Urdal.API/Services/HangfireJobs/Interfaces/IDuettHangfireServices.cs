using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDuettHangfireServices
    {
        Task SyncCustomerFromDuett(string domain, int customerId);
        Task DeleteCustomerFromDuett(string domain, int customerId);
        
        Task SyncSupplierFromDuett(string domain, int supplierId);
        Task DeleteSupplierFromDuett(string domain, int supplierId);
        
        Task SyncArticleFromDuett(string domain, int articleId);
        Task DeleteArticleFromDuett(string domain, int articleId);
    }
}
