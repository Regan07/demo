using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.API.Services;
using Dapper;
using Avalia.Urdal.DTO.Project;
using System.Linq;
using Avalia.Urdal.DAL.ViewModels;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IDBRepository<Booking> _dBRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderHistory> _orderHistoriesRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IBookingServices _bookingServices;
        private readonly IBookingHangfireServices _bookingHangfireService;
        private readonly IAdminDBRepository<Tenant> _adminRepository;
        private readonly IConfiguration _configuration;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _loggerManager;
        private readonly IModuleFolderServices _moduleFolderServices;

        public BookingsController(
            IDBRepository<Booking> dBRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<EquipmentType> equipmentTypeRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<OrderHistory> orderHistoriesRepository,
            IDBRepository<User> userRepository,
            IDBProcedureRepository dBProcedureRepository,
            IBookingServices bookingServices,
            IBookingHangfireServices bookingHangfireService,
            IAdminDBRepository<Tenant> adminRepository,
            ISmtpMailboxServices smtpMailboxServices,
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IAuthServices authServices,
            ILoggerManager loggerManager,
            IModuleFolderServices moduleFolderServices
        )
        {
            _dBRepository = dBRepository;
            _customerBookingRepository = customerBookingRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentTypeRepository = equipmentTypeRepository;
            _orderRepository = orderRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _orderHistoriesRepository = orderHistoriesRepository;
            _userRepository = userRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _bookingHangfireService = bookingHangfireService;
            _bookingServices = bookingServices;
            _adminRepository = adminRepository;
            _smtpMailboxServices = smtpMailboxServices;
            _adminRepository = adminRepository;
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _authServices = authServices;
            _loggerManager = loggerManager;
            _moduleFolderServices = moduleFolderServices;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<BookingPaginationModel>>> PaginateAndFilter([FromServices] IDBProcedureRepository dBProcedureRepository,
                                                                                                       BookingPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);

            PaginationResponse<BookingPaginationModel> bookingPaginationResult = new PaginationResponse<BookingPaginationModel>();

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            bookingPaginationResult.items = await dBProcedureRepository.PaginateBookings(parameters);
            bookingPaginationResult.total = bookingPaginationResult.items != null && bookingPaginationResult.items.Count() > 0 ? (int)bookingPaginationResult.items.FirstOrDefault().Total : 0;
            return bookingPaginationResult;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingWithCustomer>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var query = @"select [Booking].*
	                , [Records].CustomersCount
	                , [Records].CustomersAcceptedCount
	                , IIF([Records].CustomersCount > 0, CAST(CAST([Records].CustomersAcceptedCount AS float) / CAST([Records].CustomersCount AS float) * 100.00 AS float), null) AS 'CustomersAcceptedPercentage'
                from (
	                select [Booking].Id
		                , COUNT([CustomerBooking].Id) AS 'CustomersCount'
		                , SUM(CASE WHEN [CustomerBooking].Accepted = 1 THEN 1 ELSE 0 END) AS 'CustomersAcceptedCount'
	                from [Booking]
	                left join [CustomerBooking] ON [CustomerBooking].MainBookingId = [Booking].Id
	                group by [Booking].Id
                ) AS [Records]
                inner join [Booking] ON [Booking].Id = [Records].Id
                where [Booking].Id = " + id;

                DynamicParameters parameters = new DynamicParameters();
                List<BookingWithCustomer> bookings = (List<BookingWithCustomer>)await _dBProcedureRepository.ExecuteCustomScript<BookingWithCustomer>(query, parameters);

                if (bookings.Count == 1)
                {
                    return bookings.First();
                }

                return NotFound();
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("details/{id}")]
        public async Task<ActionResult<BookingDetails>> GetBookingDetails(int id)
        {
            var booking = await _dBRepository.GetById(id);

            if (booking != null)
            {
                IEnumerable<CustomerBooking> customerBookings = new List<CustomerBooking>();
                customerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == id);

                var result = new BookingDetails() { Booking = booking };
                result.AvailableSlots = await _bookingServices.GetAvailableTimeSlots(booking, customerBookings);
                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("customers/{id}")]
        public async Task<IEnumerable<BookingCustomerAndModuleModel>> GetCustomerBookingByBookingId(int id)
        {
            List<BookingCustomerAndModuleModel> result = new List<BookingCustomerAndModuleModel>(); 

            var booking = await _dBRepository.GetById(id); 
            if (booking != null)
            {
                var customerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == id);
                foreach (var customerBooking in customerBookings)
                {
                    BookingCustomerAndModuleModel model = new BookingCustomerAndModuleModel();
                    model.Id = customerBooking.Id;
                    model.BookingId = booking.Id;
                    model.BookingUUId = booking.UniqueId;
                    model.ModuleId = booking.ModuleId;
                    model.CustomerBookingId = customerBooking.Id;
                    model.RecordId = customerBooking.RecordId;
                    model.CustomerId = customerBooking.CustomerId;
                    model.GeneratedOrderId = customerBooking.GeneratedOrderId;
                    model.BookingLink = customerBooking.BookingLink;
                    model.BookingLinkViewed = customerBooking.BookingLinkViewed != null ? (DateTime)customerBooking.BookingLinkViewed : null;
                    model.Accepted = customerBooking.Accepted;
                    model.AcceptedStartTime = customerBooking.AcceptedStartTime != null ? (DateTime)customerBooking.AcceptedStartTime : null;
                    model.CustomerComment = customerBooking.CustomerComment;

                    // Get customer
                    if (customerBooking.CustomerId > 0)
                    {
                        Customer customer = await _customerRepository.GetById((int)customerBooking.CustomerId);
                        if (customer != null)
                        {
                            model.CustomerName = customer.Name;
                            model.CustomerEmail = customer.Email;
                            model.CustomerPhoneDialCode = string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode;
                            model.CustomerPhone = customer.Phone;
                        }
                    }

                    // Get generated order
                    if (customerBooking.GeneratedOrderId > 0)
                    {
                        Order order = await _orderRepository.GetById((int)customerBooking.GeneratedOrderId);
                        if (order != null)
                        {
                            model.GeneratedOrderName = order.Name;
                            model.GeneratedOrderNumber = order.Number;

                            if (!string.IsNullOrEmpty(order.Responsible_Status))
                            {
                                var orderState = JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status);
                                if (orderState.userid != 0)
                                {
                                    var user = await _userRepository.GetById(orderState.userid);
                                    if (user != null)
                                    {
                                        model.GeneratedOrderAssigneeName = user.Name;
                                    }
                                }
                            }
                        }
                    }

                    // Get equipment
                    if (customerBooking.RecordId > 0 && booking.ModuleId == (int) ModuleIdConstants.EQUIPMENT)
                    {
                        Equipment equipment = await _equipmentRepository.GetById((int)customerBooking.RecordId);
                        if (equipment != null)
                        {
                            model.EquipmentName = equipment.Machine;
                            model.EquipmentSerialNumber = equipment.Serial_Number;

                            if (equipment.Model_Id > 0)
                            {
                                var equipmentModel = await _equipmentModelRepository.GetById((int)equipment.Model_Id);
                                if (equipmentModel != null)
                                {
                                    model.EquipmentModel = equipmentModel.Name;
                                }
                            }

                            if (equipment.Fabricate_Id > 0)
                            {
                                var equipmentFabricate = await _equipmentFabricateRepository.GetById((int)equipment.Fabricate_Id);
                                if (equipmentFabricate != null)
                                {
                                    model.EquipmentFabricate = equipmentFabricate.Name;
                                }
                            }

                            if (equipment.Type_Id > 0)
                            {
                                var equipmentType = await _equipmentTypeRepository.GetById((int)equipment.Type_Id);
                                if (equipmentType != null)
                                {
                                    model.EquipmentType = equipmentType.Name;
                                }
                            }
                        }
                    }

                    // Get order
                    if (customerBooking.RecordId > 0 && booking.ModuleId == (int)ModuleIdConstants.ORDER)
                    {
                        Order order = await _orderRepository.GetById((int)customerBooking.RecordId);

                        if (order != null)
                        {
                            model.OrderName = order.Name;
                            model.OrderNumber = order.Number;
                        }
                    }

                    result.Add(model);
                }
            }
            
            return result;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Booking> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("respond")]
        public async Task<ActionResult<BookingAppointmentResponse>> Respond(BookingBookAppointmentModel model)
        {
            var result = await _bookingServices.Respond(model, _dBRepository, _customerBookingRepository, _orderRepository, _orderEquipmentsRepository, _orderHistoriesRepository);
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Booking>> Post(BookingForm obj)
        {
            Guid guid = Guid.NewGuid();
            var uniqueId = guid.ToString();
            obj.UniqueId = uniqueId;

            var newObj = await _dBRepository.Add(obj);
            newObj = await AddBookingHangfireJob(newObj, obj.IncludeAlreadyBooked, obj.QueryFrom, obj.QueryIds);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Booking>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            var oldObj = CommonHelper.Clone(obj);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                newObj = await UpdateBookingHangfireJob(oldObj, newObj);

                if (newObj.BookingStatus == Constants.BOOKING_STATUS_CLOSED || newObj.BookingStatus == Constants.BOOKING_STATUS_CANCELLED)
                {
                    await _bookingServices.CancelBookingHangfireJob(newObj.Id);
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _bookingServices.DeleteBooking(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                ids.ids.ForEach(async (id) =>
                {
                    var obj = await _dBRepository.GetById(id);
                    if (obj != null)
                    {
                        await _bookingServices.DeleteBooking(obj);
                    }
                });
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("compute")]
        public async Task<ActionResult<BookingTotalComputationResponse>> ComputeTotal(BookingTotalComputationModel obj)
        {
            BookingTotalComputationResponse response = await _bookingServices.ComputeBooking(obj);
            return response;
        }

        private async Task<Booking> AddBookingHangfireJob(Booking newObj, bool includeAlreadyBooked, string queryFrom, List<string> queryIds = null)
        {
            var domain = _authServices.GetDomain();

            if (!string.IsNullOrEmpty(domain))
            {
                var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);

                if (tenantObj != null)
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                    IBookingHangfireServices bookingBackgroundServices = new BookingHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfiguration, _loggerManager);
                    var noticationViews = await _bookingServices.GetNotificationOfBookingContentAndSend(newObj, includeAlreadyBooked, queryFrom, queryIds);
                    foreach (var noticationView in noticationViews)
                    {
                        if (noticationView != null)
                        {
                            int jobId = bookingBackgroundServices.EnqueueBackgroundJob(noticationView, tenantObj);
                            if (jobId > 0) {
                                CustomerBooking customerBooking = noticationView.CustomerBooking;

                                customerBooking.HangfireJobId = jobId;
                                await _customerBookingRepository.Update(customerBooking);
                            }
                        }
                    }

                    newObj.HangfireJobId = null;
                    newObj = await _dBRepository.Update(newObj);
                }
            }

            return newObj;
        }

        private async Task<Booking> UpdateBookingHangfireJob(Booking oldObj, Booking newObj)
        {
            bool isNotificationTimeUpdated = CheckDiscrepancy(oldObj, newObj);
            var dbName = _authServices.GetDbName();
            var domain = _authServices.GetDomain();

            var updateDataModel = CommonHelper.Clone(newObj);
            if (isNotificationTimeUpdated)
            {
                if (domain != null)
                {
                    var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);
                    if (tenantObj != null)
                    {
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        IBookingHangfireServices bookingBackgroundServices = new BookingHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfiguration, _loggerManager);
                        var noticationViews = await _bookingServices.GetNotificationOfBookingContentAndSend(newObj, false, null, null); // Need to fix this when we enable editing of booking
                        foreach (var noticationView in noticationViews)
                        {
                            if (noticationView != null)
                            {
                                if (noticationView.CustomerBooking != null && noticationView.CustomerBooking.HangfireJobId > 0)
                                {
                                    _bookingHangfireService.DeleteHangfireJobId((int)noticationView.CustomerBooking.HangfireJobId);
                                }

                                int jobId = bookingBackgroundServices.EnqueueBackgroundJob(noticationView, tenantObj);
                                if (jobId > 0)
                                {
                                    CustomerBooking customerBooking = noticationView.CustomerBooking;

                                    customerBooking.HangfireJobId = jobId;
                                    await _customerBookingRepository.Update(customerBooking);
                                }
                            }
                        }
                    }
                }
            }

            //updateDataModel.HangfireJobId = null;
            //updateDataModel = await _dBRepository.Update(updateDataModel);
            return updateDataModel;
        }

        public static bool CheckDiscrepancy(Booking model1, Booking model2)
        {
            return model1.NotificationTime != model2.NotificationTime;
        }
    }
}
