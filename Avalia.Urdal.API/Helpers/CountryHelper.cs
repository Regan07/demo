using System;

namespace Avalia.Urdal.API.Helpers
{
    public static class CountryHelper
    {
        public static string GetShopifyCountryName(string localCountryName)
        {
            if (string.IsNullOrWhiteSpace(localCountryName))
                return string.Empty;

            var country = localCountryName.Trim();

            if (country.Equals("Norge", StringComparison.OrdinalIgnoreCase) || country.Equals("Noreg", StringComparison.OrdinalIgnoreCase))
            {
                return "Norway";
            }

            return country;
        }
    }
}