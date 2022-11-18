using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICCSheetServices
    {
        Task<List<CCSheetListModel>> GetCCSheetsList();
        Task<CCSheet> CreateCCSheet(CCSheet sheet);
        Task<CCSheetWrapper> GetSheetStocks(int sheetId);
        Task<bool> SaveCCSheet(CCSheetSaveModel model, string status, bool increaseEditCount);
        Task<CCSheetItem> AddNew(CCSheetItem item);
        Task<List<CCSheetListModel>> GetAvailableSheetForPWA();
        Task<bool> CheckIfWeHaveAnOpenCCSheet(int productId, int warehouseId);
    }
}
