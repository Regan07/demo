using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hangfire;
using DigitoolService.Lib.Model;
using DigitoolWorkerService.Lib;
using Hangfire.Common;
using Hangfire.Storage;

namespace DigitoolWorkerService
{
    public class JobScheduler
    {
        private readonly IConfiguration _configuration;
        private const string allTenantsJobIdPrefix = "all_tenants_job";
        private readonly string dailyJobIdPrefix = "daily_jobs_";
        private readonly string rentalJobIdPrefix = "rental_jobs_";
        private readonly string supplierInvoiceJobIdPrefix = "supplier_invoice_jobs_";
        private readonly string allInstanceJobIdPrefix = "all_instance_jobs_";
        public JobScheduler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task RegisterAllTenantJobsAsync()
        {

            //remove all enqueued jobs
            var allJobs = JobStorage.Current.GetConnection().GetRecurringJobs();

            var dailyQueueJobs = allJobs
                .Where(job => job.Id.Equals(allTenantsJobIdPrefix)
                            || job.Id.StartsWith(dailyJobIdPrefix)
                            || job.Id.StartsWith(rentalJobIdPrefix)
                            || job.Id.StartsWith(supplierInvoiceJobIdPrefix)
                            || job.Id.StartsWith(allInstanceJobIdPrefix)
                            )
                .ToList();

            foreach (var job in dailyQueueJobs)
            {
                RecurringJob.RemoveIfExists(job.Id);
            }

            //Schedule the jobs

            //All Tenant Job - Need to run once per day
            RecurringJob.AddOrUpdate<ITenantJobService>(
                recurringJobId: allTenantsJobIdPrefix,
                queue: HangfireQueue.DailyJobQueueName,
                methodCall: x => x.RunDailyJob_ForAllTenants_Async(),
                cronExpression: Cron.Daily()
            );

            // Get all tenants from the database

            ITenantDBRepository<Tenant> digitoolTenantsRepository = new TenantDBRepository<Tenant>(_configuration["AdminDBConnectionString"]);
            var tenants = digitoolTenantsRepository.GetAllTenants();
            foreach (var tenant in tenants)
            {
                string domain = tenant.Domain;

                //Daily jobs - per day - Run once per day
                //RecurringJob.AddOrUpdate<ITenantJobService>(
                //    recurringJobId: $"daily_jobs_{domain}",
                //    queue: HangfireQueue.DailyJobQueueName,
                //    methodCall: x => x.RunDailyJobAsync(domain),
                //    cronExpression: Cron.Daily()
                //);

                //Rental Jobs - Per tenant - Need to run per 1 MIN
                if (tenant.Domain == "avalia_no"
                || tenant.Domain == "dfbergen_no"
                || tenant.Domain == "dfgroup_as"
                || tenant.Domain == "processdrive_com"
                || tenant.Domain == "processdrive"
                || tenant.Domain == "trucksalg_no"
                || tenant.Domain == "ttutleie_no"
                || tenant.Domain == "scanlift"
                || tenant.Domain == "scanliftmaskin_no"
                || tenant.Domain == "hkmaskinservice_no"
                || tenant.Domain == "tpn_as"
                || tenant.Domain == "truckutleie_no")
                {
                    RecurringJob.AddOrUpdate<ITenantJobService>(
                        recurringJobId: $"{rentalJobIdPrefix}{domain}",
                        queue: HangfireQueue.InstantRentalJobQueue,
                        methodCall: x => x.RunRentalJobAsync(domain),
                        cronExpression: Cron.Minutely()
                    );
                }

                ////Supplier Invoice Jobs - Per tenant - Need to run per 5 MIN
                //if (tenant.Domain == "termoteam_no"
                //    || tenant.Domain == "hkmaskinservice_no"
                //    || tenant.Domain == "ftklima_no"
                //    || tenant.Domain == "ave_no"
                //    || tenant.Domain == "blikra")//enabling for ftklima as well as requested at #23772
                //{
                //    RecurringJob.AddOrUpdate<ITenantJobService>(
                //        recurringJobId: $"supplier_invoice_jobs_{domain}",
                //        queue: HangfireQueue.SupplierInvoiceJobQueue,
                //        methodCall: x => x.RunSupplierInvoiceJobAsync(domain),
                //        cronExpression: "*/5 * * * *" // ⬅️ Every 5 minutes
                //    );
                //}

                ////All Instance Jobs - Per tenant - Need to run per 5 MIN
                //RecurringJob.AddOrUpdate<ITenantJobService>(
                //    recurringJobId: $"all_instance_jobs_{domain}",
                //    queue: HangfireQueue.InstantAllOtherJobQueue,
                //    methodCall: x => x.RunOtherInstanceJobAsync(domain),
                //    cronExpression: "*/5 * * * *" // ⬅️ Every 5 minutes
                //);
            }
        }
    }
}
