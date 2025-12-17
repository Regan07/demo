using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITripletexServices
    {
        Task<TripletexSetting> getTripletexConfiguration();
        Task<List<TripletexEmployee>> GetTripletexEmployees();
        Task<TripletexProductSyncResult> SyncProduct(Product product);
        Task DeleteProduct(Product product);
        Task<List<T>> GetTripletexProductUnits<T>(string code = null);
        Task<TripletexContact> SyncContact(Contact contact);
        Task DeleteContact(Contact contact);
        //Task<TripletexCustomer> SyncCustomer(Customer customer);
        Task<TripletexCustomerAndSupplierSyncResponse> SyncCustomerOrSupplier(Customer customer);

        Task<TripletexDepartment> AddOrUpdateDepartment(Department digitoolDepartment);

        Task<TripletexProject> SyncProject(Project project);
        Task<TripletexProject> SyncProjectFromOrder(Order order);
        Task SyncProjectFromTripletex(TripletexProjectWithContact item);
        Task DeleteProjectForOrder(Order order);

        Task DeleteProject(Project project);

        Task DeleteCustomer(Customer customer);
        //  TripletexOrder SyncOrder(Order order, List<OrderOverview> orderProducts);
        //  void syncOrderProducts(TripletexEntity order, List<OrderOverview> orderProducts);

        Task<int> GetLastInvoiceNumber();
        Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);

        Task SyncOrderFromTripletex(TripletexOrderWithLines tripletexOrder);
        Task DeleteOrder(Order order);
        Task DeleteOrderProduct(OrderOverview orderProduct);
        Task<bool> SubscribeToEvents(string domain);
        Task<bool> SubscribeToProductEvents(string domain);
        Task<string> ListAllSubscribedEvents();
        Task SyncCustomerFromTripletex(TripletexCustomer tripletexObj);
        Task SyncProductFromTripletex(TripletexSupplierProductWithAccount tripletexObj, IEnumerable<DTO_CustomerSimplifiedModelWithTripletexId> allCustomers);
        Task<bool> SyncContactByCustomer(TripletexContact tripletexContact);
        Task SyncAllCustomersFromTripletex(bool sync_only_new);
        Task SyncAllSuppliersFromTripletex(bool sync_only_new);
        Task SyncAllOrdersFromTripletex();
        Task SyncAllProductsFromTripletex(bool sync_only_new);
        Task BulkSyncProductsToTripletex();
        Task SyncAllUnitFromTripletex();
        Task<bool> SyncAllProjectsFromTripletex();
        Task SyncAllEmployees();
        Task DeleteASubscription(int id);
        Task<string> DownloadSupplierInoicePdf(string filePath, int invoiceId);
        Task BulkSyncCustomersAndContactsToTripletex();
        Task SyncAllProjectWorkTypesFromTripletex();
        Task<TripletexTimeEntry> SyncTimeEntry(Hour hour);
        Task DeleteTimeEntryOnNotApproved(Hour hour);
        Task<TripletexWorktype> SyncWorktypeToTripletexActivity(WorkType workType);

        Task SyncAllLedgerAccounts();
        Task SyncAllLedgerVatTypes();
    }
}
