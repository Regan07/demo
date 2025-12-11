// using Xunit;
// using Moq;
// using Avalia.Urdal.API.Services;
// using Avalia.Urdal.DAL.Interfaces;
// using Avalia.Urdal.DAL.Models;
// using Avalia.Urdal.DAL.ViewModels;
// using Avalia.Urdal.DTO;
// using Microsoft.Extensions.Configuration;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using System;
// using Avalia.Urdal.API.Services.Interfaces;
// using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
// using Avalia.Urdal.DTO.Projections;
// using Avalia.Urdal.DAL.AdminModels;
// using System.Linq.Expressions;

// namespace Avalia.Urdal.Test
// {
//     public class ModuleServicesTests
//     {
//         private readonly Mock<IDBRepository<User>> _userRepository = new();
//         private readonly Mock<IDBRepository<Customer>> _customerRepository = new();
//         private readonly Mock<IDBRepository<Lead>> _leadRepository = new();
//         private readonly Mock<IDBRepository<CustomerAddress>> _customerAddressRepository = new();
//         private readonly Mock<IDBRepository<Contact>> _contactRepository = new();
//         private readonly Mock<IDBRepository<Order>> _ordersRepository = new();
//         private readonly Mock<IDBRepository<Project>> _projectsRepo = new();
//         private readonly Mock<IDBRepository<OrderEquipment>> _orderEquipmentRepository = new();
//         private readonly Mock<IDBRepository<Equipment>> _equipmentRepo = new();
//         private readonly Mock<IDBRepository<EquipmentFabricate>> _equipmentFabricateRepository = new();
//         private readonly Mock<IDBRepository<EquipmentModel>> _equipmentModelRepository = new();
//         private readonly Mock<IDBRepository<OrderType>> _orderTypeRepository = new();
//         private readonly Mock<IDBRepository<Invoice>> _invoiceRepository = new();
//         private readonly Mock<IDBRepository<OrderOverview>> _orderOverviewRepository = new();
//         private readonly Mock<IDBRepository<OrderBuilding>> _orderBuildingRepository = new();
//         private readonly Mock<IDBRepository<Building>> _buildingsRepository = new();
//         private readonly Mock<IDBRepository<CommonSetting>> _commonSettinRepository = new();
//         private readonly Mock<IDBRepository<DAL.Models.Translation>> _translationRepo = new();
//         private readonly Mock<IDBRepository<SystemConfiguration>> _systemConfigurationRepository = new();
//         private readonly Mock<IDBProcedureRepository> _dbProcedureRepository = new();
//         private readonly Mock<IUserAccessService> _userAccessServices = new();
//         private readonly Mock<IPricesCalculationServices> _pricesCalculationServices = new();
//         private readonly Mock<IDBBackgroundActionsManager> _backgroundActionsManager = new();
//         private readonly Mock<IConnectionStringProvider> _connectionStringProvider = new();
//         private readonly Mock<IConfiguration> _configuration = new();
//         private readonly Mock<ILoggerManager> _logger = new();

