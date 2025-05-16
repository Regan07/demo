using Avalia.Urdal.API.Helpers;
using Xunit;
using System.Reflection;
using HtmlAgilityPack;


namespace Avalia.Urdal.Test
{
    public class MailSenderTests
    {
        [Fact]
        public void AddMissingAltAttributesToImages_ShouldAddAltToImagesWithoutAlt()
        {
            string inputHtml = @"
            <html><body>
                <img src='img1.png'>
                <img src='img2.png' alt='existing'>
                <p>Text</p>
                <img src='img3.png'>
            </body></html>";

            var method = typeof(MailSender).GetMethod("addMissingAltAttributesToImages", BindingFlags.NonPublic | BindingFlags.Static);

            Assert.NotNull(method);

            var result = (string)method.Invoke(null, new object[] { inputHtml });

            var doc = new HtmlDocument();
            doc.LoadHtml(result);

            var imgNodes = doc.DocumentNode.SelectNodes("//img");

            // Assert: all <img> tags must have an "alt" attribute
            Assert.NotNull(imgNodes); // there are <img> tags
            Assert.All(imgNodes, node => Assert.NotNull(node.Attributes["alt"]));
        }
    }
}
