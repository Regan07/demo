using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcePlanningsController : ControllerBase
    {
        private readonly IDBRepository<ResourcePlanning> _dBRepository;
        private readonly IMapper _mapper;
        public ResourcePlanningsController(IDBRepository<ResourcePlanning> dBRepository,
            IMapper mapper)
        {
            _dBRepository = dBRepository;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("get_view")]
        public ActionResult<List<ResourcePlanningViewModel>> GetView(
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<OrderPlan> orderPlansRepository,
            ResourcePlanningFilter filter)
        {
            List<ResourcePlanningViewModel> resourcePlanningViewModels = new List<ResourcePlanningViewModel>();
            var allOrders = ordersRepository.GetMultiple(x => x.StartDate != null || x.EndDate != null);

            if (filter.Show_UnAssigned)
            {
                allOrders = allOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED).ToList();
            }

            var allPlans = _dBRepository.GetAll();
            var allUsers = usersRepository.GetAll();
            var allPlannedDates = orderPlansRepository.GetAll();

            List<Order> selectedOrders = new List<Order>();

            if(filter.Employees != null && filter.Employees.Count > 0)
            {
                allUsers = allUsers.Where(x => filter.Employees.Contains(x.Id)).ToList();
            }

            var ordersWithStartAndEndDates = allOrders.Where(x => x.StartDate != null && x.EndDate != null).ToList();


            var ordersWithOnlyStartDate = allOrders.Where(x => x.StartDate != null && x.EndDate == null
                                                    && x.StartDate.Value.Date == filter.Start.Date).ToList();

            if (ordersWithOnlyStartDate != null && ordersWithOnlyStartDate.Count > 0)
            {
                selectedOrders.AddRange(ordersWithOnlyStartDate);
            }

            var ordersWithOnlyEndDate = allOrders.Where(x => x.StartDate == null && x.EndDate != null
                                                        && x.EndDate.Value.Date == filter.End.Date).ToList();

            if (ordersWithOnlyEndDate != null && ordersWithOnlyEndDate.Count > 0)
            {
                selectedOrders.AddRange(ordersWithOnlyEndDate);
            }
            List<int> addedOrderIds = new List<int>();
            if (selectedOrders.Count > 0)
            {
                addedOrderIds = selectedOrders.Select(x => x.Id).ToList();
            }
            var allDates = CommonHelper.GetAllBetweenDates(filter.Start, filter.End);
            foreach (var date in allDates)
            {

                var orderObjs = ordersWithStartAndEndDates.Where(x => !addedOrderIds.Contains(x.Id) && x.StartDate != null && x.StartDate.Value.Date <= date &&
                                                            x.EndDate != null && x.EndDate.Value.Date >= date).ToList();

                if (orderObjs != null)
                {
                    selectedOrders.AddRange(orderObjs);
                }
                if (selectedOrders.Count > 0)
                {
                    addedOrderIds = selectedOrders.Select(x => x.Id).ToList();
                }
            }
            //var allOrders = ordersRepository.GetMultiple(x => x.StartDate != null && x.StartDate)
            selectedOrders = selectedOrders.Distinct().ToList();
            foreach (var order in selectedOrders)
            {
                List<User> employees = new List<User>();
                if (order.Responsible_Id != null)
                {
                    var responsibleUser = allUsers.FirstOrDefault(x => x.Id == order.Responsible_Id);
                    if (responsibleUser != null)
                    {
                        employees.Add(responsibleUser);
                    }
                }
                if (!string.IsNullOrEmpty(order.Participant))
                {
                    var participants = JsonConvert.DeserializeObject<List<int>>(order.Participant);
                    if (participants != null && participants.Count > 0)
                    {
                        var users = allUsers.Where(x => participants.Contains(x.Id)).ToList();
                        if (users != null && users.Count > 0)
                        {
                            employees.AddRange(users);
                        }
                    }
                }
                employees= employees.Distinct().ToList();
                if (employees.Count > 0)
                {
                    if(order.OccurOnSpecificDays != null && (bool)order.OccurOnSpecificDays)
                    {
                        //it occurs on selected dates
                        var viewModels = constructForSelectedDayOccurance(order, employees, allPlannedDates, allPlans);
                        if (viewModels != null && viewModels.Count > 0)
                        {
                            resourcePlanningViewModels.AddRange(viewModels);
                        }
                    }
                    else
                    {
                        //it occurs on all dates
                        var viewModels = constructForEveryDayOccurance(order, employees, allDates, allPlans);
                        if (viewModels != null && viewModels.Count > 0)
                        {
                            resourcePlanningViewModels.AddRange(viewModels);
                        }
                    }
                }

            }

            return resourcePlanningViewModels;
        }

        private List<ResourcePlanningViewModel> constructForEveryDayOccurance(Order order, List<User> users,
            List<DateTime> allDates, List<ResourcePlanning> allResourcePlannings)
        {
            List<ResourcePlanningViewModel> resourcePlanningViewModels = new List<ResourcePlanningViewModel>();
            foreach (var item in allDates)
            {
                bool addEvent = false;
                //check if order falls between the current date
                if(order.StartDate != null && order.EndDate != null
                    && order.StartDate.Value.Date <= item.Date && order.EndDate.Value.Date >= item.Date)
                {
                    addEvent = true;
                }
                else if(order.StartDate != null && order.EndDate == null
                    && order.StartDate.Value.Date == item.Date)
                {
                    addEvent = true;
                }
                else if(order.StartDate == null && order.EndDate != null
                    && order.EndDate.Value.Date == item.Date)
                {
                    addEvent = true;
                }
                if(addEvent)
                {
                    foreach (var user in users)
                    {
                        ResourcePlanningViewModel viewModel = new ResourcePlanningViewModel();

                        var resourcePlanObj = allResourcePlannings.FirstOrDefault(x => x.OrderId == order.Id && x.EmployeeId == user.Id && x.DateOn.Date == item.Date);
                        if (resourcePlanObj != null)
                        {
                            viewModel = _mapper.Map<ResourcePlanningViewModel>(resourcePlanObj);
                        }
                        else
                        {
                            //need to construct 
                            viewModel.DateOn = item.Date;
                            viewModel.StartAt = "07:00";
                            viewModel.EndAt = "15:00";
                            viewModel.OrderId = order.Id;
                            viewModel.EmployeeId = user.Id;
                        }
                        viewModel.OrderName = order.Name;
                        if (order.Number != null)
                        {
                            viewModel.OrderNumber = order.Number.ToString();
                        }
                        viewModel.EmployeeColor = user.Color;
                        resourcePlanningViewModels.Add(viewModel);
                    }
                }
                
            }
            return resourcePlanningViewModels;
        }

        private List<ResourcePlanningViewModel> constructForSelectedDayOccurance(Order order, List<User> users,
            List<OrderPlan> allPlannedDates, List<ResourcePlanning> allResourcePlannings)
        {
            List<ResourcePlanningViewModel> resourcePlanningViewModels = new List<ResourcePlanningViewModel>();
            var currentOrderPlannedDates = allPlannedDates.Where(x => x.OrderId == order.Id);
            foreach (var item in currentOrderPlannedDates)
            {
                foreach (var user in users)
                {
                    ResourcePlanningViewModel viewModel = new ResourcePlanningViewModel();
                    var resourcePlanObj = allResourcePlannings.FirstOrDefault(x => x.OrderId == order.Id && x.EmployeeId == user.Id && x.DateOn.Date == item.DateOn.Date);
                    if (resourcePlanObj != null)
                    {
                        viewModel = _mapper.Map<ResourcePlanningViewModel>(resourcePlanObj);
                    }
                    else
                    {
                        //need to construct 
                        viewModel = _mapper.Map<ResourcePlanningViewModel>(item);
                        viewModel.OrderId = order.Id;
                        viewModel.EmployeeId = user.Id;
                    }
                    viewModel.OrderName = order.Name;
                    if(order.Number != null)
                    {
                        viewModel.OrderNumber = order.Number.ToString();
                    }
                    viewModel.EmployeeColor = user.Color;
                    viewModel.CanChangeDate = true;//only on specific date events can be changed with date
                    resourcePlanningViewModels.Add(viewModel);
                }
            }
            return resourcePlanningViewModels;
        }

        [HttpPost]
        public ActionResult<ResourcePlanning> Post(ResourcePlanning resourcePlanning)
        {
            if (resourcePlanning.Id == 0)
            {
                return _dBRepository.Add(resourcePlanning);
            }
            else
            {
                return _dBRepository.Update(resourcePlanning);
            }
        }
    }
}
