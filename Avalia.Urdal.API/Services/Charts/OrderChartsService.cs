using Avalia.Urdal.DAL.AllChartsDAL;
using Avalia.Urdal.DTO.Charts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Charts
{
    public class OrderChartsService : IOrderChartsService
    {
        private readonly IAllChartsProcedureRepository _dBChartsProcedureRepository;
        public OrderChartsService(IAllChartsProcedureRepository dBChartsProcedureRepository)
        {
            _dBChartsProcedureRepository = dBChartsProcedureRepository;
        }
        public OrdersCost_Vs_Earning_ChartJsonData GetOrdersCostVsEarningChart(int orderId,int year, string language)
        {
            List<OrdersCost_Vs_Earning_Chart> result = _dBChartsProcedureRepository.GetOrdersCost_Vs_Earning_Chart(orderId, year);
            //var _months = result.GroupBy(x => new { x.InvoiceMonth }).Select(r => new OrdersCost_Vs_Earning_Chart
            //{
            //    InvoiceMonth = r.Key.InvoiceMonth
            //});
            OrdersCost_Vs_Earning_ChartJsonData response = new OrdersCost_Vs_Earning_ChartJsonData();
            List<string> _categoriesData = new List<string>();
            List<OrdersCost_Vs_Earning_Chart_xData> _seriesData = new List<OrdersCost_Vs_Earning_Chart_xData>();
            decimal _sum_cost = 0;
            decimal _sum_earning = 0;
            for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
            {
                _categoriesData.Add(LanguageTranslatorService.GetMonthName(InvoiceMonth, language));
            }
 
                   OrdersCost_Vs_Earning_Chart_xData _make_X_JsonData = new OrdersCost_Vs_Earning_Chart_xData();
                //RecordType=1 Products
                _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Cost_ProductsEN : LanguageTranslatorService.Cost_ProductsNO;
                _make_X_JsonData.color = "#4F7942";
                List<decimal> _amount = new List<decimal>();
                for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
                {
                       var item = result.Where(x => x.InvoiceMonth == InvoiceMonth && x.RecordType == 1).FirstOrDefault();
                        if (item != null)
                        {
                            _amount.Add(item.Cost);
                            _sum_cost = _sum_cost + item.Cost;
                        }
                        else
                        {
                        _amount.Add(0);
                        }
                }
                _make_X_JsonData.data = _amount;
                _seriesData.Add(_make_X_JsonData);

            //***********Earning Products
            _make_X_JsonData = new OrdersCost_Vs_Earning_Chart_xData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Earning_ProductsEN : LanguageTranslatorService.Earning_ProductsNO;
            _make_X_JsonData.color = "#008000";
            for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
                {
                            var item = result.Where(x => x.InvoiceMonth == InvoiceMonth && x.RecordType == 1).FirstOrDefault();
                            if (item != null)
                            {
                                _amount.Add(item.Earning);
                                _sum_earning = _sum_earning + item.Earning;
                            }
                            else
                            {
                                _amount.Add(0);
                            }
                }
                _make_X_JsonData.data = _amount;
                _seriesData.Add(_make_X_JsonData);

            //RecordType=0 hours
            //***************Cost Hours
            _make_X_JsonData = new OrdersCost_Vs_Earning_Chart_xData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Cost_HoursEN : LanguageTranslatorService.Cost_HoursNO;
            _make_X_JsonData.color = "#4CBB17";
            for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
                {
                        var item = result.Where(x => x.InvoiceMonth == InvoiceMonth && x.RecordType ==0).FirstOrDefault();
                        if (item != null)
                        {
                            _amount.Add(item.Cost);
                            _sum_cost = _sum_cost + item.Cost;
                        }
                        else
                        {
                            _amount.Add(0);
                        }
            }
                _make_X_JsonData.data = _amount;
                _seriesData.Add(_make_X_JsonData);

            //***********Earning Hours
            _make_X_JsonData = new OrdersCost_Vs_Earning_Chart_xData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Earning_HoursEN : LanguageTranslatorService.Earning_HoursNO;
            _make_X_JsonData.color = "#90EE90";
            for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
                {
               
                        var item = result.Where(x => x.InvoiceMonth == InvoiceMonth && x.RecordType == 0).FirstOrDefault();
                        if (item != null)
                        {
                            _amount.Add(item.Earning);
                            _sum_earning = _sum_earning + item.Earning;
                        }
                        else
                        {
                            _amount.Add(0);
                        }
            }
                _make_X_JsonData.data = _amount;
                _seriesData.Add(_make_X_JsonData);
            
            response.series = _seriesData;
            response.categories = _categoriesData;
            response.sum_cost = _sum_cost;
            response.sum_earning = _sum_earning;
            return response;

        }
    }
}
