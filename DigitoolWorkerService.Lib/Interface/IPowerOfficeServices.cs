using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DTO;
using GoApi.Party;
using GoApi.Reporting.AccountTransactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolWorkerService.Lib.Interface
{
    public interface IPowerOfficeServices
    {
        TripletexSupplierInvoice ConstructInvoiceFromPOObject(AccountTransaction item, IEnumerable<DTO_OrderSimplifiedModel> orders);
        TripletexSupplierInvoice ImportFromEHFXml(Tenant tenant, string filePath, IEnumerable<DTO_OrderSimplifiedModel> orders, IEnumerable<DTO_ProductSimplifiedModel> allProducts);
        string MakSureCustomDimensionExists(Equipment equipment, PowerOfficeConfiguration _powerOfficeConfiguration, DBRepository<Equipment> _equipmentRepository);
        void SendManualJournalsForCost(Tenant tenant);
        void SyncCustomers(Tenant tenant, PowerOfficeConfiguration powerofficeConfigObj);
        void syncCustomersIntoToDigitool(List<GoApi.Party.Customer> customerList, List<DigitoolService.Lib.DAL.Models.Customer> allCustomers, string accessToken);
        void SyncSupplierInvoices(Tenant tenant);
        void SyncSuppliers(Tenant tenant, PowerOfficeConfiguration powerofficeConfigObj);
        void syncSuppliersIntoDigitool(Tenant tenant, List<Supplier> suppliersList, List<DigitoolService.Lib.DAL.Models.Customer> allCustomers, string accessToken);
        void Test(Tenant tenantObj);
        void UpdateInvoidePaidStatus(Tenant tenant);
    }
}
