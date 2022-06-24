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
        public OrderDashboardServices(
            IAuthServices authServices,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<HourAddition> houradditionRepository,
            IDBRepository<Order> orderRepository)
        {
            _authServices = authServices;
            _hoursRepository = hoursRepository;
            _houradditionRepository = houradditionRepository;
            _orderRepository = orderRepository;
        }

        public List<OrderDashboardResult> GetOrderDashboardData(OrderDashboardRequest model)
        {
            var result = new List<OrderDashboardResult>();
            var orderIds = new List<int>();
            var ordersList = new List<Order>();
            if (model.OrderId > 0)
            {
                orderIds.Add(model.OrderId);
                ordersList = _orderRepository.GetMultiple(x => x.Id == model.OrderId);
            } else if (model.ProjectId > 0)
            {
                ordersList = _orderRepository.GetMultiple(x => x.Project_Id == model.ProjectId);
                if (ordersList.Count > 0)
                {
                    ordersList.ForEach(x => orderIds.Add(x.Id));
                }
            }
            if (orderIds.Count > 0)
            {
                var hours = _hoursRepository.GetMultiple(x => x.Order_Id != null && orderIds.Contains(x.Order_Id ?? 0));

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
                
                var allHourAdditions = _houradditionRepository.GetAll();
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
                        var orderHours = hours.FindAll(x => x.Order_Id == order.Id);
                        orderDashboardResult.HoursData.HourAdditionsResult = new List<OrderDashboardHourAdditionsResult>();
                        if (orderHours.Count > 0)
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
                                                    Addition_Name = allHourAdditions.Find(x => x.Id == orderHourAdditon.Addition_Id)?.Name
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
