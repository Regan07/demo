using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class Context
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int DepartmentId { get; set; }
        //public List<int> Permissions { get; set; }
    }
}
