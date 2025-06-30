// using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Avalia.Urdal.API.Services;
// using Avalia.Urdal.API.Services.Interfaces;
// using Avalia.Urdal.BLL.Models;
// using Avalia.Urdal.DAL.Interfaces;
// using Avalia.Urdal.DAL.Models;
// using Avalia.Urdal.DAL.ViewModels;
// using Avalia.Urdal.DTO;
// using Avalia.Urdal.DTO.Projections;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Configuration;
// using Moq;
// using Xunit;
// using System.Linq.Expressions;

// namespace Avalia.Urdal.Test
// {
//     public class InvoiceServicesTests
//     {
//         private readonly Mock<IAuthServices> _authServicesMock = new();
//         private readonly Mock<IDBRepository<Invoice>> _invoiceRepositoryMock = new();
//         private readonly Mock<IDBRepository<InvoiceItem>> _invoiceItemRepositoryMock = new();
//         private readonly Mock<IDBRepository<InvoiceHistory>> _invoiceHistoryRepositoryMock = new();
//         private readonly Mock<IDBRepository<InvoiceItemHistory>> _invoiceItemHistoryRepositoryMock = new();
//         private readonly Mock<IDBRepository<InvoiceSetting>> _invoiceSettingRepositoryMock = new();
//         private readonly Mock<IDBRepository<Customer>> _companyRepositoryMock = new();
//         private readonly Mock<IDBRepository<Product>> _productRepositoryMock = new();
//         private readonly Mock<IDBRepository<Hour>> _hoursRepositoryMock = new();
//         private readonly Mock<IDBRepository<OrderProduct>> _orderProductRepositoryMock = new();
//         private readonly Mock<IDBRepository<Order>> _orderRepositoryMock = new();
//         private readonly Mock<IDBRepository<ProductTax>> _productTaxRepositoryMock = new();
//         private readonly Mock<IDBRepository<CustomerAddress>> _customerAddressRepositoryMock = new();
//         private readonly Mock<IDBRepository<User>> _usersRepositoryMock = new();
//         private readonly Mock<IDBRepository<Contact>> _contactsRepositoryMock = new();
//         private readonly Mock<IDBRepository<ProductUnit>> _unitsRepositoryMock = new();
//         private readonly Mock<IDBRepository<OrderOverview>> _orderOverviewRepositoryMock = new();
//         private readonly Mock<IDBRepository<CommonSetting>> _commonSettingsRepositoryMock = new();
//         private readonly Mock<IDBRepository<Project>> _projectsRepositoryMock = new();
//         private readonly Mock<IDBRepository<OrderHistory>> _orderHistoryRepositoryMock = new();
//         private readonly Mock<IDBRepository<OrderStatusList>> _orderStatusListRepositoryMock = new();
//         private readonly Mock<IDBRepository<InvoiceActivity>> _invoiceActivitiesRepositoryMock = new();
//         private readonly Mock<IDBRepository<Equipment>> _equipmentRepositoryMock = new();
//         private readonly Mock<IDBRepository<OrderEquipment>> _orderEquipmentRepositoryMock = new();
//         private readonly Mock<IMapper> _mapperMock = new();
//         private readonly Mock<IConfiguration> _configurationMock = new();
//         private readonly Mock<ISyncForIntegrations> _syncForIntegrationsMock = new();
//         private readonly Mock<IInvoicePdfServices> _invoicePdfServicesMock = new();
//         private readonly Mock<IEHFServices> _ehfServicesMock = new();
//         private readonly Mock<IDocumentManagementServices> _documentManagementServicesMock = new();
//         private readonly Mock<IOrderOverviewServices> _orderOverviewServicesMock = new();
//         private readonly Mock<IOrderProductServices> _orderProductServicesMock = new();
//         private readonly Mock<ICertificateServices> _certificateServicesMock = new();
//         private readonly Mock<IDBRepository<ProductInvoiceAttachment>> _productInvoiceAttachmentsRepositoryMock = new();
//         private readonly Mock<IDBRepository<InvoiceAttachmentFile>> _invoiceAttachmentsRepositoryMock = new();
//         private readonly Mock<IDBRepository<SystemConfiguration_V2>> _systemConfigV2RepositoryMock = new();
//         private readonly Mock<IDBRepository<Translation>> _translationRepositoryMock = new();
//         private readonly Mock<IDBRepository<DrainFill>> _drainFillRepositoryMock = new();
//         private readonly Mock<IDBRepository<Currency>> _currencyRepositoryMock = new();
//         private readonly Mock<IDBRepository<PackingListItem>> _packingListItemsRepositoryMock = new();
//         private readonly Mock<IDBRepository<DAL.Models.DeliveryTerm>> _deliveryTermRepositoryMock = new();
//         private readonly Mock<IDBRepository<PaymentMethodBankDetail>> _paymentMethodBankRepositoryMock = new();
//         private readonly Mock<IDBRepository<PackingList>> _packingListsRepositoryMock = new();
//         private readonly Mock<IDBRepository<PaymentMethod>> _paymentMethodRepositoryMock = new();
//         private readonly Mock<IDBRepository<ProductWorkFlow>> _productWorkflowRepositoryMock = new();
//         private readonly Mock<IDBRepository<Customer>> _customerRepositoryMock = new();

