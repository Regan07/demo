// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Avalia.Urdal.API.Services;
// using Avalia.Urdal.API.Services.Interfaces;
// using Avalia.Urdal.BLL.Models;
// using Avalia.Urdal.DAL.Interfaces;
// using Avalia.Urdal.DAL.Models;
// using Microsoft.Extensions.Configuration;
// using Moq;
// using Xunit;

// namespace Avalia.Urdal.Test;

// public class UniMicroServicesTest
// {
//     private readonly Mock<IUniMicroAPIConfiguration> _uniMicroAPIConfigurationMock = new();
//     private readonly Mock<IConfiguration> _configurationMock = new();
//     private readonly Mock<IDBRepository<UniMicroConfiguration>> _uniMicroConfigRepositoryMock = new();
//     private readonly Mock<IDBRepository<CustomerAddress>> _customerAddressRepositoryMock = new();
//     private readonly Mock<IDBRepository<Contact>> _contactRepositoryMock = new();
//     private readonly Mock<IDBRepository<Customer>> _customerRepositoryMock = new();
//     private readonly Mock<IDBRepository<User>> _userRepositoryMock = new();
//     private readonly Mock<IDBRepository<ProductUnit>> _productUnitsRepositoryMock = new();
//     private readonly Mock<IDBRepository<Invoice>> _invoicesRepositoryMock = new();
//     private readonly Mock<IDBRepository<Order>> _orderRepositoryMock = new();
//     private readonly Mock<IDBRepository<Project>> _projectRepositoryMock = new();
//     private readonly Mock<IDBRepository<OrderOverview>> _orderOverviewRepositoryMock = new();
//     private readonly Mock<IDBRepository<InvoiceItem>> _invoiceItemsRepositoryMock = new();
//     private readonly Mock<IDBRepository<WorkType>> _workTypesRepositoryMock = new();
//     private readonly Mock<IDBRepository<Hour>> _hoursRepositoryMock = new();
//     private readonly Mock<IDBRepository<Product>> _productsRepositoryMock = new();
//     private readonly Mock<IDBRepository<CurrencyList>> _currencyListRepositoryMock = new();
//     private readonly Mock<IDBRepository<SystemConfiguration>> _systemConfigurationRepositoryMock = new();
//     private readonly Mock<ILoggerManager> _loggerMock = new();

//     private UniMicroServices CreateService()
//     {
//         return new UniMicroServices(
//             _configurationMock.Object,
//             _uniMicroAPIConfigurationMock.Object,
//             _uniMicroConfigRepositoryMock.Object,
//             _customerAddressRepositoryMock.Object,
//             _customerRepositoryMock.Object,
//             _contactRepositoryMock.Object,
//             _userRepositoryMock.Object,
//             _productUnitsRepositoryMock.Object,
//             _orderOverviewRepositoryMock.Object,
//             _invoicesRepositoryMock.Object,
//             _orderRepositoryMock.Object,
//             _projectRepositoryMock.Object,
//             _invoiceItemsRepositoryMock.Object,
//             _productsRepositoryMock.Object,
//             _workTypesRepositoryMock.Object,
//             _hoursRepositoryMock.Object,
//             _currencyListRepositoryMock.Object,
//             _systemConfigurationRepositoryMock.Object,
//             _loggerMock.Object
//         );
//     }

//     [Fact]
//     public async Task CreateInvoice_WithValidProductItem_ReturnsInvoiceResponse()
//     {
//         // Arrange
//         var service = CreateService();
//         var invoice = new Invoice
//         {
//             Id = 1,
//             Invoice_Date = DateTime.UtcNow,
//             Due_Date = DateTime.UtcNow.AddDays(14),
//             Customer_Id = 10,
//             Order_Id = 20,
//             CurrencyRate = 1.5m,
//             InvoiceCurrencyId = 1,
//             OurReferenceName = "Ref",
//             Your_Reference = "YourRef",
//             Comments = "<b>Test</b>"
//         };
//         var invoiceItems = new List<InvoiceItem>
//         {
//             new InvoiceItem
//             {
//                 Product_Id = 100,
//                 Description = "Test Product",
//                 Qty = 2,
//                 Base_Price = 100,
//                 Vat = 25,
//                 Discount = 10,
//                 Unit_Id = 1,
//                 Sum_Ex_Vat = 200,
//                 Price = 250,
//                 Comments = "Item comment"
//             }
//         };

