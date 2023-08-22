using System.Collections.Generic;

namespace Avalia.Urdal.API.Services
{
    public static class LanguageTranslatorService
    {
        public static string Cost_ProductsEN = "Cost Products";
        public static string Earning_ProductsEN = "Earning Products";
        public static string Cost_HoursEN = "Cost Hours";
        public static string Earning_HoursEN = "Earning Hours";

        public static string Cost_ProductsNO = "Kost produkter";
        public static string Earning_ProductsNO = "Fortjeneste produkter";
        public static string Cost_HoursNO = "Kost timer";
        public static string Earning_HoursNO = "Fortjeneste timer";
        public static string GetMonthName(int month, string language)
        {
            // Get the result from the static Dictionary.
            string result;
            if (language.ToLower().Trim() == "no")
            {
                if (_monthsNO.TryGetValue(month, out result))
                {
                    return result;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                if (_monthsEN.TryGetValue(month, out result))
                {
                    return result;
                }
                else
                {
                    return null;
                }
            }

        }

        public static string GetQuaterName(int quater)
        {
            // Get the result from the static Dictionary.
            string result;
            if (_quaterly.TryGetValue(quater, out result))
            {
                return result;
            }
            else
            {
                return null;
            }
        }

        static Dictionary<int, string> _monthsEN = new Dictionary<int, string>
        {
            {1, "January"},
            {2, "February"},
            {3, "March"},
            {4, "April"},
            {5, "May"},
            {6, "June"},
            {7, "July"},
            {8, "August"},
            {9, "September"},
            {10, "October"},
            {11, "November"},
            {12, "December"},
        };
        static Dictionary<int, string> _monthsNO = new Dictionary<int, string>
        {
            {1, "januar"},
            {2, "februar"},
            {3, "mars"},
            {4, "april"},
            {5, "mai"},
            {6, "juni"},
            {7, "juli"},
            {8, "august"},
            {9, "september"},
            {10, "oktober"},
            {11, "november"},
            {12, "desember"},
        };

        static Dictionary<int, string> _quaterly = new Dictionary<int, string>
        {
            {1, "Q1"},
            {2, "Q2"},
            {3, "Q3"},
            {4, "Q4"}
        };
    }
}
