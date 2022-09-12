using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointFolderServices
    {
        string GetRecordsSharePoinFoldertId(int module, int recordId);
        Dictionary<string, object> GetSharepointModuleFieldValues(int module, int recordId, Dictionary<string, string> properties);
        Order SyncOrderFolder(Order obj);
        Order SyncOrderImagesFolder(Order obj);
        Order SyncOrderCoBuilderFolder(Order obj);
        Customer SyncCustomerFolder(Customer obj);
        Equipment SyncEquipmentFolder(Equipment obj);
        InternalEquipment SyncInternalEquipmentFolder(InternalEquipment obj);
        ToDo SyncTodoFolder(ToDo obj);
        Building SyncBuildingFolder(Building obj);
        void BulkSyncBuildingFolders(List<Building> objs);
        void BulkSyncProjectFolders(List<Project> objs);
        ChemicalList SyncChemicalListFolder(ChemicalList obj);
        Expertise SyncExpertiseFolder(Expertise obj);
        Event SyncEventsFolder(Event obj);
        User SyncEmployeeFolder(User obj);
        Project SyncProjectFolder(Project obj);
        Offer SyncOfferFolder(Offer obj);
        string findHseBaseFolderId();
    }
}
