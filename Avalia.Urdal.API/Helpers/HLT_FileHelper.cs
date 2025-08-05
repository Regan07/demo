namespace Avalia.Urdal.API.Helpers
{
    public static class HLT_FileHelper
    {

        public static string FormatString(string value, int length, char leadingValue)
        {
            if(value == null)
            {
                value = string.Empty;
            }
            string formatted = value.ToString().PadLeft(length, leadingValue);
            return formatted;
        }

        public static string FormatInt(int value, int length, char leadingValue)
        {
            string formatted = value.ToString().PadLeft(length, leadingValue);
            return formatted;
        }

        public static string FormatDecimalWithoutDecimalPlaces(decimal value, int length, char leadingValue)
        {
            int integerRepresentation = (int)(value * 100);
            string formatted = integerRepresentation.ToString().PadLeft(length, leadingValue);
            return formatted;
        }
    }
}
