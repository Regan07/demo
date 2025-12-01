using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IReginnServices
    {
        Task<List<ReginnManufacturer_Manufacturer_Result>> GetManufacturers();
        Task<ReginnManufacturer_Manufacturer_Result> FindManufacturer(string manufacturerName);
        Task<ReginnManufacturer_Manufacturer_Result> GetManufacturer(int manufacturerId);
        Task<List<ReginnCategoryGroup_Category_Group_Result>> GetCategoryGroups();
        Task<ReginnCategoryGroup_Category_Group_Result> GetCategoryGroup(int categoryGroupId);
        Task<List<ReginnCategory_Categories_Result>> GetCategories(List<int> categoryGroupIds);
        Task<ReginnCategory_Categories_Result> GetCategory(int categoryId);
        Task<List<ReginnModel_Model_Result>> GetModels(List<int> categoryIds);
        Task<ReginnModel_Model_Result> GetModel(int modelId);
        Task<ReginnModel_Model_Result> FindModel(string name = null);
        Task<ReginnModel_Model_Result> CreateModel(ReginnModelCreate_Data machineData);
        Task<List<ReginnOwnership_Ownership_Result>> GetOwnerships(int? machineId = null, string srRegistrationTag = null, string serialNumber = null);
        Task<ReginnOwnership_Ownership_Result> UpdateOwnership(int machineId, string machineOwnershipVatId);
        Task<List<ReginnMachine_Machine_Result>> GetMachines();
        Task<ReginnMachine_Machine_Result> GetMachine(int machineId);
        Task<ReginnMachine_Machine_Result> FindMachine(string srRegistrationTag, string serialNumber);
        Task<ReginnMachine_Machine_Result> CreateMachine(ReginnMachineCreate_MachineData machineData);
        Task<ReginnMachine_Machine_Result> CreateMachineFromEquipment(int id, string barcode, string serialNumber, string modelName, string fabricateName);
        Task<ReginnMachine_Machine_Result> UpdateMachine(int machineId, ReginnMachineCreate_MachineData machineData);
        Task<List<ReginnInspection_Inspection_Result>> GetInspections(int machineId);
        Task<ReginnInspection_Inspection_Result> GetInspection(string uuid);
        Task<ReginnInspection_Inspection_Result> CreateInspection(int machineId, ReginnInspection_Create_Data inspectionData);
        Task<ReginnInspection_Inspection_Result> UpdateInspection(int inspectionUuid, ReginnInspection_Update_Data inspectionData);
        Task<ReginnInspectionReport_File> GetInspectionReport(string uuid);
        Task<ReginnInspectionReport_File> UpdateInspectionReport(ReginnInspectionReport_Update_Data formData);
        Task<Inspection> CreateInspectionAndReport(string domain, int inspectionHistoryId, Inspection inspection, string filePath);
        Task<Equipment> SyncEquipment(string tenantDomain, Equipment equipment, EquipmentModel model, EquipmentFabricate fabricateObj);
    }
}
