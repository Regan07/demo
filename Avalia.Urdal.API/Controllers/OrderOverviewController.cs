using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderOverviewController : ControllerBase
    {
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDBRepository<OrderOverview> _dBRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly ITripletexServices _tripletexServices;
        private readonly IAuthServices _authServices;
        public OrderOverviewController(IOrderOverviewServices orderOverviewServices,
            IDBRepository<OrderOverview> dBRepository,
            IDBRepository<Order> ordersRepository,
            ITripletexServices tripletexServices,
            IAuthServices authServices)
        {
            _orderOverviewServices = orderOverviewServices;
            _dBRepository = dBRepository;
            _authServices = authServices;
            _ordersRepository = ordersRepository;
            _tripletexServices = tripletexServices;

            //delete temp files older than 1 hr
            CommonHelper.DeleteTempFiles(CommonHelper.GetTempFolderPath(), DateTime.Now.AddHours(-1), null);
        }

        [HttpGet]
        [Route("get_view/{order_id}/{invoicedFilter}")]
        public ActionResult<List<OrderOverviewViewModel>> GetView(
            [FromServices]IDBProcedureRepository dBProcedureRepository,
            int order_id,int invoicedFilter)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@order_id", order_id);
            var _list = dBProcedureRepository.GetOrderOverviewView(parameters);
            if (_list != null)
            {
                if (invoicedFilter == 1)//Invoiced
                {
                    return _list.Where(x=>x.Invoiced!=null).ToList();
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
        public ActionResult<dynamic> Query([FromServices] IPDOData<OrderOverview> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost]
        public ActionResult<OrderOverview> Post(OrderOverview obj)
        {
            int userId = _authServices.GetUserId();
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;
            obj.Modified_By = userId;
            obj.Modified_On = DateTime.Now;
            obj.Order_Index = Int32.MaxValue;
            var newObj = _dBRepository.Add(obj);

            syncToTripletex(newObj.Order_Id, new List<OrderOverview> { newObj });

            _orderOverviewServices.SetOrderIndexForNewRows(newObj);

            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{order_id}")]
        public ActionResult<List<OrderOverview>> BulkSave(int order_id,
            [FromBody] List<OrderOverview> items)
        {
            int userId = _authServices.GetUserId();
            List<OrderOverview> result = new List<OrderOverview>();
            var existingItems = _dBRepository.GetMultiple(x => x.Order_Id == order_id);
            if (items != null && items.Count > 0)
            {
                int orderIndex = 0;
                foreach (var item in items)
                {
                    orderIndex++;
                    item.Order_Index = orderIndex;

                    item.Order_Id = order_id;
                    if (item.Id == 0)
                    {
                        item.Created_By = userId;
                        item.Created_On = DateTime.Now;
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;
                        var newObj = _dBRepository.Add(item);
                        result.Add(newObj);
                    }
                    else
                    {
                        var existingObj = existingItems.FirstOrDefault(x => x.Id == item.Id);
                        if (existingObj != null)
                        {
                            item.Created_On = existingObj.Created_On;
                            item.Created_By = existingObj.Created_By;
                        }
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;
                        var newObj = _dBRepository.Update(item);
                        result.Add(newObj);
                    }
                }
            }
            syncToTripletex(order_id, items);
            //_orderOverviewServices.SetOrderIndex(result);
            return result;
        }

        [HttpPost]
        [Route("exclude_rows")]
        public ActionResult<bool> ExcludeRows([FromBody] List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                var records = _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = true;
                    _dBRepository.Update(item);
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
                var records = _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = null;
                    _dBRepository.Update(item);
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetById(id);
            if (obj != null)
            {
                _dBRepository.Delete(obj);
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
                var objs = _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    _dBRepository.Delete(obj);
                    deleteRelatedTaxRow(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_ehf_xml")]
        public async Task<ActionResult<bool>> ImportFromEhfXml()
        {
            var files = Request.Form.Files;
            string fullPath = string.Empty;

            if (files != null && files.Count > 0)
            {
                var file = files[0];
                string storagePath = CommonHelper.GetTempFolderPath();
                if (!Directory.Exists(storagePath))
                {
                    Directory.CreateDirectory(storagePath);
                }
                if (file.Length > 0)
                {
                    string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    fullPath = Path.Combine(storagePath, fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }

            if (Request.Form.ContainsKey("order_id"))
            {
                int orderId = Convert.ToInt32(Request.Form["order_id"]);
                _orderOverviewServices.ImportFromEHFXml(orderId, fullPath, _authServices.GetUserId());
            }
            else
            {
                throw new Exception("No order id specified!");
            }
            return true;
        }

        private void deleteRelatedTaxRow(OrderOverview obj)
        {
            var taxObj = _dBRepository.GetSingle(x => x.RelatedTaxProductRowId == obj.Id);
            if (taxObj != null)
            {
                _dBRepository.Delete(taxObj);
            }
        }

        private void syncToTripletex(int orderId, List<OrderOverview> orderProducts)
        {
            var orderObj = _ordersRepository.GetSingle(x => x.Id == orderId);
            if (orderObj != null && !string.IsNullOrEmpty(orderObj.Tripletex_Id))
            {
                TripletexEntity tripletexEntity = new TripletexEntity();
                int id = 0;
                if (int.TryParse(orderObj.Tripletex_Id, out id))
                {
                    tripletexEntity.id = id;
                    tripletexEntity.url = orderObj.Tripletex_Url;
                    _tripletexServices.syncOrderProducts(tripletexEntity, orderProducts);
                }
            }
        }
    }
}