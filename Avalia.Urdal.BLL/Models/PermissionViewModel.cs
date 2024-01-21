using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class PermissionViewModel
    {
        public int RoleId { get; set; }
        public List<string> Permissions { get; set; }
    }
}
