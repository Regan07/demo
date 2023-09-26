using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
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
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRentalEquipmentController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalEquipment> _commonManipulations;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentManipulations;
        private readonly IOrderRentalEquipmentServices _orderRentalEquipmentServices;
        public OrderRentalEquipmentController(IDBRepository<OrderRentalEquipment> commonManipulations,
            IDBRepository<OrderEquipment> orderEquipmentManipulations,
            IOrderRentalEquipmentServices orderRentalEquipmentServices)
        {
            _commonManipulations = commonManipulations;
            _orderEquipmentManipulations = orderEquipmentManipulations;
            _orderRentalEquipmentServices = orderRentalEquipmentServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderRentalEquipment>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderRentalEquipment>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
        [Route("is_rental_having_pending_approval/{id}")]
        public async Task<ActionResult<bool>> IsRentalHavingPendingApproval(
            [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalRepository,
            int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var approvalObjOfCurrentEquipment = await orderRentalApprovalRepository.GetSingle(x => x.OrderRentalEquipmentId == obj.Id && !x.IsApproved);
                if(approvalObjOfCurrentEquipment != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderRentalEquipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderRentalEquipment>> Post(OrderRentalEquipment obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<OrderEquipmentRental>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OrderEquipmentRentalPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            if (length <= 0) length = Int32.MaxValue;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);
            parameters.Add("@orderid", paginationRequest.OrderId);

            parameters.Add("@rentstart_from", paginationRequest.RentStart_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.RentStart_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@rentstart_till", paginationRequest.RentStart_Till != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.RentStart_Till) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            parameters.Add("@rentend_from", paginationRequest.RentEnd_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.RentEnd_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@rentend_till", paginationRequest.RentEnd_Till != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.RentEnd_Till) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            PaginationResponse<OrderEquipmentRental> todoPaginationResult = new PaginationResponse<OrderEquipmentRental>();
            todoPaginationResult.items = await dBProcedureRepository.PaginateOrderEquipmentRental(parameters);
            todoPaginationResult.total = todoPaginationResult.items != null && todoPaginationResult.items.Count() > 0 ? (int)todoPaginationResult.items.FirstOrDefault().Total : 0;
            return todoPaginationResult;
        }

        [HttpPost]
        [Route("rental_with_products")]
        public async Task<ActionResult<OrderRentalEquipment>> BulkSave(OrderRentalEquipment obj)
        {
            if (obj == null) return null;
            return await _orderRentalEquipmentServices.SaveRentalWithRentalProducts(obj);
        }

        [HttpPost]
        [Route("get_rental_report")]
        public async Task<IEnumerable<OrderRentalEquipmentReportResult>> GetReport(OrderRentalEquipmentReportFilter filter)
        {
            return await _orderRentalEquipmentServices.GetReport(filter);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderRentalEquipment>> Put(
            int id, [FromBody] Dictionary<string, object> parameters, bool shouldRecreateApproval = false)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                await _orderRentalEquipmentServices.DeleteApprovalAndOrderoverviews(newObj, shouldRecreateApproval);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("pause/{id}")]
        public async Task<ActionResult<RentalPauseAndResume>> Pause(
            [FromServices] IDBRepository<RentalPauseAndResume> rentalPauseAndResumeRepository,
            [FromServices] IAuthServices authServices,
            int id, DateTime? PausedOn)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                obj.IsPaused = true;
                await _commonManipulations.Update(obj);
                RentalPauseAndResume rentalPauseAndResume = new RentalPauseAndResume();
                rentalPauseAndResume.OrderRentalEquipmentId = obj.Id;
                if (PausedOn != null)
                {
                    rentalPauseAndResume.PausedOn = (DateTime)PausedOn;
                }
                else
                {
                    rentalPauseAndResume.PausedOn = DateTime.Now;
                }
                rentalPauseAndResume.PausedBy = authServices.GetUserId();
                return await rentalPauseAndResumeRepository.Add(rentalPauseAndResume);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("resume/{id}")]
        public async Task<ActionResult<RentalPauseAndResume>> Resume(
            [FromServices] IDBRepository<RentalPauseAndResume> rentalPauseAndResumeRepository,
            [FromServices] IAuthServices authServices,
            int id, DateTime? ResumedOn)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                obj.IsPaused = false;
                await _commonManipulations.Update(obj);
                RentalPauseAndResume rentalPauseAndResume = await rentalPauseAndResumeRepository.GetSingle(x => x.OrderRentalEquipmentId == obj.Id && x.ResumedOn == null);
                if (rentalPauseAndResume != null)
                {
                    rentalPauseAndResume.OrderRentalEquipmentId = obj.Id;
                    if (ResumedOn != null)
                    {
                        rentalPauseAndResume.ResumedOn = (DateTime)ResumedOn;
                    }
                    else
                    {
                        rentalPauseAndResume.ResumedOn = DateTime.Now;
                    }
                    rentalPauseAndResume.ResumedBy = authServices.GetUserId();
                    return await rentalPauseAndResumeRepository.Update(rentalPauseAndResume);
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

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                await _commonManipulations.Delete(obj);

                await _orderRentalEquipmentServices.DeleteApprovalAndOrderoverviews(obj, true);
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
                var allEquipments = await _orderEquipmentManipulations.GetAll();
                // Delete it's OrderEquipment Relation
                foreach (var id in ids.ids)
                {
                    var orderRentalEquipment = await _commonManipulations.GetById(id);
                    if (orderRentalEquipment != null)
                    {
                        await _orderRentalEquipmentServices.DeleteApprovalAndOrderoverviews(orderRentalEquipment, true);

                        var orderEquipments = allEquipments.Where(x => x.Equipment_Id == orderRentalEquipment.EquipmentId && x.Order_Id == orderRentalEquipment.OrderId);
                        if (orderEquipments != null)
                        {
                            var orderEquipmentIds = orderEquipments.Select(x => x.Id).ToList();
                            if (orderEquipmentIds == null) orderEquipmentIds = new List<int>();
                            await _orderEquipmentManipulations.DeleteMultiple(x => orderEquipmentIds.Contains(x.Id));
                        }
                    }
                }
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
