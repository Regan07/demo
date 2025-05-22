using DigitoolService.Lib.DAL.AdminModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolWorkerService.Lib.Interface
{
    public interface IIntegrationsServices
    {
        void SyncInvoicePaidStatus(Tenant tenant);
        void SyncSupplierInvoices(Tenant tenant, bool syncForEvery5Mins = false);
        void SyncSuppliersAndCustomersFromERP(Tenant tenant);
    }
}
