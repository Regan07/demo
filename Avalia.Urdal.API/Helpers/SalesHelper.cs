using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public class SalesHelper
    {
        public static decimal CalculateInclusiveVAT(decimal exclusiveVAT, decimal vatPercentage)
        {
            // Calculate inclusive VAT using the formula
            decimal inclusiveVAT = exclusiveVAT;
            if (vatPercentage > 0)
            {
                inclusiveVAT = exclusiveVAT + (exclusiveVAT * (vatPercentage / 100));
            } 

            return inclusiveVAT;
        }
    }
}
