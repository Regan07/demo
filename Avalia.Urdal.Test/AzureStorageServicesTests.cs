//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Avalia.Urdal.API.Services;
//using Avalia.Urdal.API.Services.Interfaces;
//using Avalia.Urdal.BLL.Models;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using AutoMapper;
//using Microsoft.Extensions.DependencyInjection;
//using Moq;
//using Xunit;

//namespace Avalia.Urdal.Test
//{
//    public class AzureStorageServicesTests
//    {
//        private readonly Mock<IDBRepository<AzureStorageSetting>> _azureStorageSettingsRepository = new();
//        private readonly Mock<IDBRepository<OpenDocument>> _openDocumentRepository = new();
//        private readonly Mock<IDBRepository<CommonSetting>> _commonSettingRepo = new();
//        private readonly Mock<IDBRepository<ProductOfferAttachment>> _productOfferAttachmentRepository = new();
//        private readonly Mock<IDBRepository<ProductInvoiceAttachment>> _productInvoiceAttachmentRepository = new();
//        private readonly Mock<IDBRepository<OfferAttachmentFile>> _offerAttachmentFileRepository = new();
//        private readonly Mock<IDBRepository<ModuleAttachmentFile>> _moduleAttachmentFileRepository = new();
//        private readonly Mock<IDBRepository<InvoiceAttachmentFile>> _invoiceAttachmentFileRepository = new();
//        private readonly Mock<IAuthServices> _authServices = new();
//        private readonly Mock<IMapper> _mapper = new();
//        private readonly Mock<ILoggerManager> _logger = new();
//        private readonly Mock<IServiceScopeFactory> _serviceScopeFactory = new();

//        private AzureStorageServices CreateService()
//        {
//            _authServices.Setup(x => x.GetDomain()).Returns("dummy_domain");
//            return new AzureStorageServices(
//                _azureStorageSettingsRepository.Object,
//                _openDocumentRepository.Object,
//                _commonSettingRepo.Object,
//                _productOfferAttachmentRepository.Object,
//                _productInvoiceAttachmentRepository.Object,
//                _offerAttachmentFileRepository.Object,
//                _moduleAttachmentFileRepository.Object,
//                _invoiceAttachmentFileRepository.Object,
//                _authServices.Object,
//                _mapper.Object,
//                _logger.Object,
//                _serviceScopeFactory.Object
//            );
//        }

//        [Fact]
//        public async Task GetFolder_ReturnsNull_WhenExceptionThrown()
//        {
//            // Arrange
//            var service = CreateService();
//            _azureStorageSettingsRepository.Setup(x => x.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<AzureStorageSetting, bool>>>()))
//                .ThrowsAsync(new Exception("Test exception"));

//            // Act
//            var result = await service.GetFolder("somepath");

//            // Assert
//            Assert.Null(result);
//        }

//        [Fact]
//        public async Task GetItems_ReturnsNull_WhenExceptionThrown()
//        {
//            // Arrange
//            var service = CreateService();
//           _azureStorageSettingsRepository.Setup(x => x.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<AzureStorageSetting, bool>>>()))
//                .ThrowsAsync(new Exception("Test exception"));

//            // Act
//            var result = await service.GetItems("somepath");

//            // Assert
//            Assert.Null(result);
//        }

//        [Fact]
//        public void GetPathSegments_ReturnsSegments()
//        {
//            // Arrange
//            var service = CreateService();

//            // Act
//            var result = service.GetPathSegments("a/b/c");

//            // Assert
//            Assert.Equal(new List<string> { "/a", "/a/b", "/a/b/c" }, result);
//        }

//        [Fact]
//        public async Task GetChildrenDocuments_ReturnsNull_WhenExceptionThrown()
//        {
//            // Arrange
//            var service = CreateService();
//            _azureStorageSettingsRepository.Setup(x => x.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<AzureStorageSetting, bool>>>()))
//                .ThrowsAsync(new Exception("Test exception"));

//            // Act
//            var result = await service.GetChildrenDocuments("somepath");

//            // Assert
//            Assert.Null(result);
//        }

//        [Fact]
//        public void GetPathSegments_ReturnsEmpty_WhenPathIsEmpty()
//        {
//            // Arrange
//            var service = CreateService();

//            // Act
//            var result = service.GetPathSegments("");

//            // Assert
//            Assert.Empty(result);
//        }
//    }
//}
