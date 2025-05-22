using DigitoolService.Lib;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigitoolWorkerService.JobServices;

namespace DigitoolWorkerService
{
    public class TenantJobService : ITenantJobService
    {
        private readonly IConfiguration _configuration;
        public TenantJobService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [DisableConcurrentExecution(timeoutInSeconds: 21600)]
        [AutomaticRetry(Attempts = 1, LogEvents = true)]
        public void RunDailyJob_ForAllTenants_Async()//Running all tenant jobs (EHF REport & Graph subscription renewal)
        {
            AllTenantJobsServices allTenantJobsServices = new AllTenantJobsServices(_configuration);
            allTenantJobsServices.RunJobs();
        }

        [DisableConcurrentExecution(timeoutInSeconds: 21600)]
        [AutomaticRetry(Attempts = 1, LogEvents = true)]
        public void RunDailyJobAsync(string tenantDomain)//Running for all other Daily jobs, Runs once per day
        {
            AllDailyJobServices allDailyJobServices = new AllDailyJobServices(_configuration);
            allDailyJobServices.RunJobs(tenantDomain);
        }

        [DisableConcurrentExecution(timeoutInSeconds: 21600)]
        [AutomaticRetry(Attempts = 1, LogEvents = true)]
        public void RunSupplierInvoiceJobAsync(string tenantDomain)//Only for Supplier invoice sync jobs - only for 5 mins interval syncing
        {
            SupplierInvoiceInstantJobsServices supplierInvoiceInstantJobsServices = new SupplierInvoiceInstantJobsServices(_configuration);
            supplierInvoiceInstantJobsServices.RunJobs(tenantDomain);
        }

        [DisableConcurrentExecution(timeoutInSeconds: 21600)]
        [AutomaticRetry(Attempts = 1, LogEvents = true)]
        public void RunRentalJobAsync(string tenantDomain)//Run every min, only for Rental jobs
        {
            RentalJobsServices rentalJobsServices = new RentalJobsServices(_configuration);
            rentalJobsServices.RunJobs(tenantDomain);
        }

        [DisableConcurrentExecution(timeoutInSeconds: 21600)]
        [AutomaticRetry(Attempts = 1, LogEvents = true)]
        public void RunOtherInstanceJobAsync(string tenantDomain)//Run every 5 mins
        {
            AllInstantJobServices allInstanceJobServices = new AllInstantJobServices(_configuration);
            allInstanceJobServices.RunJobs(tenantDomain);
        }
    }
}
