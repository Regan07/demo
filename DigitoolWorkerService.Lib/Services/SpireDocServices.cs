using DigitoolService.Lib;
using DigitoolService.Lib.Model;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Pdf;
using Spire.Pdf.Graphics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Text.RegularExpressions;

namespace Avalia.Urdal.API.Services
{
    public class SpireDocServices
    {
        string[] images = new string[] { ".jpg", ".png", ".jpeg", ".tiff", ".bmp" };
        string[] docs = new string[] { ".doc", ".docx" };
        string txt = ".txt";
        string[] excels = new string[] { ".xls", ".xlsx" };

        public SpireDocServices()
        {
            //_hostingEnvironment = hostingEnvironment;
        }

        //public List<string> ExtractPlaceHolders(string docPath)
        //{
        //    var extension = Path.GetExtension(docPath).ToLower();
        //    List<string> placeHolders = new List<string>();
        //    Regex regex = new Regex(@"\{.*?\}");

        //    if (excels.Contains(extension))
        //    {
        //        FileInfo file = new FileInfo(docPath);
        //        using (ExcelPackage package = new ExcelPackage(file))
        //        {
        //            var workSheet = package.Workbook.Worksheets[0];

        //            var matchingCells = workSheet.Cells.Where(cell => regex.IsMatch(cell.Value != null ? cell.Value.ToString() : String.Empty)).ToList();
        //            matchingCells.ForEach(cell =>
        //            {
        //                var content = cell.Value.ToString();//.Replace("{", string.Empty).Replace("}", string.Empty);
        //                //placeHolders.Add(value);
        //                MatchCollection matches = regex.Matches(content);
        //                if (matches != null)
        //                {
        //                    foreach (var item in matches)
        //                    {
        //                        var value = item.ToString().Replace("{", string.Empty).Replace("}", string.Empty);
        //                        placeHolders.Add(value);
        //                    }
        //                }
        //            });

        //        }

        //    }
        //    else
        //    {

        //        //string rootPath = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
        //        // Directory.GetParent(_hostingEnvironment.WebRootPath).FullName;
        //        //Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");

        //        string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
        //        Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
        //        Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
        //        Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

        //        Document document = new Document(docPath);
        //        //Initialzie StringBuilder Instance
        //        StringBuilder sb = new StringBuilder();

        //        //Extract Text from Word and Save to StringBuilder Instance
        //        foreach (Section section in document.Sections)
        //        {
        //            if (section.HeadersFooters != null)
        //            {
        //                foreach (HeaderFooter item in section.HeadersFooters)
        //                {
        //                    if (item.Tables != null && item.Tables.Count > 0)
        //                    {
        //                        foreach (Table table in item.Tables)
        //                        {
        //                            foreach (TableRow row in table.Rows)
        //                            {
        //                                foreach (TableCell cell in row.Cells)
        //                                {
        //                                    foreach (Paragraph paragraph in cell.Paragraphs)
        //                                    {
        //                                        sb.AppendLine(paragraph.Text);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }

        //                    foreach (Paragraph paragraph in item.Paragraphs)
        //                    {
        //                        sb.AppendLine(paragraph.Text);
        //                    }
        //                }
        //            }

        //            foreach (Table table in section.Tables)
        //            {
        //                foreach (TableRow row in table.Rows)
        //                {
        //                    foreach (TableCell cell in row.Cells)
        //                    {
        //                        foreach (Paragraph paragraph in cell.Paragraphs)
        //                        {
        //                            sb.AppendLine(paragraph.Text);
        //                        }
        //                    }
        //                }
        //            }
        //            foreach (Paragraph paragraph in section.Paragraphs)
        //            {
        //                sb.AppendLine(paragraph.Text);
        //            }
        //        }
        //        string content = sb.ToString();
        //        MatchCollection matches = regex.Matches(content);
        //        if (matches != null)
        //        {
        //            foreach (var item in matches)
        //            {
        //                var value = item.ToString().Replace("{", string.Empty).Replace("}", string.Empty);
        //                placeHolders.Add(value);
        //            }
        //        }
        //    }

