using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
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
using static Avalia.Urdal.BLL.Models.ShopboxWrapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopboxBasketsController : ControllerBase
    {
        private readonly IDBRepository<ShopboxBasket> _shopboxBasketManipulations;
        private readonly IDBRepository<ShopboxBasketItem> _baseketItemsManipulations;
        public ShopboxBasketsController(IDBRepository<ShopboxBasket> shopboxBasketManipulations,
            IDBRepository<ShopboxBasketItem> baseketItemsManipulations)
        {
            _shopboxBasketManipulations = shopboxBasketManipulations;
            _baseketItemsManipulations = baseketItemsManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ShopboxBasket>> Get()
        {
            return await _shopboxBasketManipulations.GetAll();
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ShopboxBasketsPaginationModel>>> Paginate(
           [FromServices] IDBProcedureRepository dBProcedureRepository,
           ShopboxBasketsPaginationRequest paginationRequest)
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
            parameters.Add("@type", paginationRequest.Type);
            parameters.Add("@status", paginationRequest.Status);
            parameters.Add("@search", searchTerm);

            PaginationResponse<ShopboxBasketsPaginationModel> paginationResult = new PaginationResponse<ShopboxBasketsPaginationModel>();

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

            paginationResult.items = await dBProcedureRepository.PaginateShopboxBaskets(parameters);
            paginationResult.total = paginationResult.items == null || paginationResult.items.ToList().Count() == 0 ? 0 : paginationResult.items.FirstOrDefault().Total;
            return paginationResult;
        }


        [HttpGet]
        [Route("get_customer_view")]
        public async Task<ActionResult<List<ShopboxTransactionCustomerView>>> GetCustomerView(
            [FromServices] IDBRepository<Customer> companyRepository
            )
        {
            List<ShopboxTransactionCustomerView> result = new List<ShopboxTransactionCustomerView>();
            var records = await _shopboxBasketManipulations.GetAll();
            var groupedByCustomer = records.GroupBy(x => x.Customer);
            var allCustomers = await companyRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithShopboxId>();
            foreach (var item in groupedByCustomer)
            {
                ShopboxTransactionCustomerView view = new ShopboxTransactionCustomerView();
                var customerObj = allCustomers.FirstOrDefault(x => x.Shopbox_Id != null && x.Shopbox_Id.ToString() == item.Key);
                if (customerObj != null)
                {
                    view.Customer_Id = customerObj.Id.ToString();
                    view.Customer_Name = customerObj.Name;
                }
                else
                {
                    view.Customer_Id = null;
                    view.Customer_Name = "(none)";
                }
                view.Total_Transactions = item.Count();
                view.Total_Amount = item.Sum(x => x.Total_Amount);
                var invoicedRecords = item.Where(x => x.Is_Invoiced != null && (bool)x.Is_Invoiced);
                view.Total_Invoiced = invoicedRecords.Count();
                view.Total_Invoiced_Amount = invoicedRecords.Sum(x => x.Total_Amount);
                var yetToInvoiceRecords = item.Where(x => (x.Is_Invoiced == null || !(bool)x.Is_Invoiced)
                                            && (x.Is_Cancelled == null || !(bool)x.Is_Cancelled));
                view.Total_Yet_To_Invoice = yetToInvoiceRecords.Count();
                view.Total_Yet_To_Invoice_Amount = yetToInvoiceRecords.Sum(x => x.Total_Amount);
                var cancelledRecords = item.Where(x => x.Is_Cancelled != null && (bool)x.Is_Cancelled);
                view.Total_Cancelled = cancelledRecords.Count();
                view.Total_Cancelled_Amount = cancelledRecords.Sum(x => x.Total_Amount);
                result.Add(view);
            }

            List<ShopboxTransactionCustomerView> finalResult = new List<ShopboxTransactionCustomerView>();
            var viewGroupedByCustomer = result.GroupBy(x => x.Customer_Id);
            foreach (var item in viewGroupedByCustomer)
            {
                ShopboxTransactionCustomerView view = new ShopboxTransactionCustomerView();
                view.Customer_Id = item.FirstOrDefault().Customer_Id;
                view.Customer_Name = item.FirstOrDefault().Customer_Name;
                view.Total_Transactions = item.Sum(x => x.Total_Transactions);
                view.Total_Amount = item.Sum(x => x.Total_Amount);
                view.Total_Invoiced = item.Sum(x => x.Total_Invoiced);
                view.Total_Invoiced_Amount = item.Sum(x => x.Total_Invoiced_Amount);
                view.Total_Yet_To_Invoice = item.Sum(x => x.Total_Yet_To_Invoice);
                view.Total_Yet_To_Invoice_Amount = item.Sum(x => x.Total_Yet_To_Invoice_Amount);
                view.Total_Cancelled = item.Sum(x => x.Total_Cancelled);
                view.Total_Cancelled_Amount = item.Sum(x => x.Total_Cancelled_Amount);
                finalResult.Add(view);
            }
            return finalResult;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShopboxBasket>> Get(int id)
        {
            var resultObj = await _shopboxBasketManipulations.GetSingle(x => x.Id == id);
            if (resultObj != null && resultObj.Creation_Time != null) resultObj.Created_Time_Formated = CommonHelper.UnixTimeStampToDateTime((double)resultObj.Creation_Time);
            return resultObj;
        }

        [HttpGet]
        [Route("get_basket_items/{id}")]
        public async Task<IEnumerable<ShopboxBasketItem>> GetBasketItems(string id)//basket id
        {
            return await _baseketItemsManipulations.GetMultiple(x => x.Basket_Id == id);
        }

    }
}
