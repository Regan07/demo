using Avalia.Urdal.API.Helpers;
using Xunit;

namespace Avalia.Urdal.Test
{
    public class CommonHelperFunctions
    {
        [Fact]
        public void TestParseIntTrue()
        {
            int value = 0;
            CommonHelper.ParseInt("3432323", out value);
            Assert.True(value != 0);
        }

        [Fact]
        public void TestParseIntFalse()
        {
            int value = 0;
            CommonHelper.ParseInt("3432323Withtext", out value);
            Assert.True(value == 0);
        }

        [Fact]
        public void GetFirstAndLastNameFromName()
        {
            string name = "Ruban Felix Joshva";
            string firstName = string.Empty;
            string lastName = string.Empty;
            CommonHelper.GetFirstAndLastNameFromName(name, out firstName, out lastName);
            bool result = false;
            if (firstName == "Ruban" && lastName == "Felix Joshva")
            {
                result = true;
            }
            Assert.True(result);
        }

        [Fact]
        public void GetFirstAndLastNameFromName_2()
        {
            string name = "Ruban ";
            string firstName = string.Empty;
            string lastName = string.Empty;
            CommonHelper.GetFirstAndLastNameFromName(name, out firstName, out lastName);
            bool result = false;
            if (firstName == "Ruban" && lastName == string.Empty)
            {
                result = true;
            }
            Assert.True(result);
        }
    }
}