//         private InvoiceServices CreateService()
//         {
//             return new InvoiceServices(
//                 _authServicesMock.Object,
//                 _invoiceRepositoryMock.Object,
//                 _invoiceItemRepositoryMock.Object,
//                 _invoiceHistoryRepositoryMock.Object,
//                 _invoiceItemHistoryRepositoryMock.Object,
//                 _invoiceSettingRepositoryMock.Object,
//                 _companyRepositoryMock.Object,
//                 _productRepositoryMock.Object,
//                 _hoursRepositoryMock.Object,
//                 _orderProductRepositoryMock.Object,
//                 _orderRepositoryMock.Object,
//                 _productTaxRepositoryMock.Object,
//                 null, // workTypeRepository
//                 _customerAddressRepositoryMock.Object,
//                 _usersRepositoryMock.Object,
//                 _contactsRepositoryMock.Object,
//                 _unitsRepositoryMock.Object,
//                 _orderOverviewRepositoryMock.Object,
//                 _commonSettingsRepositoryMock.Object,
//                 _orderStatusListRepositoryMock.Object,
//                 _projectsRepositoryMock.Object,
//                 null, // systemConfigurationRepository
//                 _orderHistoryRepositoryMock.Object,
//                 _translationRepositoryMock.Object,
//                 _drainFillRepositoryMock.Object,
//                 _currencyRepositoryMock.Object,
//                 _invoiceActivitiesRepositoryMock.Object,
//                 _orderEquipmentRepositoryMock.Object,
//                 _equipmentRepositoryMock.Object,
//                 _packingListItemsRepositoryMock.Object,
//                 _packingListsRepositoryMock.Object,
//                 _customerRepositoryMock.Object,
//                 _mapperMock.Object,
//                 _configurationMock.Object,
//                 _syncForIntegrationsMock.Object,
//                 _documentManagementServicesMock.Object,
//                 _orderOverviewServicesMock.Object,
//                 _invoicePdfServicesMock.Object,
//                 _ehfServicesMock.Object,
//                 _productInvoiceAttachmentsRepositoryMock.Object,
//                 _invoiceAttachmentsRepositoryMock.Object,
//                 _deliveryTermRepositoryMock.Object,
//                 _paymentMethodBankRepositoryMock.Object,
//                 _paymentMethodRepositoryMock.Object,
//                 _productWorkflowRepositoryMock.Object,
//                 _systemConfigV2RepositoryMock.Object,
//                 _orderProductServicesMock.Object,
//                 _certificateServicesMock.Object
//             );
//         }

//         [Fact]
//         public async Task CreateInvoiceFromOrderOverview_ThrowsException_WhenNotSyncedInvoiceExists()
//         {
//             // Arrange
//             var service = CreateService();
//             _syncForIntegrationsMock.Setup(x => x.NotSyncedInvoiceExists())
//                 .ReturnsAsync((Invoice)new Invoice());

//             // Act & Assert
//             await Assert.ThrowsAsync<Exception>(() => service.CreateInvoiceFromOrderOverview(1, true, new List<int>(), false));
//         }