//         var customer = new Customer { Id = 10, UniMicro_Id = 123, Name = "CustomerName" };
//         var order = new Order { Id = 20, UniMicro_Id = 321 };
//         var product = new Product { Id = 100, UniMicro_Id = 555, Name = "ProductName" };
//         var unit = new ProductUnit { Id = 1, Name = "EA" };
//         var currency = new CurrencyList { Id = 1, Name = "NOK" };
//         var uniMicroCurrency = new UniMicroCurrency { ID = 1, Name = "NOK" };

//         _customerRepositoryMock.Setup(r => r.GetSingle(It.IsAny<Func<Customer, bool>>()))
//             .ReturnsAsync(customer);
//         _orderRepositoryMock.Setup(r => r.GetById(20)).ReturnsAsync(order);
//         _productsRepositoryMock.Setup(r => r.GetMultiple(It.IsAny<Func<Product, bool>>()))
//             .ReturnsAsync(new List<Product> { product });
//         _productUnitsRepositoryMock.Setup(r => r.GetAll()).ReturnsAsync(new List<ProductUnit> { unit });
//         _workTypesRepositoryMock.Setup(r => r.GetAll()).ReturnsAsync(new List<WorkType>());
//         _hoursRepositoryMock.Setup(r => r.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>())
//             .ReturnsAsync(new List<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>());
//         _currencyListRepositoryMock.Setup(r => r.GetById(1)).ReturnsAsync(currency);
//         _systemConfigurationRepositoryMock.Setup(r => r.GetSingle(It.IsAny<Func<SystemConfiguration, bool>>()))
//             .ReturnsAsync((SystemConfiguration)null);

//         // Mock GetCurrency and MakeAPIRequest via reflection or partial mock
//         var uniMicroServicesType = typeof(UniMicroServices);
//         var getCurrencyMethod = uniMicroServicesType.GetMethod("GetCurrency", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
//         var makeAPIRequestMethod = uniMicroServicesType.GetMethod("MakeAPIRequest", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

//         var uniMicroInvoiceResponse = new UniMicroInvoiceResponse { ID = 999 };
//         var uniMicroServices = new Mock<UniMicroServices>(
//             _uniMicroAPIConfigurationMock.Object,
//             _configurationMock.Object,
//             _uniMicroConfigRepositoryMock.Object,
//             _customerAddressRepositoryMock.Object,
//             _contactRepositoryMock.Object,
//             _customerRepositoryMock.Object,
//             _userRepositoryMock.Object,
//             _productUnitsRepositoryMock.Object,
//             _invoicesRepositoryMock.Object,
//             _orderRepositoryMock.Object,
//             _projectRepositoryMock.Object,
//             _orderOverviewRepositoryMock.Object,
//             _invoiceItemsRepositoryMock.Object,
//             _workTypesRepositoryMock.Object,
//             _hoursRepositoryMock.Object,
//             _productsRepositoryMock.Object,
//             _currencyListRepositoryMock.Object,
//             _systemConfigurationRepositoryMock.Object,
//             _loggerMock.Object
//         ) { CallBase = true };

//         uniMicroServices.Protected()
//             .Setup<Task<UniMicroCurrency>>("GetCurrency", ItExpr.IsAny<string>())
//             .ReturnsAsync(uniMicroCurrency);

//         uniMicroServices.Protected()
//             .Setup<Task<string>>("MakeAPIRequest", "POST", "api/biz/invoices", ItExpr.IsAny<UniMicroInvoice>())
//             .ReturnsAsync(Newtonsoft.Json.JsonConvert.SerializeObject(uniMicroInvoiceResponse));

