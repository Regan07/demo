using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.API.Services
{
    public class BookingOpenServices : IBookingOpenServices
    {
        private readonly IDBRepository<Booking> _bookingRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;

        public BookingOpenServices(
            IDBRepository<Booking> bookingRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository
        )
        {
            _bookingRepository = bookingRepository;
            _customerBookingRepository = customerBookingRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
        }

        public bool IsBookingOpen(Booking model)
        {
            var result = true;

            if (model.BookingStatus == 3) result = false;
            if (DateTime.Now >= model.AllowBookingUntil) result = false;

            return result;
        }

        public bool CanRespond(CustomerBooking model)
        {
            bool valid = model.Accepted == null && model.AcceptedStartTime == null && model.RespondedOn == null;
            return valid;
        }
    }
}
