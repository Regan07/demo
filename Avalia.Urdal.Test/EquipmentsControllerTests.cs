// using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using AutoMapper;
// using Avalia.Urdal.API.Controllers;
// using Avalia.Urdal.API.Services.Interfaces;
// using Avalia.Urdal.BLL.Models;
// using Avalia.Urdal.DAL.Interfaces;
// using Avalia.Urdal.DAL.Models;
// using Avalia.Urdal.DAL.ViewModels;
// using Avalia.Urdal.DTO;
// using Microsoft.AspNetCore.Mvc;
// using Moq;
// using Xunit;
// using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
// using System.Linq.Expressions;

// namespace Avalia.Urdal.API.Tests.Controllers
// {
//     public class EquipmentsControllerTests
//     {
//         [Fact]
//         public async Task GetWithBuilding_ReturnsModel_WhenEquipmentExists()
//         {
//             // Arrange
//             var equipmentId = 1;
//             var equipment = new Equipment { Id = equipmentId, Model_Id = 2, Fabricate_Id = 3, Customer_Id = 4, Building_Id = 5, UpdatedBy = 6, Daily_Checklist_Id = 7 };
//             var modelObj = new EquipmentModel { Id = 2, Name = "ModelX" };
//             var fabricateObj = new EquipmentFabricate { Id = 3, Name = "FabY" };
//             var customerObj = new Customer { Id = 4, Email = "test@a.com", Name = "CustomerA" };
//             var buildingObj = new Building { Id = 5 };
//             var userObj = new User { Id = 6 };
//             var defaultInspectionType = new InspectionControlType { Id = 8, IsDefault = true };
//             var inspectionDetails = new List<EquipmentInspectionDetailViewModel>();
//             var userDailyChecklist = new EquipmentChecklist { Id = 9, Status = 1 };

//             var equipmentServiceContracts = new List<EquipmentServiceContract> { new EquipmentServiceContract { ServiceContractId = 10 } };

//             var dBRepositoryMock = new Mock<IDBRepository<Equipment>>();
//             dBRepositoryMock.Setup(x => x.GetById(equipmentId)).ReturnsAsync(equipment);

//             var equipmentModelRepoMock = new Mock<IDBRepository<EquipmentModel>>();
//             equipmentModelRepoMock.Setup(x => x.GetById(2)).ReturnsAsync(modelObj);

//             var equipmentFabricateRepoMock = new Mock<IDBRepository<EquipmentFabricate>>();
//             equipmentFabricateRepoMock.Setup(x => x.GetById(3)).ReturnsAsync(fabricateObj);

//             var customersRepositoryMock = new Mock<IDBRepository<Customer>>();
//             customersRepositoryMock.Setup(x => x.GetById(4)).ReturnsAsync(customerObj);

//             var inspectionServicesMock = new Mock<IInspectionServices>();
//             inspectionServicesMock.Setup(x => x.ReadEquipmentInspectionDetails(equipmentId)).ReturnsAsync(inspectionDetails);

//             var inspectionControlTypeRepoMock = new Mock<IDBRepository<InspectionControlType>>();
//             inspectionControlTypeRepoMock.Setup(x => x.GetSingle(It.IsAny<Expression<Func<InspectionControlType, bool>>>())).ReturnsAsync(defaultInspectionType);

//             var buildingRepoMock = new Mock<IDBRepository<Building>>();
//             buildingRepoMock.Setup(x => x.GetById(5)).ReturnsAsync(buildingObj);

//             var userRepoMock = new Mock<IDBRepository<User>>();
//             userRepoMock.Setup(x => x.GetById(6)).ReturnsAsync(userObj);

//             var authServicesMock = new Mock<IAuthServices>();
//             authServicesMock.Setup(x => x.GetUserId()).Returns(6);

//             var equipmentChecklistProductRepoMock = new Mock<IDBRepository<EquipmentChecklist>>();
//             equipmentChecklistProductRepoMock.Setup(x => x.GetSingle(It.IsAny<Expression<Func<EquipmentChecklist, bool>>>())).ReturnsAsync(userDailyChecklist);

//             var equipmentServiceContractRepoMock = new Mock<IDBRepository<EquipmentServiceContract>>();
//             equipmentServiceContractRepoMock
//                 .Setup(x => x.GetMultiple(It.IsAny<Expression<Func<EquipmentServiceContract, bool>>>()))
//                 .ReturnsAsync(equipmentServiceContracts);


//             var mapperMock = new Mock<IMapper>();
//             mapperMock.Setup(x => x.Map<EquipmentViewWithBuilding>(It.IsAny<Equipment>()))
//                 .Returns((Equipment e) => new EquipmentViewWithBuilding
//                 {
//                     Id = e.Id,
//                     Model_Id = e.Model_Id,
//                     Fabricate_Id = e.Fabricate_Id,
//                     Customer_Id = e.Customer_Id,
//                     Building_Id = e.Building_Id,
//                     UpdatedBy = e.UpdatedBy,
//                     Daily_Checklist_Id = e.Daily_Checklist_Id
//                 });