        //    //placeHolders = content.Split().Where(x => x.StartsWith("{") && x.EndsWith("}"))
        //    //    .Select(x => x.Replace("{", string.Empty).Replace("}", string.Empty))
        //    //    .ToList();

        //    return placeHolders;
        //}

        //public void ReplacePdfPlaceholdersWithValues(string pdfPath, Dictionary<string, object> properties)
        //{
        //    string rootPath = Directory.GetParent(Directory.GetCurrentDirectory()).FullName; // Directory.GetParent(_hostingEnvironment.WebRootPath).FullName;
        //    Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");

        //    PdfDocument doc = new PdfDocument();
        //    doc.LoadFromFile(pdfPath);

        //    foreach (var item in properties)
        //    {
        //        var index = 0;
        //        foreach (var page in doc.Pages)
        //        {
        //            var findText = "{" + item.Key + "}";
        //            var newText = item.Value != null ? item.Value.ToString() : string.Empty;
        //            PdfPageBase pageObj = doc.Pages[index];

        //            PdfTextFindCollection collection = pageObj.FindText(findText, TextFindParameter.IgnoreCase);
        //            //Creates a brush
        //            PdfBrush brush = new PdfSolidBrush(Color.Black);
        //            //Defines a font

        //            RectangleF rec;
        //            foreach (PdfTextFind find in collection.Finds)
        //            {
        //                var fontProps = find.OriginalFontName.Split("+");
        //                var fontName = fontProps[1];
        //                // Gets the bound of the found text in page
        //                rec = find.Bounds;
        //                PdfTrueTypeFont font = new PdfTrueTypeFont(new Font(fontName, find.Size.Height, FontStyle.Regular));
        //                float sub = (font.Height - rec.Height) / 2;
        //                rec.Height = font.Height;
        //                rec.Y = rec.Y - sub;
        //                pageObj.Canvas.DrawRectangle(PdfBrushes.White, rec);
        //                pageObj.Canvas.DrawString(newText, font, brush, rec);
        //            }

        //            index++;

        //        }
        //    }

        //    doc.SaveToFile(pdfPath);
        //}

        public void ReplaceDocPlaceholdersWithValues(string docPath, Dictionary<string, object> properties)
        {
            // string rootPath = Directory.GetParent(Directory.GetCurrentDirectory()).FullName; // Directory.GetParent(_hostingEnvironment.WebRootPath).FullName;
            // Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");

            string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            Document newDocument = new Document(docPath);
            foreach (var item in properties)
            {
                newDocument.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty, false, true);
            }
            newDocument.SaveToFile(docPath);
        }

        public string ConvertFileToPdf(string filePath, string pdfPath)
        {
            //string currentPath = Directory.GetCurrentDirectory();
            //Spire.License.LicenseProvider.SetLicenseFileFullPath(currentPath + "/license.elic.xml");

            string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            if (File.Exists(filePath))
            {
                var extension = Path.GetExtension(filePath).ToLower();
                if (images.Contains(extension))
                {
                    pdfPath = ConvertImageToPdf(filePath, pdfPath);
                }
                else if (docs.Contains(extension))
                {
                    //word doc
                    pdfPath = ConvertDocToPdf(filePath, pdfPath);
                }
                else if (txt.Equals(extension))
                {
                    //text
                    pdfPath = ConvertTextToPdf(filePath, pdfPath);
                }
                else if (excels.Contains(extension))
                {
                    throw new Exception("Sorry, No conversion for excel is available at the moment!");
                    //excel
                    //pdfPath = ConvertExcelToPdf(filePath, pdfPath);
                }

            }
            return pdfPath;
        }