//         private ModuleServices CreateService()
//         {
//             return new ModuleServices(
//                 _userRepository.Object,
//                 _customerRepository.Object,
//                 _leadRepository.Object,
//                 _customerAddressRepository.Object,
//                 _contactRepository.Object,
//                 _equipmentModelRepository.Object,
//                 _equipmentFabricateRepository.Object,
//                 Mock.Of<IDBRepository<EquipmentRefrigerantDetail>>(),
//                 Mock.Of<IDBRepository<Refrigerant>>(),
//                 _orderEquipmentRepository.Object,
//                 Mock.Of<IDBRepository<OfferEquipment>>(),
//                 _orderBuildingRepository.Object,
//                 Mock.Of<IDBRepository<OfferBuilding>>(),
//                 _buildingsRepository.Object,
//                 _ordersRepository.Object,
//                 Mock.Of<IDBRepository<OrderStatusList>>(),
//                 Mock.Of<IDBRepository<OfferStatusList>>(),
//                 _equipmentRepo.Object,
//                 Mock.Of<IDBRepository<ToDo>>(),
//                 Mock.Of<IDBRepository<TaskAssignee>>(),
//                 Mock.Of<IDBRepository<ToDoStatusType>>(),
//                 Mock.Of<IDBRepository<User>>(),
//                 Mock.Of<IDBRepository<Offer>>(),
//                 _projectsRepo.Object,
//                 Mock.Of<IDBRepository<Product>>(),
//                 Mock.Of<IDBRepository<Warehouse>>(),
//                 Mock.Of<IDBRepository<WarehouseOrder>>(),
//                 Mock.Of<IDBRepository<ProductionOrder>>(),
//                 Mock.Of<IDBRepository<ProductionOrderItem>>(),
//                 Mock.Of<IDBRepository<Appointment>>(),
//                 Mock.Of<IDBRepository<CalendarMeetingType>>(),
//                 Mock.Of<IDBRepository<CalendarMeetingState>>(),
//                 _invoiceRepository.Object,
//                 Mock.Of<IDBRepository<InvoiceItem>>(),
//                 Mock.Of<IDBRepository<Inspection>>(),
//                 Mock.Of<IDBRepository<InspectionControlType>>(),
//                 Mock.Of<IDBRepository<EquipmentInspectionDetail>>(),
//                 _orderTypeRepository.Object,
//                 Mock.Of<IDBRepository<OfferType>>(),
//                 Mock.Of<IDBRepository<OfferOrderOverview>>(),
//                 _orderOverviewRepository.Object,
//                 _commonSettinRepository.Object,
//                 _translationRepo.Object,
//                 _systemConfigurationRepository.Object,
//                 _dbProcedureRepository.Object,
//                 _pricesCalculationServices.Object,
//                 _userAccessServices.Object,
//                 _backgroundActionsManager.Object,
//                 _connectionStringProvider.Object,
//                 _configuration.Object,
//                 _logger.Object
//             );
//         }

//         [Fact]
//         public async Task GetModuleRecordPlaceholderValues_OrderModule_ReturnsExpectedFields()
//         {
//             // Arrange
//             var service = CreateService();
//             int module = 1; // Suppose 1 = ORDER
//             int recordId = 123;
//             int userId = 42;
//             var properties = new Dictionary<string, string>();

//             var order = new Order
//             {
//                 Id = recordId,
//                 CustomerId = 10,
//                 Status = 2,
//                 Name = "Test Order"
//             };
//             var customer = new Customer
//             {
//                 Id = 10,
//                 Name = "Test Customer",
//                 Phone_Dialcode = "+47",
//                 Phone = "12345678",
//                 Email = "customer@example.com",
//                 Custom_Number = 1001,
//                 PostCode = "1234",
//                 City = "Oslo"
//             };
//             var user = new User
//             {
//                 Id = userId,
//                 Name = "Test User",
//                 Email = "user@example.com"
//             };
//             var allUsers = new List<DTO_UserSimplifiedModel>
//             {
//                 new DTO_UserSimplifiedModel { Id = userId, Name = "Test User" }
//             };

//             _ordersRepository.Setup(x => x.GetById(recordId)).ReturnsAsync(order);
//             _customerRepository.Setup(x => x.GetById(10)).ReturnsAsync(customer);
//             _userRepository.Setup(x => x.GetAllWithProjection<DTO_UserSimplifiedModel>()).ReturnsAsync(allUsers);
//             _userRepository.Setup(x => x.GetById(userId)).ReturnsAsync(user);
//             _commonSettinRepository.Setup(x => x.GetSingle(It.IsAny<Expression<Func<CommonSetting, bool>>>())).ReturnsAsync(new CommonSetting { PartyName = "OrgName" });

//             _userAccessServices.Setup(x => x.GetUserCertificateNumber(userId)).ReturnsAsync("CERT123");

//             // Act
//             var result = await service.GetModuleRecordPlaceholderValues(module, recordId, userId, properties);

