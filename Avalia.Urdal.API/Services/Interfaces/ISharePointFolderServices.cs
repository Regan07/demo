using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointFolderServices
    {
        Task<string> GetRecordsSharePoinFoldertId(int module, int recordId);
        Task<SharePointFolder> GetModuleRootFolderForCustomer(int customerId, int moduleId);
        Task<Order> SyncOrderFolder(Order obj);
        Task MoveFolderToCustomerFolder(int newCustomerId, string folderId, int moduleId);
        // Task<Order> SyncOrderImagesFolder(Order obj);
        Task<Order> SyncOrderCoBuilderFolder(Order obj);
        Task<Customer> SyncCustomerFolder(Customer obj);
        Task MoveFolderToCustomerBaseFolder(string folderId);
        Task<Lead> SyncLeadFolder(Lead obj);
        Task<Equipment> SyncEquipmentFolder(Equipment obj);
        Task<ToDo> SyncTodoFolder(ToDo obj);
        Task<Building> SyncBuildingFolder(Building obj);
        Task BulkSyncBuildingFolders(List<Building> objs);
        Task BulkSyncProjectFolders(List<Project> objs);
        Task<ServiceContract> SyncServiceContractFolder(ServiceContract obj);
        Task<ChemicalList> SyncChemicalListFolder(ChemicalList obj);
        Task<Expertise> SyncExpertiseFolder(Expertise obj);
        Task<HSEProcessDiagram> SyncProcessFolder(HSEProcessDiagram obj);
        Task<Event> SyncEventsFolder(Event obj);
        Task<User> SyncEmployeeFolder(User obj);
        Task<Project> SyncProjectFolder(Project obj);
        Task<Offer> SyncOfferFolder(Offer obj);
        Task<Inspection> SyncInspectionFolder(Inspection obj);
        Task<Product> SyncProductFolder(Product obj);
        Task<string> FindHseBaseFolderId();
        Task<string> FindDocumentTemplateFolderId();

        Task<WarehouseOrder> SyncSupplierOrderFolder(WarehouseOrder obj);
        Task<InternalEquipment> SyncInternalEquipmentFolder(InternalEquipment obj);
        Task<Expense> SyncExpenseFolder(Expense obj);
        Task<ProductionOrder> SyncProductionOrderFolderAsync(ProductionOrder obj);
    }
}