        private string ConvertImageToPdf(string file, string pdfPath)
        {
            // Create a pdf document with a section and page added.
            PdfDocument doc = new PdfDocument();
            PdfSection section = doc.Sections.Add();
            PdfPageBase page = doc.Pages.Add();

            //Load a tiff image from system
            var inputImage = NormalizeOrientation(file);
            var imageStream = ImageToStream(inputImage, file);
            PdfImage image = PdfImage.FromStream(imageStream);
            //Set image display location and size in PDF
            float widthFitRate = image.PhysicalDimension.Width / page.Canvas.ClientSize.Width;
            float heightFitRate = image.PhysicalDimension.Height / page.Canvas.ClientSize.Height;
            float fitRate = Math.Max(widthFitRate, heightFitRate);
            float fitWidth = image.PhysicalDimension.Width / fitRate;
            float fitHeight = image.PhysicalDimension.Height / fitRate;
            page.Canvas.DrawImage(image, 30, 30, fitWidth, fitHeight);

            //save and launch the file
            doc.SaveToFile(pdfPath);
            doc.Close();
            return pdfPath;
        }

        private string ConvertTextToPdf(string file, string pdfPath)
        {
            string text = File.ReadAllText(file);
            PdfDocument doc = new PdfDocument();
            PdfSection section = doc.Sections.Add();
            PdfPageBase page = section.Pages.Add();
            PdfFont font = new PdfFont(PdfFontFamily.Helvetica, 11);
            PdfStringFormat format = new PdfStringFormat();
            format.LineSpacing = 20f;
            PdfBrush brush = PdfBrushes.Black;
            PdfTextWidget textWidget = new PdfTextWidget(text, font, brush);
            float y = 0;
            PdfTextLayout textLayout = new PdfTextLayout();
            textLayout.Break = PdfLayoutBreakType.FitPage;
            textLayout.Layout = PdfLayoutType.Paginate;
            RectangleF bounds = new RectangleF(new PointF(0, y), page.Canvas.ClientSize);
            textWidget.StringFormat = format;
            textWidget.Draw(page, bounds, textLayout);
            doc.SaveToFile(pdfPath, Spire.Pdf.FileFormat.PDF);
            return pdfPath;
        }

        private string ConvertDocToPdf(string file, string pdfPath)
        {
            Document document = new Document();
            document.LoadFromFile(file);

            //Convert Word to PDF
            document.SaveToFile(pdfPath, Spire.Doc.FileFormat.PDF);
            return pdfPath;
        }

        //private string ConvertExcelToPdf(string file, string pdfPath)
        //{
        //    // load Excel file
        //    Workbook workbook = new Workbook();
        //    workbook.LoadFromFile(file);
        //    workbook.SaveToFile(pdfPath, Spire.Xls.FileFormat.PDF);
        //    return pdfPath;
        //}

        public Image NormalizeOrientation(string imagePath) // Image image
        {
            Image image = Image.FromFile(imagePath);
            if (Array.IndexOf(image.PropertyIdList, 274) > -1) // 274 - ExifOrientationTagId
            {
                int orientation;

                orientation = image.GetPropertyItem(274).Value[0]; // 274 - ExifOrientationTagId

                if (orientation >= 1 && orientation <= 8)
                {
                    switch (orientation)
                    {
                        case 2:
                            image.RotateFlip(RotateFlipType.RotateNoneFlipX);
                            break;
                        case 3:
                            image.RotateFlip(RotateFlipType.Rotate180FlipNone);
                            break;
                        case 4:
                            image.RotateFlip(RotateFlipType.Rotate180FlipX);
                            break;
                        case 5:
                            image.RotateFlip(RotateFlipType.Rotate90FlipX);
                            break;
                        case 6:
                            image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                            break;
                        case 7:
                            image.RotateFlip(RotateFlipType.Rotate270FlipX);
                            break;
                        case 8:
                            image.RotateFlip(RotateFlipType.Rotate270FlipNone);
                            break;
                    }

                    image.RemovePropertyItem(274); // 274 - ExifOrientationTagId
                }
            }
            return image;
        }

