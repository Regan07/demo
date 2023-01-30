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
        Task<ProductExportResultModel> ExportProductsAsXlsx(bool? isPackage, int? groupId, int? mainSupplierId);
        Task<ProductExportResultModel> ExportProductsAsXlsx(List<int> ids);
        Task<string> ExportProductSupplierPricesAsXlsx(int id);
        Task<string> ExportProductSuppliersAsXlsx(int id);
        Task<Product> HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Product oldObject, Product newObject, string wayOfUpdate);
        Task ImportProducts(string filePath);
        Task ImportProductSuppliers(string filePath);
        Task<string> ExportForCustomer(int customerId);
        Task ImportSuppliersPrices(string filePath, int supplierId);
        Task RecalculateProductPrices(GrossMargin margin);
        Task UpdateAllProductsOnCurrencyUpdate(Currency currency);
    }
}
