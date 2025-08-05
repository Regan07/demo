using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderProductServices
    {
        Task<bool> BulkAddProductsToOrderOverview(int id, List<OrderProduct> list, bool allowAutoPick, bool adjustStockFromSupplierInvoice, bool fromVismaLakksSync);
        OrderProduct CurrencyCalculationBeforeAdd(Order orderObj, OrderProduct item, IEnumerable<Currency> listOfCurrencies, CurrencyList nokCurrency);
        Task<bool> CreateFixedPriceRow(int orderId, int userId, List<OrderOverview> orderProducts, bool useOrderTypeInName = false);
        Task<List<NonNegativeProductInfo>> CheckIfAnyNonNegativeStockAvailable(int orderId, List<int> specificOrderLines);
    }
}
