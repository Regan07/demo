using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class CustomerHelper
    {
        public static int GetNextCustomerNumber(string tenantDomain, List<string> enabledIntegrations, IEnumerable<DTO_CustomerSimplifiedModelWithCustomNumber> allRecords, AutoGenerateNumber autoGenerateNumber)
        {
            int numStarts = 200000;

            if (enabledIntegrations.Contains(Integrations.SHOPBOX) || enabledIntegrations.Contains(Integrations.OPENCART))
            {
                numStarts = 12000;
            }

            if (tenantDomain == "scanlift" || tenantDomain == "scanliftmaskin_no" || tenantDomain == "alphamaskin_no")
            {
                numStarts = 16000;
            }

            if(tenantDomain == "powermec_no")
            {
                numStarts = 31000;
            }

            if(tenantDomain == "urdklima_no")
            {
                numStarts = 10000;
            }

            if(tenantDomain == "wollbergservice_no")
            {
                numStarts = 10000;
            }

            if(tenantDomain == "ave_no")
            {
                numStarts = 10000;
            }

            if(tenantDomain == "tpn_as")
            {
                numStarts = 50000;
            }

            if(tenantDomain == "utstyrsleverandoren_no")
            {
                numStarts = 10001;
            }

            if(tenantDomain == "rsservice_no")
            {
                numStarts = 9999;
            }

            int maxNumber = 0;
            if (allRecords != null && allRecords.Any())
            {
                maxNumber = allRecords.Max(x => x.Custom_Number ?? 0);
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
