using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Charts;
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
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<User> _usersRepository;
        public BudgetServices(IDBRepository<Budget> budgetsRepository,
            IMapper mapper,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<User> usersRepository)
        {
            _budgetsRepository = budgetsRepository;
            _mapper = mapper;
            _ordersRepository = ordersRepository;
            _invoicesRepository = invoicesRepository;
            _usersRepository = usersRepository;
        }

        public async Task<BudgetViewModel> GetView(int module, int id, int year)
        {
            BudgetViewModel viewModel = new BudgetViewModel();

            if (module == (int)ModuleIdConstants.PROJECT)
            {
                var obj = await _budgetsRepository.GetSingle(x => x.ProjectId != null && x.ProjectId == id && x.Year == year);
                if (obj != null)
                {
                    viewModel = _mapper.Map<BudgetViewModel>(obj);

                    var orders = await _ordersRepository.GetMultiple(x => x.Project_Id != null && x.Project_Id == id);
                    if (orders != null && orders.Count() > 0)
                    {
                        var orderIds = orders.Select(x => x.Id);
                        var invoices = await _invoicesRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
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

        public async Task<Budget_ChartJsonData> GetDashboardData(int module, int id, int year)
        {
            var viewObj = await GetView(module, id, year);

            Budget_ChartJsonData budget_ChartJsonData = new Budget_ChartJsonData();
            budget_ChartJsonData.sum_budget = (viewObj.Quarter1 ?? 0) + (viewObj.Quarter2 ?? 0) + (viewObj.Quarter3 ?? 0) + (viewObj.Quarter4 ?? 0);
            budget_ChartJsonData.sum_earning = viewObj.Quarter1_TotalInvoiceExVat + viewObj.Quarter2_TotalInvoiceExVat + viewObj.Quarter3_TotalInvoiceExVat + viewObj.Quarter4_TotalInvoiceExVat;
            budget_ChartJsonData.categories = new List<string>() { "Q1", "Q2", "Q3", "Q4" };
            budget_ChartJsonData.series = new List<Base_Chart_SeriesData>();
            budget_ChartJsonData.series.Add(new Base_Chart_SeriesData() { name = "budget", data = new List<decimal> { viewObj.Quarter1 ?? 0, viewObj.Quarter2 ?? 0, viewObj.Quarter3 ?? 0, viewObj.Quarter4 ?? 0} });
            budget_ChartJsonData.series.Add(new Base_Chart_SeriesData() { name = "earning", data = new List<decimal> { viewObj.Quarter1_TotalInvoiceExVat, viewObj.Quarter2_TotalInvoiceExVat, viewObj.Quarter3_TotalInvoiceExVat, viewObj.Quarter4_TotalInvoiceExVat } });

            return budget_ChartJsonData;
        }
        
    }
}
