using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Helpers;
using Dapper;

namespace Avalia.Urdal.API.Services
{
    public class OfferOrderOverviewService : IOfferOrderOverviewService
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly IDBRepository<OfferStatusList> _offerStatusRepo;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<ProductUnit> _unitsRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOrderOverviewRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<EquipmentProduct> _equipmentProductsRepository;
        private readonly IDBRepository<OfferProduct> _offerProductsRepository;
        private readonly IDBRepository<OfferEarningAndDiscount> _offerEarningAndDiscountRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSaleTypesRepository;
        private readonly IDBRepository<ProductOfferAttachment> _productOfferAttachmentRepository;
        private readonly IDBRepository<OfferAttachmentFile> _offerAttachmentRepository;
        private readonly IDBRepository<ProductPackage> _productPackagesRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountsRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<OfferHourPricing> _offerHourPricingRepository;
        private readonly IDBRepository<SalesAccount> _saleAccountRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<ServiceContractFixedPriceAgreement> _serviceContractFixedPriceAgreementRepository;
        private readonly IDBRepository<CustomerNetPrice> _customerNetPriceRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private readonly IDBRepository<CodeGeneratedMaterial> _codeGeneratedRepository;
        private readonly IDBRepository<ProductAdditionalPrice> _productAdditionalPriceRepository;
        private readonly IDBRepository<ProductAlternative> _productAlternativeRepository;
        private readonly IAuthServices _authServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        public OfferOrderOverviewService(
            IConfiguration configuration,
            IDBRepository<Offer> offersRepository,
            IDBRepository<OfferStatusList> offerStatusRepo,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<OfferOrderOverview> offerOrderOverviewRepository,
            IDBRepository<ProductTax> productTaxRepository,
            IDBRepository<ProductUnit> unitsRepository,
            IDBRepository<EquipmentProduct> equipmentProductsRepository,
            IDBRepository<OfferProduct> offerProductsRepository,
            IDBRepository<OfferEarningAndDiscount> offerEarningAndDiscountRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<SalesAccount> salesAccountsRepository,
            IDBRepository<CustomerSaleType> customerSaleTypesRepository,
            IDBRepository<ProductOfferAttachment> productOfferAttachmentRepository,
            IDBRepository<OfferAttachmentFile> offerAttachmentRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<ProductPackage> productPackagesRepository,
            IDBRepository<OfferHourPricing> offerHourPricingRepository,
            IDBRepository<SalesAccount> saleAccountRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<ServiceContractFixedPriceAgreement> serviceContractFixedPriceAgreementRepository,
            IDBRepository<CustomerNetPrice> customerNetPriceRepository,
            IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
            IDBRepository<CodeGeneratedMaterial> codeGeneratedRepository,
            IDBRepository<ProductAdditionalPrice> productAdditionalPriceRepository,
            IDBRepository<ProductAlternative> productAlternativeRepository,
            IAuthServices authServices,
            IOrderOverviewServices orderOverviewServices,
            IDBProcedureRepository dBProcedureRepository)
        {
            _configuration = configuration;
            _offersRepository = offersRepository;
            _offerStatusRepo = offerStatusRepo;
            _usersRepository = usersRepository;
            _departmentRepository = departmentRepository;
            _customersRepository = customersRepository;
            _productsRepository = productsRepository;
            _offerOrderOverviewRepository = offerOrderOverviewRepository;
            _productTaxRepository = productTaxRepository;
            _unitsRepository = unitsRepository;
            _equipmentProductsRepository = equipmentProductsRepository;
            _offerProductsRepository = offerProductsRepository;
            _offerEarningAndDiscountRepository = offerEarningAndDiscountRepository;
            _currencyRepository = currencyRepository;
            _salesAccountsRepository = salesAccountsRepository;
            _customerSaleTypesRepository = customerSaleTypesRepository;
            _productOfferAttachmentRepository = productOfferAttachmentRepository;
            _offerAttachmentRepository = offerAttachmentRepository;
            _productSupplierRepository = productSupplierRepository;
            _offerHourPricingRepository = offerHourPricingRepository;
            _saleAccountRepository = saleAccountRepository;
            _serviceContractRepository = serviceContractRepository;
            _serviceContractFixedPriceAgreementRepository = serviceContractFixedPriceAgreementRepository;
            _customerNetPriceRepository = customerNetPriceRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
            _codeGeneratedRepository = codeGeneratedRepository;
            _productAdditionalPriceRepository = productAdditionalPriceRepository;
            _productAlternativeRepository = productAlternativeRepository;

            _productPackagesRepository = productPackagesRepository;
            _authServices = authServices;
            _orderOverviewServices = orderOverviewServices;
            _dBProcedureRepository = dBProcedureRepository;
        }

        public void AdddOrUpdateFromHour(List<Hour> hours)
        {
            throw new NotImplementedException();
        }

        public void AddFromInvoiceItems(List<InvoiceItem> invoiceItems)
        {
            throw new NotImplementedException();
        }

