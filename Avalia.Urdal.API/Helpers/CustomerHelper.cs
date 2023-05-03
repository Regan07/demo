using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class CustomerHelper
    {
        public static int GetNextCustomerNumber(List<string> enabledIntegrations, IEnumerable<Customer> allRecords)
        {
            int numStarts = 200000;

            if (enabledIntegrations.Contains(Integrations.SHOPBOX) || enabledIntegrations.Contains(Integrations.OPENCART))
            {
                numStarts = 12000;
            }

            if (enabledIntegrations.Contains(Integrations.UNIMICRO)
                || enabledIntegrations.Contains(Integrations.POWEROFFICE)
                || enabledIntegrations.Contains(Integrations.DUETT)
                )
            {//if the uni or PO integration is enabled the number will be updated after the uni integration done
                return 0;
            }
            else
            {
                int maxNumber = 0;
                if (allRecords != null && allRecords.Count() > 0)
                {
                    var lastRecord = allRecords.OrderByDescending(x => x.Custom_Number).FirstOrDefault();
                    maxNumber = lastRecord.Custom_Number ?? 0;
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
}