//         [Fact]
//         public async Task CreateInvoiceFromOrderOverview_ThrowsException_WhenNoItemsToInvoice()
//         {
//             // Arrange
//             var service = CreateService();
//             _syncForIntegrationsMock.Setup(x => x.NotSyncedInvoiceExists())
//                 .ReturnsAsync((Invoice)null);
//             _syncForIntegrationsMock.Setup(x => x.GetEnabledIntegrations())
//                 .ReturnsAsync(new List<string>());
//             _orderRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Order { Id = 1 });
//             service.GetType().GetMethod("CanCreateInvoice", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
//                 ?.Invoke(service, new object[] { 1, new List<int>() });
//             // Simulate CanCreateInvoice returns false
//             // Act & Assert
//             await Assert.ThrowsAsync<Exception>(() => service.CreateInvoiceFromOrderOverview(1, true, new List<int>(), false));
//         }

//         [Fact]
//         public async Task ValidateStralfors_ReturnsValidationErrorList_WhenOrderExists()
//         {
//             // Arrange
//             var service = CreateService();
//             _orderRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Order { Id = 1 });
//             _translationRepositoryMock.Setup(x => x.GetAll())
//                 .ReturnsAsync(new List<Translation>());
//             _authServicesMock.Setup(x => x.GetSystemLang()).Returns("en");

//             // Act
//             var result = await service.ValidateStralfors(1);

//             // Assert
//             Assert.NotNull(result);
//             Assert.IsType<ActionResult<StralforsValidationErrorList>>(result);
//         }

//         [Fact]
//         public async Task ValidateStralfors_ReturnsErrorList_WhenOrderNotFound()
//         {
//             // Arrange
//             var service = CreateService();
//             _orderRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync((Order)null);
//             _translationRepositoryMock.Setup(x => x.GetAll())
//                 .ReturnsAsync(new List<Translation>());
//             _authServicesMock.Setup(x => x.GetSystemLang()).Returns("en");

//             // Act
//             var result = await service.ValidateStralfors(1);

//             // Assert
//             Assert.NotNull(result);
//             // Should still return a result even if order not found
//             Assert.IsType<ActionResult<StralforsValidationErrorList>>(result);
//         }

//         [Fact]
//         public void MakeSureInvoicelineCalculationIsCorrect_DoesNotThrow_WhenCalculationCorrect()
//         {
//             // Arrange
//             var service = CreateService();
//             var item = new InvoiceItem
//             {
//                 Description = "Test Item",
//                 Qty = 2,
//                 Base_Price = 100,
//                 Discount = 0,
//                 Sum_Ex_Vat = 200, // 2 * 100 * (1 - 0/100) = 200
//                 Vat = 25
//             };

//             // Act & Assert
//             var exception = Record.Exception(() => service.makeSureInvoicelineCalculationIsCorrect(item));
//             Assert.Null(exception);
//         }

//         [Fact]
//         public void MakeSureInvoicelineCalculationIsCorrect_ThrowsException_OnMismatch()
//         {
//             // Arrange
//             var service = CreateService();
//             var item = new InvoiceItem
//             {
//                 Description = "Test Item",
//                 Qty = 2,
//                 Base_Price = 100,
//                 Discount = 0,
//                 Sum_Ex_Vat = 150, // Should be 200, deliberate mismatch
//                 Vat = 25
//             };

//             // Act & Assert
//             var ex = Assert.Throws<Exception>(() => service.makeSureInvoicelineCalculationIsCorrect(item));
//             Assert.Contains("Mismatch found in sum excluding vat", ex.Message);
//         }

//         [Fact]
//         public async Task ConstructVirtualInvoiceAndInvoiceItems_ThrowsException_WhenOrderNotFound()
//         {
//             // Arrange
//             var service = CreateService();
//             _orderRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync((Order)null);

//             // Act & Assert
//             await Assert.ThrowsAsync<Exception>(() =>
//                 service.ConstructVirtualInvoiceAndInvoiceItems(1, new List<int>(), DateTime.Now));
//         }

//         [Fact]
//         public async Task ConstructVirtualInvoiceAndInvoiceItems_ThrowsException_WhenCannotCreateInvoice()
//         {
//             // Arrange
//             var service = CreateService();
//             _orderRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Order { Id = 1 });
            
