using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IEquipmentHangfireServices
    {
        Task<string> ExportEquipmentTypesAsXlsx(string dbName, int userId, string lang);
        Task<string> ExportEquipmentCategoriesAsXlsx(string dbName, int userId, string lang);
        Task<string> ExportEquipmentModelsAsXlsx(string dbName, int userId, string lang);
        Task<string> ExportEquipmentFabricatesAsXlsx(string dbName, int userId, string lang);
        Task<string> ExportEquipmentAreasAsXlsx(string dbName, int userId, string lang);
        Task<string> ExportRefrigerantsAsXlsx(string dbName, int userId, string lang);
        Task<string> ExportEquipmentStatusListAsXlsx(string dbName, int userId, string lang);

        //
        Task ImportEquipmentTypes(string dbName, int userId, string filePath);
        Task ImportEquipmentCategories(string dbName, int userId, string filePath);
        Task ImportEquipmentModels(string dbName, int userId, string filePath);
        Task ImportEquipmentFabricates(string dbName, int userId, string filePath);
        Task ImportEquipmentAreas(string dbName, int userId, string filePath);
        Task ImportRefrigerants(string dbName, int userId, string filePath);
        Task ImportEquipmentStatusList(string dbName, int userId, string filePath);


        Task<ProductExportResultModel> ExportEquipmentsAsXlsx(string dbName, EquipmentPaginationRequest paginationRequest, int userId, string lang);

        Task ImportEquipments(string dbName, int userId, string filePath);

        Task<DynamicParameters> GetPaginateParameters(string dbName, EquipmentPaginationRequest paginationRequest);
        Task Hangfire_InsertChangeLogAndRunProcedureToUpdateEquipmentPaginationView(string dbName, List<int> equipmentIds);

        Task SyncEquipmentsToErp(string dbName, List<int> equipment_ids);

        Task BulkSyncAllEquipmentToErp(string dbName, bool sync_only_failed);
    }
}
