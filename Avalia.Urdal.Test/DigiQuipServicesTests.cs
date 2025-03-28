using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DTO.Projections;
using Avalia.Urdal.API.Helpers;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Newtonsoft.Json;

namespace Avalia.Urdal.Test
{
    public class DigiQuipServicesTests
    {
        private readonly Mock<IDigiQuipAppSettings> _mockDigiQuipAppSettings;
        private readonly Mock<IAdminDBRepository<DigiQuipConfig>> _mockDigiQuipAppRepository;
        private readonly Mock<IAdminDBRepository<Tenant>> _mockTenantsRepository;
        private readonly Mock<IDBRepository<EquipmentModel>> _mockEquipmentModelRepository;
        private readonly Mock<IDBRepository<Equipment>> _mockEquipmentRepository;
        private readonly Mock<IDBRepository<EquipmentFabricate>> _mockEquipmentFabricateRepository;
        private readonly Mock<IDBRepository<Inspection>> _mockInspectionRepository;
        private readonly Mock<IDBRepository<User>> _mockUsersRepository;
        private readonly Mock<IDBRepository<InspectionDigiQuip>> _mockInspectionDigiQuipRepository;
        private readonly Mock<IDBRepository<InspectionHistory>> _mockInspectionHistoryRepository;
        private readonly Mock<IDBRepository<SharePointSetting>> _mockSharePointSettingRepository;
        private readonly Mock<ISecondarySharePointGraphServices> _mockSecondarySharePointServices;
        private readonly Mock<ILoggerManager> _mockLogger;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IConfiguration> _mockConfiguration;

        private readonly DigiQuipServices _service;

        public DigiQuipServicesTests()
        {
            _mockDigiQuipAppSettings = new Mock<IDigiQuipAppSettings>();
            _mockDigiQuipAppRepository = new Mock<IAdminDBRepository<DigiQuipConfig>>();
            _mockTenantsRepository = new Mock<IAdminDBRepository<Tenant>>();
            _mockEquipmentModelRepository = new Mock<IDBRepository<EquipmentModel>>();
            _mockEquipmentRepository = new Mock<IDBRepository<Equipment>>();
            _mockEquipmentFabricateRepository = new Mock<IDBRepository<EquipmentFabricate>>();
            _mockInspectionRepository = new Mock<IDBRepository<Inspection>>();
            _mockUsersRepository = new Mock<IDBRepository<User>>();
            _mockInspectionDigiQuipRepository = new Mock<IDBRepository<InspectionDigiQuip>>();
            _mockInspectionHistoryRepository = new Mock<IDBRepository<InspectionHistory>>();
            _mockSharePointSettingRepository = new Mock<IDBRepository<SharePointSetting>>();
            _mockSecondarySharePointServices = new Mock<ISecondarySharePointGraphServices>();
            _mockLogger = new Mock<ILoggerManager>();
            _mockMapper = new Mock<IMapper>();
            _mockConfiguration = new Mock<IConfiguration>();

            _service = new DigiQuipServices(
                _mockConfiguration.Object,
                _mockDigiQuipAppSettings.Object,
                _mockDigiQuipAppRepository.Object,
                _mockTenantsRepository.Object,
                _mockEquipmentModelRepository.Object,
                _mockEquipmentRepository.Object,
                _mockEquipmentFabricateRepository.Object,
                _mockInspectionRepository.Object,
                _mockUsersRepository.Object,
                _mockInspectionDigiQuipRepository.Object,
                _mockInspectionHistoryRepository.Object,
                _mockSharePointSettingRepository.Object,
                _mockSecondarySharePointServices.Object,
                _mockLogger.Object,
                _mockMapper.Object
            );
        }

        [Fact]
        public async Task SyncEquipment_ShouldThrowException_WhenSerialNumberIsEmpty()
        {
            // Arrange
            var equipment = new Equipment { Serial_Number = "", Barcode = "DummyBarcode" };
            var model = new EquipmentModel();
            var fabricate = new EquipmentFabricate();

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.SyncEquipment("tenantDomain", equipment, model, fabricate));
        }


        [Fact]
        public async Task SyncEquipment_DigiquipIdMustbeEmpty_WhenBarcodeIsEmpty()
        {
            // Arrange
            var equipment = new Equipment { Serial_Number = "123", Barcode = "" };
            var model = new EquipmentModel();
            var fabricate = new EquipmentFabricate();

            // Act & Assert
            var result = await _service.SyncEquipment("tenantDomain", equipment, model, fabricate);
            Assert.Null(result.DigiQuipId);
        }

