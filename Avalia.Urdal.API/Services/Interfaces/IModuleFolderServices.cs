using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IModuleFolderServices
    {
        Task<int> GetDMSType();
        Task<string> GetRecordsSharePoinFoldertId(int module, int recordId);
        Task<bool> RenameFolderAsDeleted(int module, int recordId);
        Task<Dictionary<string, object>> GetSharepointModuleFieldValues(int module, int recordId, Dictionary<string, string> properties, int parentModuleId = 0, int parentRecordId = 0, int userId = 0);
        Task<Order> SyncOrderFolder(Order obj);
        Task MoveFolderToCustomerFolder(int customerId, string folderId, int moduleId);
        //Task<Order> SyncOrderImagesFolder(Order obj);
        Task<Order> SyncOrderCoBuilderFolder(Order obj);
        Task MoveLeadToCustomerBaseFolder(Lead lead, Customer customer);
        Task<Customer> SyncCustomerFolder(Customer obj);
        Task<Lead> SyncLeadFolder(Lead obj);
        Task<Equipment> SyncEquipmentFolder(Equipment obj);
        Task<ToDo> SyncTodoFolder(ToDo obj);
        Task<Building> SyncBuildingFolder(Building obj);
        Task<ServiceContract> SyncServiceContractFolder(ServiceContract obj);
        Task BulkSyncBuildingFolders(List<Building> objs);
        Task BulkSyncProjectFolders(List<Project> objs);
        Task<ChemicalList> SyncChemicalListFolder(ChemicalList obj);
        Task<Expertise> SyncExpertiseFolder(Expertise obj);
        Task<HSEProcessDiagram> SyncProcessFolder(HSEProcessDiagram obj);
        Task<Event> SyncEventsFolder(Event obj);
        Task<User> SyncEmployeeFolder(User obj);
        Task<Project> SyncProjectFolder(Project obj);
        Task<Offer> SyncOfferFolder(Offer obj);
        Task<Inspection> SyncInspectionFolder(Inspection obj);
        Task<string> FindHseBaseFolderId();
        Task<string> SyncDocumentTemplateFolder();
        Task<InternalEquipment> SyncInternalEquipmentFolder(InternalEquipment obj);
        Task<WarehouseOrder> SyncSupplierOrderFolder(WarehouseOrder obj);
        Task<Expense> SyncExpenseFolder(Expense obj);
        List<SharePointField> GetModuleFieldsByModule(int module);
        Task<ProductionOrder> SyncProductionOrder(ProductionOrder obj);
        Task<string> ReplacePlaceholdersByCustomScript(string customScriptRef, int module, int recordId, string content);

        Task<bool> SyncEquipmentRelatedInspectionAndDocumentsPaths(int equipmentId);
    }
}
