using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using HtmlAgilityPack;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Shark.PdfConvert;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Helpers
{
    public static class CommonHelper
    {
        public static string RemoveEmptySpacesFromPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return string.Empty;
            }

            // Removes all whitespace (spaces, tabs, newlines, non-breaking spaces, etc.)
            return Regex.Replace(phone, @"\s+", "");
        }

        public static int GetDMSType(Tenant tenantObj)
        {
            int type = Constants.DMS_TYPE_SHAREPOINT;
            if (tenantObj.NotUsingSharePoint != null && (bool)tenantObj.NotUsingSharePoint)
            {
                type = Constants.DMS_TYPE_AZURE_SHARE;
            }
            return type;
        }

        public static string GetSystemLogoForHeaderContent(string systemLogo)
        {
            // FIXED: Outlook-compatible image without object-fit
            string systemLogTagContent = $@"
                <table data-email-image=""true""  width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin:0; padding:0;"">
                    <tr>
                        <td align=""center"" valign=""top"" style=""text-align:center; padding:20px 0;"">
                            <img src=""{systemLogo}""
                                    alt=""Company Logo""
                                    height=""100""
                                    style=""display:block; height:100px; width:auto; border:0; outline:none; text-decoration:none; -ms-interpolation-mode:bicubic; margin:0 auto;"" />
                        </td>
                    </tr>
                </table>";
            //
            return systemLogTagContent;
        }

        public static GlobalPhoneNumberModel SplitPhoneNumber(string phoneNumber)
        {
            var match = Regex.Match(phoneNumber, @"^\+(\d{1,3})[-\s]?(.+)$");

            if (!string.IsNullOrEmpty(phoneNumber) && match.Success)
            {
                return new GlobalPhoneNumberModel
                {
                    DialCode = "+" + match.Groups[1].Value, // Prepend '+' to the country code
                    PhoneNumber = match.Groups[2].Value.Replace(" ", "") // Remove spaces from the phone number
                };
            }

            return null;
        }

        public static string GetAzureBlobContainerName(string dbNamePrefix, string customerDomain)
        {
            // string dbNamePrefix = _configuration["DBNamePrefix"];
            // string customerDomain = _domain;
            if (customerDomain == "https___www_mklima_no_")//had to do this to fix for multikima tenant
            {
                customerDomain = "mklima-no";
            }
            string containerName = $"{dbNamePrefix}{customerDomain}";

            containerName = containerName.Replace("_", "-");

            return containerName;
        }

        public static bool IsValidMobileNumber(string mobileNumber)
        {
            if (string.IsNullOrWhiteSpace(mobileNumber))
            {
                return true; // Allow empty values (optional field)
            }

            string pattern = @"^([+]?)(?:[0-9] ?){4,14}[0-9]$";
            return Regex.IsMatch(mobileNumber, pattern);
        }

        public static string RgbaToHex(string rgba)
        {
            // Remove "rgba(" and ")" from the input string
            string trimmed = rgba.Replace("rgba(", "").Replace(")", "");

            // Split the string by comma
            string[] parts = trimmed.Split(',');

            // Parse the RGBA values
            int red = int.Parse(parts[0].Trim());
            int green = int.Parse(parts[1].Trim());
            int blue = int.Parse(parts[2].Trim());
            double alpha = double.Parse(parts[3].Trim());

            // Convert RGBA to Hex
            // Convert RGBA to Hex
            // Floor the alpha value after multiplication to ensure rounding down
            int alphaHex = (int)Math.Floor(alpha * 255);

            // Create hex string with proper formatting
            string hex = $"#{red:X2}{green:X2}{blue:X2}";

            return hex.ToLower(); // Convert to lowercase to match expected result
        }

        public static string ToHashHmac(string key, string message)
        {
            Encoding encoding = Encoding.UTF8;
            var keyByte = encoding.GetBytes(key);
            using (var hmacsha256 = new HMACSHA256(keyByte))
            {
                hmacsha256.ComputeHash(encoding.GetBytes(message));

                return ByteToString(hmacsha256.Hash);
            }
        }
        static string ByteToString(byte[] buff)
        {
            string sbinary = "";
            for (int i = 0; i < buff.Length; i++)
                sbinary += buff[i].ToString("X2"); /* hex format */
            return sbinary;
        }
        public static string GetSQLDateTime(DateTime date)
        {
            string sqlFormattedDate = date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return sqlFormattedDate;
        }

        public static int DateTimeToUnixTimeStamp(DateTime dateTime)
        {
            // Unix timestamp is seconds past epoch
            DateTimeOffset dto = new DateTimeOffset(dateTime);
            var unixTime = (int)dto.ToUnixTimeSeconds();

            return unixTime;
        }

        public static DateTime TrimMilliseconds(DateTime dt)
        {
            return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second, 0, dt.Kind);
        }

        public static int GetIso8601WeekOfYear(DateTime time)
        {
            DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }

            // Return the week of our adjusted day
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }
        /* Get WeekNumbers Count of the year */
        public static int GetLastIso8601WeekNumberOfYear(int year)
        {
            DateTime lastDayOfYear = new DateTime(year, 12, 31);
            // Find the last Thursday of the year or the day itself if it's a Thursday
            while (lastDayOfYear.DayOfWeek != DayOfWeek.Thursday)
            {
                lastDayOfYear = lastDayOfYear.AddDays(-1);
            }

            // Get the week number for this date
            Calendar calendar = CultureInfo.InvariantCulture.Calendar;
            int weekNumber = calendar.GetWeekOfYear(lastDayOfYear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return weekNumber;
        }
        /**/
        public static List<DateTime> GetAllBetweenDates(DateTime start, DateTime end)
        {
            var dates = new List<DateTime>();

            for (var dt = start; dt <= end; dt = dt.AddDays(1))
            {
                dates.Add(dt);
            }
            return dates;
        }

        public static int GetWeekNumber(DateTime date)
        {
            Calendar calendar = CultureInfo.InvariantCulture.Calendar;
            int weekNumber = calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return weekNumber;
        }

        public static int GetNumberOfMonths(DateTime startDate, DateTime endDate)
        {
            // Calculate the difference in months between the two dates.
            int monthsBetween = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month);

            // Check if the endDate is the last day of the month.
            var lastDayOfEndMonth = new DateTime(endDate.Year, endDate.Month, 1).AddMonths(1).AddDays(-1);

            // If the endDate is the last day of the month, count it as a full month.
            bool isEndDateLastDayOfMonth = endDate == lastDayOfEndMonth;

            //calculate the months in between
            if (startDate.Day == 1 && endDate.Day == DateTime.DaysInMonth(endDate.Year, endDate.Month))
            {
                monthsBetween++;
            }

            return monthsBetween;
        }

        public static decimal GetNOKPriceWithExchangeRate(decimal exchangeRate, decimal price)
        {
            if (exchangeRate != 1 && exchangeRate != 0)
            {
                price = price * exchangeRate;

                price = Math.Round(price, 2, MidpointRounding.AwayFromZero);
            }

            return price;
        }

        public static decimal CalculateAmountInclVat(decimal amount, decimal vatPercentage)
        {
            if (amount == 0) return 0;
            if (vatPercentage == 0) return amount;
            return amount * (1 + (vatPercentage / 100));
        }

        public static int GetNumberOfWeeks(DateTime startDate, DateTime endDate)
        {
            var days = (endDate.Date - startDate.Date).TotalDays;
            return (int)Math.Ceiling(days / 7);
        }

        public static decimal GetQtyForRental(DateTime startDate, DateTime endDate, string rentalPeriodType, List<(DateTime pauseStart, DateTime pauseEnd)> pausePeriods)
        {
            var avgDaysInPeriod = 5;

            if (rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_MONTH)
            {
                avgDaysInPeriod = 21;

            } else if (rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_WEEK)
            {
                avgDaysInPeriod = 5;
            }

            decimal result = 0;

            startDate = startDate.Date;
            endDate = endDate.Date;

            var dateStart = startDate;

            while (dateStart <= endDate)
            {
                var periodStart = dateStart;

                var nextPeriodDateStart = rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_MONTH ? dateStart.AddMonths(1) : 
                                        rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_QUARTER ? dateStart.AddMonths(3) : 
                                        dateStart.AddDays(7);

                var periodEnd = nextPeriodDateStart.AddDays(-1);

                // For QUARTER: calculate actual working days in the specific quarter (once per iteration)
                if (rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_QUARTER)
                {
                    int quarterNumber = ((periodStart.Month - 1) / 3) + 1;
                    int quarterStartMonth = ((quarterNumber - 1) * 3) + 1;
                    DateTime quarterStart = new DateTime(periodStart.Year, quarterStartMonth, 1);
                    DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

                    var allDatesInQuarter = GetAllBetweenDates(quarterStart, quarterEnd);
                    var workingDaysInQuarter = allDatesInQuarter.Where(d => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday).Count();

                    avgDaysInPeriod = workingDaysInQuarter;
                }

                if (periodEnd > endDate)
                {
                    // partial period
                    periodEnd = endDate;

                    var datesBetweenPeriod = GetAllBetweenDates(periodStart, periodEnd);

                    // Remove paused dates from working days calculation
                    if (pausePeriods != null && pausePeriods.Count > 0)
                    {
                        var pausedDatesInPeriod = new List<DateTime>();
                        foreach (var pausePeriod in pausePeriods)
                        {
                            var effectivePauseStart = pausePeriod.pauseStart > periodStart ? pausePeriod.pauseStart : periodStart;
                            var effectivePauseEnd = pausePeriod.pauseEnd < periodEnd ? pausePeriod.pauseEnd : periodEnd;
                            
                            if (effectivePauseStart <= effectivePauseEnd && pausePeriod.pauseStart <= periodEnd && pausePeriod.pauseEnd >= periodStart)
                            {
                                var pausedDates = GetAllBetweenDates(effectivePauseStart, effectivePauseEnd);
                                pausedDatesInPeriod.AddRange(pausedDates);
                            }
                        }
                        datesBetweenPeriod = datesBetweenPeriod.Except(pausedDatesInPeriod).ToList();
                    }

                    var workingDaysBetweenPeriod = datesBetweenPeriod.Where(d => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday).ToList();

                    decimal workingDaysCountBetweenPeriod = workingDaysBetweenPeriod.Count();

                    // For MONTH: cap working days at avgDaysInPeriod (21) to avoid exceeding 1.0 for periods with more working days
                    if (rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_MONTH && workingDaysCountBetweenPeriod > avgDaysInPeriod)
                    {
                        workingDaysCountBetweenPeriod = avgDaysInPeriod;
                    }

                    result = result + (workingDaysCountBetweenPeriod / avgDaysInPeriod);

                } 
                else
                {
                    // full period - check if any pause periods overlap with this period
                    decimal periodMultiplier = 1;
                    
                    if (pausePeriods != null && pausePeriods.Count > 0)
                    {
                        var datesBetweenPeriod = GetAllBetweenDates(periodStart, periodEnd);
                        var pausedDatesInPeriod = new List<DateTime>();
                        
                        foreach (var pausePeriod in pausePeriods)
                        {
                            var effectivePauseStart = pausePeriod.pauseStart > periodStart ? pausePeriod.pauseStart : periodStart;
                            var effectivePauseEnd = pausePeriod.pauseEnd < periodEnd ? pausePeriod.pauseEnd : periodEnd;
                            
                            if (effectivePauseStart <= effectivePauseEnd && pausePeriod.pauseStart <= periodEnd && pausePeriod.pauseEnd >= periodStart)
                            {
                                var pausedDates = GetAllBetweenDates(effectivePauseStart, effectivePauseEnd);
                                pausedDatesInPeriod.AddRange(pausedDates);
                            }
                        }
                        
                        var activeDates = datesBetweenPeriod.Except(pausedDatesInPeriod).ToList();
                        var activeWorkingDays = activeDates.Where(d => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday).Count();

                        // For MONTH: cap working days at avgDaysInPeriod (21) to avoid exceeding 1.0 for periods with more working days
                        if (rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_MONTH && activeWorkingDays > avgDaysInPeriod)
                        {
                            activeWorkingDays = avgDaysInPeriod;
                        }

                        periodMultiplier = (decimal)activeWorkingDays / avgDaysInPeriod;
                    }
                    
                    result = result + periodMultiplier;
                }

                dateStart = nextPeriodDateStart;

            }

            result = Math.Round(result, 2, MidpointRounding.AwayFromZero);

            return result;
        }
        public static T Clone<T>(this T source)
        {
            var serialized = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(serialized);
        }

        public static long ParseStringToLong(string strVal)
        {
            long value = 0;
            if (!string.IsNullOrEmpty(strVal))
            {
                if (long.TryParse(strVal, out value))
                {
                }
                else if (long.TryParse(strVal, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                {
                }
            }
            return value;
        }

        public static decimal ParseStringToDecimal(string strVal)
        {
            decimal value = 0;
            if (!string.IsNullOrEmpty(strVal))
            {
                if (decimal.TryParse(strVal, out value))
                {
                }
                else if (decimal.TryParse(strVal, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                {
                }
            }
            return value;
        }

        public static double ParseStringToDouble(string strVal)
        {
            double value = 0;
            if (!string.IsNullOrEmpty(strVal))
            {
                if (double.TryParse(strVal, out value))
                {
                }
                else if (double.TryParse(strVal, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                {
                }
            }
            return value;
        }

        public static int ParseStringToInt(string strVal)
        {
            int value = 0;
            if (!string.IsNullOrEmpty(strVal))
            {
                if (int.TryParse(strVal, out value))
                {
                }
                else if (int.TryParse(strVal, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                {
                }
            }
            return value;
        }

        public static bool ParseStringToBoolean(string strVal)
        {
            bool value = false;
            if (!string.IsNullOrEmpty(strVal))
            {
                bool parsedValue = false;
                int parsedIntValue = 0;
                if (bool.TryParse(strVal, out parsedValue))
                {
                    value = parsedValue;
                }
                else if (int.TryParse(strVal, out parsedIntValue))
                {
                    value = parsedIntValue == 1;
                }
            }
            return value;
        }

        public static void CopyFile(string filePath, string destFilePath, bool overWrite = false)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(destFilePath);
            string fileExtension = Path.GetExtension(destFilePath);
            string directoryPath = Path.GetDirectoryName(destFilePath);
            
            if (overWrite)
            {
                if (File.Exists(destFilePath))
                {
                    File.Delete(destFilePath);
                }

            } else
            {
                int counter = 1;
                while (File.Exists(destFilePath))
                {
                    string newFileName = $"{fileNameWithoutExtension}_{counter}{fileExtension}";
                    destFilePath = Path.Combine(directoryPath, newFileName);
                    counter++;
                }
            }

            File.Copy(filePath, destFilePath);
        }

        public static string CreateUrlFile(string url, string fileName)
        {
            var filePath = GetTempFolderPath();

            if (string.IsNullOrEmpty(fileName))
            {
                fileName = Guid.NewGuid() + ".url";
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                filePath = Path.Combine(filePath, fileName);
            }

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Create the .url file content
            string fileContent = "[InternetShortcut]" + "\r\n";
            fileContent += "URL=" + url;

            // Write the content to the file
            File.WriteAllText(filePath, fileContent);

            return filePath;
        }

        //Delete all older report files
        public static void DeleteTempFiles(string dirPath, DateTime olderThan, string specificFile)
        {
            if (string.IsNullOrEmpty(dirPath))
            {
                dirPath = GetTempFolderPath();
            }
            try
            {
                string[] subdirectories = Directory.GetDirectories(dirPath);
                foreach (string subdirectory in subdirectories)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(subdirectory);
                    // Check if the directory's creation date is before the cutoff date
                    if (dirInfo.LastAccessTime < olderThan)
                    {
                        Directory.Delete(subdirectory, true);
                    }
                }

                string[] files = Directory.GetFiles(dirPath);
                foreach (string file in files)
                {
                    FileInfo fi = new FileInfo(file);
                    if (fi.LastAccessTime < olderThan)
                    {
                        fi.Delete();
                    }
                }
            }
            catch
            {

            }

            if (!string.IsNullOrEmpty(specificFile))
            {
                try
                {
                    if (File.Exists(specificFile))
                    {
                        File.Delete(specificFile);
                    }
                }
                catch
                {

                }
            }
        }

        public static void DeleteSpecificFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
                catch
                {

                }
            }
        }

        public static void DeleteDirectoryFiles(string dirPath)
        {
            try
            {
                if (Directory.Exists(dirPath))
                {
                    string[] files = Directory.GetFiles(dirPath);

                    foreach (string file in files)
                    {
                        FileInfo fi = new FileInfo(file);
                        fi.Delete();
                    }
                }

            }
            catch
            {

            }
        }

        public static string GetTempFolderPath()
        {
            //string tempPath = "c:/Temp/";
            //if (!Directory.Exists(tempPath))
            //{
            //    Directory.CreateDirectory(tempPath);
            //}
            var tempPath = Path.GetTempPath();
            // tempPath = EnsureTrailingSlash(tempPath);
            return tempPath;
        }

        public static string EnsureTrailingSlash(string url)
        {
            if (!string.IsNullOrEmpty(url) && url[url.Length - 1] != '/')
            {
                return url + "/";
            }

            return url;
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static async Task<string> ConvertFileToBase64(string filePath)
        {
            byte[] imageArray = await System.IO.File.ReadAllBytesAsync(filePath);
            string base64Representation = Convert.ToBase64String(imageArray);
            return base64Representation;
        }

        public static string GetFileSha1(string filePath)
        {
            using (FileStream stream = File.OpenRead(filePath))
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] hashBytes = sha1.ComputeHash(stream);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // convert to hex
                }
                return sb.ToString();
            }
        }
        public static async Task<string> ConvertFileToBase64FromUrl(string url)
        {
            using (var client = new HttpClient())
            {
                var bytes = await client.GetByteArrayAsync(url); // there are other methods if you want to get involved with stream processing etc
                var base64String = Convert.ToBase64String(bytes);
                return base64String;
            }
        }
        public static string ConvertFileToBase64FromStream(Stream stream)
        {
            byte[] bytes;
            using (var memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);
                bytes = memoryStream.ToArray();
            }
            var base64String = Convert.ToBase64String(bytes);
            return base64String;
        }

        public static string GetResposeContentTypeForEHF(string fileName)
        {
            string fileType = fileName.Substring(fileName.LastIndexOf(".") + 1);

            if (fileType == "pdf")
            {
                return "application/" + fileType;
            }
            if (fileType == "txt")
            {
                return "text/" + fileType;
            }
            if (fileType == "csv")
            {
                return "text/csv";
            }
            if (fileType == "xlsx")
            {
                return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            if (fileType == "ods")
            {
                return "application/vnd.oasis.opendocument.spreadsheet";
            }
            string _type = SetContentTypeForImage(fileType).ToString();
            if (_type != "")
            {
                return "image/" + _type;
            }
            return null;
        }

        public static string SetContentTypeForImage(string fileExtension)
        {
            switch (fileExtension.ToLower())
            {
                case "jpeg":
                case "jpg":
                    return "jpeg";
                case "gif":
                    return "gif";
                case "png":
                    return "png";
                case "tiff":
                case "tif":
                    return "tif";
                default:
                    return "";
                    //break;
            }
        }

        public static int GetRandomNumber()
        {
            Random random = new Random();
            return random.Next(0, 100000);
        }

        public static async Task<string> SaveImageFromUrl(string imageUrl)
        {
            try
            {
                using var httpClient = new HttpClient();

                httpClient.Timeout = TimeSpan.FromSeconds(3); // max 3 secods 

                // Get the file extension
                var uri = new Uri(imageUrl);
                var uriWithoutQuery = uri.GetLeftPart(UriPartial.Path);
                var fileExtension = Path.GetExtension(uriWithoutQuery);

                var directoryPath = GetTempFolderPath();
                // Create file path and ensure directory exists

                var path = Path.Combine(directoryPath, $"{Guid.NewGuid()}{fileExtension}");
                Directory.CreateDirectory(directoryPath);

                // Download the image and write to the file
                var imageBytes = await httpClient.GetByteArrayAsync(uri);
                await File.WriteAllBytesAsync(path, imageBytes);

                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
            
        }

        public static string GenerateCode(int length = 7)
        {
            string alphabets = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string small_alphabets = "abcdefghijklmnopqrstuvwxyz";
            string numbers = "1234567890";

            string characters = numbers;
            characters += alphabets + small_alphabets + numbers;
            string otp = string.Empty;
            for (int i = 0; i < length; i++)
            {
                string character = string.Empty;
                do
                {
                    int index = new Random().Next(0, characters.Length);
                    character = characters[index].ToString(CultureInfo.InvariantCulture);
                } while (otp.IndexOf(character) != -1);
                otp += character;
            }
            return otp;
        }

        public static string FormatNumberToNorwegianFormat(double value, bool considerZero = false)
        {
            string formatted = string.Empty;
            if (value != 0)
            {
                var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
                nfi.NumberGroupSeparator = " ";
                formatted = value.ToString("#,0.00", nfi);
                formatted = formatted.Replace('.', ',');
            }
            else if (considerZero)
            {
                formatted = "0,00";
            }
            return formatted;
        }

        public static string FormatNumberToNorwegianFormat(decimal value, bool considerZero = false)
        {
            string formatted = string.Empty;
            if (value != 0)
            {
                var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
                nfi.NumberGroupSeparator = " ";
                formatted = value.ToString("#,0.00", nfi);
                formatted = formatted.Replace('.', ',');
            }
            else if (considerZero)
            {
                formatted = "0,00";
            }
            return formatted;
        }

        public static string GetHourStateString(string state)
        {
            string stateText = "";
            if (string.IsNullOrEmpty(state))
            {
                return string.Empty;
            }

            if (state.Equals(Constants.HOUR_STATE_NOT_DELIVERED))
            {
                stateText = "Ikke levert";
            }
            else if (state.Equals(Constants.HOUR_STATE_DELIVERED))
            {
                stateText = "levert";
            }
            else if (state.Equals(Constants.HOUR_STATE_NOT_APPROVED))
            {
                stateText = "Ikke godkjent";
            }
            else if (state.Equals(Constants.HOUR_STATE_APPROVED))
            {
                stateText = "Godkjent";
            }
            return stateText;
        }

        
        public static string GetOrderStatus(int state, List<OrderStatusWithTranslationText> ordersStatusList, string locale = "")
        {
            string stateText = "";
            if (state > 0)
            {

                var statusObj = ordersStatusList.FirstOrDefault(x => x.Status == state);
                if (statusObj != null)
                {
                    stateText = statusObj.Name;
                    var lang = "No";
                    if (!string.IsNullOrEmpty(locale)) lang = FirstCharToUpper(locale);
                    if (statusObj.TranslationObj != null && statusObj.TranslationObj.ContainsKey($"{lang}_Value") && statusObj.TranslationObj[$"{lang}_Value"] != null)
                    {
                        stateText = statusObj.TranslationObj[$"{lang}_Value"].ToString();
                    }
                }

            }

            return stateText;
        }


        public static string GetOfferStatus(int state, List<OfferStatusWithTranslationText> offersList, string locale = "")
        {
            string stateText = "";
            if (state > 0)
            {

                var statusObj =  offersList.FirstOrDefault(x => x.Status ==  state);
                if (statusObj != null)
                {
                    stateText = statusObj.Name;
                    var lang = "No";
                    if (!string.IsNullOrEmpty(locale)) lang = FirstCharToUpper(locale);
                    if (statusObj.TranslationObj != null && statusObj.TranslationObj.ContainsKey($"{lang}_Value") && statusObj.TranslationObj[$"{lang}_Value"] != null)
                    {
                        stateText = statusObj.TranslationObj[$"{lang}_Value"].ToString();
                    }  
                }

            }

            return stateText;
        }

        public static string GetExcelColumnName(int columnNumber)
        {
            int dividend = columnNumber;
            string columnName = String.Empty;
            int modulo;

            while (dividend > 0)
            {
                modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
                dividend = (int)((dividend - modulo) / 26);
            }

            return columnName;
        }

        public static bool IsValidEmailAddress(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidEmail(string email)
        {
            // Regular expression for a basic email address
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            // Regular expression for "Name <email_address>"
            string nameAndEmailPattern = @"^[^<>]+<[^@\s]+@[^@\s]+\.[^@\s]+>$";

            // Check if the input matches either the basic email or the "Name <email_address>" format
            return Regex.IsMatch(email, emailPattern) || Regex.IsMatch(email, nameAndEmailPattern);
        }

        public static Dictionary<string, TValue> ToDictionary<TValue>(object obj)
        {
            var json = JsonConvert.SerializeObject(obj);
            var dictionary = JsonConvert.DeserializeObject<Dictionary<string, TValue>>(json);
            return dictionary;
        }

        public static string GetInitialFromName(string nameString)
        {
            string initial = string.Empty;
            if (nameString.Length == 0)
                return initial;

            // Since toupper() returns int,
            // we do typecasting
            initial = initial + Char.ToUpper(nameString[0]);

            // Traverse rest of the string and
            // print the characters after spaces.
            for (int i = 1; i < nameString.Length - 1; i++)
                if (nameString[i] == ' ')
                    initial = initial + Char.ToUpper(nameString[i + 1]);

            return initial;
        }

        public static void GetFirstAndLastNameFromName(string name, out string firstName, out string lastName)
        {
            firstName = string.Empty;
            lastName = string.Empty;
            if (name.Contains(' '))
            {
                var splitted = name.Split(' ');
                int count = 0;
                foreach (var item in splitted)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        if (count == 0)
                        {
                            firstName = item;
                        }
                        else
                        {
                            lastName = lastName + item + ' ';
                        }
                        count++;
                    }
                }
            }
            else
            {
                firstName = name;
            }

            firstName = firstName.Trim();
            lastName = lastName.Trim();
        }

        public static int CountWorkingDays(DateTime firstDay, DateTime lastDay, params DateTime[] bankHolidays)
        {
            firstDay = firstDay.Date;
            lastDay = lastDay.Date;
            if (firstDay > lastDay)
                throw new ArgumentException("Incorrect last day " + lastDay);

            TimeSpan span = lastDay - firstDay;
            int businessDays = span.Days + 1;
            int fullWeekCount = businessDays / 7;
            // find out if there are weekends during the time exceedng the full weeks
            if (businessDays > fullWeekCount * 7)
            {
                // we are here to find out if there is a 1-day or 2-days weekend
                // in the time interval remaining after subtracting the complete weeks
                int firstDayOfWeek = (int)firstDay.DayOfWeek;
                int lastDayOfWeek = (int)lastDay.DayOfWeek;
                if (lastDayOfWeek < firstDayOfWeek)
                    lastDayOfWeek += 7;
                if (firstDayOfWeek <= 6)
                {
                    if (lastDayOfWeek >= 7)// Both Saturday and Sunday are in the remaining time interval
                        businessDays -= 2;
                    else if (lastDayOfWeek >= 6)// Only Saturday is in the remaining time interval
                        businessDays -= 1;
                }
                else if (firstDayOfWeek <= 7 && lastDayOfWeek >= 7)// Only Sunday is in the remaining time interval
                    businessDays -= 1;
            }

            // subtract the weekends during the full weeks in the interval
            businessDays -= fullWeekCount + fullWeekCount;

            // subtract the number of bank holidays during the time interval
            foreach (DateTime bankHoliday in bankHolidays)
            {
                DateTime bh = bankHoliday.Date;
                if (firstDay <= bh && bh <= lastDay)
                    --businessDays;
            }

            return businessDays;
        }

        public static string ExtractTextBetweenTwoString(string text, string startString, string endString)
        {
            int start = text.IndexOf(startString) + 1;
            int end = text.IndexOf(endString, start);
            return text.Substring(start, end - start);
        }

        public static DateTime? ParseStringToDate(string strVal, string dateFormat = "")
        {
            DateTime dateTime;
            string[] validformats = new[] { "dd.MM.yyyy", "dd.MM.yy", "dd.MM.yyyy HH:mm", "dd.MM.yyyy HH:mm:ss", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.fffffff", "yyyy-MM-ddTHH:mm:ss.fffffffK" };

            if (!string.IsNullOrEmpty(dateFormat))
            {
                validformats = new[] { dateFormat };
            }

            CultureInfo provider = CultureInfo.InvariantCulture;

            if (DateTime.TryParseExact(strVal, validformats, provider,
                                        DateTimeStyles.None, out dateTime))
            {
                return dateTime;
            }
            else
            {
                return null;
            }
        }

        public static bool IsValidImageFile(string filePath)
        {
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp" };
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            return imageExtensions.Contains(ext);
        }

        public static string getSafeNameForSharepoint(string name)
        {
            var invalidChars = new char[] { '~', '#', '%', '&', '*', '{', '}', ':', '<', '>', '?', '/', '|', '“', '\\' };
            return string.Join("_", name.Split(invalidChars));
        }

        public static string ReplaceAllWhiteSpacesWithUnderscore(string value)
        {
            return value.Replace(" ", "_");
        }

        public static string ReplaceAllSpecialCharsWithUnderscore(string value)
        {
            return Regex.Replace(value, @"([^a-zA-Z0-9_]|^\s)", "_");
        }

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }

        public static void SetQuarterDates(string quarter, int year, out DateTime startDate, out DateTime endDate)
        {
            int startMonth = 0;
            int startDay = 1;
            int endMonth = 0;
            int endDay = 31;

            switch (quarter)
            {
                case "Q1":
                    startMonth = 1;
                    endMonth = 3;
                    break;

                case "Q2":
                    startMonth = 4;
                    endMonth = 6;
                    endDay = 30;
                    break;

                case "Q3":
                    startMonth = 7;
                    endMonth = 9;
                    endDay = 30;
                    break;

                case "Q4":
                    startMonth = 10;
                    endMonth = 12;
                    break;
            }

            startDate = new DateTime(year, startMonth, startDay);
            endDate = new DateTime(year, endMonth, endDay);
        }

        public static string StripHTML(string htmltext)
        {
            if(string.IsNullOrEmpty(htmltext))
            {
                return htmltext;
            }
            try
            {
                string result;

                // Remove HTML Development formatting
                // Replace line breaks with space
                // because browsers inserts space
                result = htmltext.Replace("\r", " ");
                // Replace line breaks with space
                // because browsers inserts space
                result = result.Replace("\n", " ");
                // Remove step-formatting
                result = result.Replace("\t", string.Empty);
                // Remove repeating spaces because browsers ignore them
                result = System.Text.RegularExpressions.Regex.Replace(result,
                                                                      @"( )+", " ");

                // Remove the header (prepare first by clearing attributes)
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*head([^>])*>", "<head>",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"(<( )*(/)( )*head( )*>)", "</head>",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(<head>).*(</head>)", string.Empty,
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // remove all scripts (prepare first by clearing attributes)
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*script([^>])*>", "<script>",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"(<( )*(/)( )*script( )*>)", "</script>",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                //result = System.Text.RegularExpressions.Regex.Replace(result,
                //         @"(<script>)([^(<script>\.</script>)])*(</script>)",
                //         string.Empty,
                //         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"(<script>).*(</script>)", string.Empty,
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // remove all styles (prepare first by clearing attributes)
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*style([^>])*>", "<style>",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"(<( )*(/)( )*style( )*>)", "</style>",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(<style>).*(</style>)", string.Empty,
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // insert tabs in spaces of <td> tags
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*td([^>])*>", "\t",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // insert line breaks in places of <BR> and <LI> tags
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*br( )*>", "\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*li( )*>", "\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // insert line breaks in places of <H1> and <H2> and <H3> tags
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*h1( )*>", "\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*h2( )*>", "\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                        @"<( )*h3( )*>", "\r",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // insert line paragraphs (double line breaks) in place
                // if <P>, <DIV> and <TR> tags
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*div([^>])*>", "\r\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*tr([^>])*>", "\r\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<( )*p([^>])*>", "\r\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // Remove remaining tags like <a>, links, images,
                // comments etc - anything that's enclosed inside < >
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"<[^>]*>", string.Empty,
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // replace special characters:
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @" ", " ",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&bull;", " * ",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&lsaquo;", "<",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&rsaquo;", ">",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&trade;", "(tm)",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&frasl;", "/",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&lt;", "<",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&gt;", ">",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&copy;", "(c)",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&reg;", "(r)",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                // Remove all others. More can be added, see
                // http://hotwired.lycos.com/webmonkey/reference/special_characters/
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         @"&(.{2,6});", string.Empty,
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // for testing
                //System.Text.RegularExpressions.Regex.Replace(result,
                //       this.txtRegex.Text,string.Empty,
                //       System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                // make line breaking consistent
                result = result.Replace("\n", "\r");

                // Remove extra line breaks and tabs:
                // replace over 2 breaks with 2 and over 4 tabs with 4.
                // Prepare first to remove any whitespaces in between
                // the escaped characters and remove redundant tabs in between line breaks
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(\r)( )+(\r)", "\r\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(\t)( )+(\t)", "\t\t",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(\t)( )+(\r)", "\t\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(\r)( )+(\t)", "\r\t",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                // Remove redundant tabs
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(\r)(\t)+(\r)", "\r\r",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                // Remove multiple tabs following a line break with just one tab
                result = System.Text.RegularExpressions.Regex.Replace(result,
                         "(\r)(\t)+", "\r\t",
                         System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                // Initial replacement target string for line breaks
                string breaks = "\r\r\r";
                // Initial replacement target string for tabs
                string tabs = "\t\t\t\t\t";
                for (int index = 0; index < result.Length; index++)
                {
                    result = result.Replace(breaks, "\r\r");
                    result = result.Replace(tabs, "\t\t\t\t");
                    breaks = breaks + "\r";
                    tabs = tabs + "\t";
                }

                // That's it.
                return result;
            }
            catch
            {
                return htmltext;
            }
        }

        public static string getSafeName(string name) // 
        {
            if (!string.IsNullOrEmpty(name))
            {
                string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
                foreach (char c in invalidChars)
                {
                    name = name.Replace(c.ToString(), "_");
                }
                char[] defInvalidChars = new char[] { '~', '#', '%', '&', '*', '{', '}', '\\', ':', '<', '>', '?', '+', '/', '|', '“' };
                foreach (char c in defInvalidChars)
                {
                    name = name.Replace(c.ToString(), "_");
                }
                while (new List<string> { ".", "/", "*", "|", ":" }.Contains(name.Last().ToString()))
                {
                    name = name.Remove(name.Length - 1);
                }

                name = name.Trim(); // if whitespaces exists on folder name end, throws error.

            }

            return name;
        }

        public static string FirstCharToUpper(string input)
        {
            var arr = input.ToCharArray();
            arr[0] = Char.ToUpperInvariant(arr[0]);
            return new String(arr);
        }
        public static string CamelCaseToTitleCase(string input)
        {
            string result = input;
            const string pattern = @"[A-Z][a-z]*|[a-z]+|\d+";
            var matches = Regex.Matches(input, pattern);
            List<string> words = new List<string>();
            foreach (Match match in matches)
            {
                words.Add(match.Value.ToString().ToLower());
            }
            if (words != null && words.Count > 0)
            {
                result = string.Join(" ", words);
                result = FirstCharToUpper(result);
            }
            return result;
        }

        public static ExpandoObject GetTranslationExpandoResult(string locale, IEnumerable<DAL.Models.Translation> allTranslations, List<InvoiceReportTranslatons> translations) // InvoiceReportTranslatons - Class initially added with this name
        {
            dynamic expando = new ExpandoObject();
            if (string.IsNullOrEmpty(locale)) return expando;
            locale = FirstCharToUpper(locale);
            var translationValues = (IDictionary<string, object>)expando;

            foreach (var transation in translations)
            {
                var translatedKey = allTranslations.FirstOrDefault(x => x.SectionKey == transation.SectionKey && x.Key == transation.Key);
                if (translatedKey != null)
                {
                    string langText = $"{locale}_Value";
                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                    object propertyValue = propertyInfo.GetValue(translatedKey);

                    translationValues[transation.Key] = (string)propertyValue;
                }
                else
                {
                    translationValues[transation.Key] = null;
                }
            }
            return expando;
        }

        public static string GeneratePdf(IConfiguration configuration, string content, bool isLandscape = true, string fileName = null, string fileTitle = null, bool canDecode = true)
        {
            string tempDir = CommonHelper.GetTempFolderPath();

            if (string.IsNullOrEmpty(fileName)) fileName = "Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";

            if (string.IsNullOrEmpty(fileTitle)) fileTitle = $"{configuration["SystemName"]} Rapport";

            string filePath = Path.Combine(tempDir, fileName);
            string htmlContent = canDecode ? CommonHelper.Base64Decode(content) : content;

            var settings = new PdfConversionSettings
            {
                Title = fileTitle,
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = configuration["WkHtmlExePath"]
            };

            if (isLandscape)
            {
                settings.Orientation = PdfPageOrientation.Landscape;
            }

            PdfConvert.Convert(settings);

            return filePath;
        }

        public static string StripHtmlTags(string body)
        {
            string textBody = body;
            if (!string.IsNullOrEmpty(body))
            {
                try
                {
                    HtmlDocument htmlDoc = new HtmlDocument();
                    htmlDoc.LoadHtml(body);
                    var root = htmlDoc.DocumentNode;
                    string textContent = string.Empty;
                    if (htmlDoc.DocumentNode == null || !htmlDoc.DocumentNode.HasChildNodes)
                    {
                        textContent = string.Empty;
                    }
                    textContent = ProcessNode(root).Trim();
                    textBody = textContent;
                }
                catch 
                {
                    textBody = body;
                }
            }

            return textBody;
        }

        private static string ProcessNode(HtmlNode node)
        {
            if (node == null) return string.Empty;

            // If the node is a Document, process its children
            if (node.NodeType == HtmlNodeType.Document)
            {
                return ProcessChildren(node);
            }

            switch (node.NodeType)
            {
                case HtmlNodeType.Text:
                    var text = HttpUtility.HtmlDecode(node.InnerText);
                    return string.IsNullOrWhiteSpace(text) ? string.Empty : text.Trim();

                case HtmlNodeType.Element:
                    if (node.Name == "br") return "\n";
                    if (node.Name == "p") return ProcessChildren(node) + "\n\n";
                    return ProcessChildren(node);

                default:
                    return string.Empty;
            }
        }

        private static string ProcessChildren(HtmlNode node)
        {
            if (!node.HasChildNodes) return string.Empty;

            return string.Join("", node.ChildNodes.Select(ProcessNode));
        }

        public static bool IsContentContainsHtmlStructure(string htmlContent) // for now checking only DOCTYPE
        {
            try
            {
                var doc = new HtmlDocument();
                doc.LoadHtml(htmlContent);

                // Check for essential tags
                // var doctypeNode = doc.DocumentNode.SelectSingleNode("//comment()[contains(.,'DOCTYPE')]");
                var doctypeNode = doc.DocumentNode.SelectSingleNode("//comment()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'doctype')]");


                /*var htmlNode = doc.DocumentNode.SelectSingleNode("//html");
                var headNode = doc.DocumentNode.SelectSingleNode("//head");
                var bodyNode = doc.DocumentNode.SelectSingleNode("//body");*/

                // Check if all essential tags are present
                if (doctypeNode != null) //  && htmlNode != null && headNode != null && bodyNode != null
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Content is not valid html");
            }
        }

        public static string CreateValidHtmlStructure(string htmlString)
        {
            // Use a verbatim string literal for conciseness
            return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset=""UTF-8"">
                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
            </head>
            <body>
                {htmlString}
            </body>
            </html>";
        }

        public static bool IsHtmlValid(string htmlContent)
        {
            try
            {
                var doc = new HtmlDocument();
                doc.LoadHtml(htmlContent);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static string FormatDate(DateTime date, string format = "yyyy-MM-ddTHH:mm:ss")
        {
            CultureInfo provider = CultureInfo.InvariantCulture;
            var dateFormatted = date.ToString(format, provider);

            return dateFormatted;
        }

        public static decimal Truncate(decimal d, byte decimals)
        {
            decimal r = Math.Round(d, decimals, MidpointRounding.AwayFromZero);
            if (d > 0 && r > d)
            {
                return r - new decimal(1, 0, 0, false, decimals);
            }
            else if (d < 0 && r < d)
            {
                return r + new decimal(1, 0, 0, false, decimals);
            }
            return r;
        }
        public static string EscapeSemicolonForInvoiceFactoring(string val, int length)
        {
            if (!string.IsNullOrEmpty(val))
            {
                if (val.Contains(";"))
                {
                    val = val.Replace(";", " ");
                }
                if (length > 0)
                {
                    return LimitString(val, length);
                }
                else
                {
                    return val;
                }
            }
            else
            {
                return string.Empty;

            }
        }
        
        public static string LimitString(string strValue, int limit)
        {
            if (!string.IsNullOrEmpty(strValue) && strValue.Length > limit)
            {
                strValue = strValue.Substring(0, limit);
            }

            return strValue;
        }

        public static List<string> ExtractAllTextsWithTwoBraces(string text)
        {
            List<string> result = new List<string>();
            var pattern = @"\{{(.+?)\}}";
            foreach (Match match in Regex.Matches(text, pattern))//"{{[^}]+}}"
            {
                result.Add(match.Value);
            }
            return result;
        }

        public static string GetDomainFromEmail(string email)
        {
            string domain = string.Empty;
            string[] words = email.Split('@');
            if (words != null && words.Count() >= 2)
            {
                domain = words[1];
            }
            return domain;
        }
        public static T CloneObject<T>(T source)
        {
            string stringVal = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(stringVal);
        }
        public static (string Name, string Email) ParseEmailAddress(string input)
        {
            // Regex for name and email format: "Name <email@example.com>"
            string nameAndEmailPattern = @"^(?<Name>.+?)\s*<(?<Email>.+?)>$";

            // Regex for plain email format: "email@example.com"
            string emailOnlyPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            // Check if input matches "Name <email@example.com>" format
            var nameAndEmailMatch = Regex.Match(input, nameAndEmailPattern);
            if (nameAndEmailMatch.Success)
            {
                string name = nameAndEmailMatch.Groups["Name"].Value.Trim();
                string email = nameAndEmailMatch.Groups["Email"].Value.Trim();
                return (name, email);
            }

            // Check if input is a plain email address
            var emailOnlyMatch = Regex.Match(input, emailOnlyPattern);
            if (emailOnlyMatch.Success)
            {
                return (null, input.Trim()); // No name, just email
            }

            // If neither format is valid, throw an exception or handle the error
            throw new ArgumentException("The input is not a valid email or name-and-email format.");
        }

    }
}
