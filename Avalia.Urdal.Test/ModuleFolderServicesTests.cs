// using Xunit;
// using Moq;
// using Avalia.Urdal.API.Services;
// using Avalia.Urdal.API.Services.Interfaces;
// using Avalia.Urdal.DAL.Interfaces;
// using Avalia.Urdal.DAL.Models;
// using Avalia.Urdal.DAL.AdminModels;
// using Microsoft.Extensions.Configuration;
// using Microsoft.AspNetCore.Hosting;
// using System.Threading.Tasks;
// using System.Collections.Generic;
// using System;
// using Avalia.Urdal.BLL.Models;
// using Newtonsoft.Json;
// using System.IO;

// namespace Avalia.Urdal.Test
// {
//     public class ModuleFolderServicesTests
//     {
//         private readonly Mock<ISharePointFolderServices> _sharePointFolderServices = new();
//         private readonly Mock<ISharePointGraphServices> _sharePointGraphServices = new();
//         private readonly Mock<IAzureFolderServices> _azureFolderServices = new();
//         private readonly Mock<IAzureStorageServices> _azureStorageServices = new();
//         private readonly Mock<IAuthServices> _authServices = new();
//         private readonly Mock<IDBRepository<User>> _userRepository = new();
//         private readonly Mock<IDBRepository<Customer>> _customerRepository = new();
//         private readonly Mock<IDBRepository<Lead>> _leadRepository = new();
//         private readonly Mock<IDBRepository<Building>> _buildingsRepository = new();
//         private readonly Mock<IDBRepository<ServiceContract>> _serviceContractRepository = new();
//         private readonly Mock<IDBRepository<Order>> _ordersRepository = new();
//         private readonly Mock<IDBRepository<OrderStatusList>> _orderStatusListRepository = new();
//         private readonly Mock<IDBRepository<OfferStatusList>> _offerStatusListRepository = new();
//         private readonly Mock<IDBRepository<InternalEquipment>> _internalEquipmentRepository = new();
//         private readonly Mock<IDBRepository<Equipment>> _equipmentRepo = new();
//         private readonly Mock<IDBRepository<ChemicalList>> _chemicalListRepo = new();
//         private readonly Mock<IDBRepository<Expertise>> _expertiseRepo = new();
//         private readonly Mock<IDBRepository<ToDo>> _todoRepo = new();
//         private readonly Mock<IDBRepository<User>> _usersRepo = new();
//         private readonly Mock<IDBRepository<Offer>> _offersRepo = new();
//         private readonly Mock<IDBRepository<Project>> _projectsRepo = new();
//         private readonly Mock<IDBRepository<Event>> _eventsRepo = new();
//         private readonly Mock<IDBRepository<Product>> _productsRepository = new();
//         private readonly Mock<IDBRepository<WarehouseOrder>> _warehouseOrderRepository = new();
//         private readonly Mock<IDBRepository<Expense>> _expensesRepository = new();
//         private readonly Mock<IAdminDBRepository<Tenant>> _tenantsRepository = new();
//         private readonly Mock<IDBRepository<DAL.Models.Translation>> _translationRepo = new();
//         private readonly Mock<IDBRepository<ProductionOrder>> _productionOrderRepository = new();
//         private readonly Mock<IDBRepository<Inspection>> _inspectionRepository = new();
//         private readonly Mock<IDBProcedureRepository> _dbProcedureRepository = new();
//         private readonly Mock<IConfiguration> _configuration = new();
//         private readonly Mock<IWebHostEnvironment> _hostingEnvironment = new();
//         private readonly Mock<IModuleServices> _modulePlaceholderServices = new();
//         private readonly Mock<IDBRepository<SystemConfiguration>> _systemConfigRepository = new();

