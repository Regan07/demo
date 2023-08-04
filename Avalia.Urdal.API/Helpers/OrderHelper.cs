using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class OrderHelper
    {
        public static int GetNextOrderNumber(IEnumerable<DTO_OrderSimplifiedModel> allRecords)
        {
            int numStarts = 10000;

            if (allRecords != null && allRecords.Any())
            {
                numStarts = allRecords.Max(x => x.Number ?? numStarts);
            }
            numStarts = numStarts + 1;

            return numStarts;
        }
    }
}
