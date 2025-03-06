using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Routing;
using Moq;
using Moq.AutoMock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Avalia.Urdal.Test
{
    public class InvoiceTests
    {
        private readonly string customerAccNo = string.Empty;

        private readonly AutoMocker _mocker;
        private Mock<IAdminDBRepository<Tenant>> _mockTenantsRepository;
        private InvoicePdfServices _invoicePdfServices;

        public InvoiceTests()
        {
            _mocker = new AutoMocker();

            _mocker.GetMock<IAuthServices>()
              .Setup(auth => auth.GetDomain())
              .Returns("urdal");

            // Initialize _mockTenantsRepository and register it with _mocker
            _mockTenantsRepository = _mocker.GetMock<IAdminDBRepository<Tenant>>();

            _invoicePdfServices = _mocker.CreateInstance<InvoicePdfServices>();
        }

        [Fact]
        public async Task Test_AppendTenantNameToInvoiceFileName_Should_Add_TenantName_When_Not_Present()
        {
            // Arrange
            var fileName = "invoice.pdf";
            var mockTenant = new Tenant { Name = "TestTenant", Domain = "urdal" };

            _mockTenantsRepository
                .Setup(repo => repo.GetSingle(It.IsAny<Func<Tenant, bool>>()))
                .ReturnsAsync(mockTenant);

            // Act
            var result = await _invoicePdfServices.Test_AppendTenantNameToInvoiceFileName(fileName);

            // Assert
            Assert.Equal("TestTenant - invoice.pdf", result);
        }

        [Fact]
        public async Task Test_AppendTenantNameToInvoiceFileName_Should_Not_Change_If_TenantName_Already_Present()
        {
            // Arrange
            var fileName = "TestTenant - invoice.pdf";
            var mockTenant = new Tenant { Name = "TestTenant", Domain = "example.com" };

            _mockTenantsRepository
                .Setup(repo => repo.GetSingle(It.IsAny<Func<Tenant, bool>>()))
                .ReturnsAsync(mockTenant);

            // Act
            var result = await _invoicePdfServices.Test_AppendTenantNameToInvoiceFileName(fileName);

            // Assert
            Assert.Equal(fileName, result); // Should remain unchanged
        }

        [Fact]
        public async Task Test_AppendTenantNameToInvoiceFileName_Should_Not_Change_When_Tenant_Not_Found()
        {
            // Arrange
            var fileName = "invoice.pdf";

            _mockTenantsRepository
                .Setup(repo => repo.GetSingle(It.IsAny<Func<Tenant, bool>>()))
                .ReturnsAsync((Tenant)null); // Simulate no tenant found

            // Act
            var result = await _invoicePdfServices.Test_AppendTenantNameToInvoiceFileName(fileName);

            // Assert
            Assert.Equal("invoice.pdf", result);
        }

        [Fact]
        public void TestDefaultKid()
        {
            string value = InvoiceHelper.CreateInvoiceKIDNumber("34567", customerAccNo, new DAL.Models.SystemConfiguration { KidNumberTemplate = Constants.KID_TEMPLATE_DEFAULT});
            Assert.True(value == "3456712");
        }

        [Fact]
        public void TestDefaultKidWith3DigitsOfInvoiceNumber()
        {
            string value = InvoiceHelper.CreateInvoiceKIDNumber("567", customerAccNo, new DAL.Models.SystemConfiguration { KidNumberTemplate = Constants.KID_TEMPLATE_DEFAULT });
            Assert.True(value == "0056713");
        }

        [Fact]
        public void TestDefaultKidWithMoreThan6DigitsOfInvoiceNumber()
        {
            string value = InvoiceHelper.CreateInvoiceKIDNumber("3456677", customerAccNo, new DAL.Models.SystemConfiguration { KidNumberTemplate = Constants.KID_TEMPLATE_DEFAULT });
            Assert.True(value == "345667711");
        }

        [Fact]
        public void Test6DigitsKid()
        {
            string value = InvoiceHelper.CreateInvoiceKIDNumber("56713", customerAccNo, new DAL.Models.SystemConfiguration { KidNumberTemplate = Constants.KID_TEMPLATE_6_DIGITS_KID });
            Assert.True(value == "567131");
        }

        [Fact]
        public void Test6DigitsKidWith3DigitsOfInvoiceNumber()
        {
            string value = InvoiceHelper.CreateInvoiceKIDNumber("567", customerAccNo, new DAL.Models.SystemConfiguration { KidNumberTemplate = Constants.KID_TEMPLATE_6_DIGITS_KID });
            Assert.True(value == "005678");
        }

        [Fact]
        public void Test9DigitsKid()
        {
            string value = InvoiceHelper.CreateInvoiceKIDNumber("56713", customerAccNo, new DAL.Models.SystemConfiguration { KidNumberTemplate = Constants.KID_9DIGIT });
            Assert.True(value == "100567130");
        }

    }
}
