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

        public List<OrderDashboardResult> GetOrderDashboardData(int order_id, int project_id)
        {
            var result = new List<OrderDashboardResult>();
            var orderIds = new List<int>();
            var projectOrders = new List<Order>();
            if (order_id > 0)
            {
                orderIds.Add(order_id);
                projectOrders = _orderRepository.GetMultiple(x => x.Id == order_id);
            } else if (project_id > 0)
            {
                projectOrders = _orderRepository.GetMultiple(x => x.Project_Id == project_id);
                if (projectOrders.Count > 0)
                {
                    projectOrders.ForEach(x => orderIds.Add(x.Id));
                }
            }
            if (orderIds.Count > 0)
            {
                var hours = _hoursRepository.GetMultiple(x => x.Order_Id != null && orderIds.Contains(x.Order_Id ?? 0));
                var allHourAdditions = _houradditionRepository.GetAll();
                foreach (var order in projectOrders)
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
                                        if (hourAdditionIndex > 0)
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
                    }

                    result.Add(orderDashboardResult);
                }
            }

            return result;
            
        }


    }
}
