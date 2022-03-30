using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderPlansController : ControllerBase
    {
        private readonly IDBRepository<OrderPlan> _dBRepository;
        public OrderPlansController(IDBRepository<OrderPlan> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet("{order_id}")]
        public ActionResult<List<OrderPlan>> GetPlans(int order_id)
        {
            return _dBRepository.GetMultiple(x => x.OrderId == order_id);
        }

        [HttpPost]
        public ActionResult<OrderPlan> Post(OrderPlan model)
        {
            var existingObj = _dBRepository.GetSingle(x => x.OrderId == model.OrderId && x.DateOn.Date == model.DateOn.Date);
            if (existingObj == null)
            {
                return _dBRepository.Add(model);
            }
            else
            {
                model.Id = existingObj.Id;
                return _dBRepository.Update(model);
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public ActionResult<List<OrderPlan>> BulkSave(
            [FromBody] List<OrderPlan> models)
        {
            List<OrderPlan> result = new List<OrderPlan>();
            if (models != null && models.Count > 0)
            {
                var allRecords = _dBRepository.GetMultiple(x => x.OrderId == models.FirstOrDefault().OrderId);
                foreach (var model in models)
                {
                    var existingObj = allRecords.FirstOrDefault(x => x.OrderId == model.OrderId && x.DateOn.Date == model.DateOn.Date);
                    if (existingObj == null)
                    {
                        result.Add(_dBRepository.Add(model));
                    }
                    else
                    {
                        model.Id = existingObj.Id;
                        result.Add(_dBRepository.Update(model));
                    }
                }
            }
            return result;

        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _dBRepository.Delete(obj);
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
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
