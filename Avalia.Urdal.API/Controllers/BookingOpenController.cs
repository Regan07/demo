using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingOpenController : ControllerBase
    {
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IBookingOpenServices _bookingOpenServices;
        private readonly IConnectionStringProvider _connectionStringProvider;

        public BookingOpenController(IDBBackgroundActionsManager backgroundActionsManager, IBookingOpenServices bookingOpenServices, IConnectionStringProvider connectionStringProvider)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _bookingOpenServices = bookingOpenServices;
            _connectionStringProvider = connectionStringProvider;
        }

        [HttpPost]
        [Route("get")]
        public async Task<ActionResult<BookingOpenResponse>> GetBooking(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ITenantProvider tenantProvider,
            BookingOpenModel model
        )
        {
            var result = new BookingOpenResponse();
            var booking = new Booking();
            var customerBooking = new CustomerBooking();
            var equipment = new Equipment();
            var equipmentFabricate = new EquipmentFabricate();
            var equipmentModel = new EquipmentModel();
            var equipmentType = new EquipmentType();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

            if (!string.IsNullOrEmpty(model.UUID) && model.CustomerBookingId > 0)
            {
                IDBRepository<Booking> bookingRepository = new DBRepository<Booking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<CustomerBooking> customerBookingRepository = new DBRepository<CustomerBooking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentFabricate> equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentModel> equipmentModelRepository = new DBRepository<EquipmentModel>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentType> equipmentTypeRepository = new DBRepository<EquipmentType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                customerBooking = await customerBookingRepository.GetById(model.CustomerBookingId);

                if (customerBooking != null)
                {
                    booking = await bookingRepository.GetSingle(x => x.UniqueId != null && x.UniqueId == model.UUID && x.Id == customerBooking.MainBookingId);
                    equipment = customerBooking.EquipmentId != null ? await equipmentRepository.GetById((int)customerBooking.EquipmentId) : null;

                    equipmentFabricate = equipment.Fabricate_Id != null ? await equipmentFabricateRepository.GetById((int)equipment.Fabricate_Id) : null;
                    equipmentModel = equipment.Model_Id != null ? await equipmentModelRepository.GetById((int)equipment.Model_Id) : null;
                    equipmentType = equipment.Fabricate_Id != null ? await equipmentTypeRepository.GetById((int)equipment.Fabricate_Id) : null;
                }
            }

            result.Booking = booking;
            result.CustomerBooking = customerBooking;
            result.Equipment = equipment;
            result.EquipmentFabricate = equipmentFabricate;
            result.EquipmentModel = equipmentModel;
            result.EquipmentType = equipmentType;
            result.Logo = systemConfig != null ? systemConfig.Logo : "";
            result.IsOpen = _bookingOpenServices.IsBookingOpen(booking);
            result.CanRespond = _bookingOpenServices.CanRespond(customerBooking);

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
            [FromServices] IConfiguration configuration,
            BookingBookAppointmentModel model)
        {
            var result = new BookingAppointmentResponse();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

            IDBRepository<Booking> bookingRepository = new DBRepository<Booking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerBooking> customerBookingRepository = new DBRepository<CustomerBooking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            result.CustomerBookingId = model.CustomerBookingId;
            result.UniqueId = model.UUID;
            result.Accepted = model.Accepted;
            result.Status = "invalid";

            var customerBooking = await customerBookingRepository.GetById(model.CustomerBookingId);

            if (customerBooking != null)
            {
                var booking = await bookingRepository.GetSingle(x => x.UniqueId != null && x.UniqueId == model.UUID && x.Id == customerBooking.MainBookingId);
                var canrespond = _bookingOpenServices.CanRespond(customerBooking);
                if (canrespond)
                {
                    customerBooking.Accepted = model.Accepted;
                    customerBooking.CustomerComment = model.Comment;
                    customerBooking.RespondedOn = DateTime.Now;
                    customerBooking.AcceptedStartTime = model.DateTime;
                    await customerBookingRepository.Update(customerBooking);

                    // Create order
                    if (booking != null && booking.AutoCreateOrders == true && customerBooking.Accepted == true && customerBooking.OrderId == null)
                    {
                        var order = await _bookingOpenServices.GenerateOrder(configuration, _backgroundActionsManager, _connectionStringProvider, tenant, booking, customerBooking);
                        if (order != null)
                        {
                            customerBooking.OrderId = order.Id;
                            await customerBookingRepository.Update(customerBooking);
                        }
                    }

                    result.Status = "responded";
                } else
                {
                    result.Status = "already-responded";
                }
            }

            return result;
        }

        [HttpPost]
        [Route("viewed")]
        public async Task<ActionResult<CustomerBooking>> UpdateBookingLingViewed(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            BookingLinkViewModel model)
        {
            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

            IDBRepository<CustomerBooking> customerBookingRepository = new DBRepository<CustomerBooking>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var customerBooking = await customerBookingRepository.GetById(model.CustomerBookingId);

            if (customerBooking != null)
            {
                if (customerBooking.BookingLinkViewed == null)
                {
                    customerBooking.BookingLinkViewed = DateTime.Now;
                }
                return await customerBookingRepository.Update(customerBooking);
            }

            return null;
        }
    }
}
