using DigitoolService.Lib.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace DigitoolService.Lib.Helper
{
    public static class CommonHelper
    {
        public static decimal Truncate(decimal d, byte decimals)
        {
            decimal r = Math.Round(d, decimals);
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
        public static string ViewDateTime(DateTime date)
        {
            string formattedDate = date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            return formattedDate;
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

        public static int GetWeekNumber(DateTime date)
        {
            Calendar calendar = CultureInfo.InvariantCulture.Calendar;
            int weekNumber = calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return weekNumber;
        }

        public static DateTime GetFirstMondayOfMonth(int year, int month)
        {
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            int daysUntilMonday = ((int)DayOfWeek.Monday - (int)firstDayOfMonth.DayOfWeek + 7) % 7;
            return firstDayOfMonth.AddDays(daysUntilMonday);
        }

        public static List<DateTime> GetAllBetweenDates(DateTime start, DateTime end)
        {
            var dates = new List<DateTime>();

            for (var dt = start; dt <= end; dt = dt.AddDays(1))
            {
                dates.Add(dt);
            }
            return dates;
        }

        public static int GetNumberOfMonths(DateTime startDate, DateTime endDate)
        {
            int monthsBetween = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month);

            //if the enddate is the last date of the month, add 1 to it, so the that month will be calculated
            var lastDateOfTheMonth = new DateTime(endDate.Year, endDate.Month, 1).AddMonths(1).AddDays(-1);
            if (lastDateOfTheMonth == endDate)
            {
                endDate = endDate.AddDays(1);
            }

            if (endDate.Day < startDate.Day)
            {
                monthsBetween--;
            }

            return monthsBetween;
        }

        public static decimal GetQtyForRental(DateTime startDate, DateTime endDate, string rentalPeriodType)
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

                var nextPeriodDateStart = rentalPeriodType == Constants.RENTAL_PRICE_PERIOD_MONTH ? dateStart.AddMonths(1) : dateStart.AddDays(7);

                var periodEnd = nextPeriodDateStart.AddDays(-1);

                if (periodEnd > endDate)
                {
                    // partial month
                    periodEnd = endDate;

                    var datesBetweenPeriod = GetAllBetweenDates(periodStart, periodEnd);

                    var workingDaysBetweenPeriod = datesBetweenPeriod.Where(d => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday).ToList();

                    decimal workingDaysCountBetweenPeriod = workingDaysBetweenPeriod.Count();

                    result = result + (workingDaysCountBetweenPeriod / avgDaysInPeriod);

                } 
                else
                {
                    // full month
                    result = result + 1;
                }

                dateStart = nextPeriodDateStart;

            }

            result = Math.Round(result, 2, MidpointRounding.AwayFromZero);

           return result;
        }

        public static int CountWeekdays(int year, int month)
        {
            int totalDays = DateTime.DaysInMonth(year, month);
            int weekdays = 0;

            for (int day = 1; day <= totalDays; day++)
            {
                DateTime currentDate = new DateTime(year, month, day);
                if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    weekdays++;
                }
            }

            return weekdays;
        }

        public static int GetNumberOfWeeks(DateTime startDate, DateTime endDate)
        {
            var startWeekNumber = GetWeekNumber(startDate);
            var endWeekNumber = GetWeekNumber(endDate);

            // Calculate the number of weeks between the dates
            var numberOfWeeks = endWeekNumber - startWeekNumber + 1;

            //TimeSpan timeSpan = endDate - startDate;
            //int numberOfWeeks = timeSpan.Days / 7;

            return numberOfWeeks;
        }

        public static T Clone<T>(this T source)
        {
            var serialized = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(serialized);
        }

        //Delete all older report files
        public static void DeleteTempFiles(string dirPath, DateTime olderThan, string specificFile, bool deleteDirectory = false)
        {
            if (string.IsNullOrEmpty(dirPath))
            {
                dirPath = GetTempFolderPath();
            }
            try
            {
                string[] subDirectories = Directory.GetDirectories(dirPath);

                foreach (string subDirectory in subDirectories)
                {
                    DeleteTempFiles(subDirectory, olderThan, specificFile, true);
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

                if (deleteDirectory && subDirectories.Length == 0 && files.Length == 0)
                {
                    Directory.Delete(dirPath);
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

        public static string ConvertFileToBase64(string filePath)
        {
            byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
            string base64Representation = Convert.ToBase64String(imageArray);
            return base64Representation;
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
        public static string SetResposeContentType(string fileName)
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
                    return "Jpeg";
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

        public static string GenerateCode()
        {
            string alphabets = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string small_alphabets = "abcdefghijklmnopqrstuvwxyz";
            string numbers = "1234567890";

            string characters = numbers;
            characters += alphabets + small_alphabets + numbers;
            int length = 7;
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

        public static string FormatNumberToNorwegianFormat(double value)
        {
            string formatted = string.Empty;
            if (value != 0)
            {
                var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
                nfi.NumberGroupSeparator = " ";
                formatted = value.ToString("#,0.00", nfi);
                formatted = formatted.Replace('.', ',');
            }
            return formatted;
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

        public static bool IsValidEmail(string email)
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


        public static DateTime? ParseStringToDate(string strVal)
        {
            DateTime dateTime;
            string[] validformats = new[] { "dd.MM.yyyy", "dd.MM.yy", "dd.MM.yyyy HH:mm:ss", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.fffffff", "yyyy-MM-ddTHH:mm:ss.fffffffK" };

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
    }
}
