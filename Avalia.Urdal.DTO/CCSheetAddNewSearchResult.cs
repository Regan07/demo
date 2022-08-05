using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class CCSheetAddNewSearchResult
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public int? UnitId { get; set; }
        public string UnitName { get; set; }
        public bool? IsActive { get; set; }
    }
}
