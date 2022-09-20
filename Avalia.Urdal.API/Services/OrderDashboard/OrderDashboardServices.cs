using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AllChartsDAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Charts;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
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
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        public OrderDashboardServices(
            IAuthServices authServices,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<HourAddition> houradditionRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Invoice> invoiceRepository)
        {
            _orderOverviewRepository = orderOverviewRepository;
            _authServices = authServices;
            _projectRepository = projectRepository;
            _hoursRepository = hoursRepository;
            _houradditionRepository = houradditionRepository;
            _orderRepository = orderRepository;
            _invoiceRepository = invoiceRepository;
        }

        public async Task<OrderDashboardWidgetChartResult> GetOrderWidgetChartResult(OrderDashboardRequest model)
        {
            var result = new OrderDashboardWidgetChartResult();
            result.Sales_Report = new List<DashboardChartResult>();
            var orderIds = new List<int>();
            var ordersList = new List<Order>();
            if (model.OrderId > 0)
            {
                orderIds.Add(model.OrderId);
                var orderObj = await _orderRepository.GetById(model.OrderId);
                if (orderObj != null)
                {
                    ordersList.Add(orderObj);
                    result.Sales_Report.Add(new DashboardChartResult()
                    {
                        Name = "expectedCost",
                        Value = (decimal)(orderObj.ExpectedCost ?? 0),
                        Order = 1
                    });
                    result.Sales_Report.Add(new DashboardChartResult()
                    {
                        Name = "expectedSale",
                        Value = (decimal)(orderObj.ExpectedSale ?? 0),
                        Order = 3
                    });
                    result.Sales_Report.Add(new DashboardChartResult()
                    {
                        Name = "expectedEarning",
                        Value = (decimal)(orderObj.ExpectedEarning ?? 0),
                        Order = 5
                    });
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
                var projectObj = await _projectRepository.GetById(model.ProjectId);
                if (projectObj != null)
                {
                    result.Sales_Report.Add(new DashboardChartResult()
                    {
                        Name = "expectedCost",
                        Value = (decimal)(projectObj.ExpectedCost ?? 0),
                        Order = 1
                    });
                    result.Sales_Report.Add(new DashboardChartResult()
                    {
                        Name = "expectedSale",
                        Value = (decimal)(projectObj.ExpectedSale ?? 0),
                        Order = 3
                    });
                    result.Sales_Report.Add(new DashboardChartResult()
                    {
                        Name = "expectedEarning",
                        Value = (decimal)(projectObj.ExpectedEarning ?? 0),
                        Order = 5
                    });
                }
            }
            if (ordersList.Count > 0)
            {
                // order line logics
                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => orderIds.Contains(x.Order_Id) && x.Is_Excluded != true && x.Is_Excluded_From_Invoice != true);
                var invoices = await _invoiceRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
                if (orderOverviews.Count() > 0)
                {
                    result.Orderlines_Invoiced = orderOverviews.Where(x => x.Invoice_Id != null).Count();
                    result.Orderlines_To_Invoice = orderOverviews.Count() - result.Orderlines_Invoiced;
                }
                // hors caluculation logics
                var hours = await _hoursRepository.GetMultiple(x => x.Order_Id != null && orderIds.Contains(x.Order_Id ?? 0));
                if (hours.Count() > 0)
                {
                    result.Hours_To_Approve = hours.Where(x => x.Invoice_Id == null && (x.State == null || x.State == Constants.HOUR_STATE_NOT_DELIVERED || x.State == Constants.HOUR_STATE_DELIVERED)).Sum(x => x.To_Invoice) ?? 0;
                    result.Hours_To_Invoice = hours.Where(x => x.Invoice_Id == null && x.State != null || x.State == Constants.HOUR_STATE_APPROVED && x.IsAddedToOverview != true).Sum(x => x.To_Invoice) ?? 0;
                }

                // orders sales data calculation

                // Cost Price Calculation
                var costPrice = orderOverviews.Sum(x => x.Cost ?? 0);
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualCost",
                    Value = costPrice,
                    Order = 2
                });
                // Sale Price Calculation
                var salePrice = invoices.Sum(x => x.Grand_Total ?? 0);
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualSale",
                    Value = salePrice,
                    Order = 4
                });
                // Earning Price Calculation
                var earningPrice = salePrice - costPrice;
                result.Sales_Report.Add(new DashboardChartResult()
                {
                    Name = "actualEarning",
                    Value = earningPrice,
                    Order = 6
                });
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
            } else if (model.ProjectId > 0)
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
                        var orderHours = hours.Where(x => x.Order_Id == order.Id);
                        orderDashboardResult.HoursData.HourAdditionsResult = new List<OrderDashboardHourAdditionsResult>();
                        if (orderHours.Count() > 0)
                        {
                            foreach(var orderHour in orderHours)
                            {
                                orderDashboardResult.HoursData.Total_Hours += orderHour.Amount ?? 0;
                                if (!string.IsNullOrEmpty(orderHour.HourAdditions))
                                {
                                    try
                                    {
                                        var orderHourAdditons = JsonConvert.DeserializeObject<List<OrderDashboardHourAdditionsResult>>(orderHour.HourAdditions);
                                        foreach(var orderHourAdditon in orderHourAdditons)
                                        {
                                            var hourAdditionIndex = orderDashboardResult.HoursData.HourAdditionsResult.FindIndex(x => x.Addition_Id == orderHourAdditon.Addition_Id);
                                            if (hourAdditionIndex > -1)
                                            {
                                                // if already exists
                                                orderDashboardResult.HoursData.HourAdditionsResult[hourAdditionIndex].Addition_Hours += orderHourAdditon.Addition_Hours;

                                            } else
                                            {
                                                orderDashboardResult.HoursData.HourAdditionsResult.Add(new OrderDashboardHourAdditionsResult()
                                                {
                                                    Addition_Id = orderHourAdditon.Addition_Id,
                                                    Addition_Hours = orderHourAdditon.Addition_Hours,
                                                    Addition_Name = allHourAdditions.FirstOrDefault(x => x.Id == orderHourAdditon.Addition_Id)?.Name
                                                }); 
                                            }
                                        }
                                    } catch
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
