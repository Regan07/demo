using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Avalia.Urdal.Test
{
    public class InvoiceFuntions
    {
        private readonly string customerAccNo = string.Empty;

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
    }
}