//         private ModuleFolderServices CreateService(int dmsType = 1)
//         {
//             // Setup tenant and DMS type
//             _authServices.Setup(x => x.GetUserId()).Returns(1);
//             _authServices.Setup(x => x.GetDomain()).Returns("testdomain");
//             _tenantsRepository.Setup(x => x.GetSingle(It.IsAny<Func<Tenant, bool>>()))
//                 .ReturnsAsync(new Tenant { NotUsingSharePoint = dmsType == 2 });

//             return new ModuleFolderServices(
//                 _sharePointFolderServices.Object,
//                 _sharePointGraphServices.Object,
//                 _azureFolderServices.Object,
//                 _azureStorageServices.Object,
//                 null, // IInvoiceServices
//                 _authServices.Object,
//                 null, // IInvoicePdfServices
//                 _userRepository.Object,
//                 _customerRepository.Object,
//                 _leadRepository.Object,
//                 null, // IDBRepository<CustomerAddress>
//                 null, // IDBRepository<Contact>
//                 null, // IDBRepository<EquipmentModel>
//                 null, // IDBRepository<InvoiceItem>
//                 _internalEquipmentRepository.Object,
//                 null, // IDBRepository<EquipmentFabricate>
//                 null, // IDBRepository<OrderEquipment>
//                 null, // IDBRepository<OfferEquipment>
//                 _buildingsRepository.Object,
//                 _serviceContractRepository.Object,
//                 _ordersRepository.Object,
//                 _orderStatusListRepository.Object,
//                 _equipmentRepo.Object,
//                 null, // IDBRepository<EquipmentRefrigerantDetail>
//                 null, // IDBRepository<Refrigerant>
//                 _chemicalListRepo.Object,
//                 _expertiseRepo.Object,
//                 _usersRepo.Object,
//                 _offersRepo.Object,
//                 _projectsRepo.Object,
//                 _todoRepo.Object,
//                 null, // IDBRepository<ToDoStatusType>
//                 _eventsRepo.Object,
//                 _productsRepository.Object,
//                 _warehouseOrderRepository.Object,
//                 _expensesRepository.Object,
//                 _offerStatusListRepository.Object,
//                 _translationRepo.Object,
//                 null, // IDBRepository<Invoice>
//                 _tenantsRepository.Object,
//                 null, // IDBRepository<Warehouse>
//                 null, // IDBRepository<Appointment>
//                 null, // IDBRepository<CalendarMeetingType>
//                 null, // IDBRepository<CalendarMeetingState>
//                 _productionOrderRepository.Object,
//                 null, // IDBRepository<ProductionOrderItem>
//                 _inspectionRepository.Object,
//                 null, // IDBRepository<OrderType>
//                 null, // IDBRepository<OfferType>
//                 null, // IDBRepository<OfferOrderOverview>
//                 null, // IDBRepository<OrderOverview>
//                 null, // IDBRepository<CommonSetting>
//                 null, // IDBRepository<InspectionControlType>
//                 null, // IDBRepository<EquipmentInspectionDetail>
//                 _dbProcedureRepository.Object,
//                 _configuration.Object,
//                 _hostingEnvironment.Object,
//                 _modulePlaceholderServices.Object,
//                 _systemConfigRepository.Object
//             );
//         }

//         [Fact]
//         public async Task GetDMSType_Returns_SharePoint_When_NotUsingSharePoint_IsFalse()
//         {
//             var service = CreateService(dmsType: 1);
//             var result = await service.GetDMSType();
//             Assert.Equal(1, result); // Constants.DMS_TYPE_SHAREPOINT
//         }

//         [Fact]
//         public async Task GetDMSType_Returns_AzureShare_When_NotUsingSharePoint_IsTrue()
//         {
//             var service = CreateService(dmsType: 2);
//             var result = await service.GetDMSType();
//             Assert.Equal(2, result); // Constants.DMS_TYPE_AZURE_SHARE
//         }

