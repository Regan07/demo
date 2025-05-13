//using Avalia.Urdal.API.Controllers;
//using Avalia.Urdal.API.Services.Interfaces;
//using Avalia.Urdal.BLL.Models;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using Avalia.Urdal.DTO;
//using Avalia.Urdal.DTO.Projections;
//using Dapper;
//using Microsoft.Extensions.Configuration;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Linq.Expressions;
//using System.Threading.Tasks;
//using Xunit;

//namespace Avalia.Urdal.Test
//{
//    public class ProductsControllerTests
//    {
//        private readonly ProductsController _controller;
//        private readonly Mock<IDBRepository<Product>> _mockProductRepository;
//        private readonly Mock<IDBRepository<SystemConfiguration_V2>> _mockSystemConfigV2Repository;
//        private readonly Mock<IDBRepository<ProductSetting>> _mockProductSettingRepository;
//        private readonly Mock<IDBProcedureRepository> _mockDBProcedureRepository;
//        private readonly Mock<IConfiguration> _mockConfiguration;
//        private readonly Mock<ISyncForIntegrations> _mockSyncForIntegrations;
//        private readonly Mock<IAuthServices> _mockAuthServices;
//        private readonly Mock<IProductServices> _mockProductServices;

//        public ProductsControllerTests()
//        {
//            _mockProductRepository = new Mock<IDBRepository<Product>>();
//            _mockSystemConfigV2Repository = new Mock<IDBRepository<SystemConfiguration_V2>>();
//            _mockProductSettingRepository = new Mock<IDBRepository<ProductSetting>>();
//            _mockDBProcedureRepository = new Mock<IDBProcedureRepository>();
//            _mockConfiguration = new Mock<IConfiguration>();
//            _mockSyncForIntegrations = new Mock<ISyncForIntegrations>();
//            _mockAuthServices = new Mock<IAuthServices>();
//            _mockProductServices = new Mock<IProductServices>();

//            _controller = new ProductsController(
//                _mockProductRepository.Object,
//                null,
//                null,
//                null,
//                null,
//                null,
//                null,
//                null,
//                null,
//                null,
//                null,
//                _mockSyncForIntegrations.Object,
//                _mockSystemConfigV2Repository.Object,
//                _mockConfiguration.Object
//            );
//        }

//        [Fact]
//        public async Task GetNextProductNumber_ReturnsNextProductNumber()
//        {
//            // Arrange
//            var productSetting = new ProductSetting { Number = 1000, Prefix = "P" };
//            _mockProductSettingRepository.Setup(repo => repo.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<ProductSetting, bool>>>()))
//                .ReturnsAsync(productSetting);
//            _mockProductRepository.Setup(repo => repo.GetAllWithProjection<DTO_ProductSimplifiedModel>())
//                .ReturnsAsync(new List<DTO_ProductSimplifiedModel>());

//            // Act
//            var result = await _controller.GetNextProductNumber(_mockProductSettingRepository.Object);

//            // Assert
//            Assert.Equal("P1000", result);
//        }

//        [Fact]
//        public async Task PaginateAndFilter_ShouldReturnCorrectPaginationResult_WhenCalled()
//        {
//            // Arrange
//            var mockDBProcedureRepository = new Mock<IDBProcedureRepository>();
//            var paginationRequest = new ProductPaginationRequest
//            {
//                page = 1,
//                rowsPerPage = 10,
//                search = "test",
//                sortBy = "Name",
//                descending = false
//            };

//            var systemConfig = new SystemConfiguration_V2
//            {
//                KeyName = SystemConfigurationV2_Constants.ENABLE_SIMPLIFIED_PRODUCT_PAGINATION,
//                Value = "true"
//            };

//            _mockSystemConfigV2Repository.Setup(x => x.GetSingle(It.IsAny<Expression<Func<SystemConfiguration_V2, bool>>>()))
//                .ReturnsAsync(systemConfig);

//            var products = new List<ProductPaginationModel>
//            {
//                new ProductPaginationModel { ProductGroupId = 1, ProductGroupName = "Group1" },
//                new ProductPaginationModel { ProductGroupId = 2, ProductGroupName = "Group2" }
//            };

//            mockDBProcedureRepository.Setup(x => x.PaginateProductsSimplified(It.IsAny<DynamicParameters>()))
//                .ReturnsAsync(products);

//            // Act
//            var result = await _controller.PaginateAndFilter(mockDBProcedureRepository.Object, paginationRequest);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal(2, result.Value.items.Count());
//        }

//        [Fact]
//        public async Task Post_CreatesNewProduct()
//        {
//            // Arrange
//            var newProduct = new Product { Name = "New Product" };
//            _mockProductRepository.Setup(repo => repo.Add(It.IsAny<Product>(), It.IsAny<bool>()))
//                .ReturnsAsync(newProduct);
//            _mockAuthServices.Setup(auth => auth.GetUserId())
//                .Returns(1);
//            _mockSyncForIntegrations.Setup(repo => repo.On_ProductCreate(It.IsAny<Product>()))
//                .ReturnsAsync(newProduct);
//            // Act
//            var result = await _controller.Post(_mockAuthServices.Object, newProduct);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal("New Product", result.Value.Name);
//        }

//        [Fact]
//        public async Task Put_UpdatesExistingProduct()
//        {
//            // Arrange
//            var existingProduct = new Product { Id = 1, Name = "Existing Product" };
//            var updatedProduct = new Product { Id = 1, Name = "Updated Product" };
//            var parameters = new Dictionary<string, object> { { "Name", "Updated Product" } };
//            _mockProductRepository.Setup(repo => repo.GetById(It.IsAny<int>()))
//                .ReturnsAsync(existingProduct);
//            _mockProductRepository.Setup(repo => repo.Update(It.IsAny<Product>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<bool>()))
//                .ReturnsAsync(updatedProduct);
//            _mockAuthServices.Setup(auth => auth.GetUserId())
//                .Returns(1);

//            _mockSyncForIntegrations.Setup(repo => repo.On_ProductUpdate(It.IsAny<Product>()))
//                .ReturnsAsync(updatedProduct);

//            // Act
//            var result = await _controller.Put(_mockProductServices.Object, _mockAuthServices.Object, 1, parameters);

//            // Assert
//            Assert.NotNull(result);
//            Assert.Equal("Updated Product", result.Value.Name);
//        }
//    }
//}