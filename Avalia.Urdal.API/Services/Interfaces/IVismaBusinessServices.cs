using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaBusinessServices
    {
        Task<VismaBusinessApiConfiguration> GetAccessToken(VismaBusinessApiConfiguration model);
        Task<Customer> SyncCustomer(Customer customer);

        //Task<VismaBusinessOrderModel> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);
        Task<VismaBusinessBatch> SyncInvoiceBatch(Invoice invoice, Customer newCustomerSyncedToVisma = null);
        Task<List<VismaBusinessVoucherTypes>> GetVoucherTypes();
        Task<List<VismaBusinessCurrency>> GetCurrencies();
        Task<List<VismaBusinessOrgUnitModel>> GetAllOrgUnit7Values();
        Task Sync_EquipmentSerialNumberOn_Orgnum7(string number, string name, bool doVismaLiveCheck = true);
    }
}
