using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class CustomerHelper
    {
        /// <summary>
        /// Assigns customer and supplier numbers based on IsCustomer and IsSupplier flags.
        /// If both flags are true, uses the same number for both fields.
        /// If only one flag is true, sets only that field's number.
        /// On update, if a flag becomes true but number is 0, copies from the other number field.
        /// </summary>
        public static Customer AssignCustomerAndSupplierNumbers(
            Customer customer,
            string tenantDomain,
            List<string> enabledIntegrations,
            IEnumerable<DTO_CustomerSimplifiedModelWithCustomNumber> allRecords,
            AutoGenerateNumber autoGenerateNumber)
        {
            bool needsCustomerNumber = customer.IsCustomer == true && (customer.Custom_Number == null || customer.Custom_Number == 0);
            bool needsSupplierNumber = customer.IsSupplier == true && (customer.Supplier_Number == null || customer.Supplier_Number == 0);

            // If both flags are true, use the same number for both
            if (customer.IsCustomer == true && customer.IsSupplier == true)
            {
                // If both numbers are missing, generate a new one and use it for both
                if (needsCustomerNumber && needsSupplierNumber)
                {
                    int newNumber = GetNextAvailableNumber(tenantDomain, enabledIntegrations, allRecords, autoGenerateNumber);
                    customer.Custom_Number = newNumber;
                    customer.Supplier_Number = newNumber;
                }
                // If only customer number is missing, copy from supplier
                else if (needsCustomerNumber && !needsSupplierNumber)
                {
                    customer.Custom_Number = customer.Supplier_Number;
                }
                // If only supplier number is missing, copy from customer
                else if (!needsCustomerNumber && needsSupplierNumber)
                {
                    customer.Supplier_Number = customer.Custom_Number;
                }
                // Both numbers already set - do nothing
            }
            // Only IsCustomer is true
            else if (customer.IsCustomer == true && needsCustomerNumber)
            {
                customer.Custom_Number = GetNextAvailableNumber(tenantDomain, enabledIntegrations, allRecords, autoGenerateNumber);
            }
            // Only IsSupplier is true
            else if (customer.IsSupplier == true && needsSupplierNumber)
            {
                customer.Supplier_Number = GetNextAvailableNumber(tenantDomain, enabledIntegrations, allRecords, autoGenerateNumber);
            }

            return customer;
        }

        /// <summary>
        /// Backward compatibility method - returns next customer number as int.
        /// Use AssignCustomerAndSupplierNumbers for new code.
        /// </summary>
        public static int GetNextCustomerNumber(string tenantDomain, List<string> enabledIntegrations, IEnumerable<DTO_CustomerSimplifiedModelWithCustomNumber> allRecords, AutoGenerateNumber autoGenerateNumber)
        {
            return GetNextAvailableNumber(tenantDomain, enabledIntegrations, allRecords, autoGenerateNumber);
        }

        private static int GetNextAvailableNumber(string tenantDomain, List<string> enabledIntegrations, IEnumerable<DTO_CustomerSimplifiedModelWithCustomNumber> allRecords, AutoGenerateNumber autoGenerateNumber)
        {
            int numStarts = 200000;

            if (enabledIntegrations.Contains(Integrations.SHOPBOX) || enabledIntegrations.Contains(Integrations.OPENCART))
            {
                numStarts = 12000;
            }

            numStarts = getStartNumberByDomain(numStarts, tenantDomain);

            int maxNumber = 0;
            if (allRecords != null && allRecords.Any())
            {
                // Check max of both customer and supplier numbers to avoid conflicts
                int maxCustomerNumber = allRecords.Max(x => x.Custom_Number ?? 0);
                int maxSupplierNumber = allRecords.Max(x => x.Supplier_Number ?? 0);
                maxNumber = Math.Max(maxCustomerNumber, maxSupplierNumber);
            }
            if (maxNumber < numStarts)
            {
                maxNumber = numStarts;
            }
            
            if (autoGenerateNumber != null && autoGenerateNumber.LastUsedCustomerNumber != null && autoGenerateNumber.LastUsedCustomerNumber > 0)
            {
                // Find next available number
                if (maxNumber < autoGenerateNumber.LastUsedCustomerNumber)
                {
                    maxNumber = (int)autoGenerateNumber.LastUsedCustomerNumber;
                };
            }

            if (maxNumber >= numStarts)
            {
                maxNumber = maxNumber + 1;
            }

            return maxNumber;
        }

        public static int getStartNumberByDomain(int numStarts, string tenantDomain)
        {
            switch (tenantDomain)
            {
                case "scanlift":
                case "scanliftmaskin_no":
                case "alphamaskin_no":
                    numStarts = 16000;
                    break;
                case "powermec_no":
                    numStarts = 31000;
                    break;
                case "urdklima_no":
                case "wollbergservice_no":
                case "ave_no":
                    numStarts = 10000;
                    break;
                case "tpn_as":
                    numStarts = 50000;
                    break;
                case "utstyrsleverandoren_no":
                    numStarts = 10001;
                    break;
                case "rsservice_no":
                    numStarts = 9999;
                    break;
                case "holtenmontasje_no":
                    numStarts = 1000;
                    break;
            }

            return numStarts;
        }

        public static List<string> GetParsedEnabledIntegrations(EnabledIntegration integrationsObj)
        {
            List<string> _enabledIntegrations = new List<string>();
            if (integrationsObj != null && !string.IsNullOrEmpty(integrationsObj.Integrations))
            {
                _enabledIntegrations = JsonConvert.DeserializeObject<List<string>>(integrationsObj.Integrations);
            }

            if (_enabledIntegrations == null)
            {
                _enabledIntegrations = new List<string>();
            }

            return _enabledIntegrations;
        }
    }
}
