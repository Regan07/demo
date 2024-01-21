using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class GetActiveWithSearchQueryModel
    {
        public string SearchTerm { get; set; }
        public int? RecordsLimit { get; set; }

    }
}
