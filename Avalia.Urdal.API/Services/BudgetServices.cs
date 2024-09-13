using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Charts;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class BudgetServices : IBudgetServices
    {
        private readonly IDBRepository<Budget> _budgetsRepository;
        private readonly IMapper _mapper;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<OrderBalance> _orderBalanceRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<WorkType> _workTypeRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<Project> _projectRepository;
        public BudgetServices(IDBRepository<Budget> budgetsRepository,
            IMapper mapper,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderBalance> orderBalanceRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<WorkType> workTypeRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<Project> projectRepository)
        {
            _budgetsRepository = budgetsRepository;
            _mapper = mapper;
            _ordersRepository = ordersRepository;
            _invoicesRepository = invoicesRepository;
            _usersRepository = usersRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _hoursRepository = hoursRepository;
            _workTypeRepository = workTypeRepository;
            _systemConfigRepository = systemConfigRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _projectRepository = projectRepository;
            _orderBalanceRepository = orderBalanceRepository;
        }

        public async Task<BudgetViewModel> GetView(int module, int id, int year)
        {
            return await getProjectBudgetResult(module, id, year);
        }

        public async Task<Budget_ChartJsonData> GetDashboardData(int module, int id, int year)
        {
            var viewObj = await GetView(module, id, year);

            Budget_ChartJsonData budget_ChartJsonData = new Budget_ChartJsonData();
            budget_ChartJsonData.sum_budget = (viewObj.Quarter1 ?? 0) + (viewObj.Quarter2 ?? 0) + (viewObj.Quarter3 ?? 0) + (viewObj.Quarter4 ?? 0);
            budget_ChartJsonData.sum_earning = viewObj.Quarter1_TotalInvoiceExVat + viewObj.Quarter2_TotalInvoiceExVat + viewObj.Quarter3_TotalInvoiceExVat + viewObj.Quarter4_TotalInvoiceExVat;
            budget_ChartJsonData.categories = new List<string>() { "Q1", "Q2", "Q3", "Q4" };
            budget_ChartJsonData.series = new List<Base_Chart_SeriesData>();
            budget_ChartJsonData.series.Add(new Base_Chart_SeriesData() { name = "message.budget.budget", data = new List<decimal> { viewObj.Quarter1 ?? 0, viewObj.Quarter2 ?? 0, viewObj.Quarter3 ?? 0, viewObj.Quarter4 ?? 0 } });
            budget_ChartJsonData.series.Add(new Base_Chart_SeriesData() { name = "message.products.earning", data = new List<decimal> { viewObj.Quarter1_TotalInvoiceExVat, viewObj.Quarter2_TotalInvoiceExVat, viewObj.Quarter3_TotalInvoiceExVat, viewObj.Quarter4_TotalInvoiceExVat } });

            return budget_ChartJsonData;
        }

        public async Task<BudgetViewModel> GetProjectsBudgetDashboardOverview(int year)
        {
            BudgetViewModel viewModel = new BudgetViewModel();
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@year", year);
            var result = await _dBProcedureRepository.GetProjectsBudgetDashboardOverview(parameters);
            if (result != null)
            {
                viewModel = _mapper.Map<BudgetViewModel>(result);
                if (result.InvoiceResultByQuarter != null && result.InvoiceResultByQuarter.Count > 0)
                {
                    foreach (var item in result.InvoiceResultByQuarter)
                    {
                        switch (item.Quarter)
                        {
                            case 1:
                                viewModel.Quarter1_TotalInvoiceExVat = item.QuarterTotalValue ?? 0;
                                break;
                            case 2:
                                viewModel.Quarter2_TotalInvoiceExVat = item.QuarterTotalValue ?? 0;
                                break;
                            case 3:
                                viewModel.Quarter3_TotalInvoiceExVat = item.QuarterTotalValue ?? 0;
                                break;
                            case 4:
                                viewModel.Quarter4_TotalInvoiceExVat = item.QuarterTotalValue ?? 0;
                                break;
                        }
                    }
                }

                if (result.CostResultByQuarter != null && result.CostResultByQuarter.Count > 0)
                {
                    foreach (var item in result.CostResultByQuarter)
                    {
                        switch (item.Quarter)
                        {
                            case 1:
                                viewModel.Quarter1_TotalCost = item.QuarterTotalValue ?? 0;
                                break;
                            case 2:
                                viewModel.Quarter2_TotalCost = item.QuarterTotalValue ?? 0;
                                break;
                            case 3:
                                viewModel.Quarter3_TotalCost = item.QuarterTotalValue ?? 0;
                                break;
                            case 4:
                                viewModel.Quarter4_TotalCost = item.QuarterTotalValue ?? 0;
                                break;
                        }
                    }
                }

                if (result.HourCostResultByQuarter != null && result.HourCostResultByQuarter.Count > 0)
                {
                    foreach (var item in result.HourCostResultByQuarter)
                    {
                        switch (item.Quarter)
                        {
                            case 1:
                                viewModel.Quarter1_TotalCost += item.QuarterTotalValue ?? 0;
                                break;
                            case 2:
                                viewModel.Quarter2_TotalCost += item.QuarterTotalValue ?? 0;
                                break;
                            case 3:
                                viewModel.Quarter3_TotalCost += item.QuarterTotalValue ?? 0;
                                break;
                            case 4:
                                viewModel.Quarter4_TotalCost += item.QuarterTotalValue ?? 0;
                                break;
                        }
                    }
                }
            }
            try
            {
                var quarterProjects = await _projectRepository.GetMultiple(x => x.BudgetType == Constants.BUDGET_TYPE_QUARTERLY);
                var quarterProjectIds = quarterProjects.ToList().Select(x => x.Id);
                var yearProjectBudgets = await _budgetsRepository.GetMultiple(x => x.ProjectId != null && quarterProjectIds.Contains((int)x.ProjectId) && x.Year == year);
                viewModel.ProjectIds = yearProjectBudgets.ToList().Where(x => x.ProjectId != null).Select(x => (int)x.ProjectId).ToList();
            }
            catch (Exception e) { }

            return viewModel;
        }
        public async Task<IEnumerable<BudgetViewModelWithAndProjectName>> GetBudgetReportResult(BudgetReportFilter filterModel)
        {
            List<BudgetViewModelWithAndProjectName> budgetViews = new List<BudgetViewModelWithAndProjectName>();
            var allProjects = await _projectRepository.GetAllWithProjection<DTO_ProjectPropertiesForBudgetModel>();
            // var budgetYear = DateTime.Now.Year;
            var module = (int)ModuleIdConstants.PROJECT;
            if (filterModel != null)
            {
                if (filterModel.ProjectLead_Id != null && filterModel.ProjectLead_Id != 0) allProjects = allProjects.Where(x => x.ProjectLead_Id == filterModel.ProjectLead_Id);
                // if (filterModel.DateFrom != null) budgetYear = filterModel.DateFrom.Value.Year;
            }
            if (allProjects != null && allProjects.Any())
            {
                var users = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

                foreach (DTO_ProjectPropertiesForBudgetModel project in allProjects)
                {
                    var projectBudgetView = await getProjectBudgetResult(module, project.Id, filterModel.Year);
                    if (projectBudgetView != null && projectBudgetView.ProjectId > 0)
                    {
                        var projectBudget = _mapper.Map<BudgetViewModelWithAndProjectName>(projectBudgetView);
                        projectBudget.ProjectId = project.Id;
                        projectBudget.ProjectNumberWithName = project.Number != 0 ? $"{project.Number} - {project.Name}" : project.Name;

                        if (project.ProjectLead_Id != null && project.ProjectLead_Id > 0)
                        {
                            var projectLeadObj = users.FirstOrDefault(x => x.Id == project.ProjectLead_Id);
                            if (projectLeadObj != null)
                            {
                                projectBudget.ProjectLeaderName = projectLeadObj.Name;
                            }
                        }
                        
                        budgetViews.Add(projectBudget);
                    }
                }
            }
            return budgetViews;
        }
        private async Task<BudgetViewModel> getProjectBudgetResult(int module, int id, int year) // , BudgetReportFilter filterModel = null
        {
            BudgetViewModel viewModel = new BudgetViewModel();
            if (module == (int)ModuleIdConstants.PROJECT)
            {
                var obj = await _budgetsRepository.GetSingle(x => x.ProjectId != null && x.ProjectId == id && x.Year == year);
                if (obj != null)
                {
                    viewModel = _mapper.Map<BudgetViewModel>(obj);

                    // var orders = await _ordersRepository.GetMultiple(x => x.Project_Id != null && x.Project_Id == id);
                    var orders = await _ordersRepository.GetMultipleWithProjection<DTO_OrderPropertiesForBudgetModel>(x => x.Project_Id != null && x.Project_Id == id);
                    if (orders != null && orders.Count() > 0)
                    {
                        var orderIds = orders.Select(x => x.Id);
                        // var invoices = await _invoicesRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
                        var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoicePropertiesForBudgetModel>(x => orderIds.Contains(x.Order_Id));
                        /*if (filterModel != null)
                        {
                            if (filterModel.DateFrom != null) invoices = invoices.Where(x => x.Invoice_Date >= filterModel.DateFrom.Value);
                            if (filterModel.DateTill != null) invoices = invoices.Where(x => x.Invoice_Date <= filterModel.DateTill.Value);
                        }*/
                        if (invoices != null && invoices.Count() > 0)
                        {
                            DateTime startDate = DateTime.Now;
                            DateTime endDate = DateTime.Now;
                            //calculate Q1 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q1", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if (currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter1_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                            //calculate Q2 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q2", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if (currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter2_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                            //calculate Q3 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q3", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if (currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter3_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                            //calculate Q4 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q4", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if (currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter4_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                        }

                        // order overview prodcts and hours total costs grouped by quarter
                        var ordersOverviewProductsAndHours = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderlinePropertiesForBudgetModel>(x => orderIds.Contains(x.Order_Id)
                            && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                            && x.Parent_Row == null || x.Parent_Row == 0);
                        List<int> overviewHoursIds = ordersOverviewProductsAndHours.Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR).Select(x => x.Entry_Id).ToList();
                        /*if (filterModel != null)
                        {
                            if (filterModel.DateFrom != null) ordersOverviewProductsAndHours = ordersOverviewProductsAndHours.Where(x => x.Created_On >= filterModel.DateFrom.Value);
                            if (filterModel.DateTill != null) ordersOverviewProductsAndHours = ordersOverviewProductsAndHours.Where(x => x.Created_On <= filterModel.DateTill.Value);
                        }*/
                        if (ordersOverviewProductsAndHours != null && ordersOverviewProductsAndHours.Count() > 0)
                        {
                            DateTime startDate = DateTime.Now;
                            DateTime endDate = DateTime.Now;
                            //calculate Q1 costs 
                            {
                                CommonHelper.SetQuarterDates("Q1", year, out startDate, out endDate);
                                var currentQuarterProductsAndHours = ordersOverviewProductsAndHours.Where(x => x.Created_On != null && x.Created_On >= startDate && x.Created_On <= endDate);
                                if (currentQuarterProductsAndHours != null && currentQuarterProductsAndHours.Count() > 0)
                                {
                                    viewModel.Quarter1_TotalCost = currentQuarterProductsAndHours.Sum(x => x.Cost ?? 0);
                                }
                            }
                            //calculate Q2 costs 
                            {
                                CommonHelper.SetQuarterDates("Q2", year, out startDate, out endDate);
                                var currentQuarterProductsAndHours = ordersOverviewProductsAndHours.Where(x => x.Created_On != null && x.Created_On >= startDate && x.Created_On <= endDate);
                                if (currentQuarterProductsAndHours != null && currentQuarterProductsAndHours.Count() > 0)
                                {
                                    viewModel.Quarter2_TotalCost = currentQuarterProductsAndHours.Sum(x => x.Cost ?? 0);
                                }
                            }
                            //calculate Q3 costs 
                            {
                                CommonHelper.SetQuarterDates("Q3", year, out startDate, out endDate);
                                var currentQuarterProductsAndHours = ordersOverviewProductsAndHours.Where(x => x.Created_On != null && x.Created_On >= startDate && x.Created_On <= endDate);
                                if (currentQuarterProductsAndHours != null && currentQuarterProductsAndHours.Count() > 0)
                                {
                                    viewModel.Quarter3_TotalCost = currentQuarterProductsAndHours.Sum(x => x.Cost ?? 0);
                                }
                            }
                            //calculate Q4 costs 
                            {
                                CommonHelper.SetQuarterDates("Q4", year, out startDate, out endDate);
                                var currentQuarterProductsAndHours = ordersOverviewProductsAndHours.Where(x => x.Created_On != null && x.Created_On >= startDate && x.Created_On <= endDate);
                                if (currentQuarterProductsAndHours != null && currentQuarterProductsAndHours.Count() > 0)
                                {
                                    viewModel.Quarter4_TotalCost = currentQuarterProductsAndHours.Sum(x => x.Cost ?? 0);
                                }
                            }
                        }

                        // Calculate hours cost that are not added into order overview yet
                        var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                        bool getHourCostFromEmployee = systemConfig != null ? systemConfig.Get_Hour_Cost_From_Employee : false;
                        var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithCostPerHour>();
                        var allWorkTypes = await _workTypeRepository.GetAll();
                        // var ordersHours = await _hoursRepository.GetMultiple(x => x.Order_Id != null && x.Invoice_Id == null && !overviewHoursIds.Contains(x.Id) && orderIds.Contains(x.Order_Id ?? 0) && x.To_Invoice != null && x.To_Invoice != 0);
                        var ordersHours = await _hoursRepository.GetMultipleWithProjection<DTO_HourPropertiesForBudgetModel>(x => x.Order_Id != null && x.Invoice_Id == null && !overviewHoursIds.Contains(x.Id) && orderIds.Contains(x.Order_Id ?? 0) && x.To_Invoice != null && x.To_Invoice != 0);
                        /*if (filterModel != null)
                        {
                            if (filterModel.DateFrom != null) ordersHours = ordersHours.Where(x => x.Start_Date >= filterModel.DateFrom.Value);
                            if (filterModel.DateTill != null) ordersHours = ordersHours.Where(x => x.Start_Date <= filterModel.DateTill.Value);
                        }*/
                        if (ordersHours != null && ordersHours.Count() > 0)
                        {
                            DateTime startDate = DateTime.Now;
                            DateTime endDate = DateTime.Now;

                            //calculate Q1 costs 
                            {
                                CommonHelper.SetQuarterDates("Q1", year, out startDate, out endDate);
                                var currentQuarterHoursNotInOverview = ordersHours.Where(x => x.Start_Date != null && x.Start_Date >= startDate && x.Start_Date <= endDate);
                                if (currentQuarterHoursNotInOverview != null && currentQuarterHoursNotInOverview.Count() > 0)
                                {
                                    // Calculate total cost and add with exisitng total costs
                                    viewModel.Quarter1_TotalCost += GetHoursTotalCosts(currentQuarterHoursNotInOverview, allWorkTypes, allUsers, getHourCostFromEmployee, orders);
                                }
                            }

                            //calculate Q2 costs 
                            {
                                CommonHelper.SetQuarterDates("Q2", year, out startDate, out endDate);
                                var currentQuarterHoursNotInOverview = ordersHours.Where(x => x.Start_Date != null && x.Start_Date >= startDate && x.Start_Date <= endDate);
                                if (currentQuarterHoursNotInOverview != null && currentQuarterHoursNotInOverview.Count() > 0)
                                {
                                    // Calculate total cost and add with exisitng total costs
                                    viewModel.Quarter2_TotalCost += GetHoursTotalCosts(currentQuarterHoursNotInOverview, allWorkTypes, allUsers, getHourCostFromEmployee, orders);
                                }
                            }

                            //calculate Q3 costs 
                            {
                                CommonHelper.SetQuarterDates("Q3", year, out startDate, out endDate);
                                var currentQuarterHoursNotInOverview = ordersHours.Where(x => x.Start_Date != null && x.Start_Date >= startDate && x.Start_Date <= endDate);
                                if (currentQuarterHoursNotInOverview != null && currentQuarterHoursNotInOverview.Count() > 0)
                                {
                                    // Calculate total cost and add with exisitng total costs
                                    viewModel.Quarter3_TotalCost += GetHoursTotalCosts(currentQuarterHoursNotInOverview, allWorkTypes, allUsers, getHourCostFromEmployee, orders);
                                }
                            }

                            //calculate Q4 costs 
                            {
                                CommonHelper.SetQuarterDates("Q4", year, out startDate, out endDate);
                                var currentQuarterHoursNotInOverview = ordersHours.Where(x => x.Start_Date != null && x.Start_Date >= startDate && x.Start_Date <= endDate);
                                if (currentQuarterHoursNotInOverview != null && currentQuarterHoursNotInOverview.Count() > 0)
                                {
                                    // Calculate total cost and add with exisitng total costs
                                    viewModel.Quarter4_TotalCost += GetHoursTotalCosts(currentQuarterHoursNotInOverview, allWorkTypes, allUsers, getHourCostFromEmployee, orders);
                                }
                            }
                        }

                        // Get Orders Balances, group them by quarter and set
                        var orderBalances = await _orderBalanceRepository.GetMultiple(x => orderIds.Contains(x.OrderId));
                        /*if (filterModel != null)
                        {
                            if (filterModel.DateFrom != null) orderBalances = orderBalances.Where(x => x.Date >= filterModel.DateFrom.Value);
                            if (filterModel.DateTill != null) orderBalances = orderBalances.Where(x => x.Date <= filterModel.DateTill.Value);
                        }*/
                        if (orderBalances != null && orderBalances.Count() > 0)
                        {
                            DateTime startDate = DateTime.Now;
                            DateTime endDate = DateTime.Now;
                            //calculate Q1 costs 
                            {
                                CommonHelper.SetQuarterDates("Q1", year, out startDate, out endDate);
                                var currentQuarterSaleBalance = orderBalances.Where(x => x.Date != null && x.Date >= startDate && x.Date <= endDate);
                                if (currentQuarterSaleBalance != null && currentQuarterSaleBalance.Count() > 0)
                                {
                                    viewModel.Quarter1_TotalSaleBalance = currentQuarterSaleBalance.Sum(x => x.Sale ?? 0);
                                }
                            }
                            //calculate Q2 costs 
                            {
                                CommonHelper.SetQuarterDates("Q2", year, out startDate, out endDate);
                                var currentQuarterSaleBalance = orderBalances.Where(x => x.Date != null && x.Date >= startDate && x.Date <= endDate);
                                if (currentQuarterSaleBalance != null && currentQuarterSaleBalance.Count() > 0)
                                {
                                    viewModel.Quarter2_TotalSaleBalance = currentQuarterSaleBalance.Sum(x => x.Sale ?? 0);
                                }
                            }
                            //calculate Q3 costs 
                            {
                                CommonHelper.SetQuarterDates("Q3", year, out startDate, out endDate);
                                var currentQuarterSaleBalance = orderBalances.Where(x => x.Date != null && x.Date >= startDate && x.Date <= endDate);
                                if (currentQuarterSaleBalance != null && currentQuarterSaleBalance.Count() > 0)
                                {
                                    viewModel.Quarter3_TotalSaleBalance = currentQuarterSaleBalance.Sum(x => x.Sale ?? 0);
                                }
                            }
                            //calculate Q4 costs 
                            {
                                CommonHelper.SetQuarterDates("Q4", year, out startDate, out endDate);
                                var currentQuarterSaleBalance = orderBalances.Where(x => x.Date != null && x.Date >= startDate && x.Date <= endDate);
                                if (currentQuarterSaleBalance != null && currentQuarterSaleBalance.Count() > 0)
                                {
                                    viewModel.Quarter4_TotalSaleBalance = currentQuarterSaleBalance.Sum(x => x.Sale ?? 0);
                                }
                            }
                        }
                    }
                }
            }

            if (viewModel.UpdatedBy != null)
            {
                var userObj = await _usersRepository.GetById((int)viewModel.UpdatedBy);
                if (userObj != null)
                {
                    viewModel.UpdatedBy_Username = userObj.Name;
                }
            }

            return viewModel;
        }
        private decimal GetHoursTotalCosts(IEnumerable<DTO_HourPropertiesForBudgetModel> allHours, IEnumerable<WorkType> allWorkTypes, IEnumerable<DTO_UserSimplefiedModelWithCostPerHour> allUsers, bool getHourCostFromEmployee, IEnumerable<DTO_OrderPropertiesForBudgetModel> orders)
        {
            double hoursCost = 0;
            if (allHours != null && allHours.Count() > 0)
            {
                var hoursGroupedByOrderIds = allHours.GroupBy(x => x.Order_Id);
                if (hoursGroupedByOrderIds != null && hoursGroupedByOrderIds.Count() > 0)
                {
                    foreach (var hours in hoursGroupedByOrderIds)
                    {
                        float orderHourCostPrice = 0;
                        var order = orders.FirstOrDefault(x => x.Id == hours.Key);
                        if (order != null)
                        {
                            //if (order.IsHourlyBased == true)
                            //{
                            //    orderHourCostPrice = order.HourCostPrice ?? 0;
                            //    hoursCost = hours.Sum(x => (float)x.To_Invoice * orderHourCostPrice);
                            //}
                            //else
                            {
                                foreach (var hour in hours)
                                {
                                    if (getHourCostFromEmployee)
                                    {
                                        var userObj = allUsers.FirstOrDefault(x => x.Id == hour.User_Id);
                                        orderHourCostPrice = userObj != null && userObj.Cost_Per_Hour != null ? (float)userObj.Cost_Per_Hour : 0;
                                    }
                                    else
                                    {
                                        var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hour.Work_Id);
                                        if (workTypeObj != null)
                                        {
                                            orderHourCostPrice = workTypeObj.Price != null ? (float)workTypeObj.Price : 0;
                                        }
                                    }

                                    if (orderHourCostPrice != 0)
                                    {
                                        hoursCost = hoursCost + ((float)hour.To_Invoice * orderHourCostPrice);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return (decimal)hoursCost;
        }

    }
}
