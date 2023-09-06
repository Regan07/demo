using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{

    public class PaginationResponse<T>
    {
        public IEnumerable<T> items { get; set; }
        public int total { get; set; }
        public bool HasNextPage { get; set; }
    }
}
