using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class OrderHelper
    {
        public static int GetNextOrderNumber(IEnumerable<Order> allRecords)
        {
            int numStarts = 10000;

            if (allRecords != null && allRecords.Count() > 0)
            {
                numStarts = allRecords.Max(x => x.Number ?? numStarts);
            }
            numStarts = numStarts + 1;

            return numStarts;
        }
    }
}
