using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferOrderOverviewController : Controller
    {

        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDBRepository<OfferOrderOverview> _offerOrderRepository;
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IAuthServices _authServices;
        public OfferOrderOverviewController(IOrderOverviewServices orderOverviewServices,
            IDBRepository<OfferOrderOverview> offerOrderRepository,
            IDBRepository<Offer> offersRepository,
            IAuthServices authServices)
        {
            _orderOverviewServices = orderOverviewServices;
            _offerOrderRepository = offerOrderRepository;
            _authServices = authServices;
            _offersRepository = offersRepository;
        }

        [HttpGet]
        [Route("get_view/{order_id}/{invoicedFilter}")]
        public ActionResult<List<OrderOverviewViewModel>> GetView(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int order_id, int invoicedFilter)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@order_id", order_id);
            var _list = dBProcedureRepository.GetOrderOverviewView(parameters);
            if (_list != null)
            {
                if (invoicedFilter == 1)//Invoiced
                {
                    return _list.Where(x => x.Invoiced != null).ToList();
                }
                else if (invoicedFilter == 2)//Not Invoiced
                {
                    return _list.Where(x => x.Invoiced == null).ToList();
                }
            }
            return _list;//ALL
            //return _orderOverviewServices.GetOverView(order_id);
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<OfferOrderOverview> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost]
        public ActionResult<OfferOrderOverview> Post(OfferOrderOverview obj)
        {
            int userId = _authServices.GetUserId();
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;
            obj.Modified_By = userId;
            obj.Modified_On = DateTime.Now;
            obj.Order_Index = Int32.MaxValue;
            var newObj = _offerOrderRepository.Add(obj);

            _orderOverviewServices.SetOrderIndexForNewRows(newObj);

            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{order_id}")]
        public ActionResult<List<OfferOrderOverview>> BulkSave(int order_id,
            [FromBody] List<OfferOrderOverview> items)
        {
            int userId = _authServices.GetUserId();
            List<OfferOrderOverview> result = new List<OfferOrderOverview>();
            var existingItems = _offerOrderRepository.GetMultiple(x => x.Offer_Id == order_id);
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
                        var newObj = _offerOrderRepository.Add(item);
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
                        var newObj = _offerOrderRepository.Update(item);
                        result.Add(newObj);
                    }
                }
            }
            return result;
        }

        [HttpPost]
        [Route("exclude_rows")]
        public ActionResult<bool> ExcludeRows([FromBody] List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                var records = _offerOrderRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = true;
                    _offerOrderRepository.Update(item);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("include_rows")]
        public ActionResult<bool> IncludeRows([FromBody] List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                var records = _offerOrderRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = null;
                    _offerOrderRepository.Update(item);
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _offerOrderRepository.GetById(id);
            if (obj != null)
            {
                _offerOrderRepository.Delete(obj);
                deleteRelatedTaxRow(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = _offerOrderRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    _offerOrderRepository.Delete(obj);
                    deleteRelatedTaxRow(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

     

        private void deleteRelatedTaxRow(OfferOrderOverview obj)
        {
            var taxObj = _offerOrderRepository.GetSingle(x => x.RelatedTaxProductRowId == obj.Id);
            if (taxObj != null)
            {
                _offerOrderRepository.Delete(taxObj);
            }
        }
    }
}
