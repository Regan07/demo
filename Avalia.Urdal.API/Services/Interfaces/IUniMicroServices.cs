using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IUniMicroServices
    {
        Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code);
        Task<UniMicroConfiguration> GetAccessTokenFromRefreshToken(UniMicroConfiguration model);
        Task<UniMicroActiveUserModel> GetActiveUser();
        Task<UniMicroCustomerModel> SyncCustomer(Customer customer);

        /*
        List<TripletexEmployee> GetTripletexEmployees();
        TripletexProductSyncResult SyncProduct(Product product);
        void DeleteProduct(Product product);
        List<T> GetTripletexProductUnits<T>(string code = null);
        TripletexContact SyncContact(Contact contact);
        
        TripletexProject SyncProject(Project project);
        void SyncProjectFromTripletex(TripletexProjectWithContact item);
        void DeleteProject(Project project);

        void DeleteCustomer(Customer customer);
        // TripletexOrder SyncOrder(Order order, List<OrderOverview> orderProducts);
        // void syncOrderProducts(TripletexEntity order, List<OrderOverview> orderProducts);

        Invoice SyncInvoice(Invoice invoice);

        void SyncOrderFromTripletex(TripletexOrderWithLines tripletexOrder);
        void DeleteOrder(Order order);
        void DeleteOrderProduct(OrderOverview orderProduct);
        bool SubscribeToEvents(string domain);
        string ListAllSubscribedEvents();
        void SyncCustomerFromTripletex(TripletexCustomer tripletexObj);
        void SyncProductFromTripletex(TripletexSupplierProduct tripletexObj, List<Customer> allCustomers);
        bool SyncContactByCustomer(TripletexContact tripletexContact);
        void SyncAllCustomersFromTripletex();
        void SyncAllSuppliersFromTripletex();
        void SyncAllOrdersFromTripletex();
        void SyncAllProductsFromTripletex();
        void BulkSyncProductsToTripletex();
        void SyncAllUnitFromTripletex();
        bool SyncAllProjectsFromTripletex();
        void SyncAllEmployees();
        void DeleteASubscription(int id);
        string DownloadSupplierInoicePdf(string filePath, int invoiceId);

        void BulkSyncCustomersAndContactsToTripletex();*/
    }
}
