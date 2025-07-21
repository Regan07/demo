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
            int numStarts = systemConfig?.OrderNumberStartsAt ?? 10000;

            //Only for lakks as asked at #24917
            if (tenantDomain == "lakkspesialisten_no")
            {
                numStarts = 1000;
                if (allRecords != null && allRecords.Any())
                {
                    int lakksCurrentLowestNumber = 900000;
                    allRecords = allRecords.Where(x => x.Number < lakksCurrentLowestNumber).ToList();
                }
            }

            if (allRecords != null && allRecords.Any())
            {
                numStarts = allRecords.Max(x => x.Number ?? numStarts);
            }

            numStarts = numStarts + 1;

            return numStarts;
        }
    }
}
