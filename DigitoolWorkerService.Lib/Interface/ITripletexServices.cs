using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolWorkerService.Lib.Interface
{
    public interface ITripletexServices
    {

        TripletexProjectNumberAndOrderNumber getProjectAndOrderNumberFromVoucher(TripletexEntity voucherEntity, string token);
        List<TripletexSupplierInvoiceModel> GetSupplierInvoices(DateTime from, DateTime to, string apiUrl, string authToken);
        List<T> GetTripletexEntities<T>(string url, string authToken);
        void SyncSupplierInvoices(Tenant tenant, bool autoImportSuppplierIvoiceEnabled, bool syncForEvery5Mins);
        TripletexProjectNumberAndOrderNumber TestPNONExtraction(string voucherDescription);
        void Test_SyncSupplierInvoices(Tenant tenant, bool autoImportSuppplierIvoiceEnabled);
        void UpdateInvoidePaidStatus(Tenant tenant);
    }
}
