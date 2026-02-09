using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.API.Services.Hours;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class HoursController : ControllerBase
    {
        private readonly IDBRepository<Hour> _dBRepository;
        private readonly IDBRepository<Holiday> _holidaysRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<AbsenceType> _absenceTypeRepo;
        private readonly IDBRepository<MonthLock> _monthLockRepo;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Permission> _permissionsRepository;
        private readonly ICommonSettingService _commonSettingService;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<OrderEmployeeBudget> _orderEmployeeBudgetRepository;


        private readonly List<string> TimerOthersPermissions = new List<string>
        {
            "timer_full_access",
            "timer_view_hours_others",
            "timer_approve_hours_others",
            "timer_deliver_hours_others",
            "timer_log_hours_others"
        };
        public HoursController(IDBRepository<Hour> commonManipulations,
             IDBProcedureRepository dBProcedureManipulations,
             IDBRepository<SystemConfiguration> systemConfigRepository,
              IDBRepository<Holiday> holidaysRepository,
             IAuthServices authServices, IDBRepository<AbsenceType> absenceTypeRepo,
             IDBRepository<User> usersRepository,
             IDBRepository<Permission> permissionsRepository,
             IDBRepository<MonthLock> monthLockRepo,
             ISyncForIntegrations syncForIntegrations,
             ICommonSettingService commonSettingService,
             IDBRepository<OrderOverview> orderOverviewRepository, 
             IDBRepository<Department> departmentRepository,
             IDBRepository<OrderEmployeeBudget> orderEmployeeBudgetRepository)
        {
            _dBRepository = commonManipulations;
            _dBProcedureManipulations = dBProcedureManipulations;
            _authServices = authServices;
            _systemConfigRepository = systemConfigRepository;
            _absenceTypeRepo = absenceTypeRepo;
            _monthLockRepo = monthLockRepo;
            _usersRepository = usersRepository;
            _permissionsRepository = permissionsRepository;
            _holidaysRepository = holidaysRepository;
            _commonSettingService = commonSettingService;
            _syncForIntegrations = syncForIntegrations;
            _orderOverviewRepository = orderOverviewRepository;
            _departmentRepository = departmentRepository;
            _orderEmployeeBudgetRepository = orderEmployeeBudgetRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Hour>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Start_Date).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HourDetailModel>> Get([FromServices] IDBRepository<Order> orderRepo,
            [FromServices] IDBRepository<User> userRepo,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var totalDays = (obj.End_Date.Value.Date - obj.Start_Date.Value.Date).Days;
                DateTime tmpStartDate = (DateTime)obj.Start_Date;
                if (obj.AbsenceType_Id != null && totalDays > 0)
                {
                    int bussines_days = totalDays + 1;
                    for (int i = 0; i <= totalDays; i++)
                    {
                        DayOfWeek day = tmpStartDate.AddDays(i).DayOfWeek;
                        if ((day == DayOfWeek.Saturday) || (day == DayOfWeek.Sunday))
                        {
                            bussines_days--;
                        }
                    }

                    obj.Amount = obj.Amount / bussines_days;
                    obj.Break_Hr = obj.Break_Hr / bussines_days;
                }

                var result = JsonConvert.DeserializeObject<HourDetailModel>(JsonConvert.SerializeObject(obj));

                var allUsers = await userRepo.GetAllWithProjection<DTO_UserSimplifiedModel>();

                if (result.Order_Id != null && result.Order_Id > 0)
                {
                    var orderObj = await orderRepo.GetById(result.Order_Id ?? 0);
                    if (orderObj != null)
                    {
                        result.OrderName = orderObj.Name;
                        result.Order_Status = orderObj.Status;
                        result.Order_CustomerId = orderObj.CustomerId;
                        result.OrderNumber = $"{orderObj.Number}";
                        var userObj = allUsers.FirstOrDefault(x => x.Id == orderObj.CustomerId);
                        if (userObj != null)
                        {
                            result.CustomerName = userObj.Name;
                        }
                    }
                }

                var updatedByUserObj = allUsers.FirstOrDefault(x => x.Id == result.Updated_By);
                if (updatedByUserObj != null)
                {
                    result.UpdatedByInitial = updatedByUserObj.Initial;
                    result.UpdatedByName = updatedByUserObj.Name;
                }

                var createdByUserObj = allUsers.FirstOrDefault(x => x.Id == result.CreatedBy);
                if (createdByUserObj != null)
                {
                    result.CreatedByInitial = createdByUserObj.Initial;
                }

                var invoiceSetByUserObj = allUsers.FirstOrDefault(x => x.Id == result.CreatedBy);
                if (invoiceSetByUserObj != null)
                {
                    result.InvoiceSetByInitial = invoiceSetByUserObj.Initial;
                    result.InvoiceSetByName = invoiceSetByUserObj.Name;
                }

                result.HourAdditions = obj.HourAdditions;

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_filter_dates/{order_id}")]
        public async Task<ActionResult<HourStartEndDateFilter>> GetFilterDates(
            [FromServices] IDBRepository<Order> ordersRepository,
            int order_id)
        {
            HourStartEndDateFilter result = new HourStartEndDateFilter();
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            result.Start_Date = startDate;
            result.End_Date = endDate;

            var orderObj = await ordersRepository.GetById(order_id);
            if (orderObj != null)
            {
                var hours = await _dBRepository.GetMultipleWithProjection<DTO_HourSimplifiedModelWithDates>(x => x.Order_Id == order_id && x.Start_Date != null);
                if (hours != null && hours.Count() > 0)
                {
                    var firstLoggedDateObj = hours.OrderBy(x => x.Start_Date).FirstOrDefault();
                    if (orderObj.StartDate != null && orderObj.StartDate.Value.Date < firstLoggedDateObj.Start_Date.Value.Date)
                    {
                        result.Start_Date = orderObj.StartDate.Value.Date;
                    }
                    else
                    {
                        result.Start_Date = firstLoggedDateObj.Start_Date.Value.Date;
                    }

                    var lastLoggedDateObj = hours.OrderByDescending(x => x.Start_Date).FirstOrDefault();
                    if (endDate < lastLoggedDateObj.Start_Date.Value.Date)
                    {
                        result.End_Date = endDate;
                    }
                    else
                    {
                        result.End_Date = lastLoggedDateObj.Start_Date.Value.Date;
                    }
                }
                else
                {
                    result.Start_Date = orderObj.StartDate != null ? (DateTime)orderObj.StartDate : startDate;
                    result.End_Date = orderObj.EndDate != null ? (DateTime)orderObj.EndDate : endDate;
                }
            }
            return result;
        }

        [HttpPost]
        [Route("filter")]
        public async Task<IEnumerable<HourDetailModel>> Filter(HoursFilter filter, bool splitAbsenceHours)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@type", filter.Type ?? string.Empty);
            var status = string.Empty;
            if (!string.IsNullOrEmpty(filter.State))
            {
                status = JsonConvert.SerializeObject(new List<string>() { filter.State });
            }
            parameters.Add("@state", status);

            parameters.Add("@fromdate", filter.Start != null ? CommonHelper.GetSQLDateTime((DateTime)filter.Start) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20)));//take last 20 years if date is null
            parameters.Add("@tilldate", filter.End != null ? CommonHelper.GetSQLDateTime((DateTime)filter.End) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1)));//add 1 year if date is null

            string orders = string.Empty;
            if (filter.Orders != null && filter.Orders.Any())
            {
                orders = JsonConvert.SerializeObject(filter.Orders);
            }
            parameters.Add("@orders", orders);

            string employees = string.Empty;
            if (filter.Users != null && filter.Users.Any())
            {
                employees = JsonConvert.SerializeObject(filter.Users);
            }
            parameters.Add("@employees", employees);
            parameters.Add("@workTypes", string.Empty);
            parameters.Add("@absenceTypes", string.Empty);

            var hours = await _dBProcedureManipulations.GetHoursWithFilters(parameters);

            if (!_authServices.IsAdmin())
            {
                /*-Check for the timer module permission for others-*/
                var user = await _usersRepository.GetById(_authServices.GetUserId());
                List<string> permissions = new List<string>();
                if (user != null)
                {
                    var permissionRecords = await _permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                    if (permissionRecords != null && permissionRecords.Count() > 0)
                    {
                        permissions = permissionRecords.Select(x => x.Action).ToList();
                    }
                }
                bool hasPermissionForOthers = permissions.Select(x => x)
                          .Intersect(TimerOthersPermissions)
                          .Any();
                /*--*/
                if (!hasPermissionForOthers)
                {
                    hours = hours.Where(x => x.User_Id == _authServices.GetUserId() || x.ProjectLead_Id == _authServices.GetUserId()).ToList();
                }
            }

            if (splitAbsenceHours)
            {
                return await CheckHoursList(hours.ToList());
            }
            else
            {
                return hours;
            }
        }

        [HttpPost]
        [Route("get_hours_per_month")]
        public async Task<ActionResult<decimal>> GetHoursPerMonth(HoursFilter filter)
        {
            DateTime dateTime = DateTime.Now;
            if (filter.Start != null)
            {
                dateTime = filter.Start.Value;
            }
            var startDateOfTheMonth = new DateTime(dateTime.Year, dateTime.Month, 1);
            var endDateOfTheMonth = startDateOfTheMonth.AddMonths(1).AddDays(-1).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@fromdate", CommonHelper.GetSQLDateTime(startDateOfTheMonth));//take last 20 years if date is null
            parameters.Add("@tilldate", CommonHelper.GetSQLDateTime(endDateOfTheMonth));//add 1 year if date is null

            string employees = string.Empty;
            if (filter.Users != null && filter.Users.Count > 0)
            {
                employees = string.Join(',', filter.Users);
            }
            parameters.Add("@employees", employees);
            return await _dBProcedureManipulations.GetTotalHoursBetweenDates(parameters);
        }

        private async Task<List<HourDetailModel>> CheckHoursList(List<HourDetailModel> hours)
        {
            List<HourDetailModel> results = new List<HourDetailModel>();
            foreach (var item in hours)
            {
                var totalDays = (item.End_Date.Value.Date - item.Start_Date.Value.Date).Days;
                DateTime tmpStartDate = (DateTime)item.Start_Date;
                DateTime tmpEndDate = (DateTime)item.End_Date;
                if (item.AbsenceType_Id != null && totalDays > 0)
                {
                    int bussines_days = totalDays + 1;
                    for (int i = 0; i <= totalDays; i++)
                    {
                        DayOfWeek day = tmpStartDate.AddDays(i).DayOfWeek;
                        if ((day == DayOfWeek.Saturday) || (day == DayOfWeek.Sunday))
                        {
                            bussines_days--;
                        }
                    }

                    for (int i = 0; i <= totalDays; i++)
                    {
                        var date = tmpStartDate.AddDays(i);
                        var newHour = CommonHelper.Clone(item);
                        newHour.Start_Date = Convert.ToDateTime(string.Format("{0: dd-MMM-yyyy}", date) + ' ' + string.Format("{0: HH:mm}", tmpStartDate));
                        newHour.End_Date = Convert.ToDateTime($"{string.Format("{0: dd-MMM-yyyy}", date)} {string.Format("{0: HH:mm}", tmpEndDate)}");

                        if (!(date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday))
                        {
                            newHour.Amount = newHour.Amount / bussines_days;
                            newHour.Break_Hr = item.Break_Hr / bussines_days;

                        }
                        else
                        {
                            newHour.Amount = 0;
                            newHour.Break_Hr = 0;
                        }
                        results.Add(newHour);
                    }
                }
                else
                {
                    results.Add(item);
                }
            }

            return results;
        }

        [HttpPost]
        [Route("filter_timer")]
        public async Task<IEnumerable<HourDetailModel>> Filte_Timer(HoursFilter filter)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@type", filter.Type ?? string.Empty);
            
            var status = string.Empty;
            if (!string.IsNullOrEmpty(filter.State))
            {
                status = JsonConvert.SerializeObject(new List<string>() { filter.State });
            }
            parameters.Add("@state", status);

            parameters.Add("@fromdate", filter.Start != null ? CommonHelper.GetSQLDateTime((DateTime)filter.Start) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20)));//take last 20 years if date is null
            parameters.Add("@tilldate", filter.End != null ? CommonHelper.GetSQLDateTime((DateTime)filter.End) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1)));//add 1 year if date is null

            string orders = string.Empty;
            if (filter.Orders != null && filter.Orders.Any())
            {
                orders = JsonConvert.SerializeObject(filter.Orders);
            }
            parameters.Add("@orders", orders);

            string employees = string.Empty;
            if (filter.Users != null && filter.Users.Any())
            {
                employees = JsonConvert.SerializeObject(filter.Users);
            }
            parameters.Add("@employees", employees);

            parameters.Add("@workTypes", string.Empty);
            parameters.Add("@absenceTypes", string.Empty);

            var hours = await _dBProcedureManipulations.GetHoursWithFilters(parameters);

            if (!_authServices.IsAdmin())
            {
                /*-Check for the timer module permission for others-*/
                var user = await _usersRepository.GetById(_authServices.GetUserId());
                List<string> permissions = new List<string>();
                if (user != null)
                {
                    var permissionRecords = await _permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                    if (permissionRecords != null && permissionRecords.Count() > 0)
                    {
                        permissions = permissionRecords.Select(x => x.Action).ToList();
                    }
                }
                bool hasPermissionForOthers = permissions.Select(x => x)
                          .Intersect(TimerOthersPermissions)
                          .Any();
                /*--*/
                if (!hasPermissionForOthers)
                {
                    hours = hours.Where(x => x.User_Id == _authServices.GetUserId() || x.ProjectLead_Id == _authServices.GetUserId()).ToList();
                }
            }

            return hours;
        }

        [HttpGet]
        [Route("locked_months/{userId}")]
        public async Task<ActionResult<List<MonthLock>>> IsMonthLocked(int userId)
        {
            var monthlocks = await _monthLockRepo.GetMultiple(x => x.User_Id == userId);
            return monthlocks.ToList();
        }

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> Export([FromServices] IHoursService hoursService, HoursFilter filter)
        {
            return Path.GetFileName(await hoursService.ExportHoursReportAsXlsx(filter));
        }

        [HttpGet]
        [Route("get_leaves_list")]
        public async Task<IEnumerable<LeaveList>> GetLeavesList()
        {
            List<LeaveList> results = new List<LeaveList>();
            try
            {
                var main_holidays = await _holidaysRepository.GetMultiple(x => x.Year >= DateTime.Now.Year && x.Year <= (DateTime.Now.Year - 1));// .GetMultiple(x => x.Date >= filter.StartDate.Date && x.Date <= filter.TillDate.Date);
                var _LeaveList = await _dBProcedureManipulations.GetLeaveList();
                foreach (var item in _LeaveList)
                {
                    var holidays = main_holidays.Where(x => x.Date >= item.Start_Date.Date && x.Date <= item.End_Date.Date);
                    DateTime[] govHolidays = main_holidays.Select(x => x.Date).ToArray();
                    int totalWorkingDays = CommonHelper.CountWorkingDays(item.Start_Date, item.End_Date, govHolidays.ToArray());
                    item.total_days = totalWorkingDays;
                    results.Add(item);
                }
            }
            catch { }
            return results;

        }
        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Hour> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("not_delivered_or_approved_hours_available/{order_id}")]
        public async Task<ActionResult<bool>> FindIfHoursAvailable(int order_id)
        {
            var hours = await _dBRepository.GetMultipleWithProjection<DTO_HourSimplifiedModel>(x => x.Order_Id != null && x.Order_Id == order_id &&
                        x.Invoice_Id == null &&
                        (x.State == null || x.State == Constants.HOUR_STATE_NOT_DELIVERED ||
                        x.State == Constants.HOUR_STATE_DELIVERED));
            if (hours != null && hours.Count() > 0)
            {
                return true;
            }
            return false;
        }

        [HttpGet]
        [Route("get_break_hours_of_the_day")]
        public async Task<ActionResult<decimal>> GetBreakHours(int userId, DateTime date)
        {
            var _toatlWorkingHours = await _dBRepository.GetMultipleWithProjection<DTO_HourSimplifiedModelWithBreakHr>(x => x.User_Id == userId && x.Start_Date.Value.Date == date.Date);
            var _breakHours = _toatlWorkingHours.Sum(x => x.Break_Hr);
            if (_breakHours == null)
            {
                _breakHours = 0;
            }
            return _breakHours;
        }

        [HttpPost]
        public async Task<ActionResult<Hour>> Post(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] ITimeAndLeaveServices timeAndLeaveServices,
            Hour obj)
        {
            if (obj.User_Id == null || obj.User_Id == 0)
            {
                throw new Exception("Hour entry can not be added without user.");
            }

            var userId = _authServices.GetUserId();
            obj.Created_At = DateTime.Now;
            obj.Updated_At = obj.Created_At;
            obj.Updated_By = userId;
            obj.CreatedBy = obj.Updated_By;
            if (obj.Break_Hr == null) obj.Break_Hr = 0;

            if (obj.Amount == 0)
            {
                var calculateHours = (Convert.ToDateTime(obj.End_Date) - Convert.ToDateTime(obj.Start_Date));
                obj.Amount = (decimal)calculateHours.TotalHours;
                obj.To_Invoice = obj.Amount;
            }

            if (obj.To_Invoice != null && obj.To_Invoice != 0)
            {
                obj.InvoiceSetBy = userId;
                obj.InvoiceSetAt = DateTime.Now;
            }

            if (obj.AbsenceType_Id != null && obj.AbsenceType_Id > 0)
            {
                obj = await getTotalWorkingHours_After_Holidays(obj);
                obj.To_Invoice = 0;
            }

            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.Auto_Deliver_Hours_Enabled == true)
            {
                obj.State = Constants.HOUR_STATE_DELIVERED;
            }

            if (obj.State == Constants.HOUR_STATE_DELIVERED && systemConfig != null && systemConfig.AutoApproveAndInvoiceHours_Enabled == true)
            {
                obj.State = Constants.HOUR_STATE_APPROVED;
                obj.IsAddedToOverview = true;
            }

            obj.FieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

            var newObj = await _dBRepository.Add(obj);

            //notify hr responsible if is a leave
            if (newObj.Type == Constants.HOUR_TYPE_NON_WORKING)
            {
                await timeAndLeaveServices.NotifyOnLeaveApply(newObj);
            }

            //sync to order overview
            if (newObj.State == Constants.HOUR_STATE_APPROVED)
            {
                await orderOverviewServices.AdddOrUpdateFromHour(new List<Hour>() { newObj });
                // if the hours are approved, sync it to tripletex!
                await _syncForIntegrations.SyncTheApprovedHour(new List<Hour>() { newObj });
            }

            return newObj;
        }

        private async Task<int> getCurrentUserFieldOfExpertiseId()
        {
            int userFieldOfExpertiseId = 0;
            var userId = _authServices != null ? _authServices.GetUserId() : -1;
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null && userObj.Employee_DepartmentId != null && userObj.Employee_DepartmentId > 0)
            {
                var departmentObj = await _departmentRepository.GetById(userObj.Employee_DepartmentId ?? 0);
                if (departmentObj != null)
                {
                    userFieldOfExpertiseId = departmentObj.FieldOfExpertiseId ?? 0;
                }
            }

            return userFieldOfExpertiseId;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Hour>> Put(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] ITimeAndLeaveServices timeAndLeaveServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var userId = _authServices.GetUserId();
                decimal? oldToInvoice = obj.To_Invoice;

                var newObj = await _dBRepository.Update(obj, parameters);

                if (newObj.User_Id == null || newObj.User_Id == 0)
                {
                    throw new Exception("Hour entry can not be added without user.");
                }

                if (newObj.Break_Hr == null) newObj.Break_Hr = 0;
                newObj.Updated_At = DateTime.Now;
                newObj.Updated_By = _authServices.GetUserId();

                if (oldToInvoice != newObj.To_Invoice)
                {
                    newObj.InvoiceSetAt = DateTime.Now;
                    newObj.InvoiceSetBy = userId;
                }
                if (newObj.Amount == 0)
                {
                    var calculateHours = (Convert.ToDateTime(newObj.End_Date) - Convert.ToDateTime(newObj.Start_Date));
                    newObj.Amount = (decimal)calculateHours.TotalHours;
                    newObj.To_Invoice = newObj.Amount;
                }
                if (newObj.AbsenceType_Id != null && newObj.AbsenceType_Id > 0)
                {
                    newObj = await getTotalWorkingHours_After_Holidays(newObj);
                    newObj.To_Invoice = 0;
                }

                var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null && systemConfig.Auto_Deliver_Hours_Enabled == true)
                {
                    newObj.State = Constants.HOUR_STATE_DELIVERED;
                }

                if (newObj.State == Constants.HOUR_STATE_DELIVERED && systemConfig != null && systemConfig.AutoApproveAndInvoiceHours_Enabled == true)
                {
                    newObj.IsAddedToOverview = true;
                    newObj.State = Constants.HOUR_STATE_APPROVED;
                }

                newObj = await _dBRepository.Update(newObj);

                //notify hr responsible if is a leave
                if (newObj.Type == Constants.HOUR_TYPE_NON_WORKING)
                {
                    await timeAndLeaveServices.NotifyOnLeaveApply(newObj);
                }

                //sync to order overview
                if (newObj.State == Constants.HOUR_STATE_APPROVED)
                {
                    await orderOverviewServices.AdddOrUpdateFromHour(new List<Hour>() { newObj });
                    
                    // if the hours are approved, sync it to tripletex!
                    await _syncForIntegrations.SyncTheApprovedHour(new List<Hour>() { newObj });
                }
                else if (newObj.State == Constants.HOUR_STATE_NOT_APPROVED)
                {
                    if(!string.IsNullOrEmpty(newObj.Tripletex_Id))
                    {
                        // if the hour is not approved, delete it from tripletex!
                        await _syncForIntegrations.RemoveTheHourEntry(new List<Hour>() { newObj });
                    }

                    //check if hour entry was already added to orderoverview, if yes, then delete it
                    await deleteRespectiveOrderOverviewRecord(newObj);
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("check_record")]
        public async Task<ActionResult<ResultBase>> CheckRecord(Hour obj)
        {
            var userId = obj.User_Id;
            DateTime startDate = (DateTime)obj.Start_Date;
            DateTime endDate = (DateTime)obj.End_Date;
            IEnumerable<DTO_HourSimplifiedModelWithDatesAndOrderAndWorkIdAndUserId> oldHours = new List<DTO_HourSimplifiedModelWithDatesAndOrderAndWorkIdAndUserId>();
            if (obj.AbsenceType_Id != null && obj.AbsenceType_Id != 0)
            {
                oldHours = await _dBRepository.GetMultipleWithProjection<DTO_HourSimplifiedModelWithDatesAndOrderAndWorkIdAndUserId>(x => x.User_Id == userId && x.Start_Date.Value.Date.Year >= startDate.Date.Year && x.Start_Date.Value.Date.Month >= startDate.Date.AddMonths(-1).Month);
                if (oldHours == null)
                {
                    var _days = (obj.End_Date.Value.Date - obj.Start_Date.Value.Date).Days;
                    if (_days == 0 && obj.Amount > 8)
                    {
                        return new ResultBase { status = false, errorCode = 2, errorMessage = obj.Start_Date.ToString() };
                    }
                }

                foreach (var item in oldHours)
                {
                    var Todays = (item.End_Date.Value.Date - item.Start_Date.Value.Date);
                    int _days = Todays.Days == 0 ? 1 : Todays.Days;
                    DateTime _tmpStartDate = (DateTime)item.Start_Date;

                    for (int i = 1; i <= _days; i++)
                    {
                        if (_tmpStartDate.Date == startDate.Date)
                        {
                            var worrkingHours = oldHours.Where(x => x.Start_Date.Value.Date == startDate.Date).Sum(x => x.Amount);
                            if (worrkingHours == 0) worrkingHours = item.Amount;

                            // can't post break for same date
                            if (worrkingHours >= 8)
                            {
                                return new ResultBase { status = false, errorCode = 1, errorMessage = _tmpStartDate.ToString() };
                            }
                            // can't post 8+ hours break for same date
                            if ((worrkingHours + obj.Amount) > 8)
                            {
                                return new ResultBase { status = false, errorCode = 2, errorMessage = _tmpStartDate.ToString() };
                            }
                            else
                            {
                                return new ResultBase { status = true, errorCode = 0 };
                            }
                        }

                        _tmpStartDate = _tmpStartDate.AddDays(1);
                    }
                }
            }
            else
            {
                oldHours = await _dBRepository.GetMultipleWithProjection<DTO_HourSimplifiedModelWithDatesAndOrderAndWorkIdAndUserId>(x => x.User_Id == userId && x.Start_Date.Value.Date == startDate.Date && x.End_Date.Value.Date == endDate.Date);
                var existingRecord = await _dBRepository.GetSingle(x => x.Work_Id == obj.Work_Id && x.Order_Id == obj.Order_Id);
                if (existingRecord != null)
                {
                    if (existingRecord.Start_Date == obj.Start_Date && existingRecord.End_Date == obj.End_Date)
                    {
                        return new ResultBase { status = false, errorCode = 3, errorMessage = JsonConvert.SerializeObject(existingRecord) };
                    }
                }
            }
            return new ResultBase { status = true, errorCode = 0 };

        }

        [HttpPost]
        [Route("check_hours_exceed")]
        public async Task<ActionResult<bool>> CheckHoursExceed(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] ITimeAndLeaveServices timeAndLeaveServices,
            List<Hour> hours)
        {
            bool donotpermittoadd = false;
            decimal limit = 0;
            decimal amount = 0;

            var firstHour = hours.FirstOrDefault();
            if (firstHour != null)
            {
                amount = await getUserTotalWorkingHours((int)firstHour.Order_Id, (int)firstHour.User_Id);

                OrderEmployeeBudget orderEmployeeBudget = await _orderEmployeeBudgetRepository.GetSingle(x => x.OrderId == firstHour.Order_Id && x.UserId == firstHour.User_Id);
                if (orderEmployeeBudget != null)
                {
                    limit = (decimal)orderEmployeeBudget.HoursEstimation;
                    donotpermittoadd = (bool)orderEmployeeBudget.DoNotPermitToAdd;
                }
            }

            foreach (var hour in hours)
            {
                var obj = CommonHelper.Clone(hour);

                if (obj.User_Id == null || obj.User_Id == 0)
                {
                    throw new Exception("Hour entry can not be added without user.");
                }

                if (obj.Amount == 0)
                {
                    var calculateHours = (Convert.ToDateTime(obj.End_Date) - Convert.ToDateTime(obj.Start_Date));
                    obj.Amount = (decimal)calculateHours.TotalHours;
                }

                amount += (decimal)obj.Amount;
            }

            if (donotpermittoadd)
            {
                bool exceed = amount > limit;
                return exceed;
            }

            return false;
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<Hour>>> BulkSave(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] ITimeAndLeaveServices timeAndLeaveServices,
            [FromServices] IDBRepository<OrderStatusList> _orderStatusRepository,
            [FromServices] IDBRepository<Order> _orderRepository,
            List<Hour> hours)
        {
            var result = new List<Hour>();
            var userId = _authServices.GetUserId();
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);

            var fieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

            var lockedOrderStatus = await _orderStatusRepository.GetMultiple(x => x.IsLocked == true);
            var lockerOrderStatusIds = lockedOrderStatus.Select(x => x.Id).ToList();

            if (lockerOrderStatusIds != null && lockerOrderStatusIds.Any())
            {
                var orderIdsFromHour = hours.Select(x => x.Order_Id).Distinct().ToList();
                if (orderIdsFromHour != null && orderIdsFromHour.Any())
                {
                    var lockedOrder = await _orderRepository.GetSingle(x => orderIdsFromHour.Contains(x.Id)
                                                                        && x.Status != null && x.Status > 0
                                                                        && lockerOrderStatusIds.Contains(x.Status ?? 0));
                    if (lockedOrder != null)
                    {
                        throw new Exception("Failed: Hours order status is locked");
                    }

                }
            }

            var hasHourWOUser = hours.FirstOrDefault(x => x.User_Id == null || x.User_Id == 0);
            if (hasHourWOUser != null)
            {
                throw new Exception("Failed: Hour entry can not be added without user.");
            }

            foreach (var hour in hours)
            {
                var obj = CommonHelper.Clone(hour);

                obj.Created_At = DateTime.Now;
                obj.Updated_At = DateTime.Now;
                obj.Updated_By = userId;
                obj.CreatedBy = userId;
                //
                if (obj.Break_Hr == null) obj.Break_Hr = 0;

                if (obj.Amount == 0)
                {
                    var calculateHours = (Convert.ToDateTime(obj.End_Date) - Convert.ToDateTime(obj.Start_Date));
                    obj.Amount = (decimal)calculateHours.TotalHours;
                    obj.To_Invoice = obj.Amount;
                }

                if (obj.To_Invoice != null && obj.To_Invoice != 0)
                {
                    obj.InvoiceSetBy = userId;
                    obj.InvoiceSetAt = DateTime.Now;
                }

                if (obj.AbsenceType_Id != null && obj.AbsenceType_Id > 0)
                {
                    obj = await getTotalWorkingHours_After_Holidays(obj);
                    obj.To_Invoice = 0;
                }

                if (systemConfig != null && systemConfig.Auto_Deliver_Hours_Enabled == true)
                {
                    obj.State = Constants.HOUR_STATE_DELIVERED;
                }

                if (obj.State == Constants.HOUR_STATE_DELIVERED && systemConfig != null && systemConfig.AutoApproveAndInvoiceHours_Enabled == true)
                {
                    obj.IsAddedToOverview = true;
                    obj.State = Constants.HOUR_STATE_APPROVED;
                }

                obj.FieldOfExpertiseId = fieldOfExpertiseId;
                var newObj = await _dBRepository.Add(obj);

                //notify hr responsible if is a leave
                if (newObj.Type == Constants.HOUR_TYPE_NON_WORKING)
                {
                    await timeAndLeaveServices.NotifyOnLeaveApply(newObj);
                }

                //sync to order overview
                if (newObj.State == Constants.HOUR_STATE_APPROVED)
                {
                    await orderOverviewServices.AdddOrUpdateFromHour(new List<Hour>() { newObj });
                    // if the hours are approved, sync it to tripletex!
                    await _syncForIntegrations.SyncTheApprovedHour(new List<Hour>() { newObj });
                } 
                else if (newObj.State == Constants.HOUR_STATE_NOT_APPROVED)
                {
                    if(!string.IsNullOrEmpty(newObj.Tripletex_Id))
                    {
                        // if the hour is not approved, delete it from tripletex!
                        await _syncForIntegrations.RemoveTheHourEntry(new List<Hour>() { newObj });
                    }

                    //check if hour entry was already added to orderoverview, if yes, then delete it
                    await deleteRespectiveOrderOverviewRecord(newObj);
                }

                result.Add(newObj);
            }

            return result;
        }


        [HttpPut]
        [Route("bulk_update")]
        public async Task<IEnumerable<Hour>> BulkUpdate(
           [FromServices] IDBRepository<Order> orderRepo,
           [FromServices] IDBRepository<OrderStatusList> _orderStatusRepository,
           [FromServices] IDBRepository<Order> _orderRepository,
           [FromServices] IOrderOverviewServices orderOverviewServices,
           BulkUpdate bulkUpdate)
        {
            List<Hour> result = new List<Hour>();
            var parameters = bulkUpdate.parameters;
            var ids = bulkUpdate.ids;
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if (parameters != null && parameters.Any() && ids != null && ids.Any())
            {

                var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();

                var userId = _authServices.GetUserId();
                var hoursToUpdate = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                var hasHourWOUser = hoursToUpdate.FirstOrDefault(x => x.User_Id == null || x.User_Id == 0);
                if (hasHourWOUser != null)
                {
                    throw new Exception("Failed: Hour entry can not be added without user.");
                }

                var lockedOrderStatus = await _orderStatusRepository.GetMultiple(x => x.IsLocked == true);
                var lockerOrderStatusIds = lockedOrderStatus.Select(x => x.Id).ToList();

                if (lockerOrderStatusIds != null && lockerOrderStatusIds.Any())
                {
                    var orderIdsFromHour = hoursToUpdate.Select(x => x.Order_Id).Distinct().ToList();
                    if (orderIdsFromHour != null && orderIdsFromHour.Any())
                    {
                        var lockedOrder = await _orderRepository.GetSingle(x => orderIdsFromHour.Contains(x.Id)
                                                                            && x.Status != null && x.Status > 0
                                                                            && lockerOrderStatusIds.Contains(x.Status ?? 0));
                        if (lockedOrder != null)
                        {
                            throw new Exception("Failed: Hours order status is locked");
                        }

                    }
                }

                var approvedHoursToSyncOnTripletex = new List<Hour>();
                var removeHoursFromTripletex = new List<Hour>();

                foreach (var obj in hoursToUpdate)
                {
                    obj.Updated_At = DateTime.Now;
                    obj.Updated_By = userId;
                    decimal? oldToInvoice = obj.To_Invoice;
                    string oldStaus = obj.State;


                    var newObj = await _dBRepository.Update(obj, parameters);

                    if (systemConfig != null && systemConfig.Auto_Deliver_Hours_Enabled == true)
                    {
                        newObj.State = Constants.HOUR_STATE_DELIVERED;
                    }

                    if (newObj.State == Constants.HOUR_STATE_DELIVERED && systemConfig != null && systemConfig.AutoApproveAndInvoiceHours_Enabled == true)
                    {
                        newObj.State = Constants.HOUR_STATE_APPROVED;
                        newObj.IsAddedToOverview = true;
                    }

                    if (oldToInvoice != newObj.To_Invoice)
                    {
                        newObj.InvoiceSetAt = DateTime.Now;
                        newObj.InvoiceSetBy = userId;
                        newObj.Updated_At = DateTime.Now;
                        newObj.Updated_By = userId;
                        if (newObj.AbsenceType_Id != null && newObj.AbsenceType_Id > 0)
                        {
                            newObj.To_Invoice = 0;
                        }
                        newObj = await _dBRepository.Update(newObj);
                    }

                    if (newObj.State == Constants.HOUR_STATE_APPROVED)
                    {
                        newObj.Salary_Hours_State = Constants.HOUR_STATE_APPROVED;
                        newObj.Salary_Approved_At = DateTime.Now;
                        newObj.Salary_Approved_By = userId;

                        newObj.Approved_At = DateTime.Now;
                        newObj.Approved_By = userId;
                        if (newObj.AbsenceType_Id != null && newObj.AbsenceType_Id > 0)
                        {
                            newObj.To_Invoice = 0;
                        }
                        newObj = await _dBRepository.Update(newObj);

                        
                        if (newObj.AbsenceType_Id != null && newObj.To_Invoice > 0)
                        {
                            newObj.To_Invoice = 0;
                        }
                        result.Add(newObj);
                        
                        approvedHoursToSyncOnTripletex.Add(newObj);
                    }
                    else if (newObj.State == Constants.HOUR_STATE_NOT_APPROVED)
                    {
                        if(!string.IsNullOrEmpty(newObj.Tripletex_Id))
                        {
                            removeHoursFromTripletex.Add(newObj);
                        }

                        //check if hour entry was already added to orderoverview, if yes, then delete it
                        await deleteRespectiveOrderOverviewRecord(newObj);
                    }
                }
                //sync to order overview
                await orderOverviewServices.AdddOrUpdateFromHour(result);

                // sync approved hours, to tripletex!
                await _syncForIntegrations.SyncTheApprovedHour(approvedHoursToSyncOnTripletex);
                await _syncForIntegrations.RemoveTheHourEntry(removeHoursFromTripletex);

                // sync approved hours in cordel
                if (enabledIntegrations.Contains(Integrations.CORDEL))
                {
                    var groupedByOrderHours = result.Where(x => x.Order_Id != null && x.Order_Id > 0).GroupBy(x => x.Order_Id);
                    foreach (var orderHours in groupedByOrderHours)
                    {
                        var approvedNotSyncedHoursExists = orderHours.ToList().Find(x => !string.IsNullOrEmpty(x.State) && x.State == Constants.HOUR_STATE_APPROVED && string.IsNullOrEmpty(x.Cordel_Id));
                        if (approvedNotSyncedHoursExists != null)
                        {
                            var orderObj = await orderRepo.GetById(approvedNotSyncedHoursExists.Order_Id ?? 0);
                            if (orderObj != null)
                            {
                                var cordelOrder = await _syncForIntegrations.On_OrderUpdate(orderObj);
                            }
                        }
                    }
                }
            }

            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                // RemoveAbsenceHours(obj);
                await _dBRepository.Delete(obj);
                //delete overview entry
                await deleteRespectiveOrderOverviewRecord(obj);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await _dBRepository.Delete(obj);
                    //delete overview entry
                    await deleteRespectiveOrderOverviewRecord(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task deleteRespectiveOrderOverviewRecord(Hour obj)
        {
            //delete overview entry
            var overviewObj = await _orderOverviewRepository.GetSingle(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR && x.Entry_Id == obj.Id);
            if (overviewObj != null)
            {
                if(overviewObj.Invoice_Id != null && overviewObj.Invoice_Id != 0)
                {
                    throw new Exception("Cannot perform the action! The respective orderline is invoiced!");
                }
                await _orderOverviewRepository.Delete(overviewObj);
            }
        }

        private async Task<Hour> getTotalWorkingHours_After_Holidays(Hour hour)
        {
            var _tmpStartDate = (DateTime)hour.Start_Date;
            var _tmpEndTime = (DateTime)hour.End_Date;
            decimal amountPerDay = 0;
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            var hourEnterStyle = systemConfig != null ? systemConfig.HourEnterStyle : 1;


            var totalDays = (hour.End_Date.Value.Date - hour.Start_Date.Value.Date).Days;
            int bussines_days = totalDays + 1;
            for (int i = 0; i <= totalDays; i++)
            {
                DayOfWeek day = _tmpStartDate.AddDays(i).DayOfWeek;
                if ((day == DayOfWeek.Saturday) || (day == DayOfWeek.Sunday))
                {
                    bussines_days--;
                }
            }

            if (hourEnterStyle == 1)
            {
                var s_date = string.Format("{0: dd-MMM-yyyy}", _tmpStartDate) + ' ' + string.Format("{0: HH:mm}", _tmpStartDate);
                var e_date = string.Format("{0: dd-MMM-yyyy}", _tmpStartDate) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                amountPerDay = (decimal)((Convert.ToDateTime(e_date) - Convert.ToDateTime(s_date)).TotalHours);
            }
            else
            {
                amountPerDay = hour.Amount ?? 0;
            }

            hour.Amount = amountPerDay * bussines_days;
            hour.Break_Hr = hour.Break_Hr * bussines_days;

            hour.To_Invoice = hour.Amount - hour.Break_Hr;

            return hour;
        }

        private async Task<decimal> getUserTotalWorkingHours(int order_id, int user_id)
        {
            decimal total = 0;
            var hours = await _dBRepository.GetMultiple(x => x.Order_Id == order_id && x.User_Id == user_id);

            foreach(Hour hour in hours)
            {
                total += (decimal) hour.Amount;
            }

            return total;
        }

    }
}
