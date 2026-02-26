using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInvoiceServices
    {
        Task<Invoice> CreateInvoiceFromOrderOverview(int order_id, bool include_hours_and_products, List<int> specificOrderLines, bool isVipps, DateTime? invoiceDate = null, CreateInsuranceInvoiceRequest insuranceRequest = null);
        Task<bool> CanCreateInvoice(int order_id, List<int> specificOrderLines);

        Task<InvoiceAndInvoiceItems> ConstructVirtualInvoiceAndInvoiceItems(int order_id, List<int> specificOrderLineIds, DateTime invoiceDate, CreateInsuranceInvoiceRequest forInsuranceRequest = null);

        Task<IEnumerable<Invoice>> GetExistingStandardInvoices(int orderId);
        //Invoice CreateInvoiceFromOrder(int id, bool include_hours_and_products);
        Task<Invoice> CreateAkontoInvoice(int order_id);
        Task<InvoiceAndInvoiceItems> CreateInsuranceCustomerInvoice(CreateInsuranceInvoiceRequest request, bool onlyPreview = false);
        // string ExportInvoiceForVisma(List<int> invoiceIds);
        //string CreateInvoiceKIDNumber(string invoiceNumber, string customerAccNo);
        Task<string> ExportToUni(List<int> invoiceIds);
        Task<string> ExportInvoicesAsExcel(MultipleIntIds ids);
        Task<SharePointIdAndAzurePath> UploadInvoicePdfToDMS(Invoice invoice, string fileName);
        Task<InvoiceAndInvoiceItems> AddOrUpdateInvoiceItems(int invoiceId, InvoiceItemBulkSave items);
        Task<KidNumberStringObject> GenerateKidNunmber(string invoiceNumber, int customerId);
        Task<Invoice> PerformInvoicePOSTMethod(Invoice obj, bool doReverseStock, bool updateOrderStatus);
        Task<Invoice> PerformInvoicePUTMethod(Invoice obj, Dictionary<string, object> parameters, bool updateOrderStatus);
        Task CheckIfCreditNoteAndReleaseInvoice(Invoice obj);
        Task ReleaseInvoicedHoursAndOrderlines(Invoice invoiceObj, List<int> invoiceItemsIds);
        Task<InvoiceActivity> AddInvoiceSendActivity(Invoice invoiceObj, int type, string subject, List<string> recipients, string pdfName, string mailId = null, int openInvoiceLinkObjId = 0, string status = null);
        Task<string> GenerateExcelReport(IEnumerable<InvoiceReportPaginationModel> records);
        Task<string> GenerateExcelReportPerInvoiceRow(IEnumerable<InvoiceReportModelPerInvoiceRow> records);
        Task<string> GenerateExcelReserveReport(IEnumerable<InvoiceReserveModel> records);

        Task<bool> CanStockBePutBackWhenCreationOfCreditNote(int invoiceId);
        Task<string> GetInvoiceSenderEmail(string locale, SmtpConfiguration _smtpConfiguration);
        Task PutBackWarehouseQtiesOnDeletionOrCreditNoteCreation(Invoice invoice, List<int> invoiceItemsIds);
        bool TestFunc(string num);
        Task<InvoiceAndInvoiceItems> BulkSaveForCreditNote(int id, InvoiceItemBulkSave items, bool fromBulkSaveMethod = false);
        Task ClearRentalInvoiceIssuesOnSucessfulInvoiceCreation(int orderId);
        Task<ActionResult<StralforsValidationErrorList>> ValidateStralfors(int invoice_id, StralforsValidationRequest request);
    }
}
