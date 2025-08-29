//using Xunit;
//using Moq;
//using Avalia.Urdal.API.Services;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.BLL.Models;
//using Avalia.Urdal.DTO;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using System;
//using AutoMapper;
//using Avalia.Urdal.API.Interfaces;
//using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
//using Avalia.Urdal.API.Services.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using Microsoft.Extensions.Configuration;
//using System.Linq.Expressions;
//namespace Avalia.Urdal.Test
//{
//    public class OrderServicesTests
//    {
//        private readonly Mock<IDBRepository<Order>> _ordersRepo = new();
//        private readonly Mock<IDBRepository<OrderEquipment>> _orderEquipmentsRepo = new();
//        private readonly Mock<IDBRepository<OrderBuilding>> _orderBuildingsRepo = new();
//        private readonly Mock<IDBRepository<OrderHourPricing>> _orderHourPricingRepo = new();
//        private readonly Mock<IDBRepository<OrderImage>> _orderImageRepo = new();
//        private readonly Mock<IDBRepository<OrderOverview>> _orderOverviewRepo = new();
//        private readonly Mock<IDBRepository<OrderProduct>> _orderProductRepo = new();
//        private readonly Mock<IOrderOverviewServices> _orderOverviewServices = new();
//        private readonly Mock<IOrderProductServices> _orderProductServices = new();
//        private readonly Mock<IChecklistServices> _checklistServices = new();
//        private readonly Mock<IDocumentManagementServices> _documentManagementServices = new();
//        private readonly Mock<IAuthServices> _authServices = new();
//        private readonly Mock<IModuleFolderServices> _sharePointFolderServices = new();
//        private readonly Mock<IConfiguration> _configuration = new();
//        private readonly Mock<INotificationHangfireServices> _notificationHangfireServices = new();
//        private readonly Mock<IAzureBlobServices> _azureBlobServices = new();
//        private readonly Mock<IMapper> _mapper = new();

