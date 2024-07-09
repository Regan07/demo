using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class BookingOpenServices : IBookingOpenServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public BookingOpenServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        public async Task<Order> GenerateOrder(IConfiguration configuration, IDBBackgroundActionsManager _backgroundActionsManager, IConnectionStringProvider connectionStringProvider, Tenant tenant, Booking booking, CustomerBooking customerBooking)
        {
            var tenantObj = tenant; // await getTenantByDbName(dbName);

            IDBRepository<Order> orderRepository = new DBRepository<Order>(configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<OrderEquipment> orderEquipmentsRepository = new DBRepository<OrderEquipment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<OrderHistory> orderHistoriesRepository = new DBRepository<OrderHistory>(configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<Product> productsRepository = new DBRepository<Product>(configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var assignees = JsonConvert.DeserializeObject<List<string>>(booking.Assignees);
            var endDateTime = customerBooking.AcceptedStartTime.Value.AddHours((double)booking.MinSlotLength);
            var orderObj = new Order();

            orderObj.Number = await getOrderNumber(configuration, _backgroundActionsManager, connectionStringProvider, tenant);
            orderObj.CustomerId = (int) customerBooking.CustomerId;
            orderObj.Type_Id = booking.OrderType;
            orderObj.StartDate = customerBooking.AcceptedStartTime;
            orderObj.StartAt = customerBooking.AcceptedStartTime.Value.ToString("HH:mm");
            orderObj.EndDate = endDateTime;
            orderObj.EndAt = endDateTime.ToString("HH:mm");
            orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
            orderObj.Updated_By = null;
            orderObj.Updated_On = DateTime.Now;
            orderObj.Created_By = null;
            orderObj.Created_On = DateTime.Now;

            if (assignees != null && assignees.Count == 1)
            {
                var assignee = assignees.First();
                var assigneeId = !string.IsNullOrEmpty(assignee) ? Convert.ToInt32(assignee) : 0;
                if (assigneeId > 0)
                {
                    var orderState = new OrderStateModel();
                    orderState.userid = assigneeId;
                    orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;

                    orderObj.Responsible_Id = assigneeId;
                    orderObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                }
            }
            
            var newOrderObj = await orderRepository.Add(orderObj);

            // Add OrderEquipment
            if (customerBooking.EquipmentId > 0)
            {
                OrderEquipment orderEquipment = new OrderEquipment();
                orderEquipment.Order_Id = newOrderObj.Id;
                orderEquipment.Equipment_Id = (int)customerBooking.EquipmentId;
                orderEquipment = await orderEquipmentsRepository.Add(orderEquipment);
            }

            // Add OrderHistory
            OrderHistory orderHistory = new OrderHistory
            {
                OrderId = newOrderObj.Id,
                Status = newOrderObj.Status,
                UpdatedOn = DateTime.Now,
                Comments = string.Empty,
                UpdatedBy = null,
                Recipients = string.Empty,
                MailId = null
            };
            await orderHistoriesRepository.Add(orderHistory);

            return newOrderObj;
        }

        public bool IsBookingOpen(Booking model)
        {
            var result = true;

            if (model.BookingStatus != Constants.BOOKING_STATUS_OPEN) result = false;
            if (model.AllowBookingUntil <= DateTime.Now) result = false;

            return result;
        }

        public bool CanRespond(CustomerBooking model)
        {
            bool valid = model.Accepted == null && model.AcceptedStartTime == null && model.RespondedOn == null;
            return valid;
        }

        private async Task<int> getOrderNumber(IConfiguration configuration, IDBBackgroundActionsManager _backgroundActionsManager, IConnectionStringProvider connectionStringProvider, Tenant tenant)
        {
            var tenantObj = tenant; // await getTenantByDbName(dbName);
            IDBRepository<Order> orderRepository = new DBRepository<Order>(configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var allRecords = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            return OrderHelper.GetNextOrderNumber(allRecords);
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }
    }
}
