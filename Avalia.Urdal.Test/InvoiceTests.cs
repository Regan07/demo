using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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

        [Fact]
        public void GetCommonSettingDataForInvoiceDetails_ShouldReturnCorrectData_WhenLocaleIsNo()
        {
            // Arrange
            var commonSetting = new CommonSetting
            {
                Financial_Institution_Branch = "Branch",
                Financial_Payment_Identifier = "Identifier",
                Financial_Payment_Identifier_International = "InternationalIdentifier",
                Swift = "Swift"
            };
            var locale = "No";

            // Act
            var result = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, locale);

            // Assert
            Assert.Equal("Branch", result.Financial_Institution_Branch);
            Assert.Equal("Identifier", result.Financial_Payment_Identifier);
            Assert.Equal("InternationalIdentifier", result.Financial_Payment_Identifier_International);
            Assert.Equal("Swift", result.Swift);
        }

        [Fact]
        public void GetCommonSettingDataForInvoiceDetails_ShouldReturnCorrectData_WhenLocaleIsEn()
        {
            // Arrange
            var commonSetting = new CommonSetting
            {
                Financial_Institution_Branch = "Branch",
                Financial_Payment_Identifier = "Identifier",
                Financial_Payment_Identifier_International = "InternationalIdentifier",
                Swift = "Swift",
                Financial_Institution_Branch_English = "BranchEn",
                Financial_Payment_Identifier_English = "IdentifierEn",
                Financial_Payment_Identifier_International_English = "InternationalIdentifierEn",
                Swift_English = "SwiftEn"
            };
            var locale = "En";

            // Act
            var result = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, locale);

            // Assert
            Assert.Equal("BranchEn", result.Financial_Institution_Branch);
            Assert.Equal("IdentifierEn", result.Financial_Payment_Identifier);
            Assert.Equal("InternationalIdentifierEn", result.Financial_Payment_Identifier_International);
            Assert.Equal("SwiftEn", result.Swift);
        }

        [Fact]
        public void ValidateCommonSettingDataForInvoiceDetails_ShouldNotThrowException_WhenDataIsValid()
        {
            // Arrange
            var commonSetting = new CommonSetting
            {
                Financial_Payment_Identifier = "Identifier"
            };
            var locale = "No";

            // Act & Assert
            InvoiceHelper.ValidateCommonSettingDataForInvoiceDetails(commonSetting, locale);
        }

        [Fact]
        public void ValidateCommonSettingDataForInvoiceDetails_ShouldThrowException_WhenDataIsInvalid()
        {
            // Arrange
            var commonSetting = new CommonSetting();
            var locale = "No";

            // Act & Assert
            var exception = Assert.Throws<Exception>(() => InvoiceHelper.ValidateCommonSettingDataForInvoiceDetails(commonSetting, locale));
            Assert.Equal("Account number is missing in the 'Norwegian' invoice setting", exception.Message);
        }

        [Fact]
        public void CreateInvoiceKIDNumber_ShouldReturnCorrectKIDNumber_WhenTemplateIsTruckTech()
        {
            // Arrange
            var invoiceNumber = "112600";
            var customerAccNo = "0972";
            var systemConfiguration = new SystemConfiguration
            {
                KidNumberTemplate = Constants.KID_TEMPLATE_TRUCKTECH,
                CustomerNumberForKidNumberGeneration = 972
            };

            // Act
            var result = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNo, systemConfiguration);

            // Assert
            Assert.Equal("9097200112600003", result);
        }

        [Fact]
        public void CreateInvoiceKIDNumber_ShouldReturnDefaultKIDNumber_WhenTemplateIsNotRecognized()
        {
            // Arrange
            var invoiceNumber = "112600";
            var customerAccNo = "0972";
            var systemConfiguration = new SystemConfiguration
            {
                KidNumberTemplate = -1
            };

            // Act
            var result = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNo, systemConfiguration);

            // Assert
            Assert.Equal("11260015", result);
        }


        [Fact]
        public void CreateKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits_ShouldReturnCorrectKIDNumber_WhenInputsAreValid()
        {
            // Arrange
            var invoiceNumber = "12491";
            var customerAccNo = "50197";

            // Act
            var result = InvokeCreateKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits(invoiceNumber, customerAccNo);

            // Assert
            Assert.Equal("05019700124915", result); // Expected result with check digit
        }

        [Fact]
        public void CreateKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits_ShouldReturnCorrectKIDNumber_WhenInvoiceNumberIsEmpty()
        {
            // Arrange
            var invoiceNumber = "";
            var customerAccNo = "123456";

            // Act
            var result = InvokeCreateKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits(invoiceNumber, customerAccNo);

            // Assert
            Assert.Equal("12345600000009", result); // Expected result with check digit
        }

        [Fact]
        public void CreateKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits_ShouldReturnCorrectKIDNumber_WhenCustomerAccNoIsNull()
        {
            // Arrange
            var invoiceNumber = "1234567";
            var customerAccNo = "";

            // Act
            var result = InvokeCreateKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits(invoiceNumber, customerAccNo);

            // Assert
            Assert.Equal("00000012345674", result); // Expected result with check digit
        }

        private string InvokeCreateKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits(string invoiceNumber, string customerAccNo)
        {
            // Use reflection to invoke the private method
            var method = typeof(InvoiceHelper).GetMethod("createKid_CustomerNum6_InvoiceNum7_CheckDigit_14Digits", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return (string)method.Invoke(null, new object[] { invoiceNumber, customerAccNo });
        }

        [Fact]
        public void CreateKid_For_GronnEnergy_template()
        {
            // Arrange
            var invoiceNumber = "31143";
            var customerAccNo = "32037";

            // Act
            var result = Invoke_GronnEnergi_KID_Template(invoiceNumber, customerAccNo);

            // Assert
            Assert.Equal("0790320370311439", result); // Expected result with check digit
        }

        private string Invoke_GronnEnergi_KID_Template(string invoiceNumber, string customerAccNo)
        {
            // Use reflection to invoke the private method
            var method = typeof(InvoiceHelper).GetMethod("createKidForGronnEnergiTemplate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return (string)method.Invoke(null, new object[] { invoiceNumber, customerAccNo });
        }
    }
}
