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
        async List<CCSheetListModel> GetCCSheetsList();
        CCSheet CreateCCSheet(CCSheet sheet);
        CCSheetWrapper GetSheetStocks(int sheetId);
        bool SaveCCSheet(CCSheetSaveModel model, string status, bool increaseEditCount);
        CCSheetItem AddNew(CCSheetItem item);
        List<CCSheetListModel> GetAvailableSheetForPWA();
    }
}