//             // Assert
//             Assert.NotNull(result);
//             Assert.Equal("Test Customer", result["customer"]);
//             Assert.Equal("Test User", result["SenderName"]);
//             Assert.Equal("user@example.com", result["SenderEmail"]);
//             Assert.Equal("OrgName", result["OrganizationName"]);
//         }
        

//         [Fact]
//         public async Task GetModuleRecordPlaceholderValues_CustomerModule_ReturnsExpectedFields()
//         {
//             // Arrange
//             var service = CreateService();
//             int module = 2; // Suppose 2 = CUSTOMER
//             int recordId = 10;
//             int userId = 42;
//             var properties = new Dictionary<string, string>();

//             var customer = new Customer
//             {
//                 Id = recordId,
//                 Name = "Customer X",
//                 Custom_Number = 2002
//             };
//             var user = new User
//             {
//                 Id = userId,
//                 Name = "Test User",
//                 Email = "user@example.com"
//             };
//             var allUsers = new List<DTO_UserSimplifiedModel>
//                 {
//                     new DTO_UserSimplifiedModel { Id = userId, Name = "Test User" }
//                 };
//             var customerList = new List<Customer> { customer };

//             _customerRepository.Setup(x => x.GetById(recordId)).ReturnsAsync(customer);
//             _userRepository.Setup(x => x.GetAllWithProjection<DTO_UserSimplifiedModel>()).ReturnsAsync(allUsers);
//             _userRepository.Setup(x => x.GetById(userId)).ReturnsAsync(user);
//             _commonSettinRepository.Setup(x => x.GetSingle(It.IsAny<Expression<Func<CommonSetting, bool>>>())).ReturnsAsync(new CommonSetting { PartyName = "OrgName" });
//             _userAccessServices.Setup(x => x.GetUserCertificateNumber(userId)).ReturnsAsync("CERT123");
//             _dbProcedureRepository.Setup(x => x.ExecuteCustomScript<Customer>(It.IsAny<string>(), It.IsAny<Dapper.DynamicParameters>()))
//                 .ReturnsAsync(customerList);

//             // Act
//             var result = await service.GetModuleRecordPlaceholderValues(module, recordId, userId, properties);

//             // Assert
//             Assert.NotNull(result);
//             Assert.Equal("Customer X", result["Name"]);
//             Assert.Equal("Test User", result["SenderName"]);
//             Assert.Equal("user@example.com", result["SenderEmail"]);
//             Assert.Equal("OrgName", result["OrganizationName"]);
//         }

//         [Fact]
//         public async Task GetModuleRecordPlaceholderValues_UnknownModule_ReturnsEmptyDictionaryWithUserInfo()
//         {
//             // Arrange
//             var service = CreateService();
//             int module = 999; // Unknown module
//             int recordId = 1;
//             int userId = 42;
//             var properties = new Dictionary<string, string>();

//             var user = new User
//             {
//                 Id = userId,
//                 Name = "Test User",
//                 Email = "user@example.com"
//             };
//             _userRepository.Setup(x => x.GetAllWithProjection<DTO_UserSimplifiedModel>()).ReturnsAsync(new List<DTO_UserSimplifiedModel>());
//             _userRepository.Setup(x => x.GetById(userId)).ReturnsAsync(user);
//             _commonSettinRepository.Setup(x => x.GetSingle(It.IsAny<Expression<Func<CommonSetting, bool>>>())).ReturnsAsync(new CommonSetting { PartyName = "OrgName" });
//             _userAccessServices.Setup(x => x.GetUserCertificateNumber(userId)).ReturnsAsync("CERT123");

//             // Act
//             var result = await service.GetModuleRecordPlaceholderValues(module, recordId, userId, properties);

//             // Assert
//             Assert.NotNull(result);
//             Assert.Equal("Test User", result["SenderName"]);
//             Assert.Equal("user@example.com", result["SenderEmail"]);
//             Assert.Equal("OrgName", result["OrganizationName"]);
//         }

//     }
// }
