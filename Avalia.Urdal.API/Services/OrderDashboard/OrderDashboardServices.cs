using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OrderDashboardServices : IOrderDashboardServices
    {
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<HourAddition> _houradditionRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderBalance> _orderBalanceRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<TripletexSupplierInvoice> _tripletexSupplierInvoicesRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<WorkType> _workTypeRepository;
        private readonly IDBRepository<Budget> _budgetRepository;
        private readonly IMapper _mapper;

        public OrderDashboardServices(
            IAuthServices authServices,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<HourAddition> houradditionRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderBalance> orderBalanceRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<TripletexSupplierInvoice> tripletexSupplierInvoicesRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<WorkType> workTypeRepository,
            IDBRepository<Budget> budgetRepository,
            IMapper mapper)
        {
            _orderOverviewRepository = orderOverviewRepository;
            _authServices = authServices;
            _projectRepository = projectRepository;
            _hoursRepository = hoursRepository;
            _houradditionRepository = houradditionRepository;
            _orderRepository = orderRepository;
            _orderBalanceRepository = orderBalanceRepository;
            _invoiceRepository = invoiceRepository;
            _tripletexSupplierInvoicesRepository = tripletexSupplierInvoicesRepository;
            _systemConfigRepository = systemConfigRepository;
            _usersRepository = usersRepository;
            _workTypeRepository = workTypeRepository;
            _budgetRepository = budgetRepository;
            _mapper = mapper;
        }

        public async Task<OrderDashboardWidgetChartResult> GetOrderWidgetChartResult(OrderDashboardRequest model)
        {

            var result = new OrderDashboardWidgetChartResult();
            result.Sales_Report = new List<DashboardChartResult>();

            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);

            List<string> dashboardPrefferedColumns = new List<string>();
            if (!string.IsNullOrEmpty(systemConfig.DashboardColumns))
            {
                dashboardPrefferedColumns = JsonConvert.DeserializeObject<List<string>>(systemConfig.DashboardColumns);
            }

            var allWorkTypes = await _workTypeRepository.GetAll();

            decimal totalBalanceCost = 0;
            decimal totalBalanceSale = 0;

            decimal expectedCost = 0;
            decimal expectedSale = 0;
            decimal expectedEarning = 0;
            decimal orderLinesToInvoice = 0;

            var orderIds = new List<int>();
            var ordersList = new List<DTO_OrderSimplifiedModelForOrderReport>();

            if (model.OrderId > 0)
            {
                orderIds.Add(model.OrderId);
                var orderObj = await _orderRepository.GetById(model.OrderId);
                if (orderObj != null)
                {
                    ordersList.Add(_mapper.Map<DTO_OrderSimplifiedModelForOrderReport>(orderObj));
                    expectedCost = orderObj.ExpectedCost ?? 0;
                    expectedSale = orderObj.ExpectedSale ?? 0;
                    expectedEarning = orderObj.ExpectedEarning ?? 0;
                }
            }
            else if (model.ProjectId > 0)
            {
                var ordersResult = await _orderRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModelForOrderReport>(x => x.Project_Id == model.ProjectId);
                ordersList = ordersResult.ToList();
                orderIds = ordersList.Select(x => x.Id).ToList();

                var projectObj = await _projectRepository.GetById(model.ProjectId);
                if (projectObj != null)
                {
                    expectedCost = projectObj.ExpectedCost ?? 0;
                    expectedSale = projectObj.ExpectedSale ?? 0;
                    expectedEarning = projectObj.ExpectedEarning ?? 0;
                    if (projectObj.BudgetType == Constants.BUDGET_TYPE_QUARTERLY)
                    {
                        expectedSale = 0;
                        expectedCost = 0;
                        expectedEarning = 0;

                        if (model.Year > 0)
                        {
                            var budget = await _budgetRepository.GetSingle(x => x.ProjectId == model.ProjectId && x.Year == model.Year);
                            if (budget != null)
                            {
                                expectedSale = (budget.NewSales ?? 0) + (budget.RestFromLastYear ?? 0);
                            }
                        }
                        else // all year
                        {
                            IEnumerable<Budget> budgets = await _budgetRepository.GetMultiple(x => x.ProjectId == model.ProjectId);
                            if (budgets != null && budgets.Any())
                            {
                                if (budgets.Count() == 1)
                                {
                                    var singleBudget = budgets.ToList()[0];
                                    expectedSale = (singleBudget.NewSales ?? 0) + (singleBudget.RestFromLastYear ?? 0);
                                }
                                else expectedSale = budgets.Sum(x => x.NewSales ?? 0);
                            }
                        }
                    }
                }
            }

            result.Sales_Report.Add(new DashboardChartResult()
            {
                Name = "expectedCost",
                Value = expectedCost,
                Order = 4
            });
            result.Sales_Report.Add(new DashboardChartResult()
            {
                Name = "expectedSale",
                Value = expectedSale,
                Order = 1
            });
            result.Sales_Report.Add(new DashboardChartResult()
            {
                Name = "expectedEarning",
                Value = expectedEarning,
                Order = 8
            });
            result.Sales_Report.Add(new DashboardChartResult()
            {
                Name = "expectedEarning",
                Value = expectedEarning,
                Order = 8
            });

            if (ordersList != null && ordersList.Any())
            {
                var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithCostPerHour>();
                // hours caluculation logics
                var hours = await _hoursRepository.GetMultiple(x => x.Order_Id != null && orderIds.Contains(x.Order_Id ?? 0) && x.Invoice_Id == null);
                if (hours != null && hours.Any())
                {
                    result.Hours_To_Approve = hours.Where(x => x.State == null || x.State == Constants.HOUR_STATE_NOT_DELIVERED || x.State == Constants.HOUR_STATE_DELIVERED).Sum(x => x.To_Invoice) ?? 0;
                    result.Hours_To_Invoice = hours.Where(x => x.State != null || x.State == Constants.HOUR_STATE_APPROVED && x.IsAddedToOverview != true).Sum(x => x.To_Invoice) ?? 0;
                }

                // order line logics
                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => orderIds.Contains(x.Order_Id)); // && x.Is_Excluded != true && x.Is_Excluded_From_Invoice != true

                if (orderOverviews != null && orderOverviews.Any())
                {
                    result.Orderlines_Invoiced = orderOverviews.Where(x => x.Invoice_Id != null && x.Sum_Ex_Vat != null).Sum(x => x.Sum_Ex_Vat ?? 0);
                    orderLinesToInvoice = orderOverviews.Where(x => x.Sum_Ex_Vat != null && x.Is_Excluded != true && x.Is_Excluded_From_Invoice != true).Sum(x => x.Sum_Ex_Vat ?? 0) - result.Orderlines_Invoiced;
                    result.Sales_Report.Add(new DashboardChartResult()
                    {
                        Name = "orderLinesToInvoice",
                        Value = orderLinesToInvoice,
                        Order = 11
                    });

                    result.Orderlines_To_Invoice = orderLinesToInvoice;
                }

                if (model.StartDate != null && model.EndDate != null)
                {
                    orderOverviews = orderOverviews.Where(x => x.Created_On != null && x.Created_On >= model.StartDate && x.Created_On <= model.EndDate);
                }
                else if (model.StartDate != null)
                {
                    orderOverviews = orderOverviews.Where(x => x.Created_On != null && x.Created_On >= model.StartDate);
                }
                else if (model.EndDate != null)
                {
                    orderOverviews = orderOverviews.Where(x => x.Created_On != null && x.Created_On <= model.EndDate);
                }

                // orders sales data calculation
                IEnumerable<TripletexSupplierInvoice> supplierInvoices = null;
                decimal supplierInvoicesERPCalculatedSum = 0;
                decimal sumOfSupplierInvoices = 0;
                if (model.ProjectId != 0)
                {
                    supplierInvoices = await _tripletexSupplierInvoicesRepository.GetMultiple(x => x.ProjectId != null && x.ProjectId == model.ProjectId);
                }
                else if (model.OrderId != 0)
                {
                    supplierInvoices = await _tripletexSupplierInvoicesRepository.GetMultiple(x => x.OrderId != null && x.OrderId == model.OrderId);
                }



                if (supplierInvoices != null && supplierInvoices.Any())
                {
                    if (model.StartDate != null || model.EndDate != null)
                    {
                        IEnumerable<TripletexSupplierInvoice> filteredSupplierInvoices = Enumerable.Empty<TripletexSupplierInvoice>();
                        foreach (var supplier in supplierInvoices)
                        {
                            if (!string.IsNullOrEmpty(supplier.InvoiceDate))
                            {
                                var supplierInvoiceDate = CommonHelper.ParseStringToDate(supplier.InvoiceDate, "yyyy-MM-dd");
                                if (supplierInvoiceDate != null)
                                {
                                    bool dateFilterSatisfied = false;
                                    if ((model.StartDate != null && model.EndDate != null && supplierInvoiceDate >= model.StartDate && supplierInvoiceDate <= model.EndDate)
                                           || (model.StartDate != null && supplierInvoiceDate >= model.StartDate)
                                           || (model.EndDate != null && supplierInvoiceDate <= model.EndDate))
                                    {
                                        dateFilterSatisfied = true;
                                    }
                                    if (dateFilterSatisfied)
                                    {
                                        filteredSupplierInvoices = filteredSupplierInvoices.Append(supplier);
                                    }
                                }
                            }
                        }

                        supplierInvoices = filteredSupplierInvoices;
                    }


                    supplierInvoicesERPCalculatedSum = supplierInvoices.Where(x => x.AmountExVatFromERP != null).Sum(x => (x.AmountExVatFromERP ?? 0) * -1);

                    //actual cost price inc only supplier invoices and hours
                    var supplierInvoiceIds = supplierInvoices.Select(x => x.SupplierInvoiceId).ToList();
                    sumOfSupplierInvoices = orderOverviews.Where(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId != 0 && supplierInvoiceIds.Contains((int)x.Supplier_InvoiceId) && x.Cost != null).Sum(x => (decimal)x.Cost);
                }

                bool getHourCostFromEmployee = systemConfig != null ? systemConfig.Get_Hour_Cost_From_Employee : false;
                decimal hoursCost = 0;

                foreach (var order in ordersList)
                {

                    List<int> overviewHoursIds = new List<int>();
                    var getOverviewOrderHours = orderOverviews.Where(x => x.Order_Id == order.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR).ToList();
                    if (getOverviewOrderHours != null)
                    {
                        foreach (var hour in getOverviewOrderHours)
                        {
                            overviewHoursIds.Add(hour.Entry_Id);
                            hoursCost = hoursCost + (hour.Cost ?? 0);
                        }
                    }

                    //if (order.IsHourlyBased == true)
                    //{
                    //    // THe order has multiple hour cost price entries now, so we need to change the logic
                    //    orderHourCostPrice = order.HourCostPrice ?? 0;
                    //    hoursCost = hours.Where(x => !overviewHoursIds.Contains(x.Id) 
                    //                                    && x.Order_Id != null && x.Order_Id == order.Id 
                    //                                    && x.To_Invoice != null && x.To_Invoice != 0).Sum(x => (x.To_Invoice ?? 0) * orderHourCostPrice);
                    //}
                    //else
                    {
                        var currentOrderHours = hours.Where(x => !overviewHoursIds.Contains(x.Id) && x.Order_Id != null && x.Order_Id == order.Id && x.To_Invoice != null && x.To_Invoice != 0);
                        foreach (var hour in currentOrderHours)
                        {
                            decimal orderHourCostPrice = 0;

                            if (getHourCostFromEmployee)
                            {
                                var userObj = allUsers.FirstOrDefault(x => x.Id == hour.User_Id);
                                if (userObj !=  null)
                                {
                                    orderHourCostPrice = userObj.Cost_Per_Hour ?? 0;
                                }
                            }
                            else
                            {
                                var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hour.Work_Id);
                                if (workTypeObj != null)
                                {
                                    orderHourCostPrice = workTypeObj.Price ?? 0;
                                }
                            }

                            if (orderHourCostPrice != 0)
                            {
                                hoursCost += (hour.To_Invoice ?? 0) * orderHourCostPrice;
                            }
                        }
                    }
                }

                // order balances
                var orderBalances = await _orderBalanceRepository.GetMultiple(x => orderIds.Contains(x.OrderId));
                if (model.StartDate != null && model.EndDate != null)
                {
                    orderBalances = orderBalances.Where(x => x.Date != null && x.Date >= model.StartDate && x.Date <= model.EndDate);
                }
                else if (model.StartDate != null)
                {
                    orderBalances = orderBalances.Where(x => x.Date != null && x.Date >= model.StartDate);
                }
                else if (model.EndDate != null)
                {
                    orderBalances = orderBalances.Where(x => x.Date != null && x.Date <= model.EndDate);
                }

                if (orderBalances != null && orderBalances.Any())
                {
                    totalBalanceCost += orderBalances.Sum(x => x.Cost ?? 0);
                    totalBalanceSale += orderBalances.Sum(x => x.Sale ?? 0);
                }

                // Cost Price Calculation
                var costPrice = orderOverviews.Where(x => x.Parent_Row == null || x.Parent_Row == 0).Sum(x => x.Cost ?? 0);
                costPrice = costPrice + totalBalanceCost;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualCost",
                    Value = Math.Round(costPrice, 2, MidpointRounding.AwayFromZero),
                    Order = 5
                });

                // Product Cost Calculation
                var productCostPrice = orderOverviews.Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && (x.Parent_Row == null || x.Parent_Row == 0)).Sum(x => x.Cost ?? 0);
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "productCost",
                    Value = Math.Round(productCostPrice, 2, MidpointRounding.AwayFromZero),
                    Order = 6
                });

                // Hour Cost Calculation
                var hourCostPrice = hoursCost;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "hourCost",
                    Value = Math.Round(hourCostPrice, 2, MidpointRounding.AwayFromZero),
                    Order = 6
                });

                // Total DB Calculation
                var totalDB = orderOverviews.Where(x => x.Parent_Row == null || x.Parent_Row == 0).Sum(x => x.DB ?? 0);
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "totalDB",
                    Value = Math.Round(totalDB, 2, MidpointRounding.AwayFromZero),
                    Order = 12
                });

                //actual cost (calculated from ERP + hours cost)
                var actualCostFromERPCalculatedSum = supplierInvoicesERPCalculatedSum + hoursCost;
                actualCostFromERPCalculatedSum = actualCostFromERPCalculatedSum + totalBalanceCost;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualCostFromERPCalculatedSum",
                    Value = Math.Round(actualCostFromERPCalculatedSum, 2, MidpointRounding.AwayFromZero),
                    Order = 6
                });

                //actual cost (only from supplier inv and hours)
                var actualCostFromSupplierInvoiceAndHours = sumOfSupplierInvoices + hoursCost;
                actualCostFromSupplierInvoiceAndHours = actualCostFromSupplierInvoiceAndHours + totalBalanceCost;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualCostOnlySupplierInvAndHours",
                    Value = Math.Round(actualCostFromSupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero),
                    Order = 7
                });


                // Sale Price Calculation
                var invoices = await _invoiceRepository.GetMultipleWithProjection<DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus>(x => orderIds.Contains(x.Order_Id) && x.Status == Constants.INVOICE_STATUS_COMPLETED);

                if (model.StartDate != null && model.EndDate != null)
                {
                    invoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= model.StartDate && x.Invoice_Date <= model.EndDate);
                }
                else if (model.StartDate != null)
                {
                    invoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= model.StartDate);
                }
                else if (model.EndDate != null)
                {
                    invoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date <= model.EndDate);
                }

                var salePrice = invoices.Sum(x => x.Total_Sum ?? 0);
                salePrice = salePrice + totalBalanceSale;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualSale",
                    Value = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero),
                    Order = 2
                });
                // Earning Price Calculation
                var earningPrice = salePrice - costPrice;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualEarning",
                    Value = Math.Round(earningPrice, 2, MidpointRounding.AwayFromZero),
                    Order = 9
                });
                // Earning Price Calculation
                var actualEarningFromAllSupplierInvoiceAndHours = salePrice - actualCostFromERPCalculatedSum;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualEarningFromAllSupplierInvoiceAndHours",
                    Value = Math.Round(actualEarningFromAllSupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero),
                    Order = 10
                });

                // Rest Sale
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "restSale",
                    Value = Math.Round(expectedSale - salePrice, 2, MidpointRounding.AwayFromZero),
                    Order = 3
                });

            }

            if (dashboardPrefferedColumns != null && dashboardPrefferedColumns.Count > 0)
            {
                List<DashboardChartResult> finalDashboardCharts = new List<DashboardChartResult>();
                foreach (var item in result.Sales_Report)
                {
                    if (dashboardPrefferedColumns.Contains(item.Name))
                    {
                        finalDashboardCharts.Add(item);
                    }
                }
                result.Sales_Report = finalDashboardCharts;
            }

            return result;
        }

        public async Task<List<OrderDashboardResult>> GetOrderDashboardData(OrderDashboardRequest model)
        {
            var result = new List<OrderDashboardResult>();
            var orderIds = new List<int>();
            var ordersList = new List<Order>();
            if (model.OrderId > 0)
            {
                orderIds.Add(model.OrderId);
                var orderObj = await _orderRepository.GetById(model.OrderId);
                if (orderObj != null)
                {
                    ordersList.Add(orderObj);
                }
            }
            else if (model.ProjectId > 0)
            {
                var ordersResult = await _orderRepository.GetMultiple(x => x.Project_Id == model.ProjectId);
                ordersList = ordersResult.ToList();
                if (ordersList.Count > 0)
                {
                    ordersList.ForEach(x => orderIds.Add(x.Id));
                }
            }
            if (orderIds.Count > 0)
            {
                var hours = await _hoursRepository.GetMultiple(x => x.Order_Id != null && orderIds.Contains(x.Order_Id ?? 0));

                if (model.Users != null && model.Users.Count > 0)
                {
                    hours = hours.Where(x => x.User_Id != null && model.Users.Contains(x.User_Id ?? 0)).ToList();
                }

                if (model.StartDate != null && model.EndDate != null)
                {
                    hours = hours.Where(x =>
                                (x.End_Date >= model.StartDate && x.End_Date <= model.EndDate) ||
                                (x.Start_Date >= model.StartDate && x.Start_Date <= model.EndDate) ||
                                (model.StartDate >= x.Start_Date && model.StartDate <= x.End_Date ||
                                (model.EndDate >= x.Start_Date && model.EndDate <= x.End_Date))).ToList();
                }
                else if (model.StartDate != null)
                {
                    hours = hours.Where(x => x.Start_Date >= model.StartDate || x.End_Date >= model.StartDate).ToList();
                }
                else if (model.EndDate != null)
                {
                    hours = hours.Where(x => x.Start_Date <= model.EndDate || x.End_Date <= model.EndDate).ToList();
                }

                var allHourAdditions = await _houradditionRepository.GetAll();
                foreach (var order in ordersList)
                {
                    var isUserInvolved = true;
                    if (model.ProjectId > 0)
                    {
                        if (model.Users != null && model.Users.Count > 0)
                        {
                            isUserInvolved = false;
                            if (model.Users.Contains(order.ProjectLead_Id ?? 0) || model.Users.Contains(order.Responsible_Id ?? 0))
                            {
                                isUserInvolved = true;
                            }

                            if (!isUserInvolved && !string.IsNullOrEmpty(order.Participant))
                            {
                                var currentOrderParticipants = JsonConvert.DeserializeObject<List<int>>(order.Participant);

                                if (currentOrderParticipants != null && currentOrderParticipants.Count > 0)
                                {
                                    if (model.Users.Intersect(currentOrderParticipants).Any())
                                    {
                                        isUserInvolved = true;
                                    }
                                }
                            }
                        }

                    }

                    if (isUserInvolved)
                    {
                        var orderDashboardResult = new OrderDashboardResult();
                        orderDashboardResult.OrderId = order.Id;
                        orderDashboardResult.OrderName = order.Name;
                        orderDashboardResult.OrderNumber = order.Number;
                        orderDashboardResult.HoursData = new OrderDashboardHoursResult();

                        orderDashboardResult.HoursData.Total_Hours = 0;
                        orderDashboardResult.HoursData.Total_Break_Hours = 0;
                        var orderHours = hours.Where(x => x.Order_Id == order.Id);
                        orderDashboardResult.HoursData.HourAdditionsResult = new List<OrderDashboardHourAdditionsResult>();
                        if (orderHours.Any())
                        {
                            foreach (var orderHour in orderHours)
                            {
                                orderDashboardResult.HoursData.Total_Hours += orderHour.To_Invoice ?? 0;
                                orderDashboardResult.HoursData.Total_Break_Hours += orderHour.Break_Hr ?? 0;
                                if (!string.IsNullOrEmpty(orderHour.HourAdditions))
                                {
                                    try
                                    {
                                        var orderHourAdditons = JsonConvert.DeserializeObject<List<OrderDashboardHourAdditionsResult>>(orderHour.HourAdditions);
                                        foreach (var orderHourAdditon in orderHourAdditons)
                                        {
                                            var hourAdditionIndex = orderDashboardResult.HoursData.HourAdditionsResult.FindIndex(x => x.Addition_Id == orderHourAdditon.Addition_Id);
                                            if (hourAdditionIndex > -1)
                                            {
                                                // if already exists
                                                orderDashboardResult.HoursData.HourAdditionsResult[hourAdditionIndex].Addition_Hours += orderHourAdditon.Addition_Hours;

                                            }
                                            else
                                            {
                                                orderDashboardResult.HoursData.HourAdditionsResult.Add(new OrderDashboardHourAdditionsResult()
                                                {
                                                    Addition_Id = orderHourAdditon.Addition_Id,
                                                    Addition_Hours = orderHourAdditon.Addition_Hours,
                                                    Addition_Name = allHourAdditions.FirstOrDefault(x => x.Id == orderHourAdditon.Addition_Id)?.Name
                                                });
                                            }
                                        }
                                    }
                                    catch
                                    {

                                    }
                                }
                            }

                            orderDashboardResult.HoursData.HourAdditionsResult = orderDashboardResult.HoursData.HourAdditionsResult.OrderBy(x => x.Addition_Name).ToList();
                        }

                        result.Add(orderDashboardResult);
                    }

                }
            }

            return result;

        }


    }
}
