using Avalia.Urdal.DAL.AdminModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyFixedPriceFromDiscountMatrixHangfireServices
    {
        //Task<bool> CreatePriceListAndCatelog(string dbName);
        //Task AddOrUpdateProductEarningGroupToCatalog(string dbName, List<int> groupIds, int customerPriorityId = 0);
        Task AddOrUpdateProductsToCatalog(string dbName, List<int> productIds);
        //Task RemoveProductsFromOldGroup(string dbName, int groupId, List<int> productIds);
        //Task PerformDiscountGroupUpdate(string dbName, List<int> modifiedIds);
        //Task AddOrRemoveCompanyLocation(string dbName, long companyId, long catalogId, bool isAdd);
        //Task AssignCompanyContactToCompanyLocation(Tenant tenant, long companyId, long companyContactId);
    }
}
