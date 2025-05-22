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

            numStarts = getStartNumberByDomain(numStarts, tenantDomain);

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
