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
        bool TestPO();
        GoApi.Party.Customer CreateCustomer(Contact contact);
        GoApi.Party.Customer UpdateCustomer(Contact contact);
        bool DeleteCustomer(Contact contact);
        bool DeleteCustomers(List<Contact> contacts);
        bool ReadProducts();
        GoApi.Products.Product CreateProduct(Product product);
        GoApi.Products.Product UpdateProduct(Product product);
        bool DeleteProduct(Product product);
        bool DeleteProducts(List<Product> products);

        /*OutgoingInvoice AddInvoice(Invoice invoice);*/
        /*OutgoingInvoice UpdateInvoice(Invoice invoice);*/
        bool DeleteInvoice(Invoice invoice);
        bool DeleteInvoices(List<Invoice> invoices);
        /*List<InvoiceItem> AddInvoiceItems(string invoiceId, List<InvoiceItem> invoiceItems);*/
        bool DeleteInvoiceItem(Invoice invoice, long itemId);
    }
}
