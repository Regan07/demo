using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPowerOfficeServices
    {
        //bool IsPowerOffice_Active();
        //Task<bool> TestPO();
        Task<PowerOfficeCustomerSaveResponse> CreateCustomer(DAL.Models.Customer customer);
        Task<PowerOfficeCustomerSaveResponse> UpdateCustomer(DAL.Models.Customer customer);
        Task<bool> DeleteCustomer(DAL.Models.Customer customer);
        Task<bool> DeleteCustomers(List<DAL.Models.Customer> customer);

        Task<string> CreateOrUpdateProject(Order order);
        Task DeleteProject(Order order);
        Task<string> CreateOrUpdateProjectFromEquipment(Equipment equipment);

        Task<string> CreateOrUpdateContactPerson(Contact contact);
        Task<bool> DeleteContactPerson(Contact contact);

        //Task<bool> ReadProducts();
        Task<bool> checkProductNumberExist(string productnumber);
        Task<GoApi.Products.Product> CreateProduct(Product product);
        Task<GoApi.Products.Product> UpdateProduct(Product product);
        Task<bool> DeleteProduct(Product product);
        Task<bool> DeleteProducts(List<Product> products);

        //Task<OutgoingInvoice> AddInvoice(Invoice invoice);
        //Task<OutgoingInvoice> UpdateInvoice(Invoice invoice);
        //Task<bool> DeleteInvoice(Invoice invoice);
        //Task<bool> DeleteInvoices(List<Invoice> invoices);
        //Task<List<InvoiceItem>> AddInvoiceItems(string invoiceId, List<InvoiceItem> invoiceItems);
        //Task<bool> DeleteInvoiceItem(Invoice invoice, long itemId);
        //Task<bool> AddJournal(Invoice invoice, string reportContent);

        Task<string> MakSureCustomDimensionExists(Equipment equipment, int? dimensionOrdinal, bool multipleDimAllowed = false);
        Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);

        Task<int> GetLastInvoiceNumber(int lastInvoiceNumberInDigitool);

        Task<List<string>> DownloadSupplierInoiceImage(long voucherNo, string baseFolderPath);
        Task<string> PrepareHourReportHLTFile(List<HourReportsByEmployee> hours);
        Task<string> PrepareHourReportEXCELFile(List<HourReportsByEmployee> hours, bool groupedBySalaryCode = false);

        Task<Invoice> BulkSync_CreateOutgoingInvoiceAndReverse(Invoice invoiceObj);

        // Manual Journal Entry
        Task<bool> CreateManualJournalEntry(Order orderObj, IEnumerable<OrderOverviewForERPSync> orderLines, DateTime? journalDate);
        Task<bool> ReverseManualJournalEntry(Order orderObj, List<int> orderLinesIds);

        // Hour synchronization methods
        Task<List<int>> SyncHoursToPowerOffice(List<Hour> hours);
        Task<List<int>> RemoveHoursFromPowerOffice(List<Hour> hours);
    }
}
