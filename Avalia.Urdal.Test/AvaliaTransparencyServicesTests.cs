using AutoMapper;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Avalia.Urdal.Test
{
    public class AvaliaTransparencyServicesTests
    {
        private readonly Mock<IDBRepository<AvaliaTransparencyConfiguration>> _configRepo = new();
        private readonly Mock<IDBRepository<CustomerIntegrationReference>> _integrationRefRepo = new();
        private readonly Mock<IDBRepository<Customer>> _customerRepo = new();
        private readonly Mock<IDBRepository<Contact>> _contactRepo = new();
        private readonly Mock<ILoggerManager> _logger = new Mock<ILoggerManager>();
        private readonly Mock<IMapper> _mapper = new Mock<IMapper>();

        private AvaliaTransparencyServices CreateService()
        {
            return new AvaliaTransparencyServices(
                _configRepo.Object,
                _integrationRefRepo.Object,
                _customerRepo.Object,
                _contactRepo.Object,
                _logger.Object,
                _mapper.Object
            );
        }

        private void SetupConfig()
        {
            _configRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<AvaliaTransparencyConfiguration, bool>>>()))
                .ReturnsAsync(new AvaliaTransparencyConfiguration
                {
                    BaseUrl = "https://api.test.com/",
                    AuthKey = "testkey",
                    TenantId = 123
                });
        }

        //[Fact]
        //public async Task CreateOrUpdateSupplier_Creates_WhenNoReference()
        //{
        //    // Arrange
        //    SetupConfig();
        //    var customer = new Customer { Id = 1, Name = "Test", IsSupplier = true };
        //    _integrationRefRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<CustomerIntegrationReference, bool>>>()))
        //        .ReturnsAsync((CustomerIntegrationReference)null);
        //    _contactRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<Contact, bool>>>()))
        //        .ReturnsAsync((Contact)null);

        //    var response = JsonConvert.SerializeObject(new AvaliaTransparencySupplierResponse { data = new AvaliaTransparencySupplier { supplier_id = 42 } });
        //    var serviceMock = new Mock<AvaliaTransparencyServices>(_configRepo.Object, _integrationRefRepo.Object, _customerRepo.Object, _contactRepo.Object, _logger.Object, _mapper.Object) { CallBase = true };
        //    serviceMock.Setup(s => s.MakeAvaliaTransparencyRequestAsync("POST", "?table=suppliers&action=insert", It.IsAny<object>()))
        //        .ReturnsAsync(response);

        //    // Act
        //    await serviceMock.Object.CreateOrUpdateSupplier(customer);

        //    // Assert
        //    _integrationRefRepo.Verify(r => r.Add(It.Is<CustomerIntegrationReference>(c => c.AvaliaTransparencyId == 42 && c.CustomerId == customer.Id), false), Times.Once);
        //}

        //[Fact]
        //public async Task CreateOrUpdateSupplier_Updates_WhenReferenceExists()
        //{
        //    // Arrange
        //    SetupConfig();
        //    var customer = new Customer { Id = 1, Name = "Test", IsSupplier = true };
        //    _integrationRefRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<CustomerIntegrationReference, bool>>>()))
        //        .ReturnsAsync(new CustomerIntegrationReference { AvaliaTransparencyId = 99, CustomerId = 1 });
        //    _contactRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<Contact, bool>>>()))
        //        .ReturnsAsync((Contact)null);

        //    var serviceMock = new Mock<AvaliaTransparencyServices>(_configRepo.Object, _integrationRefRepo.Object, _customerRepo.Object, _contactRepo.Object, _logger.Object, _mapper.Object) { CallBase = true };
        //    serviceMock.Setup(s => s.MakeAvaliaTransparencyRequestAsync("PUT", "?table=suppliers&action=update", It.IsAny<object>()))
        //        .ReturnsAsync("ok");

        //    // Act
        //    await serviceMock.Object.CreateOrUpdateSupplier(customer);

        //    // Assert
        //    serviceMock.Verify(s => s.MakeAvaliaTransparencyRequestAsync("PUT", "?table=suppliers&action=update", It.IsAny<object>()), Times.Once);
        //    _integrationRefRepo.Verify(r => r.Add(It.IsAny<CustomerIntegrationReference>(), false), Times.Never);
        //}

        [Fact]
        public async Task CreateOrUpdateSupplier_DoesNothing_IfNotSupplier()
        {
            // Arrange
            SetupConfig();
            var customer = new Customer { Id = 1, Name = "Test", IsSupplier = false };

            var service = CreateService();

            // Act
            await service.CreateOrUpdateSupplier(customer);

            // Assert
            _integrationRefRepo.Verify(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<CustomerIntegrationReference, bool>>>()), Times.Never);
            _integrationRefRepo.Verify(r => r.Add(It.IsAny<CustomerIntegrationReference>(), false), Times.Never);
        }

        [Fact]
        public async Task MapCustomerToAvaliaTransparencySupplier_UsesContactName()
        {
            // Arrange
            SetupConfig();
            var customer = new Customer { Id = 1, Name = "Test", IsSupplier = true };
            _contactRepo.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<Func<Contact, bool>>>()))
                .ReturnsAsync(new Contact { FirstName = "John", LastName = "Doe", Customer_Id = 1 });

            var service = CreateService();

            // Act (call private method via reflection)
            var method = typeof(AvaliaTransparencyServices).GetMethod("MapCustomerToAvaliaTransparencySupplier", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var task = (Task<AvaliaTransparencySupplier>)method.Invoke(service, new object[] { customer });
            var supplier = await task;

            // Assert
            Assert.Equal("John Doe", supplier.contact_person);
            Assert.Equal(customer.Name, supplier.name);
            Assert.Equal(customer.Id, supplier.external_id);
        }
    }
}
