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
        public Base_ChartJsonData GetOrdersCostVsEarningChart(int orderId, string language, bool forMonth)
        {

            List<OrdersCost_Vs_Earning_Chart> result = forMonth ? _dBChartsProcedureRepository.GetOrdersCost_Vs_Earning_ChartByMonth(orderId) : _dBChartsProcedureRepository.GetOrdersCost_Vs_Earning_ChartByQuater(orderId);

            Base_ChartJsonData response = new Base_ChartJsonData()
            {
                categories = new List<string>(),
                series = new List<Base_Chart_SeriesData>()
            };

            var totalSaleExVatBarSeriesData = new Base_Chart_SeriesData()
            {
                name = language == "en" ? "Total sale excl. vat" : "Totalt salg ekskl. mva",
                data = new List<decimal>()
            };

            var costProductBarSeriesData = new Base_Chart_SeriesData()
            {
                name = language == "en" ? "Cost Products" : "Kost produkter",
                data = new List<decimal>()
            };

            var earninProductBarSeriesData = new Base_Chart_SeriesData()
            {
                name = language == "en" ? "Earning Products" : "Fortjeneste produkter",
                data = new List<decimal>()
            };

            var costHourBarSeriesData = new Base_Chart_SeriesData()
            {
                name = language == "en" ? "Cost Hours" : "Kost timer",
                data = new List<decimal>()
            };

            var earningHourBarSeriesData = new Base_Chart_SeriesData()
            {
                name = language == "en" ? "Earning Hours" : "Fortjeneste timer",
                data = new List<decimal>()
            };

            var totalPeriods = forMonth ? 12 : 4;

            for (int period = 1; period <= totalPeriods; period++)
            {
                response.categories.Add(forMonth ? LanguageTranslatorService.GetMonthName(period, language) : $"Q{period}");

                {

                    // type - 1
                    var item = result.FirstOrDefault(x => x.InvoiceMonth == period && x.RecordType == 1);

                    costProductBarSeriesData.data.Add(item?.Cost ?? 0);
                    earninProductBarSeriesData.data.Add(item?.Earning ?? 0);
                }

                {
                    // type - 0
                    var item = result.FirstOrDefault(x => x.InvoiceMonth == period && x.RecordType == 0);

                    costHourBarSeriesData.data.Add(item?.Cost ?? 0);
                    earningHourBarSeriesData.data.Add(item?.Earning ?? 0);
                }

                {

                    var item = result.FirstOrDefault(x => x.InvoiceMonth == period);
                    totalSaleExVatBarSeriesData.data.Add(item?.Sum_Ex_Vat ?? 0);
                }
            }

            response.series.AddRange(new List<Base_Chart_SeriesData>() {
                                                                        totalSaleExVatBarSeriesData,
                                                                        costProductBarSeriesData,
                                                                        earninProductBarSeriesData,
                                                                        costHourBarSeriesData,
                                                                        earningHourBarSeriesData
                                                                    });

            response.sum_cost = result.Sum(x => x.Cost);
            response.sum_earning = result.Sum(x => x.Earning);
            response.total_sale_ex_vat = result.Sum(x => x.Sum_Ex_Vat);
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
            List<SalePerformanceModel> result = _dBChartsProcedureRepository.GetSalePerformanceChartData();
            
            var response = new Base_DonutChartJsonData()
            {
                series = new List<Base_DonutChart_SeriesData>()
            };
            
            foreach (var productSale in result.OrderByDescending(x => x.Sale).Take(5))
            {
                var obj = new Base_DonutChart_SeriesData
                {
                    name = productSale.Name,
                    data = productSale.Sale
                };
                response.series.Add(obj);
            }

            return response;
        }
    }
}
