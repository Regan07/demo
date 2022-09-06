using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITripletexServices
    {
        Task<List<TripletexEmployee>> GetTripletexEmployees();
        Task<TripletexProductSyncResult> SyncProduct(Product product);
        Task DeleteProduct(Product product);
        Task<List<T>> GetTripletexProductUnits<T>(string code = null);
        Task<TripletexContact> SyncContact(Contact contact);
        Task<TripletexCustomer> SyncCustomer(Customer customer);

        Task<TripletexProject> SyncProject(Project project);
        void SyncProjectFromTripletex(TripletexProjectWithContact item);
        void DeleteProject(Project project);

        void DeleteCustomer(Customer customer);
      //  TripletexOrder SyncOrder(Order order, List<OrderOverview> orderProducts);
      //  void syncOrderProducts(TripletexEntity order, List<OrderOverview> orderProducts);

        Task<Invoice> SyncInvoice(Invoice invoice);

        void SyncOrderFromTripletex(TripletexOrderWithLines tripletexOrder);
        void DeleteOrder(Order order);
        void DeleteOrderProduct(OrderOverview orderProduct);
        bool SubscribeToEvents(string domain);
        string ListAllSubscribedEvents();
        void SyncCustomerFromTripletex(TripletexCustomer tripletexObj);
        void SyncProductFromTripletex(TripletexSupplierProduct tripletexObj, List<Customer> allCustomers);
        Task<bool> SyncContactByCustomer(TripletexContact tripletexContact);
        void SyncAllCustomersFromTripletex();
        void SyncAllSuppliersFromTripletex();
        void SyncAllOrdersFromTripletex();
        void SyncAllProductsFromTripletex();
        void BulkSyncProductsToTripletex();
        void SyncAllUnitFromTripletex();
        Task<bool> SyncAllProjectsFromTripletex();
        void SyncAllEmployees();
        void DeleteASubscription(int id);
        string DownloadSupplierInoicePdf(string filePath, int invoiceId);

        void BulkSyncCustomersAndContactsToTripletex();
    }
}
