using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AllChartsDAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Charts;
using Dapper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class DashboardServices : IDashboardServices
    {
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAllChartsProcedureRepository _dBChartsProcedureRepository;
        public DashboardServices(
            IAuthServices authServices,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBProcedureRepository dBProcedureRepository,
            IAllChartsProcedureRepository dBChartsProcedureRepository)
        {
            _authServices = authServices;
            _customersRepository = customersRepository;
            _ordersRepository = ordersRepository;
            _hoursRepository = hoursRepository;
            _invoicesRepository = invoicesRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _dBChartsProcedureRepository = dBChartsProcedureRepository;
        }

        public DashboardWrapper GetDashboard()
        {
            DashboardWrapper dashboardWrapper = new DashboardWrapper();
            var allCustomers = _customersRepository.GetAll();
            dashboardWrapper.TurnOverThisMonth = getThisMonthTurnOver(allCustomers);

            return dashboardWrapper;
        }

        private List<DashboardChartResult> getThisMonthTurnOver(List<Customer> customers)
        {
            List<DashboardChartResult> chartResults = new List<DashboardChartResult>();
            var invoices = _invoicesRepository.GetMultiple(x => x.Invoice_Date != null && x.Invoice_Date.Value.Year == DateTime.Now.Year && x.Invoice_Date.Value.Month == DateTime.Now.Month).ToList();
            DashboardChartResult result = new DashboardChartResult();
            var culture = CultureInfo.CreateSpecificCulture("no-nb");
            result.Name = culture.DateTimeFormat.GetAbbreviatedMonthName(DateTime.Now.Month);
            result.Value = invoices.Sum(x => x.Grand_Total ?? 0);
            chartResults.Add(result);

            return chartResults;
        }

        public DashboardWidetResult GetDashboardData(bool fromPwa)
        {
            int userId = _authServices.GetUserId();
            var allCustomers = _customersRepository.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);
            int totalCustomers = allCustomers.Count;
            int totalOrders = 0;
            var allOrders = _ordersRepository.GetAll();
            if (fromPwa)
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@user_id", _authServices.GetUserId());
                var orders = _dBProcedureRepository.GetMyOrders(parameters);
                totalOrders = orders.Count;
            }
            else
            {
                totalOrders = allOrders.Count;
            }
            DayOfWeek day = DateTime.Now.DayOfWeek;
            int days = day - DayOfWeek.Monday;
            DateTime start = DateTime.Now.AddDays(-days).Date;
            DateTime end = start.AddDays(7).AddSeconds(-1);
           // userId = 35;
            int _thisMonth = DateTime.Now.Month;
            var allHours = _hoursRepository.GetMultiple(x => x.User_Id == userId 
                            && x.Start_Date.Value.Month == _thisMonth   && x.AbsenceType_Id==null);
            double totalHours = allHours.Sum(x => x.Amount ?? 0);

            //var allAbsenceHours = _hoursRepository.GetMultiple(x => x.User_Id == userId
            //              && x.Start_Date >= start && x.Start_Date <= end && x.AbsenceType_Id != null);
            
            var allAbsenceHours = _hoursRepository.GetMultiple(x => x.User_Id == userId
                             && x.Start_Date.Value.Month== _thisMonth  && x.AbsenceType_Id != null);
            double totalAbsenceHours = allAbsenceHours.Sum(x => x.Amount ?? 0);

            DashboardWidetResult dashboardWidetResult = new DashboardWidetResult();
            dashboardWidetResult.TotalCustomers = totalCustomers;
            dashboardWidetResult.TotalOrders = totalOrders;
            dashboardWidetResult.TotalHours = totalHours;
            dashboardWidetResult.TotalAbsenceHours = totalAbsenceHours;

            var unAssignedOrders = allOrders.Where(x => x.Status != null && x.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED);
            dashboardWidetResult.TotalUnAssignedOrders = unAssignedOrders.Count();

            List<DashboardSaleModel> result = _dBChartsProcedureRepository.GetDashboardSaleData();
            if (result != null)
            {
                dashboardWidetResult.ThisMonthSale = result.Where(c => c.RecordType == 1).FirstOrDefault().TotalValue;
                dashboardWidetResult.ThisYearSale = result.Where(c => c.RecordType == 2).FirstOrDefault().TotalValue;
                dashboardWidetResult.TotalOfferValue = result.Where(c => c.RecordType == 3).FirstOrDefault().TotalValue;
            }
            return dashboardWidetResult;
        }

        public BarChart GetOrderData(DashboardOrderFilter filter)
        {
            var allOrders = _ordersRepository.GetAll();
            if (filter == null)
            {
                filter = new DashboardOrderFilter();
            }

            if (filter.View == 0)
            {
                filter.View = Constants.DASHBOARD_ORDER_VIEW_BY_DAY;
            }
            DateTime start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime end = filter.StartDate.Value.AddMonths(1).AddDays(-1);
            if (filter.StartDate == null)
            {
                filter.StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                filter.EndDate = filter.StartDate.Value.AddMonths(1).AddDays(-1);
            }

            if (filter.StartDate != null)
            {
                start = (DateTime)filter.StartDate;
                allOrders = allOrders.Where(x => x.StartDate != null && x.StartDate >= filter.StartDate).ToList();
            }

            if (filter.EndDate != null)
            {
                end = (DateTime)filter.EndDate;
                allOrders = allOrders.Where(x => x.StartDate != null && x.StartDate <= filter.EndDate).ToList();
            }

            int view = filter.View;
            if (view == Constants.DASHBOARD_ORDER_VIEW_BY_WEEK)
            {
                return getOrderByWeek(allOrders, start, end);
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_MONTH)
            {
                return getOrderByMonth(allOrders, start, end);
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_YEAR)
            {
                return getOrderByYear(allOrders, start, end);
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_DAY)
            {
                return getOrderByDay(allOrders, start, end);
            }
            else
            {
                return getOrderByDay(allOrders, start, end);
            }

        }

        private BarChart getOrderByDay(List<Order> orders, DateTime start, DateTime end)
        {
            BarChart barChart = new BarChart();
            barChart.Labels = new List<string>();
            barChart.Values = new List<object>();
            if (orders != null)
            {
                var allDays = CommonHelper.GetAllBetweenDates(start, end);
                foreach (var day in allDays)
                {
                    var records = orders.Where(x => x.StartDate != null && x.StartDate.Value.Date == day.Date);
                    barChart.Labels.Add(day.ToString("dd.MM.yyyy"));
                    barChart.Values.Add(records.Count());
                }
            }
            return barChart;
        }

        private BarChart getOrderByWeek(List<Order> orders, DateTime start, DateTime end)
        {
            BarChart barChart = new BarChart();
            barChart.Labels = new List<string>();
            barChart.Values = new List<object>();
            if (orders != null)
            {
                var entries = from F in orders
                              group F by new { Year = F.StartDate.Value.Year, Week = Math.Floor((decimal)F.StartDate.Value.DayOfYear / 7)  } into FGroup
                              orderby FGroup.Key.Year, FGroup.Key.Week
                              select new
                              {
                                  Year = FGroup.Key.Year,
                                  Week = FGroup.Key.Week + 1,
                                  Count = FGroup.Count()
                              };
                var startYear = start.Year;
                var endYear = end.Year;
                var startWeek = CommonHelper.GetIso8601WeekOfYear(start);
                var endWeek = CommonHelper.GetIso8601WeekOfYear(end);
                for (int year = startYear; year <= endYear; year++)
                {
                    for (int week = startWeek; week <= endWeek; week++)
                    {
                        var records = entries.Where(x => x.Week == week && x.Year == year);
                        barChart.Labels.Add($"Week-{week}-{year}");
                        barChart.Values.Add(records.Sum(x =>x.Count));
                    }
                }

            }
            return barChart;
        }

        private BarChart getOrderByMonth(List<Order> orders, DateTime start, DateTime end)
        {
            BarChart barChart = new BarChart();
            barChart.Labels = new List<string>();
            barChart.Values = new List<object>();
            if (orders != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;
                
                for (int year = startYear; year <= endYear; year++)
                {
                    for (int month = start.Month; month <= end.Month; month++)
                    {
                        var records = orders.Where(x => x.StartDate != null && x.StartDate.Value.Year == year && x.StartDate.Value.Month == month);
                        var culture = CultureInfo.CreateSpecificCulture("no");
                        string date = $"{culture.DateTimeFormat.GetAbbreviatedMonthName(month)}.{year}";

                        barChart.Labels.Add(date);
                        barChart.Values.Add(records.Count());
                    }
                }
            }
            return barChart;
        }

        private BarChart getOrderByYear(List<Order> orders, DateTime start, DateTime end)
        {
            BarChart barChart = new BarChart();
            barChart.Labels = new List<string>();
            barChart.Values = new List<object>();
            if (orders != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;
                
                for (int year = startYear; year <= endYear; year++)
                {
                    var records = orders.Where(x => x.StartDate != null && x.StartDate.Value.Year == year);
                    barChart.Labels.Add("" + year);
                    barChart.Values.Add(records.Count());
                }
            }
            return barChart;
        }

    }
}
