using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolWorkerService
{
    public interface ITenantJobService
    {
        void RunDailyJob_ForAllTenants_Async();
        void RunDailyJobAsync(string tenantDomain);
        void RunOtherInstanceJobAsync(string tenantDomain);
        void RunRentalJobAsync(string tenantDomain);
        void RunSupplierInvoiceJobAsync(string tenantDomain);
    }
}
