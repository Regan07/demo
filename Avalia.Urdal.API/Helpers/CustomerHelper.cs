using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class CustomerHelper
    {
        public static int GetNextCustomerNumber(string tenantDomain, List<string> enabledIntegrations, IEnumerable<DTO_CustomerSimplifiedModelWithCustomNumber> allRecords)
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
            if (maxNumber >= numStarts)
            {
                maxNumber = maxNumber + 1;
            }

            return maxNumber;
        }
    }
}
