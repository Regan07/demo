using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpencartSaleOrdersController : ControllerBase
    {
        private readonly IDBRepository<OpencartSaleOrder> _dBRepository;
        public OpencartSaleOrdersController(IDBRepository<OpencartSaleOrder> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<OpencartSaleOrderPaginationModel>>> Paginate(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OpencartOrderPaginationRequest paginationRequest)
        {

            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@customerid", paginationRequest.CustomerId);
            parameters.Add("@search", searchTerm);

            PaginationResponse<OpencartSaleOrderPaginationModel> paginationResult = new PaginationResponse<OpencartSaleOrderPaginationModel>();

            if (length < 0)
            {
                length = Int32.MaxValue;
            }

            if (length == 0)
            {
                length = 1;//for safety
            }

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            paginationResult.items = await dBProcedureRepository.PaginateOpencartSalesOrder(parameters);
            paginationResult.total = paginationResult.items == null || paginationResult.items.ToList().Count == 0 ? 0 : paginationResult.items.FirstOrDefault().TotalResult;
            return paginationResult;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OpencartSaleOrder>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_items/{id}")]
        public async Task<ActionResult<List<OpencartSaleOrderItemViewModel>>> GetItems(
            [FromServices] IDBRepository<OpencartSaleOrderItem> saleOrderItemsRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IMapper _mapper,
            string id)
        {
            List<OpencartSaleOrderItemViewModel> result = new List<OpencartSaleOrderItemViewModel>();
            var orderItems = await saleOrderItemsRepository.GetMultiple(x => x.SaleOrderId == id);
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithNameAndOpencartId>();
            if (orderItems != null)
            {
                foreach (var item in orderItems)
                {
                    var itemViewModel = _mapper.Map<OpencartSaleOrderItemViewModel>(item);
                    var productObj = allProducts.FirstOrDefault(x => x.Opencart_Id == item.product_id);
                    if (productObj != null)
                    {
                        itemViewModel.ProductName = productObj.Name;
                        itemViewModel.ProductNumber = productObj.Number;
                    }
                    result.Add(itemViewModel);
                }
            }
            return result;
        }
    }
}
