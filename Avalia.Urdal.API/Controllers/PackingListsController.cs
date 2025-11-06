using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using System;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PackingListsController : ControllerBase
    {
        private readonly IOrderOverviewServices _orderOverviewServices;
        public PackingListsController(IOrderOverviewServices orderOverviewServices)
        {
            _orderOverviewServices = orderOverviewServices;
        }

        [HttpPost]
        [Route("save_packing/{order_id}")]
        public async Task<PackingListResponse> SavePacking(int order_id, [FromBody] List<PackingListSaveModel> models)
        {
            return await _orderOverviewServices.SavePackingList(order_id, 0, models);
        }

        [HttpPost]
        [Route("quick_packing")]
        public async Task<bool> QuickPacking(QuickPickModel model)
        {
            return await _orderOverviewServices.QuickPickHandler(model);
        }

        [HttpPost]
        [Route("reverse_packing/{order_id}")]
        public async Task ReversePacking(int order_id, bool putBackStock, [FromBody] List<PackingListSaveModel> models)
        {
            await _orderOverviewServices.ReversePackingList(order_id, models, putBackStock);
        }

        [HttpPost]

        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<PackingList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("query_packinglistitems")]
        public async Task<ActionResult<dynamic>> QueryItems(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<PackingListItem> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("packinglist_items/{id}")]
        public async Task<ActionResult<List<PackingListItemReportModel>>> GetPack(
            [FromServices] IDBRepository<PackingList> packingListRepository,
            [FromServices] IDBRepository<PackingListItem> packingListItemRepository,
            [FromServices] IDBRepository<OrderOverview> orderOverviewRepository,
            [FromServices] IDBRepository<ProductUnit> unitRepository,
            [FromServices] IDBRepository<SystemConfiguration_V2> systemConfigV2,
            [FromServices] IDBRepository<Product> productRepository,
            int id, int orderId = 0, bool downloadAll = false)
        {
            List<PackingListItemReportModel> list = new List<PackingListItemReportModel>();

            List<int> packingListIds = new List<int>();
            var packedObj = new PackingList();
            if (!downloadAll)
            {
                packedObj = await packingListRepository.GetSingle(x => x.Id == id);
                packingListIds.Add(packedObj.Id);
                if (packedObj == null) return list;
            } else
            {
                packedObj.OrderId = orderId;
                var allPackedForOrders = await packingListRepository.GetMultiple(x => x.OrderId == orderId);
                if (allPackedForOrders != null && allPackedForOrders.Any())
                {
                    packingListIds.AddRange(allPackedForOrders.Select(x => x.Id));
                }
            }

            // Fetch related data
            var packListItemObjs = await packingListItemRepository.GetMultiple(x => packingListIds.Contains(x.PackingListId));
            var allMaterialIds = packListItemObjs.Select(x => x.OrderOverviewId).ToList();

            var systemConfig = await systemConfigV2.GetSingle(x => x.KeyName == Constants.PRINT_ONLY_PACKAGE_FOR_PACKING);
            bool showOnlyPackage = bool.TryParse(systemConfig?.Value, out var parsed) && parsed;

            var materials = new List<OrderOverview>();
            if (downloadAll)
            {
                materials = (await orderOverviewRepository.GetMultiple(x => x.Order_Id == packedObj.OrderId)).ToList();
            }
            else
            {
                materials = (await orderOverviewRepository.GetMultiple(x => allMaterialIds.Contains(x.Id))).ToList();
            }

            var alreadyPackedItems = await packingListItemRepository.GetMultiple(x => allMaterialIds.Contains(x.OrderOverviewId)) ?? new List<PackingListItem>();

            var packedIds = alreadyPackedItems.Select(x => x.PackingListId).ToList();
            var allSlips = await packingListRepository.GetMultiple(x => packedIds.Contains(x.Id));

            var getSlipsAfterTheCurrenOne = allSlips.Where(x => x.DateOn < packedObj.DateOn).ToList();
            var availableAlreadyPackedSlips = getSlipsAfterTheCurrenOne.Select(x => x.Id).ToList();

            var allUnits = await unitRepository.GetAll();

            // Process materials
            foreach (var material in materials)
            {
                var getAlreadyPacked = alreadyPackedItems
                    .Where(x => availableAlreadyPackedSlips.Contains(x.PackingListId) && x.OrderOverviewId == material.Id);

                var alreadyPackedQty = getAlreadyPacked.Sum(x => x.PackedQty ?? 0);
                var packedQty = packListItemObjs.Where(x => x.OrderOverviewId == material.Id).Sum(x => x.PackedQty ?? 0);
                var restQty = material.Qty - (alreadyPackedQty + packedQty) ?? 0;

                DateTime? packedOnValue = packedObj.DateOn;
                if (packedQty > 0 && packedOnValue == null)
                {
                    var firstPackedItem = packListItemObjs.FirstOrDefault(x => x.OrderOverviewId == material.Id);
                    if (firstPackedItem != null)
                    {
                        var firstPackedObj = await packingListRepository.GetSingle(x => x.Id == firstPackedItem.PackingListId);
                        if (firstPackedObj != null)
                        {
                            packedOnValue = firstPackedObj.DateOn;
                        }
                    }

                }

                var packingListItem = new PackingListItemReportModel
                {
                    Id = packedObj.Id,
                    OrderOverviewId = material.Id,
                    OrderOverview_Number = material.Number,
                    OrderOverview_Description = material.Description,
                    OrderOverview_Batchnumber = material.BatchNumber,
                    OrderOverview_Comments = material.Comments,
                    OrderOverview_UnitId = material.Unit_Id,
                    OrderOverview_OrderIndex = material.Order_Index,
                    PackinglistId = packedObj.Id,
                    PackageId = material.PackageId,
                    IsPackage = material.IsPackage ?? false,
                    MainPackageId = material.MainPackageId,
                    Packinglist_DateOn = packedOnValue,
                    Qty = material.Qty ?? 0,
                    PackedQty = packedQty,
                    RestQty = restQty,
                    AlreadyPackedQty = alreadyPackedQty
                };

                // Add unit translations
                if (allUnits != null)
                {
                    var unitObj = allUnits.FirstOrDefault(x => x.Id == material.Unit_Id);
                    if (unitObj != null)
                    {
                        packingListItem.ProductUnit_Translations = unitObj.Translations;
                    }
                }

                list.Add(packingListItem);
            }

            if (showOnlyPackage)
            {
                var allMaterials = await orderOverviewRepository.GetMultiple(x => x.Order_Id == packedObj.OrderId && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL) && x.Product_Id != null && x.Product_Id > 0);
                if (allMaterials != null && allMaterials.Any())
                {
                    var productIds = allMaterials.Select(x => x.Product_Id).ToList();
                    var productList = await productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithUnit>(x => productIds.Contains(x.Id) && x.StockItem == true);

                    var relatedPacked = new List<PackingList>();
                    if (downloadAll)
                    {
                        relatedPacked = (await packingListRepository.GetMultiple(x => x.OrderId == packedObj.OrderId)).ToList();
                    }
                    else
                    {
                        relatedPacked = (await packingListRepository.GetMultiple(x => x.Id == id)).ToList();
                        var getAlreadyPackedList = relatedPacked.FirstOrDefault();
                        if (getAlreadyPackedList != null)
                        {
                            var getRelatedPacked = (await packingListRepository.GetMultiple(x => x.Id != id && x.OrderId == getAlreadyPackedList.OrderId && x.DateOn < getAlreadyPackedList.DateOn)).ToList();
                            relatedPacked.AddRange(getRelatedPacked);
                        }
                    }
                    if (relatedPacked != null)
                    {
                        var allPackedIds = relatedPacked.Select(x => x.Id).Distinct().ToList();
                        var orderPackedItems = await packingListItemRepository.GetMultiple(x => allPackedIds.Contains(x.PackingListId));
                        var result = getOnlyPackagesOutOfPacked(list, allMaterials.ToList(), productList.ToList(), allUnits.ToList(), orderPackedItems.ToList(), relatedPacked.ToList());
                        return result.OrderBy(x => x.OrderOverview_OrderIndex).ToList();
                    }
                }
            }

            return list.OrderBy(x => x.OrderOverview_OrderIndex).ToList();
        }

        private List<PackingListItemReportModel> getOnlyPackagesOutOfPacked(List<PackingListItemReportModel> list, List<OrderOverview> materialList, List<DTO_ProductSimplifiedModelWithUnit> productList,
            List<ProductUnit> allUnits, List<PackingListItem> orderPackedItems, List<PackingList> packingList)
        {
            // direct packed content!
            var topListProducts = list.Where(x => (x.PackageId == null || x.PackageId == 0) && (x.MainPackageId == null || x.MainPackageId == 0)).ToList();

            var packagesToInclude = list.Where(x => (x.PackageId != null && x.PackageId > 0) || (x.MainPackageId != null && x.MainPackageId > 0)).ToList();
            if (packagesToInclude!= null && packagesToInclude.Any())
            {
                foreach (var package in packagesToInclude)
                {
                    int packageId = 0;
                    if (package.PackageId != null && package.PackageId > 0)
                    {
                        packageId = package.PackageId ?? 0;
                    }
                    else if (package.MainPackageId != null && package.MainPackageId > 0)
                    {
                        packageId = package.MainPackageId ?? 0;
                    }
                    var materialItem = getFirstParent(materialList, packageId);
                    if (materialItem != null)
                    {
                        // including the packed parent package!
                        topListProducts.Add(new PackingListItemReportModel() { OrderOverviewId = materialItem.Id, OrderOverview_Number = materialItem.Number, OrderOverview_Description = materialItem.Description, Qty = materialItem.Qty ?? 0, PackageId = materialItem.PackageId, MainPackageId = materialItem.MainPackageId, IsPackage = materialItem.IsPackage ?? false, OrderOverview_Comments = materialItem.Comments, Packinglist_DateOn = package.Packinglist_DateOn, OrderOverview_UnitId = materialItem.Unit_Id, OrderOverview_OrderIndex = materialItem.Order_Index });
                    }
                }
            }
            else
            {
                // if no package found under packed row!
                return list;
            }
            
            var convertedMaterialList = new List<PackingListItemReportModel>();
            foreach (var item in materialList)
            {
                var isProductStockItem = productList.FirstOrDefault(x => x.Id == item.Product_Id);
                if (isProductStockItem != null)
                {
                    var packedObj = new PackingList();
                    var packedItemObj = orderPackedItems.FirstOrDefault(x => x.OrderOverviewId == item.Id);
                    var totalPacked = orderPackedItems.Where(x => x.OrderOverviewId == item.Id)?.Sum(x => x.PackedQty) ?? 0;
                    decimal packedQty = 0;
                    if (packedItemObj != null)
                    {
                        packedQty = totalPacked;
                        packedObj = packingList.FirstOrDefault(x => x.Id == packedItemObj.PackingListId);
                    }
                    convertedMaterialList.Add(new PackingListItemReportModel() { OrderOverviewId = item.Id, PackedQty = packedQty, OrderOverview_Number = item.Number, OrderOverview_Description = item.Description, Qty = item.Qty ?? 0, PackageId = item.PackageId, MainPackageId = item.MainPackageId, IsPackage = item.IsPackage ?? false, OrderOverview_Comments = item.Comments, Packinglist_DateOn = packedObj != null ? packedObj.DateOn : null, OrderOverview_UnitId = item.Unit_Id, OrderOverview_OrderIndex = item.Order_Index });
                }
            }

            topListProducts = topListProducts.DistinctBy(x => x.OrderOverviewId).ToList();

            List<PackingListItemReportModel> finalList = new List<PackingListItemReportModel>();
            foreach (var product in topListProducts)
            {
                if (product.IsPackage)
                {
                    List<PackingListItemReportModel> childRecords = new List<PackingListItemReportModel>();
                    getAllChildrenForParent(convertedMaterialList, product, childRecords);
                    getContents(product, childRecords);
                    if (product.MainPackageId == null || product.MainPackageId == 0)
                    {
                        if (allUnits != null)
                        {
                            var unitObj = allUnits.FirstOrDefault(x => x.Id == product.OrderOverview_UnitId);
                            if (unitObj != null)
                            {
                                product.ProductUnit_Translations = unitObj.Translations;
                            }
                        }
                        finalList.Add(product);
                    }
                }
                else
                {
                    finalList.Add(product);
                }
            }
            return finalList;
        }

        private OrderOverview getFirstParent(List<OrderOverview> allMaterials, int packageId)
        {
            var materialItem = allMaterials.FirstOrDefault(x => x.Id == packageId);
            if (materialItem != null)
            {
                if (materialItem.MainPackageId != null && materialItem.MainPackageId != 0)
                {
                    return getFirstParent(allMaterials, materialItem.MainPackageId ?? 0);
                }
                return materialItem;
            }
            return null;
        }

        private void getAllChildrenForParent(List<PackingListItemReportModel> orderOverviews, PackingListItemReportModel parentRow, List<PackingListItemReportModel> childRecords)
        {
            var directChildren = orderOverviews.Where(x => (x.PackageId != null && x.PackageId == parentRow.OrderOverviewId) || (x.MainPackageId != null && x.MainPackageId == parentRow.OrderOverviewId));
            foreach (var child in directChildren)
            {
                childRecords.Add(child);
                if (child.MainPackageId != null)
                {
                    getAllChildrenForParent(orderOverviews, child, childRecords);
                }
            }
            if (!childRecords.Exists(x => x.OrderOverviewId == parentRow.OrderOverviewId))
            {
                if (parentRow.MainPackageId != null)
                {
                    var subParent = orderOverviews.FirstOrDefault(x => x.OrderOverviewId == parentRow.MainPackageId);
                    if (subParent != null)
                    {
                        childRecords.Add(subParent);
                        getAllChildrenForParent(orderOverviews, subParent, childRecords);
                    }
                }
            }
        }

        private List<PackingListItemReportModel> getContents(PackingListItemReportModel contentPackage, List<PackingListItemReportModel> packageProducts)
        {
            var innerContents = new List<PackingListItemReportModel>();

            // Filter content products and packages
            var contentProducts = packageProducts.Where(x => x.PackageId == contentPackage.OrderOverviewId).ToList();
            var contentPackages = packageProducts.Where(x => x.MainPackageId == contentPackage.OrderOverviewId).ToList();

            foreach (var package in contentPackages)
            {
                if (package.IsPackage)
                {
                    getContents(package, packageProducts);
                }
            }

            innerContents.AddRange(contentProducts);
            innerContents.AddRange(contentPackages);

            decimal totalVal = innerContents.Aggregate(0m, CalculateTotalPercent);

            decimal totalPercent = totalVal / (innerContents.Count > 0 ? innerContents.Count : 1);

            // Calculate and assign picked quantity for the content package
            var pickedValue = (totalPercent * (contentPackage.Qty)) / 100;
            contentPackage.PackedQty = pickedValue > 0 ? pickedValue : 0;
            contentPackage.RestQty = Math.Round((contentPackage.Qty - contentPackage.PackedQty), 2, MidpointRounding.AwayFromZero);

            return innerContents;
        }

        private decimal CalculateTotalPercent(decimal val, PackingListItemReportModel product)
        {
            decimal percent = 0;
            if (product.PackedQty > 0 && product.Qty > 0)
            {
                percent = (product.PackedQty / product.Qty) * 100;
            }
            return val + percent;
        }

        [HttpGet]
        [Route("get_pack/{orderoverview_id}")]
        public async Task<ActionResult<List<PackingListViewModel>>> GetPack(
            [FromServices] IDBRepository<PackingList> packingListRepository,
            [FromServices] IDBRepository<PackingListItem> packingListItemRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IMapper mapper,
            int orderoverview_id)
        {
            List<PackingListViewModel> list = new List<PackingListViewModel>();
            var packListObjs = await packingListItemRepository.GetMultiple(x => x.OrderOverviewId == orderoverview_id);
            if (packListObjs.Any())
            {
                foreach (var pack in packListObjs)
                {
                    var packObj = await packingListRepository.GetSingle(x => x.Id == pack.PackingListId);
                    if (packObj != null)
                    {
                        var result = mapper.Map<PackingListViewModel>(packObj);

                        if (result.PackedBy != null)
                        {
                            var userObj = await usersRepository.GetById((int)result.PackedBy);
                            if (userObj != null)
                            {
                                result.PackedByName = userObj.Name;
                            }
                        }
                        list.Add(result);
                    }
                }
            }
            return list;
        }

        [HttpGet]
        [Route("get_pack_list_for_order/{orderId}")]
        public async Task<ActionResult<List<PackingListViewModel>>> GetPackForOrder(
            [FromServices] IDBRepository<PackingList> packingListRepository,
            [FromServices] IDBRepository<PackingListItem> packingListItemRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IMapper mapper,
            int orderId)
        {
            List<PackingListViewModel> packingListViewModels = new List<PackingListViewModel>();
            var packObjs = await packingListRepository.GetMultiple(x => x.OrderId == orderId);
            if (packObjs != null)
            {
                var listOfIds = packObjs.Select(x => x.Id).ToList();
                var packLists = await packingListItemRepository.GetMultiple(x => listOfIds.Contains(x.PackingListId));
                if (packLists != null)
                {
                    foreach (var packObj in packObjs)
                    {
                        var products = packLists.Where(x => x.PackingListId == packObj.Id);

                        if (products != null && products.Count() > 0)
                        {
                            var result = mapper.Map<PackingListViewModel>(packObj);

                            if (result.PackedBy != null)
                            {
                                var userObj = await usersRepository.GetById((int)result.PackedBy);
                                if (userObj != null)
                                {
                                    result.PackedByName = userObj.Name;
                                }
                            }

                            result.ProductCount = products.Count();

                            packingListViewModels.Add(result);
                        }
                    }
                }
            }
            return packingListViewModels;
        }
    }
}
