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
using System.IO;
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
using Avalia.Urdal.API.Services.Interface;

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
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<CalendarMeetingState> _calendarMeetingStateRepository;
        private readonly IDBRepository<Appointment> _appointmentRepository;
        private readonly IDBRepository<OrderPlan> _orderPlanRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<CalendarMeetingState> _calendarMeetingRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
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
        private readonly ISmtpConfiguration _smtpConfiguration;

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
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<CalendarMeetingState> calendarMeetingStateRepository,
            IDBRepository<Appointment> appointmentRepository,
            IDBRepository<OrderPlan> orderPlanRepository,
            IDBRepository<User> userRepository,
            IDBRepository<CalendarMeetingState> calendarMeetingRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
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
            IModuleFolderServices moduleFolderServices,
            ISmtpConfiguration smtpConfiguration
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
            _orderStatusListRepository = orderStatusListRepository;
            _calendarMeetingStateRepository = calendarMeetingStateRepository;
            _appointmentRepository = appointmentRepository;
            _orderPlanRepository = orderPlanRepository;
            _userRepository = userRepository;
            _calendarMeetingRepository = calendarMeetingRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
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
            _smtpConfiguration = smtpConfiguration;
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
                result.AvailableSlots = await _bookingServices.GetAvailableTimeSlots(booking, customerBookings, _userRepository, _orderRepository, _orderStatusListRepository, _calendarMeetingStateRepository, _appointmentRepository, _orderPlanRepository);
                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("customers/{id}")]
        public async Task<IEnumerable<BookingCustomerAndModuleModel>> GetCustomerBookingByBookingId(BookingCustomerFilter filter, int id)
        {
            return await _bookingServices.GetCustomerByBooking(id, filter);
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
            var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            var result = await _bookingServices.Respond(model, _dBRepository, _customerBookingRepository, _orderRepository, _orderEquipmentsRepository, _orderHistoriesRepository, _appointmentRepository, _userRepository, _orderStatusListRepository, _calendarMeetingStateRepository, _customerRepository, _orderPlanRepository, _systemConfigurationRepository, smtpConfiguration);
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
                foreach (var id in ids.ids)
                {
                    var obj = await _dBRepository.GetById(id);
                    if (obj != null)
                    {
                        await _bookingServices.DeleteBooking(obj);
                    }
                }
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

        [HttpPost]
        [Route("export/{id}")]
        public async Task<string> Export([FromServices] IBookingServices bookingServices, BookingCustomerFilter filter, int id)
        {
            var obj = await _dBRepository.GetById(id);
            IEnumerable<BookingCustomerAndModuleModel> items = await bookingServices.GetCustomerByBooking(id, filter);
            var filePath = await bookingServices.GenerateCustomersAsXlsx(obj, items);
            return Path.GetFileName(filePath);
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

                                if (noticationView.HangFireIdColumnName == "HangfireJobId") customerBooking.HangfireJobId = jobId;
                                if (noticationView.HangFireIdColumnName == "HangfireJobId2") customerBooking.HangfireJobId2 = jobId;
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
                            if (noticationView != null && noticationView.HangFireIdColumnName == "HangfireJobId2") // Allow only updating of second reminder
                            {
                                if (noticationView.CustomerBooking != null)
                                {
                                    if (noticationView.CustomerBooking.HangfireJobId2 > 0) _bookingHangfireService.DeleteHangfireJobId((int)noticationView.CustomerBooking.HangfireJobId2);
                                }

                                int jobId = bookingBackgroundServices.EnqueueBackgroundJob(noticationView, tenantObj);
                                if (jobId > 0)
                                {
                                    CustomerBooking customerBooking = noticationView.CustomerBooking;
                                    if (noticationView.HangFireIdColumnName == "HangfireJobId2") customerBooking.HangfireJobId2 = jobId;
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
            return model1.NotificationTime2 != model2.NotificationTime2
                || model1.NotifyByEmail2 != model2.NotifyByEmail2
                || model1.NotificationTemplateEmailId2 != model2.NotificationTemplateEmailId2
                || model1.NotifyBySMS2 != model2.NotifyBySMS2
                || model1.NotificationTemplateSMSId2 != model2.NotificationTemplateSMSId2;
        }
    }
}
