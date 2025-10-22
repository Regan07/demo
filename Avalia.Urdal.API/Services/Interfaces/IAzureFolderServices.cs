using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAzureFolderServices
    {
        Task<string> GetRecordsFolderPath(int module, int recordId);
        Task<Order> SyncOrderFolder(Order obj);
        Order SyncOrderImagesFolder(Order obj);
        Task<string> SyncOrderCoBuilderFolder(string orderPath);
        Task<Customer> SyncCustomerFolder(Customer obj);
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
        Task<Inspection> SyncInspectionFolder(Inspection obj, bool dontSyncEquipmetFolder = false);
        Task<Product> SyncProductFolder(Product obj);
        Task<string> FindHseBaseFolderId();
        Task<string> FindDocumentTemplateFolderId();
        Task<InternalEquipment> SyncInternalEquipmentFolder(InternalEquipment obj);
        Task<WarehouseOrder> SyncSupplierOrderFolder(WarehouseOrder obj);
        Task<Expense> SyncExpenseFolder(Expense obj);
        Task<ProductionOrder> SyncProductionOrder(ProductionOrder obj);

        Task UpdateRelatedInspectionAndDocumentsPaths(int equipmentId);
        Task UpdateRelatedProductInvoiceAttachmentPaths(int productId);
    }
}
