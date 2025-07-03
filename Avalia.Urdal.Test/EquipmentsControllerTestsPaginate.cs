// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Avalia.Urdal.API.Controllers;
// using Avalia.Urdal.DAL.Interfaces;
// using Avalia.Urdal.API.Services.Interfaces;
// using Avalia.Urdal.DAL.Models;
// using Avalia.Urdal.DAL.ViewModels;
// using Avalia.Urdal.DTO;
// using Microsoft.AspNetCore.Mvc;
// using Moq;
// using Xunit;
// using Dapper;
// using Avalia.Urdal.BLL.Models;
// using AutoMapper;
// using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;

// namespace Avalia.Urdal.API.Tests.Controllers
// {
//     public class EquipmentsController_PaginateAndFilter_Tests
//     {
//         [Fact]
//         public async Task PaginateAndFilter_Returns_Expected_Results()
//         {
//             // Arrange
//             var paginationRequest = new EquipmentPaginationRequest { rowsPerPage = 10, page = 1 };
//             var parameters = new DynamicParameters();
//             var equipmentPaginationModels = new List<EquipmentPaginationModel>
//             {
//                 new EquipmentPaginationModel { Id = 1, ServiceContractIds = "2,3" },
//                 new EquipmentPaginationModel { Id = 2, ServiceContractIds = null }
//             };
//             var serviceContracts = new List<ServiceContract>
//             {
//                 new ServiceContract { Id = 2 },
//                 new ServiceContract { Id = 3 }
//             };

//             var dbRepoMock = new Mock<IDBRepository<Equipment>>();
//             var dbProcRepoMock = new Mock<IDBProcedureRepository>();
//             var serviceContractRepoMock = new Mock<IDBRepository<ServiceContract>>();

//             dbProcRepoMock.Setup(x => x.PaginateEquipments(It.IsAny<DynamicParameters>()))
//                 .ReturnsAsync(equipmentPaginationModels);
//             dbProcRepoMock.Setup(x => x.GetPaginateEquipmentsCount(It.IsAny<DynamicParameters>()))
//                 .ReturnsAsync(2);
//             serviceContractRepoMock.Setup(x => x.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<ServiceContract, bool>>>()))
//                 .ReturnsAsync(serviceContracts);

//             var controller = new EquipmentsController(
//                 dbRepoMock.Object,
//                 Mock.Of<IAuthServices>(),
//                 Mock.Of<AutoMapper.IMapper>(),
//                 Mock.Of<IDBRepository<EquipmentHistory>>(),
//                 Mock.Of<IDBRepository<SystemConfiguration>>(),
//                 dbProcRepoMock.Object,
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
//                 serviceContractRepoMock.Object,
//                 Mock.Of<IDBRepository<Booking>>(),
//                 Mock.Of<IDBRepository<CustomerBooking>>(),
//                 Mock.Of<IBookingServices>(),
//                 Mock.Of<IDBRepository<EquipmentServiceContract>>()
//             );

//             // Mock getpaginateParameters to return our parameters
//             var getPaginateParametersMethod = typeof(EquipmentsController)
//                 .GetMethod("getpaginateParameters", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
//             // Use delegate to call the real method, but for this test, we just want to return our parameters
//             // So we use Moq to override the method if possible, or just let it run (it will not affect the test as we mock PaginateEquipments)

//             // Act
//             var result = await controller.PaginateAndFilter(paginationRequest);

//             // Assert
//             var okResult = Assert.IsType<ActionResult<PaginationResponse<EquipmentPaginationModel>>>(result);
//             var value = Assert.IsType<PaginationResponse<EquipmentPaginationModel>>(okResult.Value);
//             Assert.NotNull(value.items);
//             Assert.Equal(2, value.items.Count());
//             Assert.NotNull(value.items.First().ServiceContracts);
//             Assert.Equal(2, value.items.First().ServiceContracts.Count);
//         }

//         [Fact]
//         public async Task GetPaginateAndFilterCount_Returns_Expected_Count()
//         {
//             // Arrange
//             var paginationRequest = new EquipmentPaginationRequest { rowsPerPage = 10, page = 1 };
//             var parameters = new DynamicParameters();
//             var dbProcRepoMock = new Mock<IDBProcedureRepository>();
//             dbProcRepoMock.Setup(x => x.GetPaginateEquipmentsCount(It.IsAny<DynamicParameters>()))
//                 .ReturnsAsync(5);

//             var controller = new EquipmentsController(
//                 Mock.Of<IDBRepository<Equipment>>(),
//                 Mock.Of<IAuthServices>(),
//                 Mock.Of<AutoMapper.IMapper>(),
//                 Mock.Of<IDBRepository<EquipmentHistory>>(),
//                 Mock.Of<IDBRepository<SystemConfiguration>>(),
//                 dbProcRepoMock.Object,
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
//             var result = await controller.GetPaginateAndFilterCount(paginationRequest);

//             // Assert
//             var okResult = Assert.IsType<ActionResult<int>>(result);
//             Assert.Equal(5, okResult.Value);
//         }
//     }
// }
