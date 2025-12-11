using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class OrderHelper
    {
        public static int GetNextOrderNumber(IEnumerable<DTO_OrderSimplifiedModel> allRecords, string tenantDomain, SystemConfiguration systemConfig = null)
        {
            // Get start number from system configuration, fallback to default if not configured
            int configuredStartNumber = systemConfig?.OrderNumberStartsAt ?? 10000;
            int nextNumber = configuredStartNumber;

            //Only for lakks as asked at #24917
            if (tenantDomain == "lakkspesialisten_no")
            {
                nextNumber = 1000;
                if (allRecords != null && allRecords.Any())
                {
                    int lakksCurrentLowestNumber = 900000;
                    allRecords = allRecords.Where(x => x.Number < lakksCurrentLowestNumber).ToList();
                }
            }

            if (allRecords != null && allRecords.Any())
            {
                int maxExistingNumber = allRecords.Max(x => x.Number ?? 0);
                // If there are existing orders with numbers >= configured start number, increment from the max
                // Otherwise, use the configured start number as-is
                if (maxExistingNumber >= nextNumber)
                {
                    nextNumber = maxExistingNumber + 1;
                }
            }

            return nextNumber;
        }
    }
}
