using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigitoolService.Lib;
using DigitoolWorkerService.Lib.Interface;

namespace DigitoolWorkerService.JobServices
{
    public class SupplierInvoiceInstantJobsServices
    {
        private readonly IConfiguration _configuration;
        public SupplierInvoiceInstantJobsServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void RunJobs(string domain)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);

            var tenant = adminDBRepository.GetSingle(x => x.Domain == domain);
            if (tenant == null)
            {
                throw new Exception($"Tenant {domain} is not found!");
            }
            IIntegrationsServices integrationsServices = new IntegrationsServices(_configuration);

            //do the supplier invoice sync only for termoteam & hkmaskinservice_no tenant for every 5 mins
            try
            {
                if (tenant.Domain == "termoteam_no"
                    || tenant.Domain == "hkmaskinservice_no"
                    || tenant.Domain == "ftklima_no"
                    || tenant.Domain == "ave_no"
                    || tenant.Domain == "blikra")//enabling for ftklima as well as requested at #23772
                {
                    try
                    {
                        if (DateTime.Now.Hour > 6)//run this only after 6 AM
                        {
                            Log.Info($"running this only for {tenant.Domain}!");
                            integrationsServices.SyncSupplierInvoices(tenant, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("SyncSupplierInvoices(): " + ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("SyncSupplierInvoices().OnlyForTermoTeam and hkmaskinservice_no : " + ex.ToString());
            }
        }
    }
}
