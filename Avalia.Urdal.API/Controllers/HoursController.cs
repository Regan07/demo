using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.API.Services.Hours;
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
    public class HoursController : ControllerBase
    {
        private readonly IDBRepository<Hour> _dBRepository;
        private readonly IDBRepository<Holiday> _holidaysRepository;
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<AbsenceType> _absenceTypeRepo; 
        private readonly ICommonSettingService _commonSettingService;
        public HoursController(IDBRepository<Hour> commonManipulations,
             IDBProcedureRepository dBProcedureManipulations,
              IDBRepository<Holiday> holidaysRepository,
             IAuthServices authServices, IDBRepository<AbsenceType> absenceTypeRepo, ICommonSettingService commonSettingService)
        {
            _dBRepository = commonManipulations;
            _dBProcedureManipulations = dBProcedureManipulations;
            _authServices = authServices;
            _absenceTypeRepo = absenceTypeRepo;
            _holidaysRepository = holidaysRepository;
            _commonSettingService = commonSettingService;
        }

        [HttpGet]
        public ActionResult<List<Hour>> Get()
        {
            return _dBRepository.GetAll().OrderBy(x =>x.Start_Date).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Hour> Get(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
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
        [Route("get_filter_dates/{order_id}")]
        public ActionResult<HourStartEndDateFilter> GetFilterDates(
            [FromServices] IDBRepository<Order> ordersRepository,
            int order_id)
        {
            HourStartEndDateFilter result = new HourStartEndDateFilter();
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            result.Start_Date = startDate;
            result.End_Date = endDate;

            var orderObj = ordersRepository.GetSingle(x => x.Id == order_id);
            if(orderObj != null)
            {
                var hours = _dBRepository.GetMultiple(x => x.Order_Id == order_id && x.Start_Date != null);
                if(hours != null && hours.Count > 0)
                {
                    var firstLoggedDateObj = hours.OrderBy(x => x.Start_Date).FirstOrDefault();
                    if(orderObj.StartDate != null && orderObj.StartDate.Value.Date < firstLoggedDateObj.Start_Date.Value.Date)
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
        public ActionResult<List<HourDetailModel>> Filter([FromServices] IDBRepository<Order> ordersRepository,HoursFilter filter)
        {
            Context context = _authServices.GetContext();
            List<HourDetailModel> hours = new List<HourDetailModel>();
            var parameters = new DynamicParameters();
            parameters.Add("@type", filter.Type ?? string.Empty);
            parameters.Add("@state", filter.State ?? string.Empty);
            if (filter.IsTimerCall)
            {
                parameters.Add("@fromdate",   CommonHelper.GetSQLDateTime(DateTime.Now.AddDays(-180)));//take last 20 years if date is null
                parameters.Add("@tilldate",   CommonHelper.GetSQLDateTime(DateTime.Now.AddDays(180)));//add 1 year if date is null
            }
            else
            {
                parameters.Add("@fromdate", filter.Start != null ? CommonHelper.GetSQLDateTime((DateTime)filter.Start) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20)));//take last 20 years if date is null
                parameters.Add("@tilldate", filter.End != null ? CommonHelper.GetSQLDateTime((DateTime)filter.End.Value) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1)));//add 1 year if date is null
            }

            string orders = string.Empty;
            if (filter.Orders != null && filter.Orders.Count > 0)
            {
                orders = string.Join(',', filter.Orders);
            }
            parameters.Add("@orders", orders);

            string employees = string.Empty;
            if (filter.Users != null && filter.Users.Count > 0)
            {
                employees = string.Join(',', filter.Users);
            }
            parameters.Add("@employees", employees);

            //_authServices.GetUserId();
            hours = _dBProcedureManipulations.GetHoursWithFilters(parameters);
            //var _checkPM= ordersRepository.GetById()
            if (!_authServices.IsAdmin())
            {
                hours = hours.Where(x => x.User_Id == _authServices.GetUserId() || x.ProjectLead_Id == _authServices.GetUserId()).ToList();
            }
            //New Leave logic Start
            List<HourDetailModel> results = CheckHoursList(hours);
            //New Leave logic end
            return results;
        }

        [HttpPost]
        [Route("get_hours_per_month")]
        public ActionResult<decimal> GetHoursPerMonth(HoursFilter filter)
        {
            DateTime dateTime = DateTime.Now;
            if(filter.Start != null)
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
            return _dBProcedureManipulations.GetTotalHoursBetweenDates(parameters);
        }

        private   List<HourDetailModel> CheckHoursList(List<HourDetailModel> hours)
        {
            List<HourDetailModel> results = new List<HourDetailModel>();
          //  string startTime = "7:00";
          //  string endTime = "15:00";
            DateTime _tmpEndDate = DateTime.Now;
            DateTime _tmpEndTime = DateTime.Now;
            var settings = _commonSettingService.Get();
            foreach (var item in hours)
            {
                var Todays = (item.End_Date.Value.Date - item.Start_Date.Value.Date);
                int _days = Todays.Days;
                _tmpEndDate = (DateTime)item.Start_Date;
                _tmpEndTime = (DateTime)item.End_Date;
                if (item.AbsenceType_Id != null)
                {
                    if (_days > 0)
                    {
                        int bussines_days = _days + 1;
                        for (int i = 0; i <= _days; i++)
                        {
                            var st_Date = _tmpEndDate.AddDays(i);
                            DayOfWeek day = st_Date.DayOfWeek;
                            if ((day == DayOfWeek.Saturday) || (day == DayOfWeek.Sunday))
                            {
                                bussines_days--;
                            }

                        }
                        //TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime))
                        for (int i = 0; i <= _days; i++)
                        {
                            var st_Date = _tmpEndDate.AddDays(i);
                            DayOfWeek day = st_Date.DayOfWeek;
                            int workingDays = 1;
                            if ((day == DayOfWeek.Saturday) || (day == DayOfWeek.Sunday))
                            {
                                workingDays = 0;
                            }
                            if (workingDays > 0)
                            {
                                // 16-03-2022 10:00 17-03-2022 07:00
                                // 16-03-2022 15:00 17-03-2022 15:00
                                HourDetailModel newHour = new HourDetailModel();
                                newHour.Id = item.Id;
                                newHour.AbsenceTypeName = item.AbsenceTypeName;
                                newHour.AbsenceType_Id = item.AbsenceType_Id;
                                newHour.ApprovedByName = item.ApprovedByName;
                                newHour.Approved_At = item.Approved_At;

                                newHour.Comments = item.Comments;
                                newHour.CreatedBy = item.CreatedBy;
                                newHour.CreatedByInitial = item.CreatedByInitial;
                                newHour.Created_At = item.Created_At;
                                newHour.CustomerId = item.CustomerId;
                                newHour.CustomerName = item.CustomerName;
                                newHour.EmployeeName = item.EmployeeName;
                                newHour.Emp_Role = item.Emp_Role;
                                newHour.ExternalSystem_Id = item.ExternalSystem_Id;
                                newHour.InvoiceSetAt = item.InvoiceSetAt;
                                newHour.InvoiceSetBy = item.InvoiceSetBy;
                                newHour.InvoiceSetByInitial = item.InvoiceSetByInitial;
                                newHour.InvoiceSetByName = item.InvoiceSetByName;
                                newHour.Invoice_Id = item.Invoice_Id;
                                newHour.IsOvertime = item.IsOvertime;
                                newHour.Not_Approved_Comment = item.Not_Approved_Comment;
                                newHour.OrderAddress = item.OrderAddress;
                                newHour.OrderDescription = item.OrderDescription;
                                newHour.OrderName = item.OrderName;
                                newHour.OrderNumber = item.OrderNumber;
                                newHour.Order_Id = item.Order_Id;
                                newHour.Parent_Id = item.Parent_Id;
                                newHour.ProjectLead_Id = item.ProjectLead_Id;
                                newHour.Salary_Hours_State = item.Salary_Hours_State;
                                newHour.State = item.State;
                                newHour.To_Invoice = item.To_Invoice;
                                newHour.Type = item.Type;
                                newHour.UpdatedByInitial = item.UpdatedByInitial;
                                newHour.UpdatedByName = item.UpdatedByName;
                                newHour.Updated_At = item.Updated_At;
                                newHour.Updated_By = item.Updated_By;
                                newHour.User_Id = item.User_Id;
                                newHour.WorkTypeName = item.WorkTypeName;
                                newHour.WorkTypeNumber = item.WorkTypeNumber;
                                newHour.Work_Id = item.Work_Id;
                                newHour.Start_Date = item.Start_Date;
                                newHour.IsAddedToOverview = item.IsAddedToOverview;

                                newHour.End_Date = _tmpEndDate.AddDays(i);
                                var e_date = string.Format("{0: dd-MMM-yyyy}", newHour.End_Date) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                                if (i == 0)
                                {
                                    e_date = string.Format("{0: dd-MMM-yyyy}", newHour.End_Date) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                                }
                                else if (i == _days)
                                {
                                    e_date = string.Format("{0: dd-MMM-yyyy}", newHour.End_Date) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                                }
                                else
                                {
                                    e_date = string.Format("{0: dd-MMM-yyyy}", newHour.End_Date) + ' ' + settings.Company_Day_End_Time;
                                }
                                newHour.End_Date = Convert.ToDateTime(e_date);
                                if (i != 0)
                                {
                                    var s_date = string.Format("{0: dd-MMM-yyyy}", newHour.End_Date) + ' ' + settings.Company_Day_Start_Time;
                                    newHour.Start_Date = Convert.ToDateTime(s_date);
                                    //_tmpStratDate = (DateTime)item.End_Date;
                                }
                                var _lastCal = (newHour.End_Date.Value - newHour.Start_Date.Value);
                                newHour.Amount = (float?)_lastCal.TotalHours;
                                if (item.Break_Hr > 0.5)
                                {
                                    newHour.Break_Hr = (item.Break_Hr / (bussines_days));
                                }
                                else
                                {
                                    newHour.Break_Hr = item.Break_Hr;
                                }
                                //   newHour.Break_Hr = item.Break_Hr / _days;


                                results.Add(newHour);
                            }
                            //else
                            //{
                            //    //_tmpEndDate = (DateTime)item.Start_Date;
                            //    var ho = Todays.TotalHours;
                            //    results.Add(item);
                            //}

                        }
                    }
                    else
                    {
                        results.Add(item);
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
        public ActionResult<List<HourDetailModel>> Filte_Timer([FromServices] IDBRepository<Order> ordersRepository, HoursFilter filter)
        {
            Context context = _authServices.GetContext();
            List<HourDetailModel> hours = new List<HourDetailModel>();
            var parameters = new DynamicParameters();
            parameters.Add("@type", filter.Type ?? string.Empty);
            parameters.Add("@state", filter.State ?? string.Empty);
            if (filter.IsTimerCall)
            {
                parameters.Add("@fromdate", CommonHelper.GetSQLDateTime(DateTime.Now.AddDays(-180)));//take last 20 years if date is null
                parameters.Add("@tilldate", CommonHelper.GetSQLDateTime(DateTime.Now.AddDays(180)));//add 1 year if date is null
            }
            else
            {
                parameters.Add("@fromdate", filter.Start != null ? CommonHelper.GetSQLDateTime((DateTime)filter.Start) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20)));//take last 20 years if date is null
                parameters.Add("@tilldate", filter.End != null ? CommonHelper.GetSQLDateTime((DateTime)filter.End.Value) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1)));//add 1 year if date is null
            }
            string orders = string.Empty;
            if (filter.Orders != null && filter.Orders.Count > 0)
            {
                orders = string.Join(',', filter.Orders);
            }
            parameters.Add("@orders", orders);

            string employees = string.Empty;
            if (filter.Users != null && filter.Users.Count > 0)
            {
                employees = string.Join(',', filter.Users);
            }
            parameters.Add("@employees", employees);

            //_authServices.GetUserId();
            hours = _dBProcedureManipulations.GetHoursWithFilters(parameters);
         //   hours = hours.Where(x => x.State != "not_delivered").ToList();
            //var _checkPM= ordersRepository.GetById()
            if (!_authServices.IsAdmin())
            {
                hours = hours.Where(x => x.User_Id == _authServices.GetUserId() || x.ProjectLead_Id == _authServices.GetUserId()).ToList();
            }
            //New Leave logic Start
            List<HourDetailModel> results = CheckHoursList(hours);
            //New Leave logic end
            return results;
        }
        [HttpPost]
        [Route("export")]
        public ActionResult<string> Export([FromServices] IHoursService hoursService, HoursFilter filter)
        {
            return Path.GetFileName(hoursService.ExportHoursReportAsXlsx(filter));
        }

        [HttpGet]
        [Route("get_leaves_list")]
        public ActionResult<List<LeaveList>> GetLeavesList()
        {
            try
            {
                List<LeaveList> results = new List<LeaveList>();
                   var main_holidays = _holidaysRepository.GetMultiple(x=>x.Year>=DateTime.Now.Year && x.Year <= (DateTime.Now.Year-1));// .GetMultiple(x => x.Date >= filter.StartDate.Date && x.Date <= filter.TillDate.Date);
             
                var _LeaveList = _dBProcedureManipulations.GetLeaveList();
                foreach (var item in _LeaveList)
                {
                    var holidays = main_holidays.Where(x => x.Date >= item.Start_Date.Date && x.Date <= item.End_Date.Date);
                    DateTime[] govHolidays = main_holidays.Select(x => x.Date).ToArray();
                    int totalWorkingDays = CommonHelper.CountWorkingDays(item.Start_Date, item.End_Date, govHolidays.ToArray());
                    item.total_days = totalWorkingDays;
                    results.Add(item);
                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }
           
        }
        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Hour> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpGet]
        [Route("not_delivered_or_approved_hours_available/{order_id}")]
        public ActionResult<bool> FindIfHoursAvailable(int order_id)
        {
            var hours = _dBRepository.GetMultiple(x => x.Order_Id != null && x.Order_Id == order_id &&
                        x.Invoice_Id == null &&
                        (x.State == null || x.State == Constants.HOUR_STATE_NOT_DELIVERED ||
                        x.State == Constants.HOUR_STATE_DELIVERED));
            if(hours != null && hours.Count > 0)
            {
                return true;
            }
            return false;
        }

        [HttpGet]
        [Route("get_break_hours_of_the_day")]
        public ActionResult<float> GetBreakHours(int userId, DateTime date)
        {
            var _toatlWorrkingHours = _dBRepository.GetMultiple(x => x.User_Id == userId && x.Start_Date.Value.Date == date.Date);
            var _breakHours = _toatlWorrkingHours.Sum(x => x.Break_Hr);
            if(_breakHours == null)
            {
                _breakHours = 0;
            }
            return _breakHours;
        }

        [HttpPost]
        public ActionResult<Hour> Post(
            [FromServices]IOrderOverviewServices orderOverviewServices,
            Hour obj)
        {
            var userId = _authServices.GetUserId();
            obj.Created_At = DateTime.Now;
            obj.Updated_At = obj.Created_At;
            obj.Updated_By = _authServices.GetUserId();
            obj.CreatedBy = obj.Updated_By;
            if (obj.Break_Hr == null)
            {
                obj.Break_Hr = 0;
            }
            if (obj.Amount == 0)
            {
                var calculateHours = (Convert.ToDateTime(obj.End_Date) - Convert.ToDateTime(obj.Start_Date));
                obj.Amount = (float)calculateHours.TotalHours;
                if (obj.Work_Id > 0)
                {
                    if (obj.Work_Id > 0)
                    {
                        obj.To_Invoice = obj.Amount;
                    }
                }
            }
            if (obj.AbsenceType_Id != null)
            {
                if (obj.AbsenceType_Id > 0)
                {
                    obj.To_Invoice = 0;
                }

            }
            if (obj.User_Id == null || obj.User_Id == 0)
            {
                throw new Exception("Hour entry can not be added without user.");
            }
            if (obj.To_Invoice != null && obj.To_Invoice != 0)
            {
                obj.InvoiceSetBy = userId;
                obj.InvoiceSetAt = DateTime.Now;
            }
            //getTotalWorkingHours_After_Holidays
            if (obj.AbsenceType_Id != null)
            {
                obj = getTotalWorkingHours_After_Holidays(obj);
            }
            var newObj = _dBRepository.Add(obj);

            //checkBreakTime
            //newObj= checkBreakTime(newObj);
            //sync to order overview
            if (newObj.State == Constants.HOUR_STATE_APPROVED)
            {
                orderOverviewServices.AdddOrUpdateFromHour(new List<Hour>() { newObj });
            }

            return newObj;
           /* if (obj.Type == Constants.HOUR_TYPE_WORKING)
            {
                
            }
            else if (obj.Type == Constants.HOUR_TYPE_NON_WORKING)
            {
                return AddAbsenceHours(obj);
            }
            return null;*/
        }

        [HttpPut("{id}")]
        public ActionResult<Hour> Put(
            [FromServices]IOrderOverviewServices orderOverviewServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var userId = _authServices.GetUserId();
                float? oldToInvoice = obj.To_Invoice;
               
                var newObj = _dBRepository.Update(obj, parameters);
                if (newObj.Break_Hr == null)
                {
                    newObj.Break_Hr = 0;
                }
                newObj.Updated_At = DateTime.Now;
                newObj.Updated_By = _authServices.GetUserId();
                if (newObj.User_Id == null || newObj.User_Id == 0)
                {
                    throw new Exception("Hour entry can not be added without user.");
                }

                if (oldToInvoice != newObj.To_Invoice)
                {
                    newObj.InvoiceSetAt = DateTime.Now;
                    newObj.InvoiceSetBy = userId;
                }
                if (newObj.Amount == 0)
                {
                    var calculateHours = (Convert.ToDateTime(newObj.End_Date) - Convert.ToDateTime(newObj.Start_Date));
                    newObj.Amount = (float)calculateHours.TotalHours;
                    if (newObj.Work_Id!=null)
                    {
                        if (newObj.Work_Id > 0)
                        {
                            newObj.To_Invoice = newObj.Amount;
                        }
                        
                    }
                }
                if (newObj.AbsenceType_Id != null)
                {
                    if (newObj.AbsenceType_Id > 0)
                    {
                        newObj.To_Invoice = 0;
                    }

                }
                if (obj.AbsenceType_Id !=null)
                {
                    newObj = getTotalWorkingHours_After_Holidays(newObj);
                }

                newObj = _dBRepository.Update(newObj);

                //checkBreakTime
                //newObj= checkBreakTime(newObj);
                //sync to order overview
                if (newObj.State == Constants.HOUR_STATE_APPROVED)
                {
                    orderOverviewServices.AdddOrUpdateFromHour(new List<Hour>() { newObj });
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
        public ActionResult<ResultBase> CheckRecord(
          Hour obj)
        {
           Hour existingRecord = new Hour();
            var userId = obj.User_Id;
            DateTime startDate = (DateTime)obj.Start_Date;
            DateTime endDate = (DateTime)obj.End_Date;
            List<Hour> oldHours = new List<Hour>();
            if (obj.AbsenceType_Id != null && obj.AbsenceType_Id != 0)
            {
                
                oldHours = _dBRepository.GetMultiple(x => x.User_Id == userId && x.Start_Date.Value.Date.Year >= startDate.Date.Year && x.Start_Date.Value.Date.Month >= startDate.Date.AddMonths(-1).Month);
                if (oldHours == null)
                {
                    var Todays = (obj.End_Date.Value.Date - obj.Start_Date.Value.Date);
                    int _days = Todays.Days;
                    if (_days == 0)
                    {
                        if ((obj.Amount) > 8)
                        {
                            return new ResultBase { status = false, errorCode = 2, errorMessage = obj.Start_Date.ToString() };
                        }
                    }
                }

                    DateTime _tmpStartDate = DateTime.Now;
                    DateTime _tmpEndTime = DateTime.Now;
                    foreach (var item in oldHours)
                    {
                        var Todays = (item.End_Date.Value.Date - item.Start_Date.Value.Date);
                        int _days = Todays.Days;
                        _tmpStartDate = (DateTime)item.Start_Date;
                            if (_days == 0)//if start and end date is same
                            {
                                _days = 1;
                            }
                            if (_days > 0)
                            {
                                for (int i = 1; i <= _days; i++)
                                {
                                    if (_tmpStartDate.Date == startDate.Date)
                                    {
                                var worrkingHours = oldHours.Where(x=> x.Start_Date.Value.Date == startDate.Date).Sum(x => x.Amount);
                                if (worrkingHours == 0)
                                {
                                    worrkingHours = item.Amount;
                                }
                                if (worrkingHours >= 8){// can't post break for same date
                                            return new ResultBase { status = false, errorCode = 1,errorMessage= _tmpStartDate.ToString() };
                                        }
                                        if (  (worrkingHours + obj.Amount) > 8)// can't post 8+ hours break for same date
                                        {
                                         return new ResultBase { status = false, errorCode =2, errorMessage = _tmpStartDate.ToString() };
                                        }
                                        else
                                        {
                                         return new ResultBase { status = true, errorCode = 0 };
                                         }
                                       //0
                                        
                                    }
                           
                     _tmpStartDate = _tmpStartDate.AddDays(1);
                                }
                  
                            }
                    }
            }
            else
            {
                oldHours = _dBRepository.GetMultiple(x => x.User_Id == userId && x.Start_Date.Value.Date == startDate.Date && x.End_Date.Value.Date == endDate.Date);
                existingRecord = oldHours.Where(x => x.Work_Id == obj.Work_Id && x.Order_Id==obj.Order_Id).FirstOrDefault();
                if (existingRecord!=null)
                {//var e_date = string.Format("{0: dd-MMM-yyyy}", st_Date) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                    if(existingRecord.Start_Date==obj.Start_Date && existingRecord.End_Date == obj.End_Date)
                    {
                        return new ResultBase { status = false, errorCode = 3, errorMessage = Newtonsoft.Json.JsonConvert.SerializeObject(existingRecord) };
                    }
                    else
                    {
                        return new ResultBase { status = true, errorCode = 0 };
                    }
                }
                else
                {
                    return new ResultBase { status = true, errorCode = 0 };
                }
            }
            return new ResultBase { status = true, errorCode = 0 };

        }
        [HttpPut]
        [Route("bulk_update")]
        public ActionResult<List<Hour>> BulkUpdate(
           [FromServices]IOrderOverviewServices orderOverviewServices,
           BulkUpdate bulkUpdate)
        {
            List<Hour> result = new List<Hour>();
            var parameters = bulkUpdate.parameters;
            var ids = bulkUpdate.ids;
            if (parameters != null && parameters.Count > 0 && ids != null && ids.Count > 0)
            {
                var userId = _authServices.GetUserId();
                var objs = _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    if (obj.User_Id == null || obj.User_Id == 0)
                    {
                        throw new Exception("Hour entry can not be added without user.");
                    }
                }
                foreach (var obj in objs)
                {
                    obj.Updated_At = DateTime.Now;
                    obj.Updated_By = userId;
                    float? oldToInvoice = obj.To_Invoice;
                    var newObj = _dBRepository.Update(obj, parameters);

                    if (oldToInvoice != newObj.To_Invoice)
                    {
                        newObj.InvoiceSetAt = DateTime.Now;
                        newObj.InvoiceSetBy = userId;
                        newObj.Updated_At = DateTime.Now;
                        newObj.Updated_By = userId;
                        if (newObj.AbsenceType_Id != null)
                        {
                            if (newObj.AbsenceType_Id > 0)
                            {
                                newObj.To_Invoice = 0;
                            }

                        }
                        newObj = _dBRepository.Update(newObj);
                    }
                
                    if (newObj.State == "approved")
                    {
                        newObj.Salary_Hours_State = "approved";
                        newObj.Salary_Approved_At = DateTime.Now;
                        newObj.Salary_Approved_By = userId;

                        newObj.Approved_At = DateTime.Now;
                        newObj.Approved_By = userId;
                        if (newObj.AbsenceType_Id != null)
                        {
                            if (newObj.AbsenceType_Id > 0)
                            {
                                newObj.To_Invoice = 0;
                            }

                        }
                        newObj = _dBRepository.Update(newObj);
                    }

                    if (newObj.AbsenceType_Id != null && newObj.To_Invoice!=0)
                    {
                        if (newObj.AbsenceType_Id != null)
                        {
                            if (newObj.AbsenceType_Id > 0)
                            {
                                newObj.To_Invoice = 0;
                            }

                        }
                    }
                    result.Add(newObj);
                }
            }

            //sync to order overview
            Task.Run(() => orderOverviewServices.AdddOrUpdateFromHour(result));

            return result;
        }

        //[HttpPut]
        //[Route("bulk_update_salary_hours")]
        //public ActionResult<List<Hour>> BulkUpdate_Salary_Hours(
        //  [FromServices] IOrderOverviewServices orderOverviewServices,
        //  BulkUpdate bulkUpdate)
        //{
        //    List<Hour> result = new List<Hour>();
        //    var parameters = bulkUpdate.parameters;
        //    var ids = bulkUpdate.ids;
        //    if (parameters != null && parameters.Count > 0 && ids != null && ids.Count > 0)
        //    {
        //        var userId = _authServices.GetUserId();
        //        var objs = _dBRepository.GetMultiple(x => ids.Contains(x.Id));
        //        foreach (var obj in objs)
        //        {
        //            if (obj.User_Id == null || obj.User_Id == 0)
        //            {
        //                throw new Exception("Hour entry can not be added without user.");
        //            }
        //        }
        //        foreach (var obj in objs)
        //        {
        //            obj.Updated_At = DateTime.Now;
        //            obj.Updated_By = userId;
        //            float? oldToInvoice = obj.To_Invoice;
        //            var newObj = _dBRepository.Update(obj, parameters);

        //            newObj.Updated_At = DateTime.Now;
        //            newObj.Updated_By = userId;
        //            newObj.Salary_Hours_State = newObj.Salary_Hours_State;
        //            if (newObj.Salary_Hours_State == "approved")
        //            {
        //                newObj.Salary_Approved_At = DateTime.Now;
        //                newObj.Salary_Approved_By = userId;
        //                newObj = _dBRepository.Update(newObj);
        //            }
        //            newObj = _dBRepository.Update(newObj);
        //            result.Add(newObj);
        //        }
        //    }

        //    return result;
        //}

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(
            [FromServices]IDBRepository<OrderOverview> orderOverviewRepository,
            int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                // RemoveAbsenceHours(obj);
                _dBRepository.Delete(obj);
                //delete overview entry
                var overviewObj = orderOverviewRepository.GetSingle(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR && x.Entry_Id == obj.Id);
                if(overviewObj != null)
                {
                    orderOverviewRepository.Delete(overviewObj);
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(
            [FromServices]IDBRepository<OrderOverview> orderOverviewRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    _dBRepository.Delete(obj);
                    //delete overview entry
                    var overviewObj = orderOverviewRepository.GetSingle(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR && x.Entry_Id == obj.Id);
                    if (overviewObj != null)
                    {
                        orderOverviewRepository.Delete(overviewObj);
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }
        //private Hour checkBreakTime(Hour hour)
        //{
        //    DateTime workDate = (DateTime)hour.Start_Date;
        //   // var _braerInfo = _absenceTypeRepo.GetMultiple(x => x.Type == -1).FirstOrDefault();//-1 mean it is break

        //    var _toatlWorrkingHours = _dBRepository.GetMultiple(x => x.User_Id == hour.User_Id && x.Start_Date.Value.Date == workDate.Date );
        //    var _worrkingHours = _toatlWorrkingHours.Sum(x=>x.Amount);
        //    var _breakHours =  _toatlWorrkingHours.Sum(x => x.Break_Hr);// _toatlWorrkingHours.Where(c=>c.AbsenceType_Id== _braerInfo.Id).Sum(x => x.Break_Hr);
        //    float _breakTime = (float)0.50;
        //    if (_breakHours == null)
        //    {
        //        _breakHours = 0;
        //    }
        //    if (_breakHours ==0)
        //    {
        //        if (_worrkingHours >= 4)
        //        {
        //            var _maxHour= _toatlWorrkingHours.OrderByDescending(x => x.Amount).FirstOrDefault();
        //            // _maxHour.Amount = ((float?)(_maxHour.Amount - _breakTime));
        //            if (_maxHour.To_Invoice != null)
        //            {
        //                if (_maxHour.To_Invoice != 0)
        //                {
        //                    _maxHour.To_Invoice = ((float?)(_maxHour.Amount - _breakTime));
        //                }
        //            }

        //            double _break_days = (double)(_worrkingHours / 8);
        //            double _days = 0;
        //            double frac = _break_days % 1;
        //            _days = Math.Truncate(_break_days);
        //            if (frac >= 0.4)
        //            {
                        
        //                _days = _days + 1;
        //            }
        //            _breakTime =  ((float)(_breakTime * _days));

        //            _maxHour.Break_Hr = _breakTime;

        //            hour= _dBRepository.Update(_maxHour);
                   
        //        }

        //    }
        //    return hour;
        //}

        private Hour getTotalWorkingHours_After_Holidays(Hour hour)
        {
            if (hour.AbsenceType_Id == 0)
            {
                return hour;
            }
                var settings = _commonSettingService.Get();
            
                var main_holidays = _holidaysRepository.GetMultiple(x => x.Year >= DateTime.Now.Year && x.Year <= (DateTime.Now.Year - 1));// .GetMultiple(x => x.Date >= filter.StartDate.Date && x.Date <= filter.TillDate.Date);
                var holidays = main_holidays.Where(x => x.Date >= hour.Start_Date.Value.Date && x.Date <= hour.End_Date.Value.Date);
                DateTime[] govHolidays = main_holidays.Select(x => x.Date).ToArray();
                //int totalWorkingDays = CommonHelper.CountWorkingDays(hour.Start_Date.Value.Date, hour.Start_Date.Value.Date, govHolidays.ToArray());
                int _totalAppliedDays = (int)(hour.End_Date.Value.Date - hour.Start_Date.Value.Date).Days+1;

                var _tmpStartDate = (DateTime)hour.Start_Date;
                var _tmpEndTime = (DateTime)hour.End_Date;
                var Todays = (hour.End_Date.Value.Date - hour.Start_Date.Value.Date);
                int _days = Todays.Days;
                float hour_Amount =0 ;
                for (int i = 0; i <= _days; i++)
                {
                    var st_Date = _tmpStartDate.AddDays(i);
                    int totalWorkingDays = CommonHelper.CountWorkingDays(st_Date.Date, st_Date.Date, govHolidays.ToArray());
                    DayOfWeek day = st_Date.DayOfWeek;
                if ((day == DayOfWeek.Saturday) || (day == DayOfWeek.Sunday))
                {
                    totalWorkingDays = 0;
                }
                if (totalWorkingDays > 0)
                    {
                        var e_date = string.Format("{0: dd-MMM-yyyy}", st_Date) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                        if (i == 0)
                        {
                            e_date = string.Format("{0: dd-MMM-yyyy}", st_Date) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                        }
                        else if (i == _days)
                        {
                            e_date = string.Format("{0: dd-MMM-yyyy}", st_Date) + ' ' + string.Format("{0: HH:mm}", _tmpEndTime);
                        }
                        else
                        {
                            e_date = string.Format("{0: dd-MMM-yyyy}", st_Date) + ' ' + settings.Company_Day_End_Time;
                        }
                        //hour.End_Date = Convert.ToDateTime(e_date);
                        if (i != 0)
                        {
                            var s_date = string.Format("{0: dd-MMM-yyyy}", hour.End_Date) + ' ' + settings.Company_Day_Start_Time;
                            //hour.Start_Date = Convert.ToDateTime(s_date);
                        }
                        var _lastCal = (Convert.ToDateTime(e_date) - Convert.ToDateTime(st_Date));
                        hour_Amount += (float)_lastCal.TotalHours;
                    }
                    else
                    {
                        hour_Amount += 0;
                    }
                
                hour.Amount = hour_Amount;


            }
            return hour;
           // item.total_days = totalWorkingDays;
        }
        private Hour AddAbsenceHours(Hour hour)
        {
            if(hour.Start_Date != null && hour.End_Date != null)
            {
                DateTime start = (DateTime) hour.Start_Date;
                DateTime end = (DateTime) hour.End_Date;
                hour.End_Date = start;
                var parentObj = _dBRepository.Add(hour);
                
                if ((end - start).TotalDays > 0)
                {
                    List<DateTime> listOfDays = CommonHelper.GetAllBetweenDates(start, end);
                    foreach (var day in listOfDays)
                    {
                        Hour newHours = CommonHelper.Clone(hour);
                        newHours.Parent_Id = parentObj.Id;
                        newHours.Id = 0;
                        newHours.Start_Date = day;
                        newHours.End_Date = day;
                        _dBRepository.Add(newHours);
                    }
                }
                return parentObj;
            }
            
            return null;
        }

        /*private bool UpdateAbsenceHours(Hour hour, Dictionary<string, object> parameters)
        {
            if (hour != null)
            {
                var getStartDate = DateTime.Parse(parameters["start_date"].ToString(), CultureInfo.InvariantCulture);
                var getEndDate = DateTime.Parse(parameters["end_date"].ToString(), CultureInfo.InvariantCulture);
                if (hour.Start_Date == getStartDate)
                // var getAllAbsenceHours = _dBRepository.GetMultiple(x => x.Type == Constants.HOUR_TYPE_NON_WORKING).ToList();
                if (hour.Start_Date != hour.End_Date)
                {

                }
            }
            return true;
        }*/

        private bool RemoveAbsenceHours(Hour hour)
        {
            if (hour != null)
            {
                var getAllAbsenceHours = _dBRepository.GetMultiple(x => x.Type == Constants.HOUR_TYPE_NON_WORKING).ToList();
                if (hour.Parent_Id == null)
                {
                    var getAllHours = getAllAbsenceHours.FindAll(x => x.Parent_Id == hour.Id).ToList();
                    foreach (var getHour in getAllHours)
                    {
                        _dBRepository.Delete(getHour);
                    }
                }
                else if (hour.Parent_Id != null)
                {
                    var getAllHours = getAllAbsenceHours.FindAll(x => x.Parent_Id == hour.Parent_Id).ToList();
                    var getParentObj = getAllAbsenceHours.Find(x => x.Id == hour.Parent_Id);
                    if (getParentObj != null) _dBRepository.Delete(getParentObj);
                    foreach (var getHour in getAllHours)
                    {
                        _dBRepository.Delete(getHour);
                    }
                }
            }
            return true;
        }
    }
}