        public MemoryStream ImageToStream(Image image, string filePath)
        {
            try
            {
                var stream = new MemoryStream();
                image.Save(stream, GetImageFormat(filePath));
                stream.Position = 0;
                return stream;
            }
            catch
            {
                throw new Exception($"Something went wrong during image conversion to pdf!");
            }
        }
        public ImageFormat GetImageFormat(string path)
        {
            Image img = Image.FromFile(path);
            if (img.RawFormat.Equals(ImageFormat.Jpeg))
                return ImageFormat.Jpeg;
            if (img.RawFormat.Equals(ImageFormat.Bmp))
                return ImageFormat.Bmp;
            if (img.RawFormat.Equals(ImageFormat.Png))
                return ImageFormat.Png;
            if (img.RawFormat.Equals(ImageFormat.Emf))
                return ImageFormat.Emf;
            if (img.RawFormat.Equals(ImageFormat.Exif))
                return ImageFormat.Exif;
            if (img.RawFormat.Equals(ImageFormat.Gif))
                return ImageFormat.Gif;
            if (img.RawFormat.Equals(ImageFormat.Icon))
                return ImageFormat.Icon;
            if (img.RawFormat.Equals(ImageFormat.MemoryBmp))
                return ImageFormat.MemoryBmp;
            if (img.RawFormat.Equals(ImageFormat.Tiff))
                return ImageFormat.Tiff;
            else return ImageFormat.Wmf;
        }

        public bool RemoveDocHeaderFooter(string filePath, bool removeHeader = true, bool removeFooter = true)
        {
            //string rootPath = Directory.GetParent(Directory.GetCurrentDirectory()).FullName; // Directory.GetParent(_hostingEnvironment.WebRootPath).FullName;
            //Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");

            string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            Document document = new Document(filePath);
            Section section = document.Sections[0];

            if (removeHeader)
            {
                // Remove the header for all the pages.
                section.HeadersFooters.Header.ChildObjects.Clear();
            }

            if (removeFooter)
            {
                section.HeadersFooters.Footer.ChildObjects.Clear();
            }

            document.SaveToFile(filePath, Spire.Doc.FileFormat.Docx2013);

            return true;
        }

        public bool RemoveDocFooters(string filePath)
        {
            // string rootPath = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
            // Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");

            string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            Document document = new Document(filePath);
            Section section = document.Sections[0];

            section.HeadersFooters.Footer.ChildObjects.Clear();

            document.SaveToFile(filePath, Spire.Doc.FileFormat.Docx2013);

            return true;
        }

