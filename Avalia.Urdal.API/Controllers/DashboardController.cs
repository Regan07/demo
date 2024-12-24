using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.DashbaordCalender;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.DashbaordCalender;
using Avalia.Urdal.DTO.Projections;
using Dapper;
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
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardServices _dashboardServices;
        private readonly IAuthServices _authServices;
        private readonly IDashbaordCalenderService _dashbaordCalenderService;
        private readonly IBudgetServices _budgetService;
        public DashboardController(IDashboardServices dashboardServices,
            IAuthServices authServices, IDashbaordCalenderService dashbaordCalenderService,
            IBudgetServices budgetService)
        {
            _dashboardServices = dashboardServices;
            _authServices = authServices;
            _dashbaordCalenderService = dashbaordCalenderService;
            _budgetService = budgetService;
        }


        [HttpGet]
        [Route("get_widgets")]
        public async Task<ActionResult<List<DashboardWidgetViewModel>>> GetDashboardWidgets(bool fromPwa = false)
        {
            return await _dashboardServices.GetDashboardWidgets(fromPwa);
        }

        [HttpGet]
        [Route("get_widgets_data")]
        public async Task<ActionResult<DashboardWidetResult>> GetDashboardWidgetsData(bool fromPwa = false)
        {
            return await _dashboardServices.GetDashboardData(fromPwa);
        }

        [HttpGet]
        [Route("get_dashboard_resultsets")]
        public async Task<ActionResult<DashboardWrapper>> GetDashboard()
        {
            return await _dashboardServices.GetDashboard();
        }

        [HttpGet]
        [Route("get_dashboard_topcustomers")]
        public async Task<ActionResult<DashboardTopCustomer>> GetDashboardForTopCustomers()
        {
            return await _dashboardServices.GetDashboardForTopCustomers();
        }

        [HttpGet]
        [Route("get_dashboard_store_vs_web")]
        public async Task<ActionResult<DashboardStoreVsWeb>> GetDashboardForStoreVsWeb()
        {
            return await _dashboardServices.GetDashboardForStoreVsWeb();
        }

        [HttpGet]
        [Route("get_dashboard_turnover_report_current_month")]
        public async Task<ActionResult<List<TurnOverReportPerYearForDashboard>>> GetDashboardForTurnOverReportForCurrentMonth()
        {
            return await _dashboardServices.GetDashboardForTurnOverReportForCurrentMonth();
        }

        [HttpPost]
        [Route("get_orders")]
        public async Task<ActionResult<BarChart>> GetOrders(DashboardOrderFilter filter)
        {
            return await _dashboardServices.GetOrderData(filter);
        }

        [HttpGet]
        [Route("search_equipment_by_barcode/{barcode}")]
        public async Task<ActionResult<EquipmentSearchResult>> SearchEquipmentByBarCode(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            string barcode)
        {
            EquipmentSearchResult equipmentSearchResult = new EquipmentSearchResult();
            barcode = barcode.ToLower();
            var equipmentObj = await equipmentRepository.GetSingle(x => (x.Barcode != null && x.Barcode.ToLower().Contains(barcode)) || (x.Serial_Number != null && x.Serial_Number.ToLower().Contains(barcode)));
            if (equipmentObj != null)
            {
                HomePageSearchResult searchResult = new HomePageSearchResult();
                searchResult.Module = 2;//Equipment
                searchResult.Id = equipmentObj.Id;
                searchResult.Daily_Checklist_Id = equipmentObj.Daily_Checklist_Id;

                equipmentSearchResult.SearchResult = searchResult;
                // CanCreateDailyChecklist
                if (equipmentObj != null && equipmentObj.Daily_Checklist_Id != null && equipmentObj.Daily_Checklist_Id != 0)
                {
                    var userId = _authServices.GetUserId();
                    var userDailyChecklist = await equipmentChecklistRepository.GetSingle(x => x.Equipment_Id == equipmentObj.Id && x.Checklist_Template_Id == equipmentObj.Daily_Checklist_Id && x.Created_By == userId);
                    if (userDailyChecklist == null) equipmentSearchResult.CanCreateDailyChecklist = true;
                }
            }
            return equipmentSearchResult;
        }

        [HttpGet]
        [Route("search_internal_equipment_by_barcode/{barcode}")]
        public async Task<ActionResult<EquipmentSearchResult>> SearchInternalEquipmentByBarCode(
            [FromServices] IDBRepository<InternalEquipment> equipmentRepository,
            [FromServices] IDBRepository<InternalEquipmentChecklist> equipmentChecklistRepository,
            string barcode)
        {
            EquipmentSearchResult equipmentSearchResult = new EquipmentSearchResult();
            barcode = barcode.ToLower();
            var equipmentObj = await equipmentRepository.GetSingle(x => (x.Barcode != null && x.Barcode.ToLower().Contains(barcode)) || (x.Serial_Number != null && x.Serial_Number.ToLower().Contains(barcode)));
            if (equipmentObj != null)
            {
                HomePageSearchResult searchResult = new HomePageSearchResult();
                //searchResult.Module = 2;//Equipment
                searchResult.Id = equipmentObj.Id;
                equipmentSearchResult.SearchResult = searchResult;
                /*searchResult.Daily_Checklist_Id = equipmentObj.Daily_Checklist_Id;

                // CanCreateDailyChecklist
                if (equipmentObj != null && equipmentObj.Daily_Checklist_Id != null && equipmentObj.Daily_Checklist_Id != 0)
                {
                    var userId = _authServices.GetUserId();
                    var userDailyChecklist = await equipmentChecklistRepository.GetSingle(x => x.Equipment_Id == equipmentObj.Id && x.Checklist_Template_Id == equipmentObj.Daily_Checklist_Id && x.Created_By == userId);
                    if (userDailyChecklist == null) equipmentSearchResult.CanCreateDailyChecklist = true;
                }*/
            }
            return equipmentSearchResult;
        }

        //[HttpGet]
        //[Route("homepage_search")]
        //public async Task<ActionResult<HomePageSearchResult>> SearchOnHomePage(
        //    [FromServices] IDBProcedureRepository dBProcedureRepository,
        //    [FromServices] IDBRepository<Equipment> equipmentRepository,
        //    string search_term)
        //{
        //    HomePageSearchResult searchResult = new HomePageSearchResult();

        //    //get orders
        //    {

        //        int sortOrder = 0;//0 - ASC , 1 - DESC

        //        int length = 5;

        //        if (search_term == null)
        //        {
        //            search_term = string.Empty;
        //        }

        //        DynamicParameters parameters = new DynamicParameters();
        //        parameters.Add("@customerid", 0);
        //        parameters.Add("@responsibleid", "");
        //        parameters.Add("@projectleadids", "");
        //        parameters.Add("@typeIds", "");
        //        parameters.Add("@search", search_term);

        //        int offset = 0;

        //        parameters.Add("@offset", offset);
        //        parameters.Add("@limit", length);

        //        parameters.Add("@sortcolumn", "id");
        //        parameters.Add("@order", sortOrder);
        //        string status = string.Empty;

        //        parameters.Add("@status", status);
        //        parameters.Add("@zipfrom", 0);
        //        parameters.Add("@zipto", 0);
        //        var items = new List<OrderPaginationModel>();

        //        parameters.Add("@fromdate", "1950-01-01 00:00:00");
        //        parameters.Add("@tilldate", "9999-01-01 00:00:00");

        //        parameters.Add("@orderlistType", "all");
        //        parameters.Add("@canSeeOthersOrder", 1);
        //        parameters.Add("@canSeeUnAssigned", 1);

        //        var itemsEnumList = await dBProcedureRepository.PaginateOrders(parameters);
        //        items = itemsEnumList.ToList();

        //        if (items != null && items.Count > 0)
        //        {
        //            searchResult.Module = 1;//Order
        //            searchResult.Id = items.FirstOrDefault().Id;
        //            return searchResult;
        //        }
        //    }

        //    //get equipments
        //    {
        //        search_term = search_term.ToLower();
        //        var equipments = await equipmentRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModel>(x => (x.Barcode != null && x.Barcode.ToLower().Contains(search_term))
        //                                                            || (x.Number != null && x.Number.ToLower().Contains(search_term))
        //                                                            || (x.Serial_Number != null && x.Serial_Number.ToLower().Contains(search_term))
        //                                                        );
        //        if (equipments != null && equipments.Count() > 0)
        //        {
        //            searchResult.Module = 2;//Equipment
        //            searchResult.Id = equipments.FirstOrDefault().Id;
        //            return searchResult;
        //        }
        //    }

        //    return searchResult;
        //}

        [HttpGet]
        [Route("get_project_resources_events")]
        public async Task<ActionResult<ProjectResourceCalendar>> ProjectResourceCalendarEvents(string startDate, string endDate)
        {
            return await _dashbaordCalenderService.ProjectResourceCalendarEvents(startDate, endDate);
        }
        [HttpGet]
        [Route("get_project_resources_events_by_user")]
        public async Task<ActionResult<ProjectResourceCalendar>> ProjectResourceCalendarEventsByUser(string startDate, string endDate)
        {
            return await _dashbaordCalenderService.ProjectResourceCalendarEventsByUser(startDate, endDate);
        }

        [HttpPost]
        [Route("get_order_dashboard_result")]
        public async Task<IEnumerable<OrderDashboardResult>> GetOrderDashboardResult(
            [FromServices] IOrderDashboardServices orderDashboardServices, OrderDashboardRequest model)
        {
            var result = await orderDashboardServices.GetOrderDashboardData(model);
            return result;
        }

        [HttpPost]
        [Route("get_pckasse_dashboard_result")]
        public async Task<PcKasseDashboard> GetPcKasseDashboardResult(PcKasseFilterModel pcKasseFilterModel)
        {
            var result = await _dashboardServices.GetPcKasseDashboardAsync(pcKasseFilterModel);
            return result;
        }

        [HttpPost]
        [Route("get_order_dashboard_widget_chart_data")]
        public async Task<ActionResult<OrderDashboardWidgetChartResult>> GetOrderDashboardWidgetData(
            [FromServices] IOrderDashboardServices orderDashboardServices, OrderDashboardRequest model)
        {
            return await orderDashboardServices.GetOrderWidgetChartResult(model);
        }

        [HttpPost]
        [Route("get_sensor_chart_data_per_day")]
        public async Task<ActionResult<SensorTemperatureAndBatterChartResultPerDay>> GetSensorChartDataPerDay(
            [FromServices] ISensorDashboardServices sensorDashboardServices,
            SensorDashboardFilter filter
            )
        {
            return await sensorDashboardServices.GetSensorTemparatureAndBatteryChartPerDay(filter);
        }

        [HttpPost]
        [Route("get_sensor_chart_data_per_day_and_per_equipment")]
        public async Task<ActionResult<LineChart>> GetSensorChartDataPerDayAndPerEquipment(
            [FromServices] ISensorDashboardServices sensorDashboardServices,
            SensorDashboardFilter filter
            )
        {
            return await sensorDashboardServices.GetSensorTemparatureAndBatteryChartPerDayAndPerEquipment(filter);
        }

        [HttpPost]
        [Route("get_sensor_chart_data_for_highest_readings")]
        public async Task<ActionResult<SensorTemperatureAndBatterChartResultPerDay>> GetSensorChartDataForHighestReadings(
            [FromServices] ISensorDashboardServices sensorDashboardServices,
            SensorDashboardFilter filter
            )
        {
            return await sensorDashboardServices.GetHighestTemperatureAndBatterOfTheDay(filter);
        }

        [HttpPost]
        [Route("get_sensor_chart_data_for_lowest_readings")]
        public async Task<ActionResult<SensorTemperatureAndBatterChartResultPerDay>> GetSensorChartDataForLowestReadings(
            [FromServices] ISensorDashboardServices sensorDashboardServices,
            SensorDashboardFilter filter
            )
        {
            return await sensorDashboardServices.GetLowestTemperatureAndBatterOfTheDay(filter);
        }

        [HttpPost]
        [Route("get_projects_budget_dashboard_overview")]
        public async Task<ActionResult<BudgetViewModel>> GetProjectsBudgetDashboardOverview(int year)
        {
            if (year == 0) year = DateTime.Now.Year;
            return await _budgetService.GetProjectsBudgetDashboardOverview(year);
        }
    }
}