        [Fact]
        public async Task SyncEquipment_ShouldThrowException_WhenModelIsEmpty()
        {
            // Arrange
            var equipment = new Equipment { Serial_Number = "123", Barcode = "DummyBarcode" };
            var model = new EquipmentModel { Name = "" };
            var fabricate = new EquipmentFabricate();

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.SyncEquipment("tenantDomain", equipment, model, fabricate));
        }

        [Fact]
        public async Task SyncEquipment_ShouldThrowException_WhenFabricateIsEmpty()
        {
            // Arrange
            var equipment = new Equipment { Serial_Number = "123", Barcode = "DummyBarcode" };
            var model = new EquipmentModel { Name = "Model" };
            var fabricate = new EquipmentFabricate { Name = "" };

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.SyncEquipment("tenantDomain", equipment, model, fabricate));
        }

        [Fact]
        public async Task FindOrCreateEquipment_ShouldReturnNewAsset_WhenCalled()
        {
            // Arrange
            var accessToken = "accessToken";
            var serialNumber = "123";
            var model = "Model";
            var fabricate = "Fabricate";
            var expectedAsset = new DigiQuipAssetWithIdentifiers { id = "assetId" };

            _mockDigiQuipAppSettings.Setup(x => x.ApiBaseUrl).Returns("https://api.digiquip.com/");
            _mockDigiQuipAppRepository.Setup(x => x.GetSingle(It.IsAny<Func<DigiQuipConfig, bool>>())).ReturnsAsync(new DigiQuipConfig { AccessToken = accessToken });

            var mockService = new Mock<DigiQuipServices>(
                _mockConfiguration.Object,
                _mockDigiQuipAppSettings.Object,
                _mockDigiQuipAppRepository.Object,
                _mockTenantsRepository.Object,
                _mockEquipmentModelRepository.Object,
                _mockEquipmentRepository.Object,
                _mockEquipmentFabricateRepository.Object,
                _mockInspectionRepository.Object,
                _mockUsersRepository.Object,
                _mockInspectionDigiQuipRepository.Object,
                _mockInspectionHistoryRepository.Object,
                _mockSharePointSettingRepository.Object,
                _mockSecondarySharePointServices.Object,
                _mockLogger.Object,
                _mockMapper.Object
            );

            mockService.CallBase = true;

            mockService.Setup(x => x.MakeAPIRequest(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()))
                .ReturnsAsync(JsonConvert.SerializeObject(expectedAsset));

            // Act
            var result = await mockService.Object.FindOrCreateEquipment(accessToken, serialNumber, model, fabricate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAsset.id, result.id);
        }

        [Fact]
        public async Task GetAsset_ShouldReturnAsset_WhenCalled()
        {
            // Arrange
            var accessToken = "accessToken";
            var assetId = "assetId";
            var expectedAsset = new DigiQuipAssetWithIdentifiers { id = assetId };

            _mockDigiQuipAppSettings.Setup(x => x.ApiBaseUrl).Returns("https://api.digiquip.com/");
            _mockDigiQuipAppRepository.Setup(x => x.GetSingle(It.IsAny<Func<DigiQuipConfig, bool>>())).ReturnsAsync(new DigiQuipConfig { AccessToken = accessToken });

            var mockService = new Mock<DigiQuipServices>(
                _mockConfiguration.Object,
                _mockDigiQuipAppSettings.Object,
                _mockDigiQuipAppRepository.Object,
                _mockTenantsRepository.Object,
                _mockEquipmentModelRepository.Object,
                _mockEquipmentRepository.Object,
                _mockEquipmentFabricateRepository.Object,
                _mockInspectionRepository.Object,
                _mockUsersRepository.Object,
                _mockInspectionDigiQuipRepository.Object,
                _mockInspectionHistoryRepository.Object,
                _mockSharePointSettingRepository.Object,
                _mockSecondarySharePointServices.Object,
                _mockLogger.Object,
                _mockMapper.Object
            );

            mockService.CallBase = true;

            mockService.Setup(x => x.MakeAPIRequest(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()))
                .ReturnsAsync(JsonConvert.SerializeObject(expectedAsset));

            // Act
            var result = await mockService.Object.GetAsset(accessToken, assetId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedAsset.id, result.id);
        }
    }
}

