using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcePlanningsController : ControllerBase
    {
        private readonly IDBRepository<ResourcePlanning> _dBRepository;
        private readonly IDBRepository<OrderPlan> _orderPlansRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderType> _orderTypesRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<CalendarMeetingState> _calendarStatusRepository;
        private readonly IDBRepository<ToDo> _tasksStatusRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigurationV2Repository;
        private readonly IDBRepository<CalendarSettings> _calendarSettingRepository;

        private readonly IMapper _mapper;

        public ResourcePlanningsController(IDBRepository<ResourcePlanning> dBRepository,
             IDBRepository<OrderPlan> orderPlansRepository,
             IDBRepository<Order> ordersRepository,
             IDBRepository<OrderType> orderTypesRepository,
             IDBRepository<Customer> customersRepository,
             IDBRepository<OrderStatusList> orderStatusRepository,
             IDBRepository<CustomerAddress> customerAddressRepository,
             IDBRepository<SystemConfiguration> systemConfigurationRepository,
             IDBRepository<CalendarMeetingState> calendarStatusRepository,
             IDBRepository<ToDo> tasksStatusRepository,
             IDBRepository<OrderEquipment> orderEquipmentsRepository,
             IDBRepository<Equipment> equipmentsRepository,
             IDBRepository<SystemConfiguration_V2> systemConfigurationV2Repository,
             IDBRepository<CalendarSettings> calendarSettingRepository,
            IMapper mapper)
        {
            _dBRepository = dBRepository;
            _orderPlansRepository = orderPlansRepository;
            _ordersRepository = ordersRepository;
            _orderTypesRepository = orderTypesRepository;
            _customersRepository = customersRepository;
            _orderStatusRepository = orderStatusRepository;
            _customerAddressRepository = customerAddressRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _calendarStatusRepository = calendarStatusRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _equipmentsRepository = equipmentsRepository;
            _systemConfigurationV2Repository = systemConfigurationV2Repository;
            _calendarSettingRepository = calendarSettingRepository;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("get_view")]
        public async Task<ActionResult<CalendarView>> GetView(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Project> projectRepository,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigRepository,
            [FromServices] IDBRepository<Appointment> appointmentRepository,
            [FromServices] IDBRepository<Lead> leadRepository,
            [FromServices] IDBRepository<Permission> permissionRepository,
            [FromServices] IDBRepository<AppointmentOccurrence> appointmentRecurrance,
            [FromServices] IAuthServices _authServices,
            [FromServices] IDBRepository<Hour> hourRepository,
            [FromServices] IDBRepository<ToDo> todoRepository,
            [FromServices] IDBRepository<TaskAssignee> taskAssigneeRepository,
            ResourcePlanningFilter filter, bool getOrders = true, bool getAppointments = true, bool getHours = false, bool getTasks = true)
        {
            CalendarView calendarView = new CalendarView();
            var systemConfiguration = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            var calendarSettings = await _calendarSettingRepository.GetSingle(x => x.Id != 0);
            List<string> enabledModules = new List<string>();
            if (systemConfiguration != null && !string.IsNullOrEmpty(systemConfiguration.EnabledModules))
            {
                enabledModules = JsonConvert.DeserializeObject<List<string>>(systemConfiguration.EnabledModules);
            }
            var isOrdersEnabled = enabledModules.Contains("orders");

            List<ResourcePlanningViewModel> resourcePlanningViewModels = new List<ResourcePlanningViewModel>();
            var allUsers = await usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();
            var allUsersClone = CommonHelper.Clone(allUsers); // it will be used for appointments
            var userId = authServices.GetUserId();

            var activeUser = await usersRepository.GetById(userId);
            var activeUserRoleId = activeUser?.Role_Id ?? 0;
            var activeUserPermissions = new List<string>();
            if (activeUserRoleId > 0)
            {
                var rolePermissions = await permissionRepository.GetMultiple(x => x.RoleId == activeUserRoleId);
                if (rolePermissions != null && rolePermissions.Any())
                {
                    activeUserPermissions = rolePermissions.Select(x => x.Action).ToList();
                }
            }

            if (isOrdersEnabled && getOrders)
            {
                var allOrderTypes = await _orderTypesRepository.GetMultiple(x => x.ExcludeFromResourceCalendar != true);
                var allOrderStatus = await _orderStatusRepository.GetMultiple(x => x.ExcludeFromResourceCalendar != true);
                if (filter.OrderStatus != null && filter.OrderStatus.Any())
                {
                    allOrderStatus = await _orderStatusRepository.GetMultiple(x => x.ExcludeFromResourceCalendar != true && filter.OrderStatus.Contains(x.Id));
                }
                
                var validOrderTypeIdsForRC = allOrderTypes.Select(x => x.Id).ToList();
                var validOrderStatusIdsForRC = allOrderStatus.Select(x => x.Id).ToList();

                var allOrdersPlans = await _orderPlansRepository.GetMultiple(x => x.DateOn.Date >= filter.Start.Date && x.DateOn.Date <= filter.End.Date);
                var orderIdsFromOrderPlans = allOrdersPlans.Select(x => x.OrderId).Distinct();

                var filteredOrdersWithInDateRange = await _ordersRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModel>(x => 
                    // Date range filtering: record overlaps with filter range
                    ((x.StartDate != null || x.EndDate != null) &&
                    ((x.StartDate != null && x.EndDate == null && x.StartDate.Value.Date >= filter.Start.Date && x.StartDate.Value.Date <= filter.End.Date) ||
                    (x.StartDate == null && x.EndDate != null && x.EndDate.Value.Date >= filter.Start.Date && x.EndDate.Value.Date <= filter.End.Date) ||
                    (x.StartDate != null && x.EndDate != null && x.StartDate.Value.Date <= filter.End.Date && x.EndDate.Value.Date >= filter.Start.Date))));

                var filteredOrdersFromOrderPlan = await _ordersRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModel>(x => orderIdsFromOrderPlans.Contains(x.Id));

                // Combine and remove duplicates
                var allOrderIds = filteredOrdersWithInDateRange.Select(x => x.Id)
                    .Union(filteredOrdersFromOrderPlan.Select(x => x.Id))
                    .Distinct();

                var allOrders = await _ordersRepository.GetMultiple(x => allOrderIds.Contains(x.Id));

                var filteredOrders = allOrders.Where(x => (x.Type_Id == null || x.Type_Id == 0 || validOrderTypeIdsForRC.Contains(x.Type_Id ?? 0))
                                                        && (x.Status == null || x.Status == 0 || validOrderStatusIdsForRC.Contains(x.Status ?? 0)));

                var allCustomerAddresses = await _customerAddressRepository.GetAll();

                if (!string.IsNullOrEmpty(filter.DistrictSearch))
                {
                    var districtAddressList = allCustomerAddresses.Where(x => x.Type == Constants.CUSTOMER_DISTRICT_ADDRESS
                                                                                        && !string.IsNullOrEmpty(x.Address1)
                                                                                            && x.Address1.ToLower().Contains(filter.DistrictSearch.ToLower()));

                    var customerIdsFromDistrrictSearch = districtAddressList.Select(x => x.Customer_Id).ToList();
                    filteredOrders = filteredOrders.Where(x => customerIdsFromDistrrictSearch.Contains(x.CustomerId));
                }

                if (filter.Show_UnAssigned)
                {
                    var unAssignedOrders = filteredOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED).ToList();
                    var unAssignedOrderEvents = constructUnAssignedOrders(filter, unAssignedOrders, allOrderTypes, allCustomerAddresses, allOrderStatus, activeUser, activeUserPermissions);
                    if (unAssignedOrders != null && unAssignedOrders.Any())
                    {
                        resourcePlanningViewModels.AddRange(unAssignedOrderEvents);
                    }
                }

                filteredOrders = filteredOrders.Where(x => x.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED);

                //if the user is an external user, need to do restriction from seeing all orders
                if (authServices.IsExternalEmployee())
                {
                    filteredOrders = filteredOrders.ToList().FindAll(x => checkUserIncludedInOrder(x, userId));
                }

                var noParticpantOrders = new List<Order>();

                if (filteredOrders.Any())
                {
                    if (filter.Employees != null && filter.Employees.Any())
                    {
                        allUsers = allUsers.Where(x => filter.Employees.Contains(x.Id)).ToList();
                    }

                    // Select the customers from the orders!
                    var orderCustomerIds = filteredOrders.Select(x => x.CustomerId).ToList();
                    var orderCustomers = await _customersRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => orderCustomerIds.Contains(x.Id));

                    // Select the projects from the orders!
                    var orderProjectIds = filteredOrders.Where(x => x.Project_Id != 0).Select(x => x.Project_Id ?? 0).ToList();
                    var orderProjects = await projectRepository.GetMultipleWithProjection<DTO_ProjectSimplifiedModelWithName>(x => orderProjectIds.Contains(x.Id));

                    //
                    var orderIds = filteredOrders.Select(x => x.Id).ToList();
                    var allPlans = await _dBRepository.GetMultiple(x => orderIds.Contains(x.OrderId));

                    //
                    var systemConfig = await systemConfigRepository.GetSingle(x => x.Id != 0);
                    var includeProjectLeaderAlsoInMyOrders = (systemConfig != null && systemConfig.Include_ProjectLeader_Also_In_MyOrders == true);

                    // 
                    var allDates = CommonHelper.GetAllBetweenDates(filter.Start, filter.End);

                    foreach (var order in filteredOrders)
                    {
                        bool userCanDeleteOrder = checkUserHasOrderDeletePermission(activeUser, activeUserPermissions, order);

                        var viewModels = new List<ResourcePlanningViewModel>();
                        if (order.OccurOnSpecificDays == true) // it occurs on selected dates
                        {
                            var currentOrderPlans = allOrdersPlans.Where(x => x.OrderId == order.Id);
                            if (currentOrderPlans != null && currentOrderPlans.Any())
                            {
                                viewModels = await constructForSelectedDayOccurance(order, allUsers, currentOrderPlans, allPlans, allOrderTypes, allCustomerAddresses, orderCustomers, orderProjects, allOrderStatus, userCanDeleteOrder);
                            }
                        }
                        else
                        {
                            viewModels = await constructForEveryDayOccurance(order, allUsers, allDates, allPlans, allOrderTypes, allCustomerAddresses, orderCustomers, orderProjects, allOrderStatus, includeProjectLeaderAlsoInMyOrders, userCanDeleteOrder);
                        }
                        if (viewModels != null && viewModels.Any())
                        {
                            resourcePlanningViewModels.AddRange(viewModels);
                        }
                    }
                }

                calendarView.OrdersView = resourcePlanningViewModels;
            }
            // Construct Appointments
            List<AppointmentView> appointmentViewModels = new List<AppointmentView>();
            if (getAppointments)
            {
                var allAppointments = await appointmentRepository.GetMultiple(x => 
                    // Date range filtering: record overlaps with filter range OR is recurrent
                    (((x.StartDate != null || x.EndDate != null) &&
                      ((x.StartDate != null && x.EndDate == null && x.StartDate.Value.Date >= filter.Start.Date && x.StartDate.Value.Date <= filter.End.Date) ||
                       (x.StartDate == null && x.EndDate != null && x.EndDate.Value.Date >= filter.Start.Date && x.EndDate.Value.Date <= filter.End.Date) ||
                       (x.StartDate != null && x.EndDate != null && x.StartDate.Value.Date <= filter.End.Date && x.EndDate.Value.Date >= filter.Start.Date))) 
                     || x.IsRecurrent));

                var allRecurrentAppointments = allAppointments.Where(x => x.IsRecurrent).Select(x => x.Id);
                var getOnlyOccurrancesByFilteredDate = await appointmentRecurrance.GetMultiple(x => allRecurrentAppointments.Contains(x.AppointmentId) 
                    // Date range filtering: record overlaps with filter range
                    && ((x.StartDate != null || x.EndDate != null) &&
                        ((x.StartDate != null && x.EndDate == null && x.StartDate.Value.Date >= filter.Start.Date && x.StartDate.Value.Date <= filter.End.Date) ||
                         (x.StartDate == null && x.EndDate != null && x.EndDate.Value.Date >= filter.Start.Date && x.EndDate.Value.Date <= filter.End.Date) ||
                         (x.StartDate != null && x.EndDate != null && x.StartDate.Value.Date <= filter.End.Date && x.EndDate.Value.Date >= filter.Start.Date))));
                if (allAppointments != null)
                {
                    if (filter.Employees != null && filter.Employees.Any())
                    {
                        allUsersClone = allUsersClone.Where(x => filter.Employees.Contains(x.Id)).ToList();
                        allUsers = allUsers.Where(x => filter.Employees.Contains(x.Id)).ToList();
                    }

                    var customerIds = allAppointments.Select(x => x.CustomerId);
                    var leadIds = allAppointments.Select(x => x.LeadId);
                    var leads = await leadRepository.GetMultiple(x => leadIds.Contains(x.Id));
                    var customers = await _customersRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => customerIds.Contains(x.Id));

                    // Check if the user is an admin or has specific permissions
                    bool isAdmin = _authServices.IsAdmin();
                    bool haveAccessToSeeOthers = isAdmin;

                    if (!haveAccessToSeeOthers)
                    {
                        var userObj = await usersRepository.GetById(userId);
                        if (userObj != null && userObj.Role_Id != null && userObj.Role_Id > 0)
                        {
                            var allAppointmentPermissions = await permissionRepository.GetMultiple(x => x.RoleId == userObj.Role_Id && x.Action == Permissions.APPOINTMENT_FULL_ACCESS || x.Action == Permissions.APPOINTMENT_VIEW_OTHERS);
                            haveAccessToSeeOthers = allAppointmentPermissions.Any();
                        }
                    }


                    // Add events for appointments based on the responsbile
                    foreach (var appointment in allAppointments)
                    {
                        List<DTO_UserSimplefiedModelWithHideFromResourcePlanner> employees = new List<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();
                        if (appointment.AppointmentFor != null && appointment.AppointmentFor > 0)
                        {
                            var user = allUsersClone.FirstOrDefault(x => x.Id == (int)appointment.AppointmentFor);
                            if (user != null)
                            {
                                employees.Add(user);
                            }
                        }

                        if (!string.IsNullOrEmpty(appointment.Responsible) && appointment.Responsible != "[]")
                        {
                            var responsibles = new List<int>();
                            try
                            {
                                responsibles = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
                            }
                            catch
                            {
                                responsibles = new List<int>();
                            }
                            if (responsibles != null && responsibles.Count > 0)
                            {
                                var users = allUsers.Where(x => responsibles.Contains(x.Id)).ToList();
                                if (users != null && users.Count > 0)
                                {
                                    employees.AddRange(users);
                                }
                            }
                        }

                        int leadId = appointment.LeadId != null && appointment.LeadId != 0 ? (int)appointment.LeadId : 0;
                        Lead leadObj = leads.FirstOrDefault(x => x.Id == leadId);

                        int customerId = appointment.CustomerId != null && appointment.CustomerId != 0 ? (int)appointment.CustomerId : 0;
                        DTO_CustomerSimplifiedModel customerObj = customers.FirstOrDefault(x => x.Id == customerId);

                        // check the permission here!
                        List<DTO_UserSimplefiedModelWithHideFromResourcePlanner> allowedEmployees = new List<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();

                        // If admin or has full access or permission to add for others, show all employees
                        if (isAdmin || haveAccessToSeeOthers)
                        {
                            allowedEmployees.AddRange(employees);
                        }
                        else
                        {
                            // If not, only show the current user
                            var currentUserEmployee = employees.Find(x => x.Id == userId);
                            if (currentUserEmployee != null)
                            {
                                allowedEmployees.Add(currentUserEmployee);
                            }
                        }

                        allowedEmployees = allowedEmployees
                                        .GroupBy(x => x.Id)
                                        .Select(group => group.First())
                                        .ToList(); // remove duplications from list

                        allowedEmployees = allowedEmployees.Where(x => x.HideFromResourcePlanner == null || x.HideFromResourcePlanner == false).ToList();

                        foreach (var user in allowedEmployees)
                        {
                            AppointmentView appointmentView = new AppointmentView();
                            appointmentView = _mapper.Map<AppointmentView>(appointment);
                            appointmentView.EmployeeColor = user.Color;
                            appointmentView.SeriesMasterId = appointment.Id;
                            appointmentView.IsRecurrentOccurance = false;
                            appointmentView.EmployeeId = user.Id;
                            appointmentView.LeadName = leadObj != null ? leadObj.Name : string.Empty;
                            appointmentView.CustomerName = customerObj != null ? customerObj.Name : string.Empty;

                            if (appointmentView.Status != null)
                            {
                                var statusObj = await _calendarStatusRepository.GetSingle(x => x.Id == appointmentView.Status);
                                if (statusObj != null && statusObj.IsClosed == true)
                                {
                                    appointmentView.IsStatusClosed = true;
                                }
                            }

                            bool isRecurrent = appointmentView.IsRecurrent;
                            var listOfOccurancesForAppointment = new List<AppointmentOccurrence>();

                            if (isRecurrent)
                            {
                                listOfOccurancesForAppointment = getOnlyOccurrancesByFilteredDate.Where(x => x.AppointmentId == appointmentView.Id).ToList();

                                isRecurrent = listOfOccurancesForAppointment != null && listOfOccurancesForAppointment.Any();
                            }

                            if (isRecurrent)
                            {
                                appointmentView.Duration = GetDurationForPeriod(appointment.StartAt, appointment.EndAt);

                                foreach (var occurance in listOfOccurancesForAppointment)
                                {
                                    AppointmentView appointmentOccuranceView = new AppointmentView();
                                    appointmentOccuranceView = _mapper.Map<AppointmentView>(appointment);
                                    appointmentOccuranceView.Id = occurance.Id;
                                    appointmentOccuranceView.SeriesMasterId = appointment.Id;
                                    appointmentOccuranceView.Name = occurance.Name;
                                    appointmentOccuranceView.Description = occurance.Description;
                                    appointmentOccuranceView.StartDate = occurance.StartDate;
                                    appointmentOccuranceView.EndDate = occurance.EndDate;
                                    appointmentOccuranceView.StartAt = occurance.StartDate.Value.ToString("HH:mm");
                                    appointmentOccuranceView.EndAt = occurance.EndDate.Value.ToString("HH:mm");
                                    appointmentOccuranceView.MeetingLocation = occurance.MeetingLocation;
                                    appointmentOccuranceView.OccuranceOutlookEventId = occurance.OutlookEventId;
                                    if (occurance.Status != null)
                                    {
                                        var statusObj = await _calendarStatusRepository.GetSingle(x => x.Id == occurance.Status);
                                        if (statusObj != null && statusObj.IsClosed == true)
                                        {
                                            appointmentOccuranceView.IsStatusClosed = true;
                                        }
                                    }
                                    appointmentOccuranceView.Status = occurance.Status ?? 0;
                                    appointmentOccuranceView.IsRecurrentOccurance = true;
                                    appointmentOccuranceView.EmployeeColor = user.Color;
                                    appointmentOccuranceView.EmployeeId = user.Id;
                                    appointmentOccuranceView.LeadName = leadObj != null ? leadObj.Name : string.Empty;
                                    appointmentOccuranceView.CustomerName = customerObj != null ? customerObj.Name : string.Empty;
                                    appointmentViewModels.Add(appointmentOccuranceView);
                                }
                            }
                            else
                            {
                                // Not including the recurring main object here, the occurances should come from AppointmentRecurrance!
                                appointmentViewModels.Add(appointmentView);
                            }
                        }
                    }
                }
            }
            // Construct Hours
            List<HourView> hourViewModels = new List<HourView>();
            if (getHours)
            {
                var allHours = await hourRepository.GetMultiple(x => 
                    // Date range filtering: record overlaps with filter range
                    ((x.Start_Date != null || x.End_Date != null) &&
                     ((x.Start_Date != null && x.End_Date == null && x.Start_Date.Value.Date >= filter.Start.Date && x.Start_Date.Value.Date <= filter.End.Date) ||
                      (x.Start_Date == null && x.End_Date != null && x.End_Date.Value.Date >= filter.Start.Date && x.End_Date.Value.Date <= filter.End.Date) ||
                      (x.Start_Date != null && x.End_Date != null && x.Start_Date.Value.Date <= filter.End.Date && x.End_Date.Value.Date >= filter.Start.Date))));
                var filteredOrders = await _ordersRepository.GetAll();

                if (allHours != null)
                {
                    if (filter.Employees != null && filter.Employees.Any())
                    {
                        allUsersClone = allUsersClone.Where(x => filter.Employees.Contains(x.Id)).ToList();
                        allUsers = allUsers.Where(x => filter.Employees.Contains(x.Id)).ToList();
                    }
                    // Check if the user is an admin or has specific permissions
                    bool isAdmin = _authServices.IsAdmin();
                    bool haveAccessToSeeOthers = isAdmin;

                    if (calendarSettings != null && calendarSettings.ShowAbsenceType != true)
                    {
                        allHours = allHours.Where(x => x.AbsenceType_Id == null).ToList();
                    }

                    foreach (var hour in allHours)
                    {
                        List<DTO_UserSimplefiedModelWithHideFromResourcePlanner> allowedEmployees = new List<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();
                        List<DTO_UserSimplefiedModelWithHideFromResourcePlanner> employees = new List<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();
                        if (hour.User_Id != null && hour.User_Id > 0)
                        {
                            var user = allUsersClone.FirstOrDefault(x => x.Id == (int)hour.User_Id);
                            if (user != null) employees.Add(user);
                        }
                        if (isAdmin || haveAccessToSeeOthers)
                        {
                            allowedEmployees.AddRange(employees);
                        }
                        else
                        {
                            // If not, only show the current user
                            var currentUserEmployee = employees.Find(x => x.Id == userId);
                            if (currentUserEmployee != null)
                            {
                                allowedEmployees.Add(currentUserEmployee);
                            }
                        }

                        allowedEmployees = allowedEmployees
                                        .GroupBy(x => x.Id)
                                        .Select(group => group.First())
                                        .ToList(); // remove duplications from list

                        allowedEmployees = allowedEmployees.Where(x => x.HideFromResourcePlanner == null || x.HideFromResourcePlanner == false).ToList();

                        foreach (var user in allowedEmployees)
                        {
                            var order = filteredOrders.FirstOrDefault(x => x.Id == hour.Order_Id);
                            HourView hourView = new();
                            hourView = _mapper.Map<HourView>(hour);
                            hourView.EmployeeColor = user.Color;
                            hourView.EmployeeId = user.Id;
                            hourView.OrderName = order != null ? order.Name : null;
                            hourView.OrderNumber = order != null ? (int)order.Number : 0;
                            hourViewModels.Add(hourView);
                        }
                    }
                }
            }
            // Construnct Tasks
            List<TaskView> taskViewModels = new List<TaskView>();
            if (getTasks)
            {
                var allTasks = await todoRepository.GetMultiple(x =>
                                                        x.AddtoCalendar == true &&
                                                        x.Date != null &&
                                                        x.Date.Value.Date >= filter.Start.Date &&
                                                        x.Date.Value.Date <= filter.End.Date);
                if (allTasks != null)
                {
                    if (filter.Employees != null && filter.Employees.Any())
                    {
                        allUsersClone = allUsersClone.Where(x => filter.Employees.Contains(x.Id)).ToList();
                        allUsers = allUsers.Where(x => filter.Employees.Contains(x.Id)).ToList();
                    }
                    // Check if the user is an admin or has specific permissions
                    bool isAdmin = _authServices.IsAdmin();
                    bool haveAccessToSeeOthers = isAdmin;
                    foreach (var task in allTasks)
                    {
                        List<DTO_UserSimplefiedModelWithHideFromResourcePlanner> allowedEmployees = new List<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();
                        List<DTO_UserSimplefiedModelWithHideFromResourcePlanner> employees = new List<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();

                        var assigneesOfTask = await taskAssigneeRepository.GetMultiple(x => x.TaskId == task.Id);
                        if (assigneesOfTask != null && assigneesOfTask.Any())
                        {
                            foreach (var assignee in assigneesOfTask)
                            {
                                var user = allUsersClone.FirstOrDefault(x => x.Id == assignee.UserId);
                                if (user != null) employees.Add(user);
                                if (isAdmin || haveAccessToSeeOthers)
                                {
                                    allowedEmployees.AddRange(employees);
                                }
                                else
                                {
                                    // If not, only show the current user
                                    var currentUserEmployee = employees.Find(x => x.Id == userId);
                                    if (currentUserEmployee != null)
                                    {
                                        allowedEmployees.Add(currentUserEmployee);
                                    }
                                }

                                allowedEmployees = allowedEmployees
                                                .GroupBy(x => x.Id)
                                                .Select(group => group.First())
                                                .ToList(); // remove duplications from list
                            }

                            allowedEmployees = allowedEmployees.Where(x => x.HideFromResourcePlanner == null || x.HideFromResourcePlanner == false).ToList();

                            foreach (var user in allowedEmployees)
                            {
                                TaskView taskView = new();
                                taskView = _mapper.Map<TaskView>(task);
                                taskView.EmployeeColor = user.Color;
                                taskView.EmployeeId = user.Id;
                                taskView.TaskAssigneeId = assigneesOfTask.FirstOrDefault(x => x.UserId == user.Id).Id;
                                taskView.TaskAssigneeStatus = assigneesOfTask.FirstOrDefault(x => x.UserId == user.Id).Status;
                                taskViewModels.Add(taskView);
                            }

                        }

                    }
                }
            }
            calendarView.TaskView = taskViewModels;
            calendarView.HoursView = hourViewModels;
            calendarView.OrdersView = resourcePlanningViewModels;
            if(calendarView.OrdersView != null && calendarView.OrdersView.Count > 0)
            {
                calendarView.OrdersView = calendarView.OrdersView.OrderBy(x => x.OrderNumber).ToList();

                var systemConfig = await _systemConfigurationV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.SHOW_EQUIPMENT_ON_RESOURCE_PLANNER);
                if(systemConfig != null && !string.IsNullOrEmpty(systemConfig.Value))
                {
                    var showEQOnResourcePlanner = CommonHelper.ParseStringToBoolean(systemConfig.Value);
                    if(showEQOnResourcePlanner)
                    {
                        calendarView.OrdersView = await setEquipmentOnResourcePlanner(calendarView.OrdersView);
                    }
                }
            }
            calendarView.AppointmentsView = appointmentViewModels;
            return calendarView;
        }

        private async Task<List<ResourcePlanningViewModel>> setEquipmentOnResourcePlanner(List<ResourcePlanningViewModel> ordersViews)
        {
            if(ordersViews != null && ordersViews.Count > 0)
            {
                var orderIds = ordersViews.Select(x =>x.OrderId).ToList();
                orderIds = orderIds.Distinct().ToList();
                var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
                if(orderEquipments != null && orderEquipments.Any())
                {
                    var equipmentIds = orderEquipments.Select(x => x.Equipment_Id);
                    equipmentIds = equipmentIds.Distinct().ToList();

                    var equipments = await _equipmentsRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModel>(x => equipmentIds.Contains(x.Id));
                    if(equipments != null && equipments.Any())
                    {
                        foreach(var orderView in ordersViews)
                        {
                            var orderEquipmentObj = orderEquipments.FirstOrDefault(x =>x.Order_Id == orderView.OrderId);
                            if(orderEquipmentObj != null)
                            {
                                var equipmentObj = equipments.FirstOrDefault(x => x.Id == orderEquipmentObj.Equipment_Id);
                                if(equipmentObj != null)
                                {
                                    orderView.EquipmentNumber = equipmentObj.Number;
                                }
                            }
                        }
                    }
                }
            }
            return ordersViews;
        }

        static string GetDurationForPeriod(string startAt, string endAt)
        {
            TimeSpan startTime = TimeSpan.Parse(startAt);
            TimeSpan endTime = TimeSpan.Parse(endAt);
            TimeSpan duration = endTime - startTime;
            string formattedDuration = string.Format("{0}:{1:D2}", (int)duration.TotalHours, duration.Minutes);
            return formattedDuration;
        }

        private bool checkUserIncludedInOrder(Order order, int userId)
        {
            if (order.Responsible_Id == userId || order.ProjectLead_Id == userId)
            {
                return true;
            }
            if (!string.IsNullOrEmpty(order.Participant))
            {
                try
                {
                    var orderParticipants = JsonConvert.DeserializeObject<List<int>>(order.Participant);
                    if (orderParticipants.Contains(userId))
                    {
                        return true;
                    }
                }
                catch
                {
                }

            }
            return false;
        }

        [HttpPost]
        [Route("get_unassigned_orders")]
        public async Task<ActionResult<List<OrderWithEquipments>>> GetUnassignedOrders(
            [FromServices] IDBRepository<User> usersRepository)
        {

            var allOrderTypes = await _orderTypesRepository.GetMultiple(x => x.ExcludeFromResourceCalendar != true);
            var validOrderTypeIdsForRC = allOrderTypes.Select(x => x.Id).ToList();
            var unAssignedOrders = await _ordersRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>(x => x.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED && validOrderTypeIdsForRC.Contains(x.Type_Id ?? 0));

            var result = new List<OrderWithEquipments>();
            if (unAssignedOrders != null && unAssignedOrders.Any())
            {
                var orderCustomerIds = unAssignedOrders.Select(x => x.CustomerId).ToList();

                var allUsers = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
                var allCustomers = await _customersRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => orderCustomerIds.Contains(x.Id));
                foreach (var order in unAssignedOrders)
                {
                    var unassignedOrder = new OrderWithEquipments();
                    unassignedOrder.Id = order.Id;
                    unassignedOrder.StartDate = order.StartDate;
                    unassignedOrder.EndDate = order.EndDate;
                    unassignedOrder.Number = order.Number;
                    unassignedOrder.Name = order.Name;

                    unassignedOrder.CustomerId = order.CustomerId;
                    unassignedOrder.OrderCustomerName = allCustomers.FirstOrDefault(x => x.Id == unassignedOrder.CustomerId)?.Name;

                    unassignedOrder.Type_Id = order.Type_Id;
                    unassignedOrder.OrderTypeName = allOrderTypes.FirstOrDefault(x => x.Id == unassignedOrder.Type_Id)?.Name;

                    unassignedOrder.Responsible_Id = order.Responsible_Id;
                    unassignedOrder.ResponsibleName = allUsers.FirstOrDefault(x => x.Id == unassignedOrder.Responsible_Id)?.Name;

                    unassignedOrder.ProjectLead_Id = order.ProjectLead_Id;
                    unassignedOrder.ProjectLeaderName = allUsers.FirstOrDefault(x => x.Id == unassignedOrder.ProjectLead_Id)?.Name;

                    result.Add(unassignedOrder);
                }
            }

            return result;
        }

        private List<ResourcePlanningViewModel> constructUnAssignedOrders(ResourcePlanningFilter filter, List<Order> unassignedOrders, 
                                                                        IEnumerable<OrderType> allOrderTyes, IEnumerable<CustomerAddress> allCustomerAddresses,
                                                                        IEnumerable<OrderStatusList> allOrderStatus, User activeUser, List<string> activeUserPermissions)
        {
            List<ResourcePlanningViewModel> resultModels = new List<ResourcePlanningViewModel>();

            List<Order> selectedOrders = new List<Order>();
            var ordersWithStartAndEndDates = unassignedOrders.Where(x => x.StartDate != null && x.EndDate != null).ToList();


            var ordersWithOnlyStartDate = unassignedOrders.Where(x => x.StartDate != null && x.EndDate == null
                                                    && x.StartDate.Value.Date == filter.Start.Date).ToList();

            if (ordersWithOnlyStartDate != null && ordersWithOnlyStartDate.Any())
            {
                selectedOrders.AddRange(ordersWithOnlyStartDate);
            }

            var ordersWithOnlyEndDate = unassignedOrders.Where(x => x.StartDate == null && x.EndDate != null
                                                        && x.EndDate.Value.Date == filter.End.Date).ToList();

            if (ordersWithOnlyEndDate != null && ordersWithOnlyEndDate.Any())
            {
                selectedOrders.AddRange(ordersWithOnlyEndDate);
            }
            List<int> addedOrderIds = new List<int>();
            if (selectedOrders.Any())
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
                if (selectedOrders.Any())
                {
                    addedOrderIds = selectedOrders.Select(x => x.Id).ToList();
                }
            }
            selectedOrders = selectedOrders.Distinct().ToList();

            if (filter.Employees != null && filter.Employees.Any())
            {
                selectedOrders = selectedOrders.Where(x => filter.Employees.Contains(x.Responsible_Id ?? 0)).ToList();
            }

            foreach (var order in selectedOrders)
            {
                bool userCanDeleteOrder = checkUserHasOrderDeletePermission(activeUser, activeUserPermissions, order);
                foreach (var item in allDates)
                {
                    bool addEvent = false;
                    //check if order falls between the current date
                    if (order.StartDate != null && order.EndDate != null && order.StartDate.Value.Date <= item.Date && order.EndDate.Value.Date >= item.Date)
                    {
                        addEvent = true;
                    }
                    else if (order.StartDate != null && order.EndDate == null && order.StartDate.Value.Date == item.Date)
                    {
                        addEvent = true;
                    }
                    else if (order.StartDate == null && order.EndDate != null && order.EndDate.Value.Date == item.Date)
                    {
                        addEvent = true;
                    }

                    if (addEvent)
                    {
                        ResourcePlanningViewModel viewModel = new ResourcePlanningViewModel();
                        viewModel.IsUnAssigned = true;
                        viewModel.EmployeeId = 0;
                        viewModel.OrderId = order.Id;
                        viewModel.DateOn = item.Date;
                        viewModel.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
                        viewModel.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";
                        viewModel.OrderName = order.Name ?? String.Empty;
                        viewModel.OrderStatus = order.Status;
                        if (order.Number != null)
                        {
                            viewModel.OrderNumber = order.Number.ToString();
                        }

                        // Address field removed from order, but it keeps for old record
                        viewModel.Address = order.Address;
                        if (order.ProjectAddressId != null && order.ProjectAddressId > 0)
                        {
                            var addressObj = allCustomerAddresses.FirstOrDefault(x => x.Id == order.ProjectAddressId);
                            if (addressObj != null)
                            {
                                var addressProps = new List<string>() { addressObj.Address1, addressObj.Address2, addressObj.City, addressObj.PostCode };
                                viewModel.Address = string.Join(',', addressProps.FindAll(x => !string.IsNullOrEmpty(x)));
                            }
                        }

                        // Add Order Responsible and Participants
                        viewModel.Responsible_id = order.Responsible_Id ?? default(int);
                        viewModel.Participant = order.Participant;

                        var orderType = allOrderTyes.FirstOrDefault(x => x.Id == order.Type_Id);
                        if (orderType != null)
                        {
                            viewModel.OrderType = orderType.Name ?? string.Empty;
                        }
                        var orderStatus = allOrderStatus.FirstOrDefault(x => x.Id == order.Status);
                        if (orderStatus != null)
                        {
                            viewModel.IsNotPlanned = orderStatus.IsNotPlanned;
                            viewModel.OrderStatusColor = orderStatus.Color;
                        }

                        viewModel.RecordId = order.Id;
                        viewModel.ModuleId = (int)ModuleIdConstants.ORDER;
                        viewModel.CanDelete = userCanDeleteOrder;

                        resultModels.Add(viewModel);
                    }
                }
            }


            return resultModels;
        }


        private async Task<List<ResourcePlanningViewModel>> constructForEveryDayOccurance(Order order, IEnumerable<DTO_UserSimplefiedModelWithHideFromResourcePlanner> allUsers, List<DateTime> allDates, 
                                                        IEnumerable<ResourcePlanning> allResourcePlannings, IEnumerable<OrderType> allOrderTyes, IEnumerable<CustomerAddress> allCustomerAddresses,
                                                        IEnumerable<DTO_CustomerSimplifiedModel> orderCustomers, IEnumerable<DTO_ProjectSimplifiedModelWithName> orderProjects, IEnumerable<OrderStatusList> allOrderStatus, 
                                                        bool includeProjectLeaderAlsoInMyOrders, bool userCanDeleteOrder)
        {
            List<ResourcePlanningViewModel> resourcePlanningViewModels = new List<ResourcePlanningViewModel>();

            List<DTO_UserSimplefiedModelWithHideFromResourcePlanner> employees = new List<DTO_UserSimplefiedModelWithHideFromResourcePlanner>();
            
            var orderUserIds = new List<int>();
            orderUserIds.Add(order.Responsible_Id ?? 0);

            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                var participants = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                if (participants != null && participants.Any())
                {
                    var ongoingParticipants = participants.Select(x => x.userid).ToList();
                    orderUserIds.AddRange(ongoingParticipants);
                }
            }

            if (includeProjectLeaderAlsoInMyOrders && (order.ProjectLead_Id != null && order.ProjectLead_Id > 0))
            {
                orderUserIds.Add(order.ProjectLead_Id ?? 0);
            }

            var orderParticipants = allUsers.Where(x => orderUserIds.Contains(x.Id)).GroupBy(x => x.Id)
                                .Select(group => group.First())
                                .ToList(); // select & remove duplications from list

            orderParticipants = orderParticipants.Where(x => x.HideFromResourcePlanner == null || x.HideFromResourcePlanner == false).ToList();

            foreach (var item in allDates)
            {
                bool addEvent = false;
                //check if order falls between the current date
                if (order.StartDate != null && order.EndDate != null && order.StartDate.Value.Date <= item.Date && order.EndDate.Value.Date >= item.Date)
                {
                    addEvent = true;
                }
                else if (order.StartDate != null && order.EndDate == null && order.StartDate.Value.Date == item.Date)
                {
                    addEvent = true;
                }
                else if (order.StartDate == null && order.EndDate != null && order.EndDate.Value.Date == item.Date)
                {
                    addEvent = true;
                }
                if (addEvent)
                {
                    foreach (var user in orderParticipants)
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

                            viewModel.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
                            viewModel.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

                            viewModel.OrderId = order.Id;
                            viewModel.EmployeeId = user.Id;

                            //add it in DB
                            var newObj = await _dBRepository.Add(viewModel);
                            viewModel.Id = newObj.Id;

                            allResourcePlannings.Append(newObj);
                        }
                        viewModel.OrderName = order.Name ?? String.Empty;
                        viewModel.OrderStatus = order.Status;
                        if (order.Number != null)
                        {
                            viewModel.OrderNumber = order.Number.ToString();
                        }
                        viewModel.EmployeeColor = user.Color;

                        viewModel.Address = order.Address;
                        if (order.ProjectAddressId != null && order.ProjectAddressId > 0)
                        {
                            var addressObj = allCustomerAddresses.FirstOrDefault(x => x.Id == order.ProjectAddressId);
                            if (addressObj != null)
                            {
                                var addressProps = new List<string>() { addressObj.Address1, addressObj.Address2, addressObj.City, addressObj.PostCode };
                                viewModel.Address = string.Join(',', addressProps.FindAll(x => !string.IsNullOrEmpty(x)));
                            }
                        }

                        var orderType = allOrderTyes.FirstOrDefault(x => x.Id == order.Type_Id);
                        if (orderType != null)
                        {
                            viewModel.OrderType = orderType.Name ?? string.Empty;
                        }

                        // Add Order Responsible and Participants
                        viewModel.Responsible_id = order.Responsible_Id ?? default(int);
                        viewModel.Participant = order.Participant;

                        viewModel.CustomerId = order.CustomerId;
                        var customerObj = orderCustomers.FirstOrDefault(x => x.Id == order.CustomerId);
                        if (customerObj != null)
                        {
                            viewModel.CustomerName = customerObj.Name;
                        }

                        viewModel.ProjectId = order.Project_Id ?? 0;
                        var projectObj = orderProjects.FirstOrDefault(x => x.Id == order.Project_Id);
                        if (projectObj != null)
                        {
                            viewModel.ProjectName = projectObj.Name;
                            viewModel.ProjectNumber = projectObj.Number;
                        }
                        var orderStatus = allOrderStatus.FirstOrDefault(x => x.Id == order.Status);
                        if (orderStatus != null)
                        {
                            viewModel.IsNotPlanned = orderStatus.IsNotPlanned;
                            viewModel.OrderStatusColor = orderStatus.Color;
                        }

                        viewModel.CanDelete = userCanDeleteOrder;

                        resourcePlanningViewModels.Add(viewModel);
                    }
                }
                else
                {
                    //if any event exists on this date remove it
                    var needlessResourcePlanObjs = allResourcePlannings.Where(x => x.OrderId == order.Id && x.DateOn.Date == item.Date);
                    if (needlessResourcePlanObjs != null && needlessResourcePlanObjs.Count() > 0)
                    {
                        foreach (var obj in needlessResourcePlanObjs)
                        {
                            await _dBRepository.Delete(obj);
                        }
                    }
                }
            }
            return resourcePlanningViewModels;
        }

        private async Task<List<ResourcePlanningViewModel>> constructForSelectedDayOccurance(Order order, IEnumerable<DTO_UserSimplefiedModelWithHideFromResourcePlanner> allUsers,
            IEnumerable<OrderPlan> currentOrderPlans, IEnumerable<ResourcePlanning> allResourcePlannings, IEnumerable<OrderType> allOrderTyes, IEnumerable<CustomerAddress> allCustomerAddresses,
            IEnumerable<DTO_CustomerSimplifiedModel> orderCustomers, IEnumerable<DTO_ProjectSimplifiedModelWithName> orderProjects, IEnumerable<OrderStatusList> allOrderStatus,
            bool userCanDeleteOrder)
        {
            List<ResourcePlanningViewModel> resourcePlanningViewModels = new List<ResourcePlanningViewModel>();


            
            foreach (var orderPlan in currentOrderPlans)
            {
                var userObj = allUsers.FirstOrDefault(x => x.Id == (orderPlan.EmployeeId ?? 0));
                if (userObj != null && (userObj.HideFromResourcePlanner == null || userObj.HideFromResourcePlanner == false))
                {
                    ResourcePlanningViewModel viewModel = new ResourcePlanningViewModel();
                    var resourcePlanObj = allResourcePlannings.FirstOrDefault(x => x.OrderId == order.Id && x.EmployeeId == orderPlan.EmployeeId && x.DateOn.Date == orderPlan.DateOn.Date);
                    if (resourcePlanObj != null)
                    {
                        viewModel = _mapper.Map<ResourcePlanningViewModel>(resourcePlanObj);

                        // #27795 -
                        viewModel.StartAt = orderPlan.StartAt;
                        viewModel.EndAt = orderPlan.EndAt;
                    }
                    else
                    {
                        //need to construct 
                        viewModel = _mapper.Map<ResourcePlanningViewModel>(orderPlan);
                        viewModel.Id = 0;
                        viewModel.OrderId = order.Id;
                        viewModel.EmployeeId = userObj.Id;

                        //add it in DB
                        resourcePlanObj = await _dBRepository.Add(viewModel);
                        viewModel.Id = resourcePlanObj.Id;

                        // Add Order Responsible and Participants
                        viewModel.Responsible_id = order.Responsible_Id ?? 0;
                        viewModel.Participant = order.Participant;

                        allResourcePlannings.Append(resourcePlanObj);
                    }
                    viewModel.OrderName = order.Name ?? String.Empty;
                    viewModel.OrderStatus = order.Status;
                    if (order.Number != null)
                    {
                        viewModel.OrderNumber = order.Number.ToString();
                    }
                    viewModel.Comments = orderPlan.Comments;
                    viewModel.OrderPlanId = orderPlan.Id;
                    viewModel.EmployeeColor = userObj.Color;
                    viewModel.CanChangeDate = true;//only on specific date events can be changed with date
                    viewModel.Sharepoint_Id = order.SharePoint_Id;
                    viewModel.Responsible_id = order.Responsible_Id ?? 0;
                    viewModel.Participant = order.Participant;
                    viewModel.Projectlead_Id = order.ProjectLead_Id ?? 0;
                    viewModel.Status = order.Status ?? 0;

                    viewModel.CustomerId = order.CustomerId;
                    var customerObj = orderCustomers.FirstOrDefault(x => x.Id == order.CustomerId);
                    if (customerObj != null)
                    {
                        viewModel.CustomerName = customerObj.Name;
                    }

                    viewModel.ProjectId = order.Project_Id ?? 0;
                    var projectObj = orderProjects.FirstOrDefault(x => x.Id == order.Project_Id);
                    if (projectObj != null)
                    {
                        viewModel.ProjectName = projectObj.Name;
                        viewModel.ProjectNumber = projectObj.Number;
                    }

                    viewModel.Address = order.Address;
                    if (order.ProjectAddressId != null && order.ProjectAddressId > 0)
                    {
                        var addressObj = allCustomerAddresses.FirstOrDefault(x => x.Id == order.ProjectAddressId);
                        if (addressObj != null)
                        {
                            var addressProps = new List<string>() { addressObj.Address1, addressObj.Address2, addressObj.City, addressObj.PostCode };
                            viewModel.Address = string.Join(',', addressProps.FindAll(x => !string.IsNullOrEmpty(x)));
                        }
                    }

                    var orderType = allOrderTyes.FirstOrDefault(x => x.Id == order.Type_Id);
                    if (orderType != null)
                    {
                        viewModel.OrderType = orderType.Name ?? string.Empty;
                    }

                    var orderStatus = allOrderStatus.FirstOrDefault(x => x.Id == order.Status);
                    if (orderStatus != null)
                    {
                        viewModel.IsNotPlanned = orderStatus.IsNotPlanned;
                        viewModel.OrderStatusColor = orderStatus.Color;
                    }

                    viewModel.RecordId = resourcePlanObj.Id;
                    viewModel.ModuleId = (int)ModuleIdConstants.ORDER_PLAN;
                    viewModel.CanDelete = userCanDeleteOrder;

                    resourcePlanningViewModels.Add(viewModel);
                }
            }
            return resourcePlanningViewModels;
        }

        private bool checkUserHasOrderDeletePermission(User userObj, List<string> userPermissions, Order order)
        {
            string ordersFullAccess = "orders_full_access";
            if (userPermissions.Contains(ordersFullAccess) || userObj.IsAdmin == true)
            {
                return true;
            }
            
            //
            bool isUnassignedOrder = false;
            bool isMyOrder = false;
            //
            var orderParticipants = new List<int>();
            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                try
                {
                    var participants = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                    if (participants != null && participants.Any())
                    {
                        orderParticipants.AddRange(participants.Where(x => x.userid > 0).Select(x => x.userid));
                    }

                }
                catch
                {

                }
            }

            if (order.Responsible_Id != null && order.Responsible_Id > 0)
            {
                orderParticipants.Add(order.Responsible_Id ?? 0);
            }

            if (order.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
            {
                isUnassignedOrder = true;
            }
            else if (orderParticipants.Contains(userObj.Id))
            {
                isMyOrder = true;//my order
            }

            //
            bool canDelete = false;

            string deleteMyOwn = "orders_delete";
            string deleteOthers = "orders_delete_others";
            //
            if (userPermissions.Contains(deleteMyOwn) && userPermissions.Contains(deleteOthers))
            {
                canDelete = true;
            }
            else if (userPermissions.Contains(deleteMyOwn) && isMyOrder)
            {
                canDelete = true;
            } 
            else if (userPermissions.Contains(deleteOthers) && (!isMyOrder || isUnassignedOrder))
            {
                canDelete = true;
            }

             return canDelete;
        }

        [HttpPost]
        public async Task<ActionResult<ResourcePlaningSaveResult>> Post(
            [FromServices] IOutlookServices outlookServices,
            ResourcePlanningViewModel model)
        {
            ResourcePlaningSaveResult result = new ResourcePlaningSaveResult();
            //check if date falls between the order date
            var orderObj = await _ordersRepository.GetById(model.OrderId);
            if (orderObj == null)
            {
                return NotFound();
            }

            //if (orderObj.StartDate != null && orderObj.StartDate.Value.Date > model.DateOn.Date)
            //{
            //    //throw new Exception("The start date of the order does not fall between this date");
            //    result.StatusCode = 101;
            //    return result;
            //}

            //if (orderObj.EndDate != null && orderObj.EndDate.Value.Date < model.DateOn.Date)
            //{
            //    ///throw new Exception("The end date of the order does not fall between this date");
            //    result.StatusCode = 102;
            //    return result;
            //}

            //check for same event 
            if (orderObj.OccurOnSpecificDays == true)
            {
                // check the date has any plan first
                var orderPlanObj = await _orderPlansRepository.GetSingle(x => x.OrderId == model.OrderId && x.DateOn.Date == model.DateOn.Date && x.EmployeeId == model.EmployeeId);
                if (orderPlanObj != null)
                {
                    //check for same event 
                    var sameEventInDifferentDate = await _dBRepository.GetSingle(x => x.Id != model.Id && x.OrderId == model.OrderId && x.DateOn.Date == model.DateOn.Date && x.EmployeeId == model.EmployeeId);
                    if (sameEventInDifferentDate != null)
                    {
                        result.StatusCode = 103;//same event already exists!
                        return result;
                    }
                }

            }
            else
            {
                //check for same event 
                var sameEventInDifferentDate = await _dBRepository.GetSingle(x => x.Id != model.Id && x.OrderId == model.OrderId && x.DateOn.Date == model.DateOn.Date && x.EmployeeId == model.EmployeeId);
                if (sameEventInDifferentDate != null)
                {
                    result.StatusCode = 103;//same event already exists!
                    return result;
                }
            }

            // if not occuring on specific dates then save the order startat and end at
            if (orderObj.OccurOnSpecificDays == null || !(bool)orderObj.OccurOnSpecificDays)
            {
                orderObj.StartDate = model.DateOn.Date;
                orderObj.EndDate = model.DateOn.Date;
                // update order start and end at
                orderObj.StartAt = model.StartAt;
                orderObj.EndAt = model.EndAt;
                orderObj = await _ordersRepository.Update(orderObj);
            }
            ResourcePlanning obj;
            var resourcePlanning = _mapper.Map<ResourcePlanning>(model);
            if (resourcePlanning.Id == 0)
            {
                obj = await _dBRepository.Add(resourcePlanning);
            }
            else
            {
                obj = await _dBRepository.Update(resourcePlanning);
            }

            if (model.OrderPlanId != 0)
            {
                var planObj = await _orderPlansRepository.GetById(model.OrderPlanId);
                if (planObj != null)
                {
                    planObj.DateOn = obj.DateOn;
                    planObj.StartAt = obj.StartAt;
                    planObj.EndAt = obj.EndAt;
                    await _orderPlansRepository.Update(planObj);

                    //sync the order to outlook (will handle all order plans automatically)
                    await outlookServices.SyncOrderAsOutlookEvent(orderObj);
                }
            }
            result.ResourcePlanning = obj;
            result.StatusCode = 200;
            return result;
        }

        [HttpPost]
        [Route("delete")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IOutlookServices outlookServices,
            ResourcePlanningViewModel model)
        {
            var obj = await _dBRepository.GetById(model.Id);

            if (obj == null)
            {
                return NotFound();
            }

            await _dBRepository.Delete(obj);

            if (model.OrderPlanId != 0)
            {
                var planObj = await _orderPlansRepository.GetById(model.OrderPlanId);
                if (planObj != null)
                {
                    await _orderPlansRepository.Delete(planObj);

                    //sync the order plan to outlook
                    await outlookServices.DeleteModuleEventFromOutlook((int)ModuleIdConstants.ORDER_PLAN, obj.Id);
                }
            }

            return true;
        }
    }
}