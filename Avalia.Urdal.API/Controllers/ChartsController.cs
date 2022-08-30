using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Charts;
using Avalia.Urdal.DTO.Charts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    
    public class ChartsController : ControllerBase
    {
        private readonly IOrderChartsService _orderChartsService;
        public ChartsController(IOrderChartsService orderChartsService)
        {
            _orderChartsService = orderChartsService;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="order_id"></param>
        /// <param name="language">english=en/norwegian=no</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get_project_CostVsEarning_chart_data")]
        public ActionResult<Base_ChartJsonData> GetOrdersCostVsEarningChart(int order_id,string language = "en")
        {
            return _orderChartsService.GetOrdersCostVsEarningChart(order_id, language);
        }
        [HttpGet]
        [Route("get_sale_performance_chart_data")]
        public ActionResult<Base_ChartJsonData> GetSalePerformanceChartData( string language = "en")
        {
            return _orderChartsService.GetSalePerformanceChartData( language);
        }
        [HttpGet]
        [Route("get_top_products_sale_chart_data")]
        public ActionResult<Base_DonutChartJsonData> GetTopProductsSaleChartData()
        {
            return _orderChartsService.GetTopProductsSaleChartData();
        }
    }
}