        public bool ReplaceHeaderFooterFromAnotherDoc(string sourcePath, string targetPath, bool replaceHeader = true, bool replaceFooter = true)
        {
            //string rootPath = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
            //Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");

            string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            Document sourceDocument = new Document(sourcePath);
            Section sourceSection = sourceDocument.Sections[0];

            Document targetDocument = new Document(targetPath);
            Section targetSection = targetDocument.Sections[0];

            targetSection.PageSetup.DifferentOddAndEvenPagesHeaderFooter = false;
            targetSection.PageSetup.DifferentFirstPageHeaderFooter = false;

            if (replaceHeader)
            {
                // Removes all child objects in odd Headers.
                targetSection.HeadersFooters.Header.ChildObjects.Clear();

                HeaderFooter sourceDefaultHeader = sourceSection.HeadersFooters.Header;
                HeaderFooter sourceFirstPageHeader = sourceSection.HeadersFooters.FirstPageHeader;
                HeaderFooter sourceOddHeader = sourceSection.HeadersFooters.OddHeader;
                HeaderFooter sourceEvenHeader = sourceSection.HeadersFooters.EvenHeader;

                HeaderFooter targetFirstPageHeader = targetSection.HeadersFooters.FirstPageHeader;
                HeaderFooter targetOddHeader = targetSection.HeadersFooters.OddHeader;
                HeaderFooter targetEvenHeader = targetSection.HeadersFooters.EvenHeader;

                if (sourceSection.PageSetup.DifferentOddAndEvenPagesHeaderFooter)
                {
                    // Specify that the current section has a different header/footer for the odd & even pages.
                    targetSection.PageSetup.DifferentOddAndEvenPagesHeaderFooter = true;

                    foreach (DocumentObject obj in sourceOddHeader.ChildObjects)
                    {
                        targetOddHeader.ChildObjects.Add(obj.Clone());
                    }

                    foreach (DocumentObject obj in sourceEvenHeader.ChildObjects)
                    {
                        targetEvenHeader.ChildObjects.Add(obj.Clone());
                    }

                }
                else
                {
                    foreach (Section section in targetDocument.Sections)
                    {
                        foreach (DocumentObject obj in sourceDefaultHeader.ChildObjects)
                        {
                            section.HeadersFooters.Header.ChildObjects.Add(obj.Clone());
                        }
                    }
                }

                if (sourceSection.PageSetup.DifferentFirstPageHeaderFooter)
                {
                    // Specify that the current section has a different header/footer for the first page.
                    targetSection.PageSetup.DifferentFirstPageHeaderFooter = true;

                    foreach (DocumentObject obj in sourceFirstPageHeader.ChildObjects)
                    {
                        targetFirstPageHeader.ChildObjects.Add(obj.Clone());
                    }
                }
            }

            if (replaceFooter)
            {

                targetSection.HeadersFooters.Footer.ChildObjects.Clear();

                HeaderFooter sourceDefaultFooter = sourceSection.HeadersFooters.Footer;
                HeaderFooter sourceFirstPageFooter = sourceSection.HeadersFooters.FirstPageFooter;
                HeaderFooter sourceOddFooter = sourceSection.HeadersFooters.OddFooter;
                HeaderFooter sourceEvenFooter = sourceSection.HeadersFooters.EvenFooter;

                HeaderFooter targetFirstPageFooter = targetSection.HeadersFooters.FirstPageFooter;
                HeaderFooter targetOddFooter = targetSection.HeadersFooters.OddFooter;
                HeaderFooter targetEvenFooter = targetSection.HeadersFooters.Footer;

                if (sourceSection.PageSetup.DifferentOddAndEvenPagesHeaderFooter)
                {
                    // Specify that the current section has a different header/footer for the odd & even pages.
                    targetSection.PageSetup.DifferentOddAndEvenPagesHeaderFooter = true;

                    foreach (DocumentObject obj in sourceOddFooter.ChildObjects)
                    {
                        targetOddFooter.ChildObjects.Add(obj.Clone());
                    }

                    foreach (DocumentObject obj in sourceEvenFooter.ChildObjects)
                    {
                        targetEvenFooter.ChildObjects.Add(obj.Clone());
                    }

                }
                else
                {
                    foreach (Section section in targetDocument.Sections)
                    {
                        foreach (DocumentObject obj in sourceDefaultFooter.ChildObjects)
                        {
                            section.HeadersFooters.Footer.ChildObjects.Add(obj.Clone());
                        }
                    }
                }

                if (sourceSection.PageSetup.DifferentFirstPageHeaderFooter)
                {
                    // Specify that the current section has a different header/footer for the first page.
                    targetSection.PageSetup.DifferentFirstPageHeaderFooter = true;

                    foreach (DocumentObject obj in sourceFirstPageFooter.ChildObjects)
                    {
                        targetFirstPageFooter.ChildObjects.Add(obj.Clone());
                    }
                }
            }

            targetDocument.SaveToFile(targetPath, Spire.Doc.FileFormat.Docx2013);

            return true;
        }

