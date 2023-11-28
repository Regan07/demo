using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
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
    public class OfferOrderOverviewController : Controller
    {

        private readonly IOfferOrderOverviewService _offerOverviewServices;
        private readonly IDBRepository<OfferOrderOverview> _offerOrderRepository;
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Currency> _currencyRepository;
        public OfferOrderOverviewController(IOfferOrderOverviewService offerOverviewServices,
            IDBRepository<OfferOrderOverview> offerOrderRepository,
            IDBRepository<Offer> offersRepository,
            IAuthServices authServices,
            IDBRepository<Currency> currencyRepository)
        {
            _offerOverviewServices = offerOverviewServices;
            _offerOrderRepository = offerOrderRepository;
            _authServices = authServices;
            _offersRepository = offersRepository;
            _currencyRepository = currencyRepository;
        }

        [HttpGet]
        [Route("get_view/{order_id}/{invoicedFilter}")]
        public async Task<IEnumerable<OfferOrderOverview>> GetView(
            [FromServices] IOfferOrderOverviewService dBProcedureRepository,
            int order_id, int invoicedFilter)
        {
            //DynamicParameters parameters = new DynamicParameters();
            //parameters.Add("@order_id", order_id);
            var _list = await dBProcedureRepository.GetOverView(order_id);

            return _list;//ALL
            //return _orderOverviewServices.GetOverView(order_id);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
             [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OfferOrderOverview> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OfferOrderOverview>> Put(int id, OfferOrderOverview item)
        {
            int userId = _authServices.GetUserId();
            var obj = await _offerOrderRepository.GetById(id);
            if (obj != null)
            {
                item.Created_By = obj.Created_By;
                item.Created_On = obj.Created_On;
                item.Modified_On = DateTime.Now;
                item.Modified_By = userId;
                item = _offerOverviewServices.DoAllSummingForOrderOverview(item);
                var newObj = await _offerOrderRepository.Update(item);

                // await _syncForIntegrations.SyncOrderProducts(item.Order_Id, new List<OrderOverview> { item });

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult<OfferOrderOverview>> Post(OfferOrderOverview obj)
        {
            int userId = _authServices.GetUserId();
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;
            obj.Modified_By = userId;
            obj.Modified_On = DateTime.Now;
            obj.Order_Index = Int32.MaxValue;
            var newObj = await _offerOrderRepository.Add(obj);

            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{order_id}")]
        public async Task<ActionResult<List<OfferOrderOverview>>> BulkSave(int order_id,
            [FromBody] List<OfferOrderOverview> items)
        {
            int userId = _authServices.GetUserId();
            List<OfferOrderOverview> result = new List<OfferOrderOverview>();
            var existingItems = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == order_id);
            if (items != null && items.Count > 0)
            {
                int orderIndex = 0;
                foreach (var item in items)
                {
                    orderIndex++;
                    item.Order_Index = orderIndex;

                    item.Offer_Id = order_id;
                    if (item.Id == 0)
                    {
                        item.Created_By = userId;
                        item.Created_On = DateTime.Now;
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;
                        var newObj = await _offerOrderRepository.Add(item);
                        result.Add(newObj);
                    }
                    else
                    {
                        var existingObj = existingItems.FirstOrDefault(x => x.Id == item.Id);
                        if (existingObj != null)
                        {
                            item.Created_On = existingObj.Created_On;
                            item.Created_By = existingObj.Created_By;
                            item.Tripletex_Id = existingObj.Tripletex_Id;
                            item.Tripletex_Url = existingObj.Tripletex_Url;
                        }
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;
                        var newObj = await _offerOrderRepository.Update(item);
                        result.Add(newObj);
                    }
                }
            }
            return result;
        }

        [HttpPost]
        [Route("exclude_rows")]
        public async Task<ActionResult<bool>> ExcludeRows([FromBody] List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                var records = await _offerOrderRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = true;
                    await _offerOrderRepository.Update(item);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("include_rows")]
        public async Task<ActionResult<bool>> IncludeRows([FromBody] List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                var records = await _offerOrderRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = null;
                    await _offerOrderRepository.Update(item);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("copy_overviews")]
        public async Task<ActionResult<bool>> CopyOverView([FromBody] List<int> orderOverViewIds)
        {
            if (orderOverViewIds != null && orderOverViewIds.Count > 0)
            {
                var userId = _authServices.GetUserId();
                var orderOverViews = await _offerOrderRepository.GetMultiple(x => orderOverViewIds.Contains(x.Id));

                if (orderOverViews != null && orderOverViews.Count() > 0)
                {
                    var newOrderOverViews = new List<OfferOrderOverview>();
                    foreach (var orderOverview in orderOverViews)
                    {
                        var orderOverViewClone = CommonHelper.Clone(orderOverview);
                        orderOverViewClone.Id = 0;
                        orderOverViewClone.Entry_Id = 0;
                        orderOverViewClone.Invoice_Id = 0;
                        orderOverViewClone.Invoice_Item_Id = 0;
                        orderOverViewClone.Created_By = userId;
                        orderOverViewClone.Created_On = DateTime.Now;
                        orderOverViewClone.Modified_By = userId;
                        orderOverViewClone.Modified_On = DateTime.Now;
                        orderOverViewClone.Tripletex_Id = null;
                        orderOverViewClone.Tripletex_Url = null;
                        orderOverViewClone.VismaBusiness_Id = null;

                        newOrderOverViews.Add(orderOverViewClone);
                    }

                    await _offerOrderRepository.AddMultiple(newOrderOverViews);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("copy_overviews_to_another_order/{offer_id}")]
        public async Task<ActionResult<bool>> CopyOverViewsToAnotherOrder(int offer_id, [FromBody] List<int> orderOverViewIds, bool isMove)
        {
            if (orderOverViewIds != null && orderOverViewIds.Count > 0)
            {
                var targetOrderObj = await _offersRepository.GetById(offer_id);
                if (targetOrderObj == null)
                {
                    throw new Exception("Order not found !");
                }
                var userId = _authServices.GetUserId();
                var orderOverViews = await _offerOrderRepository.GetMultiple(x => orderOverViewIds.Contains(x.Id));

                if (orderOverViews != null && orderOverViews.Count() > 0)
                {
                    foreach (var orderOverview in orderOverViews)
                    {
                        if (isMove)
                        {
                            orderOverview.Offer_Id = targetOrderObj.Id;
                            orderOverview.Modified_By = userId;
                            orderOverview.Modified_On = DateTime.Now;
                            await _offerOrderRepository.Update(orderOverview);
                        }
                        else
                        {
                            var newOrderlineObj = CommonHelper.Clone(orderOverview);
                            newOrderlineObj.Offer_Id = targetOrderObj.Id;
                            newOrderlineObj.Modified_By = userId;
                            newOrderlineObj.Modified_On = DateTime.Now;
                            newOrderlineObj.CopiedFromOrderOverviewId = orderOverview.Id;

                            newOrderlineObj.Invoice_Id = null;
                            newOrderlineObj.Invoice_Item_Id = null;
                            newOrderlineObj.Tripletex_Id = null;
                            newOrderlineObj.Tripletex_Url = null;
                            newOrderlineObj.VismaBusiness_Id = null;
                            newOrderlineObj.Entry_Id = 0;
                            newOrderlineObj.CopiedToOfferId = 0;

                            await _offerOrderRepository.Add(newOrderlineObj);

                            orderOverview.CopiedToOfferId = targetOrderObj.Id;
                            await _offerOrderRepository.Update(orderOverview);
                        }
                    }
                }


            }
            return true;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _offerOrderRepository.GetById(id);
            if (obj != null)
            {
                await _offerOrderRepository.Delete(obj);
                await deleteRelatedTaxRow(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _offerOrderRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await _offerOrderRepository.Delete(obj);
                    await deleteRelatedTaxRow(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("updatecurrency_recalculateprices/{id}")]
        public async Task<ActionResult<bool>> UpdateOrderCurrencyAndRecalculatePrices(
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _offersRepository.GetSingle(x => x.Id == id);
            int currencyId = obj.InvoiceCurrencyId ?? 0;
            if (obj != null)
            {
                var order = await _offersRepository.Update(obj, parameters);
                decimal previousRate = 0;
                if (currencyId != 0)
                {
                    var previousRates = await _currencyRepository.GetMultiple(x => x.CurrencyId == currencyId);
                    var previousCurrencyList = previousRates.OrderByDescending(x => x.ValidFrom).ToList();
                    var prevExchangeRateObj = previousCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (prevExchangeRateObj != null)
                    {
                        previousRate = prevExchangeRateObj.ExchangeRate;
                    }
                }

                // Get currency exchange rate & do the calculation!
                var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == order.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRate != null)
                {
                    await recalculateProductPrices(id, previousRate, currencyExchangeRate.ExchangeRate);
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task recalculateProductPrices(int offerId, decimal previousRate, decimal activeExchangeRate)
        {
            var allOverview = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == offerId);
            if (allOverview != null)
            {
                foreach (var overview in allOverview)
                {
                    var orderOverview = CommonHelper.Clone(overview);
                    orderOverview = _offerOverviewServices.DoAllSummingForOrderOverview(orderOverview, previousRate, activeExchangeRate);
                    orderOverview.Modified_By = _authServices.GetUserId();
                    orderOverview.Modified_On = DateTime.Now;
                    await _offerOrderRepository.Update(orderOverview);
                }
            }
        }

        private async Task deleteRelatedTaxRow(OfferOrderOverview obj)
        {
            var taxObj = await _offerOrderRepository.GetSingle(x => x.RelatedTaxProductRowId == obj.Id);
            if (taxObj != null)
            {
                await _offerOrderRepository.Delete(taxObj);
            }
        }
    }
}