//             // Mock the public method since we have access to it
//             var mockService = new Mock<InvoiceServices>(
//                 _authServicesMock.Object,
//                 _invoiceRepositoryMock.Object,
//                 _invoiceItemRepositoryMock.Object,
//                 _invoiceHistoryRepositoryMock.Object,
//                 _invoiceItemHistoryRepositoryMock.Object,
//                 _invoiceSettingRepositoryMock.Object,
//                 _companyRepositoryMock.Object,
//                 _productRepositoryMock.Object,
//                 _hoursRepositoryMock.Object,
//                 _orderProductRepositoryMock.Object,
//                 _orderRepositoryMock.Object,
//                 _productTaxRepositoryMock.Object,
//                 null, // workTypeRepository
//                 _customerAddressRepositoryMock.Object,
//                 _usersRepositoryMock.Object,
//                 _contactsRepositoryMock.Object,
//                 _unitsRepositoryMock.Object,
//                 _orderOverviewRepositoryMock.Object,
//                 _commonSettingsRepositoryMock.Object,
//                 _orderStatusListRepositoryMock.Object,
//                 _projectsRepositoryMock.Object,
//                 null, // systemConfigurationRepository
//                 _orderHistoryRepositoryMock.Object,
//                 _translationRepositoryMock.Object,
//                 _drainFillRepositoryMock.Object,
//                 _currencyRepositoryMock.Object,
//                 _invoiceActivitiesRepositoryMock.Object,
//                 _orderEquipmentRepositoryMock.Object,
//                 _equipmentRepositoryMock.Object,
//                 _packingListItemsRepositoryMock.Object,
//                 _packingListsRepositoryMock.Object,
//                 _customerRepositoryMock.Object,
//                 _mapperMock.Object,
//                 _configurationMock.Object,
//                 _syncForIntegrationsMock.Object,
//                 _documentManagementServicesMock.Object,
//                 _orderOverviewServicesMock.Object,
//                 _invoicePdfServicesMock.Object,
//                 _ehfServicesMock.Object,
//                 _productInvoiceAttachmentsRepositoryMock.Object,
//                 _invoiceAttachmentsRepositoryMock.Object,
//                 _deliveryTermRepositoryMock.Object,
//                 _paymentMethodBankRepositoryMock.Object,
//                 _paymentMethodRepositoryMock.Object,
//                 _productWorkflowRepositoryMock.Object,
//                 _systemConfigV2RepositoryMock.Object,
//                 _orderProductServicesMock.Object,
//                 _certificateServicesMock.Object
//             ) { CallBase = true };
            
//             mockService.Setup(x => x.CanCreateInvoice(It.IsAny<int>(), It.IsAny<List<int>>()))
//                 .ReturnsAsync(false);

//             // Act & Assert
//             await Assert.ThrowsAsync<Exception>(() =>
//                 mockService.Object.ConstructVirtualInvoiceAndInvoiceItems(1, new List<int>(), DateTime.Now));
//         }

//         [Fact]
//         public async Task AddOrUpdateInvoiceItems_ReturnsResult_WhenInvoiceExists()
//         {
//             // Arrange
//             var service = CreateService();
//             _invoiceRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Invoice { Id = 1 });
//             _invoiceItemRepositoryMock.Setup(x => x.Add(It.IsAny<InvoiceItem>(), false))
//                 .ReturnsAsync(new InvoiceItem { Id = 1 });

//             var items = new InvoiceItemBulkSave { Items = new List<InvoiceItem> { new InvoiceItem() } };
            
//             // Act
//             var result = await service.AddOrUpdateInvoiceItems(1, items);

//             // Assert
//             Assert.NotNull(result);
//         }

//         [Fact]
//         public async Task AddOrUpdateInvoiceItems_ReturnsEmptyResult_WhenInvoiceNotFound()
//         {
//             // Arrange
//             var service = CreateService();
//             _invoiceRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync((Invoice)null);

//             var items = new InvoiceItemBulkSave { Items = new List<InvoiceItem> { new InvoiceItem() } };
            
//             // Act
//             var result = await service.AddOrUpdateInvoiceItems(1, items);