        public bool UpdateDocumentWithValues(string filePath, Dictionary<string, object> properties, List<SharePointField> sharePointFields)
        {
            // string rootPath = Directory.GetParent(Directory.GetCurrentDirectory()).FullName; // Directory.GetParent(_hostingEnvironment.WebRootPath).FullName;
            // Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");

            string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            Document document = new Document(filePath);

            var variables = document.Variables;

            bool needToSaveDocBeforeUpdatingVariable = false;
            Dictionary<string, object> availableVariables = new Dictionary<string, object>();
            foreach (var item in properties)
            {
                bool variableExists = false;
                if (variables != null && variables.Count > 0)
                {

                    for (int i = 0; i < variables.Count; i++)
                    {
                        var key = variables.GetNameByIndex(i);
                        if (key == item.Key)
                        {
                            variableExists = true;
                        }
                    }
                    /*foreach (KeyValuePair<string, string> variable in variables)
                    {
                        if(variable.Key == item.Key)
                        {
                            variableExists = true;
                        }
                    }*/
                }
                Log.Info($"variables exist : { variableExists.ToString() }");
                //if(!variableExists)
                //{
                //then need to look for the placeholder and replace it with variable
                string placeHolder = "{" + item.Key + "}";
                var textSections = document.FindAllString(placeHolder, true, true);
                if (textSections != null)
                {
                    foreach (var textSec in textSections)
                    {
                        var range = textSec.GetAsOneRange();
                        var currentPara = range.OwnerParagraph;
                        int index = currentPara.ChildObjects.IndexOf(range);

                        if (variableExists)
                        {
                            Log.Info($"variable found with name {item.Key} already, so removing it");
                            //if also the variable was found then try delete it
                            variables.Remove(item.Key);
                        }

                        Paragraph temPara = new Paragraph(document);
                        temPara.AppendField($"{item.Key}", FieldType.FieldDocVariable);

                        foreach (DocumentObject documentObject in temPara.ChildObjects)
                        {
                            currentPara.ChildObjects.Insert(index, documentObject.Clone());
                            index++;
                        }
                        currentPara.ChildObjects.Remove(range);
                        variableExists = true;
                        needToSaveDocBeforeUpdatingVariable = true;
                    }
                }
                //}

                if (variableExists)
                {
                    availableVariables.Add(item.Key, item.Value);
                }
            }

            if (needToSaveDocBeforeUpdatingVariable)
            {
                document.SaveToFile(filePath, Spire.Doc.FileFormat.Docx2013);

                var newDoc = new Document(filePath);
                foreach (var item in availableVariables)
                {
                    if (item.Value != null)
                    {
                        var prop = sharePointFields.FirstOrDefault(x => x.Name == item.Key);
                        if (prop != null && prop.Type == (int)SharePointFieldType.User && prop.Users != null && prop.Users.Any())
                        {
                            var userObj = prop.Users.FirstOrDefault(x => x.Id == item.Value.ToString());
                            if (userObj != null)
                            {
                                newDoc.Variables[item.Key] = userObj.Name;
                            }
                        }
                        else
                        {
                            newDoc.Variables[item.Key] = item.Value.ToString();
                        }
                    }
                }
                newDoc.IsUpdateFields = true;
                // //Save the result document
                newDoc.SaveToFile(filePath, Spire.Doc.FileFormat.Docx2013);
            }
            else
            {
                foreach (var item in availableVariables)
                {
                    if (item.Value != null)
                    {
                        var prop = sharePointFields.FirstOrDefault(x => x.Name == item.Key);
                        if (prop != null && prop.Users != null && prop.Users.Count > 0)
                        {
                            var userObj = prop.Users.FirstOrDefault(x => x.Id == item.Value.ToString());
                            if (userObj != null)
                            {
                                document.Variables[item.Key] = userObj.Name;
                            }
                        }
                        else
                        {
                            document.Variables[item.Key] = item.Value.ToString();
                        }
                    }
                }

                //Update fields in the document
                document.IsUpdateFields = true;
                // //Save the result document
                document.SaveToFile(filePath, Spire.Doc.FileFormat.Docx2013);
            }

            return true;
        }
    }
}
