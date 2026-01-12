using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingOpenController : ControllerBase
    {
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IBookingServices _bookingServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        public BookingOpenController(IDBBackgroundActionsManager backgroundActionsManager, IBookingServices bookingServices, IConnectionStringProvider connectionStringProvider, ISmtpConfiguration smtpConfiguration)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _bookingServices = bookingServices;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
        }

        [HttpPost]
        [Route("getdomain")]
        public async Task<ActionResult<string>> GetDomain(
            [FromServices] IAdminDBRepository<OpenBookingLink> adminDBBookingLinkRepository,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            BookingValidateModel model)
        {

            if (!string.IsNullOrEmpty(model.UUID))
            {
                var openbookinglink = await adminDBBookingLinkRepository.GetSingle(x => x.ShortenUrl == model.UUID);
                if (openbookinglink != null)
                {
                    var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == openbookinglink.Domain.ToLower());
                    if (tenant == null) return Unauthorized();
                    return tenant.Domain;
                }
            }

            return string.Empty;
        }

        [HttpPost]
        [Route("get")]
        public async Task<ActionResult<BookingOpenResponse>> GetBooking(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IAdminDBRepository<OpenBookingLink> adminDBBookingLinkRepository,
            [FromServices] IConfiguration configuration,
            BookingOpenModel model
        )
        {
            var result = new BookingOpenResponse();
            var booking = new Booking();
            var customerBooking = new CustomerBooking();
            IEnumerable<CustomerBooking> customerBookings = new List<CustomerBooking>();

            if (!string.IsNullOrEmpty(model.UUID)) {
                var openbookinglink = await adminDBBookingLinkRepository.GetSingle(x => x.ShortenUrl == model.UUID);
                if (openbookinglink != null)
                {
                    var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == openbookinglink.Domain.ToLower());
                    if (tenant == null) return Unauthorized();

                    IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

                    if (openbookinglink.CustomerBookingId > 0)
                    {
                        IDBRepository<Booking> bookingRepository = new DBRepository<Booking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<CustomerBooking> customerBookingRepository = new DBRepository<CustomerBooking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<EquipmentFabricate> equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<EquipmentModel> equipmentModelRepository = new DBRepository<EquipmentModel>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<EquipmentType> equipmentTypeRepository = new DBRepository<EquipmentType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Customer> customerRepository = new DBRepository<Customer>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Order> orderRepository = new DBRepository<Order>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<OrderStatusList> orderStatusListRepository = new DBRepository<OrderStatusList>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<CalendarMeetingState> calendatMeetingStateRepository = new DBRepository<CalendarMeetingState>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<User> userRepository = new DBRepository<User>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<OrderPlan> orderPlanRepository = new DBRepository<OrderPlan>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        customerBooking = await customerBookingRepository.GetById(openbookinglink.CustomerBookingId);

                        if (customerBooking != null)
                        {
                            booking = await bookingRepository.GetSingle(x => x.Id == customerBooking.MainBookingId);

                            if (booking != null)
                            {
                                result.Booking = booking;
                                result.CustomerBooking = customerBooking;

                                customerBookings = await customerBookingRepository.GetMultiple(x => x.MainBookingId == booking.Id);

                                if (booking.ModuleId == (int) ModuleIdConstants.EQUIPMENT)
                                {
                                    Equipment equipment = customerBooking.RecordId != null ? await equipmentRepository.GetById((int)customerBooking.RecordId) : null;
                                    EquipmentFabricate equipmentFabricate = equipment.Fabricate_Id != null ? await equipmentFabricateRepository.GetById((int)equipment.Fabricate_Id) : null;
                                    EquipmentModel equipmentModel = equipment.Model_Id != null ? await equipmentModelRepository.GetById((int)equipment.Model_Id) : null;
                                    EquipmentType equipmentType = equipment.Fabricate_Id != null ? await equipmentTypeRepository.GetById((int)equipment.Fabricate_Id) : null;

                                    result.Equipment = equipment;
                                    result.EquipmentFabricate = equipmentFabricate;
                                    result.EquipmentModel = equipmentModel;
                                    result.EquipmentType = equipmentType;
                                }

                                if (booking.ModuleId == (int)ModuleIdConstants.ORDER)
                                {
                                    Order order = customerBooking.RecordId != null ? await orderRepository.GetById((int)customerBooking.RecordId) : null;

                                    result.Order = order;
                                }

                                result.Logo = systemConfig != null ? systemConfig.Logo : "";
                                result.IsOpen = _bookingServices.IsBookingOpen(booking);
                                result.CanRespond = _bookingServices.CanRespond(customerBooking);
                                result.AvailableSlots = await _bookingServices.GetAvailableTimeSlots(booking, customerBookings, userRepository, orderRepository, orderStatusListRepository, calendatMeetingStateRepository, appointmentRepository, orderPlanRepository);
                            }
                        }
                    }
                }
            }

            return result;
        }

        [HttpPost]
        [Route("validate")]
        public async Task<ActionResult<BookingValidateResponse>> Validate(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            BookingValidateModel model)
        {
            var result = new BookingValidateResponse();
            result.Valid = false;

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

            IDBRepository<CustomerBooking> customerBookingRepository = new DBRepository<CustomerBooking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            return result;
        }

        [HttpPost]
        [Route("respond")]
        public async Task<ActionResult<BookingAppointmentResponse>> Respond(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IAdminDBRepository<OpenBookingLink> adminDBBookingLinkRepository,
            [FromServices] IConfiguration configuration,
            BookingBookAppointmentModel model)
        {
            var openbookinglink = await adminDBBookingLinkRepository.GetSingle(x => x.ShortenUrl == model.LinkUUID);
            if (openbookinglink != null)
            {
                var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == openbookinglink.Domain.ToLower());
                if (tenant == null) return Unauthorized();

                IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

                IDBRepository<Booking> bookingRepository = new DBRepository<Booking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<CustomerBooking> customerBookingRepository = new DBRepository<CustomerBooking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Order> orderRepository = new DBRepository<Order>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<OrderEquipment> orderEquipmentsRepository = new DBRepository<OrderEquipment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<OrderHistory> orderHistoriesRepository = new DBRepository<OrderHistory>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Appointment> appointmentRepository = new DBRepository<Appointment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Customer> customerRepository = new DBRepository<Customer>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<OrderPlan> orderPlanRepository = new DBRepository<OrderPlan>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<SystemConfiguration> systemConfigurationRepository = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                IDBRepository<User> userRepository = new DBRepository<User>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<OrderStatusList> orderStatusListRepository = new DBRepository<OrderStatusList>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<CalendarMeetingState> calendarMeetingRepository = new DBRepository<CalendarMeetingState>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                model.CustomerBookingId = openbookinglink.CustomerBookingId;
                var result = await _bookingServices.Respond(model, bookingRepository, customerBookingRepository, orderRepository, orderEquipmentsRepository, orderHistoriesRepository, appointmentRepository, userRepository, orderStatusListRepository, calendarMeetingRepository, customerRepository, orderPlanRepository, systemConfigurationRepository, smtpConfiguration);
                return result;
            }

            return null;
        }

        [HttpPost]
        [Route("viewed")]
        public async Task<ActionResult<CustomerBooking>> UpdateBookingLingViewed(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IAdminDBRepository<OpenBookingLink> adminDBBookingLinkRepository,
            [FromServices] IConfiguration configuration,
            BookingLinkViewModel model)
        {
            var openbookinglink = await adminDBBookingLinkRepository.GetSingle(x => x.ShortenUrl == model.UUID);
            if (openbookinglink != null)
            {
                var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == openbookinglink.Domain.ToLower());
                if (tenant == null) return Unauthorized();

                IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

                IDBRepository<CustomerBooking> customerBookingRepository = new DBRepository<CustomerBooking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var customerBooking = await customerBookingRepository.GetById(openbookinglink.CustomerBookingId);

                if (customerBooking != null)
                {
                    if (customerBooking.BookingLinkViewed == null)
                    {
                        customerBooking.BookingLinkViewed = DateTime.Now;
                    }
                    return await customerBookingRepository.Update(customerBooking);
                }
            }

            return null;
        }
    }
}
