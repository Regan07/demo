namespace DigitoolWorkerService.Lib
{
    public class HangfireQueue
    {
        public const string InstantRentalJobQueue = "instant-rental-jobs";
        public const string InstantAllOtherJobQueue = "instant-allother-jobs";
        public const string SupplierInvoiceJobQueue = "supplierinvoice-jobs";
        public const string DailyJobQueueName = "daily-jobs";
    }
}
