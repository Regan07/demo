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
using Avalia.Urdal.BLL.Models;
using System.Data;
using System.Linq.Expressions;
using System;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.Test
{
    public class UserAccessServiceTests
    {
        private readonly Mock<IConfiguration> _configurationMock = new();
        private readonly Mock<ITenantProvider> _tenantProviderMock = new();
        private readonly Mock<IDBBackgroundActionsManager> _backgroundActionsManagerMock = new();
        private readonly Mock<IConnectionStringProvider> _connectionStringProviderMock = new();
        private readonly Mock<IDBRepository<Module>> _customTilesRepoMock = new();
        private readonly Mock<IDBRepository<ExpertiseType>> _expertiseTypeRepositoryMock = new();
        private readonly Mock<IDBRepository<Expertise>> _expertiseRepositoryMock = new();
        private readonly Mock<IDBRepository<Wiki>> _wikiRepoMock = new();
        private readonly Mock<IDbConnection> _dbConnectionMock = new();

        private UserAccessService CreateServiceWithMocks()
        {
            _tenantProviderMock.Setup(x => x.GetConnectionStringId()).Returns("testId");
            _connectionStringProviderMock.Setup(x => x.GetConnectionString(It.IsAny<string>())).Returns("Server=.;Database={0};Trusted_Connection=True;");
            _tenantProviderMock.Setup(x => x.GetDBName()).Returns("TestDb");

            // Patch SqlConnection to use our mock
            return new UserAccessService(
                _configurationMock.Object,
                _tenantProviderMock.Object,
                _connectionStringProviderMock.Object,
                _backgroundActionsManagerMock.Object,
                _customTilesRepoMock.Object,
                _expertiseTypeRepositoryMock.Object,
                _expertiseRepositoryMock.Object,
                _wikiRepoMock.Object
            );
        }

        [Fact]
        public void Constructor_WithAllDependencies_Works()
        {
            var service = CreateServiceWithMocks();
            Assert.NotNull(service);
        }

        [Fact]
        public void Constructor_WithTenant_Works()
        {
            var tenant = new Tenant();

            _connectionStringProviderMock.Setup(x => x.GetConnectionString(It.IsAny<string>())).Returns("Server=.;Database={0};Trusted_Connection=True;");
            // This will only work if DBRepository<T> does not throw on construction.
            var exception = Record.Exception(() => new UserAccessService(
                _configurationMock.Object,
                _backgroundActionsManagerMock.Object,
                _connectionStringProviderMock.Object,
                tenant
            ));
            Assert.Null(exception);
        }

        [Fact]
        public async Task GetUserCertificateNumber_ReturnsEmpty_WhenProtocolTypesNull()
        {
            var service = CreateServiceWithMocks();
            _expertiseTypeRepositoryMock.Setup(x => x.GetMultiple(It.IsAny<Expression<Func<ExpertiseType, bool>>>()))
                .ReturnsAsync((IEnumerable<ExpertiseType>)null);

            var result = await service.GetUserCertificateNumber(1);
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public async Task GetUserCertificateNumber_ReturnsEmpty_WhenProtocolTypesEmpty()
        {
            var service = CreateServiceWithMocks();
            _expertiseTypeRepositoryMock.Setup(x => x.GetMultiple(It.IsAny<Expression<Func<ExpertiseType, bool>>>()))
                .ReturnsAsync(new List<ExpertiseType>());

            var result = await service.GetUserCertificateNumber(1);
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public async Task GetUserCertificateNumber_ReturnsEmpty_WhenExpertiseNull()
        {
            var service = CreateServiceWithMocks();
            var protocolTypes = new List<ExpertiseType> { new ExpertiseType { Id = 2, IsDefaultInProtocol = true } };
            _expertiseTypeRepositoryMock.Setup(x => x.GetMultiple(It.IsAny<Expression<Func<ExpertiseType, bool>>>()))
                .ReturnsAsync(protocolTypes);
            _expertiseRepositoryMock.Setup(x => x.GetSingle(It.IsAny<Expression<Func<Expertise, bool>>>()))
                .ReturnsAsync((Expertise)null);

            var result = await service.GetUserCertificateNumber(1);
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public async Task GetUserCertificateNumber_ReturnsCertificateNumber_WhenExpertiseFound()
        {
            var service = CreateServiceWithMocks();
            var protocolTypes = new List<ExpertiseType> { new ExpertiseType { Id = 2, IsDefaultInProtocol = true } };
            var expertise = new Expertise { UserId = 1, ExpertiseType = 2, CertificateNumber = "CERT123" };
            _expertiseTypeRepositoryMock.Setup(x => x.GetMultiple(It.IsAny<Expression<Func<ExpertiseType, bool>>>()))
                .ReturnsAsync(protocolTypes);
            _expertiseRepositoryMock.Setup(x => x.GetSingle(It.IsAny<Expression<Func<Expertise, bool>>>()))
                .ReturnsAsync(expertise);

            var result = await service.GetUserCertificateNumber(1);
            Assert.Equal("CERT123", result);
        }

        [Fact]
        public async Task GetUserMenusForWeb_ReturnsMenus()
        {
            var service = CreateServiceWithMocks();

            var customTiles = new List<Module> { new Module { Id = 1, IsEnabled = true, Type = 2 } };
            var wikis = new List<Wiki> { new Wiki { Id = 1, Status = "published", OrderId = 0, Content = "abc", ShareLink = "link" } };

            _customTilesRepoMock.Setup(x => x.GetMultiple(It.IsAny<Expression<Func<Module, bool>>>()))
                .ReturnsAsync(customTiles);
            _wikiRepoMock.Setup(x => x.GetMultiple(It.IsAny<Expression<Func<Wiki, bool>>>()))
                .ReturnsAsync(wikis);

            var result = await service.GetUserMenusForWeb();

            Assert.NotNull(result);
            Assert.NotNull(result.custom_tiles);
            Assert.NotNull(result.Wikis);
            Assert.All(result.Wikis, w => Assert.Equal(string.Empty, w.Content));
            Assert.All(result.Wikis, w => Assert.Equal(string.Empty, w.ShareLink));
        }
    }
}
