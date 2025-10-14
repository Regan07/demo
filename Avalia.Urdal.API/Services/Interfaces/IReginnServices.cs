using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IReginnServices
    {
        Task<List<ReginnManufacturer_Manufacturer_Result>> GetManufacturers();
        Task<List<ReginnCategoryGroup_Category_Group_Result>> GetCategoryGroups();
        Task<List<ReginnCategory_Categories_Result>> GetCategories(List<int> categoryGroupIds);
        Task<List<ReginnModel_Model_Result>> GetModels(List<int> categoryIds);
        Task<List<ReginnOwnership_Ownership_Result>> GetOwnerships(int? machineId = null, string srRegistrationTag = null, string serialNumber = null);
        Task<List<ReginnMachine_Machine_Result>> GetMachines();
        Task<ReginnMachine_Machine_Result> GetMachine(int id);
        Task<ReginnMachine_Machine_Result> FindMachine(string registrationTag, string serialNumber);
        Task<ReginnMachine_Machine_Result> CreateMachine(ReginnMachineCreate_MachineData machineData);
        Task<ReginnMachine_Machine_Result> UpdateMachine(int machineId, ReginnMachineCreate_MachineData machineData);
        Task<ReginnOwnership_Ownership_Result> UpdateOwnership(ReginnOwnershipUpdate_MachineData machineData);
        Task<List<ReginnInspection_Inspection_Result>> GetInspections(int machineId);
        Task<ReginnInspection_Inspection_Result> GetInspection(string uuid);
        Task<ReginnInspection_Inspection_Result> CreateInspection(ReginnInspection_Create_Data inspectionData);
        Task<ReginnInspection_Inspection_Result> UpdateInspection(int inspectionUuid, ReginnInspection_Update_Data inspectionData);
    }
}
