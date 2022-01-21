using Avalia.Urdal.API.Services.Charts;
using Avalia.Urdal.DTO.Charts;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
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
        /// <param name="language">english =en/norwe                     gian=no</param>
        /// <returns></returns>
        [HttpGet]
        [Route("get_project_CostVsEarning_chart_data")]
        public ActionResult<OrdersCost_Vs_Earning_ChartJsonData> ProjectResourceCalendarEvents(int order_id,int year,string language = "en")
        {
            return _orderChartsService.GetOrdersCostVsEarningChart(order_id, year, language);
        }
    }
}
