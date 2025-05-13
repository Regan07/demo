using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICCSheetServices
    {
        Task<List<CCSheetListModel>> GetCCSheetsList();
        Task<CCSheet> CreateCCSheet(CCSheet sheet);
        Task<CCSheetWrapper> GetSheetStocks(int sheetId);
        Task<CCSheetItemViewModel> FindCCSheetItemFromPWA(int sheetId, CCSheetItemsFilter ccsheetItemsFilter);
        Task<CCSheetWrapper> GetSheetView(int sheetId);
        Task<bool> SaveCCSheet(CCSheetSaveModel model, string status, bool increaseEditCount);
        Task<CCSheetItem> AddNew(CCSheetItem item);
        Task<List<CCSheetListModel>> GetAvailableSheetForPWA();
        Task<bool> CheckIfWeHaveAnOpenCCSheet(int productId, int warehouseId);
        Task<string> GenerateExcel(int ccsheet_id, Excel_File_Options excel_File_Options);
        Task AddCCSheetCountHistory(CCSheetItem ccsheetItem);
    }
}
