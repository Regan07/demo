using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
    public class OrdersImageController : ControllerBase
    {
        private readonly IDBRepository<OrderImage> _orderImage;
        private readonly IAuthServices _authServices;
        private readonly IErrorTrackerService _errorTrackerService;
        private int userId = 0;
        public OrdersImageController(IErrorTrackerService errorTrackerService,IDBRepository<OrderImage> orderImage, IAuthServices authServices)
        {
            _orderImage = orderImage;
            _authServices = authServices;
            _errorTrackerService = errorTrackerService;
            userId = _authServices.GetUserId();
        }

        [HttpGet]
        public ActionResult<List<OrderImage>> Get()
        {
            return _orderImage.GetAll().OrderBy(x => x.Id).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<OrderImage> Get(int id)
        {
            var obj = _orderImage.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<OrderImage> pDOData, PDOQuery query)//, Query query
        {
            try
            {
                var result = pDOData.Run(query);
                return result;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at Query ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpPost]
        public ActionResult<OrderImage> Post(OrderImage obj)
        {
            try
            {
                obj.Created_By = userId;
                obj.Created_On = DateTime.Now;
                var newObj = _orderImage.Add(obj);
                return newObj;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at POST ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpPut("{id}")]
        public ActionResult<OrderImage> Put(int id, OrderImage ordImages)
        {
            try
            {
                var obj = _orderImage.GetSingle(x => x.Id == id);
                if (obj != null)
                {
                    ordImages.Created_By = obj.Created_By;
                    ordImages.Created_On = obj.Created_On;
                    var newObj = _orderImage.Update(ordImages);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at PUT ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            try
            {
                var obj = _orderImage.GetSingle(x => x.Id == id);
                if (obj != null)
                {
                    return _orderImage.Delete(obj);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at Delete ", ErrorPriority.Severe);
                throw;
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            try
            {
                if (ids != null && ids.ids != null)
                {
                    return _orderImage.DeleteMultiple(x => ids.ids.Contains(x.Id));
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at DeleteMultiple ", ErrorPriority.Severe);
                throw;
            }
        }

        
    }
}