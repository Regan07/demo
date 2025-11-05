using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderPlansController : ControllerBase
    {
        private readonly IDBRepository<OrderPlan> _dBRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IOutlookServices _outlookServices;
        public OrderPlansController(IDBRepository<OrderPlan> dBRepository,
            IDBRepository<Order> orderRepository,
            IOutlookServices outlookServices)
        {
            _dBRepository = dBRepository;
            _orderRepository = orderRepository;
            _outlookServices = outlookServices;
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
        public async Task<ActionResult<OrderPlan>> Put(
            int id, OrderPlan orderplanObj,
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

                var orderObj = await _orderRepository.GetById(obj.OrderId);

                if (orderObj != null)
                {
                    //sync order to outlook (will handle all order plans automatically)
                    await _outlookServices.SyncOrderAsOutlookEvent(orderObj);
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
            [FromServices] IOrderServices orderServices,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<ResourcePlanning> resourcesRepository,
            [FromBody] OrderPlanBulkSaveModel obj)
        {
            List<OrderPlan> result = new List<OrderPlan>();
            if (obj != null && obj.PlansList != null && obj.PlansList.Any())
            {
                var orderId = obj.PlansList.FirstOrDefault().OrderId;
                var allRecords = await _dBRepository.GetMultiple(x => x.OrderId == orderId);

                if (allRecords == null || !allRecords.Any())
                {
                    //then this is the first time the plans are added, so check for already existing resourceplanning and delete them
                    await resourcesRepository.DeleteMultiple(x => x.OrderId == orderId);
                }

                foreach (var model in obj.PlansList)
                {
                    if (model.Employees != null && model.Employees.Any())
                    {
                        foreach (var employee in model.Employees)
                        {
                            model.EmployeeId = employee;
                            OrderPlan existingObj = null;
                            if (model.Id > 0)
                            {
                                existingObj = allRecords.FirstOrDefault(x => x.Id == model.Id);
                            }
                            else
                            {
                                existingObj = allRecords.FirstOrDefault(x => (x.OrderId == model.OrderId && (x.EmployeeId != null && x.EmployeeId == model.EmployeeId) && x.DateOn.Date == model.DateOn.Date));
                            }

                            if (existingObj == null)
                            {
                                existingObj = await _dBRepository.Add(model);
                            }
                            else
                            {
                                model.Id = existingObj.Id;
                                existingObj = await _dBRepository.Update(model);
                            }
                            result.Add(existingObj);
                        }

                    }
                }

                if (result.Any())
                {
                    var orderObj = await orderRepository.GetById(orderId);
                    if (orderObj != null)
                    {
                        if (!string.IsNullOrEmpty(obj.AddedFrom) && !string.IsNullOrEmpty(obj.ResponsibleOrParticipantValue))
                        {
                            // var userId = models.First().Employees.First();

                            if (obj.AddedFrom == "responsible")
                            {
                                var orderState = JsonConvert.DeserializeObject<OrderStateModel>(obj.ResponsibleOrParticipantValue);
                                if (orderState.userid != 0)
                                {
                                    orderObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                                    orderObj.Responsible_Id = orderState.userid;
                                }
                            } else if (obj.AddedFrom == "participant")
                            {
                                var orderState = JsonConvert.DeserializeObject<List<OrderStateModel>>(obj.ResponsibleOrParticipantValue);
                                if (orderState != null && orderState.Any())
                                {
                                    var participants = orderState.Select(x => x.userid).Where(x => x != 0).ToList();
                                    if (participants != null && participants.Any())
                                    {
                                        orderObj.Participant = JsonConvert.SerializeObject(participants);
                                        orderObj.Participant_Status = JsonConvert.SerializeObject(orderState);
                                    }
                                }
                            }
                        }

                        if (obj.UpdateOrderDateFromScheduler == true)
                        {
                            var allOrderPlans = await _dBRepository.GetMultiple(x => x.OrderId == orderId);
                            if (allOrderPlans != null && allOrderPlans.Any())
                            {
                                orderObj.StartDate = allOrderPlans.Min(x => x.DateOn);
                                orderObj.EndDate = allOrderPlans.Max(x => x.DateOn);
                            }
                        }

                        orderObj.OccurOnSpecificDays = true;
                        orderObj = await orderRepository.Update(orderObj);

                        //participant states in seperate table
                        await Task.Run(() => orderServices.ManageParticipantStates(orderObj));
                    }
                }

                //sync to outlook
                var orderObjForOutlookSync = await _orderRepository.GetById(orderId);

                if (orderObjForOutlookSync != null)
                {
                    // sync order in outlook calendar
                    await Task.Run(() => _outlookServices.SyncOrderAsOutlookEvent(orderObjForOutlookSync));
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
                await _dBRepository.Delete(obj);

                await _outlookServices.DeleteModuleEventFromOutlook((int)ModuleIdConstants.ORDER_PLAN, obj.Id);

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
                foreach (var id in ids.ids)
                {
                    await _outlookServices.DeleteModuleEventFromOutlook((int)ModuleIdConstants.ORDER_PLAN, id);
                }

                await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));

                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
