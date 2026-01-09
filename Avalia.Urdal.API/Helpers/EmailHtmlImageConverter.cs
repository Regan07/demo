using HtmlAgilityPack;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Avalia.Urdal.API.Helpers
{
    public static class EmailHtmlImageConverter
    {
        public static string ConvertImagesToEmailSafeHtml(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return html;

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // 1️⃣ Collect ALL candidate image nodes first
            var imageTargets = new List<(HtmlNode img, HtmlNode replaceNode, string align)>();

            // A. <figure><img/></figure> - ONLY with image_resized class
            var figures = doc.DocumentNode
                            .SelectNodes("//figure[.//img[contains(@class,'image_resized')] or contains(@class,'image_resized')]")
                            ?.ToList();

            if (figures != null)
            {
                foreach (var figure in figures)
                {
                    var img = figure.SelectSingleNode(".//img");
                    if (img == null) continue;

                    imageTargets.Add((
                        img,
                        figure,                    // replace whole figure
                        ExtractAlignment(figure)
                    ));
                }
            }

            // B. Standalone <img> with image_resized class (CKEditor output)
            var imgs = doc.DocumentNode
                .SelectNodes("//img[not(ancestor::figure)][contains(@class, 'image_resized')]")
                ?.ToList();

            if (imgs != null)
            {
                foreach (var img in imgs)
                {
                    // Skip images already inside email-safe tables (logos, headers)
                    if (img.Ancestors("table").Any(t => t.GetAttributeValue("data-email-image", "") == "true"))
                    {
                        continue;
                    }

                    imageTargets.Add((
                        img,
                        img,                       // replace only the img
                        ExtractAlignment(img)
                    ));
                }
            }

            // 2️⃣ Replace safely (DOM mutation happens HERE only)
            foreach (var target in imageTargets)
            {
                ReplaceWithEmailSafeImage(
                    target.img,
                    target.replaceNode,
                    target.align
                );
            }

            return doc.DocumentNode.OuterHtml;
        }

        private static void ReplaceWithEmailSafeImage(HtmlNode img, HtmlNode replaceNode, string align)
        {
            var src = img.GetAttributeValue("src", null);
            if (string.IsNullOrEmpty(src))
                return;

            var width = ExtractWidth(img) ?? ExtractWidth(replaceNode)  ?? "300";
            width = CapWidth(width, 600); // email-safe max width

            var alt = img.GetAttributeValue("alt", "Image");

            var tableHtml = $@"<table data-email-image=""true"" role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"">
                                  <tr>
                                    <td align=""{align}"" style=""padding:10px 0;"">
                                      <img src=""{src}""
                                           alt=""{alt}""
                                           width=""{width}""
                                           style=""display:block;
                                                  border:0;
                                                  outline:none;
                                                  text-decoration:none;
                                                  width:{width}px;
                                                  -ms-interpolation-mode:bicubic;"" />
                                    </td>
                                  </tr>
                                </table>".Trim();

            var tableNode = HtmlNode.CreateNode(tableHtml);
            replaceNode.ParentNode.ReplaceChild(tableNode, replaceNode);
        }

        private static string ExtractAlignment(HtmlNode node)
        {
            if (node == null)
            {
                return "left"; // default browser behavior
            }

            var classAttr = node.GetAttributeValue("class", "");
            var styleAttr = node.GetAttributeValue("style", "");

            if (classAttr.Contains("image-style-align-right") || styleAttr.Contains("float:right"))
            {
                return "right";
            }

            if (classAttr.Contains("image-style-align-center"))
            {
                return "center";
            }

            if (classAttr.Contains("image-style-align-left") || styleAttr.Contains("float:left"))
            {
                return "left";
            }

            if (styleAttr.Contains("text-align:center")) 
            {
                return "center";
            }

            return "left";
        }

        private static string ExtractWidth(HtmlNode img)
        {
            var width = img.GetAttributeValue("width", null);
            if (!string.IsNullOrEmpty(width))
                return width;

            var style = img.GetAttributeValue("style", "");
            var match = Regex.Match(style, @"width\s*:\s*(\d+)px", RegexOptions.IgnoreCase);

            return match.Success ? match.Groups[1].Value : null;
        }

        private static string CapWidth(string width, int max)
        {
            if (!int.TryParse(width, out var w))
                return width;

            return w > max ? max.ToString() : width;
        }

    }
}
