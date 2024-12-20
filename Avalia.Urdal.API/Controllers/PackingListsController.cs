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
using Avalia.Urdal.DTO;
using System.Linq;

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
        public async Task<PackingList> SavePacking(int order_id, [FromBody] List<PackingListSaveModel> models)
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
            int id)
        {
            List<PackingListItemReportModel> list = new List<PackingListItemReportModel>();

            var packedObj = await packingListRepository.GetSingle(x => x.Id == id);
            if (packedObj == null) return list;

            // Fetch related data
            var packListItemObjs = await packingListItemRepository.GetMultiple(x => x.PackingListId == packedObj.Id);
            var allMaterialIds = packListItemObjs.Select(x => x.OrderOverviewId).ToList();

            var materials = await orderOverviewRepository.GetMultiple(x => allMaterialIds.Contains(x.Id));
            var alreadyPackedItems = await packingListItemRepository.GetMultiple(x => allMaterialIds.Contains(x.OrderOverviewId)) ?? new List<PackingListItem>();

            var packedIds = alreadyPackedItems.Select(x => x.PackingListId).ToList();
            var allSlips = await packingListRepository.GetMultiple(x => packedIds.Contains(x.Id));

            var getSlipsAfterTheCurrenOne = allSlips.Where(x => x.DateOn < packedObj.DateOn).ToList();
            var availableAlreadyPackedSlips = getSlipsAfterTheCurrenOne.Select(x => x.Id).ToList();

            var allUnitIds = materials.Select(x => x.Unit_Id).ToList();
            var allUnits = await unitRepository.GetMultiple(x => allUnitIds.Contains(x.Id));

            // Process materials
            foreach (var material in materials)
            {
                var getAlreadyPacked = alreadyPackedItems
                    .Where(x => availableAlreadyPackedSlips.Contains(x.PackingListId) && x.OrderOverviewId == material.Id);

                var alreadyPackedQty = getAlreadyPacked.Sum(x => x.PackedQty ?? 0);
                var packedQty = packListItemObjs.Where(x => x.OrderOverviewId == material.Id).Sum(x => x.PackedQty ?? 0);
                var restQty = material.Qty - (alreadyPackedQty + packedQty) ?? 0;

                var packingListItem = new PackingListItemReportModel
                {
                    Id = packedObj.Id,
                    OrderOverviewId = material.Id,
                    OrderOverview_Number = material.Number,
                    OrderOverview_Description = material.Description,
                    OrderOverview_Batchnumber = material.BatchNumber,
                    OrderOverview_Comments = material.Comments,
                    PackinglistId = packedObj.Id,
                    Packinglist_DateOn = packedObj.DateOn,
                    Qty = material.Qty ?? 0,
                    PackedQty = packedQty,
                    RestQty = restQty,
                    AlreadyPackedQty = alreadyPackedQty
                };

                // Add unit translations
                var unitObj = allUnits.FirstOrDefault(x => x.Id == material.Unit_Id);
                if (unitObj != null)
                {
                    packingListItem.ProductUnit_Translations = unitObj.Translations;
                }

                list.Add(packingListItem);
            }

            return list;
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
