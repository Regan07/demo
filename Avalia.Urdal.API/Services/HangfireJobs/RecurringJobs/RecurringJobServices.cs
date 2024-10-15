using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class RecurringJobServices
    {
        private readonly IBoligmappaTokenServices _boligmappaTokenServices;
        private readonly ISharepointTokenRenewalServices _sharepointTokenRenewalServices;
        private readonly IBookingRecurringJobServices _bookingRecurringJobServices;
        private readonly IEquipmentRecurringHangfireServices _equipmentRecurringHangfireServices;

        public RecurringJobServices(IBoligmappaTokenServices boligmappaTokenServices, 
                                    ISharepointTokenRenewalServices sharepointTokenRenewalServices, 
                                    IBookingRecurringJobServices bookingRecurringJobServices,
                                    IEquipmentRecurringHangfireServices equipmentRecurringHangfireServices)
        {
            _boligmappaTokenServices = boligmappaTokenServices;
            _sharepointTokenRenewalServices = sharepointTokenRenewalServices;
            _bookingRecurringJobServices = bookingRecurringJobServices;
            _equipmentRecurringHangfireServices = equipmentRecurringHangfireServices;
        }

        // This method will be called by Hangfire at the specified interval
        public void RenewAllTenantBoligmappaTokensUsingHangfire()
        {
            // Call the RenewTokensUsingHangfire method with the necessary parameters
            _boligmappaTokenServices.RenewAllTenantTokensUsingHangfire();
        }

        public void RenewAllTenantSystemSharepointTokensUsingHangfire()
        {
            // Call the RenewTokensUsingHangfire method with the necessary parameters
            _sharepointTokenRenewalServices.RenewAllTenantTokensUsingHangfire();
        }

        public void CloseAllExpiredBookingUsingHangfire()
        {
            _bookingRecurringJobServices.CloseAllExpiredBookingUsingHangfire();
        }

        public void UpdateEquipmentOwnStatusWhenPastDueDate()
        {
            _equipmentRecurringHangfireServices.UpdateEquipmentOwnStatusWhenPastDueDate();
        }

    }
}