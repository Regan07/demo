using System.Threading.Tasks;
using Xunit;
using Moq;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Newtonsoft.Json;

public class InvoiceServiceStralforsTests
{
    private async Task<Invoice> updateInvoiceCustomerData(Invoice invoice)
    {
        // Simulate the logic for updating invoice customer data
        var customer = JsonConvert.DeserializeObject<Customer>(invoice.CustomerData);
        var customerAddress = new CustomerAddress
        {
            Address1 = customer.Address,
            City = customer.City,
            PostCode = customer.PostCode
        };

        invoice.CustomerAddressData = JsonConvert.SerializeObject(customerAddress);
        return invoice;
    }

    public async Task<Invoice> InvokeUpdateInvoiceCustomerDataForTest(Invoice invoice) => await updateInvoiceCustomerData(invoice);
}
