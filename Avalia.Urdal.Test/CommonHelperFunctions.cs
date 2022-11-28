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


    }
}