using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Controllers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Avalia.Urdal.Test
{
    public class DigiquipControllerTests
    {
        private readonly Mock<IDigiQuipServices> _digiquipServiceMock;
        private readonly Mock<IDBRepository<EquipmentFabricate>> _fabricateRepoMock;
        private readonly Mock<IDBRepository<EquipmentModel>> _modelRepoMock;
        private readonly DigiquipController _controller;

        public DigiquipControllerTests()
        {
            _digiquipServiceMock = new Mock<IDigiQuipServices>();
            _fabricateRepoMock = new Mock<IDBRepository<EquipmentFabricate>>();
            _modelRepoMock = new Mock<IDBRepository<EquipmentModel>>();
            _controller = new DigiquipController(_digiquipServiceMock.Object);
        }

        [Fact]
        public async Task FindAsset_ReturnsAssets_WhenValidInputs()
        {
            // Arrange
            var fabricate = new EquipmentFabricate { Id = 1, Name = "Fab1" };
            var model = new EquipmentModel { Id = 2, Name = "Model1" };
            var expectedAssets = new List<DigiQuipAssetWithAssetType> { new DigiQuipAssetWithAssetType() };
            _fabricateRepoMock.Setup(r => r.GetById(1)).ReturnsAsync(fabricate);
            _modelRepoMock.Setup(r => r.GetById(2)).ReturnsAsync(model);
            _digiquipServiceMock.Setup(s => s.FindAssetsBySerialNumber("SN123", "Fab1", "Model1")).ReturnsAsync(expectedAssets);

            // Act
            var result = await _controller.FindAsset(_fabricateRepoMock.Object, _modelRepoMock.Object, "SN123", 1, 2);

            // Assert
            Assert.Equal(expectedAssets, result);
        }

        [Fact]
        public async Task FindAsset_ReturnsEmpty_WhenFabricateOrModelNotFound()
        {
            // Arrange
            _fabricateRepoMock.Setup(r => r.GetById(1)).ReturnsAsync((EquipmentFabricate)null);
            _modelRepoMock.Setup(r => r.GetById(2)).ReturnsAsync(new EquipmentModel { Id = 2, Name = "Model1" });

            // Act
            var result = await _controller.FindAsset(_fabricateRepoMock.Object, _modelRepoMock.Object, "SN123", 1, 2);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task FindAsset_ReturnsEmpty_WhenInvalidInputs()
        {
            // Act
            var result = await _controller.FindAsset(_fabricateRepoMock.Object, _modelRepoMock.Object, "", 0, 0);

            // Assert
            Assert.Empty(result);
        }
    }
}
