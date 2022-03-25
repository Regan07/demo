using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointFolderServices
    {
        Order SyncOrderFolder(Order obj);
        Order SyncOrderImagesFolder(Order obj);
        Order SyncOrderCoBuilderFolder(Order obj);
        Customer SyncCustomerFolder(Customer obj);
        Equipment SyncEquipmentFolder(Equipment obj);
        Building SyncBuildingFolder(Building obj);
        ChemicalList SyncChemicalListFolder(ChemicalList obj);
        Expertise SyncExpertiseFolder(Expertise obj);
        Event SyncEventsFolder(Event obj);
        User SyncEmployeeFolder(User obj);
        Project SyncProjectFolder(Project obj);
        Offer SyncOfferFolder(Offer obj);
        string findHseBaseFolderId();
    }
}
