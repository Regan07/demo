using Avalia.Urdal.API.Helpers;
using Xunit;

namespace Avalia.Urdal.Test
{
    public class CommonHelperFunctions
    {
        [Fact]
        public void TestParseIntTrue()
        {
            int value = CommonHelper.ParseStringToInt("3432323");
            Assert.True(value != 0);
        }

        [Fact]
        public void TestParseIntFalse()
        {
            int value = CommonHelper.ParseStringToInt("3432323Withtext");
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