using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class CustomerHelper
    {
        public static int GetNextCustomerNumber(IEnumerable<Customer> allRecords)
        {
            int numStarts = 200000;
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
