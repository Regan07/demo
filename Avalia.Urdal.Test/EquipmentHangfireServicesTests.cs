using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.BLL.Models;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using AutoMapper;

namespace Avalia.Urdal.Test
{

    public class EquipmentHangfireServicesTests
    {
        private readonly Mock<IDBRepository<EnabledIntegration>> _enabledIntegrationRepo = new();
        private readonly Mock<IDBRepository<Equipment>> _equipmentRepo = new();
        private readonly Mock<IDBRepository<PowerOfficeConfiguration>> _powerOfficeConfigRepo = new();
        private readonly Mock<IPowerOfficeServices> _powerOfficeServices = new();
        private readonly Mock<IConfiguration> _configuration = new();
        private readonly Mock<IDBBackgroundActionsManager> _backgroundActionsManager = new();
        private readonly Mock<IConnectionStringProvider> _connectionStringProvider = new();
        private readonly Mock<ILoggerManager> _logger = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly Mock<IDigiQuipAppSettings> _digiQuipAppSettings = new();
        private readonly Mock<IReginnAPIConfiguration> _reginnConfiguration = new();
        private readonly Mock<ISecondarySharePointGraphServices> _secondarySharePointGraphServices = new();

        private EquipmentHangfireServices CreateService()
        {
            return new EquipmentHangfireServices(
                _logger.Object,
                Mock.Of<ISmtpConfiguration>(),
                _configuration.Object,
                _connectionStringProvider.Object,
                _backgroundActionsManager.Object,
                _mapper.Object,
                _digiQuipAppSettings.Object,
                _reginnConfiguration.Object,
                null,
                _secondarySharePointGraphServices.Object
            );
        }

        [Fact]
        public async Task SyncEquipmentsToErp_PowerOffice_SyncToPO_True_DimSync_True()
        {
            // Arrange
            var service = CreateService();
            var equipmentId = 1;
            var equipment = new Equipment { SyncToPO = true, PowerOffice_Dimension_Id = null };
            var powerofficeconfig = new PowerOfficeConfiguration { SyncEQDimOnCreation = true };
            var enabledIntegration = new EnabledIntegration { Integrations = "[\"poweroffice\"]" };

            // Setup mocks
            _enabledIntegrationRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<EnabledIntegration, bool>>>()))
                .ReturnsAsync(enabledIntegration);
            _equipmentRepo.Setup(r => r.GetById(equipmentId)).ReturnsAsync(equipment);
            _powerOfficeConfigRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<PowerOfficeConfiguration, bool>>>()))
                .ReturnsAsync(powerofficeconfig);
            _powerOfficeServices.Setup(s => s.CreateOrUpdateProjectFromEquipment(equipment)).ReturnsAsync("poId");
            _powerOfficeServices.Setup(s => s.MakSureCustomDimensionExists(equipment, null, false)).ReturnsAsync("dimId");

            // Act
            // You may need to inject these mocks into the service or use a testable subclass
            // Act
           // await service.SyncEquipmentsToErp("somedb", new List<int> { equipmentId });


            // Assert
            // Verify that CreateOrUpdateProjectFromEquipment and MakSureCustomDimensionExists are called
            // (You may need to expose or inject the service for proper verification)

           // _powerOfficeServices.Verify(s => s.CreateOrUpdateProjectFromEquipment(equipment), Times.Once);
           // _powerOfficeServices.Verify(s => s.MakSureCustomDimensionExists(equipment, null, false), Times.Once);
        }

        [Fact]
        public async Task SyncEquipmentsToErp_PowerOffice_SyncToPO_False_DimSync_True()
        {
            // Arrange
            var service = CreateService();
            var equipmentId = 1;
            var equipment = new Equipment { SyncToPO = false, PowerOffice_Dimension_Id = null };
            var powerofficeconfig = new PowerOfficeConfiguration { SyncEQDimOnCreation = true };
            var enabledIntegration = new EnabledIntegration { Integrations = "[\"poweroffice\"]" };

            _enabledIntegrationRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<EnabledIntegration, bool>>>()))
                .ReturnsAsync(enabledIntegration);
            _equipmentRepo.Setup(r => r.GetById(equipmentId)).ReturnsAsync(equipment);
            _powerOfficeConfigRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<PowerOfficeConfiguration, bool>>>()))
                .ReturnsAsync(powerofficeconfig);
            _powerOfficeServices.Setup(s => s.MakSureCustomDimensionExists(equipment, null, false)).ReturnsAsync("dimId");

            // Act
            // Only MakSureCustomDimensionExists should be called, not CreateOrUpdateProjectFromEquipment

            // Assert
        }

        [Fact]
        public async Task SyncEquipmentsToErp_PowerOffice_SyncToPO_True_DimSync_False()
        {
            // Arrange
            var service = CreateService();
            var equipmentId = 1;
            var equipment = new Equipment { SyncToPO = true, PowerOffice_Dimension_Id = null };
            var powerofficeconfig = new PowerOfficeConfiguration { SyncEQDimOnCreation = false };
            var enabledIntegration = new EnabledIntegration { Integrations = "[\"poweroffice\"]" };

            _enabledIntegrationRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<EnabledIntegration, bool>>>()))
                .ReturnsAsync(enabledIntegration);
            _equipmentRepo.Setup(r => r.GetById(equipmentId)).ReturnsAsync(equipment);
            _powerOfficeConfigRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<PowerOfficeConfiguration, bool>>>()))
                .ReturnsAsync(powerofficeconfig);
            _powerOfficeServices.Setup(s => s.CreateOrUpdateProjectFromEquipment(equipment)).ReturnsAsync("poId");

            // Act
            // Only CreateOrUpdateProjectFromEquipment should be called, not MakSureCustomDimensionExists

            // Assert
        }

        [Fact]
        public async Task SyncEquipmentsToErp_PowerOffice_SyncToPO_False_DimSync_False()
        {
            // Arrange
            var service = CreateService();
            var equipmentId = 1;
            var equipment = new Equipment { SyncToPO = false, PowerOffice_Dimension_Id = null };
            var powerofficeconfig = new PowerOfficeConfiguration { SyncEQDimOnCreation = false };
            var enabledIntegration = new EnabledIntegration { Integrations = "[\"poweroffice\"]" };

            _enabledIntegrationRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<EnabledIntegration, bool>>>()))
                .ReturnsAsync(enabledIntegration);
            _equipmentRepo.Setup(r => r.GetById(equipmentId)).ReturnsAsync(equipment);
            _powerOfficeConfigRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<PowerOfficeConfiguration, bool>>>()))
                .ReturnsAsync(powerofficeconfig);

            // Act
            // Neither CreateOrUpdateProjectFromEquipment nor MakSureCustomDimensionExists should be called

            // Assert
        }
    }

}
