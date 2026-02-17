using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.IO;
using System;
using Xunit;
using System.Threading.Tasks;
using System.Text;
using Avalia.Urdal.DAL.Models;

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

        [Fact]
        public void SplitPhoneNumber_ShouldReturnCorrectModel_WhenPhoneNumberIsValid()
        {
            // Arrange
            var phoneNumber = "+123 4567890";

            // Act
            var result = CommonHelper.SplitPhoneNumber(phoneNumber);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("+123", result.DialCode);
            Assert.Equal("4567890", result.PhoneNumber);
        }

        [Fact]
        public void SplitPhoneNumber_ShouldReturnNull_WhenPhoneNumberIsInvalid()
        {
            // Arrange
            var phoneNumber = "1234567890";

            // Act
            var result = CommonHelper.SplitPhoneNumber(phoneNumber);

            // Assert
            Assert.Null(result);
        }


        [Fact]
        public void RgbaToHex_ShouldThrowException_WhenRgbaIsInvalid()
        {
            // Arrange
            var rgba = "rgba(255, 0, 0)";

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => CommonHelper.RgbaToHex(rgba));
        }


        [Fact]
        public void GetSQLDateTime_ShouldReturnCorrectFormat_WhenDateIsValid()
        {
            // Arrange
            var date = new DateTime(2023, 10, 10, 10, 10, 10);

            // Act
            var result = CommonHelper.GetSQLDateTime(date);

            // Assert
            Assert.Equal("2023-10-10 10:10:10", result);
        }

        [Fact]
        public void DateTimeToUnixTimeStamp_ShouldReturnCorrectTimestamp_WhenDateTimeIsValid()
        {
            // Arrange
            var dateTime = new DateTime(2023, 10, 10, 10, 10, 10, DateTimeKind.Utc);

            // Act
            var result = CommonHelper.DateTimeToUnixTimeStamp(dateTime);

            // Assert
            Assert.Equal(1696932610, result);
        }

        [Fact]
        public void TrimMilliseconds_ShouldReturnDateTimeWithoutMilliseconds_WhenDateTimeIsValid()
        {
            // Arrange
            var dateTime = new DateTime(2023, 10, 10, 10, 10, 10, 123);

            // Act
            var result = CommonHelper.TrimMilliseconds(dateTime);

            // Assert
            Assert.Equal(new DateTime(2023, 10, 10, 10, 10, 10), result);
        }

        [Fact]
        public void GetIso8601WeekOfYear_ShouldReturnCorrectWeekNumber_WhenDateTimeIsValid()
        {
            // Arrange
            var dateTime = new DateTime(2023, 10, 10);

            // Act
            var result = CommonHelper.GetIso8601WeekOfYear(dateTime);

            // Assert
            Assert.Equal(41, result);
        }

        [Fact]
        public void GetLastIso8601WeekNumberOfYear_ShouldReturnCorrectWeekNumber_WhenYearIsValid()
        {
            // Arrange
            var year = 2023;

            // Act
            var result = CommonHelper.GetLastIso8601WeekNumberOfYear(year);

            // Assert
            Assert.Equal(52, result);
        }

        [Fact]
        public void GetAllBetweenDates_ShouldReturnCorrectDates_WhenDatesAreValid()
        {
            // Arrange
            var start = new DateTime(2023, 10, 10);
            var end = new DateTime(2023, 10, 12);

            // Act
            var result = CommonHelper.GetAllBetweenDates(start, end);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Contains(new DateTime(2023, 10, 10), result);
            Assert.Contains(new DateTime(2023, 10, 11), result);
            Assert.Contains(new DateTime(2023, 10, 12), result);
        }

        [Fact]
        public void GetWeekNumber_ShouldReturnCorrectWeekNumber_WhenDateTimeIsValid()
        {
            // Arrange
            var dateTime = new DateTime(2023, 10, 10);

            // Act
            var result = CommonHelper.GetWeekNumber(dateTime);

            // Assert
            Assert.Equal(41, result);
        }

        [Fact]
        public void GetNumberOfMonths_ShouldReturnCorrectNumberOfMonths_WhenDatesAreValid()
        {
            // Arrange
            var startDate = new DateTime(2023, 1, 1);
            var endDate = new DateTime(2023, 12, 31);

            // Act
            var result = CommonHelper.GetNumberOfMonths(startDate, endDate);

            // Assert
            Assert.Equal(12, result);
        }

        [Fact]
        public void GetNOKPriceWithExchangeRate_ShouldReturnCorrectPrice_WhenExchangeRateIsValid()
        {
            // Arrange
            var exchangeRate = 10m;
            var price = 100m;

            // Act
            var result = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, price);

            // Assert
            Assert.Equal(1000m, result);
        }

        [Fact]
        public void CalculateAmountInclVat_ShouldReturnCorrectAmount_WhenVatPercentageIsValid()
        {
            // Arrange
            var amount = 100m;
            var vatPercentage = 25m;

            // Act
            var result = CommonHelper.CalculateAmountInclVat(amount, vatPercentage);

            // Assert
            Assert.Equal(125m, result);
        }

        [Fact]
        public void GetNumberOfWeeks_ShouldReturnCorrectNumberOfWeeks_WhenDatesAreValid()
        {
            // Arrange
            var startDate = new DateTime(2023, 1, 1);
            var endDate = new DateTime(2023, 1, 31);

            // Act
            var result = CommonHelper.GetNumberOfWeeks(startDate, endDate);

            // Assert
            Assert.Equal(5, result);
        }

        [Fact]
        public void GetQtyForRental_ShouldReturnCorrectQuantity_WhenDatesAndPeriodTypeAreValid()
        {
            // Arrange
            var startDate = new DateTime(2023, 1, 1);
            var endDate = new DateTime(2023, 1, 31);
            var rentalPeriodType = Constants.RENTAL_PRICE_PERIOD_MONTH;

            // Act
            var result = CommonHelper.GetQtyForRental(startDate, endDate, rentalPeriodType, new List<(DateTime, DateTime)>());

            // Assert
            Assert.Equal(1, result);
        }

        [Fact]
        public void Clone_ShouldReturnCorrectClone_WhenObjectIsValid()
        {
            // Arrange
            var source = new Customer { Name = "Test" };

            // Act
            var result = source.Clone();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test", result.Name);
        }

        [Fact]
        public void ParseStringToLong_ShouldReturnCorrectLong_WhenStringIsValid()
        {
            // Arrange
            var strVal = "1234567890";

            // Act
            var result = CommonHelper.ParseStringToLong(strVal);

            // Assert
            Assert.Equal(1234567890, result);
        }

        [Fact]
        public void ParseStringToDecimal_ShouldReturnCorrectDecimal_WhenStringIsValid()
        {
            // Arrange
            var strVal = "12345.67";

            // Act
            var result = CommonHelper.ParseStringToDecimal(strVal);

            // Assert
            Assert.Equal(12345.67m, result);
        }

        [Fact]
        public void ParseStringToDouble_ShouldReturnCorrectDouble_WhenStringIsValid()
        {
            // Arrange
            var strVal = "12345.67";

            // Act
            var result = CommonHelper.ParseStringToDouble(strVal);

            // Assert
            Assert.Equal(12345.67, result);
        }

        [Fact]
        public void ParseStringToInt_ShouldReturnCorrectInt_WhenStringIsValid()
        {
            // Arrange
            var strVal = "12345";

            // Act
            var result = CommonHelper.ParseStringToInt(strVal);

            // Assert
            Assert.Equal(12345, result);
        }

        [Fact]
        public void ParseStringToBoolean_ShouldReturnCorrectBoolean_WhenStringIsValid()
        {
            // Arrange
            var strVal = "true";

            // Act
            var result = CommonHelper.ParseStringToBoolean(strVal);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void DeleteTempFiles_ShouldDeleteFiles_WhenDirPathAndOlderThanAreValid()
        {
            // Arrange
            var dirPath = Path.GetTempPath();
            var olderThan = DateTime.Now.AddDays(-1);
            var specificFile = Path.Combine(dirPath, Guid.NewGuid().ToString());

            // Act
            CommonHelper.DeleteTempFiles(dirPath, olderThan, specificFile, "avalia-test");

            // Assert
            Assert.False(File.Exists(specificFile));
        }

        [Fact]
        public void DeleteSpecificFile_ShouldDeleteFile_WhenFilePathIsValid()
        {
            // Arrange
            var filePath = Path.GetTempFileName();

            // Act
            CommonHelper.DeleteSpecificFile(filePath);

            // Assert
            Assert.False(File.Exists(filePath));
        }

        [Fact]
        public void DeleteDirectoryFiles_ShouldDeleteFiles_WhenDirPathIsValid()
        {
            // Arrange
            var dirPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(dirPath);
            var filePath = Path.Combine(dirPath, Guid.NewGuid().ToString());
            File.Create(filePath).Dispose();

            // Act
            CommonHelper.DeleteDirectoryFiles(dirPath);

            // Assert
            Assert.False(File.Exists(filePath));

            // Cleanup
            Directory.Delete(dirPath);
        }

        [Fact]
        public void GetTempFolderPath_ShouldReturnTempFolderPath()
        {
            // Act
            var result = CommonHelper.GetTempFolderPath("avalia_test");

            // Assert
            Assert.Equal(Path.Combine(Path.GetTempPath(), @"avalia_test\"), result);
        }

        [Fact]
        public void EnsureTrailingSlash_ShouldReturnStringWithTrailingSlash_WhenUrlIsValid()
        {
            // Arrange
            var url = "https://example.com";

            // Act
            var result = CommonHelper.EnsureTrailingSlash(url);

            // Assert
            Assert.Equal("https://example.com/", result);
        }

        [Fact]
        public void Base64Decode_ShouldReturnDecodedString_WhenBase64EncodedDataIsValid()
        {
            // Arrange
            var base64EncodedData = "SGVsbG8gd29ybGQ=";

            // Act
            var result = CommonHelper.Base64Decode(base64EncodedData);

            // Assert
            Assert.Equal("Hello world", result);
        }

        [Fact]
        public void Base64Encode_ShouldReturnEncodedString_WhenPlainTextIsValid()
        {
            // Arrange
            var plainText = "Hello world";

            // Act
            var result = CommonHelper.Base64Encode(plainText);

            // Assert
            Assert.Equal("SGVsbG8gd29ybGQ=", result);
        }

        [Fact]
        public async Task ConvertFileToBase64_ShouldReturnBase64String_WhenFilePathIsValid()
        {
            // Arrange
            var filePath = Path.GetTempFileName();
            await File.WriteAllTextAsync(filePath, "Hello world");

            // Act
            var result = await CommonHelper.ConvertFileToBase64(filePath);

            // Assert
            Assert.Equal("SGVsbG8gd29ybGQ=", result);

            // Cleanup
            File.Delete(filePath);
        }

        [Fact]
        public async Task ConvertFileToBase64FromUrl_ShouldReturnBase64String_WhenUrlIsValid()
        {
            // Arrange
            var url = "https://stgavaliacrm.blob.core.windows.net/digitool-urdal/61fa66d2-03e5-4db7-a433-bf2c0b78a191.png";

            // Act
            var result = await CommonHelper.ConvertFileToBase64FromUrl(url);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void ConvertFileToBase64FromStream_ShouldReturnBase64String_WhenStreamIsValid()
        {
            // Arrange
            var stream = new MemoryStream(Encoding.UTF8.GetBytes("Hello world"));

            // Act
            var result = CommonHelper.ConvertFileToBase64FromStream(stream);

            // Assert
            Assert.Equal("SGVsbG8gd29ybGQ=", result);
        }

        [Fact]
        public void GetResposeContentTypeForEHF_ShouldReturnCorrectContentType_WhenFileNameIsValid()
        {
            // Arrange
            var fileName = "test.pdf";

            // Act
            var result = CommonHelper.GetResposeContentTypeForEHF(fileName);

            // Assert
            Assert.Equal("application/pdf", result);
        }

        [Fact]
        public void SetContentTypeForImage_ShouldReturnCorrectContentType_WhenFileExtensionIsValid()
        {
            // Arrange
            var fileExtension = "jpg";

            // Act
            var result = CommonHelper.SetContentTypeForImage(fileExtension);

            // Assert
            Assert.Equal("jpeg", result);
        }

        [Fact]
        public void GetRandomNumber_ShouldReturnRandomNumber()
        {
            // Act
            var result = CommonHelper.GetRandomNumber();

            // Assert
            Assert.InRange(result, 0, 100000);
        }

        [Fact]
        public async Task SaveImageFromUrl_ShouldReturnFilePath_WhenImageUrlIsValid()
        {
            // Arrange
            var imageUrl = "https://stgavaliacrm.blob.core.windows.net/digitool-urdal/61fa66d2-03e5-4db7-a433-bf2c0b78a191.png";

            // Act
            var result = await CommonHelper.SaveImageFromUrl(imageUrl, "avalia_test");

            // Assert
            Assert.True(File.Exists(result));

            // Cleanup
            File.Delete(result);
        }

        [Fact]
        public void GenerateCode_ShouldReturnCode_WhenLengthIsValid()
        {
            // Arrange
            var length = 7;

            // Act
            var result = CommonHelper.GenerateCode(length);

            // Assert
            Assert.Equal(length, result.Length);
        }

        [Fact]
        public void FormatNumberToNorwegianFormat_ShouldReturnFormattedNumber_WhenValueIsValid()
        {
            // Arrange
            var value = 12345.67;

            // Act
            var result = CommonHelper.FormatNumberToNorwegianFormat(value);

            // Assert
            Assert.Equal("12 345,67", result);
        }

        [Fact]
        public void GetHourStateString_ShouldReturnCorrectStateString_WhenStateIsValid()
        {
            // Arrange
            var state = Constants.HOUR_STATE_NOT_DELIVERED;

            // Act
            var result = CommonHelper.GetHourStateString(state);

            // Assert
            Assert.Equal("Ikke levert", result);
        }

        [Fact]
        public void GetOrderStatus_ShouldReturnCorrectStatus_WhenStateAndOrdersStatusListAreValid()
        {
            // Arrange
            var state = 1;
            var ordersStatusList = new List<OrderStatusWithTranslationText>
            {
                new OrderStatusWithTranslationText
                {
                    Status = 1,
                    Name = "Test",
                    TranslationObj = new Dictionary<string, object> { { "No_Value", "TestNo" } }
                }
            };
            var locale = "No";

            // Act
            var result = CommonHelper.GetOrderStatus(state, ordersStatusList, locale);

            // Assert
            Assert.Equal("TestNo", result);
        }

        [Fact]
        public void GetOfferStatus_ShouldReturnCorrectStatus_WhenStateAndOffersListAreValid()
        {
            // Arrange
            var state = 1;
            var offersList = new List<OfferStatusWithTranslationText>
            {
                new OfferStatusWithTranslationText
                {
                    Status = 1,
                    Name = "Test",
                    TranslationObj = new Dictionary<string, object> { { "No_Value", "TestNo" } }
                }
            };
            var locale = "No";

            // Act
            var result = CommonHelper.GetOfferStatus(state, offersList, locale);

            // Assert
            Assert.Equal("TestNo", result);
        }

        [Fact]
        public void GetExcelColumnName_ShouldReturnCorrectColumnName_WhenColumnNumberIsValid()
        {
            // Arrange
            var columnNumber = 1;

            // Act
            var result = CommonHelper.GetExcelColumnName(columnNumber);

            // Assert
            Assert.Equal("A", result);
        }

        [Fact]
        public void IsValidEmailAddress_ShouldReturnTrue_WhenEmailIsValid()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var result = CommonHelper.IsValidEmailAddress(email);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsValidEmail_ShouldReturnTrue_WhenEmailIsValid()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var result = CommonHelper.IsValidEmail(email);

            // Assert
            Assert.True(result);
        }
    }
}