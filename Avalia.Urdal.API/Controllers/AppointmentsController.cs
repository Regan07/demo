using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Models.Production;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Production;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : Controller
    {
        private readonly IDBRepository<Appointment> _commonManipulations;
        private readonly IDBRepository<Order> _ordersRepository;
        public AppointmentsController(IDBRepository<Appointment> commonManipulations, IDBRepository<Order> ordersRepository)
        {
            _commonManipulations = commonManipulations;
            _ordersRepository = ordersRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Appointment>>> Get()
        {
            var listOfWorkflowStates = await _commonManipulations.GetAll();
            return listOfWorkflowStates.OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentViewModel>> Get(int id, [FromServices] IMapper mapper)
        {
            var appointmentModel = new AppointmentViewModel();
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            //obj.orderNumber = orderObj.Result.Number;
            //obj.orderName = orderObj.Result.Name;
            //var orderObj = obj.OrderId
            if (obj != null)
            {
                appointmentModel = mapper.Map<AppointmentViewModel>(obj);
                if (obj.OrderId != null)
                {
                    var orderObj = await _ordersRepository.GetById((int)obj.OrderId);
                    appointmentModel.OrderNumber = orderObj.Number;
                    appointmentModel.OrderName = orderObj.Name;
                }
                return appointmentModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Appointment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Appointment>> Post(Appointment obj, [FromServices] IAuthServices authServices)
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = authServices.GetUserId();
            }
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<AppointmentModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            AppointmentPaginationRequest paginationRequest)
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
            string responsible = string.Empty;
            if (paginationRequest.OrderIds != null && paginationRequest.OrderIds.Count > 0)
            {
                responsible = string.Join(",", paginationRequest.OrderIds);
            }

            string type = string.Empty;
            if (paginationRequest.TypeIds != null && paginationRequest.TypeIds.Count > 0)
            {
                type = JsonConvert.SerializeObject(paginationRequest.TypeIds);
            }
            parameters.Add("@typeIds", type);

            parameters.Add("@orderIds", responsible);
            parameters.Add("@search", searchTerm);

            string status = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Count > 0)
            {
                status = string.Join(",", paginationRequest.StatusIds.Select(x => x.ToString()));
            }
            parameters.Add("@statusIds", status);

            PaginationResponse<AppointmentModel> orderPaginationResult = new PaginationResponse<AppointmentModel>();

            if (length <= 0)
            {
                length = Int32.MaxValue;
            }

            if (length == 0)
            {
                length = 1; // for safety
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
            orderPaginationResult.items = await dBProcedureRepository.P_PaginateAppointments(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Count() > 0 ? (int)orderPaginationResult.items.FirstOrDefault().Total : 0;

            return orderPaginationResult;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Appointment>> Put(int id, [FromBody] Dictionary<string, object> parameters, [FromServices] IAuthServices authServices)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = authServices.GetUserId();
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
