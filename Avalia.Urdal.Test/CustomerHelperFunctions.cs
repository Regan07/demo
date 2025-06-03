using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.IO;
using System;
using Xunit;
using System.Threading.Tasks;
using System.Text;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.Test
{
    public class CustomerHelperFunctions
    {
        [Fact]
        public void TestGetNextCustomerNumber_DefaultStart()
        {
            var result = CustomerHelper.GetNextCustomerNumber(
                "sometenantdomain",
                new List<string>(),
                new List<DTO_CustomerSimplifiedModelWithCustomNumber>(),
                null
            );
            Assert.Equal(200001, result);
        }

        [Fact]
        public void TestGetNextCustomerNumber_ShopboxIntegration()
        {
            var result = CustomerHelper.GetNextCustomerNumber(
                "sometenantdomain",
                new List<string> { Integrations.SHOPBOX },
                new List<DTO_CustomerSimplifiedModelWithCustomNumber>(),
                null
            );
            Assert.Equal(12001, result);
        }

        [Fact]
        public void TestGetNextCustomerNumber_OpencartIntegration()
        {
            var result = CustomerHelper.GetNextCustomerNumber(
                "sometenantdomain", 
                new List<string> { Integrations.OPENCART },
                new List<DTO_CustomerSimplifiedModelWithCustomNumber>(),
                null
            );
            Assert.Equal(12001, result);
        }

        [Fact]
        public void TestGetNextCustomerNumber_ScanliftDomain()
        {
            var result = CustomerHelper.GetNextCustomerNumber(
                "scanlift",
                new List<string>(),
                new List<DTO_CustomerSimplifiedModelWithCustomNumber>(),
                null
            );
            Assert.Equal(16001, result);
        }

        [Fact]
        public void TestGetNextCustomerNumber_PowermecDomain()
        {
            var result = CustomerHelper.GetNextCustomerNumber(
                "powermec_no",
                new List<string>(),
                new List<DTO_CustomerSimplifiedModelWithCustomNumber>(),
                null
            );
            Assert.Equal(31001, result);
        }

        [Fact]
        public void TestGetNextCustomerNumber_UrdklimaDomain()
        {
            var result = CustomerHelper.GetNextCustomerNumber(
                "urdklima_no",
                new List<string>(),
                new List<DTO_CustomerSimplifiedModelWithCustomNumber>(),
                null
            );
            Assert.Equal(10001, result);
        }

        [Fact]
        public void TestGetNextCustomerNumber_WithExistingRecords()
        {
            var records = new List<DTO_CustomerSimplifiedModelWithCustomNumber> {
                new DTO_CustomerSimplifiedModelWithCustomNumber { Custom_Number = 200001 },
                new DTO_CustomerSimplifiedModelWithCustomNumber { Custom_Number = 200005 }
            };

            var result = CustomerHelper.GetNextCustomerNumber(
                "sometenantdomain",
                new List<string>(),
                records,
                null
            );
            Assert.Equal(200006, result);
        }

        [Fact]
        public void TestGetNextCustomerNumber_WithAutoGenerateNumber()
        {
            var autoGen = new AutoGenerateNumber { LastUsedCustomerNumber = 200010 };
            
            var result = CustomerHelper.GetNextCustomerNumber(
                "sometenantdomain",
                new List<string>(),
                new List<DTO_CustomerSimplifiedModelWithCustomNumber>(),
                autoGen
            );
            Assert.Equal(200011, result);
        }

        [Fact]
        public void TestGetParsedEnabledIntegrations_WithValidJson()
        {
            var integrations = new EnabledIntegration {
                Integrations = "[\"SHOPBOX\",\"OPENCART\"]"
            };

            var result = CustomerHelper.GetParsedEnabledIntegrations(integrations);
            
            Assert.Equal(2, result.Count);
            Assert.Contains("SHOPBOX", result);
            Assert.Contains("OPENCART", result);
        }

        [Fact]
        public void TestGetParsedEnabledIntegrations_WithNullInput()
        {
            var result = CustomerHelper.GetParsedEnabledIntegrations(null);
            
            Assert.Empty(result);
        }

        [Fact]
        public void TestGetParsedEnabledIntegrations_WithEmptyString()
        {
            var integrations = new EnabledIntegration {
                Integrations = ""
            };

            var result = CustomerHelper.GetParsedEnabledIntegrations(integrations);
            
            Assert.Empty(result);
        }
    }
}