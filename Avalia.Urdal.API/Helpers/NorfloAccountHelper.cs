using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Helpers
{
    /// <summary>
    /// Helper class for handling currency-specific account numbers in Norflo templates
    /// </summary>
    public static class NorfloAccountHelper
    {
        /// <summary>
        /// Gets the currency-specific account number HTML based on the invoice currency
        /// </summary>
        /// <param name="currencyId">The currency ID from Invoice or Order</param>
        /// <param name="currencyListRepository">Repository for currency lookup</param>
        /// <returns>HTML string with the appropriate account number</returns>
        public static async Task<string> GetCurrencySpecificAccountNumber(int? currencyId, IDBRepository<CurrencyList> currencyListRepository, bool forInvoicePayload = false)
        {
            if (currencyId == null || currencyId == 0)
            {
                // Default to NOK if no currency is specified
                return GetAccountNumberHtml("NOK", "NO24 9686 10 29260", forInvoicePayload);
            }

            var currencyObj = await currencyListRepository.GetById((int)currencyId);
            if (currencyObj == null)
            {
                // Default to NOK if currency not found
                return GetAccountNumberHtml("NOK", "NO24 9686 10 29260", forInvoicePayload);
            }

            string currencyName = currencyObj.Name?.ToUpper();
            
            return currencyName switch
            {
                "EUR" => GetAccountNumberHtml("Euro", "NO76 8396 04 69480", forInvoicePayload),
                "NOK" => GetAccountNumberHtml("NOK", "NO24 9686 10 29260", forInvoicePayload),
                "USD" => GetAccountNumberHtml("USD", "NO51 8396 04 49560", forInvoicePayload),
                "GBP" => GetAccountNumberHtml("GBP", "NO20 8396 04 34598", forInvoicePayload),
                "DKK" or "SEK" => GetAccountNumberHtml("NOK", "NO24 9686 10 29260", forInvoicePayload), // Fallback to NOK
                _ => GetAccountNumberHtml("NOK", "NO24 9686 10 29260", forInvoicePayload) // Default fallback
            };
        }

        /// <summary>
        /// Formats the account number as HTML
        /// </summary>
        /// <param name="currencyLabel">Currency label (e.g., "NOK", "Euro", "USD", "GBP")</param>
        /// <param name="accountNumber">Account number</param>
        /// <returns>Formatted HTML string</returns>
        private static string GetAccountNumberHtml(string currencyLabel, string accountNumber, bool forInvoicePayload = false)
        {
            if(forInvoicePayload)
            {
                // Remove country code prefix (e.g., NO76) and all spaces
                // IBAN format: 2 letter country code + 2 check digits + account number
                var processed = accountNumber.Length > 4 
                    ? accountNumber.Substring(4) // Skip first 4 characters (country code + check digits)
                    : accountNumber;
                return processed.Replace(" ", ""); // Remove all spaces
            }
            return $"<p style=\"margin: 0px\">Accountnr. {currencyLabel}: {accountNumber}</p>";
        }
    }
}