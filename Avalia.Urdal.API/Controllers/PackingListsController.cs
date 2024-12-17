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
        [Route("get_pack/{orderoverview_id}")]
        public async Task<ActionResult<PackingList>> GetPack(
            [FromServices] IDBRepository<PackingList> packingListRepository,
            [FromServices] IDBRepository<PackingListItem> packingListItemRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IMapper mapper,
            int orderoverview_id)
        {
            var packListObj = await packingListItemRepository.GetSingle(x => x.OrderOverviewId == orderoverview_id);
            if (packListObj != null)
            {
                var packObj = await packingListRepository.GetSingle(x => x.Id == packListObj.PackingListId);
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
                    return result;
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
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