//             // Assert
//             Assert.NotNull(result);
//             Assert.Empty(result.InvoiceItems);
//         }

//         [Fact]
//         public async Task AddInvoiceSendActivity_CreatesActivity_WhenInvoiceExists()
//         {
//             // Arrange
//             var service = CreateService();
//             var invoice = new Invoice { Id = 1 };
//             _invoiceActivitiesRepositoryMock.Setup(x => x.Add(It.IsAny<InvoiceActivity>(), false))
//                 .ReturnsAsync(new InvoiceActivity { Id = 1 });
            
//             // Act
//             await service.AddInvoiceSendActivity(invoice, 1, "Test Subject", new List<string> { "test@example.com" }, "test.pdf");
            
//             // Assert
//             _invoiceActivitiesRepositoryMock.Verify(x => x.Add(It.IsAny<InvoiceActivity>(), false), Times.Once);
//         }

//         [Fact]
//         public async Task PerformInvoicePOSTMethod_ThrowsException_WhenInvoiceNull()
//         {
//             // Arrange
//             var service = CreateService();
            
//             // Act & Assert
//             await Assert.ThrowsAsync<NullReferenceException>(() => service.PerformInvoicePOSTMethod(null, false, true));
//         }

//         [Fact]
//         public async Task CanCreateInvoice_ReturnsFalse_WhenNoItemsFound()
//         {
//             // Arrange
//             var service = CreateService();
//             _orderOverviewServicesMock.Setup(x => x.GetEntriesForInvoicing(It.IsAny<int>(), It.IsAny<List<int>>()))
//                 .ReturnsAsync(new List<OrderOverview>());
            
//             // Act
//             var result = await service.CanCreateInvoice(1, new List<int>());
            
//             // Assert
//             Assert.False(result);
//         }

//         [Fact]
//         public async Task GenerateKidNunmber_ReturnsKidNumber_WhenInvoiceNumberAndCustomerIdValid()
//         {
//             // Arrange
//             var service = CreateService();
            
//             // Act
//             var result = await service.GenerateKidNunmber("12345", 789);
            
//             // Assert
//             Assert.NotNull(result);
//             Assert.NotEmpty(result.KidNumber);
//         }

//         [Fact]
//         public void TestFunc_ReturnsTrue_WhenInputValid()
//         {
//             // Arrange
//             var service = CreateService();
            
//             // Act
//             var result = service.TestFunc("123");
            
//             // Assert
//             Assert.True(result);
//         }

//         [Fact]
//         public async Task PerformInvoicePUTMethod_ThrowsException_WhenInvoiceNull()
//         {
//             // Arrange
//             var service = CreateService();
            
//             // Act & Assert
//             await Assert.ThrowsAsync<NullReferenceException>(() => 
//                 service.PerformInvoicePUTMethod(null, new Dictionary<string, object>(), true));
//         }

//         [Fact]
//         public async Task PerformInvoicePUTMethod_UpdatesInvoice_WhenValid()
//         {
//             // Arrange
//             var service = CreateService();
//             var invoice = new Invoice { Id = 1 };
//             var parameters = new Dictionary<string, object>();
            
//             _invoiceRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(invoice);
//             _invoiceRepositoryMock.Setup(x => x.Update(It.IsAny<Invoice>(), false))
//                 .ReturnsAsync(invoice);
            
//             // Act
//             var result = await service.PerformInvoicePUTMethod(invoice, parameters, true);
            
//             // Assert
//             Assert.NotNull(result);
//             _invoiceRepositoryMock.Verify(x => x.Update(It.IsAny<Invoice>(), false), Times.Once);
//         }
        
//         [Fact]
//         public async Task BulkSaveForCreditNote_ThrowsException_WhenInvoiceNotFound()
//         {
//             // Arrange
//             var service = CreateService();
//             _invoiceRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync((Invoice)null);
            
//             var items = new InvoiceItemBulkSave { Items = new List<InvoiceItem>() };
            
//             // Act & Assert
//             await Assert.ThrowsAsync<Exception>(() => service.BulkSaveForCreditNote(1, items));
//         }
        