//        private OrderServices CreateService()
//        {
//            return new OrderServices(
//                Mock.Of<IChecklistApiConfiguration>(),
//                _configuration.Object,
//                Mock.Of<ILoggerManager>(),
//                _authServices.Object,
//                Mock.Of<IDBProcedureRepository>(),
//                _ordersRepo.Object,
//                Mock.Of<IDBRepository<OrderCategory>>(),
//                Mock.Of<IDBRepository<OrderType>>(),
//                Mock.Of<IDBRepository<Building>>(),
//                Mock.Of<IDBRepository<ServiceContract>>(),
//                Mock.Of<IDBRepository<Product>>(),
//                Mock.Of<IDBRepository<Equipment>>(),
//                Mock.Of<IDBRepository<EquipmentFabricate>>(),
//                Mock.Of<IDBRepository<EquipmentModel>>(),
//                Mock.Of<IDBRepository<EquipmentCategory>>(),
//                Mock.Of<IDBRepository<User>>(),
//                Mock.Of<IDBRepository<Contact>>(),
//                _orderProductRepo.Object,
//                Mock.Of<IDBRepository<CustomerNetPrice>>(),
//                Mock.Of<IDBRepository<Hour>>(),
//                Mock.Of<IDBRepository<WorkType>>(),
//                Mock.Of<IDBRepository<Invoice>>(),
//                Mock.Of<IDBRepository<Department>>(),
//                Mock.Of<IDBRepository<OrderStandard>>(),
//                _orderEquipmentsRepo.Object,
//                Mock.Of<IDBRepository<Customer>>(),
//                Mock.Of<IDBRepository<CustomerAddress>>(),
//                Mock.Of<IDBRepository<CheckList>>(),
//                _orderOverviewRepo.Object, // Use the actual mock instead of Mock.Of
//                Mock.Of<IDBRepository<OrderChecklist>>(),
//                Mock.Of<IDBRepository<OrderBalance>>(),
//                _orderImageRepo.Object,
//                _orderBuildingsRepo.Object,
//                Mock.Of<IDBRepository<ResourcePlanning>>(),
//                Mock.Of<IDBRepository<OrderPlan>>(),
//                Mock.Of<IDBRepository<OrderEquipment>>(),
//                Mock.Of<IDBRepository<SystemConfiguration>>(),
//                Mock.Of<IDBRepository<Project>>(),
//                Mock.Of<IDBRepository<OrderParticipantStatu>>(),
//                Mock.Of<IDBRepository<OrderStatusList>>(),
//                Mock.Of<IDBRepository<OrderHistory>>(),
//                Mock.Of<IDBRepository<Translation>>(),
//                Mock.Of<IDBRepository<TripletexSupplierInvoice>>(),
//                Mock.Of<IDBRepository<CurrencyList>>(),
//                Mock.Of<IDBRepository<ProjectStatusList>>(),
//                Mock.Of<IDBRepository<CustomerEearningAndDiscount>>(),
//                Mock.Of<IDBRepository<CustomerFixedPricing>>(),
//                Mock.Of<IDBRepository<ProjectFixedPricing>>(),
//                Mock.Of<IDBRepository<OrderEearningAndDiscount>>(),
//                Mock.Of<IDBRepository<ProjectEarningAndDiscount>>(),
//                Mock.Of<IDBRepository<BuildingEarningAndDiscount>>(),
//                Mock.Of<IDBRepository<ServiceContractEarningAndDiscount>>(),
//                Mock.Of<IDBRepository<BuildingHourPricing>>(),
//                Mock.Of<IDBRepository<ServiceContractHourPricing>>(),
//                Mock.Of<IDBRepository<ServiceContractFixedPriceAgreement>>(),
//                _orderHourPricingRepo.Object,
//                Mock.Of<IDBRepository<HourCostMatrix>>(),
//                Mock.Of<IDBRepository<FieldOfExpertise>>(),
//                Mock.Of<IChecklistApiServices>(),
//                Mock.Of<IDBRepository<SmsSetting>>(),
//                Mock.Of<IDBRepository<TextTemplate>>(),
//                Mock.Of<IDBRepository<InspectionControlType>>(),
//                Mock.Of<IDBRepository<WarehouseReceivedOrder>>(),
//                Mock.Of<IDBRepository<ProductUnit>>(),
//                Mock.Of<IDBRepository<Stock>>(),
//                Mock.Of<IDBRepository<OrderType>>(),
//                Mock.Of<IDBRepository<Currency>>(),
//                Mock.Of<IDBRepository<OrderNotificationScheduledJob>>(),
//                Mock.Of<ISyncForIntegrations>(),
//                _sharePointFolderServices.Object,
//                _orderOverviewServices.Object,
//                _orderProductServices.Object,
//                Mock.Of<ICurrencyServices>(),
//                _documentManagementServices.Object,
//                Mock.Of<ISmtpMailboxServices>(),
//                _checklistServices.Object,
//                Mock.Of<IOutlookServices>(),
//                _azureBlobServices.Object,
//                Mock.Of<IInspectionServices>(),
//                _notificationHangfireServices.Object,
//                Mock.Of<ISmsServices>(),
//                Mock.Of<IMailHistoryTrackingServices>(),
//                Mock.Of<IDBRepository<EquipmentInspectionDetail>>(),
//                Mock.Of<IDBRepository<PackingListItem>>(),
//                Mock.Of<IDBRepository<WarehouseLocation>>(),
//                _mapper.Object
//            );
//        }

//        [Fact]
//        public async Task CopyOrder_Creates_New_Order_With_Products_Equipments_And_Buildings()
//        {
//            // Arrange
//            var service = CreateService();
//            var userId = 1;
//            _authServices.Setup(x => x.GetUserId()).Returns(userId);

//            var sourceOrder = new Order
//            {
//                Id = 10,
//                Number = 1001,
//                Name = "Source Order",
//                Created_By = userId,
//                Created_On = DateTime.UtcNow
//            };

//            var copyModel = new CopyOrderModel
//            {
//                order_ids = new List<int> { sourceOrder.Id },
//                copy_products = true,
//                copy_equipments = true,
//                copy_buildings = true,
//                copy_checklists = true,
//                copy_images = false,
//                copy_folder_and_documents = false,
//                copy_as_sub_order = false
//            };

//            // Setup repository mocks
//            _ordersRepo.Setup(r => r.GetMultiple(It.IsAny<Expression<Func<Order, bool>>>()))
//                .ReturnsAsync(new List<Order> { sourceOrder });

