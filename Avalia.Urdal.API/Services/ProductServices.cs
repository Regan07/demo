using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ProductServices : IProductServices
    {

        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<ProductType> _productTypeRepository;
        private readonly IDBRepository<ProductTax> _taxRepository;
        private readonly IDBRepository<ProductGroup> _groupRepository;
        private readonly IDBRepository<ProductUnit> _unitRepository;
        private readonly IDBRepository<ProductDiscount> _discountsRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;


        public ProductServices(IDBRepository<Product> productRepository,
            IDBRepository<Customer> customerRepository,
           IDBRepository<ProductType> productTypeRepository,
            IDBRepository<ProductTax> taxRepository,
            IDBRepository<ProductGroup> groupRepository,
            IDBRepository<ProductUnit> unitRepository,
            IDBRepository<ProductDiscount> discountsRepository,
            IDBRepository<ProductPriceHistory> productPriceHistoryRepository,
            IAuthServices authServices,
            ILoggerManager logger)
        {
            _productRepository = productRepository;
            _customerRepository = customerRepository;
            _productTypeRepository = productTypeRepository;
            _taxRepository = taxRepository;
            _groupRepository = groupRepository;
            _unitRepository = unitRepository;
            _discountsRepository = discountsRepository;
            _productPriceHistoryRepository = productPriceHistoryRepository;
            _authServices = authServices;
            _logger = logger;
        }

        public void ImportProducts(string filePath)
        {
            var products = ExtractDataFromXlsx(filePath);
            var userId = _authServices.GetUserId();
            Task.Run(() => importProducts(products, userId));
        }


        public void HandlePriceHistoryUpdateOnProductUpdate(Product oldObject, Product newObject, int userId, bool isFromImport = false)
        {
            bool canCreatePriceHistory = false;
            if (oldObject == null) canCreatePriceHistory = true;
            else if (oldObject.NetPrice != newObject.NetPrice || oldObject.SalePrice != newObject.SalePrice) canCreatePriceHistory = true;
            
            if (canCreatePriceHistory)
            {
                ProductPriceHistory productPriceHistory = new ProductPriceHistory();
                productPriceHistory.ProductId = newObject.Id;
                productPriceHistory.UpdatedBy = _authServices.GetUserId();
                productPriceHistory.DateOn = DateTime.Now;
                productPriceHistory.WayOfUpdate = isFromImport ? Constants.PRODUCT_PRICE_IMPORT_BY_IMPORT : Constants.PRODUCT_PRICE_IMPORT_BY_DIRECT_UPDATE;
                productPriceHistory.NetPrice = newObject.NetPrice;
                productPriceHistory.SalePrice = newObject.SalePrice;

                _productPriceHistoryRepository.Add(productPriceHistory);
            }
        }

        private void importProducts(List<Product> products, int userId)
        {
            var existingObjs = _productRepository.GetAll();
            var allDiscounts = _discountsRepository.GetAll();
            var defaultType = getDefaultType();
            var defaultUnit = getDefaultUnit();
            var defaultGroup = getDefaultGroup();
            var defaultTax = getDefaultTax();

            _logger.LogInfo("Products count = " + products.Count);
            foreach (var product in products)
            {

                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == product.Id);
                    Product oldProductObj = null;
                    if (existingObj != null) oldProductObj = CommonHelper.Clone(existingObj);
                    if (existingObj == null)
                    {
                        existingObj = new Product();
                        existingObj.IsActive = true;
                    }
                    
                    if (product.TypeId != null && product.TypeId != 0)
                    {
                        existingObj.TypeId = product.TypeId;
                    }
                    else
                    {
                        existingObj.TypeId = defaultType;
                    }

                    if (product.ProductTax_Id != null && product.ProductTax_Id != 0)
                    {
                        existingObj.ProductTax_Id = product.ProductTax_Id;
                    }
                    else
                    {
                        existingObj.ProductTax_Id = defaultTax;
                    }

                    if (product.Group_Id != null && product.Group_Id != 0)
                    {
                        existingObj.Group_Id = product.Group_Id;
                    }
                    else
                    {
                        existingObj.Group_Id = defaultGroup;
                    }

                    if (product.UnitId != null && product.UnitId != 0)
                    {
                        existingObj.UnitId = product.UnitId;
                    }
                    else
                    {
                        existingObj.UnitId = defaultUnit;
                    }

                    existingObj.Name = product.Name;
                    existingObj.Number = product.Number;
                    existingObj.Barcode = product.Barcode;
                    existingObj.NetPrice = product.NetPrice;
                    existingObj.SalePrice = product.SalePrice;
                    existingObj.Description = product.Description;
                    existingObj.Comment = product.Comment;
                    existingObj.Package_Qty = product.Package_Qty;
                    existingObj.Supplier_Id = product.Supplier_Id;
                    existingObj.Tax = product.Tax;
                    existingObj.Is_Rate = product.Is_Rate;
                    existingObj.IsActive = product.IsActive;
                    existingObj.CoBuilder_GTIN = product.CoBuilder_GTIN;

                    if (existingObj.Id == 0)
                    {
                        existingObj = _productRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj = _productRepository.Update(existingObj);
                    }

                    // price history syncing
                    HandlePriceHistoryUpdateOnProductUpdate(oldProductObj, existingObj, userId, true);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ImportProducts - P.No:{product.Number} -{ex.ToString()}");
                }
            }
        }

        private int getDefaultType()
        {
            int id = 0;
            var defaultObj = _productTypeRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            //if (defaultObj == null)
            //{
            //    defaultObj = _productTypeRepository.GetSingle(x => x.Id != 0);
            //}
            if (defaultObj != null)
            {
                id = defaultObj.Id;
            }
            return id;
        }

         private int getDefaultUnit()
        {
            int id = 0;
            var defaultObj = _unitRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            //if (defaultObj == null)
            //{
            //    defaultObj = _unitRepository.GetSingle(x => x.Id != 0);
            //}
            if (defaultObj != null)
            {
                id = defaultObj.Id;
            }
            return id;
        }

        private int getDefaultGroup()
        {
            int id = 0;
            var defaultObj = _groupRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            //if (defaultObj == null)
            //{
            //    defaultObj = _groupRepository.GetSingle(x => x.Id != 0);
            //}
            if (defaultObj != null)
            {
                id = defaultObj.Id;
            }
            return id;
        }

        private int getDefaultTax()
        {
            int id = 0;
            var defaultObj = _taxRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            //if (defaultObj == null)
            //{
            //    defaultObj = _taxRepository.GetSingle(x => x.Id != 0);
            //}
            if (defaultObj != null)
            {
                id = defaultObj.Id;
            }
            return id;
        }

        public string ExportProductsAsXlsx(int? type_id, int? group_id)
        {
            var products = _productRepository.GetAll();
            if (type_id != null && type_id != 0)
            {
                products = products.Where(x => x.TypeId != null && x.TypeId == type_id).ToList();
            }
            if (group_id != null && group_id != 0)
            {
                products = products.Where(x => x.Group_Id != null && x.Group_Id == group_id).ToList();
            }
            return ConstructXlsx(products);
        }

        //public string ExportProductsAsCsv(int? manufacturer_id, int? category_id)
        //{
        //    var products = _productRepository.GetAll();
        //    if (manufacturer_id != null && manufacturer_id != 0)
        //    {
        //        products = products.Where(x => x.Manufacturer_Id != null && x.Manufacturer_Id == manufacturer_id).ToList();
        //    }
        //    if (category_id != null && category_id != 0)
        //    {
        //        products = products.Where(x => x.CategoryId != null && x.CategoryId == category_id).ToList();
        //    }
        //    return ConstructCSVWithProducts(products);
        //}

        public string ExportProductsAsXlsx(List<int> ids)
        {
            var products = _productRepository.GetMultiple(x => ids.Contains(x.Id));
            return ConstructXlsx(products);
        }

        //public string ExportProductsAsCsv(List<int> ids)
        //{
        //    var products = _productRepository.GetMultiple(x => ids.Contains(x.Id));
        //    return ConstructCSVWithProducts(products);
        //}

        private string ConstructXlsx(List<Product> products)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Produkter_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Products");

                int row = 0;

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = nameof(Product.Id);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Nummer";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Navn";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Strekkode";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Nettopris";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Salgspris";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Avgift";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "MVA sats";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Gruppe";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Enhet";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Produkttype";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = "Leverandør";
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"M{row}"].Value = "Antall i pakke";
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"N{row}"].Value = "Beskrivelse";
                worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"O{row}"].Value = "Kommentar";
                worksheet.Cells[$"O{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"P{row}"].Value = "Er aktiv";
                worksheet.Cells[$"P{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"Q{row}"].Value = "Sats";
                worksheet.Cells[$"Q{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"R{row}"].Value = "Co-Builder GTIN";
                worksheet.Cells[$"R{row}"].Style.Font.Bold = true;

                var productTaxes = _taxRepository.GetAll();
                var productGroups = _groupRepository.GetAll();
                var units = _unitRepository.GetAll();
                var types = _productTypeRepository.GetAll();
                var suppliers = _customerRepository.GetAll();

                //Hours
                foreach (var product in products)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = product.Id;
                    worksheet.Cells[$"B{row}"].Value = product.Number;
                    worksheet.Cells[$"C{row}"].Value = product.Name;
                    worksheet.Cells[$"D{row}"].Value = product.Barcode;
                    {
                        var value = Math.Round(product.NetPrice ?? 0, 2);
                        if(value != 0)
                        {
                            worksheet.Cells[$"E{row}"].Value = value;
                            worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "####.00";
                        }
                    }
                    {
                        var value = Math.Round(product.SalePrice ?? 0, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"F{row}"].Value = value;
                            worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "####.00";
                        }
                    }
                    {
                        var value = Math.Round(product.Tax ?? 0, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"G{row}"].Value = value;
                            worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "####.00";
                        }
                    }

                    var taxObj = productTaxes.FirstOrDefault(x => x.Id == product.ProductTax_Id);
                    if(taxObj != null)
                    {
                        worksheet.Cells[$"H{row}"].Value = taxObj.Percentage;
                    }
                    var groupObj = productGroups.FirstOrDefault(x => x.Id == product.Group_Id);
                    if(groupObj != null)
                    {
                        worksheet.Cells[$"I{row}"].Value = groupObj.Name;
                    }
                    var unitObj = units.FirstOrDefault(x => x.Id == product.UnitId);
                    if(unitObj != null)
                    {
                        worksheet.Cells[$"J{row}"].Value = unitObj.Name;
                    }
                    var typeObj = types.FirstOrDefault(x => x.Id == product.TypeId);
                    if(typeObj != null)
                    {
                        worksheet.Cells[$"K{row}"].Value = typeObj.Name;
                    }
                    var supplierObj = suppliers.FirstOrDefault(x => x.Id == product.Supplier_Id);
                    if(supplierObj != null)
                    {
                        worksheet.Cells[$"L{row}"].Value = supplierObj.Name;
                    }
                    
                    worksheet.Cells[$"M{row}"].Value = product.Package_Qty;

                    worksheet.Cells[$"N{row}"].Value = product.Description;
                    worksheet.Cells[$"O{row}"].Value = product.Comment;
                    worksheet.Cells[$"P{row}"].Value = (bool)product.IsActive ? 1 : 0;
                    worksheet.Cells[$"Q{row}"].Value = product.Is_Rate ? 1 : 0;
                    worksheet.Cells[$"R{row}"].Value = product.CoBuilder_GTIN ?? String.Empty;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

     /*   private string ConstructCSVWithProducts(List<Product> listOfProducts)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "products_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".csv";
            List<ProductCSV> csvProducts = new List<ProductCSV>();
            foreach (var productItem in listOfProducts)
            {
                ProductCSV product = MapProducts(productItem);
                product.RetailPrice = (float)Math.Round(product.RetailPrice ?? 0, 2);
                product.RetailPrice_Inc_Vat = (float)Math.Round(product.RetailPrice_Inc_Vat ?? 0, 2);
                product.Weight = (float)Math.Round(product.Weight ?? 0, 2);
                product.Length = (float)Math.Round(product.Length ?? 0, 2);
                product.Width = (float)Math.Round(product.Width ?? 0, 2);
                product.Height = (float)Math.Round(product.Height ?? 0, 2);
                csvProducts.Add(product);
            }
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.Configuration.Delimiter = ",";
                csv.Configuration.TrimOptions = TrimOptions.Trim;
                csv.Configuration.HasHeaderRecord = true;
                csv.WriteRecords(csvProducts);
            }
            return filePath;
        }*/

        private List<Product> ExtractDataFromXlsx(string filePath)
        {
            List<Product> models = new List<Product>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var productTaxes = _taxRepository.GetAll();
                var productGroups = _groupRepository.GetAll();
                var units = _unitRepository.GetAll();
                var types = _productTypeRepository.GetAll();
                var suppliers = _customerRepository.GetAll();

                _logger.LogInfo("Sheets Count =" + package.Workbook.Worksheets.Count);
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    var Id = cells[$"A{row}"].Text;
                    var number = cells[$"B{row}"].Text;
                    var name = cells[$"C{row}"].Text;
                    if (!string.IsNullOrEmpty(number))
                    {
                        Product model = new Product();
                        
                        {
                            //Id
                            var value = Id;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                model.Id = parsedValue;
                            }
                        }
                        {
                            //number
                            model.Number = number;
                        }
                        {
                            //Name
                            model.Name = name;
                        }
                        {
                            //BarCode
                            var value = cells[$"D{row}"].Text;
                            model.Barcode = value;
                        }
                        {
                            //NetPrice
                            var value = cells[$"E{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            float parsedValue = 0;
                            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.NetPrice = parsedValue;
                            }
                        }
                        {
                            //SalePrice
                            var value = cells[$"F{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            float parsedValue = 0;
                            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.SalePrice = parsedValue;
                            }
                        }
                        {
                            //Tax
                            var value = cells[$"G{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Tax = parsedValue;
                            }
                        }
                        {
                            //ProductTax_Id
                            var value = cells[$"H{row}"].Text.Trim();
                            if (!string.IsNullOrEmpty(value))
                            {
                                float parsedValue = 0;
                                if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                                {

                                }
                                var obj = productTaxes.FirstOrDefault(x => x.Percentage == parsedValue);
                                if (obj != null)
                                {
                                    model.ProductTax_Id = obj.Id;
                                }
                                else
                                {
                                    throw new Exception($"No such tax found: {value}");
                                }
                            }

                        }
                        {
                            //Group_Id
                            var value = cells[$"I{row}"].Text.Trim();
                            int group_Id = 0;
                            if (int.TryParse(value, out group_Id))
                            {
                                var obj = productGroups.FirstOrDefault(x => x.Id == group_Id);
                                if (obj != null)
                                {
                                    model.Group_Id = obj.Id;
                                }
                                else
                                {
                                    throw new Exception($"No such group found: {value}");
                                }
                            }
                        }
                        {
                            //UnitId
                            var value = cells[$"J{row}"].Text.Trim();
                            int unitId = 0;
                            if (int.TryParse(value, out unitId))
                            {
                                var obj = units.FirstOrDefault(x => x.Id == unitId);
                                if (obj != null)
                                {
                                    model.UnitId = obj.Id;
                                }
                                else
                                {
                                    throw new Exception($"No such unit found: {value}");
                                }
                            }
                        }
                        {
                            //TypeId
                            var value = cells[$"K{row}"].Text.Trim();
                            int types_id = 0;
                            if (int.TryParse(value, out types_id))
                            {
                                var obj = types.FirstOrDefault(x => x.Id == types_id);
                                if (obj != null)
                                {
                                    model.TypeId = obj.Id;
                                }
                                else
                                {
                                    throw new Exception($"No such product type found: {value}");
                                }
                            }
                        }

                        {
                            //Supplier_Id
                            var value = cells[$"L{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                var obj = suppliers.FirstOrDefault(x => x.Name == value);// It is old one and not working properly 
                                if (obj == null)//with trim
                                {
                                    obj = suppliers.FirstOrDefault(x => x.Name == value.Trim());// It is old one and not working properly 
                                }
                                if (obj != null)
                                {
                                    model.Supplier_Id = obj.Id;
                                }
                                else
                                {
                                    throw new Exception($"No such supplier found: {value}");
                                }
                            }
                        }
                        {
                            //Package_Qty
                            var value = cells[$"M{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                if (value.Contains(","))
                                {
                                    value = value.Replace(",", ".");
                                }
                                int parsedValue = 0;
                                if (int.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                                {
                                    model.Package_Qty = parsedValue;
                                }
                            }
                        }
                        {
                            //Description
                            var value = cells[$"N{row}"].Text;
                            model.Description = value;
                        }
                        {
                            //Comment
                            var value = cells[$"O{row}"].Text;
                            model.Comment = value;
                        }
                        {
                            //Comment
                            var value = cells[$"P{row}"].Text;
                            if (string.IsNullOrEmpty(value))
                            {
                                model.IsActive = false;
                            }
                            else if (value == "0")
                            {
                                model.IsActive = false;
                            }
                            else if (value == "1")
                            {
                                model.IsActive = true;
                            }
                        }
                        {
                            //Comment
                            var value = cells[$"Q{row}"].Text;
                            if (string.IsNullOrEmpty(value))
                            {
                                model.Is_Rate = false;
                            }
                            else if (value == "0")
                            {
                                model.Is_Rate = false;
                            }
                            else if (value == "1")
                            {
                                model.Is_Rate = true;
                            }
                        }
                        {
                            //CoBuilder_GTIN
                            var value = cells[$"R{row}"].Value;
                            var textValue = cells[$"R{row}"].Text;
                            if (value != null)
                            {
                                model.CoBuilder_GTIN = value.ToString();
                            }
                            else if (!string.IsNullOrEmpty(textValue))
                            {
                                model.CoBuilder_GTIN = textValue;
                            }
                        }

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return models;
        }

       /* private ProductCSV MapProducts(Product product)
        {
            ProductCSV productCSV = new ProductCSV();
            productCSV.Id = product.Id;
            productCSV.Name = product.Name;
            productCSV.Number = product.Number;
            productCSV.Model = product.Model;
            productCSV.Sku_Code = product.Sku_Code;
            productCSV.Description = product.Description;
            productCSV.BarCode = product.BarCode;
            productCSV.NetPrice = product.NetPrice;
            productCSV.RetailPrice = product.RetailPrice;
            productCSV.RetailPrice_Inc_Vat = product.RetailPrice_Inc_Vat;
            productCSV.CategoryId = product.CategoryId;
            productCSV.Manufacturer_Id = product.Manufacturer_Id;
            productCSV.Weight = product.Weight;
            productCSV.Length = product.Length;
            productCSV.Width = product.Width;
            productCSV.Height = product.Height;
            productCSV.Min_Qty = product.Min_Qty;
            productCSV.Keyword = product.Keyword;
            productCSV.Meta_Title = product.Meta_Title;
            productCSV.Meta_Description = product.Meta_Description;
            productCSV.Meta_Keyword = product.Meta_Keyword;
            productCSV.ProductTax_Id = product.ProductTax_Id;
            return productCSV;
        }*/
    }
}

