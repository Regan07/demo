
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderFromMailParserServices
    {
        Task<bool> CreateOrderFromMailParser(SolheimMailParserModel model, List<OrderProduct> products);
        Task<bool> AddOrUpdateBulkProducts(Tenant tenant, List<ProductsOnBulkSave> products);
        Task<bool> AddOrUpdateBulkOrders(List<OrdersOnBulkSave> orders);
    }
}
