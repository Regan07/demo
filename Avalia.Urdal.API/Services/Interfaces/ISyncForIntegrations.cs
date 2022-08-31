using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISyncForIntegrations
    {
        Task<Customer> On_CustomerCreate(Customer customer);
        Task<Customer> On_CustomerUpdate(Customer customer);
        Customer On_CustomerDelete(Customer customer);
        List<Customer> On_CustomerDelete(List<Customer> customers);

        Task<CustomerAddress> On_CustomerAddressUpdate(Customer customer, CustomerAddress customerAddress);

        Task<Project> On_ProjectCreate(Project project);
        Task<Project> On_ProjectUpdate(Project project);
        Project On_ProjectDelete(Project project);

        Task<Contact> On_ContactCreate(Contact contact);
        Task<Contact> On_ContactUpdate(Contact contact);
        Contact On_ContactDelete(Contact contact);

        Task<Product> On_ProductCreate(Product product);
        Task<Product> On_ProductUpdate(Product product);
        Product On_ProductDelete(Product product);
        List<Product> On_ProductDelete(List<Product> products);

        Order On_OrderCreate(Order order);
        Task<Order> On_OrderUpdate(Order order);
        Order On_OrderDelete(Order order);

        void SyncOrderProducts(int orderId, List<OrderOverview> items);

        Task<Invoice> SyncInvoice(Invoice invoice);
        Task<bool> NotSyncedInvoiceExists();

        Task<WorkType> AddUpdateWorkType_As_ProductInPO(WorkType obj);
    }
}
