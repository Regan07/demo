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
        Product HandlePriceHistoryUpdateOnProductUpdate(Product oldObject, Product newObject, bool fromImport = false);
    }
}
