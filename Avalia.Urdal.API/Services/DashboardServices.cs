using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AllChartsDAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Charts;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Newtonsoft.Json;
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
        private readonly ITurnOverReportServices _turnOverReportServices;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Event> _eventRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<LeadStatus> _leadStatusRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<DashboardWidget> _dashboardWidgetRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAllChartsProcedureRepository _dBChartsProcedureRepository;
        private readonly IDBRepository<MailTemplate> _mailTemplateRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderRentalEquipmentRepository;

        private readonly IDBRepository<Currency> _exchangeRatesRepository;
        private readonly IDBRepository<CurrencyList> _currenciesRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;

        public DashboardServices(
            IAuthServices authServices,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<Event> eventRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<DashboardWidget> dashboardWidgetRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBProcedureRepository dBProcedureRepository,
            IAllChartsProcedureRepository dBChartsProcedureRepository,
            IDBRepository<LeadStatus> leadStatusRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<MailTemplate> mailTemplateRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            IDBRepository<Currency> exchangeRatesRepository,
            IDBRepository<CurrencyList> currenciesRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            ITurnOverReportServices turnOverReportServices)
        {
            _authServices = authServices;
            _customersRepository = customersRepository;
            _ordersRepository = ordersRepository;
            _hoursRepository = hoursRepository;
            _eventRepository = eventRepository;
            _dashboardWidgetRepository = dashboardWidgetRepository;
            _invoicesRepository = invoicesRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _dBChartsProcedureRepository = dBChartsProcedureRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _leadStatusRepository = leadStatusRepository;
            _usersRepository = usersRepository;
            _mailTemplateRepository = mailTemplateRepository;
            _equipmentRepository = equipmentRepository;
            _orderRentalEquipmentRepository = orderRentalEquipmentRepository;

            _exchangeRatesRepository = exchangeRatesRepository;
            _currenciesRepository = currenciesRepository;
            _invoiceItemRepository = invoiceItemRepository;

            _turnOverReportServices = turnOverReportServices;
        }

        public async Task<DashboardWrapper> GetDashboard()
        {
            DashboardWrapper dashboardWrapper = new DashboardWrapper();
            dashboardWrapper.TurnOverThisMonth = await getThisMonthTurnOver();
            return dashboardWrapper;
        }

        private async Task<List<DashboardChartResult>> getThisMonthTurnOver()
        {
            List<DashboardChartResult> chartResults = new List<DashboardChartResult>();
            var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimplifiedModelWithOnlyGrandTotal>(x => x.Invoice_Date != null && x.Invoice_Date.Value.Year == DateTime.Now.Year && x.Invoice_Date.Value.Month == DateTime.Now.Month);
            DashboardChartResult result = new DashboardChartResult();
            var culture = CultureInfo.CreateSpecificCulture("no-nb");
            result.Name = culture.DateTimeFormat.GetAbbreviatedMonthName(DateTime.Now.Month);
            result.Value = invoices.Sum(x => x.Grand_Total ?? 0);
            chartResults.Add(result);

            return chartResults;
        }

        public async Task<List<DashboardWidgetViewModel>> GetDashboardWidgets(bool fromPwa)
        {
            var allWidgets = await _dashboardWidgetRepository.GetAll();
            List<DashboardWidgetViewModel> dashboardWidgets = new List<DashboardWidgetViewModel>();
            var activeWidgetActions = allWidgets.Where(x => x.IsEnabled == true).Select(x => x.ActionFor).ToList();
            List<DashboardSaleModel> result = _dBChartsProcedureRepository.GetDashboardSaleData(activeWidgetActions);
            var orderDisabledWidgets = new List<string>() { "totalCustomers", "totalDeviationInThisYear" };
            var systemConfiguration = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            string[] array = JsonConvert.DeserializeObject<string[]>(systemConfiguration.EnabledModules);
            var isOrdersEnabled = array.Contains("orders");
            foreach (var widget in allWidgets)
            {
                var dashboardWidgetObj = JsonConvert.DeserializeObject<DashboardWidgetViewModel>(JsonConvert.SerializeObject(widget));
                dashboardWidgetObj.Value = 0;
                if ((isOrdersEnabled ? true : orderDisabledWidgets.Contains(dashboardWidgetObj.ActionFor)))
                {
                    if (dashboardWidgetObj.IsEnabled == true)
                    {
                        switch (dashboardWidgetObj.ActionFor)
                        {
                            case "totalCustomers":
                                dashboardWidgetObj.Value = await _customersRepository.GetTotalCount(x => x.IsActive != null && (bool)x.IsActive);
                                break;
                            case "totalOrders":
                                if (fromPwa)
                                {
                                    DynamicParameters parameters = new DynamicParameters();
                                    parameters.Add("@user_id", _authServices.GetUserId());
                                    var orders = await _dBProcedureRepository.GetMyOrders(parameters);
                                    dashboardWidgetObj.Value = orders.Count();
                                }
                                else
                                {
                                    dashboardWidgetObj.Value = await _ordersRepository.GetTotalCount();
                                }
                                break;
                            case "totalHours":
                                {
                                    int _thisMonth = DateTime.Now.Month;
                                    var allHours = await _hoursRepository.GetMultipleWithProjection<DTO_HourSimplifiedModel>(x => x.Start_Date.Value.Month == _thisMonth && x.AbsenceType_Id == null);
                                    dashboardWidgetObj.Value = allHours.Sum(x => x.Amount ?? 0);
                                }
                                break;
                            case "totalAbsenceHours":
                                {
                                    int _thisMonth = DateTime.Now.Month;
                                    var allAbsenceHours = await _hoursRepository.GetMultipleWithProjection<DTO_HourSimplifiedModel>(x => x.Start_Date.Value.Month == _thisMonth && x.AbsenceType_Id != null);
                                    dashboardWidgetObj.Value = allAbsenceHours.Sum(x => x.Amount ?? 0);
                                }
                                break;
                            case "totalDeviationInThisYear":
                                {
                                    int thisYear = DateTime.Now.Year;
                                    dashboardWidgetObj.Value = await _eventRepository.GetTotalCount(x => x.Date != null && x.Date.Value.Year == thisYear);
                                }
                                break;
                            case "thisYearSale":
                            case "thisMonthSale":
                            case "offerSumInThisMonth":
                            case "acceptedOfferSumInThisMonth":
                            case "offerSumInThisYear":
                            case "acceptedOfferSumInThisYear":
                            case "totalOfferThisMonth":
                            case "totalOfferThisYear":
                            case "totalOfferValueThisMonth":
                            case "totalOfferValueThisYear":
                                {
                                    if (result != null)
                                    {
                                        var widgetResult = result.FirstOrDefault(c => c.RecordType == dashboardWidgetObj.ActionFor);
                                        if (widgetResult != null)
                                        {
                                            dashboardWidgetObj.Value = widgetResult.TotalValue;
                                        }
                                    }
                                }
                                break;
                            case "rentalAverage":
                                dashboardWidgetObj.Value = await CalculateRentalPercentageForActiveEquipment();
                                break;
                            case "rentedOutAverage":
                                dashboardWidgetObj.Value = await CalculateRentaledOutPercentageForEquipment();
                                break;
                        }
                    }
                }

                dashboardWidgets.Add(dashboardWidgetObj);
            }

            return dashboardWidgets;
        }

        public async Task<int> CalculateRentalPercentageForActiveEquipment()
        {
            var allEquipments = await _equipmentRepository.GetMultiple(x => x.AvailableForRental && x.IsActive == true);
            var availableForRental = allEquipments.Count();
            var allRentalPercentage = allEquipments.Sum(x => x.RentalPercentage);
            double overallRentalAvg = (double)(allRentalPercentage / (availableForRental == 0 ? 1 : availableForRental));
            return (int)Math.Round(overallRentalAvg);
        }

        public async Task<int> CalculateRentaledOutPercentageForEquipment()
        {
            var query = @"WITH Records AS (
                            SELECT 
                                Equipment.Id,
                                CASE WHEN COUNT(Equipment.Id) >= 1 THEN 1 ELSE 0 END AS Available,
                                MAX(IIF(ORE.OrderId IS NOT NULL, 1, 0)) AS RentedOut
                            FROM 
                                Equipment
                            LEFT JOIN 
                                (SELECT DISTINCT EquipmentId, OrderId
                                 FROM OrderRentalEquipment
                                 WHERE RentEnd IS NULL OR CAST(RentEnd AS DATE) >= CAST(GETDATE() AS DATE)) AS ORE
                                ON ORE.EquipmentId = Equipment.Id
                            WHERE 
                                Equipment.AvailableForRental = 1
                            GROUP BY 
                                Equipment.Id
                        )
                        SELECT 
                            SUM(Available) AS Available,
                            SUM(RentedOut) AS RentedOut
                        FROM 
                            Records;";

            DynamicParameters dynamicParameters = new DynamicParameters();

            var recordObj = await _dBProcedureRepository.ExecuteCustomScript<RentalPercentage>(query, dynamicParameters);

            if (recordObj != null && recordObj.Any())
            {
                var resultset = recordObj.FirstOrDefault();
                if (resultset != null && resultset.Available > 0)
                {
                    decimal rentedOutPercentage = (resultset.RentedOut / resultset.Available) * 100;
                    return (int)Math.Round(rentedOutPercentage);
                }
            }
            return 0;
        }

        public async Task<DashboardWidetResult> GetDashboardData(bool fromPwa)
        {
            int userId = _authServices.GetUserId();
            int totalCustomers = await _customersRepository.GetTotalCount(x => x.IsActive != null && (bool)x.IsActive);
            int totalOrders = 0;
            //var allOrders = await _ordersRepository.GetAll();
            if (fromPwa)
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@user_id", _authServices.GetUserId());
                var orders = await _dBProcedureRepository.GetMyOrders(parameters);
                totalOrders = orders.Count();
            }
            else
            {
                totalOrders = await _ordersRepository.GetTotalCount();
            }

            int _thisMonth = DateTime.Now.Month;
            var allHours = await _hoursRepository.GetMultiple(x => x.Start_Date.Value.Month == _thisMonth && x.AbsenceType_Id == null);
            decimal totalHours = allHours.Sum(x => x.Amount ?? 0);

            var allAbsenceHours = await _hoursRepository.GetMultiple(x => x.Start_Date.Value.Month == _thisMonth && x.AbsenceType_Id != null);
            decimal totalAbsenceHours = allAbsenceHours.Sum(x => x.Amount ?? 0);

            DashboardWidetResult dashboardWidetResult = new DashboardWidetResult();
            dashboardWidetResult.TotalCustomers = totalCustomers;
            dashboardWidetResult.TotalOrders = totalOrders;
            dashboardWidetResult.TotalHours = totalHours;
            dashboardWidetResult.TotalAbsenceHours = totalAbsenceHours;

            dashboardWidetResult.TotalUnAssignedOrders = await _ordersRepository.GetTotalCount(x => x.Status != null && x.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED);

            /*List<DashboardSaleModel> result = _dBChartsProcedureRepository.GetDashboardSaleData();
            if (result != null)
            {
                dashboardWidetResult.ThisYearSale = result.Where(c => c.RecordType == 1).FirstOrDefault().TotalValue;
                dashboardWidetResult.ThisMonthSale = result.Where(c => c.RecordType == 2).FirstOrDefault().TotalValue;
                dashboardWidetResult.TotalOfferValue = result.Where(c => c.RecordType == 3).FirstOrDefault().TotalValue;
                dashboardWidetResult.TotalAcceptedOfferValue = result.Where(c => c.RecordType == 4).FirstOrDefault().TotalValue;
            }*/

            return dashboardWidetResult;
        }

        public async Task<BarChart> GetOrderData(DashboardOrderFilter filter)
        {
            if (filter == null)
            {
                filter = new DashboardOrderFilter();
            }
            var allOrders = await _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithStartAndEndDate>();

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
                return await Task.Run(() => getOrderByWeek(allOrders, start, end));
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_MONTH)
            {
                return await Task.Run(() => getOrderByMonth(allOrders, start, end));
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_YEAR)
            {
                return await Task.Run(() => getOrderByYear(allOrders, start, end));
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_DAY)
            {
                return await Task.Run(() => getOrderByDay(allOrders, start, end));
            }
            else
            {
                return await Task.Run(() => getOrderByDay(allOrders, start, end));
            }

        }

        public async Task<PcKasseDashboard> GetPcKasseDashboardAsync(PcKasseFilterModel pcKasseFilterModel)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("sale_start_date", pcKasseFilterModel.Sale_Start_Date != null ? CommonHelper.GetSQLDateTime((DateTime)pcKasseFilterModel.Sale_Start_Date) : "1950-01-01 00:00:00");
            parameters.Add("sale_end_date", pcKasseFilterModel.Sale_End_Date != null ? CommonHelper.GetSQLDateTime((DateTime)pcKasseFilterModel.Sale_End_Date) : "9999-01-01 00:00:00");
            parameters.Add("sale_by_group_startdate", pcKasseFilterModel.Sale_By_Group_Startdate != null ? CommonHelper.GetSQLDateTime((DateTime)pcKasseFilterModel.Sale_By_Group_Startdate) : "1950-01-01 00:00:00");
            parameters.Add("sale_by_group_enddate", pcKasseFilterModel.Sale_By_Group_Enddate != null ? CommonHelper.GetSQLDateTime((DateTime)pcKasseFilterModel.Sale_By_Group_Enddate) : "9999-01-01 00:00:00");
            parameters.Add("sale_by_product_startdate", pcKasseFilterModel.Sale_By_Product_Startdate != null ? CommonHelper.GetSQLDateTime((DateTime)pcKasseFilterModel.Sale_By_Product_Startdate) : "1950-01-01 00:00:00");
            parameters.Add("sale_by_product_enddate", pcKasseFilterModel.Sale_By_Product_Enddate != null ? CommonHelper.GetSQLDateTime((DateTime)pcKasseFilterModel.Sale_By_Product_Enddate) : "9999-01-01 00:00:00");
            var records = await _dBProcedureRepository.GetDashboardDataForPcKasse(parameters);
            return records;
        }

        public async Task<Base_ChartJsonData> GetLeadsChartDataForUserAndAdmin(UserFilter filter)
        {
            var allLeadStatuses = await _leadStatusRepository.GetAll();
            var allUsers = await _usersRepository.GetMultipleWithProjection<DTO_UserSimplifiedModel>(x => x.IsSystemUser != true && x.IsVismaSeller != true);

            if (filter != null && filter.UserIds != null && filter.UserIds.Count > 0)
            {
                allUsers = allUsers.Where(x => filter.UserIds.Contains(x.Id));
            }
            var listOfStatuses = allLeadStatuses.ToList();
            listOfStatuses.Add(new LeadStatus() { Name = "Status not set", Color = "#808080" });
            List<LeadAndStatusChartItem> leadResult = _dBChartsProcedureRepository.GetLeadsChartDataForUserAndAdmin(filter);
            leadResult = leadResult.OrderBy(x => x.ResponsibleName).ToList();
            // Group by Responsible and LeadStatusName
            var groupedData = leadResult.GroupBy(x => new { x.Responsible, x.ResponsibleName, x.LeadStatusName, x.LeadStatusColor })
                                              .Select(group => new
                                              {
                                                  Responsible = group.Key.Responsible,
                                                  ResponsibleName = group.Key.ResponsibleName,
                                                  LeadStatusName = group.Key.LeadStatusName ?? "Status not set",
                                                  LeadStatusColor = group.Key.LeadStatusColor ?? "#808080",
                                                  Count = group.Count()
                                              })
                                              .ToList();

            // Create the Base_ChartJsonData object
            var chartData = new Base_ChartJsonData
            {
                series = new List<Base_Chart_SeriesData>(),
                categories = allUsers.OrderBy(x => x.Name).Select(user => user.Name).ToList()
                // groupedData.Select(x => x.ResponsibleName ?? "unassigned").Distinct().ToList()
            };

            // Create series data
            foreach (var leadStatus in listOfStatuses)
            {
                var seriesData = new Base_Chart_SeriesData
                {
                    name = leadStatus.Name,
                    color = leadStatus.Color,
                    data = new List<decimal>()
                };

                foreach (var responsible in chartData.categories)
                {
                    var count = groupedData.FirstOrDefault(x => x.ResponsibleName == responsible && x.LeadStatusName == leadStatus.Name)?.Count ?? 0;
                    seriesData.data.Add(count);
                }

                chartData.series.Add(seriesData);
            }
            return chartData;
        }

        public async Task<List<RecordsByStatus>> GetLeadsChartData(UserFilter filter)
        {
            var allLeadStatuses = await _leadStatusRepository.GetAll();
            var allUsers = await _usersRepository.GetMultipleWithProjection<DTO_UserSimplifiedModel>(x => x.IsSystemUser != true && x.IsVismaSeller != true);
            allUsers = allUsers.OrderBy(x => x.Name).ToList();
            var usersWithUnassingedUser = allUsers.ToList();
            if (_authServices.IsAdmin())
            {
                DTO_UserSimplifiedModel userSimplifiedModel = new DTO_UserSimplifiedModel();
                userSimplifiedModel.Id = -1;
                userSimplifiedModel.Name = "TILGJENGELIG";
                usersWithUnassingedUser.Insert(0, userSimplifiedModel);
            }
            if (filter != null && filter.UserIds != null && filter.UserIds.Count > 0)
            {
                usersWithUnassingedUser = usersWithUnassingedUser.Where(x => filter.UserIds.Contains(x.Id)).ToList();
            }

            var listOfStatuses = allLeadStatuses.ToList();
            listOfStatuses.Add(new LeadStatus() { Id = 0, Name = "Status not set", Color = "#808080", IsActive = true });
            List<LeadAndStatusChartItem> leadResult = _dBChartsProcedureRepository.GetLeadsChartDataForUserAndAdmin(filter);
            leadResult = leadResult.OrderBy(x => x.ResponsibleName).ToList();

            // Dictionary for quick lookup of leads by user and status
            var leadsLookup = leadResult
                .GroupBy(lead => new { lead.Responsible, lead.Status })
                .ToDictionary(g => g.Key, g => g.Count());

            List<RecordsByStatus> usersWithStatuses = new List<RecordsByStatus>();

            foreach (var user in usersWithUnassingedUser)
            {
                var userWithStatuses = new RecordsByStatus
                {
                    Label = user.Name,
                    Values = new List<RecordsCountByStatus>()
                };

                foreach (var status in listOfStatuses)
                {
                    int totalLeads = leadsLookup.TryGetValue(new { Responsible = user.Id, Status = status.Id }, out int count) ? count : 0;

                    userWithStatuses.Values.Add(new RecordsCountByStatus
                    {
                        Total = totalLeads,
                        Status = status.Id,
                        StatusName = status.Name,
                        StatusColor = status.Color
                    });
                }

                usersWithStatuses.Add(userWithStatuses);
            }

            return usersWithStatuses;
        }

        /* Get Lead phones history for chart */
        public async Task<List<RecordsByStatus>> GetLeadCallHistoryForChart(ViewTypeDatePeriodFilterModel filter) // Grouped by Date and Status, DashboardOrderFilter - can use the same model, view type and date period filter will be used here too
        {
            if (filter == null)
            {
                filter = new ViewTypeDatePeriodFilterModel();
            }
            var callHistories = await _dBProcedureRepository.GetLeadCallHistoryForChart(filter); // Call histories between start and end date period

            if (filter.View == 0)
            {
                filter.View = Constants.DASHBOARD_ORDER_VIEW_BY_DAY;
            }
            DateTime start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime end = filter.StartDate.Value.AddMonths(1).AddDays(-1);

            if (filter.StartDate != null)
            {
                start = (DateTime)filter.StartDate;
            }

            if (filter.EndDate != null)
            {
                end = (DateTime)filter.EndDate;
            }
            int view = filter.View;
            if (filter.ResultGroupType != null && filter.ResultGroupType == "calls_by_user_and_status")
            {
                var allLeadStatuses = await _leadStatusRepository.GetAll();
                var listOfStatuses = allLeadStatuses.ToList();
                callHistories = callHistories.OrderBy(x => x.User_Name).ToList();

                // Dictionary for quick lookup of leads by user and status
                var leadsLookup = callHistories
                    .GroupBy(lead => new { lead.UserId, lead.StatusAfter })
                    .ToDictionary(g => g.Key, g => g.Count());

                List<RecordsByStatus> usersWithStatuses = new List<RecordsByStatus>();

                /* Group result by user */

                var allUsers = await _usersRepository.GetMultipleWithProjection<DTO_UserSimplifiedModel>(x => x.IsSystemUser != true && x.IsVismaSeller != true);
                allUsers = allUsers.OrderBy(x => x.Name).ToList();

                if (filter != null && filter.UserIds != null && filter.UserIds.Count > 0)
                {
                    allUsers = allUsers.Where(x => filter.UserIds.Contains(x.Id)).ToList();
                }

                var listOfUsers = allUsers.ToList();

                foreach (var user in listOfUsers)
                {
                    var userWithStatuses = new RecordsByStatus
                    {
                        Label = user.Name,
                        Values = new List<RecordsCountByStatus>()
                    };

                    foreach (var status in listOfStatuses)
                    {
                        int totalLeads = leadsLookup.TryGetValue(new { UserId = user.Id, StatusAfter = (int?)status.Id }, out int count) ? count : 0;

                        userWithStatuses.Values.Add(new RecordsCountByStatus
                        {
                            Total = totalLeads,
                            Status = status.Id,
                            StatusName = status.Name,
                            StatusColor = status.Color
                        });
                    }

                    usersWithStatuses.Add(userWithStatuses);
                }

                return usersWithStatuses;
            }
            else if (filter.ResultGroupType != null && filter.ResultGroupType == "calls_by_user")
            {
                /* Group result by user */

                var allUsers = await _usersRepository.GetMultipleWithProjection<DTO_UserSimplifiedModel>(x => x.IsSystemUser != true && x.IsVismaSeller != true);
                allUsers = allUsers.OrderBy(x => x.Name).ToList();

                if (filter != null && filter.UserIds != null && filter.UserIds.Count > 0)
                {
                    allUsers = allUsers.Where(x => filter.UserIds.Contains(x.Id)).ToList();
                }

                var listOfUsers = allUsers.ToList();
                if (view == Constants.DASHBOARD_ORDER_VIEW_BY_WEEK)
                {
                    return await Task.Run(() => getLeadsCallHistoryByUserByWeek(callHistories, start, end, listOfUsers));
                }
                else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_MONTH)
                {
                    return await Task.Run(() => getLeadsCallHistoryByUserByMonth(callHistories, start, end, listOfUsers));
                }
                else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_YEAR)
                {
                    return await Task.Run(() => getLeadsCallHistoryByUserByYear(callHistories, start, end, listOfUsers));
                }
                else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_DAY)
                {
                    return await Task.Run(() => getLeadsCallHistoryByUserByDay(callHistories, start, end, listOfUsers));
                }
                else
                {
                    return await Task.Run(() => getLeadsCallHistoryByUserByDay(callHistories, start, end, listOfUsers));
                }

            }
            else
            {
                /* Group result by status */
                var allLeadStatuses = await _leadStatusRepository.GetAll();
                var listOfStatuses = allLeadStatuses.ToList();
                // listOfStatuses.Add(new LeadStatus() { Id = 0, Name = "Status not set", Color = "#808080", IsActive = true });
                if (view == Constants.DASHBOARD_ORDER_VIEW_BY_WEEK)
                {
                    return await Task.Run(() => getLeadsCallHistoryByWeek(callHistories, start, end, listOfStatuses));
                }
                else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_MONTH)
                {
                    return await Task.Run(() => getLeadsCallHistoryByMonth(callHistories, start, end, listOfStatuses));
                }
                else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_YEAR)
                {
                    return await Task.Run(() => getLeadsCallHistoryByYear(callHistories, start, end, listOfStatuses));
                }
                else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_DAY)
                {
                    return await Task.Run(() => getLeadsCallHistoryByDay(callHistories, start, end, listOfStatuses));
                }
                else
                {
                    return await Task.Run(() => getLeadsCallHistoryByDay(callHistories, start, end, listOfStatuses));
                }
            }

        }
        public async Task<List<RecordsByMailTemplate>> GetMailHistoryByTemplateForChart(ViewTypeDatePeriodFilterModel filter) // Grouped by Date and Status, DashboardOrderFilter - can use the same model, view type and date period filter will be used here too
        {
            if (filter == null)
            {
                filter = new ViewTypeDatePeriodFilterModel();
            }
            var callHistories = await _dBProcedureRepository.GetMailHistoryForChart(filter); // Call histories between start and end date period

            if (filter.View == 0)
            {
                filter.View = Constants.DASHBOARD_ORDER_VIEW_BY_DAY;
            }
            DateTime start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime end = filter.StartDate.Value.AddMonths(1).AddDays(-1);

            if (filter.StartDate != null)
            {
                start = (DateTime)filter.StartDate;
            }

            if (filter.EndDate != null)
            {
                end = (DateTime)filter.EndDate;
            }
            int view = filter.View;

            var allMailTemplate = await _mailTemplateRepository.GetAll();
            var listOfMailTemplates = allMailTemplate.ToList();
            if (view == Constants.DASHBOARD_ORDER_VIEW_BY_WEEK)
            {
                return await Task.Run(() => getMailHistoryByWeek(callHistories, start, end, listOfMailTemplates));
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_MONTH)
            {
                return await Task.Run(() => getMailHistoryByMonth(callHistories, start, end, listOfMailTemplates));
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_YEAR)
            {
                return await Task.Run(() => getMailHistoryByYear(callHistories, start, end, listOfMailTemplates));
            }
            else if (view == Constants.DASHBOARD_ORDER_VIEW_BY_DAY)
            {
                return await Task.Run(() => getMailHistoryByDay(callHistories, start, end, listOfMailTemplates));
            }
            else
            {
                return await Task.Run(() => getMailHistoryByDay(callHistories, start, end, listOfMailTemplates));
            }

        }

        private BarChart getOrderByDay(IEnumerable<DTO_OrderSimplifiedModelWithStartAndEndDate> orders, DateTime start, DateTime end)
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

        private BarChart getOrderByWeek(IEnumerable<DTO_OrderSimplifiedModelWithStartAndEndDate> orders, DateTime start, DateTime end)
        {
            BarChart barChart = new BarChart();
            barChart.Labels = new List<string>();
            barChart.Values = new List<object>();
            if (orders != null)
            {
                var entries = from F in orders
                              group F by new { Year = F.StartDate.Value.Year, Week = Math.Floor((decimal)F.StartDate.Value.DayOfYear / 7) } into FGroup
                              orderby FGroup.Key.Year, FGroup.Key.Week
                              select new
                              {
                                  Year = FGroup.Key.Year,
                                  Week = FGroup.Key.Week + 1,
                                  Count = FGroup.Count()
                              };
                var startYear = start.Year;
                var endYear = end.Year;
                // var startWeek = CommonHelper.GetIso8601WeekOfYear(start);
                // var endWeek = CommonHelper.GetIso8601WeekOfYear(end);
                for (int year = startYear; year <= endYear; year++)
                {
                    // Determine the start week for the current year
                    int currentStartWeek = year == startYear ? CommonHelper.GetIso8601WeekOfYear(start) : 1;
                    // Determine the end week for the current year
                    int currentEndWeek = year == endYear ? CommonHelper.GetIso8601WeekOfYear(end) : CommonHelper.GetLastIso8601WeekNumberOfYear(year);

                    for (int week = currentStartWeek; week <= currentEndWeek; week++)
                    {
                        var records = entries.Where(x => x.Week == week && x.Year == year);
                        barChart.Labels.Add($"Week-{week}-{year}");
                        barChart.Values.Add(records.Sum(x => x.Count));
                    }
                }

            }
            return barChart;
        }

        private BarChart getOrderByMonth(IEnumerable<DTO_OrderSimplifiedModelWithStartAndEndDate> orders, DateTime start, DateTime end)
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
                    // Determine the start month for the current year
                    int currentStartMonth = year == startYear ? start.Month : 1;
                    // Determine the end month for the current year
                    int currentEndMonth = year == endYear ? end.Month : 12;
                    for (int month = currentStartMonth; month <= currentEndMonth; month++)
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

        private BarChart getOrderByYear(IEnumerable<DTO_OrderSimplifiedModelWithStartAndEndDate> orders, DateTime start, DateTime end)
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

        /* Get Lead Call history By view type, for status group */
        private List<RecordsByStatus> getLeadsCallHistoryByDay(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<LeadStatus> leadStatuses)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var allDays = CommonHelper.GetAllBetweenDates(start, end);
                foreach (var day in allDays)
                {
                    RecordsByStatus recordsByStatus = new RecordsByStatus();
                    var records = leadsCallHistories.Where(x => x.Date.Date == day.Date);
                    recordsByStatus.Label = day.ToString("dd.MM.yyyy");
                    recordsByStatus.Values = leadStatuses.Select(ls => new RecordsCountByStatus
                    {
                        Total = records.Count(ch => (ch.StatusAfter ?? 0) == ls.Id),
                        Status = ls.Id,
                        StatusName = ls.Name ?? "Status not set",
                        StatusColor = ls.Color ?? "#808080"
                    }).OrderBy(x => x.Status).ToList();
                    result.Add(recordsByStatus);
                }
            }
            return result;
        }

        private List<RecordsByStatus> getLeadsCallHistoryByWeek(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<LeadStatus> leadStatuses)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var entries = from F in leadsCallHistories
                              group F by new { Year = F.Date.Year, Week = Math.Floor((decimal)F.Date.DayOfYear / 7) } into FGroup
                              orderby FGroup.Key.Year, FGroup.Key.Week
                              select new
                              {
                                  Year = FGroup.Key.Year,
                                  Week = FGroup.Key.Week + 1,
                                  callHistories = FGroup.ToList()
                              };
                var startYear = start.Year;
                var endYear = end.Year;
                // var startWeek = CommonHelper.GetIso8601WeekOfYear(start);
                // var endWeek = CommonHelper.GetIso8601WeekOfYear(end);
                for (int year = startYear; year <= endYear; year++)
                {
                    // Determine the start week for the current year
                    int currentStartWeek = year == startYear ? CommonHelper.GetIso8601WeekOfYear(start) : 1;
                    // Determine the end week for the current year
                    int currentEndWeek = year == endYear ? CommonHelper.GetIso8601WeekOfYear(end) : CommonHelper.GetLastIso8601WeekNumberOfYear(year);
                    for (int week = currentStartWeek; week <= currentEndWeek; week++)
                    {
                        RecordsByStatus recordsByStatus = new RecordsByStatus();
                        var records = entries.Where(x => x.Week == week && x.Year == year);
                        var callHistories = records.SelectMany(x => x.callHistories).ToList();
                        recordsByStatus.Label = $"Wk-{week}-{year % 100}";
                        recordsByStatus.Values = leadStatuses.Select(ls => new RecordsCountByStatus
                        {
                            Total = callHistories.Count(ch => (ch.StatusAfter ?? 0) == ls.Id),
                            Status = ls.Id,
                            StatusName = ls.Name ?? "Status not set",
                            StatusColor = ls.Color ?? "#808080"
                        }).OrderBy(x => x.Status).ToList();
                        result.Add(recordsByStatus);
                    }
                }

            }
            return result;
        }

        private List<RecordsByStatus> getLeadsCallHistoryByMonth(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<LeadStatus> leadStatuses)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;

                for (int year = startYear; year <= endYear; year++)
                {
                    // Determine the start month for the current year
                    int currentStartMonth = year == startYear ? start.Month : 1;
                    // Determine the end month for the current year
                    int currentEndMonth = year == endYear ? end.Month : 12;
                    for (int month = currentStartMonth; month <= currentEndMonth; month++)
                    {
                        RecordsByStatus recordsByStatus = new RecordsByStatus();
                        var records = leadsCallHistories.Where(x => x.Date.Year == year && x.Date.Month == month);
                        var culture = CultureInfo.CreateSpecificCulture("no");
                        recordsByStatus.Label = $"{culture.DateTimeFormat.GetAbbreviatedMonthName(month)}.{year % 100}";
                        recordsByStatus.Values = leadStatuses.Select(ls => new RecordsCountByStatus
                        {
                            Total = records.Count(ch => (ch.StatusAfter ?? 0) == ls.Id),
                            Status = ls.Id,
                            StatusName = ls.Name ?? "Status not set",
                            StatusColor = ls.Color ?? "#808080"
                        }).OrderBy(x => x.Status).ToList();
                        result.Add(recordsByStatus);
                    }
                }
            }
            return result;
        }

        private List<RecordsByStatus> getLeadsCallHistoryByYear(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<LeadStatus> leadStatuses)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;

                for (int year = startYear; year <= endYear; year++)
                {
                    RecordsByStatus recordsByStatus = new RecordsByStatus();
                    var records = leadsCallHistories.Where(x => x.Date.Year == year);
                    recordsByStatus.Label = "" + year;
                    recordsByStatus.Values = leadStatuses.Select(ls => new RecordsCountByStatus
                    {
                        Total = records.Count(ch => (ch.StatusAfter ?? 0) == ls.Id),
                        Status = ls.Id,
                        StatusName = ls.Name ?? "Status not set",
                        StatusColor = ls.Color ?? "#808080"
                    }).OrderBy(x => x.Status).ToList();
                    result.Add(recordsByStatus);
                }
            }
            return result;
        }

        /* Get Lead Call history By view type, for user group */
        private List<RecordsByStatus> getLeadsCallHistoryByUserByDay(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<DTO_UserSimplifiedModel> listOfUsers)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var allDays = CommonHelper.GetAllBetweenDates(start, end);
                foreach (var day in allDays)
                {
                    RecordsByStatus recordsByStatus = new RecordsByStatus();
                    var records = leadsCallHistories.Where(x => x.Date.Date == day.Date);
                    recordsByStatus.Label = day.ToString("dd.MM.yyyy");
                    recordsByStatus.Values = listOfUsers.Select(user => new RecordsCountByStatus
                    {
                        Total = records.Count(ch => ch.UserId == user.Id),
                        Status = user.Id,
                        StatusName = user.Name ?? "No name",
                        StatusColor = user.Color ?? "#808080"
                    }).OrderBy(x => x.Status).ToList();
                    result.Add(recordsByStatus);
                }
            }
            return result;
        }

        private List<RecordsByStatus> getLeadsCallHistoryByUserByWeek(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<DTO_UserSimplifiedModel> listOfUsers)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var entries = from F in leadsCallHistories
                              group F by new { Year = F.Date.Year, Week = Math.Floor((decimal)F.Date.DayOfYear / 7) } into FGroup
                              orderby FGroup.Key.Year, FGroup.Key.Week
                              select new
                              {
                                  Year = FGroup.Key.Year,
                                  Week = FGroup.Key.Week + 1,
                                  callHistories = FGroup.ToList()
                              };
                var startYear = start.Year;
                var endYear = end.Year;
                // var startWeek = CommonHelper.GetIso8601WeekOfYear(start);
                // var endWeek = CommonHelper.GetIso8601WeekOfYear(end);
                for (int year = startYear; year <= endYear; year++)
                {
                    // Determine the start week for the current year
                    int currentStartWeek = year == startYear ? CommonHelper.GetIso8601WeekOfYear(start) : 1;
                    // Determine the end week for the current year
                    int currentEndWeek = year == endYear ? CommonHelper.GetIso8601WeekOfYear(end) : CommonHelper.GetLastIso8601WeekNumberOfYear(year);
                    for (int week = currentStartWeek; week <= currentEndWeek; week++)
                    {
                        RecordsByStatus recordsByStatus = new RecordsByStatus();
                        var records = entries.Where(x => x.Week == week && x.Year == year);
                        var callHistories = records.SelectMany(x => x.callHistories).ToList();
                        recordsByStatus.Label = $"Wk-{week}-{year % 100}";
                        recordsByStatus.Values = listOfUsers.Select(user => new RecordsCountByStatus
                        {
                            Total = callHistories.Count(ch => ch.UserId == user.Id),
                            Status = user.Id,
                            StatusName = user.Name ?? "No name",
                            StatusColor = user.Color ?? "#808080"
                        }).OrderBy(x => x.Status).ToList();
                        result.Add(recordsByStatus);
                    }
                }

            }
            return result;
        }

        private List<RecordsByStatus> getLeadsCallHistoryByUserByMonth(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<DTO_UserSimplifiedModel> listOfUsers)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;

                for (int year = startYear; year <= endYear; year++)
                {
                    // Determine the start month for the current year
                    int currentStartMonth = year == startYear ? start.Month : 1;
                    // Determine the end month for the current year
                    int currentEndMonth = year == endYear ? end.Month : 12;
                    for (int month = currentStartMonth; month <= currentEndMonth; month++)
                    {
                        RecordsByStatus recordsByStatus = new RecordsByStatus();
                        var records = leadsCallHistories.Where(x => x.Date.Year == year && x.Date.Month == month);
                        var culture = CultureInfo.CreateSpecificCulture("no");
                        recordsByStatus.Label = $"{culture.DateTimeFormat.GetAbbreviatedMonthName(month)}.{year % 100}";
                        recordsByStatus.Values = listOfUsers.Select(user => new RecordsCountByStatus
                        {
                            Total = records.Count(ch => ch.UserId == user.Id),
                            Status = user.Id,
                            StatusName = user.Name ?? "No name",
                            StatusColor = user.Color ?? "#808080"
                        }).OrderBy(x => x.Status).ToList();
                        result.Add(recordsByStatus);
                    }
                }
            }
            return result;
        }

        private List<RecordsByStatus> getLeadsCallHistoryByUserByYear(IEnumerable<CustomerCallHistoryReportResult> leadsCallHistories, DateTime start, DateTime end, List<DTO_UserSimplifiedModel> listOfUsers)
        {
            List<RecordsByStatus> result = new List<RecordsByStatus>();
            if (leadsCallHistories != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;

                for (int year = startYear; year <= endYear; year++)
                {
                    RecordsByStatus recordsByStatus = new RecordsByStatus();
                    var records = leadsCallHistories.Where(x => x.Date.Year == year);
                    recordsByStatus.Label = "" + year;
                    recordsByStatus.Values = listOfUsers.Select(user => new RecordsCountByStatus
                    {
                        Total = records.Count(ch => ch.UserId == user.Id),
                        Status = user.Id,
                        StatusName = user.Name ?? "No name",
                        StatusColor = user.Color ?? "#808080"
                    }).OrderBy(x => x.Status).ToList();
                    result.Add(recordsByStatus);
                }
            }
            return result;
        }

        /* Get Mail history by template id history By view type */
        private List<RecordsByMailTemplate> getMailHistoryByDay(IEnumerable<MailHistoryByMailTemplatesReportResult> mailhistories, DateTime start, DateTime end, List<MailTemplate> mailTemplates)
        {
            List<RecordsByMailTemplate> result = new List<RecordsByMailTemplate>();
            if (mailhistories != null)
            {
                var allDays = CommonHelper.GetAllBetweenDates(start, end);
                foreach (var day in allDays)
                {
                    List<string> templateColors = new List<string> { "#ff5733", "#4a7080", "#5733ff", "#ff33b8", "#b833ff", "#33ffb8", "#ffb833", "#ff33a6", "#a6ff33", "#33a6ff", "#ff3333", "#33ff33", "#3333ff", "#ff9933", "#9933ff" };
                    RecordsByMailTemplate recordsByTemplate = new RecordsByMailTemplate();
                    var records = mailhistories.Where(x => x.SentOn.Date == day.Date);
                    recordsByTemplate.Label = day.ToString("dd.MM.yyyy");
                    recordsByTemplate.Values = mailTemplates.Select((ls, index) => new RecordsCountByMailTemplate
                    {
                        Total = records.Count(ch => (ch.TemplateId) == ls.Id),
                        MailTemplate = ls.Id,
                        MailTemplateName = ls.Title ?? "Status not set",
                        MailTemplateColor = templateColors[index % templateColors.Count]
                    }).OrderBy(x => x.MailTemplate).ToList();
                    result.Add(recordsByTemplate);
                }
            }
            return result;
        }
        private List<RecordsByMailTemplate> getMailHistoryByWeek(IEnumerable<MailHistoryByMailTemplatesReportResult> mailhistories, DateTime start, DateTime end, List<MailTemplate> mailTemplates)
        {
            List<RecordsByMailTemplate> result = new List<RecordsByMailTemplate>();
            if (mailhistories != null)
            {
                var entries = from F in mailhistories
                              group F by new { Year = F.SentOn.Year, Week = Math.Floor((decimal)F.SentOn.DayOfYear / 7) } into FGroup
                              orderby FGroup.Key.Year, FGroup.Key.Week
                              select new
                              {
                                  Year = FGroup.Key.Year,
                                  Week = FGroup.Key.Week + 1,
                                  mailhistories = FGroup.ToList()
                              };
                var startYear = start.Year;
                var endYear = end.Year;
                // var startWeek = CommonHelper.GetIso8601WeekOfYear(start);
                // var endWeek = CommonHelper.GetIso8601WeekOfYear(end);
                for (int year = startYear; year <= endYear; year++)
                {
                    // Determine the start week for the current year
                    int currentStartWeek = year == startYear ? CommonHelper.GetIso8601WeekOfYear(start) : 1;
                    // Determine the end week for the current year
                    int currentEndWeek = year == endYear ? CommonHelper.GetIso8601WeekOfYear(end) : CommonHelper.GetLastIso8601WeekNumberOfYear(year);
                    for (int week = currentStartWeek; week <= currentEndWeek; week++)
                    {
                        List<string> templateColors = new List<string> { "#ff5733", "#4a7080", "#5733ff", "#ff33b8", "#b833ff", "#33ffb8", "#ffb833", "#ff33a6", "#a6ff33", "#33a6ff", "#ff3333", "#33ff33", "#3333ff", "#ff9933", "#9933ff" };
                        RecordsByMailTemplate recordsByTemplate = new RecordsByMailTemplate();
                        var records = entries.Where(x => x.Week == week && x.Year == year);
                        var mailHistories = records.SelectMany(x => x.mailhistories).ToList();
                        recordsByTemplate.Label = $"Wk-{week}-{year % 100}";
                        recordsByTemplate.Values = mailTemplates.Select((ls, index) => new RecordsCountByMailTemplate
                        {
                            Total = mailHistories.Count(ch => (ch.TemplateId) == ls.Id),
                            MailTemplate = ls.Id,
                            MailTemplateName = ls.Title ?? "Status not set",
                            MailTemplateColor = templateColors[index % templateColors.Count]
                        }).OrderBy(x => x.MailTemplate).ToList();
                        result.Add(recordsByTemplate);
                    }
                }

            }
            return result;
        }

        private List<RecordsByMailTemplate> getMailHistoryByMonth(IEnumerable<MailHistoryByMailTemplatesReportResult> mailhistories, DateTime start, DateTime end, List<MailTemplate> mailTemplates)
        {
            List<RecordsByMailTemplate> result = new List<RecordsByMailTemplate>();
            if (mailhistories != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;

                for (int year = startYear; year <= endYear; year++)
                {
                    // Determine the start month for the current year
                    int currentStartMonth = year == startYear ? start.Month : 1;
                    // Determine the end month for the current year
                    int currentEndMonth = year == endYear ? end.Month : 12;
                    for (int month = currentStartMonth; month <= currentEndMonth; month++)
                    {
                        List<string> templateColors = new List<string> { "#ff5733", "#4a7080", "#5733ff", "#ff33b8", "#b833ff", "#33ffb8", "#ffb833", "#ff33a6", "#a6ff33", "#33a6ff", "#ff3333", "#33ff33", "#3333ff", "#ff9933", "#9933ff" };
                        RecordsByMailTemplate recordsByMailTemplates = new RecordsByMailTemplate();
                        var records = mailhistories.Where(x => x.SentOn.Year == year && x.SentOn.Month == month);
                        var culture = CultureInfo.CreateSpecificCulture("no");
                        recordsByMailTemplates.Label = $"{culture.DateTimeFormat.GetAbbreviatedMonthName(month)}.{year % 100}";
                        recordsByMailTemplates.Values = mailTemplates.Select((ls, index) => new RecordsCountByMailTemplate
                        {
                            Total = mailhistories.Count(ch => (ch.TemplateId) == ls.Id),
                            MailTemplate = ls.Id,
                            MailTemplateName = ls.Title ?? "Status not set",
                            MailTemplateColor = templateColors[index % templateColors.Count]
                        }).OrderBy(x => x.MailTemplate).ToList();
                        result.Add(recordsByMailTemplates);
                    }
                }
            }
            return result;
        }

        private List<RecordsByMailTemplate> getMailHistoryByYear(IEnumerable<MailHistoryByMailTemplatesReportResult> mailhistories, DateTime start, DateTime end, List<MailTemplate> mailTemplates)
        {
            List<RecordsByMailTemplate> result = new List<RecordsByMailTemplate>();
            if (mailhistories != null)
            {
                var startYear = start.Year;
                var endYear = end.Year;

                for (int year = startYear; year <= endYear; year++)
                {
                    List<string> templateColors = new List<string> { "#ff5733", "#4a7080", "#5733ff", "#ff33b8", "#b833ff", "#33ffb8", "#ffb833", "#ff33a6", "#a6ff33", "#33a6ff", "#ff3333", "#33ff33", "#3333ff", "#ff9933", "#9933ff" };
                    RecordsByMailTemplate recordsByMailTemplates = new RecordsByMailTemplate();
                    var records = mailhistories.Where(x => x.SentOn.Year == year);
                    recordsByMailTemplates.Label = "" + year;
                    recordsByMailTemplates.Values = mailTemplates.Select((ls, index) => new RecordsCountByMailTemplate
                    {
                        Total = mailhistories.Count(ch => (ch.TemplateId) == ls.Id),
                        MailTemplate = ls.Id,
                        MailTemplateName = ls.Title ?? "Status not set",
                        MailTemplateColor = templateColors[index % templateColors.Count]
                    }).OrderBy(x => x.MailTemplate).ToList();
                    result.Add(recordsByMailTemplates);
                }
            }
            return result;
        }

        // FROM NOSO!
        public async Task<NosoDashboardWrapper> GetDashboardForTopCustomer()
        {
            NosoDashboardWrapper dashboardWrapper = new NosoDashboardWrapper();
            var allCustomers = await _customersRepository.GetAll();
            var allOrders = await _ordersRepository.GetAll();
            var allCurrencies = await _currenciesRepository.GetAll();
            var allExchangeRates = await _exchangeRatesRepository.GetAll();
            var allInvoiceItems = await _invoiceItemRepository.GetAll();
            dashboardWrapper.TopCustomers = await getTopCustomers(allCustomers.ToList(), allOrders.ToList(), allExchangeRates.ToList(), allCurrencies.ToList(), allInvoiceItems.ToList());
            dashboardWrapper.TurnOverThisMonth = null;
            dashboardWrapper.Orders = await getStoreSalesOrder(allInvoiceItems.ToList());
            return dashboardWrapper;
        }

        private async Task<List<NosoDashboardChartResult>> getTopCustomers(List<Customer> customers, List<Order> orders,
            List<Currency> exchangeRates, List<CurrencyList> allCurrencies, List<InvoiceItem> allInvoiceItems)
        {
            List<NosoDashboardChartResult> chartResults = new List<NosoDashboardChartResult>();
            var invoicesList = await _invoicesRepository.GetMultiple(x => x.Customer_Id != null
            && x.Invoice_Date != null
            && x.Invoice_Date.Value.Year == DateTime.Now.Year
            && x.Status == Constants.INVOICE_STATUS_COMPLETED);

            var invoices = invoicesList.OrderByDescending(x => x.Grand_Total).ToList();

            var groupedByCustomerList = invoices.GroupBy(x => x.Customer_Id).ToList();
            foreach (var groupedByCustomer in groupedByCustomerList)
            {
                var customerObj = customers.FirstOrDefault(x => x.Id == groupedByCustomer.Key);
                if (customerObj != null)
                {
                    var constructedInvoices = await _turnOverReportServices.ConstructInvoiceModel(groupedByCustomer.ToList(), allInvoiceItems, new List<CustomerIndustry>(), new List<CustomerPriority>());
                    var overallResultForInvoices = _turnOverReportServices.ConstructTurnOverReportModelForReports(constructedInvoices);
                    NosoDashboardChartResult result = new NosoDashboardChartResult();
                    result.Name = customerObj.Name;
                    result.Value = overallResultForInvoices.TotalTurnover;
                    /* foreach (var item in groupedByCustomer)
                    {
                        result.Value = result.Value + getInvoiceValue(item, orders, exchangeRates, allCurrencies);
                    } */
                    chartResults.Add(result);
                }
            }
            return chartResults.OrderByDescending(x => x.Value).Take(10).ToList();
        }

        private decimal getInvoiceValue(Invoice invoice, List<Order> orders, List<Currency> exchangeRates, List<CurrencyList> allCurrencies)
        {
            var orderObj = orders.FirstOrDefault(x => x.Id == invoice.Order_Id);
            int currencyId = 0;
            if (orderObj != null && orderObj.InvoiceCurrencyId != null)
            {
                currencyId = (int)orderObj.InvoiceCurrencyId;
            }

            var currencyObj = allCurrencies.FirstOrDefault(x => x.Id == currencyId);
            var currencyName = "NOK";
            if (currencyObj != null)
            {
                currencyName = currencyObj.Name;
            }

            decimal? exchangeRate = 1;
            if (currencyName != "NOK")
            {
                exchangeRate = invoice.CurrencyRate;
            }
            var totalSum = invoice.Total_Sum ?? 0;
            decimal invoiceValue = totalSum * (decimal)exchangeRate;
            return invoiceValue;
        }

        private async Task<List<NosoDashboardOrderStoreResult>> getStoreSalesOrder(List<InvoiceItem> allInvoiceItems)
        {
            var getOrders = await _ordersRepository.GetAll();
            var allCurrencies = await _currenciesRepository.GetAll();
            var allExchangeRates = await _exchangeRatesRepository.GetAll();
            List<NosoDashboardOrderStoreResult> chartResults = new List<NosoDashboardOrderStoreResult>();
            var firstMonthObj = DateTime.Now.AddMonths(-2);
            var firstMonth = await getThisMonthTurnOverBySaleWebOrders(getOrders.ToList(), allExchangeRates.ToList(), allCurrencies.ToList(), firstMonthObj.Month, allInvoiceItems);
            chartResults.Add(firstMonth);

            var secondMonthObj = DateTime.Now.AddMonths(-1);
            var secondMonth = await getThisMonthTurnOverBySaleWebOrders(getOrders.ToList(), allExchangeRates.ToList(), allCurrencies.ToList(), secondMonthObj.Month, allInvoiceItems);
            chartResults.Add(secondMonth);

            var thirdMonthObj = DateTime.Now.AddMonths(0);
            var thirdMonth = await getThisMonthTurnOverBySaleWebOrders(getOrders.ToList(), allExchangeRates.ToList(), allCurrencies.ToList(), thirdMonthObj.Month, allInvoiceItems);
            chartResults.Add(thirdMonth);

            return chartResults;
        }

        private async Task<NosoDashboardOrderStoreResult> getThisMonthTurnOverBySaleWebOrders(List<Order> orders,
           List<Currency> exchangeRates, List<CurrencyList> allCurrencies, int month, List<InvoiceItem> allInvoiceItems)
        {
            var invoiceList = await _invoicesRepository.GetMultiple(x => x.Invoice_Date != null
            && x.Invoice_Date.Value.Year == DateTime.Now.Year
            && x.Invoice_Date.Value.Month == month
            && x.Status == Constants.INVOICE_STATUS_COMPLETED);

            var invoices = invoiceList.ToList();

            NosoDashboardOrderStoreResult result = new NosoDashboardOrderStoreResult();
            var culture = CultureInfo.CreateSpecificCulture("no-nb");
            result.Name = culture.DateTimeFormat.GetAbbreviatedMonthName(month);

            invoices.Select(x => x.Order_Id);

            var storeOrders = orders.Where(x => x.StoreSales == true).Select(x => x.Id).ToList();
            var webOrders = orders.Where(x => x.StoreSales == true).Select(x => x.Id).ToList();

            var storeInvoices = invoices.Where(x => storeOrders.Contains(x.Order_Id)).ToList();

            var storeConstructedInvoices = await _turnOverReportServices.ConstructInvoiceModel(storeInvoices, allInvoiceItems, new List<CustomerIndustry>(), new List<CustomerPriority>());
            var overallResultForStoreInvoices = _turnOverReportServices.ConstructTurnOverReportModelForReports(storeConstructedInvoices);
            result.Store = overallResultForStoreInvoices.TotalTurnover;


            var webInvoices = invoices.Where(x => webOrders.Contains(x.Order_Id)).ToList();
            var webConstructedInvoices = await _turnOverReportServices.ConstructInvoiceModel(webInvoices, allInvoiceItems, new List<CustomerIndustry>(), new List<CustomerPriority>());
            var overallResultForWebInvoices = _turnOverReportServices.ConstructTurnOverReportModelForReports(webConstructedInvoices);
            result.Web = overallResultForWebInvoices.TotalTurnover;

            return result;
        }
    }
}
