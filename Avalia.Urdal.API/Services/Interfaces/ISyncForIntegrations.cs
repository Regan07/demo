using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISyncForIntegrations
    {
        Task<List<string>> GetEnabledIntegrations();
        Task<Customer> On_CustomerCreate(Customer customer);
        Task<Customer> On_CustomerUpdate(Customer customer, bool dontTriggerBackgroundActions = false);
        Task<Customer> On_CustomerDelete(Customer customer);
        Task<List<Customer>> On_CustomerDelete(List<Customer> customers);
        Task On_CustomerPriorityUpdate(long companyId, int oldCustomerPriority, int newCustomerPriority);

        Task<CustomerAddress> On_CustomerAddressUpdate(Customer customer, CustomerAddress customerAddress, bool dontTriggerBackgroundActions = false);
        Task<CustomerAddress> On_CustomerAddressUpdate_OnlyForTripletex(Customer customer, CustomerAddress customerAddress, bool dontTriggerBackgroundActions = false);
        Task<CustomerAddress> On_CustomerAddressDelete(CustomerAddress customerAddress);

        Task<Project> On_ProjectCreate(Project project);
        Task<Project> On_ProjectUpdate(Project project);
        Task<Project> On_ProjectDelete(Project project);

        Task<Contact> On_ContactCreate(Contact contact);
        Task<Contact> On_ContactUpdate(Contact contact);
        Task<Contact> On_ContactDelete(Contact contact);

        Task<Product> On_ProductCreate(Product product);
        Task<Product> On_ProductUpdate(Product product);
        Task<Product> On_ProductDelete(Product product);
        Task<List<Product>> On_ProductDelete(List<Product> products);
        Task<bool> On_ProductSalePriceUpdate(List<int> productIds);
        Task<bool> On_ProductUpdateAndSyncFixedPrice(List<int> productIds);

        Task<Order> On_OrderCreate(Order order, bool syncManually = false);
        Task<Order> On_OrderUpdate(Order order, bool createManually = false);
        Task<Order> On_OrderDelete(Order order);

        Task SyncOrderProducts(Order order);

        Task<Invoice> SyncInvoice(Invoice invoice);
        Task<DTO_InvoiceSimpliedModelWithErrorMessage> NotSyncedInvoiceExists();


        Task<int> GetLastInvoiceNumberFromERP();

        Task<ProductCategory> On_ProductCategoryCreate(ProductCategory productCategory);
        Task<ProductCategory> On_ProductCategoryUpdate(ProductCategory productCategory);
        Task<ProductCategory> On_ProductCategoryDelete(ProductCategory productCategory);
        Task<List<ProductCategory>> On_ProductCategoryDelete(List<ProductCategory> productCategories);

        Task<ProductGroup> On_ProductGroupCreate(ProductGroup productGroup);
        Task<ProductGroup> On_ProductGroupCategoryUpdate(ProductGroup productGroup);
        Task<ProductGroup> On_ProductGroupCategoryDelete(ProductGroup productGroup);
        Task<List<ProductGroup>> On_ProductGroupCategoryDelete(List<ProductGroup> productGroups);


        Task<bool> On_ProductImport(List<Product> product);
        Task<bool> OnStock_Update(DTO_ProductSimplifiedManageReturnAndTakeOut product, int whsIdToSyncWithSb, int whsIdToSyncWithOc);

        Task<WorkType> AddUpdateWorkTypeForIntegrations(WorkType obj);

        Task<Department> AddUpdateDepartmentForIntegration(Department obj);

        Task SyncTheApprovedHour(List<Hour> hour);
        Task RemoveTheHourEntry(List<Hour> hour);

        Task MakeSureEquipmentExtraDimension(Equipment equipment);

        Task SyncInspectionToDigiQuip(int inspectionHistoryId, Inspection inspection, string filePath, string tenantDomain);

        Task SyncAllCustomerPriorityAsCatalogs();
        Task On_DiscountGroupsDiscountUpdate(List<DiscountGroup> discountGroups);
    }
}
