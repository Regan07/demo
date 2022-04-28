using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProductServices
    {
        string ExportProductsAsXlsx(List<int> ids);
        string ExportProductsAsXlsx(int? type_id, int? group_id);
        void ImportProducts(string filePath);
        void HandlePriceHistoryUpdateOnProductUpdate(Product oldObject, Product newObject, int userId, bool fromImport = false);
    }
}
