using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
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
    public class OrderPlansController : ControllerBase
    {
        private readonly IDBRepository<OrderPlan> _dBRepository;
        public OrderPlansController(IDBRepository<OrderPlan> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet("{order_id}")]
        public async Task<ActionResult<List<OrderPlanViewModel>>> GetPlans(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IMapper mapper,
            int order_id)
        {
            List<OrderPlanViewModel> result = new List<OrderPlanViewModel>();

            var allUsers = await usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithColor>();
            var records = await _dBRepository.GetMultiple(x => x.OrderId == order_id);
            foreach (var item in records)
            {
                var viewModel = mapper.Map<OrderPlanViewModel>(item);
                var userObj = allUsers.FirstOrDefault(x => x.Id == item.EmployeeId);
                if (userObj != null)
                {
                    viewModel.EmployeeName = userObj.Name;
                    viewModel.EmployeeColor = userObj.Color;
                    result.Add(viewModel);
                }
            }
            result = result.OrderBy(x => x.EmployeeName).ToList();
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderPlan>> Put(int id, OrderPlan orderplanObj,
            DateTime lastdateon,
            [FromServices] IDBRepository<ResourcePlanning> resourcesRepository)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(orderplanObj);
                if (newObj != null)
                {
                    var existingMatchingEvent = await resourcesRepository.GetSingle(x => (x.OrderId == obj.OrderId) && (x.EmployeeId == obj.EmployeeId) && (x.DateOn.Date == lastdateon.Date));
                    if (existingMatchingEvent != null)
                    {
                        existingMatchingEvent.StartAt = newObj.StartAt;
                        existingMatchingEvent.EndAt = newObj.EndAt;
                        existingMatchingEvent.DateOn = newObj.DateOn;
                        await resourcesRepository.Update(existingMatchingEvent);
                    }
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<OrderPlan>>> BulkSave(
            [FromServices] IDBRepository<ResourcePlanning> resourcesRepository,
            [FromBody] List<OrderPlanSaveModel> models)
        {
            List<OrderPlan> result = new List<OrderPlan>();
            if (models != null && models.Count > 0)
            {
                var allRecords = await _dBRepository.GetMultiple(x => x.OrderId == models.FirstOrDefault().OrderId);

                if (allRecords == null || allRecords.Count() == 0)
                {
                    //then this is the first time the plans are added, so check for already existing resourceplanning and delete them
                    var resourcePlannings = await resourcesRepository.GetMultiple(x => x.OrderId == models.FirstOrDefault().OrderId);
                    foreach (var resourcePlanning in resourcePlannings)
                    {
                        await resourcesRepository.Delete(resourcePlanning);
                    }
                }

                foreach (var model in models)
                {
                    if (model.Employees != null && model.Employees.Count > 0)
                    {
                        foreach (var employee in model.Employees)
                        {
                            model.EmployeeId = employee;
                            var existingObj = allRecords.FirstOrDefault(x => x.OrderId == model.OrderId && x.EmployeeId != null && x.EmployeeId == employee && x.DateOn.Date == model.DateOn.Date);
                            if (existingObj == null)
                            {
                                result.Add(await _dBRepository.Add(model));
                            }
                            else
                            {
                                model.Id = existingObj.Id;
                                result.Add(await _dBRepository.Update(model));
                            }
                        }
                    }

                }
            }
            return result;

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
