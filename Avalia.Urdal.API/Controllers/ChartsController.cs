using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Charts;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Charts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SharePoint.Client;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]

    public class ChartsController : ControllerBase
    {
        private readonly IOrderChartsService _orderChartsService;
        private readonly IAuthServices _authServices;
        public ChartsController(IOrderChartsService orderChartsService,
                                IAuthServices authServices)
        {
            _authServices = authServices;
            _orderChartsService = orderChartsService;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("get_project_CostVsEarning_chart_data")]
        public ActionResult<Base_ChartJsonData> GetOrdersCostVsEarningChart(int order_id, string type = "monthly")
        {
            if (string.IsNullOrEmpty(type)) type = "monthly";

            var language = _authServices.GetSystemLang();

            return _orderChartsService.GetOrdersCostVsEarningChart(order_id, language, type == "monthly");
        }
        [HttpGet]
        [Route("get_sale_performance_chart_data")]
        public ActionResult<Base_ChartJsonData> GetSalePerformanceChartData()
        {
            var language = _authServices.GetSystemLang();

            return _orderChartsService.GetSalePerformanceChartData(language);
        }

        [HttpGet]
        [Route("get_top_products_sale_chart_data")]
        public ActionResult<Base_DonutChartJsonData> GetTopProductsSaleChartData()
        {
            return _orderChartsService.GetTopProductsSaleChartData();
        }

        [HttpPost]
        [Route("get_lead_seller_admin_chart_data")]
        public async Task<ActionResult<Base_ChartJsonData>> GetLeadsChartReport(
            [FromServices] IDashboardServices dashboardServices,
            UserFilter filter) // Grouped by User, Status
        {
            return await dashboardServices.GetLeadsChartDataForUserAndAdmin(filter);
        }

        [HttpPost]
        [Route("get_leads_chart_data")]
        public async Task<ActionResult<List<RecordsByStatus>>> GetLeadsChartData(
            [FromServices] IDashboardServices dashboardServices,
            UserFilter filter) // Grouped by User, Status
        {
            return await dashboardServices.GetLeadsChartData(filter);
        }

        [HttpPost]
        [Route("get_leads_callhistories")]
        public async Task<ActionResult<List<RecordsByStatus>>> GetLeadsCallHistories(
            [FromServices] IDashboardServices dashboardServices,
            ViewTypeDatePeriodFilterModel filter)
        {
            return await dashboardServices.GetLeadCallHistoryForChart(filter);
        }

        [HttpPost]
        [Route("get_mailtemplate_mailhistories")]
        public async Task<ActionResult<List<RecordsByMailTemplate>>> GetMailHistories(
           [FromServices] IDashboardServices dashboardServices,
           ViewTypeDatePeriodFilterModel filter)
        {
            return await dashboardServices.GetMailHistoryByTemplateForChart(filter);
        }
    }
}