//             var controller = new EquipmentsController(
//                 dBRepositoryMock.Object,
//                 authServicesMock.Object,
//                 mapperMock.Object,
//                 Mock.Of<IDBRepository<EquipmentHistory>>(),
//                 Mock.Of<IDBRepository<SystemConfiguration>>(),
//                 Mock.Of<IDBProcedureRepository>(),
//                 equipmentFabricateRepoMock.Object,
//                 equipmentModelRepoMock.Object,
//                 Mock.Of<IDBRepository<Order>>(),
//                 userRepoMock.Object,
//                 Mock.Of<IDBRepository<OrderStatusList>>(),
//                 Mock.Of<IDBRepository<OrderType>>(),
//                 Mock.Of<IDBRepository<OrderEquipment>>(),
//                 Mock.Of<IDBRepository<OrderRentalEquipment>>(),
//                 customersRepositoryMock.Object,
//                 Mock.Of<IDBRepository<Product>>(),
//                 Mock.Of<IDBRepository<EquipmentProduct>>(),
//                 Mock.Of<IDBRepository<Offer>>(),
//                 Mock.Of<IDBRepository<OfferEquipment>>(),
//                 equipmentChecklistProductRepoMock.Object,
//                 inspectionServicesMock.Object,
//                 Mock.Of<IEquipmentHangfireServices>(),
//                 Mock.Of<IDBRepository<ServiceContract>>(),
//                 Mock.Of<IDBRepository<Booking>>(),
//                 Mock.Of<IDBRepository<CustomerBooking>>(),
//                 Mock.Of<IBookingServices>(),
//                 equipmentServiceContractRepoMock.Object
//             );

//             // Act
//             var result = await controller.GetWithBuilding(
//                 buildingRepoMock.Object,
//                 inspectionControlTypeRepoMock.Object,
//                 userRepoMock.Object,
//                 equipmentId);

//             // Assert
//             var okResult = Assert.IsType<ActionResult<EquipmentViewWithBuilding>>(result);
//             var model = Assert.IsType<EquipmentViewWithBuilding>(okResult.Value);
//             Assert.Equal(equipmentId, model.Id);
//             Assert.Equal("ModelX", model.Model_Name);
//             Assert.Equal("FabY", model.Fabricate_Name);
//             Assert.Equal("test@a.com", model.CustomerEmail);
//             Assert.Equal("CustomerA", model.CustomerName);
//             Assert.Equal(8, model.DefaultControlTypeId);
//             Assert.Equal(5, model.Building.Id);
//             Assert.True(model.UserCanCreateInspection);
//             Assert.True(model.IsDailyChecklistCreated);
//             Assert.Equal(9, model.CurrentUserDailyChecklistId);
//             Assert.Equal(1, model.CurrentUserDailyChecklistStatus);
//             Assert.Contains(10, model.ServiceContractId);
//         }

//         [Fact]
//         public async Task GetWithBuilding_ReturnsNotFound_WhenEquipmentDoesNotExist()
//         {
//             // Arrange
//             var dBRepositoryMock = new Mock<IDBRepository<Equipment>>();
//             dBRepositoryMock.Setup(x => x.GetById(It.IsAny<int>())).ReturnsAsync((Equipment)null);

//             var controller = new EquipmentsController(
//                 dBRepositoryMock.Object,
//                 Mock.Of<IAuthServices>(),
//                 Mock.Of<IMapper>(),
//                 Mock.Of<IDBRepository<EquipmentHistory>>(),
//                 Mock.Of<IDBRepository<SystemConfiguration>>(),
//                 Mock.Of<IDBProcedureRepository>(),
//                 Mock.Of<IDBRepository<EquipmentFabricate>>(),
//                 Mock.Of<IDBRepository<EquipmentModel>>(),
//                 Mock.Of<IDBRepository<Order>>(),
//                 Mock.Of<IDBRepository<User>>(),
//                 Mock.Of<IDBRepository<OrderStatusList>>(),
//                 Mock.Of<IDBRepository<OrderType>>(),
//                 Mock.Of<IDBRepository<OrderEquipment>>(),
//                 Mock.Of<IDBRepository<OrderRentalEquipment>>(),
//                 Mock.Of<IDBRepository<Customer>>(),
//                 Mock.Of<IDBRepository<Product>>(),
//                 Mock.Of<IDBRepository<EquipmentProduct>>(),
//                 Mock.Of<IDBRepository<Offer>>(),
//                 Mock.Of<IDBRepository<OfferEquipment>>(),
//                 Mock.Of<IDBRepository<EquipmentChecklist>>(),
//                 Mock.Of<IInspectionServices>(),
//                 Mock.Of<IEquipmentHangfireServices>(),
//                 Mock.Of<IDBRepository<ServiceContract>>(),
//                 Mock.Of<IDBRepository<Booking>>(),
//                 Mock.Of<IDBRepository<CustomerBooking>>(),
//                 Mock.Of<IBookingServices>(),
//                 Mock.Of<IDBRepository<EquipmentServiceContract>>()
//             );

//             // Act
//             var result = await controller.GetWithBuilding(
//                 Mock.Of<IDBRepository<Building>>(),
//                 Mock.Of<IDBRepository<InspectionControlType>>(),
//                 Mock.Of<IDBRepository<User>>(),
//                 123);

//             // Assert
//             Assert.IsType<NotFoundResult>(result.Result);
//         }
//     }
// }