//         [Fact]
//         public async Task BulkSaveForCreditNote_CreatesCreditNote_WhenValid()
//         {
//             // Arrange
//             var service = CreateService();
//             var invoice = new Invoice { 
//                 Id = 1, 
//                 Order_Id = 1,
//                 Customer_Id = 1,
//                 Type = 1, // Regular invoice
//                 Invoice_Ref = null
//             };
            
//             _invoiceRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(invoice);
//             _invoiceRepositoryMock.Setup(x => x.Add(It.IsAny<Invoice>(), false))
//                 .ReturnsAsync(new Invoice { Id = 2, Type = 2 }); // Credit note
//             _invoiceItemRepositoryMock.Setup(x => x.Add(It.IsAny<InvoiceItem>(), false))
//                 .ReturnsAsync(new InvoiceItem { Id = 1 });
//             _orderRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Order { Id = 1 });
            
//             var items = new InvoiceItemBulkSave { 
//                 Items = new List<InvoiceItem> { 
//                     new InvoiceItem { 
//                         Id = 1, 
//                         Invoice_Id = 1,
//                         Description = "Test Item",
//                         Qty = 1,
//                         Base_Price = 100,
//                         Sum_Ex_Vat = 100
//                     } 
//                 } 
//             };
            
//             // Act
//             var result = await service.BulkSaveForCreditNote(1, items);
            
//             // Assert
//             Assert.NotNull(result);
//             _invoiceRepositoryMock.Verify(x => x.Add(It.IsAny<Invoice>(), false), Times.Once);
//         }
        
//         [Fact]
//         public async Task AddOrderHistory_AddsHistory_WhenOrderExists()
//         {
//             // Arrange
//             var service = CreateService();
//             var order = new Order { Id = 1 };
            
//             _orderHistoryRepositoryMock.Setup(x => x.Add(It.IsAny<OrderHistory>(), false))
//                 .ReturnsAsync(new OrderHistory { Id = 1 });
            
//             // Act
//             await service.addOrderHistory(order, "Test comment");
            
//             // Assert
//             _orderHistoryRepositoryMock.Verify(x => x.Add(It.IsAny<OrderHistory>(), false), Times.Once);
//         }
        
//         [Fact]
//         public async Task CheckIfCreditNoteAndReleaseInvoice_DoesNothing_WhenNotCreditNote()
//         {
//             // Arrange
//             var service = CreateService();
//             var invoice = new Invoice { 
//                 Id = 1, 
//                 Type = 1, // Regular invoice
//                 Invoice_Ref = null
//             };
            
//             // Act
//             await service.CheckIfCreditNoteAndReleaseInvoice(invoice);
            
//             // Assert
//             _invoiceRepositoryMock.Verify(x => x.Update(It.IsAny<Invoice>(), false), Times.Never);
//         }
        
//         [Fact]
//         public async Task CheckIfCreditNoteAndReleaseInvoice_UpdatesOriginalInvoice_WhenCreditNote()
//         {
//             // Arrange
//             var service = CreateService();
//             var originalInvoice = new Invoice { Id = 1, Has_CreditNote = false };
//             var creditNote = new Invoice { 
//                 Id = 2, 
//                 Type = 2, // Credit note
//                 Invoice_Ref = 1,
//                 Has_CreditNote = true
//             };
            
//             _invoiceRepositoryMock.Setup(x => x.GetById(1))
//                 .ReturnsAsync(originalInvoice);
//             _invoiceRepositoryMock.Setup(x => x.Update(It.IsAny<Invoice>(), false))
//                 .ReturnsAsync(originalInvoice);
            
//             // Act
//             await service.CheckIfCreditNoteAndReleaseInvoice(creditNote);
            
//             // Assert
//             _invoiceRepositoryMock.Verify(x => x.Update(It.IsAny<Invoice>(), false), Times.Once);
//         }
        
//         [Fact]
//         public async Task ReleaseInvoicedHoursAndOrderlines_ReleasesItems_WhenValid()
//         {
//             // Arrange
//             var service = CreateService();
//             var invoice = new Invoice { Id = 1 };
//             var invoiceItemIds = new List<int> { 1 };
            
//             _invoiceItemRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new InvoiceItem { 
//                     Id = 1,
//                     Linked_Hour_Id = 1,
//                     Linked_OrderProduct_Id = 1
//                 });
            
