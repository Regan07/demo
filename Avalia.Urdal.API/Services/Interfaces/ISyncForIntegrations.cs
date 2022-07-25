using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISyncForIntegrations
    {
        Customer On_CustomerCreate(Customer customer);
        Customer On_CustomerUpdate(Customer customer);
        Customer On_CustomerDelete(Customer customer);
        List<Customer> On_CustomerDelete(List<Customer> customers);

        CustomerAddress On_CustomerAddressUpdate(Customer customer, CustomerAddress customerAddress);

        Project On_ProjectCreate(Project project);
        Project On_ProjectUpdate(Project project);
        Project On_ProjectDelete(Project project);

        Contact On_ContactCreate(Contact contact);
        Contact On_ContactUpdate(Contact contact);
        Contact On_ContactDelete(Contact contact);

        Product On_ProductCreate(Product product);
        Product On_ProductUpdate(Product product);
        Product On_ProductDelete(Product product);
        List<Product> On_ProductDelete(List<Product> products);

        Order On_OrderCreate(Order order);
        Order On_OrderUpdate(Order order);
        Order On_OrderDelete(Order order);

        void SyncOrderProducts(int orderId, List<OrderOverview> items);

        Invoice SyncInvoice(Invoice invoice, bool forPowerOfficeCreditNote = false);
        bool NotSyncedInvoiceExists();

        WorkType AddUpdateWorkType_As_ProductInPO(WorkType obj);
    }
}
