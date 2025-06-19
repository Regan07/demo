using Xunit;
using Moq;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.Test
{
    public class UserAccessServiceTests
    {
        private readonly Mock<IConfiguration> _configuration = new();
        private readonly Mock<ITenantProvider> _tenantProvider = new();
        private readonly Mock<IConnectionStringProvider> _connectionStringProvider = new();
        private readonly Mock<IDBBackgroundActionsManager> _backgroundActionsManager = new();
        private readonly Mock<IDBRepository<Module>> _customTilesRepo = new();
        private readonly Mock<IDBRepository<ExpertiseType>> _expertiseTypeRepository = new();
        private readonly Mock<IDBRepository<Expertise>> _expertiseRepository = new();
        private readonly Mock<IDBRepository<Wiki>> _wikiRepo = new();

        private UserAccessService CreateService()
        {
            // Setup tenant provider and connection string provider for constructor
            _tenantProvider.Setup(x => x.GetConnectionStringId()).Returns("server1");
            _tenantProvider.Setup(x => x.GetDBName()).Returns("TestDb");
            _connectionStringProvider.Setup(x => x.GetConnectionString(It.IsAny<string>())).Returns("Server=.;Database={0};Trusted_Connection=True;");

            return new UserAccessService(
                _configuration.Object,
                _tenantProvider.Object,
                _connectionStringProvider.Object,
                _backgroundActionsManager.Object,
                _customTilesRepo.Object,
                _expertiseTypeRepository.Object,
                _expertiseRepository.Object,
                _wikiRepo.Object
            );
        }

        [Fact]
        public void Can_Construct_UserAccessService_With_Tenant()
        {
            // Arrange
            var configuration = new Mock<IConfiguration>();
            var backgroundActionsManager = new Mock<IDBBackgroundActionsManager>();
            var connectionStringProvider = new Mock<IConnectionStringProvider>();
            var tenant = new Tenant { Id = 1, DBName = "TestDb" };

            connectionStringProvider.Setup(x => x.GetConnectionString(It.IsAny<string>())).Returns("Server=.;Database={0};Trusted_Connection=True;");
            // Act
            var service = new UserAccessService(
                configuration.Object,
                backgroundActionsManager.Object,
                connectionStringProvider.Object,
                tenant
            );

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public async Task GetUserCertificateNumber_Returns_CertificateNumber_If_Exists()
        {
            // Arrange
            var service = CreateService();
            int userId = 5;
            var protocolTypes = new List<ExpertiseType>
            {
                new ExpertiseType { Id = 1, IsDefaultInProtocol = true }
            };
            var expertise = new Expertise { UserId = userId, ExpertiseType = 1, CertificateNumber = "CERT-123" };

            _expertiseTypeRepository.Setup(x => x.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<ExpertiseType, bool>>>()))
                .ReturnsAsync(protocolTypes);
            _expertiseRepository.Setup(x => x.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<Expertise, bool>>>()))
                .ReturnsAsync(expertise);

            // Act
            var result = await service.GetUserCertificateNumber(userId);

            // Assert
            Assert.Equal("CERT-123", result);
        }

        [Fact]
        public async Task GetUserCertificateNumber_Returns_Empty_If_NoExpertise()
        {
            // Arrange
            var service = CreateService();
            int userId = 5;
            var protocolTypes = new List<ExpertiseType>
            {
                new ExpertiseType { Id = 1, IsDefaultInProtocol = true }
            };

            _expertiseTypeRepository.Setup(x => x.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<ExpertiseType, bool>>>()))
                .ReturnsAsync(protocolTypes);
            _expertiseRepository.Setup(x => x.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<Expertise, bool>>>()))
                .ReturnsAsync((Expertise)null);

            // Act
            var result = await service.GetUserCertificateNumber(userId);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public async Task GetUserCertificateNumber_Returns_Empty_If_NoProtocolTypes()
        {
            // Arrange
            var service = CreateService();
            int userId = 5;

            _expertiseTypeRepository.Setup(x => x.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<ExpertiseType, bool>>>()))
                .ReturnsAsync((IEnumerable<ExpertiseType>)null);

            // Act
            var result = await service.GetUserCertificateNumber(userId);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public async Task GetUserMenusForWeb_Returns_CustomTiles_And_Wikis()
        {
            // Arrange
            var service = CreateService();
            var customTiles = new List<Module>
            {
                new Module { Id = 1, Name = "Tile1", IsEnabled = true, Type = 2 }
            };
            var wikis = new List<Wiki>
            {
                new Wiki { Id = 1, Status = "published", OrderId = 0, Content = "content", ShareLink = "link" }
            };

            _customTilesRepo.Setup(x => x.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<Module, bool>>>()))
                .ReturnsAsync(customTiles);
            _wikiRepo.Setup(x => x.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<Wiki, bool>>>()))
                .ReturnsAsync(wikis);

            // Act
            var result = await service.GetUserMenusForWeb();

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.custom_tiles);
            Assert.NotNull(result.Wikis);
            Assert.Single(result.custom_tiles);
            Assert.Single(result.Wikis);
            Assert.All(result.Wikis, w => Assert.Equal(string.Empty, w.Content));
            Assert.All(result.Wikis, w => Assert.Equal(string.Empty, w.ShareLink));
        }
    }

}
