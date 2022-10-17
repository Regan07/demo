using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class LoginModel
    {
        public string CustomerDomain { get;set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Code { get; set; }
        public bool FromPwa { get; set; }
    }

    public class SwithTenantRequest
    {
        public string Domain { get; set; }
        public bool FromPwa { get; set; }
    }
}
