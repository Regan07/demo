using Avalia.Urdal.DAL.Models;
using GoApi.Invoices;
using GoApi.Party;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPowerOfficeServices
    {
        //bool IsPowerOffice_Active();
        bool TestPO();
        string CreateCustomer(DAL.Models.Customer customer);
        string UpdateCustomer(DAL.Models.Customer customer);
        bool DeleteCustomer(DAL.Models.Customer customer);
        bool DeleteCustomers(List<DAL.Models.Customer> customer);

        string CreateOrUpdateProject(Order order);

        string CreateOrUpdateContactPerson(Contact contact);
        bool DeleteContactPerson(Contact contact);

        bool ReadProducts();
        bool checkProductNumberExist(string productnumber);
        GoApi.Products.Product CreateProduct(Product product);
        GoApi.Products.Product UpdateProduct(Product product);
        bool DeleteProduct(Product product);
        bool DeleteProducts(List<Product> products);

        OutgoingInvoice AddInvoice(Invoice invoice);
        OutgoingInvoice UpdateInvoice(Invoice invoice);
        bool DeleteInvoice(Invoice invoice);
        bool DeleteInvoices(List<Invoice> invoices);
        List<InvoiceItem> AddInvoiceItems(string invoiceId, List<InvoiceItem> invoiceItems);
        bool DeleteInvoiceItem(Invoice invoice, long itemId);
        bool AddJournal(Invoice invoice, string reportContent);
        bool AddOutgoingInvoiceVoucher(Invoice invoice, List<InvoiceItem> invoiceItems);

        string DownloadSupplierInoiceImage(long voucherNo, string filePath);
    }
}
