using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL;
using DigitoolService.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigitoolService.Lib.Services;

namespace DigitoolWorkerService.JobServices
{
    public class AllTenantJobsServices
    {
        private readonly IConfiguration _configuration;
        public AllTenantJobsServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void RunJobs()
        {
            //SEND EHF REPORT
            var digicareLookupEnabled = _configuration["DigicareLookupEnabled"];
            if (digicareLookupEnabled == "true")
            {
                DigicareServices digicareServices = new DigicareServices(_configuration);

                //send for digitool
                {

                    string digitoolAdminConnString = "Server=vm-avaliacrm\\SQLEXPRESS;initial catalog=DigitoolAdmin;User Id=developer;Password=VNXpp9wXjRbweAfr7kfY4QJK;MultipleActiveResultSets=True;TrustServerCertificate=true;";
                    ITenantDBRepository<Tenant> digitoolTenantsRepository = new TenantDBRepository<Tenant>(digitoolAdminConnString);
                    var digitoolTenants = digitoolTenantsRepository.GetAllTenants();

                    digicareServices.SendEhfStatusAlert(digitoolTenants, digitoolAdminConnString);
                }

                //send for novap
                {

                    string novapAdminConnString = "Server=vm-avaliacrm\\SQLEXPRESS;initial catalog=NovapDigitalAdmin;User Id=developer;Password=VNXpp9wXjRbweAfr7kfY4QJK;MultipleActiveResultSets=True;TrustServerCertificate=true;";
                    ITenantDBRepository<Tenant> novapTenantsRepository = new TenantDBRepository<Tenant>(novapAdminConnString);
                    var novapTenants = novapTenantsRepository.GetAllTenants();

                    digicareServices.SendEhfStatusAlert(novapTenants, novapAdminConnString);
                }
            }


            //renew graph subscriptions
            //create / Update graph webhook subscription
            try
            {
                GraphSubscriptionServices graphSubscriptionServices = new GraphSubscriptionServices(_configuration);
                graphSubscriptionServices.CreateOrRenewEventSubscriptions();
            }
            catch (Exception ex)
            {
                Log.Error("graphSubscriptionServices.CreateOrRenewEventSubscriptions: " + ex.ToString());
            }
        }
    }
}
