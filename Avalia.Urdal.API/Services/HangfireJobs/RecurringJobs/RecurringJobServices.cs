using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class RecurringJobServices
    {
        private readonly IBoligmappaTokenServices _boligmappaTokenServices;
        private readonly ISharepointTokenRenewalServices _sharepointTokenRenewalServices;
        private readonly IBookingRecurringJobServices _bookingRecurringJobServices;
        private readonly IDailyNotificationRecurringHangfireServices _dailyNotificationRecurringJobServices;
        private readonly IEquipmentRecurringHangfireServices _equipmentRecurringHangfireServices;
        private readonly IProductsToBePickedHangfireServices _productsToBePickedHangfireServices;
        private readonly IChecklistBackgroundJobHangfireServices _checklistBackgroundJobHangfireServices;
        private readonly IOrderRecurringJobServices _orderRecurringJobServices;
        private readonly ICurrencyHangfireServices _currencyHangfireServices;
        private readonly ITicketHangfireServices _ticketingJobServices;
        private readonly ITimerRecurringJobServices _timerRecurringJobServices;
        private readonly IVismaSignRecurringJobServices _vismaSignRecurringJobServices;
        private readonly IUnimicroTokenServices _unimicroTokenServices;
        private readonly IExpenseHangfireServices _expenseHangfireServices;

        public RecurringJobServices(IBoligmappaTokenServices boligmappaTokenServices,
                                    ISharepointTokenRenewalServices sharepointTokenRenewalServices,
                                    IBookingRecurringJobServices bookingRecurringJobServices,
                                    IDailyNotificationRecurringHangfireServices dailyNotificationRecurringJobServices,
                                    IEquipmentRecurringHangfireServices equipmentRecurringHangfireServices,
                                    IProductsToBePickedHangfireServices productsToBePickedHangfireServices,
                                    IChecklistBackgroundJobHangfireServices checklistBackgroundJobHangfireServices,
                                    IOrderRecurringJobServices orderRecurringJobServices,
                                    ITicketHangfireServices ticketingJobServices,
                                    ITimerRecurringJobServices timerRecurringJobServices,
                                    IVismaSignRecurringJobServices vismaSignRecurringJobServices,
                                    IUnimicroTokenServices unimicroTokenServices,
                                    IExpenseHangfireServices expenseHangfireServices,
                                    ICurrencyHangfireServices currencyHangfireServices)
        {
            _boligmappaTokenServices = boligmappaTokenServices;
            _sharepointTokenRenewalServices = sharepointTokenRenewalServices;
            _bookingRecurringJobServices = bookingRecurringJobServices;
            _dailyNotificationRecurringJobServices = dailyNotificationRecurringJobServices;
            _equipmentRecurringHangfireServices = equipmentRecurringHangfireServices;
            _productsToBePickedHangfireServices = productsToBePickedHangfireServices;
            _checklistBackgroundJobHangfireServices = checklistBackgroundJobHangfireServices;
            _orderRecurringJobServices = orderRecurringJobServices;
            _ticketingJobServices = ticketingJobServices;
            _timerRecurringJobServices = timerRecurringJobServices;
            _vismaSignRecurringJobServices = vismaSignRecurringJobServices;
            _expenseHangfireServices = expenseHangfireServices;
            _currencyHangfireServices = currencyHangfireServices;
            _unimicroTokenServices = unimicroTokenServices;
        }

        // This method will be called by Hangfire at the specified interval
        public void SyncAllTenantAzureConfigeOnChecklistApiUsingHangfire()
        {
            // Call the RenewTokensUsingHangfire method with the necessary parameters
            _checklistBackgroundJobHangfireServices.SyncAzureConfigOnChecklistTenant(null);
        }

        

        // This method will be called by Hangfire at the specified interval
        public void RenewAllTenantUniMicroTokensUsingHangfire()
        {
            // Call the RenewTokensUsingHangfire method with the necessary parameters
            _unimicroTokenServices.RenewAllTenantTokensUsingHangfire();
        }

        public void UpdateWrepOrderTotals(int DaysBackInTime )
        {
            // Call the UpdateWrepOrderTotals method with the necessary parameters
            _orderRecurringJobServices.UpdateWrepOrderTotals(DaysBackInTime);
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

        public void UploadVismaSignedDocumentsToDms()
        {
            _vismaSignRecurringJobServices.UploadAllSignedDocumentToDms();
        }

        public void SendMonthlyExpenseReportSummary()
        {
            _expenseHangfireServices.SendMonthlyExpenseReportPerEmployeeForAllTenants();
        }

        public void SendEquipmentInspecitonSummary()
        {
            _dailyNotificationRecurringJobServices.SendInspecitonSummary();
        }

        public void SendEquipmentDueDateReminderToCustomer()
        {
            _dailyNotificationRecurringJobServices.SendInspecitonDueDateNotificationToCustomer();
        }

        public void SendDailyNotificationReminder()
        {
            _dailyNotificationRecurringJobServices.SendDailyNotificationReminder();
        }

        public void SendProductsToBePicked()
        {
            _productsToBePickedHangfireServices.AvailableStockNotificationViaHangfire();
        }

        public void AutoRenewSubscriptionsAndTokens()
        {
            _ticketingJobServices.CreateGraphWebhookOutlookMail();
        }
        public void CloseAllOpenTimerForAllTenants()
        {
            _timerRecurringJobServices.CloseAllOpenTimerForAllTenants();
        }

        public void AutoUpdateCurrencies()
        {
            _currencyHangfireServices.AutoUpdateAllCurrencies();
        }
    }
}