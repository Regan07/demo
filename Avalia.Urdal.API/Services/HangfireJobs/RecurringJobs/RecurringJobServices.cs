using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class RecurringJobServices
    {
        private readonly IBoligmappaTokenServices _boligmappaTokenServices;
        private readonly ISharepointTokenRenewalServices _sharepointTokenRenewalServices;

        public RecurringJobServices(IBoligmappaTokenServices boligmappaTokenServices, ISharepointTokenRenewalServices sharepointTokenRenewalServices)
        {
            _boligmappaTokenServices = boligmappaTokenServices;
            _sharepointTokenRenewalServices = sharepointTokenRenewalServices;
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

    }
}