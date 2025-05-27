using DigitoolService.Lib;
using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolWorkerService.Lib.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolWorkerService.JobServices
{
    public class AllDailyJobServices
    {
        private readonly IConfiguration _configuration;
        public AllDailyJobServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void RunJobs(string domain)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            StockSnapshotServices stockSnapshotServices = new StockSnapshotServices(_configuration);
            NotificationServices smsNotificationSenderServices = new NotificationServices(_configuration);
            IIntegrationsServices integrationsServices = new IntegrationsServices(_configuration);
            EquipmentServices equipmentServices = new EquipmentServices(_configuration);
            BackgroundJobServices backgroundJobServices = new BackgroundJobServices(_configuration);

            var tenant = adminDBRepository.GetSingle(x => x.Domain == domain);
            if(tenant == null)
            {
                throw new Exception($"Tenant {domain} is not found!");
            }

            try
            {
                backgroundJobServices.SendMonthlyExpenseReportPerEmployee(tenant);
            }
            catch (Exception ex)
            {
                Log.Error("backgroundJobServices.ExecuteBackgroundJobs : " + ex.ToString());
            }


            try
            {
                // adding stock snapshot
                if (tenant.Domain != "broderiservice_no" && tenant.Domain != "lakkspesialisten_no")//exluding it only for Broder
                {
                    stockSnapshotServices.AddStockSnapshot(tenant);
                }
            }
            catch (Exception ex)
            {
                Log.Error("AddStockSnapshot(): " + ex.ToString());
            }

            try
            {
                //smsNotificationSenderServices.SendNextVisitRemider(tenant, currentTime); as Kent said on 12.4.2024 I am commenting this method out
                smsNotificationSenderServices.SendBudgetExceededAlert(tenant, DateTime.Now); // it must run once in a day
            }
            catch (Exception ex)
            {
                Log.Error("SendBudgetExceededAlert(): " + ex.ToString());
            }

            try
            {
                equipmentServices.UpdateEquipmentOwnStatusHavingPastDueDate(tenant);
            }
            catch (Exception ex)
            {
                Log.Error("UpdateEquipmentOwnStatusHavingPastDueDate(): " + ex.ToString());
            }
            //try
            //{

            //    //productPriceUpdator.DoUpdate(tenant);
            //}
            //catch(Exception ex)
            //{

            //}


            try
            {
                integrationsServices.SyncInvoicePaidStatus(tenant);
            }
            catch (Exception ex)
            {
                Log.Error("SyncInvoicePaidStatus(): " + ex.ToString());
            }

            if (tenant.Domain == "blikra"
                || tenant.Domain == "ftklima_no"
                || tenant.Domain == "urdal"
                || tenant.Domain == "energikontroll_com"
                || tenant.Domain == "scanliftmaskin_no"
                || tenant.Domain == "andheimkulde_no"
                || tenant.Domain == "termoteam_no"
                || tenant.Domain == "hkmaskinservice_no"
                || tenant.Domain == "powermec_no"
                || tenant.Domain == "urdklima_no"//urd oppdal
                || tenant.Domain == "urd_klima_no"//urd sandness
                || tenant.Domain == "ave_no"
                || tenant.Domain == "vestassistanse_no")
            {
                try
                {
                    Log.Info($"running this only for {tenant.Domain}!");
                    integrationsServices.SyncSupplierInvoices(tenant);
                }
                catch (Exception ex)
                {
                    Log.Error("SyncSupplierInvoices(): " + ex.ToString());
                }
            }

            if (tenant.Domain == "ttutleie_no")
            {
                try
                {
                    //trucktech equipment syncing
                    TruckTechEquipmentsMovingServices truckTechEquipmentsMovingServices = new TruckTechEquipmentsMovingServices(_configuration);
                    truckTechEquipmentsMovingServices.MoveEquipments();
                }
                catch (Exception ex)
                {
                    Log.Error("MoveEquipments(): " + ex.ToString());
                }
            }


            //doing a temporary fix for doing lakks syncing

            //Lakks Visma integration  //update this only on staging for now
            if (tenant.Domain == "lakkspesialisten_no")
            {

                try
                {
                    LakksVismaServices lakksVismaServices = new LakksVismaServices(_configuration);
                    //Tenant lakksTenant = new Tenant();
                    //lakksTenant.Domain = "lakkspesialisten_no";
                    //lakksTenant.DBName = "digitool_lakkspesialisten_no_Lakkspesialisten";
                    //lakksTenant.CustomerDomain = "lakkspesialisten.no";
                    //lakksTenant.CustomerSubDomain = "lakkspesialisten.no";
                    lakksVismaServices.SyncFromVismaLakks(tenant);
                    Log.Info("Lakks syncing is done!");
                }
                catch (Exception ex)
                {
                    Log.Info("SyncFromLakksVisma(): " + ex.ToString());
                }
            }
        }
    }
}
