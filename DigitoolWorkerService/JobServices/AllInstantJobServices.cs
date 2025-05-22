using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigitoolWorkerService.Lib.Interface;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL;
using Microsoft.Graph;

namespace DigitoolWorkerService.JobServices
{
    public class AllInstantJobServices
    {
        private readonly IConfiguration _configuration;
        public AllInstantJobServices(IConfiguration configuration)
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
            StockSnapshotServices stockSnapshotServices = new StockSnapshotServices(_configuration);
            NotificationServices smsNotificationSenderServices = new NotificationServices(_configuration);
            IIntegrationsServices integrationsServices = new IntegrationsServices(_configuration);
            EquipmentServices equipmentServices = new EquipmentServices(_configuration);
            BackgroundJobServices backgroundJobServices = new BackgroundJobServices(_configuration);

            try
            {
                smsNotificationSenderServices.SendSmsToOrderCustomer(tenant, DateTime.Now);
            }
            catch (Exception ex)
            {
                Log.Error("smsNotificationSenderServices.SendSmsToOrderCustomer : " + ex.ToString());
            }

            try
            {
                backgroundJobServices.ExecuteBackgroundJobs(tenant);
            }
            catch (Exception ex)
            {
                Log.Error("backgroundJobServices.ExecuteBackgroundJobs : " + ex.ToString());
            }

            //Cordel integration should go here!
            if (tenant.Domain == "slk_no")
            {
                try
                {
                    CordelServices cordelServices = new CordelServices(_configuration);
                    cordelServices.SyncFromCordel(tenant);
                }
                catch (Exception ex)
                {
                    Log.Info("SyncFromCordel(): " + ex.ToString());
                }
            }

            if (tenant.Domain == "scanlift"
                || tenant.Domain == "scanliftmaskin_no"
                || tenant.Domain == "addvant_no"
                || tenant.Domain == "alphamaskin_no"
                || tenant.Domain == "urdklima_no"
                || tenant.Domain == "jnmaskin_no"
                || tenant.Domain == "tpn_as"
                || tenant.Domain == "truckutleie_no"
                || tenant.Domain == "tunglandas_com")
            {
                try
                {
                    //two way syncing of Supplier and Customer goes here
                    integrationsServices.SyncSuppliersAndCustomersFromERP(tenant);
                }
                catch (Exception ex)
                {
                    Log.Error("integrationsServices.SyncSuppliersAndCustomersFromERP: " + ex.ToString());
                }
            }


            try
            {
                if (tenant.Domain == "avalia_no" || tenant.Domain == "berg_sandboe_no")
                {
                    OrdrestyringServices ordrestyringServices = new OrdrestyringServices(_configuration);
                    string apiKey = "l46NOUKwSsOBg4Px";
                    if (tenant.Domain == "berg_sandboe_no")
                    {
                        apiKey = "A28biB0kNHLeISYp";
                    }
                    //RUN it with Hangfire
                    //BackgroundJob.Enqueue(() => ordrestyringServices.SyncAllFromOrdrestyring(tenant, apiKey););
                    ordrestyringServices.SyncAllFromOrdrestyring(tenant, apiKey);
                }
            }
            catch (Exception ex)
            {
                Log.Error("ordrestyringServices.SyncAllFromOrdrestyring() : " + ex.ToString());
            }

        }
    }
}