        public void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int offer_id)
        {
            throw new NotImplementedException();
        }

        private async Task autoAddProductAttachmentsAsOfferAttachments(int offerId, List<int> productIds)
        {
            if (productIds != null && productIds.Any())
            {
                var productAttachments = await _productOfferAttachmentRepository.GetMultiple(x => productIds.Contains(x.ProductId));
                if (productAttachments != null && productAttachments.Any())
                {
                    var existingAttachments = await _offerAttachmentRepository.GetMultiple(x => x.Offer_Id == offerId);
                    foreach (var item in productAttachments)
                    {
                        var attachmentExists = existingAttachments.FirstOrDefault(x => x.FilePath == item.FileStorageReference);
                        if (attachmentExists == null)
                        {
                            OfferAttachmentFile invoiceAttachment = new OfferAttachmentFile();
                            invoiceAttachment.Offer_Id = offerId;
                            invoiceAttachment.FileName = item.FileName;
                            invoiceAttachment.FilePath = item.FileStorageReference;
                            invoiceAttachment = await _offerAttachmentRepository.Add(invoiceAttachment);
                        }
                    }
                }
            }
        }
        public async Task<bool> UpdateCommentFromPackageContents(int materialId, int count)
        {
            List<OfferOrderOverview> childRecords = new List<OfferOrderOverview>();
            var materialObj = await _offerOrderOverviewRepository.GetById(materialId);
            var units = await _unitsRepository.GetAll();
            if (materialObj != null && materialObj.IsPackage == true)
            {
                var orderMaterials = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == materialObj.Offer_Id);
                allChildrenForParent(orderMaterials.ToList(), materialObj, childRecords);

                string contentComments = string.Empty;
                var contents = childRecords.Take(count).ToList();
                if (contents.Any())
                {
                    for (int i = 0; i < contents.Count; i++)
                    {
                        var item = contents[i];
                        var unitObj = units.FirstOrDefault(x => x.Id == item.Unit_Id);
                        string unitName = string.Empty;
                        if (unitObj != null)
                        {
                            unitName = unitObj.Name;
                        }

                        contentComments += $"{CommonHelper.FormatNumberToNorwegianFormat(item.Qty ?? 0)} {unitObj?.Name} {item.Description}";

                        if (i < contents.Count - 1)
                        {
                            contentComments += "\n";
                        }
                    }

                    materialObj.Comments += string.IsNullOrEmpty(materialObj.Comments) ? contentComments : $"\n{contentComments}";
                    await _offerOrderOverviewRepository.Update(materialObj);
                    return true;
                }
            }
            return false;
        }

        public async Task AddOrUpdateFromProduct(List<OfferProduct> orderProducts, HoseModel hoseModel, bool fromVismaLakksSync = false)
        {
            if (orderProducts != null && orderProducts.Any())
            {
                var orderProductIds = orderProducts.Select(x => x.ProductId ?? 0).Where(x => x > 0).ToList();

                int offerId = orderProducts.FirstOrDefault().OrderId;
                var offerObj = await _offersRepository.GetById(offerId);
                CustomerSaleType customerSaleTypeObj = null;
                if (offerObj != null && offerObj.Customer_Id != 0)
                {
                    var customerObj = await _customersRepository.GetById(offerObj.Customer_Id ?? 0);
                    if (customerObj != null && customerObj.SaleTypeId != null && customerObj.SaleTypeId > 0)
                    {
                        customerSaleTypeObj = await _customerSaleTypesRepository.GetById(customerObj.SaleTypeId ?? 0);
                    }
                }

                var item = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
                var orderOverviews = item.ToList();

                SalesAccount defaultSaleAccount = await _salesAccountsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                var allProductTaxes = await _productTaxRepository.GetAll();

                ProductTax defaultVat = null;
                if (defaultSaleAccount != null && defaultSaleAccount.VatId != null && defaultSaleAccount.VatId != 0)
                {
                    defaultVat = allProductTaxes.FirstOrDefault(x => x.Id == (int)defaultSaleAccount.VatId);
                }

                var defaultUnit = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

                // Get currency exchange rate & apply the calculation!
                decimal exchangeRate = await getExchangeRate(offerObj);

                var fixedSalePriceItems = await _offerHourPricingRepository.GetMultiple(x => x.OfferId == offerId);

                foreach (var orderProduct in orderProducts)
                {
                    // if have service contract
                    if (offerObj.ServiceContractId > 0 && offerObj.IsFixedPriceOffer == true)
                    {
                        ServiceContract serviceContractObj = await _serviceContractRepository.GetById((int)offerObj.ServiceContractId);
                        if (serviceContractObj != null)
                        {
                            List<ServiceContractFixedPriceAgreement> fixedPriceAgreements = (List<ServiceContractFixedPriceAgreement>)await _serviceContractFixedPriceAgreementRepository.GetMultiple(x => x.ServiceContractId == serviceContractObj.Id);
                            if (fixedPriceAgreements.Any() && fixedPriceAgreements.Count > 0)
                            {
                                foreach (var fixedPriceAgreement in fixedPriceAgreements)
                                {
                                    if (fixedPriceAgreement.ProductId > 0 && orderProduct.ProductId == fixedPriceAgreement.ProductId)
                                    {
                                        orderProduct.Price = fixedPriceAgreement.CurrentPrice ?? orderProduct.Price;
                                        orderProduct.AddToFixedPriceRow = true;
                                    }
                                }
                            }
                        }
                    }

                    if (orderProduct.IsPackage)
                    {
                        // this is used when a package is added from package!
                        if (orderProduct.MainPackageId != null && orderProduct.MainPackageId != 0)
                        {
                            var parentRow = await _offerOrderOverviewRepository.GetById((int)orderProduct.MainPackageId);
                            var currentPackageChildren = orderOverviews.Where(x => x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id)).ToList();
                            if (parentRow != null)
                            {
                                int paddingIndex = (parentRow.PaddingIndex ?? 0) + 1;
                                if (paddingIndex == 1 && offerObj.IsFixedPriceOffer == true)
                                {
                                    paddingIndex++; // by default all the content will be included inside the fixedpricerow!
                                }
                                OrderIndexReference orderIndexObj = new OrderIndexReference();

                                // Only auto-calculate OrderIndex if not provided from frontend
                                if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                                {
                                    var indexData = 0;
                                    if (currentPackageChildren.Any())
                                    {
                                        indexData = currentPackageChildren.Max(x => (x.Order_Index ?? 0));
                                    }
                                    else
                                    {
                                        indexData = getLastOrderIndexOnThisPackage(offerObj.Id, orderOverviews);
                                    }

                                    int orderIndex = indexData;
                                    orderIndex = orderIndex + 1;
                                    orderIndexObj.order_index = orderIndex;
                                }
                                else
                                {
                                    // Use OrderIndex from frontend
                                    orderIndexObj.order_index = orderProduct.OrderIndex.Value;
                                }

                                await insertAllPackageContentIntoOrderOverview(orderProduct, parentRow, orderOverviews, offerObj, defaultUnit, defaultVat, defaultSaleAccount, customerSaleTypeObj, fixedSalePriceItems, exchangeRate, fromVismaLakksSync, paddingIndex, orderIndexObj, hoseModel);

                                currentPackageChildren = orderOverviews.Where(x => x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id)).ToList();
                                // Update parent package prices
                                if (currentPackageChildren != null && currentPackageChildren.Count > 0)
                                {
                                    var parentPackage = await calculateParentPackageRow(parentRow, currentPackageChildren, exchangeRate);
                                    if (parentPackage != null)
                                    {
                                        var updateItem = await _offerOrderOverviewRepository.Update(parentPackage);
                                        var index = orderOverviews.FindIndex(x => x.Id == updateItem.Id);
                                        if (index != -1)
                                        {
                                            orderOverviews[index] = updateItem;
                                        }

                                        if (parentPackage.IsPackage == true)
                                        {
                                            await updateUpperLevelPackagePrice(parentPackage, orderOverviews, exchangeRate);
                                        }
                                    }
                                }

                                var allOverviewRecords = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
                                // update order index for rest of the rows!
                                await updateOrderIndexWhenContentAdded(parentRow, allOverviewRecords.ToList());
                            }
                        }
                        else
                        {
                            OrderIndexReference orderIndexObj = new OrderIndexReference();
                            // adding a package!
                            await insertAllPackageContentIntoOrderOverview(orderProduct, null, orderOverviews, offerObj, defaultUnit, defaultVat, defaultSaleAccount, customerSaleTypeObj, fixedSalePriceItems, exchangeRate, fromVismaLakksSync, 0, orderIndexObj, hoseModel);
                        }
                    }
                    else
                    {
                        if (orderProduct.PackageId != null && orderProduct.PackageId != 0)
                        {
                            var oneOfTheRowsForPaddingIdx = await _offerOrderOverviewRepository.GetSingle(x => x.PackageId == (int)orderProduct.PackageId);
                            if (oneOfTheRowsForPaddingIdx != null)
                            {
                                orderProduct.PaddingIndex = oneOfTheRowsForPaddingIdx.PaddingIndex;
                            }
                            else
                            {
                                orderProduct.PaddingIndex = 1;
                            }

                            var parentRow = await _offerOrderOverviewRepository.GetById((int)orderProduct.PackageId);
                            var currentPackageChildren = orderOverviews.Where(x => x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id)).ToList();

                            // Only auto-calculate OrderIndex if not provided from frontend
                            if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                            {
                                var indexData = 0;
                                if (currentPackageChildren.Any())
                                {
                                    indexData = currentPackageChildren.Max(x => (x.Order_Index ?? 0));
                                }
                                else
                                {
                                    indexData = getLastOrderIndexOnThisPackage(offerObj.Id, orderOverviews);
                                }

                                int orderIndex = indexData;
                                orderIndex = orderIndex + 1;
                                orderProduct.OrderIndex = orderIndex;
                            }
                            
                            var newProduct = await constructProductFromOfferOverview(orderOverviews, orderProduct, offerObj, defaultUnit, defaultVat, defaultSaleAccount, exchangeRate, customerSaleTypeObj, fixedSalePriceItems, fromVismaLakksSync, false);
                            if (newProduct != null)
                            {
                                currentPackageChildren.Add(newProduct);
                            }
                            // calculate total prices for the package!
                            if (currentPackageChildren != null && currentPackageChildren.Count > 0)
                            {
                                var parentPackage = await calculateParentPackageRow(parentRow, currentPackageChildren, exchangeRate);
                                if (parentPackage != null)
                                {
                                    var updateItem = await _offerOrderOverviewRepository.Update(parentPackage);
                                    var index = orderOverviews.FindIndex(x => x.Id == updateItem.Id);
                                    if (index != -1)
                                    {
                                        orderOverviews[index] = updateItem;
                                    }

                                    if (parentPackage.IsPackage == true)
                                    {
                                        await updateUpperLevelPackagePrice(parentPackage, orderOverviews, exchangeRate);
                                    }
                                }
                            }

                            var allOverviewRecords = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
                            // update order index for rest of the rows!
                            await updateOrderIndexWhenContentAdded(parentRow, allOverviewRecords.ToList());
                        }
                        else
                        {
                            await constructProductFromOfferOverview(orderOverviews, orderProduct, offerObj, defaultUnit, defaultVat, defaultSaleAccount, exchangeRate, customerSaleTypeObj, fixedSalePriceItems, fromVismaLakksSync, false);
                        }
                    }
                }

                await autoAddProductAttachmentsAsOfferAttachments(offerId, orderProductIds);

                //set order index
                //SetOrderIndex(orderOverviews);

                //if (isOfferUpdated)
                //{
                //    offerObj = await _offersRepository.Update(offerObj);
                //}

                if (offerObj.IsFixedPriceOffer == true)
                {
                    // Move all the products to fixedprice row!
                    await AddAllRowsToFixedPriceRow(orderOverviews.ToList());
                }
            }
        }

        private async Task updateUpperLevelPackagePrice(OfferOrderOverview parentPackage, List<OfferOrderOverview> allOverviews, decimal exchangeRate)
        {
            // update the upper level Package!
            if (parentPackage.MainPackageId != null)
            {
                var upperParentRow = await _offerOrderOverviewRepository.GetById((int)parentPackage.MainPackageId);
                if (upperParentRow != null)
                {
                    var currentPackageChildren = allOverviews.Where(x => (x.PackageId != null && x.PackageId == upperParentRow.Id) || (x.MainPackageId != null && x.MainPackageId == upperParentRow.Id)).ToList();
                    var upperParentPackage = await calculateParentPackageRow(upperParentRow, currentPackageChildren, exchangeRate);
                    var updatedItem = await _offerOrderOverviewRepository.Update(upperParentPackage);
                    var index = allOverviews.FindIndex(x => x.Id == updatedItem.Id);
                    if (index != -1)
                    {
                        allOverviews[index] = updatedItem;
                    }
                    if (updatedItem.IsPackage == true && updatedItem.MainPackageId != null)
                    {
                        await updateUpperLevelPackagePrice(updatedItem, allOverviews, exchangeRate);
                    }
                }
            }
        }


        private async Task updateOrderIndexWhenContentAdded(OfferOrderOverview parentRow, List<OfferOrderOverview> orderOverviews)
        {
            List<OfferOrderOverview> getChildRecords = new List<OfferOrderOverview>();
            allChildrenForParent(orderOverviews.ToList(), parentRow, getChildRecords);

            var indexData = 0;
            if (getChildRecords.Any())
            {
                indexData = getChildRecords.Max(x => (x.Order_Index ?? 0));
            }
            else
            {
                indexData = getLastOrderIndexOnThisPackage(parentRow.Offer_Id, orderOverviews);
            }

            int packageMaxIndex = indexData;
            if (packageMaxIndex != -1)
            {
                var packageItemIds = getChildRecords.Select(x => x.Id).ToList();
                if (packageItemIds != null)
                {
                    packageItemIds.Add(parentRow.Id);
                    var listToBeUpdated = orderOverviews.Where(x => !packageItemIds.Contains(x.Id) && x.Order_Index >= packageMaxIndex);
                    foreach (var item in listToBeUpdated)
                    {
                        packageMaxIndex++;
                        item.Order_Index = packageMaxIndex;
                        await _offerOrderOverviewRepository.Update(item);
                    }
                }
            }
        }

        public async Task AddAllRowsToFixedPriceRow(List<OfferOrderOverview> allOrderOverviews)
        {
            var fixedPriceRows = allOrderOverviews.Where(x => x.IsFixedPriceRow == true).ToList();
            if (fixedPriceRows != null && fixedPriceRows.Any())
            {
                if (allOrderOverviews.Any())
                {
                    foreach (var fixedPriceRow in fixedPriceRows)
                    {
                        var listOfRows = new List<OfferOrderOverview>();
                        allOrderOverviews = allOrderOverviews.OrderByDescending(x => x.IsFixedPriceRow).ThenByDescending(x => x.AddToFixedPriceRow).ToList();
                        OrderIndexReference count = new OrderIndexReference() { order_index = 1 };
                        List<int> alreadySetIds = new List<int>();
                        foreach (var item in allOrderOverviews)
                        {
                            if (!alreadySetIds.Contains(item.Id))
                            {
                                if (item.IsFixedPriceRow == true)
                                {
                                    item.Order_Index = count.order_index;
                                }
                                else if (item.AddToFixedPriceRow == true)
                                {
                                    if (item.IsPackage == true)
                                    {
                                        item.MainPackageId = fixedPriceRow.Id;
                                    }
                                    else
                                    {
                                        if (item.PackageId == null || item.PackageId == 0)
                                        {
                                            item.PackageId = fixedPriceRow.Id;
                                        }
                                    }
                                    item.PaddingIndex = 1;
                                    item.AddToFixedPriceRow = true;
                                    item.Order_Index = count.order_index;
                                    count.order_index++;
                                    await updateOrderIndexToActualPackageAndContentAsync(allOrderOverviews, item.Id, count, alreadySetIds);
                                }
                                else
                                {
                                    if (item.IsPackage == true)
                                    {
                                        item.Order_Index = count.order_index;
                                        count.order_index++;
                                        await updateOrderIndexToActualPackageAndContentAsync(allOrderOverviews, item.Id, count, alreadySetIds);
                                    }
                                    else
                                    {
                                        if ((item.PackageId == null || item.PackageId == 0) && (item.MainPackageId == null || item.MainPackageId == 0))
                                        {
                                            item.Order_Index = count.order_index;
                                        }
                                        else
                                        {
                                            var getParentPackage = allOrderOverviews.Find(x => x.Id == item.PackageId && x.AddToFixedPriceRow == true);
                                            if (getParentPackage != null)
                                            {
                                                item.PaddingIndex = getParentPackage.PaddingIndex + 1;
                                            }
                                        }
                                    }
                                }
                                count.order_index++;
                                await _offerOrderOverviewRepository.Update(item);
                                alreadySetIds.Add(item.Id);
                            }
                            listOfRows.Add(item);
                        }

                        await calculateTotalCostPriceAsync(listOfRows, fixedPriceRow.Id);
                    }
                }
            }
        }

        private async Task updateOrderIndexToActualPackageAndContentAsync(List<OfferOrderOverview> allOrderOverviews, int packageId, OrderIndexReference count, List<int> alreadySetIds)
        {
            var getContents = new List<OfferOrderOverview>();
            if (packageId > 0)
            {
                var parentPackage = allOrderOverviews.Find(x => x.Id == packageId);
                getContents = allOrderOverviews.Where(x => (x.MainPackageId > 0 && x.MainPackageId == packageId) || x.PackageId == packageId).ToList();
                foreach (var item in getContents)
                {
                    item.Order_Index = count.order_index;
                    if (parentPackage != null)
                    {
                        item.PaddingIndex = parentPackage.PaddingIndex + 1;
                    }

                    await _offerOrderOverviewRepository.Update(item);

                    alreadySetIds.Add(item.Id);

                    count.order_index++;

                    if (item.MainPackageId > 0)
                    {
                        await updateOrderIndexToActualPackageAndContentAsync(allOrderOverviews, item.Id, count, alreadySetIds);
                    }
                }
            }
        }

        private async Task calculateTotalCostPriceAsync(List<OfferOrderOverview> allOrderOverviews, int fixedRowId)
        {
            var fixedRowObj = allOrderOverviews.Find(x => x.Id == fixedRowId);
            if (fixedRowObj != null)
            {
                var items = allOrderOverviews.Where(x => x.Id != fixedRowId && x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == fixedRowId) || (x.MainPackageId != null && x.MainPackageId == fixedRowId)).ToList();
                decimal? totalCost = items.Sum(x => (x.Qty * x.Net_Price));
                if (totalCost != null)
                {
                    fixedRowObj.Net_Price = totalCost;
                    fixedRowObj = DoAllSummingForOrderOverview(fixedRowObj);
                    fixedRowObj.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(fixedRowObj);
                    await _offerOrderOverviewRepository.Update(fixedRowObj);
                }
            }
        }

        public async Task CalculateTotalSalePriceForFixedPriceRow(List<OfferOrderOverview> allOrderOverviews, int fixedRowId)
        {
            var fixedRowItems = allOrderOverviews.Where(x => x.IsFixedPriceRow == true).ToList();
            if (fixedRowItems != null)
            {
                foreach (var fixedRowObj in fixedRowItems)
                {
                    var cloneFixedRow = CommonHelper.Clone(fixedRowObj);
                    int itemFixedRowId = cloneFixedRow.Id;
                    decimal? totalSalePrice = allOrderOverviews.Where(x => x.Id != itemFixedRowId && (x.PackageId != null && x.PackageId == itemFixedRowId) || (x.MainPackageId != null && x.MainPackageId == itemFixedRowId)).Sum(x => x.Sum_Ex_Vat);
                    if (totalSalePrice != null)
                    {
                        cloneFixedRow.Base_Price = totalSalePrice;
                        cloneFixedRow = DoAllSummingForOrderOverview(cloneFixedRow);
                        cloneFixedRow.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(cloneFixedRow);
                        await _offerOrderOverviewRepository.Update(cloneFixedRow);
                    }
                }
            }
        }

        /// <summary>
        /// Shifts Order_Index values of existing rows to make room for a new product being inserted at a specific position.
        /// All rows with Order_Index >= insertPosition will be incremented by 1.
        /// Uses bulk SQL update for performance.
        /// IMPORTANT: This should only be called for NEW products (Id == 0) with explicit OrderIndex from frontend.
        /// </summary>
        /// <param name="offerId">The order ID</param>
        /// <param name="insertPosition">The position where the new product will be inserted</param>
        private async Task ShiftOrderIndicesForInsertion(int offerId, int insertPosition)
        {
            if (_dBProcedureRepository != null)
            {
                // Use bulk SQL update for better performance
                // This shifts ALL existing rows with Order_Index >= insertPosition by +1
                var parameters = new DynamicParameters();
                parameters.Add("@OfferId", offerId);
                parameters.Add("@InsertPosition", insertPosition);

                string query = @"UPDATE OfferOrderOverview 
                                SET Order_Index = Order_Index + 1  
                                WHERE Offer_Id = @OfferId 
                                AND Order_Index >= @InsertPosition";
                
                await _dBProcedureRepository.ExecuteCustomScript<bool>(query, parameters);
            }
            else
            {
                // Fallback to individual updates if procedure repository not available
                var rowsToShift = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId && x.Order_Index >= insertPosition);
                if (rowsToShift != null && rowsToShift.Any())
                {
                    foreach (var row in rowsToShift)
                    {
                        row.Order_Index = (row.Order_Index ?? 0) + 1;
                        await _offerOrderOverviewRepository.Update(row);
                    }
                }
            }
        }

        #region OrderOverview Ordering
        // ===================================================================
        // COMPLETE PRODUCTION-READY DRAG & DROP SERVICE
        // ===================================================================

        public async Task<bool> UpdateOrderOverviewPosition(int offerId, UpdateOrderOverviewPositionDto payload)
        {
            var offerObj = await _offersRepository.GetById(offerId);

            // Validation
            if (offerObj == null) return false;
            if (payload == null || payload.DragItemId == 0 || payload.TargetItemId == 0) return false;
            if (payload.DragItemId == payload.TargetItemId) return false;

            try
            {
                if (offerObj.Status != null)
                {
                    var statusObj = await _offerStatusRepo.GetSingle(x => x.Id == offerObj.Status || x.Status == offerObj.Status);
                    if (statusObj?.IsClosed == true)
                    {
                        return false;
                    }
                }

                // Normalize indices first (critical)
                await NormalizeOrderIndices(offerId);

                var draggedItem = await _offerOrderOverviewRepository.GetById(payload.DragItemId);
                var targetItem = await _offerOrderOverviewRepository.GetById(payload.TargetItemId);

                if (draggedItem == null || targetItem == null) return false;
                if (draggedItem.Offer_Id != offerId || targetItem.Offer_Id != offerId) return false;
                if (draggedItem.Order_Index == null || targetItem.Order_Index == null) return false;

                bool draggedIsHead = draggedItem.Is_Parent_Row == true || draggedItem.IsPackage == true;
                bool targetIsHead = targetItem.Is_Parent_Row == true || targetItem.IsPackage == true;

                // Prevent package content orphaning
                if ((draggedItem.PackageId != null && draggedItem.PackageId != 0) ||
                    (draggedItem.MainPackageId != null && draggedItem.MainPackageId != 0))
                {
                    var draggedPackageId = draggedItem.PackageId ?? draggedItem.MainPackageId;
                    var targetPackageId = targetItem.PackageId ?? targetItem.MainPackageId;

                    if (targetItem.Id != draggedPackageId &&
                        targetPackageId != draggedPackageId &&
                        !targetIsHead)
                    {
                        return false;
                    }
                }

                // Prevent child changing parents
                if (draggedItem.Parent_Row != null && draggedItem.Parent_Row != 0)
                {
                    if (targetItem.Parent_Row != draggedItem.Parent_Row &&
                        targetItem.Id != draggedItem.Parent_Row)
                    {
                        return false;
                    }
                }

                var allOfferOverviews = (await _offerOrderOverviewRepository
                    .GetMultiple(x => x.Offer_Id == offerId))
                    .ToList();

                var userId = _authServices?.GetUserId() ?? -1;
                bool result;

                // ============================================================
                // 1) HEAD -> ANY (move as block)
                // ============================================================
                if (draggedIsHead)
                {
                    result = await HandleGroupHeadMove(draggedItem, targetItem, allOfferOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(offerId);
                        return true;
                    }
                }

                // ============================================================
                // 2) STANDALONE -> HEAD (becomes child)
                // ============================================================
                if (targetIsHead && IsStandalone(draggedItem) && payload.InsertIntoTarget)
                {
                    if (targetItem.Is_Parent_Row == true)
                    {
                        result = await HandleStandaloneToParent(draggedItem, targetItem, allOfferOverviews, userId);

                        if (result)
                        {
                            targetItem = await _offerOrderOverviewRepository.GetById(targetItem.Id);

                            var childRows = (await _offerOrderOverviewRepository.GetMultiple(x => x.Parent_Row == targetItem.Id)).ToList();

                            await RecalculateParentFromChildren(offerObj, targetItem, childRows);

                            await RecalculatePaddingIndexes(offerId);
                            return true;
                        }
                    }

                    if (targetItem.IsPackage == true)
                    {
                        var topPackageHead = ResolveTopPackageHead(targetItem, allOfferOverviews);
                        if (topPackageHead == null)
                        {
                            return false;
                        }

                        if (topPackageHead.IsFixedPriceRow == true)
                        {
                            result = await HandleStandaloneToPackage(draggedItem, topPackageHead, allOfferOverviews, userId, offerObj);

                            if (result)
                            {
                                await RecalculatePaddingIndexes(offerId);
                                return true;
                            }
                        } 
                        else 
                        {
                            var productObj = await _productsRepository.GetById(topPackageHead?.Product_Id ?? 0);
                            var isOpenStructure = productObj != null && productObj.OpenStructure == true;

                            if (isOpenStructure)
                            {
                                result = await HandleStandaloneToPackage(draggedItem, topPackageHead, allOfferOverviews, userId, offerObj);

                                if (result)
                                {
                                    await RecalculatePaddingIndexes(offerId);
                                    return true;
                                }
                            } 
                            else
                            {
                                if (IsGroupHead(topPackageHead))
                                {
                                    var blockItems = GetHeadBlock(topPackageHead, allOfferOverviews);
                                    if (blockItems.Any())
                                    {
                                        int blockStart = topPackageHead.Order_Index ?? 1;
                                        int blockEnd = blockItems.Last().Order_Index ?? blockStart;
                                        int targetPosition = payload.InsertBeforeTheTarget ? blockStart : blockEnd + 1;

                                        result = await HandleStandaloneInsertAtPosition(draggedItem, allOfferOverviews, userId, targetPosition);

                                        if (result)
                                        {
                                            await RecalculatePaddingIndexes(offerId);
                                            return true;
                                        }
                                    }
                                }
                                return false;
                            }
                        }
                    }
                }

                // ============================================================
                // 3) CHILD -> CHILD (same parent)
                // ============================================================
                if (draggedItem.Parent_Row != null && draggedItem.Parent_Row != 0 && draggedItem.Parent_Row == targetItem.Parent_Row)
                {
                    result = await HandleChildReorder(draggedItem, targetItem, allOfferOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(offerId);
                        return true;
                    }
                }

                // ============================================================
                // 4) PACKAGE CONTENT -> PACKAGE CONTENT
                // ============================================================
                if ((((draggedItem.PackageId ?? 0) != 0) || ((draggedItem.MainPackageId ?? 0) != 0)) &&
                    (draggedItem.PackageId == targetItem.PackageId || draggedItem.MainPackageId == targetItem.MainPackageId))
                {
                    result = await HandlePackageContentReorder(draggedItem, targetItem, allOfferOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(offerId);
                        return true;
                    }
                }

                // ============================================================
                // 4.5) STANDALONE -> GROUP (snap outside block)
                // ============================================================
                if (IsStandalone(draggedItem) && !payload.InsertIntoTarget)
                {
                    var groupHead = ResolveBlockHead(targetItem, allOfferOverviews);

                    if (IsGroupHead(groupHead))
                    {
                        var blockItems = GetHeadBlock(groupHead, allOfferOverviews);
                        if (blockItems.Any())
                        {
                            int blockStart = groupHead.Order_Index ?? 1;
                            int blockEnd = blockItems.Last().Order_Index ?? blockStart;
                            int targetPosition = payload.InsertBeforeTheTarget ? blockStart : blockEnd + 1;

                            result = await HandleStandaloneInsertAtPosition(draggedItem, allOfferOverviews, userId, targetPosition);

                            if (result)
                            {
                                await RecalculatePaddingIndexes(offerId);
                                return true;
                            }
                        }
                    }
                }

                // ============================================================
                // 5) STANDALONE -> STANDALONE
                // ============================================================
                if (IsStandalone(draggedItem))
                {
                    result = await HandleStandaloneReorder(draggedItem, targetItem, allOfferOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(offerId);
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsStandalone(OfferOrderOverview item)
        {
            return item != null
                && (item.Parent_Row == null || item.Parent_Row == 0)
                && (item.PackageId == null || item.PackageId == 0)
                && (item.MainPackageId == null || item.MainPackageId == 0)
                && item.Is_Parent_Row != true
                && item.IsPackage != true;
        }

        private static int? GetPackageContainerId(OfferOrderOverview item)
        {
            if (item == null) return null;
            if (item.MainPackageId != null && item.MainPackageId != 0) return item.MainPackageId;
            if (item.PackageId != null && item.PackageId != 0) return item.PackageId;
            return null;
        }

        private static bool IsGroupHead(OfferOrderOverview item)
        {
            return item != null
                && (item.Is_Parent_Row == true || item.IsPackage == true || item.IsFixedPriceRow == true);
        }

        private async Task<bool> HandleGroupHeadMove(OfferOrderOverview draggedHead, OfferOrderOverview targetItem, List<OfferOrderOverview> allItems, int userId, bool insertBefore)
        {
            // Resolve dragged block (head + children)
            var draggedBlock = GetHeadBlock(draggedHead, allItems);
            if (!draggedBlock.Any())
                return false;

            // Resolve target block head
            var targetHead = ResolveBlockHead(targetItem, allItems);
            if (targetHead == null)
                return false;

            var targetBlock = GetHeadBlock(targetHead, allItems);
            if (!targetBlock.Any())
                return false;

            // Prevent dropping onto itself
            if (draggedBlock.Any(x => x.Id == targetHead.Id))
                return false;

            // Remove dragged block
            var draggedIds = draggedBlock.Select(x => x.Id).ToHashSet();

            var remainingItems = allItems
                .Where(x => !draggedIds.Contains(x.Id))
                .OrderBy(x => x.Order_Index ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            // Find target head index (after removal)
            int targetHeadIndex = remainingItems.FindIndex(x => x.Id == targetHead.Id);
            if (targetHeadIndex < 0)
                return false;

            // Calculate insert index
            int insertIndex = insertBefore
                ? targetHeadIndex
                : targetHeadIndex + targetBlock.Count;

            // Insert dragged block
            remainingItems.InsertRange(insertIndex, draggedBlock);

            // Force reassign Order_Index for all items
            int index = 1;
            foreach (var item in remainingItems)
            {
                item.Order_Index = index;
                item.PaddingIndex = 0; // reset, will be recalculated centrally
                item.Modified_By = userId;
                item.Modified_On = DateTime.UtcNow;

                await _offerOrderOverviewRepository.Update(item);
                index++;
            }

            return true;
        }

        private List<OfferOrderOverview> GetHeadBlock(OfferOrderOverview head, List<OfferOrderOverview> allItems)
        {
            if (head == null)
                return new List<OfferOrderOverview>();

            var result = new List<OfferOrderOverview> { head };

            // Always collect children if any exist
            CollectAllChildrenRecursively(allItems, head, result);

            return result
                .Distinct()
                .OrderBy(x => x.Order_Index)
                .ToList();
        }

        private OfferOrderOverview ResolveBlockHead(OfferOrderOverview target, List<OfferOrderOverview> allItems)
        {
            if (target == null)
                return null;

            // Target itself is a head
            if (target.Is_Parent_Row == true || target.IsPackage == true || target.IsFixedPriceRow == true)
                return target;

            // Group child -> resolve to group head
            if (target.Parent_Row != null && target.Parent_Row != 0)
                return allItems.FirstOrDefault(x => x.Id == target.Parent_Row);

            // Package child -> resolve to package head
            if (target.PackageId != null && target.PackageId != 0)
                return allItems.FirstOrDefault(x => x.Id == target.PackageId);

            if (target.MainPackageId != null && target.MainPackageId != 0)
                return allItems.FirstOrDefault(x => x.Id == target.MainPackageId);

            // Standalone row
            return target;
        }

        /// <summary>
        /// Resolves the top-level package head for any package/nested package row.
        /// Falls back to the current item if no parent package can be resolved.
        /// </summary>
        private OfferOrderOverview ResolveTopPackageHead(OfferOrderOverview target, List<OfferOrderOverview> allItems)
        {
            if (target == null)
            {
                return null;
            }

            var current = target;
            int safety = 0;

            while (current != null && safety++ < 50)
            {
                int? parentId = null;

                if (current.MainPackageId != null && current.MainPackageId != 0)
                {
                    parentId = current.MainPackageId;
                }
                else if (current.PackageId != null && current.PackageId != 0)
                {
                    parentId = current.PackageId;
                }

                if (parentId == null || parentId == 0)
                {
                    return current;
                }

                var parent = allItems.FirstOrDefault(x => x.Id == parentId.Value);
                if (parent == null)
                {
                    return current;
                }

                current = parent;
            }

            return current;
        }

        // ===================================================================
        // NORMALIZATION METHOD
        // ===================================================================

        private async Task RecalculatePaddingIndexes(int offerId)
        {
            var allItems = (await _offerOrderOverviewRepository
                .GetMultiple(x => x.Offer_Id == offerId))
                .OrderBy(x => x.Order_Index)
                .ToList();

            var map = allItems.ToDictionary(x => x.Id);

            bool changed;
            int safetyPass = 0;

            // Repeat until no padding changes (handles deep nesting safely)
            do
            {
                changed = false;
                safetyPass++;

                foreach (var item in allItems)
                {
                    int padding = 0;

                    if (item.Parent_Row != null &&
                        map.TryGetValue(item.Parent_Row.Value, out var parent))
                    {
                        padding = (parent.PaddingIndex ?? 0) + 1;
                    }
                    else if (item.PackageId != null &&
                             map.TryGetValue(item.PackageId.Value, out var package))
                    {
                        padding = (package.PaddingIndex ?? 0) + 1;
                    }
                    else if (item.MainPackageId != null &&
                             map.TryGetValue(item.MainPackageId.Value, out var mainPackage))
                    {
                        padding = (mainPackage.PaddingIndex ?? 0) + 1;
                    }

                    if (item.PaddingIndex != padding)
                    {
                        item.PaddingIndex = padding;
                        await _offerOrderOverviewRepository.Update(item);
                        changed = true;
                    }
                }

                // Safety valve: prevents infinite loops on corrupted data
                if (safetyPass > 10)
                {
                    break;
                }

            } while (changed);
        }

        private async Task NormalizeOrderIndices(int offerId)
        {
            var allItems = (await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId))
                .OrderBy(x => x.Order_Index ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            if (!allItems.Any()) return;

            var normalizedItems = new List<OfferOrderOverview>();
            var processedIds = new HashSet<int>();

            // Process items maintaining hierarchy
            foreach (var item in allItems)
            {
                if (processedIds.Contains(item.Id))
                    continue;

                // Only process true top-level items (standalone, parent rows, or top-level packages)
                bool isTopLevelPackage = item.IsPackage == true &&
                                         (item.PackageId == null || item.PackageId == 0) &&
                                         (item.MainPackageId == null || item.MainPackageId == 0);
                bool isTopLevelStandalone = (item.Parent_Row == null || item.Parent_Row == 0) &&
                                            (item.PackageId == null || item.PackageId == 0) &&
                                            (item.MainPackageId == null || item.MainPackageId == 0) &&
                                            item.IsPackage != true;

                if (isTopLevelPackage || isTopLevelStandalone)
                {
                    AddItemWithHierarchy(item, allItems, normalizedItems, processedIds);
                }
            }

            // Check if normalization is needed
            bool needsUpdate = false;
            for (int i = 0; i < normalizedItems.Count; i++)
            {
                int expectedIndex = i + 1;
                if (normalizedItems[i].Order_Index != expectedIndex)
                {
                    needsUpdate = true;
                    break;
                }
            }

            if (!needsUpdate) return;

            // Bulk update with SQL for performance
            var userId = _authServices?.GetUserId() ?? -1;

            if (_dBProcedureRepository != null)
            {
                // Build CASE statement for bulk update
                var caseStatements = new List<string>();
                for (int i = 0; i < normalizedItems.Count; i++)
                {
                    caseStatements.Add($"WHEN {normalizedItems[i].Id} THEN {i + 1}");
                }

                var ids = string.Join(",", normalizedItems.Select(x => x.Id));
                var caseStatement = string.Join(" ", caseStatements);

                var parameters = new DynamicParameters();
                parameters.Add("@OfferId", offerId);
                parameters.Add("@UserId", userId);

                string query = $@"
            UPDATE OfferOrderOverview
            SET Order_Index = CASE Id {caseStatement} END,
                Modified_By = @UserId,
                Modified_On = GETDATE()
            WHERE Offer_Id = @OfferId 
            AND Id IN ({ids})";

                await _dBProcedureRepository.ExecuteCustomScript<bool>(query, parameters);
            }
            else
            {
                // Fallback to individual updates
                for (int i = 0; i < normalizedItems.Count; i++)
                {
                    int expectedIndex = i + 1;
                    if (normalizedItems[i].Order_Index != (i + 1))
                    {
                        normalizedItems[i].Order_Index = expectedIndex;
                        normalizedItems[i].Modified_By = userId;
                        normalizedItems[i].Modified_On = DateTime.Now;
                        await _offerOrderOverviewRepository.Update(normalizedItems[i]);
                    }
                }
            }
        }

        /// <summary>
        /// Recursively adds item and all its children/package contents maintaining hierarchy
        /// </summary>
        private void AddItemWithHierarchy(OfferOrderOverview item, List<OfferOrderOverview> allItems, List<OfferOrderOverview> normalizedItems, HashSet<int> processedIds)
        {
            if (processedIds.Contains(item.Id))
                return;

            // Add the parent/package first
            normalizedItems.Add(item);
            processedIds.Add(item.Id);

            List<OfferOrderOverview> children = new List<OfferOrderOverview>();

            // CASE 1: Parent Row (Is_Parent_Row) - Get children via Parent_Row
            if (item.Is_Parent_Row == true)
            {
                children = allItems
                    .Where(x => !processedIds.Contains(x.Id) &&
                               x.Parent_Row != null && x.Parent_Row != 0 &&
                               x.Parent_Row == item.Id)
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();
            }
            // CASE 2: Package (IsPackage) - Get contents and nested packages
            else if (item.IsPackage == true)
            {
                // Get direct package contents (PackageId points to this package)
                var directContents = allItems
                    .Where(x => !processedIds.Contains(x.Id) &&
                               x.PackageId != null && x.PackageId != 0 &&
                               x.PackageId == item.Id &&
                               x.IsPackage != true) // Exclude nested packages from direct contents
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();

                // Get nested packages (MainPackageId points to this package OR PackageId with IsPackage=true)
                var nestedPackages = allItems
                    .Where(x => !processedIds.Contains(x.Id) &&
                               ((x.MainPackageId != null && x.MainPackageId != 0 && x.MainPackageId == item.Id) ||
                                (x.PackageId != null && x.PackageId != 0 && x.PackageId == item.Id && x.IsPackage == true)))
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();

                // Combine and maintain original order
                children = directContents.Concat(nestedPackages)
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();
            }

            // Recursively add each child with its own hierarchy
            foreach (var child in children)
            {
                AddItemWithHierarchy(child, allItems, normalizedItems, processedIds);
            }
        }

        // ===================================================================
        // SCENARIO HANDLERS
        // ===================================================================

        private async Task<bool> HandleStandaloneToParent(OfferOrderOverview draggedItem, OfferOrderOverview targetItem, List<OfferOrderOverview> allItems, int userId)
        {
            int originalPosition = draggedItem.Order_Index ?? 1;

            var childrenOfTarget = allItems
                .Where(x => x.Parent_Row != null && x.Parent_Row != 0 && x.Parent_Row == targetItem.Id)
                .OrderBy(x => x.Order_Index)
                .ToList();

            int insertPosition = childrenOfTarget.Any()
                ? (childrenOfTarget.Last().Order_Index ?? 0) + 1
                : (targetItem.Order_Index ?? 0) + 1;

            draggedItem.Order_Index = int.MaxValue;
            await _offerOrderOverviewRepository.Update(draggedItem);

            int finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, insertPosition, userId);

            draggedItem.Parent_Row = targetItem.Id;
            draggedItem.Color = targetItem.Color;
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _offerOrderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandleStandaloneToPackage(OfferOrderOverview draggedItem, OfferOrderOverview targetItem, List<OfferOrderOverview> allItems, int userId, Offer offerObj)
        {
            int originalPosition = draggedItem.Order_Index ?? 0;

            var topPackageHead = ResolveTopPackageHead(targetItem, allItems);
            if (topPackageHead == null)
            {
                return false;
            }

            var topBlock = GetHeadBlock(topPackageHead, allItems);
            int insertPosition = (topBlock.Any() ? (topBlock.Last().Order_Index ?? 0) : (topPackageHead.Order_Index ?? 0)) + 1;

            draggedItem.Order_Index = int.MaxValue;
            await _offerOrderOverviewRepository.Update(draggedItem);

            int finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, insertPosition, userId);

            draggedItem.PackageId = topPackageHead.Id;
            draggedItem.MainPackageId = topPackageHead.Id;
            if (topPackageHead.IsFixedPriceRow == true)
            {
                draggedItem.AddToFixedPriceRow = true;
                draggedItem.IsFixedPriceRow = null;
            }
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _offerOrderOverviewRepository.Update(draggedItem);

            if (topPackageHead.IsFixedPriceRow == true)
            {
                var allOfferOverviews = (await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == topPackageHead.Offer_Id)).ToList();
                await calculateTotalCostPriceAsync(allOfferOverviews, topPackageHead.Id);
            }
            else
            {
                draggedItem = await _offerOrderOverviewRepository.GetById(draggedItem.Id);

                await UpdateCalculationOnRelatedParentData(offerObj, draggedItem);
            }

            return true;
        }

        private async Task<bool> HandleChildReorder(OfferOrderOverview draggedItem, OfferOrderOverview targetItem, List<OfferOrderOverview> allItems, int userId, bool insertBefore)
        {
            // Must be a child
            if (draggedItem.Parent_Row == null || draggedItem.Parent_Row == 0)
            {
                return false;
            }

            // Target must also be a child
            if (targetItem.Parent_Row == null || targetItem.Parent_Row == 0)
            {
                return false;
            }

            if (draggedItem.Parent_Row != targetItem.Parent_Row)
            {
                return false;
            }

            int originalPosition = draggedItem.Order_Index ?? 1;
            int targetPosition = targetItem.Order_Index ?? 1;

            // Decide final insert index
            int finalPosition = insertBefore ? targetPosition : (targetPosition + 1);

            // Temporarily move dragged item out of the list
            draggedItem.Order_Index = int.MaxValue;
            await _offerOrderOverviewRepository.Update(draggedItem);

            // Shift siblings only
            finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, finalPosition, userId);

            // Apply final state
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;

            await _offerOrderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandlePackageContentReorder(OfferOrderOverview draggedItem, OfferOrderOverview targetItem, List<OfferOrderOverview> allItems, int userId, bool insertBefore)
        {
            // Must be package content
            bool draggedIsPackageContent = (draggedItem.PackageId != null && draggedItem.PackageId != 0) || (draggedItem.MainPackageId != null && draggedItem.MainPackageId != 0);

            if (!draggedIsPackageContent)
            {
                return false;
            }

            // Target must also be package content
            bool targetIsPackageContent = (targetItem.PackageId != null && targetItem.PackageId != 0) || (targetItem.MainPackageId != null && targetItem.MainPackageId != 0);

            if (!targetIsPackageContent)
            {
                return false;
            }

            // Must belong to the same parent package container
            int? draggedContainerId = GetPackageContainerId(draggedItem);
            int? targetContainerId = GetPackageContainerId(targetItem);
            bool samePackage = draggedContainerId != null && draggedContainerId == targetContainerId;

            if (!samePackage)
            {
                return false;
            }

            int originalPosition = draggedItem.Order_Index ?? 0;
            int targetPosition = targetItem.Order_Index ?? 0;
            int targetBlockEnd = targetPosition;

            if (targetItem.IsPackage == true)
            {
                var targetBlock = GetHeadBlock(targetItem, allItems);
                if (targetBlock.Any())
                {
                    targetBlockEnd = targetBlock.Last().Order_Index ?? targetPosition;
                }
            }

            int finalPosition = insertBefore ? targetPosition : (targetBlockEnd + 1);

            // Temporarily move out
            draggedItem.Order_Index = int.MaxValue;
            await _offerOrderOverviewRepository.Update(draggedItem);

            // Shift only within the same package container subtree
            var containerHead = allItems.FirstOrDefault(x => x.Id == draggedContainerId);
            if (containerHead == null)
            {
                return false;
            }

            var packageItems = GetHeadBlock(containerHead, allItems);

            finalPosition = await ShiftItemsForMove(packageItems, draggedItem, originalPosition, finalPosition, userId);

            // Apply final state
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;

            await _offerOrderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandleStandaloneReorder(OfferOrderOverview draggedItem, OfferOrderOverview targetItem, List<OfferOrderOverview> allItems, int userId, bool insertBefore)
        {
            int originalPosition = draggedItem.Order_Index ?? 0;
            int targetPosition = targetItem.Order_Index ?? 0;
            int finalPosition = insertBefore ? targetPosition : targetPosition + 1;

            draggedItem.Order_Index = int.MaxValue;
            await _offerOrderOverviewRepository.Update(draggedItem);

            finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, finalPosition, userId);

            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _offerOrderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandleStandaloneInsertAtPosition(OfferOrderOverview draggedItem, List<OfferOrderOverview> allItems, int userId, int finalPosition)
        {
            if (finalPosition <= 0)
            {
                finalPosition = 1;
            }

            int originalPosition = draggedItem.Order_Index ?? 0;

            draggedItem.Order_Index = int.MaxValue;
            await _offerOrderOverviewRepository.Update(draggedItem);

            int resolvedPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, finalPosition, userId);

            draggedItem.Order_Index = resolvedPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _offerOrderOverviewRepository.Update(draggedItem);

            return true;
        }

        // ===================================================================
        // HELPER METHODS
        // ===================================================================
        private async Task<int> ShiftItemsForMove(List<OfferOrderOverview> allItems, OfferOrderOverview draggedItem, int originalPosition, int finalPosition, int userId, List<OfferOrderOverview> additionalExclusions = null)
        {
            var itemsToExclude = additionalExclusions ?? new List<OfferOrderOverview>();
            itemsToExclude.Add(draggedItem);

            if (originalPosition < finalPosition)
            {
                var itemsToShift = allItems
                    .Where(x => !itemsToExclude.Contains(x) &&
                               x.Order_Index > originalPosition &&
                               x.Order_Index < finalPosition)
                    .ToList();

                await BulkShiftOrderIndices(draggedItem.Offer_Id, itemsToShift, -1, userId);
                return finalPosition - 1;
            }
            else if (originalPosition > finalPosition)
            {
                var itemsToShift = allItems
                    .Where(x => !itemsToExclude.Contains(x) &&
                               x.Order_Index >= finalPosition &&
                               x.Order_Index < originalPosition)
                    .ToList();

                await BulkShiftOrderIndices(draggedItem.Offer_Id, itemsToShift, 1, userId);
                return finalPosition;
            }

            return finalPosition;
        }

        private async Task BulkShiftOrderIndices(int offerId, List<OfferOrderOverview> itemsToShift, int shiftAmount, int userId)
        {
            if (!itemsToShift.Any()) return;

            if (_dBProcedureRepository != null)
            {
                var ids = string.Join(",", itemsToShift.Select(x => x.Id));
                var parameters = new DynamicParameters();
                parameters.Add("@OfferId", offerId);
                parameters.Add("@ShiftAmount", shiftAmount);
                parameters.Add("@Ids", ids);
                parameters.Add("@UserId", userId);

                string query = @"UPDATE OfferOrderOverview 
                        SET Order_Index = Order_Index + @ShiftAmount,
                            Modified_By = @UserId,
                            Modified_On = GETDATE()
                        WHERE Offer_Id = @OfferId 
                        AND Id IN (SELECT value FROM STRING_SPLIT(@Ids, ','))";

                await _dBProcedureRepository.ExecuteCustomScript<bool>(query, parameters);
            }
            else
            {
                foreach (var item in itemsToShift)
                {
                    item.Order_Index = (item.Order_Index ?? 0) + shiftAmount;
                    item.Modified_By = userId;
                    item.Modified_On = DateTime.Now;
                    await _offerOrderOverviewRepository.Update(item);
                }
            }
        }

        private void CollectAllChildrenRecursively(List<OfferOrderOverview> allItems, OfferOrderOverview parent, List<OfferOrderOverview> result)
        {
            var children = allItems
                .Where(x => (x.Parent_Row != null && x.Parent_Row != 0 && x.Parent_Row == parent.Id) ||
                           (x.PackageId != null && x.PackageId != 0 && x.PackageId == parent.Id) ||
                           (x.MainPackageId != null && x.MainPackageId != 0 && x.MainPackageId == parent.Id))
                .ToList();

            foreach (var child in children)
            {
                if (!result.Contains(child))
                {
                    result.Add(child);
                    CollectAllChildrenRecursively(allItems, child, result);
                }
            }
        }
        #endregion

        private async Task<OfferOrderOverview> checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(Offer offerObj, OfferOrderOverview orderOverview)
        {
            if (offerObj.IsFixedPriceOffer != null && (bool)offerObj.IsFixedPriceOffer && orderOverview.AddToFixedPriceRow != null && (bool)orderOverview.AddToFixedPriceRow)
            {
                var fixedPriceRow = await _offerOrderOverviewRepository.GetSingle(x => x.Offer_Id == offerObj.Id && x.IsFixedPriceRow != null && (bool)x.IsFixedPriceRow);
                if (fixedPriceRow != null && orderOverview.PackageId == null)
                {
                    orderOverview.PackageId = fixedPriceRow.Id;
                }
            }
            return orderOverview;
        }

        private void allChildrenForParent(List<OfferOrderOverview> orderOverviews, OfferOrderOverview parentRow, List<OfferOrderOverview> childRecords)
        {
            var directChildren = orderOverviews.Where(x => (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id));
            foreach (var child in directChildren)
            {
                childRecords.Add(child);
                if (child.MainPackageId != null)
                {
                    allChildrenForParent(orderOverviews, child, childRecords);
                }
            }
            if (!childRecords.Exists(x => x.Id == parentRow.Id))
            {
                if (parentRow.MainPackageId != null)
                {
                    var subParent = orderOverviews.FirstOrDefault(x => x.Id == parentRow.MainPackageId);
                    if (subParent != null)
                    {
                        childRecords.Add(subParent);
                        allChildrenForParent(orderOverviews, subParent, childRecords);
                    }
                }
            }
        }

        private async Task<bool> insertAllPackageContentIntoOrderOverview(OfferProduct orderProduct,
                                                                        OfferOrderOverview parentRow,
                                                                        List<OfferOrderOverview> orderOverviews,
                                                                        Offer offerObj,
                                                                        ProductUnit defaultUnit,
                                                                        ProductTax defaultVat,
                                                                        SalesAccount defaultSaleAccount,
                                                                        CustomerSaleType customerSaleType,
                                                                        IEnumerable<OfferHourPricing> fixedSalePriceItems,
                                                                        decimal exchangeRate, bool fromVismaLakksSync, int paddingIndex, OrderIndexReference orderIndexObj, HoseModel hoseModel)
        {
            if (orderProduct.IsPackage)
            {
                // Insert only the contents of this package!
                var contents = await _productPackagesRepository.GetMultiple(x => x.PackageId == orderProduct.ProductId);
                var contentProducts = contents.ToList();
                if (orderProduct.HasOnlyContent)
                {
                    if (contentProducts != null && contentProducts.Count() > 0)
                    {
                        foreach (var content in contentProducts)
                        {
                            var productObj = await _productsRepository.GetSingle(x => x.Id == content.ProductId);

                            if (productObj != null)
                            {
                                OfferProduct contentProduct = new OfferProduct();
                                contentProduct.OrderId = offerObj.Id;
                                contentProduct.ProductId = content.ProductId;
                                contentProduct.IsPackage = productObj.IsPackage;
                                contentProduct.HasOnlyContent = false;
                                contentProduct.Qty = content.Qty ?? 0;
                                contentProduct.Cost = content.UnitCost;
                                contentProduct.Price = content.SalesPrice;
                                contentProduct.UserId = _authServices.GetUserId();
                                contentProduct.AddToFixedPriceRow = offerObj.IsFixedPriceOffer;

                                contentProduct = await getProductEarningAndDiscount(contentProduct);

                                if (productObj.IsPackage)
                                {
                                    // if it is a package then again, add it's contents!
                                    await insertAllPackageContentIntoOrderOverview(contentProduct, parentRow, orderOverviews, offerObj, defaultUnit, defaultVat, defaultSaleAccount, customerSaleType, fixedSalePriceItems, exchangeRate, fromVismaLakksSync, paddingIndex, orderIndexObj, hoseModel);
                                }
                                else
                                {
                                    var addedContent = await constructProductFromOfferOverview(orderOverviews, contentProduct, offerObj, defaultUnit, defaultVat, defaultSaleAccount, exchangeRate, customerSaleType, fixedSalePriceItems, fromVismaLakksSync, true);
                                    if (!orderOverviews.Exists(x => x.Id == addedContent.Id))
                                    {
                                        orderOverviews.Add(addedContent);
                                    }
                                    else
                                    {
                                        int findIndex = orderOverviews.FindIndex(x => x.Id == addedContent.Id);
                                        if (findIndex != -1)
                                        {
                                            orderOverviews[findIndex] = addedContent;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    // Insert all the contents along with package!
                    if (parentRow == null)
                    {
                        // Only auto-calculate OrderIndex if not provided from frontend
                        if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                        {
                            orderProduct.OrderIndex = getLastOrderIndexOnThisPackage(offerObj.Id, orderOverviews) + 1;
                        }
                        orderIndexObj.order_index = (orderProduct.OrderIndex ?? 0);
                    }
                    var addedContent = await constructProductFromOfferOverview(orderOverviews, orderProduct, offerObj, defaultUnit, defaultVat, defaultSaleAccount, exchangeRate, customerSaleType, fixedSalePriceItems, fromVismaLakksSync, true);

                    // make sure this package is added from CodeGenerator!, if yes then add it to the CodeGeneratedMaterial!
                    if (!string.IsNullOrEmpty(orderProduct.GeneratedCode))
                    {
                        CodeGeneratedMaterial codeGenerated = new CodeGeneratedMaterial();
                        codeGenerated.OrderId = addedContent.Offer_Id;
                        codeGenerated.OrderOverviewId = addedContent.Id;
                        codeGenerated.CreatedOn = DateTime.Now;
                        codeGenerated.UpdatedOn = DateTime.Now;
                        codeGenerated.CreatedBy = _authServices.GetUserId();
                        codeGenerated.UpdatedBy = _authServices.GetUserId();
                        await _codeGeneratedRepository.Add(codeGenerated);
                    }

                    if (hoseModel != null && hoseModel.Products != null && hoseModel.Products.Any())
                    {
                        // add code generator products to open package!
                        // construct the code generating products as ProductPackage (inorder to not to disturb the existing code)
                        foreach (var codeProduct in hoseModel.Products)
                        {
                            ProductPackage package = new ProductPackage();
                            package.ProductId = codeProduct.ProductId;
                            package.Qty = codeProduct.Qty > 0 ? codeProduct.Qty : 1;
                            package.PackageId = addedContent.Id;
                            var productObj = await _productsRepository.GetById(codeProduct.ProductId);
                            if (productObj != null)
                            {
                                package.SalesPrice = productObj.SalesPrice;
                                package.UnitCost = productObj.CostPrice;
                            }
                            contentProducts.Add(package);
                        }
                    }

                    addedContent.IsPackage = true;
                    paddingIndex = paddingIndex + 1;
                    if (parentRow != null)
                    {
                        addedContent.PaddingIndex = paddingIndex - 1;
                        if (parentRow.Id != 0)
                        {
                            addedContent.PackageId = null;
                            addedContent.MainPackageId = parentRow.Id;
                        }
                    }
                    await _offerOrderOverviewRepository.Update(addedContent);
                    if (!orderOverviews.Exists(x => x.Id == addedContent.Id))
                    {
                        orderOverviews.Add(addedContent);
                    }
                    else
                    {
                        int findIndex = orderOverviews.FindIndex(x => x.Id == addedContent.Id);
                        if (findIndex != -1)
                        {
                            orderOverviews[findIndex] = addedContent;
                        }
                    }

                    if (contentProducts != null && contentProducts.Count() > 0)
                    {
                        foreach (var content in contentProducts)
                        {
                            var productObj = await _productsRepository.GetSingle(x => x.Id == content.ProductId);
                            if (productObj != null)
                            {
                                orderIndexObj.order_index++;
                                OfferProduct contentProduct = new OfferProduct();
                                contentProduct.Id = 0;
                                contentProduct.IsPackage = productObj.IsPackage;
                                contentProduct.OrderId = offerObj.Id;
                                contentProduct.ProductId = content.ProductId;
                                contentProduct.IsPackage = productObj.IsPackage;
                                contentProduct.HasOnlyContent = false;
                                contentProduct.Qty = content.Qty ?? 0;
                                contentProduct.Cost = content.UnitCost;
                                contentProduct.Price = content.SalesPrice;
                                contentProduct.UserId = _authServices.GetUserId();
                                contentProduct.OrderIndex = orderIndexObj.order_index;

                                contentProduct = await getProductEarningAndDiscount(contentProduct);

                                if (productObj.IsPackage)
                                {
                                    // if it is a package then again, add it's contents!
                                    await insertAllPackageContentIntoOrderOverview(contentProduct, addedContent, orderOverviews, offerObj, defaultUnit, defaultVat, defaultSaleAccount, customerSaleType, fixedSalePriceItems, exchangeRate, fromVismaLakksSync, paddingIndex, orderIndexObj, hoseModel);
                                }
                                else
                                {
                                    var addedChildContent = await constructProductFromOfferOverview(orderOverviews, contentProduct, offerObj, defaultUnit, defaultVat, defaultSaleAccount, exchangeRate, customerSaleType, fixedSalePriceItems, fromVismaLakksSync, true);
                                    addedChildContent.PaddingIndex = paddingIndex;
                                    addedChildContent.PackageId = addedContent.Id;

                                    await _offerOrderOverviewRepository.Update(addedChildContent);
                                    if (!orderOverviews.Exists(x => x.Id == addedChildContent.Id))
                                    {
                                        orderOverviews.Add(addedChildContent);
                                    }
                                    else
                                    {
                                        int findIndex = orderOverviews.FindIndex(x => x.Id == addedChildContent.Id);
                                        if (findIndex != -1)
                                        {
                                            orderOverviews[findIndex] = addedChildContent;
                                        }
                                    }
                                }
                            }
                        }

                        // Update parent package prices
                        var currentPackageChildren = orderOverviews.Where(x => (x.PackageId != null && x.PackageId == addedContent.Id) || (x.MainPackageId != null && x.MainPackageId == addedContent.Id)).ToList();
                        if (currentPackageChildren != null && currentPackageChildren.Count > 0)
                        {
                            var parentPackage = await calculateParentPackageRow(addedContent, currentPackageChildren, exchangeRate);
                            if (parentPackage != null)
                            {
                                parentPackage = await _offerOrderOverviewRepository.Update(parentPackage);
                                int findIndex = orderOverviews.FindIndex(x => x.Id == parentPackage.Id);
                                if (findIndex != -1)
                                {
                                    orderOverviews[findIndex] = parentPackage;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        private int getLastOrderIndexOnThisPackage(int offerId, List<OfferOrderOverview> orderOverviews)
        {
            var lastOrderRow = orderOverviews.Where(x => x.Offer_Id == offerId).OrderByDescending(x => x.Order_Index).FirstOrDefault();
            int orderIndex = 0;
            if (lastOrderRow != null)
            {
                orderIndex = (lastOrderRow.Order_Index ?? 0);
            }
            return orderIndex;
        }

        private async Task<OfferOrderOverview> calculateParentPackageRow(OfferOrderOverview parentPackage, List<OfferOrderOverview> allChildren, decimal exchangeRate)
        {
            var productObj = await _productsRepository.GetById(parentPackage.Product_Id ?? 0);
            bool isStopParentPriceCalculation = await _orderOverviewServices.ShouldStopPriceCalculationForOpenPackage();
            if (productObj != null && (productObj.OpenStructure == true || parentPackage.IsFixedPriceRow == true))
            {
                decimal? parentQty = parentPackage.Qty;
                if (allChildren != null && allChildren.Count > 0)
                {
                    decimal? costPrice = 0;
                    decimal? salesPrice = 0;
                    foreach (var childItem in allChildren)
                    {
                        if (childItem.OriginalQty == null && childItem.Qty != null) childItem.OriginalQty = childItem.Qty;
                        costPrice += childItem.Qty * childItem.Net_Price;
                        var salePriceValuePerRow = (childItem.Qty * childItem.Base_Price);
                        if (childItem.Earning_Percentage != null && childItem.Earning_Percentage != 0)
                        {
                            var earningValue = (salePriceValuePerRow * childItem.Earning_Percentage) / 100;
                            salePriceValuePerRow = salePriceValuePerRow + earningValue;
                        }
                        if (childItem.Discount != null && childItem.Discount != 0)
                        {
                            var discountPrice = salePriceValuePerRow;
                            var discountedValue = (discountPrice * childItem.Discount) / 100;
                            salesPrice += discountPrice - discountedValue;
                        }
                        else
                        {
                            salesPrice += salePriceValuePerRow;
                        }
                    }
                    costPrice = (costPrice / parentQty);
                    salesPrice = (salesPrice / parentQty);

                    if (!parentPackage.UserEditedCostPrice || !isStopParentPriceCalculation)
                    {
                        parentPackage.Net_Price = costPrice;
                    }

                    if (!parentPackage.UserEditedSalePrice || !isStopParentPriceCalculation)
                    {
                        if (parentPackage.IsFixedPriceRow != true)
                        {
                            parentPackage.Base_Price = salesPrice;
                        }
                    }

                    parentPackage = DoAllSummingForOrderOverview(parentPackage, 0, exchangeRate);
                    parentPackage.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(parentPackage);
                }
            }
            return parentPackage;
        }

        private async Task<OfferOrderOverview> constructProductFromOfferOverview(List<OfferOrderOverview> orderOverviews,
            OfferProduct orderProduct, Offer offerObj,
            ProductUnit defaultUnit,
            ProductTax defaultVat,
            SalesAccount defaultSaleAccount,
            decimal exchangeRate,
            CustomerSaleType customerSaleTypeObj,
            IEnumerable<OfferHourPricing> fixedSalePriceItems,
            bool fromVismaLakksSync,
            bool skipOrderProduct)
        {
            OfferOrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            bool isProductAddedNewlyToOverview = false;
            if (skipOrderProduct || orderOverview == null)
            {
                orderOverview = new OfferOrderOverview();
                if (orderProduct.ProductId != null && orderProduct.ProductId > 0)
                {
                    var productAlreadyExists = orderOverviews.FirstOrDefault(x => x.Product_Id == orderProduct.ProductId && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (productAlreadyExists == null)
                    {
                        isProductAddedNewlyToOverview = true;
                    }
                }
            }
            orderOverview.Offer_Id = orderProduct.OrderId;
            orderOverview.Entry_Id = orderProduct.Id;
            orderOverview.VismaBusiness_Id = orderProduct.VismaBusiness_Id;
            orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
            orderOverview.PackageId = orderProduct.PackageId;
            orderOverview.PaddingIndex = orderProduct.PaddingIndex;
            orderOverview.SupplierId = orderProduct.Supplier_Id;
            orderOverview.CheckListFormId = orderProduct.CheckListFormId;
            orderOverview.CheckListRowId = orderProduct.CheckListRowId;
            orderOverview.OfferChecklistId = orderProduct.OfferChecklistId;

            orderOverview.IsFixedPriceRow = orderProduct.IsFixedPriceRow;
            orderOverview.AddToFixedPriceRow = orderProduct.AddToFixedPriceRow;

            orderOverview.ZoneValue = orderProduct.ZoneValue;
            orderOverview.Number = orderProduct.Number;
            orderOverview.IsInformation = orderProduct.IsInformation;

            // Copy Parent_Row reference and Color from parent row if Parent_Row is set
            if (orderProduct.Parent_Row != null && orderProduct.Parent_Row > 0)
            {
                orderOverview.Parent_Row = orderProduct.Parent_Row;
                
                // Find and copy Color from parent row
                var parentRow = await _offerOrderOverviewRepository.GetById(orderProduct.Parent_Row ?? 0);
                if (parentRow != null && !string.IsNullOrEmpty(parentRow.Color))
                {
                    orderOverview.Color = parentRow.Color;
                }
            }

            List<int> additionalRateTaxProductIds = new List<int>();
            var productObj = await _productsRepository.GetById(orderProduct.ProductId ?? 0);
            // decimal productTax = 0;
            if (productObj != null)
            {
                orderOverview.Product_Id = productObj.Id;
                orderOverview.Comments = productObj.OrderLineDescription ?? orderProduct.Comments;

                orderOverview.Is_Rate = productObj.Is_Rate;
                orderOverview.Number = productObj.Number;
                orderOverview.Description = productObj.Name;

                if (string.IsNullOrEmpty(orderProduct.Product_Text))
                {
                    orderOverview.Description = productObj.Name;
                }
                else
                {
                    orderOverview.Description = orderProduct.Product_Text;
                }

                if (isProductAddedNewlyToOverview && !string.IsNullOrEmpty(productObj.StandardOfferText))
                {
                    offerObj.StandardOrderText = string.IsNullOrEmpty(offerObj.StandardOrderText) ? productObj.StandardOfferText : (offerObj.StandardOrderText + "<br>" + productObj.StandardOfferText);
                }

                if (orderOverview.SaleAccountId == null || orderOverview.SaleAccountId == 0)
                {
                    orderOverview.SaleAccountId = productObj.SalesAccountId;
                }

                // productTax = productObj.Tax ?? 0;

                if (orderProduct.Unit_Id != null && orderProduct.Unit_Id != 0)
                {
                    orderOverview.Unit_Id = orderProduct.Unit_Id;
                }

                if (orderOverview.Unit_Id == null || orderOverview.Unit_Id == 0)
                {
                    var unitObj = await _unitsRepository.GetById(productObj.UnitId ?? 0);
                    if (unitObj != null)
                    {
                        orderOverview.Unit_Id = unitObj.Id;
                    }
                }

                if (!string.IsNullOrEmpty(productObj.AdditionalTaxRateProductIds))
                {
                    additionalRateTaxProductIds = JsonConvert.DeserializeObject<List<int>>(productObj.AdditionalTaxRateProductIds);
                }

                if (orderProduct.Vat != null && orderProduct.Vat != 0)
                {
                    orderOverview.Vat = orderProduct.Vat;
                    orderOverview.VatCode = orderProduct.VatCode;
                }
                else
                {
                    orderOverview.Vat = productObj.VATId;
                    orderOverview.VatCode = productObj.VatCode;
                }

                if (orderOverview.Vat == null)
                {
                    orderOverview.Vat = 25;
                }

                if (orderOverview.ProductGroupId == null || orderOverview.ProductGroupId == 0)
                {
                    orderOverview.ProductGroupId = productObj.Group_Id;
                }
                // set main supplier in the order overview!
                var mainSupplier = await _productSupplierRepository.GetSingle(x => x.ProductId == productObj.Id && x.IsMain);
                if (mainSupplier != null && (orderOverview.SupplierId == null || orderOverview.SupplierId == 0))
                {
                    orderOverview.SupplierId = mainSupplier.SupplierId;
                }
            }
            else
            {
                orderOverview.Description = orderProduct.Product_Text;
                orderOverview.Comments = orderProduct.Comments;
                if (orderProduct.Unit_Id != null && orderProduct.Unit_Id != 0)
                {
                    orderOverview.Unit_Id = orderProduct.Unit_Id;
                }
                if ((orderOverview.Unit_Id == null || orderOverview.Unit_Id == 0) && defaultUnit != null)
                {
                    orderOverview.Unit_Id = defaultUnit.Id;
                }

                if ((orderOverview.SaleAccountId == null || orderOverview.SaleAccountId == 0) && defaultSaleAccount != null)
                {
                    orderOverview.SaleAccountId = defaultSaleAccount.Id;
                }

                if ((orderOverview.Vat == null || orderOverview.Vat == 0) && defaultVat != null)
                {
                    orderOverview.Vat = defaultVat.Percentage;
                    orderOverview.VatCode = defaultVat.VatCode;
                }
                else
                {
                    orderOverview.Vat = orderProduct.Vat ?? 25;
                }
            }

            //#22825 set sale account from customer sale type if set
            if (customerSaleTypeObj != null && customerSaleTypeObj.SalesAccountId != null && customerSaleTypeObj.SalesAccountId != 0)
            {
                orderOverview.SaleAccountId = customerSaleTypeObj.SalesAccountId;
            }

            if (fromVismaLakksSync == true)
            {
                orderOverview.Vat = orderProduct.Vat ?? 0;
            }

            // Skip calculations for information rows (section separators)
            if (orderProduct.IsInformation == true)
            {
                orderOverview.Qty = 1;
                orderOverview.Entered_Qty = 1;
                orderOverview.To_Invoice = 1;
                orderOverview.OriginalQty = 1;
                orderOverview.Net_Price = 0;
                orderOverview.Base_Price = 0;
                orderOverview.Discount = 0;
                orderOverview.Earning_Percentage = 0;
                orderOverview.CostEarning_Percentage = 0;
                orderOverview.Sum_Ex_Vat = 0;
                orderOverview.Price = 0;
                orderOverview.Cost = 0;
                orderOverview.DB = 0;
                orderOverview.DG = 0;
                orderOverview.Vat = 0;
            }
            else
            {
                orderOverview.Qty = orderProduct.Qty;
                orderOverview.Entered_Qty = orderOverview.Qty;
                orderOverview.To_Invoice = orderProduct.Qty;
                orderOverview.OriginalQty = orderOverview.Qty;
                orderOverview.Net_Price = orderProduct.Cost != null ? orderProduct.Cost : 0;
                orderOverview.Base_Price = orderProduct.Price != null ? orderProduct.Price : 0;
                orderOverview.Discount = orderProduct.Discount ?? 0;
                orderOverview.Earning_Percentage = orderProduct.Earning_Percentage ?? 0;
                orderOverview.CostEarning_Percentage = orderProduct.CostEarning_Percentage ?? 0;

                //calcuate the sale price with cost margin
                orderOverview.Base_Price = DoSalePriceCalculationWithCostMargin(orderOverview);

                // Apply ProductAdditionalPrice logic similar to P_SearchForProduct stored procedure
                if (orderOverview.Id == 0 && orderProduct.ProductId != null && orderProduct.ProductId > 0 && offerObj?.InvoiceCurrencyId != null)
                {
                    var additionalPrice = await GetProductAdditionalPrice(orderProduct.ProductId.Value, offerObj.InvoiceCurrencyId, exchangeRate);
                    if (additionalPrice.HasValue)
                    {
                        orderOverview.Base_Price = additionalPrice.Value;
                    }
                }

                if (orderProduct.ProductId != 0 && (offerObj.HasFixedPrice != null && offerObj.HasFixedPrice == true))// if(orderProduct.ProductId != 0 && (orderObj.IsHourlyBased == null || orderObj.IsHourlyBased == false))
                {
                    var orderHourPricing = fixedSalePriceItems.FirstOrDefault(x => x.ProductId == orderProduct.ProductId);
                    if (orderHourPricing != null)
                    {
                        orderOverview.Base_Price = orderHourPricing.SalePrice != null ? (decimal)orderHourPricing.SalePrice : 0;

                        //when price is set from fixed set the margin and discount to 0 //as said by Vitali
                        orderOverview.Discount = 0;
                        orderOverview.CostEarning_Percentage = 0;

                        orderProduct.Discount = 0;
                        orderProduct.CostEarning_Percentage = 0;
                        await _offerProductsRepository.Update(orderProduct);
                    }
                }


                //orderride the values by customer sale type
                if (customerSaleTypeObj != null)
                {
                    if (customerSaleTypeObj.DefaultVatValue != null)
                    {
                        orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                        orderOverview.VatCode = customerSaleTypeObj.VatCode;
                    }
                    if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                    {
                        orderOverview.Base_Price = orderOverview.Net_Price;

                        //when price is set from fixed set the margin and discount to 0 //as said by Vitali
                        orderOverview.Discount = 0;
                        orderOverview.CostEarning_Percentage = 0;

                        orderProduct.Discount = 0;
                        orderProduct.CostEarning_Percentage = 0;
                        await _offerProductsRepository.Update(orderProduct);
                    }
                }

                bool isNetPriceEnabled = await CheckIfNetPriceOptionIsEnabled();
                if (isNetPriceEnabled)
                {
                    orderOverview = await getSalePriceFromNetPriceUnderCustomer(offerObj, orderOverview, productObj);
                }

                //if it is not a rate then set discount #8869
                //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                //{
                //    var customerObj = await getInvoiceCustomer(orderOverview.Offer_Id);
                //    if (customerObj.Supply_Discount_Rate != null)
                //    {
                //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                //    }
                //}

                orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, exchangeRate);

                //calculate the cost earning if it is missing
                orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);
            }

            orderOverview.Created_On = DateTime.Now;
            orderOverview.Created_By = orderProduct.UserId;
            orderOverview.Modified_On = DateTime.Now;
            orderOverview.Modified_By = orderProduct.UserId;
            if (orderOverview.Id == 0)
            {
                orderOverview.Order_Index = Int32.MaxValue;
                if (orderProduct.OrderIndex != null && orderProduct.OrderIndex != 0)
                {
                    orderOverview.Order_Index = orderProduct.OrderIndex;
                    await ShiftOrderIndicesForInsertion(offerObj.Id, orderProduct.OrderIndex.Value);
                }

                //check and add the line under fixed price row
                await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(offerObj, orderOverview);

                orderOverview = await _offerOrderOverviewRepository.Add(orderOverview);

                if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                {
                    //set order
                    await SetOrderIndexForNewRows(orderOverview);
                }
                orderOverviews.Add(orderOverview);
            }
            else
            {
                orderOverview = await _offerOrderOverviewRepository.Update(orderOverview);
            }

            //9/5/23 commenting this out since no one wants this anymore
            //if (productTax > 0)
            //{
            //    //add productTaxRow
            //   // await addOrUpdateProductTaxRow(orderOverview, productTax);
            //}

            //27/1/25 the above is commented, So that I comment the new as well
            if (additionalRateTaxProductIds != null && additionalRateTaxProductIds.Any())
            {
                //add productTaxRow
                // await addOrUpdateAdditionalRateTaxProductRow(orderOverview, offerObj, additionalRateTaxProductIds, customerSaleTypeObj, exchangeRate, fixedSalePriceItems);
            }

            return orderOverview;
        }

        private async Task addOrUpdateAdditionalRateTaxProductRow(OfferOrderOverview parentOrderOverview, Offer orderObj, List<int> taxRateProductIds, CustomerSaleType customerSaleTypeObj, decimal? exchangeRate,
            IEnumerable<OfferHourPricing> fixedSalePriceItems)
        {
            if (taxRateProductIds != null && taxRateProductIds.Any())
            {
                var taxProductObjs = await _productsRepository.GetMultiple(x => taxRateProductIds.Contains(x.Id));

                var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                foreach (var taxProductObj in taxProductObjs)
                {
                    var orderOverview = await _offerOrderOverviewRepository.GetSingle(x => x.RelatedTaxProductRowId != null && x.RelatedTaxProductRowId == parentOrderOverview.Id && taxProductObj.Id == x.Product_Id);
                    if (orderOverview == null)
                    {
                        orderOverview = new OfferOrderOverview();
                        // orderOverview.AddToFixedPriceRow = orderObj.IsFixedPriceOrder;
                    }
                    orderOverview.RelatedTaxProductRowId = parentOrderOverview.Id;
                    orderOverview.Order_Index = parentOrderOverview.Order_Index;

                    orderOverview.Offer_Id = parentOrderOverview.Offer_Id;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_ADDITIONAL_TAX;
                    orderOverview.ProductGroupId = taxProductObj.Group_Id;
                    orderOverview.Product_Id = taxProductObj.Id;
                    orderOverview.SaleAccountId = taxProductObj.SalesAccountId;

                    //#22825 set sale account from customer sale type if set
                    if (customerSaleTypeObj != null && customerSaleTypeObj.SalesAccountId != null && customerSaleTypeObj.SalesAccountId != 0)
                    {
                        orderOverview.SaleAccountId = customerSaleTypeObj.SalesAccountId;
                    }

                    // orderOverview.CostAccountId = taxProductObj.CostAccountId;
                    orderOverview.Is_Rate = taxProductObj.Is_Rate;
                    orderOverview.Number = taxProductObj.Number;
                    orderOverview.Description = taxProductObj.Name;
                    var unitObj = await _unitsRepository.GetById(taxProductObj.UnitId ?? 0);
                    if (unitObj != null)
                    {
                        orderOverview.Unit_Id = unitObj.Id;
                    }

                    orderOverview.Vat = taxProductObj.VATId;
                    orderOverview.VatCode = taxProductObj.VatCode;

                    if (orderOverview.Vat == null)
                    {
                        orderOverview.Vat = 25;
                    }

                    orderOverview.Qty = parentOrderOverview.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = parentOrderOverview.To_Invoice;
                    orderOverview.Net_Price = taxProductObj.CostPrice ?? 0;
                    orderOverview.Base_Price = taxProductObj.SalesPrice ?? 0;

                    var orderPoductWithEarningAndDiscount = await getProductEarningAndDiscount(new OfferProduct() { ProductId = taxProductObj.Id, OrderId = orderOverview.Offer_Id });

                    orderOverview.CostEarning_Percentage = orderPoductWithEarningAndDiscount.CostEarning_Percentage;
                    orderOverview.Discount = orderPoductWithEarningAndDiscount.Discount ?? 0;//7.6.2022 changed discount setting as per #15053

                    //calculate the sale price with cost margin percentage
                    orderOverview.Base_Price = DoSalePriceCalculationWithCostMargin(orderOverview);

                    // Apply ProductAdditionalPrice logic for tax products similar to P_SearchForProduct stored procedure
                    if (orderOverview.Id == 0 && taxProductObj != null && orderObj?.InvoiceCurrencyId != null)
                    {
                        var additionalPrice = await GetProductAdditionalPrice(taxProductObj.Id, orderObj.InvoiceCurrencyId, exchangeRate ?? 1);
                        if (additionalPrice.HasValue)
                        {
                            orderOverview.Base_Price = additionalPrice.Value;
                        }
                    }

                    //set the sale price from fixed price
                    if (orderOverview.Product_Id != null && orderOverview.Product_Id != 0 && (orderObj.HasFixedPrice != null && orderObj.HasFixedPrice == true))// if(orderProduct.ProductId != 0 && (orderObj.IsHourlyBased == null || orderObj.IsHourlyBased == false))
                    {
                        var orderHourPricing = fixedSalePriceItems.FirstOrDefault(x => x.ProductId != null && x.ProductId == orderOverview.Product_Id);
                        if (orderHourPricing != null)
                        {
                            orderOverview.Base_Price = orderHourPricing.SalePrice != null ? (decimal)orderHourPricing.SalePrice : 0;
                            //when price is set from fixed set the margin and discount to 0 //as said by Vitali
                            orderOverview.Discount = 0;
                            orderOverview.CostEarning_Percentage = 0;
                        }
                    }


                    //orderride the values by customer sale type
                    if (customerSaleTypeObj != null)
                    {
                        if (customerSaleTypeObj.DefaultVatValue != null)
                        {
                            orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                            orderOverview.VatCode = customerSaleTypeObj.VatCode;
                        }
                        if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                        {
                            orderOverview.Base_Price = orderOverview.Net_Price;

                            //when fixed price is set, set no earning marging and discount
                            orderOverview.CostEarning_Percentage = 0;
                            orderOverview.Discount = 0;
                        }
                    }

                    ////if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //    else
                    //    {
                    //        orderOverview.Discount = 0;
                    //    }
                    //}
                    //else
                    //{
                    //    orderOverview.Discount = 0;
                    //}
                    orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);

                    //calculate the cost earning if it is missing
                    orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                    //when fixed price is set, set no earning marging and discount
                    orderOverview.CostEarning_Percentage = 0;
                    orderOverview.Discount = 0;

                    orderOverview.Created_On = parentOrderOverview.Created_On == null ? DateTime.Now.Date : parentOrderOverview.Created_On;
                    orderOverview.Created_By = parentOrderOverview.Created_By;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = parentOrderOverview.Modified_By;

                    bool isNetPriceEnabled = await CheckIfNetPriceOptionIsEnabled();
                    if (isNetPriceEnabled)
                    {
                        orderOverview = await getSalePriceFromNetPriceUnderCustomer(orderObj, orderOverview, taxProductObj);
                    }

                    ////if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //    else
                    //    {
                    //        orderOverview.Discount = 0;
                    //    }
                    //}
                    //else
                    //{
                    //    orderOverview.Discount = 0;
                    //}
                    orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);

                    if (orderOverview.Id == 0)
                    {
                        //if (orderHasFixedPriceRowsEnabled(orderObj))
                        //{
                        //    orderOverview.Is_Excluded = true;
                        //}

                        orderOverview.FieldOfExpertiseId = userFieldOfExpertiseId;

                        //check and add the line under fixed price row
                        await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(orderObj, orderOverview);

                        await _offerOrderOverviewRepository.Add(orderOverview);
                    }
                    else
                    {
                        await _offerOrderOverviewRepository.Update(orderOverview);
                    }

                    if (orderObj.IsFixedPriceOffer == true)
                    {
                        var allOrderView = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == orderObj.Id);
                        if (allOrderView != null & allOrderView.Any())
                        {
                            await AddAllRowsToFixedPriceRow(allOrderView.ToList());
                        }
                    }
                }
            }
        }

        private async Task<int> getCurrentUserFieldOfExpertiseId()
        {
            int userFieldOfExpertiseId = 0;
            var userId = _authServices != null ? _authServices.GetUserId() : -1;
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null && userObj.Employee_DepartmentId != null && userObj.Employee_DepartmentId > 0)
            {
                var departmentObj = await _departmentRepository.GetById(userObj.Employee_DepartmentId ?? 0);
                if (departmentObj != null)
                {
                    userFieldOfExpertiseId = departmentObj.FieldOfExpertiseId ?? 0;
                }
            }

            return userFieldOfExpertiseId;
        }

        public OfferOrderOverview DoAllSummingForOrderOverview(OfferOrderOverview orderOverview, decimal previousCurrencyExchangeRate = 0, decimal activeCurrencyExchangeRate = 0)
        {
            // Skip all calculations for information rows (section separators)
            if (orderOverview.IsInformation == true)
            {
                orderOverview.Qty = 1;
                orderOverview.To_Invoice = 1;
                orderOverview.Net_Price = 0;
                orderOverview.Base_Price = 0;
                orderOverview.Cost = 0;
                orderOverview.Sum_Ex_Vat = 0;
                orderOverview.Price = 0;
                orderOverview.DB = 0;
                orderOverview.DG = 0;
                orderOverview.Discount = 0;
                orderOverview.Earning_Percentage = 0;
                orderOverview.CostEarning_Percentage = 0;
                orderOverview.Vat = 0;
                return orderOverview;
            }

            decimal costPrice = orderOverview.Net_Price ?? 0;
            decimal salePrice = orderOverview.Base_Price ?? 0;

            // Currency logic should work only when we add Product
            if ((orderOverview.Id == 0 || previousCurrencyExchangeRate > 0) && activeCurrencyExchangeRate != 0)
            {
                // It shouldn't be Invoiced && (it should be new product || it can be existing product, since we change the currency on the UI)
                if (previousCurrencyExchangeRate != 0)
                {
                    costPrice *= previousCurrencyExchangeRate;
                    salePrice *= previousCurrencyExchangeRate;
                }
                costPrice /= activeCurrencyExchangeRate;
                salePrice /= activeCurrencyExchangeRate;

                costPrice = Math.Round(costPrice, 2, MidpointRounding.AwayFromZero);
                salePrice = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero);
                orderOverview.Net_Price = costPrice;
                orderOverview.Base_Price = salePrice;
            }

            orderOverview.Cost = orderOverview.Qty * costPrice;

            decimal qty = orderOverview.Qty ?? 0;
            decimal vat = orderOverview.Vat ?? 0;
            if (vat != 0)
            {
                vat = vat / 100;
            }

            //new calculation from front-end logic
            if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
            {
                salePrice = salePrice + Math.Round(((salePrice * (decimal)orderOverview.Earning_Percentage) / 100), 2, MidpointRounding.AwayFromZero);
            }

            var sumExVat = Math.Round(qty * salePrice * (1 - (orderOverview.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);
            
            var sumIncVat = sumExVat * (1 + vat);
            var sumVat = sumExVat * vat;
            orderOverview.Sum_Ex_Vat = sumExVat;
            orderOverview.Price = sumIncVat;
            if (orderOverview.Cost != null)
            {
                orderOverview.DB = orderOverview.Sum_Ex_Vat - orderOverview.Cost;
            }
            if (orderOverview.DB != null)
            {
                if (sumExVat == 0)
                {
                    orderOverview.DG = 0;
                }
                else
                {
                    orderOverview.DG = orderOverview.DB * 100 / sumExVat;
                }
            }
            return orderOverview;
        }

        public decimal? DoSalePriceCalculationWithCostMargin(OfferOrderOverview orderOverview)
        {
            decimal costPrice = orderOverview.Net_Price ?? 0;
            ////calculate saleprice with costprice earning if exists
            if (orderOverview.CostEarning_Percentage == null)
            {
                orderOverview.CostEarning_Percentage = 0;
            }
            if (orderOverview.CostEarning_Percentage != null && orderOverview.CostEarning_Percentage > 0)
            {
                //if the costearning is available, calculate the earning and set to sale price
                orderOverview.Base_Price = costPrice + Math.Round(((costPrice * (orderOverview.CostEarning_Percentage ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);
            }
            return orderOverview.Base_Price;
        }

        public decimal? GetCostMarginFromCostAndSalePrice(OfferOrderOverview orderOverview)
        {
            decimal costPrice = orderOverview.Net_Price ?? 0;
            decimal grossMargin = 0;
            if (costPrice != 0)
            {
                grossMargin = ((orderOverview.Base_Price ?? 0) - costPrice) / costPrice * 100;
            }

            orderOverview.CostEarning_Percentage = Math.Round(grossMargin, 2, MidpointRounding.AwayFromZero);
            return orderOverview.CostEarning_Percentage;
        }

        public async Task<List<OrderMaterialParentRow>> GetOrderMaterialParentRows(int offerId)
        {
            var getAllUnits = await _unitsRepository.GetAll();
            List<OrderMaterialParentRow> orderMaterials = new List<OrderMaterialParentRow>();
            var getAllMaterials = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
            foreach (var item in getAllMaterials)
            {
                var unitObj = getAllUnits.FirstOrDefault(x => x.Id == item.Unit_Id);
                OrderMaterialParentRow orderMaterial = new OrderMaterialParentRow();
                orderMaterial.ProductId = item.Product_Id ?? 0;
                orderMaterial.Number = item.Number;
                orderMaterial.ProductText = item.Description;
                orderMaterial.UnitName = unitObj != null ? unitObj.Name : string.Empty;
                orderMaterial.Qty = item.Qty;
                orderMaterial.Order_Index = item.Order_Index;
                orderMaterials.Add(orderMaterial);
            }
            return orderMaterials.OrderBy(x => x.Order_Index).ToList();
        }

        private async Task<OfferOrderOverview> getSalePriceFromNetPriceUnderCustomer(Offer offerObj, OfferOrderOverview orderOverview, Product productObj)
        {
            if (orderOverview.Product_Id != null && orderOverview.Product_Id > 0 && productObj != null)
            {
                var customerNetPrice = await GetCustomerNetPriceForSaleOrder(offerObj, orderOverview.Product_Id ?? 0);
                if (customerNetPrice != null)
                {
                    if (customerNetPrice.SalesPrice != 0)
                    {
                        orderOverview.Base_Price = customerNetPrice.SalesPrice;
                        if (orderOverview.Base_Price < productObj.CostPrice)
                        {
                            orderOverview.Base_Price = productObj.CostPrice ?? 0;
                        }
                        else
                        {
                            orderOverview.Discount = 0;// #13141- when taking price from customer price, set discount to 0
                        }
                    }
                }
            }
            return orderOverview;
        }

        /// <summary>
        /// Gets the additional price for a product based on the currency, similar to the logic in P_SearchForProduct stored procedure
        /// </summary>
        /// <param name="productId">The product ID</param>
        /// <param name="invoiceCurrencyId">The invoice currency ID from the offer</param>
        /// <param name="exchangeRate">The exchange rate to apply</param>
        /// <returns>The additional price or null if not found</returns>
        private async Task<decimal?> GetProductAdditionalPrice(int productId, int? invoiceCurrencyId, decimal exchangeRate)
        {
            if (productId <= 0 || invoiceCurrencyId == null || invoiceCurrencyId <= 0)
                return null;

            var additionalPrice = await _productAdditionalPriceRepository.GetSingle(x => x.ProductId == productId && x.CurrencyId == invoiceCurrencyId.Value);

            if (additionalPrice != null && additionalPrice.SalePrice > 0)
            {
                return additionalPrice.SalePrice * exchangeRate;
            }

            return null;
        }

        public async Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Offer offerObj, int productid)
        {
            var netPrices = await _customerNetPriceRepository.GetMultiple(x => x.CustomerId == offerObj.Customer_Id && x.ProductId == productid && x.ValidUntil >= DateTime.Now.Date);
            if (netPrices.Any())
            {
                return netPrices.OrderByDescending(x => x.ValidUntil).FirstOrDefault();
            }
            return null;
        }

        public async Task<bool> CheckIfNetPriceOptionIsEnabled()
        {
            var systemConfigV2 = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.ENABLE_NETPRICE_OPTION);
            if (systemConfigV2 != null)
            {
                bool result;
                if (bool.TryParse(systemConfigV2.Value, out result))
                {
                    return result;
                }
            }
            return false;
        }

        //private async Task<Customer> getInvoiceCustomer(int offer_id)
        //{
        //    var order = await _offersRepository.GetById(offer_id);
        //    if (order == null)
        //    {
        //        order = new Offer();
        //    }
        //    var customerObj = await _customersRepository.GetById(order.Customer_Id ?? 0);
        //    if (customerObj != null)
        //    {
        //        if (customerObj.Company_Id != null)
        //        {
        //            customerObj = await _customersRepository.GetById(customerObj.Company_Id ?? 0);
        //        }
        //    }
        //    if (customerObj == null)
        //    {
        //        customerObj = new Customer();
        //    }
        //    return customerObj;
        //}
        //private async Task addOrUpdateProductTaxRow(OfferOrderOverview orderOverview, decimal tax)
        //{
        //    var obj = await _offerOrderOverviewRepository.GetSingle(x => x.RelatedTaxProductRowId != null && x.RelatedTaxProductRowId == orderOverview.Id);
        //    if (obj == null)
        //    {
        //        obj = new OfferOrderOverview();
        //        obj.Description = "Statlig kuldemedieavgift";
        //    }
        //    obj.Offer_Id = orderOverview.Offer_Id;
        //    obj.Entry_Id = orderOverview.Entry_Id;
        //    obj.Entry_Type = orderOverview.Entry_Type;
        //    obj.IsTaxRow = true;
        //    obj.RelatedTaxProductRowId = orderOverview.Id;
        //    obj.Qty = orderOverview.Qty;

        //    obj.Entered_Qty = orderOverview.Qty;
        //    obj.To_Invoice = (decimal)orderOverview.Qty;
        //    obj.Net_Price = tax;
        //    obj.Base_Price = tax;
        //    obj.Discount = orderOverview.Discount;
        //    obj.Earning_Percentage = orderOverview.Earning_Percentage;
        //    obj.Cost = obj.Qty * obj.Net_Price;

        //    decimal salePrice = obj.Base_Price ?? 0;
        //    decimal qty = obj.Qty ?? 0;
        //    obj.Vat = 0;
        //    decimal vat = obj.Vat ?? 0;
        //    if (vat != 0)
        //    {
        //        vat = vat / 100;
        //    }

        //    //new calculation from front-end logic

        //    if (obj.Earning_Percentage != null && obj.Earning_Percentage > 0)
        //    {
        //        salePrice = salePrice + Math.Round(((salePrice * (decimal)obj.Earning_Percentage) / 100), 2, MidpointRounding.AwayFromZero);
        //    }
        //    var sumExVat = Math.Round(qty * salePrice * (1 - (obj.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);
        //    var sumIncVat = sumExVat * (1 + vat);
        //    obj.Sum_Ex_Vat = sumExVat;
        //    obj.Price = sumIncVat;
        //    obj.DB = 0;
        //    obj.DG = 0;
        //    obj.Created_On = orderOverview.Created_On;
        //    obj.Created_By = orderOverview.Created_By;
        //    obj.Modified_On = orderOverview.Modified_On;
        //    obj.Modified_By = orderOverview.Modified_By;
        //    if (obj.Id == 0)
        //    {
        //        await _offerOrderOverviewRepository.Add(obj);
        //    }
        //    else
        //    {
        //        await _offerOrderOverviewRepository.Update(obj);
        //    }
        //}

        public async Task<List<OfferOverviewModel>> GetOverView(int offer_id, List<string> zones)
        {
            var result = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offer_id);
            if (zones != null && zones.Any())
            {
                bool noZone = zones.Any(x => x == Constants.OFFER_FILTER_NO_ZONE);
                if (noZone)
                { 
                    result = result.Where(x => zones.Contains(x.ZoneValue) || string.IsNullOrEmpty(x.ZoneValue));
                }
                else
                {
                    result = result.Where(x => zones.Contains(x.ZoneValue));
                }
            }

            List<OfferOverviewModel> models = new List<OfferOverviewModel>();
            //var productIds = await _productsRepository.GetMultiple();
            if (result != null)
            {
                var allUnits = await _unitsRepository.GetAll();
                var allSaleAccounts = await _saleAccountRepository.GetAll();
                var productIds = result.Select(x => x.Product_Id).Where(x => x.HasValue && x.Value > 0).Select(x => x.Value).Distinct().ToList();
                var products = new List<Product>();
                if (productIds != null && productIds.Any())
                {
                    var list = await _productsRepository.GetMultiple(x => productIds.Contains(x.Id));
                    products = list.ToList();
                }
                // Get all product alternatives for the products in this offer
                var productIdsWithAlternatives = new HashSet<int>();
                if (productIds != null && productIds.Any())
                {
                    var alternatives = await _productAlternativeRepository.GetMultiple(x => x.RelationType == Constants.RELATION_TYPE_ALTERNATIVE && productIds.Contains(x.ProductId));
                    if (alternatives != null && alternatives.Any())
                    {
                        productIdsWithAlternatives = alternatives.Select(x => x.ProductId).Distinct().ToHashSet();
                    }
                }
                foreach (var item in result)
                {
                    OfferOverviewModel offerOverview = new OfferOverviewModel();
                    var overview = JsonConvert.SerializeObject(item);
                    offerOverview = JsonConvert.DeserializeObject<OfferOverviewModel>(overview);

                    if (offerOverview.Product_Id != null && offerOverview.Product_Id > 0)
                    {
                        var productObj = products.FirstOrDefault(x => x.Id == offerOverview.Product_Id);
                        if (productObj != null)
                        {
                            offerOverview.IsOpenStructure = productObj.OpenStructure ?? false;
                            offerOverview.Product_Available = productObj.Available;
                        }
                        // Set HasAlternatives flag
                        offerOverview.HasAlternatives = productIdsWithAlternatives.Contains(offerOverview.Product_Id.Value);
                    }

                    var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.Id == (item.SaleAccountId ?? 0));
                    if (saleAccountObj != null)
                    {
                        offerOverview.SaleAccountNumber = saleAccountObj.AccountNumber;
                    }

                    var unitObj = allUnits.FirstOrDefault(x => x.Id == (item.Unit_Id ?? 0));
                    if (unitObj != null)
                    {
                        offerOverview.UnitName = unitObj.Name;
                    }
                    models.Add(offerOverview);
                }
            }
            return models.OrderBy(x => x.Order_Index).ToList();
        }

        public async Task ModifyOrderOverviewRowsFromChecklist(
           int offerId,
           int offerchecklist_id,
           List<ChecklistOrderOverviewModel> checklistOrderOverviews)
        {
            if (checklistOrderOverviews != null)
            {
                var allOrderProducts = await _offerProductsRepository.GetAll();
                var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndGroup>();
                foreach (var checklistFormProp in checklistOrderOverviews)
                {
                    if (checklistFormProp.ProductIds == null) checklistFormProp.ProductIds = new List<int>();

                    var checklistFormId = checklistFormProp.Form_Id;
                    var checklistFormPropertyId = checklistFormProp.Form_Property_Id;

                    // Remove already added rows for OrderProduct table
                    var alreadyAddedOrderProducts = await _offerProductsRepository.GetMultiple(x => x.OrderId == offerId && (x.Invoice_Id == null || (x.Invoice_Id != null && x.Invoice_Id <= 0))
                                                                & x.CheckListFormId == checklistFormId && x.CheckListRowId == checklistFormPropertyId && x.OfferChecklistId == offerchecklist_id);
                    var addedProductIds = alreadyAddedOrderProducts.Select(x => x.ProductId).ToList();
                    var removeableProducts = addedProductIds.Where(x => !checklistFormProp.ProductIds.Contains(x ?? 0));
                    if (removeableProducts != null && removeableProducts.Count() > 0)
                    {
                        foreach (var removeProduct in removeableProducts)
                        {
                            if (removeProduct > 0)
                            {
                                var removeOrderProduct = alreadyAddedOrderProducts.FirstOrDefault(x => x.ProductId == removeProduct);
                                if (removeOrderProduct != null)
                                {
                                    await _offerProductsRepository.Delete(removeOrderProduct);
                                }
                            }
                        }
                    }

                    // Remove already added rows for OrderOverview table
                    var alreadyAddedOverviewProducts = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId && (x.Invoice_Id == null || (x.Invoice_Id != null && x.Invoice_Id <= 0))
                                                                                                            & x.CheckListFormId == checklistFormId && x.CheckListRowId == checklistFormPropertyId && x.OfferChecklistId == offerchecklist_id);
                    var addedOverviewProductIds = alreadyAddedOverviewProducts.Select(x => x.Product_Id).ToList();
                    var removeableOverviewProducts = addedOverviewProductIds.Where(x => !checklistFormProp.ProductIds.Contains(x ?? 0));
                    if (removeableOverviewProducts != null && removeableOverviewProducts.Count() > 0)
                    {
                        foreach (var removeProduct in removeableOverviewProducts)
                        {
                            if (removeProduct > 0)
                            {
                                var removeOrderOverviewProduct = alreadyAddedOverviewProducts.FirstOrDefault(x => x.Product_Id == removeProduct);
                                if (removeOrderOverviewProduct != null)
                                {
                                    await _offerOrderOverviewRepository.Delete(removeOrderOverviewProduct);
                                }
                            }
                        }
                    }

                    if (checklistFormProp.ProductIds != null && checklistFormProp.ProductIds.Count > 0)
                    {
                        // var allWarehouses = await _warehousesRepository.GetAll();
                        //var allWarehouses = await _warehouseServices.GetMyWarehouses();
                        //var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                        //var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();

                        List<OfferProduct> orderProducts = new List<OfferProduct>();
                        foreach (var checklistProduct in checklistFormProp.ProductIds)
                        {
                            // Product information
                            var productObj = allProducts.ToList().Find(x => x.Id == checklistProduct);
                            if (productObj != null)
                            {
                                // Add new products to orderoverview
                                var orderProductObj = allOrderProducts.ToList().Find(x => x.OrderId == offerId && x.ProductId == checklistProduct && x.CheckListFormId == checklistFormId && x.CheckListRowId == checklistFormPropertyId && x.OfferChecklistId == offerchecklist_id);
                                if (orderProductObj == null)
                                {
                                    OfferProduct orderProduct = new OfferProduct();
                                    orderProduct.OrderId = offerId;
                                    orderProduct.CheckListRowId = checklistFormPropertyId;
                                    orderProduct.CheckListFormId = checklistFormId;
                                    orderProduct.OfferChecklistId = offerchecklist_id;
                                    orderProduct.ProductId = checklistProduct;

                                    orderProduct.Cost = productObj.CostPrice ?? 0;
                                    orderProduct.Price = productObj.SalesPrice ?? 0;
                                    orderProduct.ProductNumber = productObj.Number;
                                    orderProduct.Product_Text = productObj.Name;
                                    orderProduct.ProductGroupId = productObj.Group_Id;

                                    orderProduct.Qty = checklistFormProp.Qty ?? 1;

                                    orderProduct.DateUsed = DateTime.Now;
                                    orderProduct.UserId = _authServices != null ? _authServices.GetUserId() : -1;

                                    // orderProduct = await AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                                    orderProduct = await _offerProductsRepository.Add(orderProduct);
                                    orderProducts.Add(orderProduct);
                                }
                                else if (checklistFormProp.Qty != null && orderProductObj.Qty != checklistFormProp.Qty)
                                {
                                    orderProductObj.Qty = (decimal)checklistFormProp.Qty;
                                    // orderProductObj = await AddOrderProductWithWWarehouseDetails(orderProductObj, allWarehouses.ToList(), allWarehouseLocations.ToList());
                                    orderProductObj = await _offerProductsRepository.Update(orderProductObj);
                                    orderProducts.Add(orderProductObj);
                                }
                            }
                        }
                        await AddOrUpdateFromProduct(orderProducts, null);
                    }
                }
            }
        }

        public bool ImportFromEHFXml(int orderId, string filePath, int userId)
        {
            throw new NotImplementedException();
        }

        public async Task SetOrderIndexForNewRows(OfferOrderOverview item)
        {
            var orderRecord = await _offerOrderOverviewRepository.GetMultiple(x => x.Id != item.Id && x.Offer_Id == item.Offer_Id);
            var records = orderRecord.OrderBy(x => x.Order_Index).ToList();

            if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE)
            {
                var index = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);
                index++;
                records.Insert(index, item);
            }
            else if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR || (item.Is_Rate != null && (bool)item.Is_Rate))
            {
                //hours & rate products
                var createdDate = item.Created_On.Value;
                int index = -1;
                if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                {
                    index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                             && x.Created_On.Value <= createdDate
                                              );
                    var ratesIndex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                             && (x.Is_Rate != null && (bool)x.Is_Rate)
                                            && x.Created_On.Value < createdDate
                                              );
                    if (index < ratesIndex)
                    {
                        index = ratesIndex;
                    }
                }
                else if (item.Is_Rate != null && (bool)item.Is_Rate)
                {
                    index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && (x.Is_Rate != null && (bool)x.Is_Rate)
                                             && x.Created_On.Value <= createdDate
                                              );
                    var hoursIndex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                             && x.Created_On.Value <= createdDate
                                              );
                    if (index < hoursIndex)
                    {
                        index = hoursIndex;
                    }
                }

                var invoicesIndex = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);
                if (index < invoicesIndex)
                {
                    index = invoicesIndex;
                }
                index++;
                records.Insert(index, item);
            }
            else if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && (item.Is_Rate == null || !(bool)item.Is_Rate))
            {
                var createdDate = item.Created_On.Value;
                var index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                                   && (x.Is_Rate == null || !(bool)x.Is_Rate)
                                                   && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT
                                                   || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL
                                                   || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_ADDITIONAL_TAX
                                                   || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DEVIATON
                                                   || x.Entry_Type == 0)
                                                   && x.Created_On.Value <= createdDate);

                var hoursAndRatesindex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                          && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                                || (x.Is_Rate != null && (bool)x.Is_Rate))
                                          );

                if (index < hoursAndRatesindex)
                {
                    index = hoursAndRatesindex;
                }

                var invoicesindex = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);

                if (index < invoicesindex)
                {
                    index = invoicesindex;
                }

                index++;
                records.Insert(index, item);
            }

            int orderIndex = 1;
            foreach (var record in records)
            {
                record.Order_Index = orderIndex;
                await _offerOrderOverviewRepository.Update(record);
                orderIndex++;
            }
        }

        public async Task AddProductsToOfferFromEquipment(int equipmentId, int offerId, int userId)
        {
            var equipmentProducts = await _equipmentProductsRepository.GetMultiple(x => x.Equipment_Id == equipmentId && x.IsRentalProduct == false);
            var orderObj = await _offersRepository.GetById(offerId);
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();

            if (equipmentProducts != null && equipmentProducts.Count() > 0)
            {
                List<OfferProduct> offerProducts = new List<OfferProduct>();
                foreach (var equipmentProduct in equipmentProducts)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == equipmentProduct.ProductId);
                    if (productObj != null)
                    {
                        OfferProduct offerProduct = new OfferProduct();
                        offerProduct.ProductId = productObj.Id;
                        offerProduct.Cost = productObj.CostPrice;
                        offerProduct.DateUsed = DateTime.Now;
                        offerProduct.OrderId = offerId;
                        offerProduct.Price = productObj.SalesPrice;
                        offerProduct.UserId = userId;
                        offerProduct.Supplier_Id = productObj.Supplier_Id;
                        offerProduct.Qty = equipmentProduct.Qty ?? 0;
                        offerProduct.Number = equipmentProduct.ProductNumber;
                        offerProduct.ProductNumber = equipmentProduct.ProductNumber;
                        offerProduct.Product_Text = equipmentProduct.ProductName;

                        offerProduct = await getProductEarningAndDiscount(offerProduct);

                        offerProduct.Comments = equipmentProduct.Comments;
                        offerProduct = await _offerProductsRepository.Add(offerProduct);
                        offerProducts.Add(offerProduct);
                    }
                }
                //add to the overview
                if (offerProducts.Count > 0)
                {
                    await AddOrUpdateFromProduct(offerProducts, null);
                }
            }
        }

        private async Task<OfferProduct> getProductEarningAndDiscount(OfferProduct orderProduct)
        {
            if (orderProduct.OrderId > 0 && orderProduct.ProductId != null && orderProduct.ProductId > 0)
            {

                var productObj = await _productsRepository.GetSingle(x => x.Id == orderProduct.ProductId);
                if (productObj != null && productObj.EarningGroupId != null && productObj.EarningGroupId != 0)
                {
                    if (productObj.SetNoDiscountAndEarning != null && (bool)productObj.SetNoDiscountAndEarning)//#18080
                    {
                        return orderProduct;
                    }

                    var orderEarningAndDiscounts = await _offerEarningAndDiscountRepository.GetMultiple(x => x.OfferId == orderProduct.OrderId
                                                                                                        && x.ModuleType == Constants.PRODUCT);

                    var earningWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                    var discountWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);


                    orderEarningAndDiscounts = orderEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds));
                    if (orderEarningAndDiscounts.Any()
                        || earningWithoutGroupSelected != null
                        || discountWithoutGroupSelected != null)
                    {
                        var orderEarnPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);
                        bool isOfferEarningSet = false;
                        try
                        {
                            var earningPercentageObj = orderEarnPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)productObj.EarningGroupId));
                            if (earningPercentageObj != null)
                            {
                                orderProduct.Earning_Percentage = earningPercentageObj.PercentageValue;
                                isOfferEarningSet = true;
                            }
                        }
                        catch
                        {
                            //
                        }
                        //set earning
                        if (!isOfferEarningSet && earningWithoutGroupSelected != null)
                        {
                            orderProduct.Earning_Percentage = earningWithoutGroupSelected.PercentageValue;
                        }

                        var orderDiscountPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                        bool isOfferDiscountSet = false;
                        try
                        {
                            var discountPercentageObj = orderDiscountPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)productObj.EarningGroupId));
                            if (discountPercentageObj != null)
                            {
                                orderProduct.Discount = discountPercentageObj.PercentageValue;
                                isOfferDiscountSet = true;
                            }
                        }
                        catch
                        {
                            //
                        }
                        //set discount
                        if (!isOfferDiscountSet && discountWithoutGroupSelected != null)
                        {
                            orderProduct.Discount = discountWithoutGroupSelected.PercentageValue;
                        }
                    }


                }
            }
            return orderProduct;
        }

        private async Task<decimal> getExchangeRate(Offer orderObj)
        {
            decimal exchangeRate = 1;
            // Get currency exchange rate & apply the calculation!
            if (orderObj != null)
            {
                var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRateObj != null)
                {
                    exchangeRate = currencyExchangeRateObj.ExchangeRate;
                }
            }
            return exchangeRate;
        }

        public async Task<bool> DoBulkCostPriceToSalePriceUpdate(int offerId, List<int> ids)
        {
            var offerOverviews = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
            if (ids != null && ids.Count > 0 && offerOverviews.Count() > 0)
            {
                offerOverviews = offerOverviews.Where(x => ids.Contains(x.Id));
            }
            if (offerOverviews != null && offerOverviews.Count() > 0)
            {
                // we should not update the invoiced rows
                offerOverviews = offerOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

                foreach (var offerOverviewObj in offerOverviews)
                {
                    var orderOverview = CommonHelper.Clone(offerOverviewObj);
                    orderOverview.Base_Price = orderOverview.Net_Price;
                    orderOverview = DoAllSummingForOrderOverview(orderOverview);
                    orderOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                    orderOverview.Modified_On = DateTime.Now;
                    await _offerOrderOverviewRepository.Update(orderOverview);
                }

            }
            return true;
        }

        public async Task<bool> DoBulkEarningAndDiscountCalculation(int offerId, List<int> ids)
        {
            var offerOverviews = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
            if (ids != null && ids.Count > 0 && offerOverviews.Count() > 0)
            {
                offerOverviews = offerOverviews.Where(x => ids.Contains(x.Id));
            }

            // we should not update the invoiced rows
            offerOverviews = offerOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

            if (offerOverviews != null && offerOverviews.Count() > 0)
            {
                var offerEarningAndDiscountsList = await _offerEarningAndDiscountRepository.GetMultiple(x => x.OfferId == offerId);
                foreach (var offerOverviewObj in offerOverviews)
                {
                    var offerOverview = CommonHelper.Clone(offerOverviewObj);
                    bool dontSetDiscountAndEarning = false;
                    var earningGroups = new List<int>();
                    var orderEarningAndDiscounts = new List<OfferEarningAndDiscount>();
                    if (offerOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                    {
                        orderEarningAndDiscounts = offerEarningAndDiscountsList.Where(x => x.OfferId == offerId
                                                                                                        && x.ModuleType == Constants.PRODUCT).ToList();
                        if (offerOverview.Product_Id != null && offerOverview.Product_Id != 0)
                        {
                            var productObj = await _productsRepository.GetById(offerOverview.Product_Id ?? 0);
                            if (productObj != null)
                            {
                                if (productObj.SetNoDiscountAndEarning != null && (bool)productObj.SetNoDiscountAndEarning)//#18080
                                {
                                    dontSetDiscountAndEarning = true;
                                }
                                if (productObj.EarningGroupId != null && productObj.EarningGroupId != 0)
                                {
                                    earningGroups.Add((int)productObj.EarningGroupId);
                                }
                            }
                        }
                    }
                    //else if (orderOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                    //{
                    //    orderEarningAndDiscounts = orderEarningAndDiscountsList.Where(x => x.OrderId == orderId
                    //                                                                                    && x.ModuleType == Constants.HOUR).ToList();
                    //    if (orderOverview.Product_Id != null && orderOverview.Product_Id != 0)
                    //    {
                    //        earningGroups.Add((int)orderOverview.Product_Id);
                    //    }
                    //}
                    if (!dontSetDiscountAndEarning)
                    {
                        var earningWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                        var discountWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                        && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);


                        orderEarningAndDiscounts = orderEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds)).ToList();
                        if (orderEarningAndDiscounts.Count > 0
                            || earningWithoutGroupSelected != null
                            || discountWithoutGroupSelected != null)
                        {

                            //set earning
                            bool isOrderEarningSet = false;
                            var orderEarnPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);

                            try
                            {
                                if (earningGroups.Count > 0)
                                {
                                    var earningPercentageObj = orderEarnPercentages.FirstOrDefault(x => earningGroups.Intersect(JsonConvert.DeserializeObject<List<int>>(x.GroupIds)).Count() > 0);
                                    if (earningPercentageObj != null)
                                    {
                                        offerOverview.CostEarning_Percentage = earningPercentageObj.PercentageValue ?? 0;
                                        isOrderEarningSet = true;
                                    }
                                }
                            }
                            catch
                            {
                                //
                            }
                            if (!isOrderEarningSet && earningWithoutGroupSelected != null)
                            {
                                offerOverview.CostEarning_Percentage = earningWithoutGroupSelected.PercentageValue ?? 0;
                            }

                            //set discount
                            bool isOrderDiscountSet = false;
                            var orderDiscountPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                            try
                            {
                                if (earningGroups.Count > 0)
                                {
                                    var discountPercentageObj = orderDiscountPercentages.FirstOrDefault(x => earningGroups.Intersect(JsonConvert.DeserializeObject<List<int>>(x.GroupIds)).Count() > 0);
                                    if (discountPercentageObj != null)
                                    {
                                        offerOverview.Discount = discountPercentageObj.PercentageValue ?? 0;
                                        isOrderDiscountSet = true;
                                    }
                                }
                            }
                            catch
                            {
                                //
                            }
                            if (!isOrderDiscountSet && discountWithoutGroupSelected != null)
                            {
                                offerOverview.Discount = discountWithoutGroupSelected.PercentageValue ?? 0;
                            }
                        }
                    }

                    offerOverview.Base_Price = DoSalePriceCalculationWithCostMargin(offerOverview);

                    offerOverview = DoAllSummingForOrderOverview(offerOverview);

                    //calculate the cost earning if it is missing
                    offerOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(offerOverview);

                    offerOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                    offerOverview.Modified_On = DateTime.Now;
                    await _offerOrderOverviewRepository.Update(offerOverview);
                }

            }
            return true;
        }

        public async Task<bool> DoVatReCalculation(int offerId, List<int> ids)
        {
            var offerObj = await _offersRepository.GetById(offerId);
            if (offerObj != null)
            {
                CustomerSaleType customerSaleTypeObj = null;

                if (offerObj != null && offerObj.Customer_Id != 0)
                {
                    var customerObj = await _customersRepository.GetById((int)offerObj.Customer_Id);
                    if (customerObj != null && customerObj.SaleTypeId != null)
                    {
                        customerSaleTypeObj = await _customerSaleTypesRepository.GetById((int)customerObj.SaleTypeId);

                        if (customerSaleTypeObj != null)
                        {
                            var orderOverviews = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
                            if (ids != null && ids.Count > 0 && orderOverviews.Count() > 0)
                            {
                                orderOverviews = orderOverviews.Where(x => ids.Contains(x.Id));
                            }

                            // we should not update the invoiced rows
                            orderOverviews = orderOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

                            if (orderOverviews != null && orderOverviews.Count() > 0)
                            {
                                foreach (var orderOverviewObj in orderOverviews)
                                {
                                    var orderOverview = CommonHelper.Clone(orderOverviewObj);

                                    if (customerSaleTypeObj != null && customerSaleTypeObj.DefaultVatValue != null)
                                    {
                                        orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                                    }

                                    orderOverview = DoAllSummingForOrderOverview(orderOverview);
                                    orderOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                                    orderOverview.Modified_On = DateTime.Now;
                                    await _offerOrderOverviewRepository.Update(orderOverview);
                                }

                            }
                        }
                    }
                }
            }

            return true;
        }

        public async Task<bool> DoBulkEarningAndDiscountUpdate(int offerId, List<int> ids, OrderOverviewEarningAndDiscountBulkUpdate model)
        {
            var offerOverviews = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
            if (ids != null && ids.Count > 0 && offerOverviews.Count() > 0)
            {
                offerOverviews = offerOverviews.Where(x => ids.Contains(x.Id));
            }

            // we should not update the invoiced rows
            offerOverviews = offerOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

            if (offerOverviews != null && offerOverviews.Count() > 0)
            {
                foreach (var orderOverviewObj in offerOverviews)
                {
                    var offerOverview = CommonHelper.Clone(orderOverviewObj);
                    bool dontSetDiscountAndEarning = false;
                    if (offerOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                    {
                        if (offerOverview.Product_Id != null && offerOverview.Product_Id != 0)
                        {
                            var productObj = await _productsRepository.GetById(offerOverview.Product_Id ?? 0);
                            if (productObj != null)
                            {
                                if (productObj.SetNoDiscountAndEarning != null && (bool)productObj.SetNoDiscountAndEarning)//#18080
                                {
                                    dontSetDiscountAndEarning = true;
                                }
                            }
                        }
                    }
                    if (!dontSetDiscountAndEarning)
                    {
                        if (model.Discount != null)
                        {
                            offerOverview.Discount = model.Discount ?? 0;
                        }
                        
                        if (model.Earning != null)
                        {
                            offerOverview.CostEarning_Percentage = model.Earning ?? 0;
                        }

                        offerOverview.Base_Price = DoSalePriceCalculationWithCostMargin(offerOverview);

                        offerOverview = DoAllSummingForOrderOverview(offerOverview);

                        //calculate the cost earning if it is missing
                        offerOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(offerOverview);

                        offerOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                        offerOverview.Modified_On = DateTime.Now;
                        await _offerOrderOverviewRepository.Update(offerOverview);
                    }

                }

            }
            return true;
        }

        #region OrderPackageContentCalculation
        private async Task RecalculateParentFromChildren(Offer offerObj, OfferOrderOverview parentRow, List<OfferOrderOverview> childRows)
        {
            if (offerObj == null || parentRow == null)
            {
                return;
            }

            decimal totalQty = 0;
            decimal totalInvoiceQty = 0;
            decimal totalCost = 0;
            decimal totalCostPrice = 0;
            decimal totalSalePrice = 0;
            decimal totalIncludingVat = 0;
            decimal totalExcludingVat = 0;
            decimal totalDBValue = 0;

            foreach (var row in childRows)
            {
                if (row.Is_Parent_Row == true)
                {
                    continue;
                }

                var qty = row.Qty ?? 0;
                var toInvoice = row.To_Invoice ?? qty;
                var netPrice = row.Net_Price ?? 0;
                var basePrice = row.Base_Price ?? 0;
                var discount = row.Discount ?? 0;
                var earningPercentage = row.Earning_Percentage ?? 0;

                totalQty += qty;
                totalInvoiceQty += toInvoice;
                totalCost += row.Cost ?? 0;
                totalCostPrice += qty * netPrice;

                // Sale price calculation
                var salePrice = basePrice;
                if (earningPercentage > 0)
                {
                    salePrice += (salePrice * earningPercentage) / 100;
                }

                var itemTotalSalePrice =
                    salePrice * toInvoice * (1 - discount / 100);

                totalSalePrice += itemTotalSalePrice;
                totalIncludingVat += row.Price ?? 0;
                totalExcludingVat += row.Sum_Ex_Vat ?? 0;
                totalDBValue += row.DB ?? 0;
            }

            parentRow.Qty = totalQty;
            parentRow.To_Invoice = totalInvoiceQty;
            parentRow.Net_Price = totalCostPrice;
            parentRow.Base_Price = totalSalePrice;
            parentRow.Price = totalIncludingVat;
            parentRow.Sum_Ex_Vat = totalExcludingVat;
            parentRow.Cost = totalCost;

            parentRow = DoAllSummingForOrderOverview(parentRow);
            parentRow.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(parentRow);

            parentRow.Modified_On = DateTime.UtcNow;
            await _offerOrderOverviewRepository.Update(parentRow);
        }

        public async Task UpdateCalculationOnRelatedParentData(Offer orderObj, OfferOrderOverview orderOverview)
        {
            // when child is directly edited!
            if (orderOverview != null)
            {
                var orderOverviewsList = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == orderObj.Id);
                var orderOverviews = orderOverviewsList.ToList();

                int? packageId = orderOverview.PackageId != null && orderOverview.PackageId != 0 ? orderOverview.PackageId : 0;
                int? mainPackageId = orderOverview.MainPackageId != null && orderOverview.MainPackageId != 0 ? orderOverview.MainPackageId : 0;

                int contentId = packageId != 0 ? packageId ?? 0 : mainPackageId ?? 0;
                if (contentId > 0)
                {
                    var parentModel = orderOverviews.Find(x => x.Id == contentId);
                    if (parentModel != null)
                    {
                        var productObj = await _productsRepository.GetSingle(x => x.Id == parentModel.Product_Id);
                        if (productObj == null) productObj = new Product();

                        if (productObj.OpenStructure == true || parentModel.IsFixedPriceRow == true) // If only it is open structure/fixedpricerow then we have to do the parent calculation!
                        {
                            var exchangeRate = await getExchangeRate(orderObj);
                            var currentPackageChildren = orderOverviews.Where(x => (x.PackageId != null && x.PackageId == parentModel.Id) || (x.MainPackageId != null && x.MainPackageId == parentModel.Id)).ToList();

                            orderOverview = DoAllSummingForOrderOverview(orderOverview); // update current children!

                            orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                            if (currentPackageChildren != null && currentPackageChildren.Count > 0)
                            {
                                var parentPackage = await calculateParentPackageRow(parentModel, currentPackageChildren, exchangeRate);
                                if (parentPackage != null)
                                {
                                    parentPackage = await _offerOrderOverviewRepository.Update(parentPackage);
                                }
                            }

                            if (parentModel.MainPackageId != null && parentModel.MainPackageId != 0)
                            {
                                await UpdateCalculationOnRelatedParentData(orderObj, parentModel);
                            }
                        }
                    }
                }
            }
        }

        public async Task UpdateDataOnChildrenAndNestedChildren(Offer orderObj, OfferOrderOverview orderOverview)
        {
            if (orderOverview != null)
            {
                var orderOverviewsList = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == orderObj.Id);

                var exchangeRate = await getExchangeRate(orderObj);
                orderOverview = DoAllSummingForOrderOverview(orderOverview);
                orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                decimal parentQty = orderOverview.Qty ?? 0;

                List<OrderOverview> directChildrenList = new List<OrderOverview>();

                // Update the calculation on the direct contents!
                var directContents = orderOverviewsList.Where(x => x.PackageId == orderOverview.Id).ToList();
                if (directContents != null && directContents.Count > 0)
                {
                    foreach (var item in directContents)
                    {
                        var orderItem = item;
                        if (item.OriginalQty == null || item.OriginalQty == 0) item.OriginalQty = item.Qty;
                        var updatedQty = item.OriginalQty * parentQty;
                        orderItem.Qty = updatedQty;
                        orderItem.To_Invoice = updatedQty;

                        orderItem = DoAllSummingForOrderOverview(orderItem);
                        orderItem.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderItem);

                        await _offerOrderOverviewRepository.Update(orderItem);
                    }
                }

                // Update the calculation on the direct nested packages and its contents!
                await calculateForNestedPackages(orderObj, orderOverview, exchangeRate);

                // to update the price details from current to upwards!
                await UpdateCalculationOnRelatedParentData(orderObj, orderOverview);
            }
        }

        private async Task calculateForNestedPackages(Offer orderObj, OfferOrderOverview orderOverview, decimal exchangeRate)
        {
            var orderOverviewsList = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == orderObj.Id);
            var mainParents = orderOverviewsList.Where(x => x.MainPackageId == orderOverview.Id);
            if (mainParents != null && mainParents.Count() > 0)
            {
                var parentMaterial = orderOverviewsList.FirstOrDefault(x => x.Id == orderOverview.Id);
                if (parentMaterial != null)
                {
                    foreach (var item in mainParents)
                    {
                        var orderItem = item;
                        if (item.OriginalQty == null || item.OriginalQty == 0) item.OriginalQty = item.Qty;
                        var updatedQty = item.OriginalQty * parentMaterial.Qty;
                        orderItem.Qty = updatedQty;
                        orderItem.To_Invoice = updatedQty;

                        orderItem = DoAllSummingForOrderOverview(orderItem);

                        orderItem.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderItem);

                        await _offerOrderOverviewRepository.Update(orderItem);

                        await UpdateDataOnChildrenAndNestedChildren(orderObj, item);
                    }
                }
            }
        }
        #endregion
    }
}