//             _hoursRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Hour { Id = 1 });
//             _hoursRepositoryMock.Setup(x => x.Update(It.IsAny<Hour>(), false))
//                 .ReturnsAsync(new Hour { Id = 1 });
            
//             _orderProductRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new OrderProduct { Id = 1 });
//             _orderProductRepositoryMock.Setup(x => x.Update(It.IsAny<OrderProduct>(), false))
//                 .ReturnsAsync(new OrderProduct { Id = 1 });
            
//             // Act
//             await service.ReleaseInvoicedHoursAndOrderlines(invoice, invoiceItemIds);
            
//             // Assert
//             _hoursRepositoryMock.Verify(x => x.Update(It.IsAny<Hour>(), false), Times.Once);
//             _orderProductRepositoryMock.Verify(x => x.Update(It.IsAny<OrderProduct>(), false), Times.Once);
//         }
        
//         [Fact]
//         public async Task CanStockBePutBackWhenCreationOfCreditNote_ReturnsFalse_WhenInvoiceNotFound()
//         {
//             // Arrange
//             var service = CreateService();
//             _invoiceRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync((Invoice)null);
            
//             // Act
//             var result = await service.CanStockBePutBackWhenCreationOfCreditNote(1);
            
//             // Assert
//             Assert.False(result);
//         }
        
//         [Fact]
//         public async Task CanStockBePutBackWhenCreationOfCreditNote_ReturnsTrue_WhenValidInvoice()
//         {
//             // Arrange
//             var service = CreateService();
//             _invoiceRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Invoice { 
//                     Id = 1,
//                     Exported_For_Uni = true,
//                     Type = 1 // Regular invoice
//                 });
            
//             // Act
//             var result = await service.CanStockBePutBackWhenCreationOfCreditNote(1);
            
//             // Assert
//             Assert.True(result);
//         }
        
//         [Fact]
//         public async Task ReleaseEntriesFromInvoiceOnCreationFailed_ReleasesEntries_WhenInvoiceExists()
//         {
//             // Arrange
//             var service = CreateService();
//             var invoice = new Invoice { Id = 1 };
            
//             _invoiceItemRepositoryMock.Setup(x => x.GetMultiple(It.IsAny<Expression<Func<InvoiceItem, bool>>>()))
//                 .ReturnsAsync(new List<InvoiceItem> { 
//                     new InvoiceItem { 
//                         Id = 1,
//                         Invoice_Id = 1,
//                         Linked_Hour_Id = 1,
//                         Linked_OrderProduct_Id = 1
//                     }
//                 });
            
//             _hoursRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new Hour { Id = 1 });
//             _hoursRepositoryMock.Setup(x => x.Update(It.IsAny<Hour>(), false))
//                 .ReturnsAsync(new Hour { Id = 1 });
            
//             _orderProductRepositoryMock.Setup(x => x.GetById(It.IsAny<int>()))
//                 .ReturnsAsync(new OrderProduct { Id = 1 });
//             _orderProductRepositoryMock.Setup(x => x.Update(It.IsAny<OrderProduct>(), false))
//                 .ReturnsAsync(new OrderProduct { Id = 1 });
            
//             // Act
//             await service.ReleaseEntriesFromInvoiceOnCreationFailed(invoice);
            
//             // Assert
//             _hoursRepositoryMock.Verify(x => x.Update(It.IsAny<Hour>(), false), Times.Once);
//             _orderProductRepositoryMock.Verify(x => x.Update(It.IsAny<OrderProduct>(), false), Times.Once);
//         }
        
//         [Fact]
//         public async Task CanCreateInvoice_ReturnsTrue_WhenItemsFound()
//         {
//             // Arrange
//             var service = CreateService();
//             _orderOverviewServicesMock.Setup(x => x.GetEntriesForInvoicing(It.IsAny<int>(), It.IsAny<List<int>>()))
//                 .ReturnsAsync(new List<OrderOverview> { new OrderOverview { Id = 1 } });
            
//             // Act
//             var result = await service.CanCreateInvoice(1, new List<int>());
            
//             // Assert
//             Assert.True(result);
//         }
//     }
// }