//         // Act
//         var result = await uniMicroServices.Object
//             .GetType()
//             .GetMethod("createInvoice", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
//             .Invoke(uniMicroServices.Object, new object[] { invoice, invoiceItems }) as Task<UniMicroInvoiceResponse>;

//         var invoiceResponse = await result;

//         // Assert
//         Assert.NotNull(invoiceResponse);
//         Assert.Equal(999, invoiceResponse.ID);
//     }

//     [Fact]
//     public async Task CreateInvoice_ThrowsException_WhenCurrencyNotFound()
//     {
//         // Arrange
//         var service = CreateService();
//         var invoice = new Invoice
//         {
//             Id = 1,
//             Invoice_Date = DateTime.UtcNow,
//             Due_Date = DateTime.UtcNow.AddDays(14),
//             Customer_Id = 10,
//             Order_Id = 20,
//             CurrencyRate = 1.5m,
//             InvoiceCurrencyId = 1,
//             OurReferenceName = "Ref",
//             Your_Reference = "YourRef",
//             Comments = "<b>Test</b>"
//         };
//         var invoiceItems = new List<InvoiceItem>();

//         var customer = new Customer { Id = 10, UniMicro_Id = 123, Name = "CustomerName" };
//         var order = new Order { Id = 20, UniMicro_Id = 321 };
//         var currency = new CurrencyList { Id = 1, Name = "NOK" };

//         _customerRepositoryMock.Setup(r => r.GetSingle(It.IsAny<Func<Customer, bool>>()))
//             .ReturnsAsync(customer);
//         _orderRepositoryMock.Setup(r => r.GetById(20)).ReturnsAsync(order);
//         _productsRepositoryMock.Setup(r => r.GetMultiple(It.IsAny<Func<Product, bool>>()))
//             .ReturnsAsync(new List<Product>());
//         _productUnitsRepositoryMock.Setup(r => r.GetAll()).ReturnsAsync(new List<ProductUnit>());
//         _workTypesRepositoryMock.Setup(r => r.GetAll()).ReturnsAsync(new List<WorkType>());
//         _hoursRepositoryMock.Setup(r => r.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>())
//             .ReturnsAsync(new List<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>());
//         _currencyListRepositoryMock.Setup(r => r.GetById(1)).ReturnsAsync(currency);
//         _systemConfigurationRepositoryMock.Setup(r => r.GetSingle(It.IsAny<Func<SystemConfiguration, bool>>()))
//             .ReturnsAsync((SystemConfiguration)null);

//         var uniMicroServices = new Mock<UniMicroServices>(
//             _uniMicroAPIConfigurationMock.Object,
//             _configurationMock.Object,
//             _uniMicroConfigRepositoryMock.Object,
//             _customerAddressRepositoryMock.Object,
//             _contactRepositoryMock.Object,
//             _customerRepositoryMock.Object,
//             _userRepositoryMock.Object,
//             _productUnitsRepositoryMock.Object,
//             _invoicesRepositoryMock.Object,
//             _orderRepositoryMock.Object,
//             _projectRepositoryMock.Object,
//             _orderOverviewRepositoryMock.Object,
//             _invoiceItemsRepositoryMock.Object,
//             _workTypesRepositoryMock.Object,
//             _hoursRepositoryMock.Object,
//             _productsRepositoryMock.Object,
//             _currencyListRepositoryMock.Object,
//             _systemConfigurationRepositoryMock.Object,
//             _loggerMock.Object
//         ) { CallBase = true };

//         uniMicroServices.Protected()
//             .Setup<Task<UniMicroCurrency>>("GetCurrency", ItExpr.IsAny<string>())
//             .ReturnsAsync((UniMicroCurrency)null);

//         // Act & Assert
//         var ex = await Assert.ThrowsAsync<TargetInvocationException>(async () =>
//         {
//             var result = await (Task<UniMicroInvoiceResponse>)uniMicroServices.Object
//                 .GetType()
//                 .GetMethod("createInvoice", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
//                 .Invoke(uniMicroServices.Object, new object[] { invoice, invoiceItems });
//         });

//         Assert.Contains("Currency with code", ex.InnerException.Message);
//     }
// }