//         [Fact]
//         public async Task SyncOrderFolder_Delegates_To_SharePoint_When_SharePoint()
//         {
//             var service = CreateService(dmsType: 1);
//             var order = new Order();
//             _sharePointFolderServices.Setup(x => x.SyncOrderFolder(order)).ReturnsAsync(order);

//             var result = await service.SyncOrderFolder(order);

//             _sharePointFolderServices.Verify(x => x.SyncOrderFolder(order), Times.Once);
//             Assert.Equal(order, result);
//         }

//         [Fact]
//         public async Task SyncOrderFolder_Delegates_To_Azure_When_Azure()
//         {
//             var service = CreateService(dmsType: 2);
//             var order = new Order();
//             _azureFolderServices.Setup(x => x.SyncOrderFolder(order)).ReturnsAsync(order);

//             var result = await service.SyncOrderFolder(order);

//             _azureFolderServices.Verify(x => x.SyncOrderFolder(order), Times.Once);
//             Assert.Equal(order, result);
//         }

//         [Fact]
//         public async Task SyncCustomerFolder_Returns_Null_If_Null_Passed()
//         {
//             var service = CreateService();
//             var result = await service.SyncCustomerFolder(null);
//             Assert.Null(result);
//         }

//         [Fact]
//         public async Task SyncCustomerFolder_Delegates_To_SharePoint_When_SharePoint()
//         {
//             var service = CreateService(dmsType: 1);
//             var customer = new Customer();
//             _sharePointFolderServices.Setup(x => x.SyncCustomerFolder(customer)).ReturnsAsync(customer);

//             var result = await service.SyncCustomerFolder(customer);

//             _sharePointFolderServices.Verify(x => x.SyncCustomerFolder(customer), Times.Once);
//             Assert.Equal(customer, result);
//         }

//         [Fact]
//         public async Task SyncCustomerFolder_Delegates_To_Azure_When_Azure()
//         {
//             var service = CreateService(dmsType: 2);
//             var customer = new Customer();
//             _azureFolderServices.Setup(x => x.SyncCustomerFolder(customer)).ReturnsAsync(customer);

//             var result = await service.SyncCustomerFolder(customer);

//             _azureFolderServices.Verify(x => x.SyncCustomerFolder(customer), Times.Once);
//             Assert.Equal(customer, result);
//         }

//         [Fact]
//         public void GetModuleFieldsByModule_Returns_Fields_And_UserInfo()
//         {
//             // Arrange
//             var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
//             Directory.CreateDirectory(tempDir);

//             _hostingEnvironment.Setup(x => x.WebRootPath).Returns(tempDir);

//             // Prepare a fake placeholder file for Equipment
//             var fields = new List<SharePointField>
//                                 {
//                                     new SharePointField { Title = "Field1", Name = "Field1", isHide = false },
//                                     new SharePointField { Title = "Field2", Name = "Field2", isHide = true },
//                                     new SharePointField { Title = "Field3", Name = "Field3", isHide = false }
//                                 };
//             var fileContent = JsonConvert.SerializeObject(fields);
//             var filePath = Path.Combine(tempDir, "DocumentTemplatePlaceholders");
//             Directory.CreateDirectory(filePath);
//             File.WriteAllText(Path.Combine(filePath, "Equipment.txt"), fileContent);

//             var service = CreateService(dmsType: 2);

//             // Act
//             var result = service.GetModuleFieldsByModule((int)ModuleIdConstants.EQUIPMENT);

//             // Assert
//             Assert.NotNull(result);
//             Assert.Equal(5, result.Count);
//             Assert.Contains(result, f => f.Name == "Field1");
//             Assert.Contains(result, f => f.Name == "Field3");
//             Assert.DoesNotContain(result, f => f.Name == "Field2");
//             Assert.Contains(result, f => f.Name == "LoggedinUserName");
//             Assert.Contains(result, f => f.Name == "LoggedinUserEmail");

//             // Cleanup
//             Directory.Delete(tempDir, true);
//         }

//     }
// }