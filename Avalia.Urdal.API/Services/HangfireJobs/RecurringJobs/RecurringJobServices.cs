using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class RecurringJobServices
    {
        private readonly IBoligmappaTokenServices _boligmappaTokenServices;
        private readonly ISharepointTokenRenewalServices _sharepointTokenRenewalServices;
        private readonly IBookingRecurringJobServices _bookingRecurringJobServices;

        public RecurringJobServices(IBoligmappaTokenServices boligmappaTokenServices, ISharepointTokenRenewalServices sharepointTokenRenewalServices, IBookingRecurringJobServices bookingRecurringJobServices)
        {
            _boligmappaTokenServices = boligmappaTokenServices;
            _sharepointTokenRenewalServices = sharepointTokenRenewalServices;
            _bookingRecurringJobServices = bookingRecurringJobServices;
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

    }
}