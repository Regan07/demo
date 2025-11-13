using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDuettServices
    {
        Task<DuettCustomerModel> SyncCustomer(Customer customer);
        void DeleteCustomer(Customer customer);
        Task<DuettArtical> SyncProduct(Product product);
        Task<DuettOrderModel> SyncOrder(Order order, bool isFinancialUpdate = false);
        Task<bool> DeleteOrder(Order order);
        Task<Invoice> SyncVoucher(Invoice invoice);
        
        // Webhook subscription methods
        Task<bool> SubscribeToDuettEvents(string domain);
        Task<bool> UnsubscribeFromDuettEvents();
    }
}
