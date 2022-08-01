using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProductServices
    {
        ProductExportResultModel ExportProductsAsXlsx(bool? isPackage, int? groupId, int? mainSupplierId);
        ProductExportResultModel ExportProductsAsXlsx(List<int> ids);
        string ExportProductSupplierPricesAsXlsx(int id);
        string ExportProductSuppliersAsXlsx(int id);
        Product HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Product oldObject, Product newObject);
        void ImportProducts(string filePath);
        void ImportProductSuppliers(string filePath);
        string ExportForCustomer(int customerId);
        void ImportSuppliersPrices(string filePath, int supplierId);
        void RecalculateProductPrices(GrossMargin margin);
    }
}
