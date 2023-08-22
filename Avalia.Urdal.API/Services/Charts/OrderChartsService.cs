using Avalia.Urdal.DAL.AllChartsDAL;
using Avalia.Urdal.DTO.Charts;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Services.Charts
{
    public class OrderChartsService : IOrderChartsService
    {
        private readonly IAllChartsProcedureRepository _dBChartsProcedureRepository;
        public OrderChartsService(IAllChartsProcedureRepository dBChartsProcedureRepository)
        {
            _dBChartsProcedureRepository = dBChartsProcedureRepository;
        }

        public Base_ChartJsonData GetOrdersCostVsEarningChartByMonth(int orderId, string language)
        {
            List<OrdersCost_Vs_Earning_Chart> result = _dBChartsProcedureRepository.GetOrdersCost_Vs_Earning_ChartByMonth(orderId);
            //var _months = result.GroupBy(x => new { x.InvoiceMonth }).Select(r => new OrdersCost_Vs_Earning_Chart
            //{
            //    InvoiceMonth = r.Key.InvoiceMonth
            //});
            Base_ChartJsonData response = new Base_ChartJsonData();
            List<string> _categoriesData = new List<string>();
            List<Base_Chart_SeriesData> _seriesData = new List<Base_Chart_SeriesData>();
            decimal _sum_cost = 0;
            decimal _sum_earning = 0;
            for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
            {
                _categoriesData.Add(LanguageTranslatorService.GetMonthName(InvoiceMonth, language));
            }

            Base_Chart_SeriesData _make_X_JsonData = new Base_Chart_SeriesData();
            //RecordType=1 Products
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Cost_ProductsEN : LanguageTranslatorService.Cost_ProductsNO;
            // _make_X_JsonData.color = "#4F7942";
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
            _make_X_JsonData = new Base_Chart_SeriesData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Earning_ProductsEN : LanguageTranslatorService.Earning_ProductsNO;
            ///  _make_X_JsonData.color = "#008000";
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
            _make_X_JsonData = new Base_Chart_SeriesData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Cost_HoursEN : LanguageTranslatorService.Cost_HoursNO;
            //_make_X_JsonData.color = "#4CBB17";
            for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
            {
                var item = result.Where(x => x.InvoiceMonth == InvoiceMonth && x.RecordType == 0).FirstOrDefault();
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
            _make_X_JsonData = new Base_Chart_SeriesData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Earning_HoursEN : LanguageTranslatorService.Earning_HoursNO;
            // _make_X_JsonData.color = "#90EE90";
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

        public Base_ChartJsonData GetOrdersCostVsEarningChartByQuater(int orderId, string language)
        {
            List<OrdersCost_Vs_Earning_Chart> result = _dBChartsProcedureRepository.GetOrdersCost_Vs_Earning_ChartByQuater(orderId);
            //var _months = result.GroupBy(x => new { x.InvoiceQuater }).Select(r => new OrdersCost_Vs_Earning_Chart
            //{
            //    InvoiceQuater = r.Key.InvoiceQuater
            //});
            Base_ChartJsonData response = new Base_ChartJsonData();
            List<string> _categoriesData = new List<string>();
            List<Base_Chart_SeriesData> _seriesData = new List<Base_Chart_SeriesData>();
            decimal _sum_cost = 0;
            decimal _sum_earning = 0;
            for (int InvoiceQuater = 1; InvoiceQuater <= 4; InvoiceQuater++)
            {
                _categoriesData.Add(LanguageTranslatorService.GetQuaterName(InvoiceQuater));
            }

            Base_Chart_SeriesData _make_X_JsonData = new Base_Chart_SeriesData();
            //RecordType=1 Products
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Cost_ProductsEN : LanguageTranslatorService.Cost_ProductsNO;
            // _make_X_JsonData.color = "#4F7942";
            List<decimal> _amount = new List<decimal>();
            for (int InvoiceQuater = 1; InvoiceQuater <= 4; InvoiceQuater++)
            {
                var item = result.Where(x => x.InvoiceMonth == InvoiceQuater && x.RecordType == 1).FirstOrDefault();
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
            _make_X_JsonData = new Base_Chart_SeriesData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Earning_ProductsEN : LanguageTranslatorService.Earning_ProductsNO;
            ///  _make_X_JsonData.color = "#008000";
            for (int InvoiceQuater = 1; InvoiceQuater <= 4; InvoiceQuater++)
            {
                var item = result.Where(x => x.InvoiceMonth == InvoiceQuater && x.RecordType == 1).FirstOrDefault();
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
            _make_X_JsonData = new Base_Chart_SeriesData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Cost_HoursEN : LanguageTranslatorService.Cost_HoursNO;
            //_make_X_JsonData.color = "#4CBB17";
            for (int InvoiceQuater = 1; InvoiceQuater <= 4; InvoiceQuater++)
            {
                var item = result.Where(x => x.InvoiceMonth == InvoiceQuater && x.RecordType == 0).FirstOrDefault();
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
            _make_X_JsonData = new Base_Chart_SeriesData();
            _amount = new List<decimal>();
            _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Earning_HoursEN : LanguageTranslatorService.Earning_HoursNO;
            // _make_X_JsonData.color = "#90EE90";
            for (int InvoiceQuater = 1; InvoiceQuater <= 4; InvoiceQuater++)
            {

                var item = result.Where(x => x.InvoiceMonth == InvoiceQuater && x.RecordType == 0).FirstOrDefault();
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

        public Base_ChartJsonData GetSalePerformanceChartData(string language)
        {
            Base_ChartJsonData response = new Base_ChartJsonData();
            List<string> _categoriesData = new List<string>();
            List<Base_Chart_SeriesData> _seriesData = new List<Base_Chart_SeriesData>();
            List<SalePerformanceModel> result = _dBChartsProcedureRepository.GetSalePerformanceChartData();
            //decimal _sum_cost = 0;
            //decimal _sum_earning = 0;
            for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
            {
                _categoriesData.Add(LanguageTranslatorService.GetMonthName(InvoiceMonth, language));
            }

            Base_Chart_SeriesData _make_X_JsonData = new Base_Chart_SeriesData();
            //RecordType=1 Products
            // _make_X_JsonData.name = language == "en" ? LanguageTranslatorService.Cost_ProductsEN : LanguageTranslatorService.Cost_ProductsNO;
            // _make_X_JsonData.color = "#4F7942";
            foreach (var productSale in result)
            {
                _make_X_JsonData = new Base_Chart_SeriesData();
                _make_X_JsonData.name = productSale.Name;
                List<decimal> _amount = new List<decimal>();
                for (int InvoiceMonth = 1; InvoiceMonth <= 12; InvoiceMonth++)
                {
                    var item = result.Where(x => x.InvoiceMonth == InvoiceMonth && x.Product_Id == productSale.Product_Id).FirstOrDefault();
                    if (item != null)
                    {
                        _amount.Add(item.Sale);
                    }
                    else
                    {
                        _amount.Add(0);
                    }
                }
                _make_X_JsonData.data = _amount;
                _seriesData.Add(_make_X_JsonData);
            }

            response.series = _seriesData;
            response.categories = _categoriesData;
            return response;
        }
        public Base_DonutChartJsonData GetTopProductsSaleChartData()
        {
            Base_DonutChartJsonData response = new Base_DonutChartJsonData();
            List<Base_DonutChart_SeriesData> _seriesData = new List<Base_DonutChart_SeriesData>();
            List<SalePerformanceModel> result = _dBChartsProcedureRepository.GetSalePerformanceChartData();
            //decimal _sum_cost = 0;
            //decimal _sum_earning = 0;


            Base_DonutChart_SeriesData _make_X_JsonData = new Base_DonutChart_SeriesData();
            //RecordType=1 Products

            foreach (var productSale in result.OrderByDescending(x => x.Sale).Take(5))
            {
                _make_X_JsonData = new Base_DonutChart_SeriesData();
                _make_X_JsonData.name = productSale.Name;
                _make_X_JsonData.data = productSale.Sale;
                _seriesData.Add(_make_X_JsonData);
            }

            response.series = _seriesData;

            return response;
        }
    }
}
