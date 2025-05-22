using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Model;
using DigitoolWorkerService.Lib.Interface;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib
{
    public class IntegrationsServices : IIntegrationsServices
    {
        private readonly IPowerOfficeServices _powerOfficeServices;
        private readonly ITripletexServices _tripletexServices;
        private readonly IConfiguration _configuration;
        public IntegrationsServices(IConfiguration configuration)
        {
            _configuration = configuration;
            _powerOfficeServices = new PowerOfficeServices(_configuration);
            _tripletexServices = new TripletexServices(_configuration);
        }

        public void SyncSupplierInvoices(Tenant tenant, bool syncForEvery5Mins = false)
        {
            DBRepository<EnabledIntegration> enableIntegrationsRepo = new DBRepository<EnabledIntegration>(_configuration, tenant);
            var enabledIntegrations = enableIntegrationsRepo.GetSingle(x => x.Id > 0);
            if (enabledIntegrations != null && !string.IsNullOrEmpty(enabledIntegrations.Integrations))
            {
                List<string> integrations = new List<string>();
                integrations = JsonConvert.DeserializeObject<List<string>>(enabledIntegrations.Integrations);

                if (integrations.Count > 0)
                {

                    DBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, tenant);
                    var systemConfiguration = systemConfigRepo.GetSingle(x => x.Id > 0);
                    var autoImportSuppplierIvoiceEnabled = false;
                    if (systemConfiguration != null && systemConfiguration.AutoImportSupplierInvoices == true)
                    {
                        autoImportSuppplierIvoiceEnabled = true;
                    }

                    if (integrations.Contains(Constants.TRIPLETEX))
                    {
                        _tripletexServices.SyncSupplierInvoices(tenant, autoImportSuppplierIvoiceEnabled, syncForEvery5Mins);
                    }

                    if (integrations.Contains(Constants.POWEROFFICE))
                    {
                        _powerOfficeServices.SyncSupplierInvoices(tenant);
                    }
                }

            }
        }

        public void SyncSuppliersAndCustomersFromERP(Tenant tenant)
        {
            DBRepository<EnabledIntegration> enableIntegrationsRepo = new DBRepository<EnabledIntegration>(_configuration, tenant);
            var enabledIntegrations = enableIntegrationsRepo.GetSingle(x => x.Id > 0);
            if (enabledIntegrations != null && !string.IsNullOrEmpty(enabledIntegrations.Integrations))
            {
                List<string> integrations = new List<string>();
                integrations = JsonConvert.DeserializeObject<List<string>>(enabledIntegrations.Integrations);

                if (integrations.Contains(Constants.POWEROFFICE))
                {
                    DBRepository<PowerOfficeConfiguration> powerofficeConfigRepo = new DBRepository<PowerOfficeConfiguration>(_configuration, tenant);
                    var powerofficeConfigObj = powerofficeConfigRepo.GetSingle(x => x.Id > 0);
                    if (powerofficeConfigObj != null)
                    {
                        bool syncOnlySuppliers = false;
                        if (tenant.Domain == "scanlift"
                            || tenant.Domain == "scanliftmaskin_no"
                            || tenant.Domain == "alphamaskin_no")
                        {
                            syncOnlySuppliers = true;
                        }

                        if (syncOnlySuppliers)
                        {
                            _powerOfficeServices.SyncSuppliers(tenant, powerofficeConfigObj);
                        }
                        else
                        {
                            _powerOfficeServices.SyncCustomers(tenant, powerofficeConfigObj);
                            _powerOfficeServices.SyncSuppliers(tenant, powerofficeConfigObj);
                        }

                        powerofficeConfigObj.FromERP_LastSyncedAt = DateTime.Now;
                        powerofficeConfigRepo.Update(powerofficeConfigObj);

                    }
                }
            }
        }

        public void SyncInvoicePaidStatus(Tenant tenant)
        {
            DBRepository<EnabledIntegration> enableIntegrationsRepo = new DBRepository<EnabledIntegration>(_configuration, tenant);
            var enabledIntegrations = enableIntegrationsRepo.GetSingle(x => x.Id > 0);
            if (enabledIntegrations != null && !string.IsNullOrEmpty(enabledIntegrations.Integrations))
            {
                List<string> integrations = new List<string>();
                integrations = JsonConvert.DeserializeObject<List<string>>(enabledIntegrations.Integrations);

                if (integrations.Contains(Constants.TRIPLETEX))
                {
                    _tripletexServices.UpdateInvoidePaidStatus(tenant);
                }

                if (integrations.Contains(Constants.POWEROFFICE))
                {
                    _powerOfficeServices.UpdateInvoidePaidStatus(tenant);
                }
            }
        }


        //public void FixOrderLineNames(Tenant tenant)
        //{
        //    DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>(tenant.DBName);
        //    var allInvoices = tripletexSupplierInvoiceRepo.GetAll();
        //    foreach (var invoice in allInvoices)
        //    {
        //        if(!string.IsNullOrEmpty(invoice.OrderLines))
        //        {
        //            var orderLines = JsonConvert.DeserializeObject<List<TripletexOrderLine>>(invoice.OrderLines);
        //            if(orderLines != null && orderLines.Count > 0)
        //            {
        //                foreach (var line in orderLines)
        //                {
        //                    if (string.IsNullOrEmpty(line.description) && line.product != null)
        //                    {
        //                        line.description = line.product.name;
        //                    }
        //                }
        //                invoice.OrderLines = JsonConvert.SerializeObject(orderLines);
        //                tripletexSupplierInvoiceRepo.Update(invoice);
        //            }
        //        }
        //    }
        //}


    }
}