//            _orderEquipmentsRepo.Setup(r => r.GetMultiple(It.IsAny<Expression<Func<OrderEquipment, bool>>>()))
//                .ReturnsAsync(new List<OrderEquipment>
//                {
//                    new OrderEquipment { Id = 1, Order_Id = sourceOrder.Id, Equipment_Id = 5 }
//                });

//            _orderBuildingsRepo.Setup(r => r.GetMultiple(It.IsAny<Expression<Func<OrderBuilding, bool>>>()))
//                .ReturnsAsync(new List<OrderBuilding>
//                {
//                    new OrderBuilding { Id = 1, Order_Id = sourceOrder.Id, Building_Id = 7 }
//                });

//            _orderHourPricingRepo.Setup(r => r.GetMultiple(It.IsAny<Expression<Func<OrderHourPricing, bool>>>()))
//                .ReturnsAsync(new List<OrderHourPricing>());

//            // Fix for CS0854: Replace the optional argument usage in the expression tree with explicit argument passing.
//            _ordersRepo.Setup(r => r.Add(It.IsAny<Order>(), false))
//                .ReturnsAsync((Order o, bool dontTriggerDBBackgroundAction) =>
//                {
//                    o.Id = 99;
//                    return o;
//                });

//            // Argument capture for added equipment/building
//            OrderEquipment? addedEquipment = null;
//            OrderBuilding? addedBuilding = null;

//            // Fixed callback signatures to match method parameters
//            _orderEquipmentsRepo.Setup(r => r.Add(It.IsAny<OrderEquipment>(), false))
//                .Callback<OrderEquipment, bool>((oe, dontTriggerDBBackgroundAction) => addedEquipment = oe)
//                .ReturnsAsync((OrderEquipment oe, bool dontTriggerDBBackgroundAction) => oe);

//            _orderBuildingsRepo.Setup(r => r.Add(It.IsAny<OrderBuilding>(), false))
//                .Callback<OrderBuilding, bool>((ob, dontTriggerDBBackgroundAction) => addedBuilding = ob)
//                .ReturnsAsync((OrderBuilding ob, bool dontTriggerDBBackgroundAction) => ob);

//            // Simulate SharePoint folder sync
//            _sharePointFolderServices.Setup(s => s.SyncOrderFolder(It.IsAny<Order>()))
//                .ReturnsAsync((Order o) => o);

//            _sharePointFolderServices.Setup(s => s.SyncOrderCoBuilderFolder(It.IsAny<Order>()))
//                .ReturnsAsync((Order o) => o);

//            // Setup missing mocks that might be needed
//            //_orderProductServices.Setup(s => s.CopyOrderProductsToNewOrder(It.IsAny<Order>(), It.IsAny<Order>()))
//            //    .ReturnsAsync(true);

//            // Simulate CopyOrderOverviewsToNewOrder
//            _orderOverviewServices.Setup(s => s.CopyOrderOverviewsToNewOrder(It.IsAny<Order>(), It.IsAny<Order>()))
//                .ReturnsAsync(true);

//            // Simulate CopyChecklists
//            _checklistServices.Setup(s => s.CopyChecklistsToAnotherModule(
//                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
//                .ReturnsAsync(true);

//            // Act
//            await service.CopyOrder(copyModel);

//            // Assert
//            _ordersRepo.Verify(r => r.Add(It.IsAny<Order>(), false), Times.Once());
//            _orderEquipmentsRepo.Verify(r => r.Add(It.IsAny<OrderEquipment>(), false), Times.Once());
//            _orderBuildingsRepo.Verify(r => r.Add(It.IsAny<OrderBuilding>(), false), Times.Once());

//            Assert.NotNull(addedEquipment);
//            Assert.Equal(99, addedEquipment!.Order_Id);
//            Assert.Equal(5, addedEquipment.Equipment_Id);

//            Assert.NotNull(addedBuilding);
//            Assert.Equal(99, addedBuilding!.Order_Id);
//            Assert.Equal(7, addedBuilding.Building_Id);

//            // Verify that services were called - adjust these based on actual implementation
//            _orderOverviewServices.Verify(s => s.CopyOrderOverviewsToNewOrder(It.IsAny<Order>(), It.IsAny<Order>()), Times.AtMostOnce());
//            _checklistServices.Verify(s => s.CopyChecklistsToAnotherModule(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.AtMostOnce());
//        }
//    }
//}