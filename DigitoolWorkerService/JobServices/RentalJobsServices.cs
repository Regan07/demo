using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL;
using DigitoolWorkerService.Lib.Interface;

namespace DigitoolWorkerService.JobServices
{
    public class RentalJobsServices
    {
        private readonly IConfiguration _configuration;
        public RentalJobsServices(IConfiguration configuration) 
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
            RentalServicesV2 rentalServices = new RentalServicesV2(_configuration);
            //keeping the rental as the very first process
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
                try
                {
                    // invoice creation should go here!
                    rentalServices.CheckForNewRental(tenant, new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day)); //DONT CHANGE new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day) to DateTime.Now.Date, that will cause issues
                }
                catch (Exception ex)
                {
                    Log.Error("rentalServices.CheckForNewRental: " + ex.ToString());
                }

                try
                {
                    rentalServices.CreateNewInvoice(tenant);
                }
                catch (Exception ex)
                {
                    Log.Error("rentalServices.CreateNewInvoice: " + ex.ToString());
                }

                try
                {
                    rentalServices.CalculateRentalPercentageForEquipment(tenant);
                }
                catch (Exception ex)
                {
                    Log.Error("CalculateRentalPercentageForEquipment(): " + ex.ToString());
                }
            }

        }

    }
}
